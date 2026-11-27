using UnityEngine;

public sealed class GamePresentation : MonoBehaviour
{
    private const int Capacity = 56;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TurretController cannon;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private CastleHealth castleHealth;
    [SerializeField] private SpriteRenderer castleArt;
    [SerializeField] private RectTransform countdownArt;
    [SerializeField] private Sprite spark;
    [SerializeField] private Sprite muzzleFlare;
    [SerializeField] private Sprite smokePuff;

    private struct Fragment
    {
        public SpriteRenderer Sprite;
        public Vector2 Velocity;
        public Color Color;
        public float Lifetime;
        public float Remaining;
        public float Expansion;
    }

    private readonly Fragment[] fragments = new Fragment[Capacity];
    private readonly System.Random random = new System.Random();
    private int nextSlot;
    private float flash;
    private float pop;
    private int lastNumber;
    private Color castleColor;
    public int ActiveFragments { get; private set; }

    private void Awake()
    {
        if (castleArt != null)
            castleColor = castleArt.color;
        for (int i = 0; i < Capacity; i++)
        {
            var item = new GameObject("Pooled Spark");
            item.transform.SetParent(transform, false);
            var renderer = item.AddComponent<SpriteRenderer>();
            renderer.sprite = spark;
            renderer.sortingLayerName = "Structures";
            renderer.sortingOrder = 70;
            fragments[i].Sprite = renderer;
            item.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (cannon != null) cannon.CannonFired += OnCannonFired;
        if (enemySpawner != null) enemySpawner.EnemyDefeatedByPlayer += OnImpact;
        if (castleHealth != null) castleHealth.DamageTaken += OnCastleHit;
        if (gameManager == null) return;
        gameManager.CountdownChanged += OnCountdown;
        gameManager.GameStarted += Pop;
        gameManager.GameStateChanged += OnStateChanged;
        gameManager.GameEnded += OnGameEnded;
    }

    private void OnDisable()
    {
        if (cannon != null) cannon.CannonFired -= OnCannonFired;
        if (enemySpawner != null) enemySpawner.EnemyDefeatedByPlayer -= OnImpact;
        if (castleHealth != null) castleHealth.DamageTaken -= OnCastleHit;
        if (gameManager == null) return;
        gameManager.CountdownChanged -= OnCountdown;
        gameManager.GameStarted -= Pop;
        gameManager.GameStateChanged -= OnStateChanged;
        gameManager.GameEnded -= OnGameEnded;
    }

    private void Update()
    {
        float delta = Time.deltaTime;
        if (Time.timeScale <= 0f || delta <= 0f)
            return;

        if (flash > 0f)
        {
            flash = Mathf.Max(0f, flash - delta);
            if (castleArt != null)
                castleArt.color = Color.Lerp(castleColor, new Color(1f, 0.67f, 0.61f), flash / 0.22f);
        }
        if (pop > 0f)
        {
            pop = Mathf.Max(0f, pop - delta);
            if (countdownArt != null)
                countdownArt.localScale = Vector3.one * (1f + 0.17f * pop / 0.24f);
        }
        if (ActiveFragments == 0)
            return;

        for (int i = 0; i < fragments.Length; i++)
        {
            ref Fragment fragment = ref fragments[i];
            if (fragment.Remaining <= 0f)
                continue;

            fragment.Remaining -= delta;
            if (fragment.Remaining <= 0f)
            {
                fragment.Sprite.gameObject.SetActive(false);
                ActiveFragments--;
                continue;
            }

            fragment.Velocity.y -= 1.9f * delta;
            fragment.Sprite.transform.position += (Vector3)(fragment.Velocity * delta);
            fragment.Sprite.transform.localScale += Vector3.one * (fragment.Expansion * delta);
            Color faded = fragment.Color;
            faded.a *= Mathf.Clamp01(fragment.Remaining / (fragment.Lifetime * 0.65f));
            fragment.Sprite.color = faded;
        }
    }

    private void OnCountdown(float time)
    {
        int number = Mathf.CeilToInt(time);
        if (number > 0 && number != lastNumber)
            Pop();
        lastNumber = number;
    }

    private void Pop()
    {
        pop = 0.24f;
        if (countdownArt != null)
            countdownArt.localScale = Vector3.one * 1.17f;
    }

    private void OnStateChanged(GameState state)
    {
        if (state != GameState.Countdown)
            return;

        flash = 0f;
        if (castleArt != null)
            castleArt.color = castleColor;
        for (int i = 0; i < fragments.Length; i++)
        {
            fragments[i].Remaining = 0f;
            fragments[i].Sprite.gameObject.SetActive(false);
        }
        ActiveFragments = 0;
        nextSlot = 0;
    }

    private void OnCannonFired(Vector3 muzzle, Vector2 direction)
    {
        float heading = Mathf.Atan2(direction.y, direction.x);
        AddFragment(muzzle + (Vector3)direction * 0.14f, muzzleFlare, Color.white, 0.14f, 0.63f, heading, 0.35f, 1.15f);
        for (int i = 0; i < 4; i++)
            AddFragment(muzzle, smokePuff, new Color32(218, 210, 184, 184), 0.43f, 0.24f,
                heading + ((float)random.NextDouble() - 0.5f) * 1.8f, 0.65f + i * 0.16f, 0.85f);
        Burst(muzzle, new Color32(255, 202, 104, 255), 5, 0.24f, 0.13f, 1.6f);
    }

    private void OnImpact(Enemy enemy)
    {
        // Terminal settlement credits accepted attacks without fabricating late impacts.
        if (gameManager == null || !gameManager.IsGameplayActive)
            return;

        EnemyType type = enemy.Type;
        Vector3 position = enemy.transform.position;
        Color color = type == EnemyType.Fast ? new Color32(195, 231, 126, 255) :
            type == EnemyType.Heavy ? new Color32(240, 128, 107, 255) : new Color32(210, 174, 247, 255);
        AddFragment(position, muzzleFlare, new Color32(255, 229, 182, 255), 0.16f, 0.48f, 0.76f, 0f, 1.6f);
        AddFragment(position, smokePuff, color, 0.34f, 0.28f, 1.6f, 0.29f, 2.15f);
        Burst(position, color, 13, 0.46f, 0.15f, 2.3f);
    }

    private void OnCastleHit(CastleHealth.DamageInfo damage)
    {
        flash = 0.22f;
        Burst(damage.WorldPosition, new Color32(250, 166, 103, 255), damage.RemainingHealth == 0 ? 15 : 10,
            0.53f, 0.16f, 1.6f);
    }

    private void OnGameEnded(GameState state)
    {
        if (state == GameState.Victory && castleArt != null)
            Burst(castleArt.bounds.center + Vector3.up * 1.2f, new Color32(255, 211, 112, 255), 24, 0.83f, 0.16f, 2.2f);
    }

    private void Burst(Vector3 position, Color color, int count, float life, float size, float speed)
    {
        for (int i = 0; i < count; i++)
        {
            float heading = (float)random.NextDouble() * Mathf.PI * 2f;
            float velocity = speed * (0.4f + (float)random.NextDouble() * 0.8f);
            AddFragment(position, spark, color, life * (0.75f + (float)random.NextDouble() * 0.48f),
                size * (0.5f + (float)random.NextDouble()), heading, velocity, 0f);
        }
    }

    private void AddFragment(Vector3 position, Sprite sprite, Color color, float life, float size, float heading,
        float speed, float expansion)
    {
        if (sprite == null)
            return;

        ref Fragment particle = ref fragments[nextSlot];
        nextSlot = (nextSlot + 1) % Capacity;
        if (particle.Remaining <= 0f)
            ActiveFragments++;

        particle.Velocity = new Vector2(Mathf.Cos(heading), Mathf.Sin(heading)) * speed;
        particle.Color = color;
        particle.Remaining = particle.Lifetime = life;
        particle.Expansion = expansion;
        particle.Sprite.sprite = sprite;
        particle.Sprite.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, heading * Mathf.Rad2Deg));
        particle.Sprite.transform.localScale = Vector3.one * size;
        particle.Sprite.color = color;
        particle.Sprite.gameObject.SetActive(true);
    }
}
