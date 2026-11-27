using System.Collections.Generic;
using UnityEngine;

public sealed class FloatingDamageTextManager : MonoBehaviour
{
    private const float HorizontalJitter = 0.2f;
    private const float LabelWidth = 1f;
    private const float RowSpacing = 0.55f;
    private const int ExtraRows = 3;

    [SerializeField] private CastleHealth castleHealth;
    [SerializeField] private FloatingDamageText damageTextPrefab;
    [SerializeField] private Transform damageTextsRoot;
    [SerializeField, Min(0f)] private float verticalOffset = 1.15f;
    [SerializeField, Min(1)] private int maximumActiveIndicators = 20;

    private readonly List<FloatingDamageText> activeTexts = new List<FloatingDamageText>();
    private readonly System.Random jitterRandom = new System.Random();

    public int ActiveIndicatorCount => activeTexts.Count;

    private void OnEnable()
    {
        if (castleHealth != null)
            castleHealth.DamageTaken += ShowDamage;
    }

    private void OnDisable()
    {
        if (castleHealth != null)
            castleHealth.DamageTaken -= ShowDamage;
    }

    private void OnDestroy()
    {
        ClearAllDamageTexts();
    }

    public void ClearAllDamageTexts()
    {
        foreach (FloatingDamageText text in activeTexts)
            DestroyIndicator(text);

        activeTexts.Clear();
    }

    private void ShowDamage(CastleHealth.DamageInfo damage)
    {
        if (damage.AppliedDamage <= 0 || damageTextPrefab == null || damageTextsRoot == null ||
            !damageTextsRoot.gameObject.activeInHierarchy)
            return;

        // Keep new hits visible at capacity, including the final hit that destroys the castle.
        int limit = Mathf.Max(1, maximumActiveIndicators);
        while (activeTexts.Count >= limit)
        {
            FloatingDamageText oldest = activeTexts[0];
            activeTexts.RemoveAt(0);
            DestroyIndicator(oldest);
        }

        Vector3 position = ChoosePosition(damage.WorldPosition);
        FloatingDamageText text = Instantiate(damageTextPrefab, position, Quaternion.identity, damageTextsRoot);
        activeTexts.Add(text);
        text.Removed += ForgetIndicator;
        text.Initialize(damage.AppliedDamage);
    }

    private Vector3 ChoosePosition(Vector3 impact)
    {
        float jitter = ((float)jitterRandom.NextDouble() * 2f - 1f) * HorizontalJitter;
        Vector3 position = impact + new Vector3(jitter, verticalOffset, 0f);
        for (int row = 0; row < ExtraRows && OverlapsLabel(position); row++)
            position.y += RowSpacing;

        return position;
    }

    private bool OverlapsLabel(Vector3 position)
    {
        foreach (FloatingDamageText text in activeTexts)
        {
            Vector3 gap = text.transform.position - position;
            if (Mathf.Abs(gap.x) < LabelWidth && Mathf.Abs(gap.y) < RowSpacing - 0.001f)
                return true;
        }

        return false;
    }

    private void ForgetIndicator(FloatingDamageText text)
    {
        activeTexts.Remove(text);
    }

    private void DestroyIndicator(FloatingDamageText text)
    {
        if (text == null)
            return;

        text.Removed -= ForgetIndicator;
        text.gameObject.SetActive(false);
        Destroy(text.gameObject);
    }
}
