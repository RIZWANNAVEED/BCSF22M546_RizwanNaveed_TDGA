using UnityEngine;

// Temporary scene response until the GameManager owns game-state transitions.
public sealed class CastleDefeatHandler : MonoBehaviour
{
    [SerializeField] private CastleHealth castleHealth;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PlayerInputController playerInput;

    private void OnEnable()
    {
        if (castleHealth != null)
            castleHealth.CastleDestroyed += EndGameplay;
    }

    private void OnDisable()
    {
        if (castleHealth != null)
            castleHealth.CastleDestroyed -= EndGameplay;
    }

    private void EndGameplay()
    {
        if (playerInput != null)
            playerInput.InputEnabled = false;

        if (enemySpawner != null)
        {
            enemySpawner.StopSpawning();
            enemySpawner.ClearAllEnemies();
        }
    }
}
