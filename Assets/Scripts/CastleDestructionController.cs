using System;
using UnityEngine;

public sealed class CastleDestructionController : MonoBehaviour
{
    private const int ScarCapacity = 24;
    private const float UpperDuration = 1.16f;
    private const float FinalDuration = 1.82f;

    [SerializeField] private CastleHealth castleHealth;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GamePresentation presentation;
    [SerializeField] private Transform turretMount;
    [Header("Structure")]
    [SerializeField] private Transform upperStructure;
    [SerializeField] private Transform[] upperPieces;
    [SerializeField] private Transform[] remainingSections;
    [SerializeField] private SpriteRenderer lowerArt;
    [SerializeField] private SpriteRenderer platformArt;
    [Header("Damage")]
    [SerializeField] private GameObject minorCracks;
    [SerializeField] private GameObject mediumCracks;
    [SerializeField] private GameObject upperFractures;
    [SerializeField] private GameObject brokenUpper;
    [SerializeField] private GameObject upperRubble;
    [SerializeField] private GameObject severeCracks;
    [SerializeField] private GameObject brokenGate;
    [SerializeField] private GameObject finalRubble;
    [SerializeField] private Transform impactMarks;
    [SerializeField] private Sprite impactMarkSprite;

    private struct RestPose
    {
        public readonly Transform Part;
        private readonly Vector3 position;
        private readonly Vector3 scale;
        private readonly Quaternion rotation;

        public RestPose(Transform part)
        {
            Part = part;
            position = part.localPosition;
            scale = part.localScale;
            rotation = part.localRotation;
        }

        public void Apply(Vector2 offset, float lean, float squish)
        {
            Part.localPosition = position + (Vector3)offset;
            Part.localRotation = rotation * Quaternion.Euler(0f, 0f, lean);
            Part.localScale = Vector3.Scale(scale, new Vector3(1f, squish, 1f));
        }

        public void Restore()
        {
            Apply(Vector2.zero, 0f, 1f);
            Part.gameObject.SetActive(true);
        }
    }

    private RestPose[] upperPoses;
    private RestPose[] finalPoses;
    private SpriteRenderer[] turretArt;
    private readonly SpriteRenderer[] scars = new SpriteRenderer[ScarCapacity];
    private int nextScar;
    private float upperAge;
    private float finalAge;
    private float flashRemaining;
    private float flashStrength;
    private SpriteRenderer flashedSection;
    private Color restTint;
    private bool upperStarted;
    private bool finalStarted;
    private int finalDustWaves;
    private float criticalDustTimer;

    public int Stage { get; private set; }
    public bool IsUpperCollapsing => upperStarted && !UpperCollapsed;
    public bool UpperCollapsed { get; private set; }
    public bool IsFinalCollapsing => finalStarted && !FinalCollapseComplete;
    public bool FinalCollapseComplete { get; private set; }

    public event Action UpperCollapseStarted;
    public event Action FinalCollapseFinished;

    private void Awake()
    {
        upperPoses = CachePoses(upperPieces);
        finalPoses = CachePoses(remainingSections);
        turretArt = turretMount.GetComponentsInChildren<SpriteRenderer>(true);
        for (int i = 0; i < scars.Length; i++)
        {
            var mark = new GameObject("Pooled Impact Mark");
            mark.transform.SetParent(impactMarks, false);
            var renderer = mark.AddComponent<SpriteRenderer>();
            renderer.sprite = impactMarkSprite;
            renderer.sharedMaterial = lowerArt.sharedMaterial;
            renderer.sortingLayerID = lowerArt.sortingLayerID;
            renderer.sortingOrder = lowerArt.sortingOrder + 4;
            mark.SetActive(false);
            scars[i] = renderer;
        }
    }

    private static RestPose[] CachePoses(Transform[] sections)
    {
        var poses = new RestPose[sections.Length];
        for (int i = 0; i < sections.Length; i++)
            poses[i] = new RestPose(sections[i]);
        return poses;
    }

