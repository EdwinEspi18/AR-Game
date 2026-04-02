using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class DraggablePiece : MonoBehaviour
{
    public Vector3 targetPosition;
    public float snapDistance = 0.08f;
    [HideInInspector] public bool isPlaced = false;

    private Camera arCamera;
    private bool isDragging = false;
    private float dragDepth;
    private int activeTouchId = -1;
    private Plane dragPlane;
    private float lockedY;

    private static int enabledInstances = 0;
    private static bool enhancedTouchEnabled = false;

    void OnEnable()
    {
        if (!enhancedTouchEnabled)
        {
            EnhancedTouchSupport.Enable();
            enhancedTouchEnabled = true;
        }

        enabledInstances++;
    }

    void OnDisable()
    {
        EndDrag(false);

        enabledInstances = Mathf.Max(0, enabledInstances - 1);
        if (enabledInstances == 0 && enhancedTouchEnabled)
        {
            EnhancedTouchSupport.Disable();
            enhancedTouchEnabled = false;
        }
    }

    void Start()
    {
        arCamera = Camera.main;

        // Make snapping forgiving enough for handheld AR usage.
        if (snapDistance < 0.14f)
        {
            snapDistance = 0.14f;
        }
    }

    void Update()
    {
        if (isPlaced || arCamera == null) return;

        if (activeTouchId != -1)
        {
            if (!TryGetTouchById(activeTouchId, out Touch trackedTouch))
            {
                EndDrag(true);
                return;
            }

            if (trackedTouch.phase == UnityEngine.InputSystem.TouchPhase.Moved ||
                trackedTouch.phase == UnityEngine.InputSystem.TouchPhase.Stationary)
            {
                if (isDragging) MovePiece(trackedTouch);
            }
            else if (trackedTouch.phase == UnityEngine.InputSystem.TouchPhase.Ended ||
                     trackedTouch.phase == UnityEngine.InputSystem.TouchPhase.Canceled)
            {
                EndDrag(true);
            }

            return;
        }

        var touches = Touch.activeTouches;
        if (touches.Count == 0) return;

        for (int i = 0; i < touches.Count; i++)
        {
            Touch touch = touches[i];
            if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began) continue;
            if (IsTouchOverUI(touch)) continue;

            if (TryStartDrag(touch))
            {
                activeTouchId = touch.touchId;
                return;
            }
        }
    }

    bool TryStartDrag(Touch touch)
    {
        Ray ray = arCamera.ScreenPointToRay(touch.screenPosition);
        if (!Physics.Raycast(ray, out RaycastHit hit))
        {
            return false;
        }

        if (hit.collider.gameObject != this.gameObject) return false;

        isDragging = true;
        dragDepth = Vector3.Distance(arCamera.transform.position, transform.position);
        lockedY = transform.position.y;
        dragPlane = new Plane(Vector3.up, new Vector3(0f, lockedY, 0f));
        return true;
    }

    void MovePiece(Touch touch)
    {
        Ray ray = arCamera.ScreenPointToRay(touch.screenPosition);

        if (dragPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            transform.position = new Vector3(hitPoint.x, lockedY, hitPoint.z);
            return;
        }

        // Fallback if ray does not intersect the drag plane for any reason.
        Vector3 fallbackPoint = ray.GetPoint(dragDepth);
        transform.position = new Vector3(fallbackPoint.x, lockedY, fallbackPoint.z);
    }

    void TrySnap()
    {
        float dist = Vector3.Distance(transform.position, targetPosition);
        if (dist <= snapDistance)
        {
            transform.position = targetPosition;
            isPlaced = true;
            GetComponent<Renderer>().material.color = Color.green;
            Object.FindFirstObjectByType<PuzzleManager>()?.CheckWin();
        }
    }

    bool TryGetTouchById(int touchId, out Touch touch)
    {
        var touches = Touch.activeTouches;
        for (int i = 0; i < touches.Count; i++)
        {
            if (touches[i].touchId == touchId)
            {
                touch = touches[i];
                return true;
            }
        }

        touch = default;
        return false;
    }

    bool IsTouchOverUI(Touch touch)
    {
        if (EventSystem.current == null) return false;
        return EventSystem.current.IsPointerOverGameObject(touch.touchId);
    }

    void EndDrag(bool snapOnEnd)
    {
        if (snapOnEnd && isDragging)
        {
            TrySnap();
        }

        isDragging = false;
        activeTouchId = -1;
    }
}