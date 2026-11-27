using System;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public sealed class Enemy : MonoBehaviour
{
    private const float CastleContactClearance = 0.0001f;

    [SerializeField] private EnemyType enemyType;
    [SerializeField, Min(0f)] private float initialSpeed;
    [SerializeField, Min(0)] private int castleDamage;
    [SerializeField, Min(0f)] private float acceleration;
    [SerializeField, Min(0f)] private float maximumSpeed;
    [SerializeField] private Collider2D castleTarget;
    [SerializeField] private Collider2D tapTarget;
    [SerializeField] private Transform shotTarget;
    [SerializeField] private EnemyVisualMotion visualMotion;
    [SerializeField] private DragonFlight dragonFlight;

    private CircleCollider2D bodyCollider;

    public EnemyType Type => enemyType;
    public int CastleDamage => castleDamage;
    public Collider2D CastleTarget => castleTarget;
    public float CurrentSpeed { get; private set; }
    public bool HasArrived { get; private set; }
    public bool IsDefeated { get; private set; }
    public bool IsPendingAttack { get; private set; }
    public bool MovementEnabled { get; set; } = true;
    public Vector3 ShotTarget => shotTarget != null ? shotTarget.position : transform.position;
    public Vector3 FeetPosition => dragonFlight != null ? dragonFlight.GroundPosition
        : visualMotion != null ? visualMotion.transform.position : transform.position;
    public Vector3 CastleImpactPosition { get; private set; }
    internal bool IsFlyingDragon => dragonFlight != null;
    internal bool RemovalAnimationDone => dragonFlight != null ? dragonFlight.AnimationDone
        : visualMotion == null || visualMotion.DefeatAnimationDone;

    public event Action<Enemy> Arrived;
    internal event Action FireLaunched;

    private void Awake()
    {
        bodyCollider = GetComponent<CircleCollider2D>();
        Initialize(castleTarget);
    }

    // Prefab instances receive the scene's castle collider from their caller.
    public void Initialize(Collider2D target)
    {
        if (IsDefeated)
            return;

        castleTarget = target;
        HasArrived = false;
        IsPendingAttack = false;
        CurrentSpeed = enemyType == EnemyType.Progressive
            ? Mathf.Min(initialSpeed, maximumSpeed)
            : initialSpeed;
        visualMotion?.GroundAtLane();
        if (dragonFlight != null && target != null)
            dragonFlight.SetFlightLane(target);
    }

    internal void SetPendingAttack(bool pending) => IsPendingAttack = pending;

    internal void AnimateDefeat()
    {
        if (dragonFlight != null)
            dragonFlight.PlayDefeat();
        else
            visualMotion?.PlayDefeat();
    }

    internal void CommitDragonAttack()
    {
        HasArrived = true;
        DisableHitZones();
        FireLaunched?.Invoke();
    }

    internal void NotifyDragonImpact(Vector3 position)
    {
        CastleImpactPosition = position;
        Arrived?.Invoke(this);
    }

    public bool IsTapTarget(Collider2D hit) => hit == (tapTarget != null ? tapTarget : bodyCollider)
        || (dragonFlight != null && dragonFlight.IsExtraHitZone(hit));

    internal bool TryMarkDefeated()
    {
        if (IsDefeated || HasArrived || !isActiveAndEnabled)
            return false;

        IsDefeated = true;
        IsPendingAttack = false;
        MovementEnabled = false;
        CurrentSpeed = 0f;
        DisableHitZones();
        return true;
    }

    private void DisableHitZones()
    {
        bodyCollider.enabled = false;
        if (tapTarget != null)
            tapTarget.enabled = false;
        dragonFlight?.DisableExtraHitZones();
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f || !MovementEnabled || IsDefeated ||
            castleTarget == null || !castleTarget.isActiveAndEnabled)
            return;

        if (dragonFlight != null)
        {
            UpdateDragon(deltaTime);
            return;
        }

        if (HasArrived)
            return;
        Vector2 center = transform.TransformPoint(bodyCollider.offset);
        Vector2 toBoundary = castleTarget.ClosestPoint(center) - center;
        float distance = toBoundary.magnitude;
        // A tiny clearance keeps rounding from putting the circle inside the castle.
        Vector3 scale = transform.lossyScale;
        float radius = bodyCollider.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        float remainingDistance = distance - radius - CastleContactClearance;

        if (remainingDistance <= 0f)
        {
            ReachCastle();
            return;
        }

        float travel = GetTravelDistance(deltaTime);
        Vector2 step = toBoundary / distance * Mathf.Min(travel, remainingDistance);
        transform.position += (Vector3)step;

        if (travel >= remainingDistance)
            ReachCastle();
    }

    private void UpdateDragon(float deltaTime)
    {
        if (dragonFlight.AdvanceAttack(deltaTime) || HasArrived)
            return;

        Bounds castle = castleTarget.bounds;
        Vector3 position = transform.position;
        float approachX = DragonFlight.ApproachX(castle);
        position.x = Mathf.MoveTowards(position.x, approachX, GetTravelDistance(deltaTime));
        transform.position = position;
        if (position.x != approachX)
            return;

        CurrentSpeed = 0f;
        dragonFlight.BeginAttack(castle);
    }

    private float GetTravelDistance(float deltaTime)
    {
        if (enemyType != EnemyType.Progressive || acceleration <= 0f)
            return CurrentSpeed * deltaTime;

        // Accelerate until the speed cap, then use the capped speed for the rest of the frame.
        float timeToCap = Mathf.Max(0f, (maximumSpeed - CurrentSpeed) / acceleration);
        float timeAccelerating = Mathf.Min(deltaTime, timeToCap);
        float nextSpeed = Mathf.Min(CurrentSpeed + acceleration * timeAccelerating, maximumSpeed);
        float distance = (CurrentSpeed + nextSpeed) * 0.5f * timeAccelerating
            + nextSpeed * (deltaTime - timeAccelerating);
        CurrentSpeed = nextSpeed;
        return distance;
    }

    private void ReachCastle()
    {
        CurrentSpeed = 0f;
        // Keep a reserved enemy visible at the boundary until its cannonball arrives.
        if (IsPendingAttack)
            return;

        HasArrived = true;
        CastleImpactPosition = transform.position;
        Arrived?.Invoke(this);
    }
}
