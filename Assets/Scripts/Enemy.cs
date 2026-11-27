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
    public Vector3 FeetPosition => visualMotion != null ? visualMotion.transform.position : transform.position;
    internal bool DefeatAnimationDone => visualMotion == null || visualMotion.DefeatAnimationDone;

    public event Action<Enemy> Arrived;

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
    }

    internal void SetPendingAttack(bool pending) => IsPendingAttack = pending;

    internal void AnimateDefeat() => visualMotion?.PlayDefeat();

    public bool IsTapTarget(Collider2D hit) => hit == (tapTarget != null ? tapTarget : bodyCollider);

    internal bool TryMarkDefeated()
    {
        if (IsDefeated || HasArrived || !isActiveAndEnabled)
            return false;

        IsDefeated = true;
        IsPendingAttack = false;
        MovementEnabled = false;
        CurrentSpeed = 0f;
        bodyCollider.enabled = false;
        if (tapTarget != null)
            tapTarget.enabled = false;
        return true;
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;
        if (Time.timeScale <= 0f || deltaTime <= 0f || !MovementEnabled || IsDefeated ||
            HasArrived || castleTarget == null || !castleTarget.isActiveAndEnabled)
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
        Arrived?.Invoke(this);
    }
}