    private void OnEnable()
    {
        castleHealth.DamageTaken += OnDamage;
        gameManager.GameStateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        castleHealth.DamageTaken -= OnDamage;
        gameManager.GameStateChanged -= OnStateChanged;
    }

    private void OnDamage(CastleHealth.DamageInfo hit)
    {
        int hp = hit.RemainingHealth;
        Stage = hp == 0 ? 5 : hp <= 25 ? 4 : hp <= 50 ? 3 : hp <= 75 ? 2 : hp < castleHealth.MaximumHealth ? 1 : 0;
        minorCracks.SetActive(Stage >= 1);
        mediumCracks.SetActive(Stage >= 2);
        upperFractures.SetActive(Stage >= 3);
        severeCracks.SetActive(Stage >= 4);
        brokenGate.SetActive(Stage >= 4);

        Vector3 local = transform.InverseTransformPoint(hit.WorldPosition);
        bool isHighHit = local.y > 2.1f;
        local.x = Mathf.Clamp(local.x > 0.5f ? local.x - 0.30f : 1.1f, 0.82f, 1.30f);
        local.y = Mathf.Clamp(local.y, 0.33f, 2.27f);
        Vector3 impact = transform.TransformPoint(local);
        PlaceScar(impact, hit.AppliedDamage);
        Flash(isHighHit ? platformArt : lowerArt, hit.AppliedDamage);
        presentation.PlayStoneImpact(impact, hit.RequestedDamage);

        if (hp == 0)
            BeginFinalCollapse();
        else if (hp <= 50 && !upperStarted)
            BeginUpperCollapse();
    }

