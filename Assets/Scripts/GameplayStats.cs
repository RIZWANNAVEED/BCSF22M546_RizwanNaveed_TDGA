using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameplayStats : MonoBehaviour
{
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private Text killCounterText;

    private readonly int[] killsByType = new int[3];

    public int TotalKills { get; private set; }
    public int FastKills => killsByType[(int)EnemyType.Fast];
    public int HeavyKills => killsByType[(int)EnemyType.Heavy];
    public int ProgressiveKills => killsByType[(int)EnemyType.Progressive];

    public event Action StatsChanged;

    private void OnEnable()
    {
        if (enemySpawner != null)
            enemySpawner.EnemyDefeatedByPlayer += RecordKill;

        RefreshHud();
    }

    private void OnDisable()
    {
        if (enemySpawner != null)
            enemySpawner.EnemyDefeatedByPlayer -= RecordKill;
    }

    public void ResetStats()
    {
        TotalKills = 0;
        Array.Clear(killsByType, 0, killsByType.Length);
        PublishChange();
    }

    private void RecordKill(Enemy enemy)
    {
        TotalKills++;
        killsByType[(int)enemy.Type]++;
        PublishChange();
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
