using UnityEngine;
using UnityEngine.EventSystems;

public class UIPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public float pressedScale = 0.92f;
    Vector3 baseScale = Vector3.one;
    float target = 1f;
    float current = 1f;

    void Awake() { baseScale = transform.localScale; }
    public void OnPointerDown(PointerEventData e) { target = pressedScale; SoundManager.Play(Sfx.Click); }
    public void OnPointerUp(PointerEventData e) { target = 1f; }
    public void OnPointerExit(PointerEventData e) { target = 1f; }

    void Update()
    {
        current = Mathf.MoveTowards(current, target, 6f * Time.unscaledDeltaTime);
        transform.localScale = baseScale * current;
    }
}