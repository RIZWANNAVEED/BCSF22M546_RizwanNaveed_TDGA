using UnityEngine;

public sealed class SoldierOperator : MonoBehaviour
{
    [SerializeField] private Transform upperBody;
    [SerializeField] private Transform arms;

    private Vector3 bodyRest;
    private Vector3 armsRest;
    private float breath;
    private float lean;

    private void Awake()
    {
        bodyRest = upperBody.localPosition;
        armsRest = arms.localPosition;
    }

    public void Animate(float deltaTime, bool aiming, float barrelAngle, float recoilTime)
    {
        breath += deltaTime;
        float slope = Mathf.Clamp(Mathf.DeltaAngle(0f, barrelAngle), -70f, 35f);
        float wantedLean = aiming ? -4.5f : 0f;
        lean = Mathf.MoveTowards(lean, wantedLean, 44f * deltaTime);

        // Feet stay planted. The arm dips to the breech after the initial kick.
        float kick = Mathf.Pow(recoilTime / 0.27f, 4f);
        float reload = recoilTime > 0f ? Mathf.Sin(Mathf.PI * recoilTime / 0.27f) : 0f;
        float breathing = Mathf.Sin(breath * 3.2f) * 0.012f;
        upperBody.localPosition = bodyRest + new Vector3(-0.07f * kick, breathing, 0f);
        upperBody.localRotation = Quaternion.Euler(0f, 0f, lean + 9f * kick);
        arms.localPosition = armsRest - Vector3.right * (0.034f * reload);
        arms.localRotation = Quaternion.Euler(0f, 0f, slope * (aiming ? 0.14f : 0.08f) - 23f * reload + 13f * kick);
    }

    public void ResetPose()
    {
        breath = 0f;
        lean = 0f;
        Animate(0f, false, 0f, 0f);
    }
}
