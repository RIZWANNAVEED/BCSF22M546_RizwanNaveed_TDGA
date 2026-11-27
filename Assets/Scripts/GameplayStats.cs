using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameplayStats : MonoBehaviour
{
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private Text killCounterText;
    [SerializeField] private CastleHealth castleHealth;

    private readonly int[] killsByType = new int[3];
    private readonly int[] arrivalsByType = new int[3];

    public int TotalKills { get; private set; }
    public int FastKills => killsByType[(int)EnemyType.Fast];
    public int HeavyKills => killsByType[(int)EnemyType.Heavy];
    public int ProgressiveKills => killsByType[(int)EnemyType.Progressive];
    public int TotalCastleHealthLost { get; private set; }
    public int TotalArrivals { get; private set; }
    public int FastArrivals => arrivalsByType[(int)EnemyType.Fast];
    public int HeavyArrivals => arrivalsByType[(int)EnemyType.Heavy];
    public int ProgressiveArrivals => arrivalsByType[(int)EnemyType.Progressive];

    public event Action StatsChanged;

    private void OnEnable()
    {
        if (enemySpawner != null)
            enemySpawner.EnemyDefeatedByPlayer += RecordKill;

        if (castleHealth != null)
        {
            castleHealth.EnemyArrived += RecordArrival;
            castleHealth.DamageTaken += RecordDamage;
        }

        RefreshHud();
    }

    private void OnDisable()
    {
        if (enemySpawner != null)
            enemySpawner.EnemyDefeatedByPlayer -= RecordKill;

        if (castleHealth != null)
        {
            castleHealth.EnemyArrived -= RecordArrival;
            castleHealth.DamageTaken -= RecordDamage;
        }
    }

    public void ResetStats()
    {
        TotalKills = 0;
        TotalCastleHealthLost = 0;
        TotalArrivals = 0;
        Array.Clear(killsByType, 0, killsByType.Length);
        Array.Clear(arrivalsByType, 0, arrivalsByType.Length);
        PublishChange();
    }

    private void RecordKill(Enemy enemy)
    {
        TotalKills++;
        killsByType[(int)enemy.Type]++;
        PublishChange();
    }

    private void RecordArrival(EnemyType type)
    {
        TotalArrivals++;
        arrivalsByType[(int)type]++;
        StatsChanged?.Invoke();
    }

    private void RecordDamage(CastleHealth.DamageInfo damage)
    {
        TotalCastleHealthLost += damage.AppliedDamage;
        StatsChanged?.Invoke();
    }

    private void PublishChange()
    {
        RefreshHud();
        StatsChanged?.Invoke();
    }

    private void RefreshHud()
    {
        if (killCounterText != null)
            killCounterText.text = $"Kills: {TotalKills}";
    }
}
