using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class TurretController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private Transform rotatingTransform;
    [SerializeField] private Transform barrelRecoil;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Transform projectileRoot;
    [SerializeField] private Cannonball cannonballPrefab;
    [SerializeField] private SoldierOperator soldier;
    [SerializeField, Min(1f)] private float rotationSpeed = 720f;
    [SerializeField, Min(1f)] private float projectileSpeed = 32f;
    [SerializeField] private float defaultAngle;

    private Queue<Enemy> firingQueue;
    private List<Cannonball> activeShots;
    private Stack<Cannonball> availableShots;
    private Vector3 barrelRest;
    private float recoilTime;
    private Vector2? mouseAimPoint;

    public int QueuedShots => firingQueue?.Count ?? 0;
    public int ActiveShots => activeShots?.Count ?? 0;
    public float? TargetAngle { get; private set; }
    public event Action<Vector3, Vector2> CannonFired;

    private void Awake()
    {
        int capacity = enemySpawner != null ? Mathf.Max(0, enemySpawner.MaximumActiveEnemies) : 0;
        firingQueue = new Queue<Enemy>(capacity);
        activeShots = new List<Cannonball>(capacity);
        availableShots = new Stack<Cannonball>(capacity);
        if (barrelRecoil != null)
            barrelRest = barrelRecoil.localPosition;

        if (projectileRoot == null || cannonballPrefab == null)
            return;

        for (int i = 0; i < capacity; i++)
        {
            Cannonball shot = Instantiate(cannonballPrefab, projectileRoot);
            shot.gameObject.SetActive(false);
            availableShots.Push(shot);
        }
    }

    private void OnEnable()
    {
        if (gameManager != null)
            gameManager.GameStateChanged += OnGameStateChanged;
    }

    private void OnDisable()
    {
        if (gameManager != null)
            gameManager.GameStateChanged -= OnGameStateChanged;
        ClearAttacks();
    }

    public bool TryQueueShot(Enemy enemy)
    {
        if (!isActiveAndEnabled || gameManager == null || !gameManager.IsGameplayActive ||
            enemySpawner == null || rotatingTransform == null || muzzlePoint == null ||
            QueuedShots >= availableShots.Count || !enemySpawner.TryReserveAttack(enemy))
            return false;

        firingQueue.Enqueue(enemy);
        return true;
    }

    public void SetMouseAim(Vector2? worldPoint) => mouseAimPoint = worldPoint;

    private void Update()
    {
        if (gameManager == null || Time.timeScale <= 0f || Time.deltaTime <= 0f)
            return;

        if (gameManager.CurrentState == GameState.Countdown)
        {
            if (soldier != null)
                soldier.Animate(Time.deltaTime, false, defaultAngle, 0f);
            return;
        }

        if (!gameManager.IsGameplayActive)
            return;

        float deltaTime = Time.deltaTime;
        UpdateProjectiles(deltaTime);
        while (firingQueue.Count > 0 && !Cannonball.HasLiveTarget(firingQueue.Peek()))
            firingQueue.Dequeue();

        bool aiming = firingQueue.Count > 0;
        recoilTime = Mathf.Max(0f, recoilTime - deltaTime);
        if (aiming)
            AimAndFire(firingQueue.Peek(), deltaTime);
        else if (mouseAimPoint.HasValue && rotatingTransform != null)
            AimAt(mouseAimPoint.Value, deltaTime);

        if (barrelRecoil != null)
            barrelRecoil.localPosition = barrelRest - Vector3.right * (0.15f * Mathf.Pow(recoilTime / 0.27f, 3f));
        if (soldier != null)
            soldier.Animate(deltaTime, aiming || mouseAimPoint.HasValue,
                rotatingTransform != null ? rotatingTransform.eulerAngles.z : defaultAngle, recoilTime);
    }

    private void AimAndFire(Enemy enemy, float deltaTime)
    {
        if (!AimAt(enemy.ShotTarget, deltaTime))
            return;

        firingQueue.Dequeue();
        Cannonball shot = availableShots.Pop();
        shot.Launch(enemy, muzzlePoint.position, muzzlePoint.right);
        activeShots.Add(shot);
        recoilTime = 0.27f;
        CannonFired?.Invoke(muzzlePoint.position, muzzlePoint.right);
    }

    private bool AimAt(Vector2 worldPoint, float deltaTime)
    {
        Vector2 offset = worldPoint - (Vector2)rotatingTransform.position;
        float current = rotatingTransform.eulerAngles.z;
        TargetAngle = offset.sqrMagnitude > 0.000001f
            ? Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg
            : current;
        float angle = Mathf.MoveTowardsAngle(current, TargetAngle.Value, rotationSpeed * deltaTime);
        rotatingTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        return Mathf.Abs(Mathf.DeltaAngle(angle, TargetAngle.Value)) <= 0.1f;
    }

    private void UpdateProjectiles(float deltaTime)
    {
        for (int i = activeShots.Count - 1; i >= 0; i--)
        {
            Cannonball shot = activeShots[i];
            if (!shot.Advance(projectileSpeed * deltaTime))
                continue;

            Enemy target = shot.Target;
            activeShots.RemoveAt(i);
            shot.ReturnToPool();
            availableShots.Push(shot);
            enemySpawner.TryCompleteAttack(target);
        }
    }

    private void OnGameStateChanged(GameState state)
    {
        if (state == GameState.Paused || state == GameState.Playing)
            return;

        mouseAimPoint = null;
        ClearAttacks();
        if (state != GameState.Countdown)
            return;

        TargetAngle = null;
        if (rotatingTransform != null)
            rotatingTransform.localRotation = Quaternion.Euler(0f, 0f, defaultAngle);
        if (soldier != null)
            soldier.ResetPose();
    }

    private void ClearAttacks()
    {
        if (firingQueue == null)
            return;

        while (firingQueue.Count > 0)
        {
            Enemy target = firingQueue.Dequeue();
            if (enemySpawner != null)
                enemySpawner.CancelAttack(target);
        }

        foreach (Cannonball shot in activeShots)
        {
            if (enemySpawner != null)
                enemySpawner.CancelAttack(shot.Target);
            shot.ReturnToPool();
            availableShots.Push(shot);
        }

        activeShots.Clear();
        recoilTime = 0f;
        if (barrelRecoil != null)
            barrelRecoil.localPosition = barrelRest;
    }
}
