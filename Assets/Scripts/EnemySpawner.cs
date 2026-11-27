using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public sealed class EnemySpawner : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private Enemy fastEnemyPrefab;
    [SerializeField] private Enemy heavyEnemyPrefab;
    [SerializeField] private Enemy progressiveEnemyPrefab;
    [SerializeField] private Collider2D castleCollider;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform activeEnemiesRoot;

    [Header("Spawn Timing")]
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField, Min(0.01f)] private float initialSpawnInterval = 2.5f;
    [SerializeField, Min(0.01f)] private float minimumSpawnInterval = 0.8f;
    [SerializeField, Min(0.01f)] private float difficultyProgressionDuration = 90f;
    [SerializeField, Min(0f)] private float firstSpawnDelay = 1f;
    [SerializeField, Min(0)] private int maximumActiveEnemies = 25;

    [Header("Spawn Weights")]
    [SerializeField, Min(0)] private int fastSpawnWeight = 45;
    [SerializeField, Min(0)] private int heavySpawnWeight = 25;
    [SerializeField, Min(0)] private int progressiveSpawnWeight = 30;

    private readonly List<Enemy> activeEnemies = new List<Enemy>();
    private readonly List<Enemy> finishingAnimations = new List<Enemy>();
    private readonly int[] spawnedByType = new int[3];
    private float activeTime;
    private float timeUntilNextSpawn;
    private int scheduleChangedFrame;

    public bool IsSpawning { get; private set; }
    public bool SpawningAllowed { get; private set; } = true;
    public int TotalEnemiesSpawned { get; private set; }
    public int MaximumActiveEnemies => maximumActiveEnemies;

    public float CurrentSpawnInterval
    {
        get
        {
            float minimum = Mathf.Max(0.01f, minimumSpawnInterval);
            float initial = Mathf.Max(minimum, initialSpawnInterval);
            float duration = Mathf.Max(0.01f, difficultyProgressionDuration);
            float remainingDifficulty = 1f - Mathf.Clamp01(activeTime / duration);
            return minimum + (initial - minimum) * remainingDifficulty;
        }
    }

    public int ActiveEnemyCount
    {
        get
        {
            // Unity objects destroyed by another system compare equal to null.
            activeEnemies.RemoveAll(enemy => enemy == null);
            return activeEnemies.Count;
        }
    }

    public event Action<Enemy> EnemyReachedCastle;
    public event Action<Enemy> EnemySpawned;
    public event Action<Enemy> EnemyDefeatedByPlayer;
    public event Action DragonFireLaunched;

    private void Awake()
    {
        timeUntilNextSpawn = Mathf.Max(0f, firstSpawnDelay);
    }

    private void Start()
    {
        if (spawnOnStart)
            StartSpawning();
    }

    private void OnDisable()
    {
        StopSpawning();
    }

    private void OnDestroy()
    {
        ClearAllEnemies();
    }

    private void Update()
    {
        for (int i = finishingAnimations.Count - 1; i >= 0; i--)
        {
            Enemy enemy = finishingAnimations[i];
            if (enemy != null && !enemy.RemovalAnimationDone)
                continue;

            if (enemy != null)
                RemoveEnemyObject(enemy);
            finishingAnimations.RemoveAt(i);
        }

        float deltaTime = Time.deltaTime;
        if (!IsSpawning || Time.timeScale <= 0f || deltaTime <= 0f || Time.frameCount == scheduleChangedFrame)
            return;

        activeTime += deltaTime;
        timeUntilNextSpawn = Mathf.Max(0f, timeUntilNextSpawn - deltaTime);
        if (timeUntilNextSpawn > 0f || ActiveEnemyCount >= maximumActiveEnemies)
            return;

        // Schedule one attempt at a time, even after a slow frame or while waiting for a free slot.
        TrySpawnEnemy();
        timeUntilNextSpawn = CurrentSpawnInterval;
    }

    public void StartSpawning()
    {
        if (IsSpawning || !SpawningAllowed || !isActiveAndEnabled)
            return;

        IsSpawning = true;
        scheduleChangedFrame = Time.frameCount;
    }

    public void StopSpawning()
    {
        IsSpawning = false;
    }

    public void SetSpawningAllowed(bool allowed)
    {
        SpawningAllowed = allowed;
        if (!allowed)
            StopSpawning();
    }

    // Start a fresh schedule and clear statistics while preserving the running or stopped state.
    public void ResetSpawner()
    {
        ClearAllEnemies();
        activeTime = 0f;
        timeUntilNextSpawn = Mathf.Max(0f, firstSpawnDelay);
        scheduleChangedFrame = Time.frameCount;
        TotalEnemiesSpawned = 0;
        Array.Clear(spawnedByType, 0, spawnedByType.Length);
    }

    public void ClearAllEnemies()
    {
        foreach (Enemy enemy in activeEnemies)
        {
            if (enemy != null)
                RemoveEnemyObject(enemy);
        }
        activeEnemies.Clear();
        foreach (Enemy enemy in finishingAnimations)
        {
            if (enemy != null)
                RemoveEnemyObject(enemy);
        }
        finishingAnimations.Clear();
    }

    public int GetSpawnedCount(EnemyType type)
    {
        int index = (int)type;
        return index >= 0 && index < spawnedByType.Length ? spawnedByType[index] : 0;
    }

    private bool IsAvailableEnemy(Enemy enemy)
    {
        return enemy != null && enemy.isActiveAndEnabled && !enemy.HasArrived &&
            !enemy.IsDefeated && activeEnemies.Contains(enemy);
    }

    public bool CanReserveAttack(Enemy enemy) => IsAvailableEnemy(enemy) && !enemy.IsPendingAttack;

    public bool TryReserveAttack(Enemy enemy)
    {
        if (!CanReserveAttack(enemy))
            return false;

        enemy.SetPendingAttack(true);
        return true;
    }

    public void CancelAttack(Enemy enemy)
    {
        if (IsAvailableEnemy(enemy))
            enemy.SetPendingAttack(false);
    }

    public bool TryCompleteAttack(Enemy enemy) => CompleteAttack(enemy, true);

    private bool CompleteAttack(Enemy enemy, bool animate)
    {
        if (!IsAvailableEnemy(enemy) || !enemy.IsPendingAttack || !enemy.TryMarkDefeated())
            return false;

        activeEnemies.Remove(enemy);
        UnsubscribeEnemy(enemy);
        EnemyDefeatedByPlayer?.Invoke(enemy);
        if (animate)
        {
            enemy.AnimateDefeat();
            finishingAnimations.Add(enemy);
        }
        else
            RemoveEnemyObject(enemy);
        return true;
    }

    public void ResolvePendingAttacks()
    {
        // Called after combat is disabled, before final statistics are captured.
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
            CompleteAttack(activeEnemies[i], false);
    }

    private void TrySpawnEnemy()
    {
        if (castleCollider == null || !castleCollider.isActiveAndEnabled ||
            activeEnemiesRoot == null || !activeEnemiesRoot.gameObject.activeInHierarchy)
            return;

        Transform point = ChooseSpawnPoint();
        Enemy prefab = ChooseEnemyPrefab();
        if (point == null || prefab == null)
            return;

        Enemy enemy = Instantiate(prefab, point.position, point.rotation, activeEnemiesRoot);
        enemy.Initialize(castleCollider);
        enemy.Arrived += HandleArrival;
        enemy.FireLaunched += HandleDragonFire;
        activeEnemies.Add(enemy);
        TotalEnemiesSpawned++;
        spawnedByType[(int)enemy.Type]++;
        EnemySpawned?.Invoke(enemy);
    }

    private Transform ChooseSpawnPoint()
    {
        if (spawnPoints == null)
            return null;

        int validCount = 0;
        foreach (Transform point in spawnPoints)
        {
            if (point != null && point.gameObject.activeInHierarchy)
                validCount++;
        }
        if (validCount == 0)
            return null;

        int selected = Random.Range(0, validCount);
        foreach (Transform point in spawnPoints)
        {
            if (point != null && point.gameObject.activeInHierarchy && selected-- == 0)
                return point;
        }
        return null;
    }

    private Enemy ChooseEnemyPrefab()
    {
        float fastWeight = UsableWeight(fastEnemyPrefab, EnemyType.Fast, fastSpawnWeight);
        float heavyWeight = UsableWeight(heavyEnemyPrefab, EnemyType.Heavy, heavySpawnWeight);
        float progressiveWeight = UsableWeight(progressiveEnemyPrefab, EnemyType.Progressive, progressiveSpawnWeight);
        float total = fastWeight + heavyWeight + progressiveWeight;
        if (total <= 0f)
            return null;

        float roll = Random.value * total;
        if (roll < fastWeight)
            return fastEnemyPrefab;
        if (roll < fastWeight + heavyWeight)
            return heavyEnemyPrefab;
        if (progressiveWeight > 0f)
            return progressiveEnemyPrefab;

        // Random.value can equal exactly 1, so fall back to the last usable prefab.
        return heavyWeight > 0f ? heavyEnemyPrefab : fastEnemyPrefab;
    }

    private static int UsableWeight(Enemy prefab, EnemyType expectedType, int weight)
    {
        return prefab != null && prefab.Type == expectedType && prefab.enabled && prefab.gameObject.activeSelf
            ? Mathf.Max(0, weight)
            : 0;
    }

    private void HandleArrival(Enemy enemy)
    {
        if (!activeEnemies.Remove(enemy))
            return;

        if (enemy.IsFlyingDragon)
        {
            UnsubscribeEnemy(enemy);
            finishingAnimations.Add(enemy);
        }
        else
            RemoveEnemyObject(enemy);
        EnemyReachedCastle?.Invoke(enemy);
    }

    private void HandleDragonFire() => DragonFireLaunched?.Invoke();

    private void UnsubscribeEnemy(Enemy enemy)
    {
        enemy.Arrived -= HandleArrival;
        enemy.FireLaunched -= HandleDragonFire;
    }

    private void RemoveEnemyObject(Enemy enemy)
    {
        UnsubscribeEnemy(enemy);
        enemy.gameObject.SetActive(false);
        Destroy(enemy.gameObject);
    }
}
