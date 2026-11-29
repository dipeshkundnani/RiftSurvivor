using UnityEngine;

public class UIPopIn : MonoBehaviour
{
    public float duration = 0.25f;
    float t;
    RectTransform rt;

    void OnEnable()
    {
        rt = (RectTransform)transform;
        t = 0f;
        Apply(0f);
    }

    void Update()
    {
        if (t >= duration) return;
        t += Time.unscaledDeltaTime;
        Apply(Mathf.Clamp01(t / duration));
    }

    void Apply(float k)
    {
        float ease = 1f - Mathf.Pow(1f - k, 3f);
        float s = Mathf.Lerp(0.8f, 1f, ease);
        rt.localScale = new Vector3(s, s, 1f);
    }
}