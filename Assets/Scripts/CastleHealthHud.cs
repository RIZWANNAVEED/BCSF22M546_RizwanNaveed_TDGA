using UnityEngine;
using UnityEngine.UI;

public sealed class CastleHealthHud : MonoBehaviour
{
    [SerializeField] private CastleHealth castleHealth;
    [SerializeField] private Text healthText;
    [SerializeField] private Image healthFill;
    [SerializeField] private Color healthyColor = new Color32(131, 173, 127, 255);
    [SerializeField] private Color warningColor = new Color32(232, 180, 82, 255);
    [SerializeField] private Color criticalColor = new Color32(216, 84, 81, 255);

    private float fullWidth;

    private void Awake()
    {
        if (healthFill != null)
            fullWidth = healthFill.rectTransform.sizeDelta.x;
    }

    private void OnEnable()
    {
        if (castleHealth == null)
            return;

        castleHealth.HealthChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (castleHealth != null)
            castleHealth.HealthChanged -= Refresh;
    }

    private void Refresh()
    {
        if (healthText != null)
            healthText.text = $"HP: {castleHealth.CurrentHealth}";

        if (healthFill == null)
            return;

        float fraction = castleHealth.NormalizedHealth;
        RectTransform fillRect = healthFill.rectTransform;
        fillRect.sizeDelta = new Vector2(fullWidth * fraction, fillRect.sizeDelta.y);
        healthFill.color = fraction > 0.5f ? healthyColor : fraction > 0.25f ? warningColor : criticalColor;
    }
}
