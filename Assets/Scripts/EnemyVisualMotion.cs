using UnityEngine;

public sealed class EnemyVisualMotion : MonoBehaviour
{
    [SerializeField] private Enemy enemy;

    private Vector3 restPosition;
    private Vector3 restScale;
    private float phase;

    private void Awake()
    {
        restPosition = transform.localPosition;
        restScale = transform.localScale;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || enemy == null || !enemy.MovementEnabled || enemy.CurrentSpeed <= 0f)
            return;

        phase += Time.deltaTime * (6f + enemy.CurrentSpeed * 2f);
        float motion = Mathf.Sin(phase);
        transform.localPosition = restPosition + Vector3.up * (motion * 0.027f);
        transform.localScale = Vector3.Scale(restScale, new Vector3(1f - motion * 0.027f, 1f + motion * 0.027f, 1f));
    }
}
