using UnityEngine;

public sealed class Cannonball : MonoBehaviour
{
    public Enemy Target { get; private set; }

    public static bool HasLiveTarget(Enemy enemy) =>
        enemy != null && enemy.isActiveAndEnabled && enemy.IsPendingAttack;

    public void Launch(Enemy target, Vector3 origin, Vector2 direction)
    {
        Target = target;
        transform.position = origin;
        Face(direction);
        gameObject.SetActive(true);
    }

    // A projectile is finished when it hits its reserved target or that target is removed.
    public bool Advance(float travelDistance)
    {
        if (!HasLiveTarget(Target))
            return true;

        Vector3 destination = Target.transform.position;
        Vector3 offset = destination - transform.position;
        if (offset.sqrMagnitude > 0.000001f)
            Face(offset);
        transform.position = Vector3.MoveTowards(transform.position, destination, travelDistance);
        return offset.sqrMagnitude <= travelDistance * travelDistance;
    }

    public void ReturnToPool()
    {
        Target = null;
        gameObject.SetActive(false);
    }

    private void Face(Vector2 direction)
    {
        transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }
}
