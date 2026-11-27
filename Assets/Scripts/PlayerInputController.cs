using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public sealed class PlayerInputController : MonoBehaviour
{
    [SerializeField] private Camera worldCamera;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private TurretController cannon;
    [SerializeField] private LayerMask enemyLayer;

    private readonly List<Collider2D> enemyHits = new List<Collider2D>();
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
    private readonly List<Vector2> touchPresses = new List<Vector2>();
    private readonly List<Vector2> mousePresses = new List<Vector2>();
    private InputAction mousePress;
    private bool inputEnabled = true;

    public bool InputEnabled
    {
        get => inputEnabled;
        set
        {
            inputEnabled = value;
            if (!value)
            {
                touchPresses.Clear();
                mousePresses.Clear();
                if (cannon != null)
                    cannon.SetMouseAim(null);
            }
        }
    }
    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        Touch.onFingerDown += QueueTouchPress;

        // Android uses the touch path exclusively.
        if (Application.platform != RuntimePlatform.Android)
        {
            mousePress = new InputAction(type: InputActionType.Button, binding: "<Mouse>/leftButton");
            mousePress.performed += QueueMousePress;
            mousePress.Enable();
        }
    }

    private void OnDisable()
    {
        if (mousePress != null)
        {
            mousePress.performed -= QueueMousePress;
            mousePress.Dispose();
            mousePress = null;
        }

        Touch.onFingerDown -= QueueTouchPress;
        EnhancedTouchSupport.Disable();
        touchPresses.Clear();
        mousePresses.Clear();
        if (cannon != null)
            cannon.SetMouseAim(null);
    }

    private void QueueTouchPress(Finger finger)
    {
        if (InputEnabled)
            touchPresses.Add(finger.currentTouch.screenPosition);
    }

    private void QueueMousePress(InputAction.CallbackContext context)
    {
        if (InputEnabled && context.control.device is Mouse mouse)
            mousePresses.Add(mouse.position.ReadValue());
    }

    private void Update()
    {
        // Prefer touch when one physical press is reported as both touch and mouse.
        bool usingTouch = touchPresses.Count > 0 || Touch.activeTouches.Count > 0;
        var presses = usingTouch ? touchPresses : mousePresses;
        for (int i = 0; InputEnabled && i < presses.Count; i++)
        {
            HandlePress(presses[i]);
        }
        touchPresses.Clear();
        mousePresses.Clear();

        if (cannon != null)
        {
            var mouse = Mouse.current;
            bool trackMouse = InputEnabled && !usingTouch && mousePress != null && mouse != null;
            cannon.SetMouseAim(trackMouse && TryGetBattlefieldPoint(mouse.position.ReadValue(), out Vector2 aim)
                ? aim
                : (Vector2?)null);
        }
    }

    private void HandlePress(Vector2 screenPosition)
    {
        if (enemySpawner == null || cannon == null ||
            !TryGetBattlefieldPoint(screenPosition, out Vector2 worldPoint) || IsOverUi(screenPosition))
            return;

        Enemy enemy = FindEnemy(worldPoint);
        if (enemy == null)
            return;

        cannon.TryQueueShot(enemy);
    }

    private bool TryGetBattlefieldPoint(Vector2 screenPosition, out Vector2 worldPoint)
    {
        worldPoint = default;
        Camera camera = worldCamera != null ? worldCamera : Camera.main;
        if (camera == null || !camera.isActiveAndEnabled || !camera.pixelRect.Contains(screenPosition))
            return false;

        Ray ray = camera.ScreenPointToRay(screenPosition);
        Plane battlefield = new Plane(Vector3.forward, Vector3.zero);
        if (!battlefield.Raycast(ray, out float distance))
            return false;

        worldPoint = ray.GetPoint(distance);
        return true;
    }

    private bool IsOverUi(Vector2 screenPosition)
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
            return false;

        var pointer = new PointerEventData(eventSystem) { position = screenPosition };
        eventSystem.RaycastAll(pointer, uiHits);
        foreach (RaycastResult hit in uiHits)
        {
            if (hit.module is GraphicRaycaster)
                return true;
        }
        return false;
    }

    private Enemy FindEnemy(Vector2 worldPosition)
    {
        var filter = new ContactFilter2D { useTriggers = true };
        filter.SetLayerMask(enemyLayer);
        // Enemies move through their transforms, which can change between physics steps.
        Physics2D.SyncTransforms();
        Physics2D.OverlapPoint(worldPosition, filter, enemyHits);

        Enemy closest = null;
        float bestDistance = float.PositiveInfinity;
        foreach (Collider2D hit in enemyHits)
        {
            Enemy enemy = hit.GetComponentInParent<Enemy>();
            if (!enemySpawner.CanReserveAttack(enemy) || !enemy.IsTapTarget(hit))
                continue;

            float distance = (worldPosition - (Vector2)hit.bounds.center).sqrMagnitude;
            if (distance < bestDistance ||
                (distance == bestDistance && closest != null && enemy.GetInstanceID() < closest.GetInstanceID()))
            {
                closest = enemy;
                bestDistance = distance;
            }
        }
        return closest;
    }
}
