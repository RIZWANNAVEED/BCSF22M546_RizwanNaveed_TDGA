using UnityEngine;
using UnityEngine.UI;

public sealed class GameplayHud : MonoBehaviour
{
    [SerializeField] private Text timerText;
    [SerializeField] private Text countdownText;
    [SerializeField] private GameObject countdownDisplay;
    [SerializeField] private Color timerColor = new Color32(248, 235, 214, 255);
    [SerializeField] private Color timerWarningColor = new Color32(246, 88, 80, 255);

    private int lastTimerSeconds = -1;
    private bool lastTimerWarning;
    private int lastCountdownNumber = -1;

    public void ShowGameplayTime(float remainingTime, bool allowWarning)
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(Mathf.Max(0f, remainingTime));
        bool warning = allowWarning && remainingTime <= 10f;
        if (seconds == lastTimerSeconds && warning == lastTimerWarning)
            return;

        timerText.text = seconds.ToString();
        timerText.color = warning ? timerWarningColor : timerColor;
        lastTimerSeconds = seconds;
        lastTimerWarning = warning;
    }

    public void ShowCountdown(int number)
    {
        if (countdownText != null && number != lastCountdownNumber)
        {
            countdownText.text = number.ToString();
            lastCountdownNumber = number;
        }

        if (countdownDisplay != null && !countdownDisplay.activeSelf)
            countdownDisplay.SetActive(true);
    }

    public void ShowStartMessage()
    {
        lastCountdownNumber = -1;
        if (countdownText != null)
            countdownText.text = "START!";
        if (countdownDisplay != null)
            countdownDisplay.SetActive(true);
    }

    public void HideCountdown()
    {
        if (countdownDisplay != null)
            countdownDisplay.SetActive(false);
    }
}
