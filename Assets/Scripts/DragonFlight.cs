using UnityEngine;

[DisallowMultipleComponent]
public sealed class DragonFlight : MonoBehaviour
{
    private const float FireSpeed = 7.5f;
    private const float RecoveryDuration = 0.22f;
    private const float FallDuration = 0.56f;

    [SerializeField] private Transform body;
    [SerializeField] private Transform frontWing;
    [SerializeField] private Transform farWing;
    [SerializeField] private Transform tail;
    [SerializeField] private Transform mouth;
    [SerializeField] private SpriteRenderer fire;
    [SerializeField] private Collider2D wingTap;
    [SerializeField] private Collider2D riderTap;
    [SerializeField] private Transform riderPose;
    [SerializeField] private Transform reinsHand;
    [SerializeField] private Transform cape;
    [SerializeField] private SpriteRenderer dragonBody;
    [SerializeField] private Sprite openMouth;
    [SerializeField, Min(0.1f)] private float fireSize = 0.8f;
    [SerializeField, Min(0f)] private float wingbeatsPerSecond = 2f;

    private enum Pose { Cruise, Windup, Fire, Retreat, Fall }

    private Enemy enemy;
    private Pose pose;
    private Vector3 fallOrigin;
    private Vector3 impact;
    private Vector3 firePosition;
    private float phase;
    private float age;
    private float ground;
    private Sprite closedMouth;
    private Vector3 riderRest;
    private Quaternion handRest;
    private float WindupDuration => enemy.Type == EnemyType.Heavy ? 0.38f : 0.26f;

    public Vector3 GroundPosition => new Vector3(transform.position.x, ground, transform.position.z);
    public bool AnimationDone => pose == Pose.Fall ? age >= FallDuration
        : pose == Pose.Retreat && age >= RecoveryDuration;

