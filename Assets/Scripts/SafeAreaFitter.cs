using UnityEngine;

// Put this on a full-screen RectTransform under the Canvas (stretch/stretch, all offsets 0)
// and make the HUD elements children of it. It shrinks itself to the phone's safe area,
// so nothing hides behind a notch, camera cutout or rounded corner in landscape.
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    RectTransform rt;
    Rect lastSafe;
    int lastWidth;
    int lastHeight;

    void Awake()
    {
        rt = (RectTransform)transform;
        Apply();
    }

    void Update()
    {
        if (Screen.safeArea != lastSafe || Screen.width != lastWidth || Screen.height != lastHeight)
            Apply();
    }

    void Apply()
    {
        lastSafe = Screen.safeArea;
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        if (lastWidth <= 0 || lastHeight <= 0) return;

        Vector2 min = lastSafe.position;
        Vector2 max = lastSafe.position + lastSafe.size;
        min.x /= lastWidth;
        min.y /= lastHeight;
        max.x /= lastWidth;
        max.y /= lastHeight;

        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
