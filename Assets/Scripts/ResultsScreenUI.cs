using UnityEngine;
using UnityEngine.UI;

public sealed class ResultsScreenUI : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private CastleDestructionController destruction;
    [SerializeField] private GameObject resultsScreen;
    [SerializeField] private Text resultTitle;
    [SerializeField] private Text resultMessage;
    [SerializeField] private Graphic accentLine;
    [SerializeField] private Text survivalTimeText;
    [SerializeField] private Text castleHealthText;
    [SerializeField] private Text totalKillsText;
    [SerializeField] private Text fastKillsText;
    [SerializeField] private Text heavyKillsText;
    [SerializeField] private Text progressiveKillsText;
    [SerializeField] private Text enemiesReachedText;
    [SerializeField] private Text damageTakenText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Text restartButtonText;

    [Header("Presentation")]
    [SerializeField] private Color victoryAccent = new Color32(233, 201, 113, 255);
    [SerializeField] private Color gameOverAccent = new Color32(246, 129, 122, 255);
    [SerializeField] private Color gameOverButtonColor = new Color32(152, 59, 62, 255);
    [SerializeField] private Color lightText = new Color32(248, 235, 214, 255);
    [SerializeField] private Color darkText = new Color32(29, 46, 59, 255);

    private bool gameOverPending;

    private void OnEnable()
    {
        HideScreen();
        if (restartButton != null)
            restartButton.onClick.AddListener(Restart);
        if (destruction != null)
            destruction.FinalCollapseFinished += OnFinalCollapseFinished;
        if (gameManager == null)
            return;

        gameManager.GameStateChanged += OnStateChanged;
        gameManager.GameEnded += OnGameEnded;
        if (gameManager.FinalResults.HasValue)
            OnGameEnded(gameManager.CurrentState);
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.GameStateChanged -= OnStateChanged;
            gameManager.GameEnded -= OnGameEnded;
        }

        if (restartButton != null)
            restartButton.onClick.RemoveListener(Restart);
        if (destruction != null)
            destruction.FinalCollapseFinished -= OnFinalCollapseFinished;
        HideScreen();
    }

    private void OnFinalCollapseFinished()
    {
        if (!gameOverPending)
            return;

        gameOverPending = false;
        if (gameManager != null && gameManager.CurrentState == GameState.GameOver)
            ShowScreen();
    }

    private void OnStateChanged(GameState state)
    {
        if (state != GameState.Victory && state != GameState.GameOver)
            HideScreen();
    }

    private void OnGameEnded(GameState state)
    {
        if (gameManager.CurrentState != state || !gameManager.FinalResults.HasValue)
            return;

        Populate(gameManager.FinalResults.Value);
        if (state == GameState.GameOver && destruction != null && !destruction.FinalCollapseComplete)
            gameOverPending = true;
        else
            ShowScreen();
    }

    private void Populate(FinalSessionResults results)
    {
        bool victory = results.Result == GameState.Victory;
        Color accent = victory ? victoryAccent : gameOverAccent;
        int duration = Mathf.CeilToInt(results.ConfiguredDuration);
        int survived = victory ? duration : Mathf.Clamp(Mathf.FloorToInt(results.ElapsedSeconds), 0, duration);

        SetLabel(resultTitle, victory ? "VICTORY!" : "GAME OVER");
        SetLabel(resultMessage, victory ? "You successfully defended the castle!" : "Your castle was destroyed!");
        SetLabel(survivalTimeText, $"Survival Time: {survived} / {duration} sec");
        SetLabel(castleHealthText, $"Castle Health: {results.CastleHealthRemaining} / {results.CastleHealthMaximum} HP");
        SetLabel(totalKillsText, $"Total Enemies Killed: {results.TotalKills}");
        SetLabel(fastKillsText, $"Fast Enemies: {results.FastKills}");
        SetLabel(heavyKillsText, $"Heavy Enemies: {results.HeavyKills}");
        SetLabel(progressiveKillsText, $"Progressive Enemies: {results.ProgressiveKills}");
        SetLabel(enemiesReachedText, $"Enemies Reached Castle: {results.TotalArrivals}");
        SetLabel(damageTakenText, $"Total Damage Taken: {results.TotalDamageTaken} HP");
        SetLabel(restartButtonText, victory ? "PLAY AGAIN" : "TRY AGAIN");

        if (resultTitle != null)
            resultTitle.color = accent;
        if (accentLine != null)
            accentLine.color = accent;
        if (castleHealthText != null)
            castleHealthText.color = victory ? new Color32(179, 224, 170, 255) : lightText;
        if (restartButton != null && restartButton.targetGraphic != null)
            restartButton.targetGraphic.color = victory ? victoryAccent : gameOverButtonColor;
        if (restartButtonText != null)
            restartButtonText.color = victory ? darkText : lightText;
    }

    private static void SetLabel(Text label, string value)
    {
        if (label != null)
            label.text = value;
    }

    private void HideScreen()
    {
        gameOverPending = false;
        if (resultsScreen != null)
            resultsScreen.SetActive(false);
    }

    private void ShowScreen()
    {
        if (resultsScreen != null)
            resultsScreen.SetActive(true);
    }

    private void Restart()
    {
        if (gameManager != null && gameManager.FinalResults.HasValue)
            gameManager.RestartGame();
    }
}
