using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public sealed class MenuReveal : MonoBehaviour
{
    [SerializeField] private RectTransform title;
    private CanvasGroup group;
    private float shownAt;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        shownAt = Time.unscaledTime;
        Show(0f);
    }

    private void Update()
    {
        if (group.alpha < 1f)
            Show(Mathf.Clamp01((Time.unscaledTime - shownAt) / 0.22f));
    }

    private void Show(float progress)
    {
        float eased = progress * (2f - progress);
        group.alpha = Mathf.Lerp(0.66f, 1f, eased);
        if (title != null)
            title.localScale = Vector3.one * Mathf.Lerp(0.94f, 1f, eased);
    }
}