    private void PlaceScar(Vector3 point, int damage)
    {
        int index = nextScar;
        SpriteRenderer mark = scars[index];
        nextScar = (index + 1) % scars.Length;
        float stoneRowOffset = ((index * 7 % 11) - 5) * 0.021f;
        mark.transform.position = point + new Vector3(-Mathf.Abs(stoneRowOffset), stoneRowOffset, 0f);
        mark.transform.localRotation = Quaternion.Euler(0f, 0f, (index * 47 % 65) - 32);
        mark.transform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1.3f, damage / 20f);
        mark.gameObject.SetActive(true);
    }

    private void Flash(SpriteRenderer section, int damage)
    {
        ClearFlash();
        flashedSection = section;
        restTint = section.color;
        flashRemaining = 0.20f;
        flashStrength = Mathf.Lerp(0.65f, 1f, damage / 20f);
        SetFlash();
    }

    private void SetFlash()
    {
        flashedSection.color = Color.Lerp(restTint, new Color(1f, 0.59f, 0.44f), flashStrength * (flashRemaining / 0.20f));
    }

    private void ClearFlash()
    {
        if (flashedSection != null)
            flashedSection.color = restTint;
        flashedSection = null;
        flashRemaining = 0f;
    }

    private void BeginUpperCollapse()
    {
        upperStarted = true;
        presentation.PlayMasonryFall(transform.position + new Vector3(-1.91f, 3.94f), false);
        UpperCollapseStarted?.Invoke();
    }

    private void BeginFinalCollapse()
    {
        if (finalStarted)
            return;

        finalStarted = true;
        if (IsUpperCollapsing)
            FinishUpperCollapse();
        presentation.PlayMasonryFall(transform.position + new Vector3(-0.50f, 2.32f), true);
    }

    private void Update()
    {
        float delta = Time.deltaTime;
        if (Time.timeScale <= 0f || delta <= 0f)
            return;

        if (flashRemaining > 0f)
        {
            flashRemaining = Mathf.Max(0f, flashRemaining - delta);
            SetFlash();
        }

        if (IsUpperCollapsing)
            UpdateUpperCollapse(delta);
        if (IsFinalCollapsing)
            UpdateFinalCollapse(delta);

        if (Stage == 4 && gameManager.IsGameplayActive)
        {
            criticalDustTimer -= delta;
            if (criticalDustTimer <= 0f)
            {
                criticalDustTimer = 3.1f;
                presentation.PlaySettlingDust(transform.position + new Vector3(0.48f, 0.74f));
            }
        }
    }

    private void UpdateUpperCollapse(float delta)
    {
        upperAge += delta;
        for (int i = 0; i < upperPoses.Length; i++)
        {
            float progress = Mathf.Clamp01((upperAge - i * 0.035f) / (UpperDuration - 0.08f));
            float fall = progress * progress;
            float shake = Mathf.Sin(upperAge * 41f) * 0.045f * (1f - fall);
            float drift = (i % 2 == 0 ? 0.24f : -0.10f) * progress;
            upperPoses[i].Apply(new Vector2(shake + drift, -3.45f * fall), (i % 2 == 0 ? -42f : 25f) * fall,
                Mathf.Lerp(1f, 0.45f, fall));
        }

        if (upperAge >= UpperDuration)
            FinishUpperCollapse();
    }

    private void FinishUpperCollapse()
    {
        UpperCollapsed = true;
        upperStructure.gameObject.SetActive(false);
        brokenUpper.SetActive(true);
        upperRubble.SetActive(true);
        presentation.PlayMasonryFall(transform.position + new Vector3(-1.84f, 0.28f), false);
    }

    private void UpdateFinalCollapse(float delta)
    {
        finalAge += delta;
        for (int i = 0; i < finalPoses.Length; i++)
        {
            var pose = finalPoses[i];
            if (!pose.Part.gameObject.activeSelf)
                continue;

            float delay = i == 3 ? 0.32f : i * 0.067f;
            float progress = Mathf.Clamp01((finalAge - delay) / 1.12f);
            float fall = progress * progress;
            float direction = i % 2 == 0 ? -1f : 1f;
            pose.Apply(new Vector2(direction * 0.40f * fall, -(0.48f + i * 0.32f) * fall),
                direction * (7f + i * 4f) * fall, Mathf.Lerp(1f, 0.29f, fall));
            if (progress >= 1f)
                pose.Part.gameObject.SetActive(false);
        }

        if (finalDustWaves == 0 && finalAge >= 0.42f)
        {
            finalDustWaves++;
            SetTurretVisible(false);
            presentation.PlayMasonryFall(transform.position + new Vector3(0.43f, 1.57f), true);
        }

        if (finalDustWaves == 1 && finalAge >= 0.93f)
        {
            finalDustWaves++;
            upperRubble.SetActive(false);
            finalRubble.SetActive(true);
            presentation.PlayMasonryFall(transform.position + new Vector3(-0.64f, 0.28f), true);
        }

        if (finalAge < FinalDuration)
            return;

        FinalCollapseComplete = true;
        FinalCollapseFinished?.Invoke();
    }

    private void SetTurretVisible(bool visible)
    {
        foreach (var renderer in turretArt)
            renderer.forceRenderingOff = !visible;
    }

    private void OnStateChanged(GameState state)
    {
        if (state != GameState.Countdown)
            return;

        ClearFlash();
        Stage = 0;
        upperAge = finalAge = 0f;
        upperStarted = finalStarted = false;
        UpperCollapsed = FinalCollapseComplete = false;
        finalDustWaves = nextScar = 0;
        criticalDustTimer = 0f;
        foreach (var pose in finalPoses)
            pose.Restore();
        foreach (var pose in upperPoses)
            pose.Restore();
        foreach (var mark in scars)
            mark.gameObject.SetActive(false);

        minorCracks.SetActive(false);
        mediumCracks.SetActive(false);
        upperFractures.SetActive(false);
        brokenUpper.SetActive(false);
        upperRubble.SetActive(false);
        severeCracks.SetActive(false);
        brokenGate.SetActive(false);
        finalRubble.SetActive(false);
        SetTurretVisible(true);
    }
}
