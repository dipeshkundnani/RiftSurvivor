using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;
    public PlayerMove3D player;
    public float radius = 120f;
    public float deadZone = 0.1f;

    RectTransform area;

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
        background.anchoredPosition = ToLocal(e);
        handle.anchoredPosition = Vector2.zero;
        background.gameObject.SetActive(true);
    }

    public void OnDrag(PointerEventData e)
    {
        Vector2 delta = ToLocal(e) - background.anchoredPosition;
        Vector2 dir = Vector2.ClampMagnitude(delta / radius, 1f);
        handle.anchoredPosition = dir * radius;
        player.SetInput(dir.magnitude < deadZone ? Vector2.zero : dir);
    }

    public void OnPointerUp(PointerEventData e)
    {
        background.gameObject.SetActive(false);
        player.SetInput(Vector2.zero);
    }
}