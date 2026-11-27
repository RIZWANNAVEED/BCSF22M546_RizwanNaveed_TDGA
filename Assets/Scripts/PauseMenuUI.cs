using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;

    private InputAction escapeKey;

    private void OnEnable()
    {
        if (gameManager != null)
            gameManager.GameStateChanged += Refresh;
        if (pauseButton != null)
            pauseButton.onClick.AddListener(RequestPause);
        if (resumeButton != null)
            resumeButton.onClick.AddListener(RequestResume);
        if (restartButton != null)
            restartButton.onClick.AddListener(RequestRestart);

        escapeKey = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/escape");
        escapeKey.performed += TogglePause;
        escapeKey.Enable();
        Refresh(gameManager != null ? gameManager.CurrentState : GameState.Countdown);
    }

    private void OnDisable()
    {
        if (gameManager != null)
            gameManager.GameStateChanged -= Refresh;
        if (pauseButton != null)
            pauseButton.onClick.RemoveListener(RequestPause);
        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(RequestResume);
        if (restartButton != null)
            restartButton.onClick.RemoveListener(RequestRestart);

        if (escapeKey != null)
        {
            escapeKey.performed -= TogglePause;
            escapeKey.Dispose();
            escapeKey = null;
        }
    }

    private void Refresh(GameState state)
    {
        if (pauseButton != null)
            pauseButton.interactable = state == GameState.Playing;
        if (pauseMenu != null)
            pauseMenu.SetActive(state == GameState.Paused);
    }

    private void RequestPause()
    {
        if (gameManager != null)
            gameManager.PauseGame();
    }

    private void RequestResume()
    {
        if (gameManager != null)
            gameManager.ResumeGame();
    }

    private void RequestRestart()
    {
        if (gameManager != null)
            gameManager.RestartGame();
    }

    private void TogglePause(InputAction.CallbackContext context)
    {
        if (gameManager != null && gameManager.CurrentState == GameState.Paused)
            RequestResume();
        else
            RequestPause();
    }
}
