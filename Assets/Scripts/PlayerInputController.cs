using System;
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
            }
        }
    }
    public event Action<Vector3, EnemyType> EnemyTargeted;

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
        var presses = touchPresses.Count > 0 || Touch.activeTouches.Count > 0
            ? touchPresses
            : mousePresses;
        for (int i = 0; InputEnabled && i < presses.Count; i++)
        {
            HandlePress(presses[i]);
        }
        touchPresses.Clear();
        mousePresses.Clear();
    }

    private void HandlePress(Vector2 screenPosition)
    {
        Camera camera = worldCamera != null ? worldCamera : Camera.main;
        if (enemySpawner == null || camera == null || !camera.isActiveAndEnabled ||
            !camera.pixelRect.Contains(screenPosition) || IsOverUi(screenPosition))
            return;

        Ray ray = camera.ScreenPointToRay(screenPosition);
        Plane battlefield = new Plane(Vector3.forward, Vector3.zero);
        if (!battlefield.Raycast(ray, out float distance))
            return;

        Enemy enemy = FindEnemy(ray.GetPoint(distance));
        if (enemy == null)
            return;

        Vector3 targetPosition = enemy.transform.position;
        EnemyType targetType = enemy.Type;
        if (enemySpawner.TryDefeatEnemy(enemy))
            EnemyTargeted?.Invoke(targetPosition, targetType);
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
            if (!enemySpawner.CanDefeatEnemy(enemy))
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
