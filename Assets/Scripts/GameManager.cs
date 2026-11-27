using System;
using UnityEngine;

public sealed class GameManager : MonoBehaviour
{
    [Header("Session Timing")]
    [SerializeField, Min(0f)] private float countdownDuration = 3f;
    [SerializeField, Min(0.01f)] private float gameplayDuration = 90f;
    [SerializeField, Min(0f)] private float startMessageDuration = 0.5f;

    [Header("Scene References")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PlayerInputController playerInput;
    [SerializeField] private CastleHealth castleHealth;
    [SerializeField] private GameplayStats gameplayStats;
    [SerializeField] private FloatingDamageTextManager damageTextManager;
    [SerializeField] private GameplayHud gameplayHud;

    private double countdownStartedAt;
    private double gameplayStartedAt;
    private bool initialized;
    private bool showingStartMessage;
    private float sessionDuration;

    public GameState CurrentState { get; private set; } = GameState.Countdown;
    public float RemainingGameplayTime { get; private set; }
    public float ElapsedGameplayTime => Mathf.Max(0f, sessionDuration - RemainingGameplayTime);
    public float RemainingCountdownTime { get; private set; }
    public float ConfiguredGameplayDuration => Mathf.Max(0.01f, gameplayDuration);
    public bool IsGameplayActive => initialized && CurrentState == GameState.Playing;
    public FinalSessionResults? FinalResults { get; private set; }

    public event Action<GameState> GameStateChanged;
    public event Action<float> CountdownChanged;
    public event Action<float> GameplayTimeChanged;
    public event Action GameStarted;
    public event Action<GameState> GameEnded;

    private void OnEnable()
    {
        if (castleHealth != null)
            castleHealth.CastleDestroyed += OnCastleDestroyed;
    }

    private void OnDisable()
    {
        if (castleHealth != null)
            castleHealth.CastleDestroyed -= OnCastleDestroyed;
    }

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Application.targetFrameRate = 60;
#endif
        InitializeSession();
    }

    public void PauseGame()
    {
        if (!IsGameplayActive)
            return;

        float remaining = ReadGameplayClock();
        if (remaining <= 0f)
            return;

        CurrentState = GameState.Paused;
        Time.timeScale = 0f;
        SetPlayerControlsEnabled(false);
        SetGameplayTime(remaining);
        GameStateChanged?.Invoke(CurrentState);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused)
            return;

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
        SetPlayerControlsEnabled(true);
        GameStateChanged?.Invoke(CurrentState);
    }

    public void RestartGame()
    {
        if (!initialized || CurrentState == GameState.Countdown)
            return;

        InitializeSession();
    }

    private void InitializeSession()
    {
        CurrentState = GameState.Countdown;
        FinalResults = null;
        Time.timeScale = 1f;
        SetGameplayEnabled(false);
        if (enemySpawner != null)
            enemySpawner.ResetSpawner();
        if (castleHealth != null)
            castleHealth.ResetHealth();
        if (gameplayStats != null)
            gameplayStats.ResetStats();
        if (damageTextManager != null)
            damageTextManager.ClearAllDamageTexts();

        HideCountdown();
        sessionDuration = ConfiguredGameplayDuration;
        gameplayStartedAt = 0d;
        countdownStartedAt = Time.timeAsDouble;
        initialized = true;
        SetGameplayTime(sessionDuration, refresh: true);
        SetCountdownTime(Mathf.Max(0f, countdownDuration), refresh: true);
        GameStateChanged?.Invoke(CurrentState);
    }

    private void Update()
    {
        if (CurrentState == GameState.Countdown)
        {
            float elapsed = (float)(Time.timeAsDouble - countdownStartedAt);
            SetCountdownTime(Mathf.Max(0f, countdownDuration - elapsed));
            if (RemainingCountdownTime <= 0f)
                BeginGameplay();
            return;
        }

        if (!IsGameplayActive)
            return;

        SetGameplayTime(ReadGameplayClock());
        if (showingStartMessage && ElapsedGameplayTime >= startMessageDuration)
            HideCountdown();
    }

    private void LateUpdate()
    {
        // All enemy Updates run before this. A lethal arrival in the final frame can end the game first.
        if (IsGameplayActive && RemainingGameplayTime <= 0f)
        {
            bool castleSurvived = castleHealth != null && castleHealth.CurrentHealth > 0;
            EndGame(castleSurvived ? GameState.Victory : GameState.GameOver);
        }
    }

    private void BeginGameplay()
    {
        if (!initialized || CurrentState != GameState.Countdown)
            return;

        CurrentState = GameState.Playing;
        gameplayStartedAt = Time.timeAsDouble;
        sessionDuration = ConfiguredGameplayDuration;
        SetGameplayEnabled(true);

        showingStartMessage = startMessageDuration > 0f;
        if (gameplayHud != null && showingStartMessage)
            gameplayHud.ShowStartMessage();
        else
            HideCountdown();

        SetGameplayTime(sessionDuration, refresh: true);
        GameStateChanged?.Invoke(GameState.Playing);
        GameStarted?.Invoke();
    }

    private void OnCastleDestroyed()
    {
        EndGame(GameState.GameOver);
    }

    private void EndGame(GameState result)
    {
        if (!IsGameplayActive)
            return;

        CurrentState = result;
        SetGameplayEnabled(false);
        if (enemySpawner != null)
        {
            enemySpawner.ResolvePendingAttacks();
            enemySpawner.ClearAllEnemies();
        }
        HideCountdown();
        float remaining = result == GameState.Victory ? 0f : ReadGameplayClock();
        // CastleHealth publishes the last arrival and damage before CastleDestroyed.
        FinalResults = new FinalSessionResults(result, sessionDuration, remaining, castleHealth, gameplayStats);
        SetGameplayTime(remaining);
        GameStateChanged?.Invoke(result);
        GameEnded?.Invoke(result);
    }

    private float ReadGameplayClock()
    {
        return Mathf.Clamp((float)(sessionDuration - (Time.timeAsDouble - gameplayStartedAt)), 0f, sessionDuration);
    }

    private void SetGameplayEnabled(bool enabled)
    {
        if (enemySpawner != null)
        {
            enemySpawner.SetSpawningAllowed(enabled);
            if (enabled)
                enemySpawner.StartSpawning();
        }

        SetPlayerControlsEnabled(enabled);
    }

    private void SetPlayerControlsEnabled(bool enabled)
    {
        if (playerInput != null)
            playerInput.InputEnabled = enabled;
        if (castleHealth != null)
            castleHealth.DamageEnabled = enabled;
    }

    private void SetCountdownTime(float remaining, bool refresh = false)
    {
        if (!refresh && remaining == RemainingCountdownTime)
            return;

        RemainingCountdownTime = remaining;
        if (gameplayHud != null && remaining > 0f)
            gameplayHud.ShowCountdown(Mathf.CeilToInt(remaining));
        CountdownChanged?.Invoke(remaining);
    }

    private void SetGameplayTime(float remaining, bool refresh = false)
    {
        if (!refresh && remaining == RemainingGameplayTime)
            return;

        RemainingGameplayTime = remaining;
        if (gameplayHud != null)
            gameplayHud.ShowGameplayTime(remaining, CurrentState != GameState.Countdown);
        GameplayTimeChanged?.Invoke(remaining);
    }

    private void HideCountdown()
    {
        showingStartMessage = false;
        if (gameplayHud != null)
            gameplayHud.HideCountdown();
    }
}
