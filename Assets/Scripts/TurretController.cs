using UnityEngine;

public sealed class TurretController : MonoBehaviour
{
    [SerializeField] private Transform rotatingTransform;
    [SerializeField] private PlayerInputController playerInput;
    [SerializeField] private GameManager gameManager;
    [SerializeField, Min(0f)] private float rotationSpeed = 720f;
    [SerializeField] private float defaultAngle;
    [SerializeField, Tooltip("Added to the aim angle to correct the sprite's forward direction.")]
    private float spriteOrientationOffset;

    public float? TargetAngle { get; private set; }

    private void OnEnable()
    {
        if (playerInput != null)
            playerInput.EnemyTargeted += AimAt;
        if (gameManager != null)
        {
            gameManager.GameStateChanged += OnGameStateChanged;
            OnGameStateChanged(gameManager.CurrentState);
        }
    }

    private void OnDisable()
    {
        if (playerInput != null)
            playerInput.EnemyTargeted -= AimAt;
        if (gameManager != null)
            gameManager.GameStateChanged -= OnGameStateChanged;
    }

    private void OnGameStateChanged(GameState state)
    {
        if (state != GameState.Countdown)
            return;

        TargetAngle = null;
        if (rotatingTransform != null)
            rotatingTransform.localRotation = Quaternion.Euler(0f, 0f, defaultAngle + spriteOrientationOffset);
    }

    private void AimAt(Vector3 worldPosition, EnemyType enemyType)
    {
        if (gameManager == null || !gameManager.IsGameplayActive || rotatingTransform == null)
            return;

        Vector2 direction = worldPosition - rotatingTransform.position;
        if (direction.sqrMagnitude <= 0.000001f)
            return;

        TargetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + spriteOrientationOffset;
    }

    private void Update()
    {
        if (gameManager == null || !gameManager.IsGameplayActive || rotatingTransform == null ||
            !TargetAngle.HasValue || Time.timeScale <= 0f)
            return;

        float angle = Mathf.MoveTowardsAngle(rotatingTransform.eulerAngles.z, TargetAngle.Value,
            Mathf.Max(0f, rotationSpeed) * Time.deltaTime);
        rotatingTransform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
