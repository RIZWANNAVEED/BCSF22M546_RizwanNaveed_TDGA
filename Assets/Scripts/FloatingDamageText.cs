using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public sealed class FloatingDamageText : MonoBehaviour
{
    [SerializeField] private Text damageLabel;
    [SerializeField, Min(0.01f)] private float animationDuration = 1f;
    [SerializeField, Min(0f)] private float upwardDistance = 0.8f;
    [SerializeField, Min(0f)] private float initialScaleMultiplier = 1.2f;
    [SerializeField, Min(0f)] private float finalScaleMultiplier = 1f;
    [SerializeField, Range(0f, 1f)] private float initialOpacity = 1f;
    [SerializeField, Range(0f, 1f)] private float finalOpacity = 0f;

    private CanvasGroup canvasGroup;
    private Vector3 prefabScale;
    private Vector3 startPosition;
    private double startedAt;
    private bool animating;

    internal event Action<FloatingDamageText> Removed;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        prefabScale = transform.localScale;
    }

    public void Initialize(int actualDamage)
    {
        if (actualDamage <= 0 || damageLabel == null)
        {
            Destroy(gameObject);
            return;
        }

        damageLabel.text = $"-{actualDamage}";
        startPosition = transform.position;
        startedAt = Time.timeAsDouble;
        animating = true;
        ApplyFrame(0f);
    }

    private void Update()
    {
        if (!animating || Time.timeScale <= 0f)
            return;

        float duration = Mathf.Max(0.01f, animationDuration);
        float progress = Mathf.Clamp01((float)((Time.timeAsDouble - startedAt) / duration));
        ApplyFrame(progress);
        if (progress >= 1f)
        {
            animating = false;
            Destroy(gameObject);
        }
    }

    private void ApplyFrame(float progress)
    {
        float easeOut = progress * (2f - progress);
        transform.position = startPosition + Vector3.up * (upwardDistance * easeOut);
        transform.localScale = prefabScale * Mathf.Lerp(initialScaleMultiplier, finalScaleMultiplier, easeOut);
        canvasGroup.alpha = Mathf.Lerp(initialOpacity, finalOpacity, progress);
    }

    private void OnDestroy()
    {
        Removed?.Invoke(this);
    }
}
