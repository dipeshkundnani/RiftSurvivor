using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;
    public PlayerMove3D player;
    public float radius = 120f;
    public float deadZone = 0.1f;

    [Header("Landscape")]
    [Tooltip("Only start the joystick when the touch begins on the left part of the screen.")]
    public bool leftHalfOnly = false;
    [Range(0.2f, 0.8f)] public float leftHalfLimit = 0.5f;

    RectTransform area;
    bool active;
    int pointerId;

    void Awake()
    {
        area = (RectTransform)transform;
        background.gameObject.SetActive(false);
    }

    Vector2 ToLocal(PointerEventData e)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out local);
        return local;
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (active) return;
        if (leftHalfOnly && e.position.x > Screen.width * leftHalfLimit) return;

        active = true;
        pointerId = e.pointerId;
        background.anchoredPosition = ToLocal(e);
        handle.anchoredPosition = Vector2.zero;
        background.gameObject.SetActive(true);
    }

    public void OnDrag(PointerEventData e)
    {
        if (!active || e.pointerId != pointerId) return;
        Vector2 delta = ToLocal(e) - background.anchoredPosition;
        Vector2 dir = Vector2.ClampMagnitude(delta / radius, 1f);
        handle.anchoredPosition = dir * radius;
        player.SetInput(dir.magnitude < deadZone ? Vector2.zero : dir);
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (!active || e.pointerId != pointerId) return;
        active = false;
        background.gameObject.SetActive(false);
        player.SetInput(Vector2.zero);
    }
}