    internal bool IsExtraHitZone(Collider2D hit) => hit == wingTap || hit == riderTap;
    internal void DisableExtraHitZones()
    {
        wingTap.enabled = false;
        if (riderTap != null)
            riderTap.enabled = false;
    }

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
        if (dragonBody != null)
            closedMouth = dragonBody.sprite;
        if (riderPose != null)
            riderRest = riderPose.localPosition;
        if (reinsHand != null)
            handRest = reinsHand.localRotation;
        fire.enabled = false;
        PhaseFlight(0f);
    }

    internal void SetFlightLane(Collider2D castle)
    {
        ground = castle.bounds.min.y + 0.16f;
    }

    internal static float ApproachX(Bounds castle) => castle.max.x + 1.55f;

    internal void BeginAttack(Bounds castle)
    {
        if (pose != Pose.Cruise || enemy.IsPendingAttack)
            return;
        pose = Pose.Windup;
        age = 0f;
        // Air lanes share the same wall. The highest lane pitches the shot down toward the masonry.
        impact = new Vector3(castle.max.x - 0.12f,
            Mathf.Clamp(transform.position.y - 0.23f, castle.min.y + 0.55f, castle.max.y - 0.18f), transform.position.z);
    }

    internal bool AdvanceAttack(float delta)
    {
        if (pose == Pose.Windup)
        {
            if (enemy.IsPendingAttack)
            {
                fire.enabled = false;
                SetMouth(false);
                pose = Pose.Cruise;
                return true;
            }

            age += delta;
            SetMouth(age >= 0.06f);
            fire.enabled = true;
            PlaceFire(mouth.position, fireSize * Mathf.Lerp(0.16f, 0.53f, age / WindupDuration));
            if (age >= WindupDuration)
            {
                pose = Pose.Fire;
                firePosition = mouth.position;
                PlaceFire(firePosition, fireSize);
                enemy.CommitDragonAttack();
            }
            return true;
        }

        if (pose != Pose.Fire)
            return false;

        firePosition = Vector3.MoveTowards(firePosition, impact, FireSpeed * delta);
        PlaceFire(firePosition, fireSize);
        if ((firePosition - impact).sqrMagnitude < 0.000001f)
        {
            fire.enabled = false;
            SetMouth(false);
            pose = Pose.Retreat;
            age = 0f;
            enemy.NotifyDragonImpact(impact);
        }
        return true;
    }

    private void SetMouth(bool opened)
    {
        if (dragonBody != null && openMouth != null)
            dragonBody.sprite = opened ? openMouth : closedMouth;
    }

    private void PlaceFire(Vector3 position, float scale)
    {
        Vector2 direction = impact - mouth.position;
        fire.transform.SetPositionAndRotation(position,
            Quaternion.Euler(0f, 0f, Mathf.Atan2(-direction.y, -direction.x) * Mathf.Rad2Deg));
        fire.transform.localScale = Vector3.one * scale;
    }

    internal void PlayDefeat()
    {
        pose = Pose.Fall;
        age = 0f;
        fallOrigin = transform.position;
        fire.enabled = false;
        SetMouth(false);
    }

    private void LateUpdate()
    {
        float delta = Time.deltaTime;
        if (delta <= 0f)
            return;

        if (pose == Pose.Fall)
        {
            age = Mathf.Min(age + delta, FallDuration);
            float p = age / FallDuration;
            transform.position = fallOrigin + new Vector3(0.34f * p,
                (ground + 0.48f - fallOrigin.y) * p * p + 0.11f * Mathf.Sin(p * Mathf.PI), 0f);
            transform.localRotation = Turn(Mathf.Lerp(0f, 71f, p));
            frontWing.localRotation = Turn(-30f * p);
            farWing.localRotation = Turn(-43f * p);
            tail.localRotation = Turn(19f * p);
            PoseRider(0.09f * Mathf.Sin(p * Mathf.PI), -22f * Mathf.Sin(p * Mathf.PI),
                -34f * Mathf.Sin(p * Mathf.PI), -28f * p);
            return;
        }

        if (pose == Pose.Retreat)
        {
            age += delta;
            transform.position += (Vector3.right * 1.4f + Vector3.up * 1.1f) * delta;
            body.localScale = Vector3.one * (1f - 0.58f * Mathf.Clamp01(age / RecoveryDuration));
        }

        PhaseFlight(delta);
    }

    private void PhaseFlight(float delta)
    {
        float frequency = enemy.Type == EnemyType.Progressive
            ? Mathf.Lerp(1.45f, 3.65f, Mathf.InverseLerp(1.5f, 5f, enemy.CurrentSpeed))
            : wingbeatsPerSecond;
        phase = Mathf.Repeat(phase + delta * frequency, 1f);
        float wave = phase * Mathf.PI * 2f;
        float beat = Mathf.Sin(wave);
        float charge = pose == Pose.Windup ? Mathf.Clamp01(age / WindupDuration) : 0f;
        body.localPosition = Vector3.up * (0.085f * Mathf.Sin(wave - 0.8f) + charge * 0.07f);
        body.localRotation = Turn(3.5f * Mathf.Sin(wave - 0.55f) - charge * 12f);
        frontWing.localRotation = Turn(11f + 34f * beat);
        farWing.localRotation = Turn(29f + 29f * Mathf.Sin(wave + 0.55f));
        frontWing.localScale = new Vector3(1f, Mathf.Lerp(0.64f, 1f, (beat + 1f) * 0.5f), 1f);
        farWing.localScale = new Vector3(0.86f, Mathf.Lerp(0.52f, 0.88f, (beat + 1f) * 0.5f), 1f);
        tail.localRotation = Turn(12f * Mathf.Sin(wave - 1.1f));
        PoseRider(0.021f * Mathf.Sin(wave - 1f), 2.8f * Mathf.Sin(wave - 1.4f) - 8f * charge,
            3.5f * Mathf.Sin(wave) + 8f * charge, 7f * Mathf.Sin(wave - 0.9f));
    }

    private void PoseRider(float rise, float lean, float hand, float cloth)
    {
        if (riderPose != null)
        {
            riderPose.localPosition = riderRest + Vector3.up * rise;
            riderPose.localRotation = Turn(lean);
        }
        if (reinsHand != null)
            reinsHand.localRotation = handRest * Turn(hand);
        if (cape != null)
            cape.localRotation = Turn(48f + cloth);
    }

    private static Quaternion Turn(float degrees) => Quaternion.Euler(0f, 0f, degrees);
}
