using UnityEngine;

public class UIFloat : MonoBehaviour
{
    public float amount = 12f;
    public float speed = 1.5f;
    Vector2 start;

    void Start() { start = ((RectTransform)transform).anchoredPosition; }

    void Update()
    {
        ((RectTransform)transform).anchoredPosition = start + Vector2.up * Mathf.Sin(Time.unscaledTime * speed) * amount;
    }
}