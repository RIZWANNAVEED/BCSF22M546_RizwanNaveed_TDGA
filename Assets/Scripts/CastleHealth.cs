using System;
using UnityEngine;

public sealed class CastleHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maximumHealth = 100;
    [SerializeField] private EnemySpawner enemySpawner;

    private int health;

    public int MaximumHealth => Mathf.Max(1, maximumHealth);
    public int CurrentHealth => Mathf.Min(health, MaximumHealth);
    public float NormalizedHealth => (float)CurrentHealth / MaximumHealth;
    public bool IsDestroyed { get; private set; }
    public bool DamageEnabled { get; set; } = true;

    public event Action HealthChanged;
    public event Action<DamageInfo> DamageTaken;
    public event Action CastleDestroyed;
    public event Action<EnemyType> EnemyArrived;

    public readonly struct DamageInfo
    {
        public int RequestedDamage { get; }
        public int AppliedDamage { get; }
        public int RemainingHealth { get; }
        public Vector3 WorldPosition { get; }

        public DamageInfo(int requestedDamage, int appliedDamage, int remainingHealth, Vector3 worldPosition)
        {
            RequestedDamage = requestedDamage;
            AppliedDamage = appliedDamage;
            RemainingHealth = remainingHealth;
            WorldPosition = worldPosition;
        }
    }

    private void Awake()
    {
        ResetHealth();
    }

    private void OnEnable()
    {
        if (enemySpawner != null)
            enemySpawner.EnemyReachedCastle += HandleEnemyArrival;
    }

    private void OnDisable()
    {
        if (enemySpawner != null)
            enemySpawner.EnemyReachedCastle -= HandleEnemyArrival;
    }

    public void TakeDamage(int amount)
    {
        ApplyDamage(amount, transform.position);
    }

    public void ResetHealth()
    {
        health = MaximumHealth;
        IsDestroyed = false;
        HealthChanged?.Invoke();
    }

    private void HandleEnemyArrival(Enemy enemy)
    {
        if (!DamageEnabled || IsDestroyed)
            return;

        // Record the arrival before damage so end-of-game listeners see the final count.
        EnemyArrived?.Invoke(enemy.Type);
        ApplyDamage(enemy.CastleDamage, enemy.CastleImpactPosition);
    }

    private void ApplyDamage(int amount, Vector3 worldPosition)
    {
        if (amount <= 0 || IsDestroyed || !DamageEnabled)
            return;

        int applied = Mathf.Min(amount, CurrentHealth);
        if (applied == 0)
            return;

        health = CurrentHealth - applied;
        bool destroyedByHit = health == 0;
        IsDestroyed = destroyedByHit;
        var damage = new DamageInfo(amount, applied, health, worldPosition);

        HealthChanged?.Invoke();
        DamageTaken?.Invoke(damage);
        if (destroyedByHit)
            CastleDestroyed?.Invoke();
    }
}
