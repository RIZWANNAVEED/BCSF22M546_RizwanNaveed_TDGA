using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class AudioManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TurretController cannon;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private CastleHealth castleHealth;
    [SerializeField] private CastleDestructionController destruction;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource gameplaySource;
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioSource characterVoiceSource;
    [SerializeField] private AudioClip countdownTick;
    [SerializeField] private AudioClip gameStart;
    [SerializeField] private AudioClip cannonFire;
    [SerializeField] private AudioClip cannonballImpact;
    [SerializeField] private AudioClip smallCastleExplosion;
    [SerializeField] private AudioClip mediumCastleExplosion;
    [SerializeField] private AudioClip heavyCastleExplosion;
    [SerializeField] private AudioClip upperCastleCollapse;
    [SerializeField] private AudioClip completeCastleCollapse;
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip gameOver;
    [SerializeField, Range(0, 1)] private float musicVolume = 0.25f;
    [SerializeField, Range(0, 1)] private float soundVolume = 0.5f;
    [SerializeField] private Button[] menuButtons;
    [SerializeField] private Button muteButton;
    [SerializeField] private Text muteLabel;
    [Header("Enemy Voices")]
    [SerializeField] private AudioClip fastEnemyLaugh;
    [SerializeField] private AudioClip heavyEnemyLaugh;
    [SerializeField] private AudioClip progressiveEnemyLaugh;
    [SerializeField] private AudioClip fastEnemyDeathUrdu;
    [SerializeField] private AudioClip heavyEnemyDeathUrdu;
    [SerializeField] private AudioClip progressiveEnemyDeathUrdu;

    private readonly float[] gameplayVoices = new float[4];
    private readonly float[] combatVoices = new float[3];
    private readonly float[] explosionVoices = new float[3];
    private readonly float[] uiVoices = new float[3];
    private int lastCountdownNumber;
    private bool musicStarted;
    private float characterVoiceEnd;
    private bool playingDeathVoice;

    public bool IsMuted { get; private set; }

    private void Awake()
    {
        if (musicSource != null) musicSource.volume = musicVolume;
        if (gameplaySource != null) gameplaySource.volume = soundVolume;
        if (uiSource != null) uiSource.volume = soundVolume;
        ApplyMuteState();
    }

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.GameStateChanged += OnStateChanged;
            gameManager.CountdownChanged += OnCountdown;
            gameManager.GameStarted += OnGameStarted;
            gameManager.GameEnded += OnGameEnded;
        }
        if (cannon != null) cannon.CannonFired += OnCannonFired;
        if (enemySpawner != null)
        {
            enemySpawner.EnemySpawned += OnEnemySpawned;
            enemySpawner.EnemyDefeatedByPlayer += OnImpact;
        }
        if (destruction != null)
        {
            destruction.UpperCollapseStarted += OnUpperCollapseStarted;
            destruction.FinalCollapseFinished += OnFinalCollapseFinished;
        }
        if (castleHealth != null)
        {
            castleHealth.DamageTaken += OnCastleHit;
            castleHealth.CastleDestroyed += OnCastleDestroyed;
        }
        SetButtonListeners(true);
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.GameStateChanged -= OnStateChanged;
            gameManager.CountdownChanged -= OnCountdown;
            gameManager.GameStarted -= OnGameStarted;
            gameManager.GameEnded -= OnGameEnded;
        }
        if (cannon != null) cannon.CannonFired -= OnCannonFired;
        if (enemySpawner != null)
        {
            enemySpawner.EnemySpawned -= OnEnemySpawned;
            enemySpawner.EnemyDefeatedByPlayer -= OnImpact;
        }
        if (destruction != null)
        {
            destruction.UpperCollapseStarted -= OnUpperCollapseStarted;
            destruction.FinalCollapseFinished -= OnFinalCollapseFinished;
        }
        if (castleHealth != null)
        {
            castleHealth.DamageTaken -= OnCastleHit;
            castleHealth.CastleDestroyed -= OnCastleDestroyed;
        }
        SetButtonListeners(false);
    }

    private void SetButtonListeners(bool subscribe)
    {
        if (menuButtons != null)
        {
            foreach (Button button in menuButtons)
            {
                if (button == null) continue;
                if (subscribe) button.onClick.AddListener(OnButtonClick);
                else button.onClick.RemoveListener(OnButtonClick);
            }
        }
        if (muteButton == null) return;
        if (subscribe) muteButton.onClick.AddListener(ToggleMute);
        else muteButton.onClick.RemoveListener(ToggleMute);
    }

    private void OnStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.Countdown:
                StopMusic();
                if (gameplaySource != null) gameplaySource.Stop();
                System.Array.Clear(gameplayVoices, 0, gameplayVoices.Length);
                System.Array.Clear(combatVoices, 0, combatVoices.Length);
                System.Array.Clear(explosionVoices, 0, explosionVoices.Length);
                StopCharacterVoice();
                if (musicSource != null) musicSource.volume = musicVolume;
                break;
            case GameState.Playing:
                if (gameplaySource != null) gameplaySource.UnPause();
                if (characterVoiceSource != null) characterVoiceSource.UnPause();
                if (musicSource != null && musicSource.clip != null)
                {
                    if (musicStarted) musicSource.UnPause();
                    else musicSource.Play();
                    musicStarted = true;
                }
                break;
            case GameState.Paused:
                if (musicSource != null) musicSource.Pause();
                if (gameplaySource != null) gameplaySource.Pause();
                if (characterVoiceSource != null) characterVoiceSource.Pause();
                break;
        }
    }

    private void OnCountdown(float remaining)
    {
        int number = Mathf.CeilToInt(remaining);
        if (number > 0 && number != lastCountdownNumber)
            PlayCue(uiSource, countdownTick, uiVoices, Time.unscaledTime);
        lastCountdownNumber = number;
    }

    private void OnGameStarted() => PlayGameplayCue(gameStart);
    private void OnCannonFired(Vector3 position, Vector2 direction) => PlayCombatCue(cannonFire);

    private void Update()
    {
        if (!musicStarted || musicSource == null || Time.timeScale <= 0f)
            return;

        float target = !IsMuted && Time.time < characterVoiceEnd ? musicVolume * 0.72f : musicVolume;
        musicSource.volume = Mathf.MoveTowards(musicSource.volume, target, Time.deltaTime * 1.4f);
    }

    private void OnEnemySpawned(Enemy enemy)
    {
        if (gameManager != null && gameManager.IsGameplayActive)
            PlayCharacterVoice(VoiceFor(enemy.Type, fastEnemyLaugh, heavyEnemyLaugh, progressiveEnemyLaugh), false);
    }

    private void OnImpact(Enemy enemy)
    {
        if (gameManager != null && gameManager.IsGameplayActive)
        {
            PlayCombatCue(cannonballImpact);
            PlayCharacterVoice(VoiceFor(enemy.Type, fastEnemyDeathUrdu, heavyEnemyDeathUrdu, progressiveEnemyDeathUrdu), true);
        }
    }

    private static AudioClip VoiceFor(EnemyType type, AudioClip fast, AudioClip heavy, AudioClip progressive)
        => type == EnemyType.Heavy ? heavy : type == EnemyType.Progressive ? progressive : fast;

    private void PlayCharacterVoice(AudioClip clip, bool death)
    {
        if (characterVoiceSource == null || IsMuted || clip == null)
            return;

        // A recorded death line can interrupt laughter. Two spoken lines never overlap.
        if (Time.time < characterVoiceEnd && (!death || playingDeathVoice))
            return;

        characterVoiceSource.Stop();
        characterVoiceSource.clip = clip;
        characterVoiceSource.volume = soundVolume * (death ? 0.90f : 0.63f);
        characterVoiceSource.Play();
        playingDeathVoice = death;
        characterVoiceEnd = Time.time + clip.length;
    }

    private void StopCharacterVoice()
    {
        if (characterVoiceSource != null)
        {
            characterVoiceSource.Stop();
            characterVoiceSource.clip = null;
        }
        characterVoiceEnd = 0f;
        playingDeathVoice = false;
    }
    private void OnCastleDestroyed() => PlayGameplayCue(completeCastleCollapse);
    private void OnUpperCollapseStarted() => PlayGameplayCue(upperCastleCollapse);
    private void OnButtonClick() => PlayCue(uiSource, buttonClick, uiVoices, Time.unscaledTime);

    private void OnCastleHit(CastleHealth.DamageInfo hit)
    {
        AudioClip clip = hit.RequestedDamage >= 20 ? heavyCastleExplosion
            : hit.RequestedDamage >= 10 ? mediumCastleExplosion : smallCastleExplosion;
        PlayCue(gameplaySource, clip, explosionVoices, Time.time);
    }

    private void OnGameEnded(GameState state)
    {
        StopMusic();
        StopCharacterVoice();
        if (state == GameState.Victory)
            PlayGameplayCue(victory);
        else if (destruction == null || destruction.FinalCollapseComplete)
            PlayGameplayCue(gameOver);
    }

    private void OnFinalCollapseFinished()
    {
        if (gameManager != null && gameManager.CurrentState == GameState.GameOver)
            PlayGameplayCue(gameOver);
    }

    private void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
        musicStarted = false;
    }

    private void ToggleMute()
    {
        IsMuted = !IsMuted;
        ApplyMuteState();
        OnButtonClick();
    }

    private void ApplyMuteState()
    {
        if (musicSource != null) musicSource.mute = IsMuted;
        if (gameplaySource != null) gameplaySource.mute = IsMuted;
        if (uiSource != null) uiSource.mute = IsMuted;
        if (characterVoiceSource != null) characterVoiceSource.mute = IsMuted;
        if (muteLabel != null) muteLabel.text = IsMuted ? "SOUND: OFF" : "SOUND: ON";
    }

    private void PlayGameplayCue(AudioClip clip) => PlayCue(gameplaySource, clip, gameplayVoices, Time.time);
    private void PlayCombatCue(AudioClip clip) => PlayCue(gameplaySource, clip, combatVoices, Time.time);

    private static void PlayCue(AudioSource source, AudioClip clip, float[] voices, float now)
    {
        if (source == null || clip == null)
            return;

        for (int i = 0; i < voices.Length; i++)
        {
            if (voices[i] > now) continue;
            voices[i] = now + clip.length;
            source.PlayOneShot(clip);
            return;
        }
    }
}
