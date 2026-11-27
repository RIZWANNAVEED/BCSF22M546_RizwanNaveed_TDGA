using UnityEngine;

public readonly struct FinalSessionResults
{
    public GameState Result { get; }
    public float ConfiguredDuration { get; }
    public float ElapsedSeconds => ConfiguredDuration - RemainingSeconds;
    public float RemainingSeconds { get; }
    public int CastleHealthRemaining { get; }
    public int CastleHealthMaximum { get; }
    public int TotalKills { get; }
    public int FastKills { get; }
    public int HeavyKills { get; }
    public int ProgressiveKills { get; }
    public int TotalArrivals { get; }
    public int TotalDamageTaken { get; }

    public FinalSessionResults(GameState result, float duration, float remainingSeconds,
        CastleHealth castle, GameplayStats stats)
    {
        Result = result;
        ConfiguredDuration = duration;
        RemainingSeconds = Mathf.Clamp(remainingSeconds, 0f, duration);
        CastleHealthRemaining = castle != null ? castle.CurrentHealth : 0;
        CastleHealthMaximum = castle != null ? castle.MaximumHealth : 0;
        TotalKills = stats != null ? stats.TotalKills : 0;
        FastKills = stats != null ? stats.FastKills : 0;
        HeavyKills = stats != null ? stats.HeavyKills : 0;
        ProgressiveKills = stats != null ? stats.ProgressiveKills : 0;
        TotalArrivals = stats != null ? stats.TotalArrivals : 0;
        TotalDamageTaken = stats != null ? stats.TotalCastleHealthLost : 0;
    }
}
