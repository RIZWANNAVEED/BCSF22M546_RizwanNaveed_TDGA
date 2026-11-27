using System;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class EnemyVisualMotion : MonoBehaviour
{
    private const float DefeatDuration = 0.46f;
    private const float AnkleHeight = 0.115f;

    [Serializable]
    private struct Leg
    {
        public Transform Thigh;
        public Transform Shin;
        public Transform Boot;
    }

    [SerializeField] private Enemy enemy;
    [SerializeField] private Transform torso;
    [SerializeField] private Transform frontArm;
    [SerializeField] private Transform backArm;
    [SerializeField] private Leg frontLeg;
    [SerializeField] private Leg backLeg;

    private Vector3 torsoRest;
    private Vector3 fallOrigin;
    private SortingGroup layers;
    private float cycle;
    private float defeatAge;
    private bool falling;

    public bool DefeatAnimationDone => falling && defeatAge >= DefeatDuration;

    private void Awake()
    {
        layers = GetComponent<SortingGroup>();
        torsoRest = torso.localPosition;
        PoseGait(0f, 0f);
    }

    public void GroundAtLane()
    {
        if (enemy == null || enemy.CastleTarget == null)
            return;

        Vector3 position = enemy.transform.position;
        float grade = enemy.CastleTarget.transform.position.y;
        float lane = Mathf.InverseLerp(grade + 0.36f, grade + 1.74f, position.y);
        position.y = grade - Mathf.Lerp(0.30f, 0.025f, lane);
        transform.position = position;
        if (layers != null)
            layers.sortingOrder = 20 + Mathf.RoundToInt((grade - position.y) * 16f);
    }

    public void PlayDefeat()
    {
        falling = true;
        defeatAge = 0f;
        fallOrigin = transform.position;
    }

    private void LateUpdate()
    {
        float delta = Time.deltaTime;
        if (enemy == null || Time.timeScale <= 0f || delta <= 0f)
            return;

        if (falling)
        {
            AnimateFall(delta);
            return;
        }

        GroundAtLane();
        if (!enemy.MovementEnabled || enemy.CurrentSpeed <= 0f)
            return;

        float speed = enemy.CurrentSpeed;
        cycle = Mathf.Repeat(cycle + speed * delta * 0.70f, 1f);
        PoseGait(cycle, Mathf.InverseLerp(1.2f, 4.3f, speed));
    }

    private void PoseGait(float phase, float run)
    {
        float swing = Mathf.Cos(phase * Mathf.PI * 2f);
        float step = Mathf.Abs(Mathf.Sin(phase * Mathf.PI * 2f));
        torso.localPosition = torsoRest + Vector3.up * (step * Mathf.Lerp(0.016f, 0.036f, run));
        torso.localRotation = Turn(Mathf.Lerp(2f, 10f, run) + 1.6f * swing);
        float armAmplitude = Mathf.Lerp(14f, 37f, run);
        frontArm.localRotation = Turn(6f + swing * armAmplitude);
        backArm.localRotation = Turn(-4f - swing * armAmplitude);
        PoseLeg(frontLeg, phase, run);
        PoseLeg(backLeg, Mathf.Repeat(phase + 0.5f, 1f), run);
    }

    private static void PoseLeg(Leg leg, float phase, float run)
    {
        // One boot stays on the ground as the other swings forward.
        const float stance = 0.56f;
        float stride = Mathf.Lerp(0.125f, 0.255f, run);
        float swing = Mathf.InverseLerp(stance, 1f, phase);
        float groundX = phase < stance ? Mathf.Lerp(-stride, stride, phase / stance)
            : Mathf.Lerp(stride, -stride, swing * swing * (3f - 2f * swing));
        float rise = Mathf.Sin(swing * Mathf.PI) * Mathf.Lerp(0.12f, 0.235f, run);

        Vector2 hip = leg.Thigh.localPosition;
        Vector2 toBoot = new Vector2(groundX, AnkleHeight + rise - hip.y);
        float upper = Mathf.Abs(leg.Shin.localPosition.y);
        float lower = Mathf.Abs(leg.Boot.localPosition.y);
        float distance = Mathf.Min(toBoot.magnitude, upper + lower - 0.001f);
        Vector2 line = toBoot.normalized;
        float along = (upper * upper + distance * distance - lower * lower) / (2f * distance);
        float bend = Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
        Vector2 knee = line * along + new Vector2(line.y, -line.x) * bend;
        float thighAngle = DownAngle(knee);
        float shinAngle = DownAngle(line * distance - knee);

        leg.Thigh.localRotation = Turn(thighAngle);
        leg.Shin.localRotation = Turn(shinAngle - thighAngle);
        leg.Boot.localRotation = Turn(-shinAngle + Mathf.Sin(swing * Mathf.PI) * 11f);
    }

    private void AnimateFall(float deltaTime)
    {
        defeatAge = Mathf.Min(DefeatDuration, defeatAge + deltaTime);
        float progress = defeatAge / DefeatDuration;
        float tumble = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.10f, 0.87f, progress));
        transform.position = fallOrigin + new Vector3(0.20f * tumble, 0.075f * Mathf.Sin(progress * Mathf.PI), 0f);
        transform.localRotation = Turn(-82f * tumble);
        torso.localPosition = torsoRest + Vector3.up * (Mathf.Sin(Mathf.PI * progress) * 0.045f);
        torso.localRotation = Turn(-12f * (1f - tumble));
        frontArm.localRotation = Turn(-57f + tumble * 33f);
        backArm.localRotation = Turn(46f - tumble * 19f);
    }

    private static float DownAngle(Vector2 direction) => Mathf.Atan2(direction.x, -direction.y) * Mathf.Rad2Deg;
    private static Quaternion Turn(float degrees) => Quaternion.Euler(0f, 0f, degrees);
}
