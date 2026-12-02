using UnityEngine;

public class CameraFollow3D : MonoBehaviour
{
    public static CameraFollow3D Instance;
    public Transform target;
    public Vector3 offset = new Vector3(0f, 14f, -8f);
    public float smooth = 8f;

    [Header("Landscape framing")]
    [Tooltip("Multiplies the follow offset on wide (landscape) screens. Below 1 moves the camera closer, above 1 farther.")]
    public float landscapeZoomOut = 0.9f;
    [Tooltip("Field of view override in degrees. 0 keeps the camera's own value.")]
    public float fieldOfView = 0f;

    Vector3 basePos;
    bool init;
    float shakeTime;
    float shakeMag;

    void Awake()
    {
        Instance = this;
        var cam = GetComponent<Camera>();
        if (cam != null && fieldOfView > 0f) cam.fieldOfView = fieldOfView;
    }

    public void Shake(float duration, float magnitude)
    {
        shakeTime = duration;
        shakeMag = magnitude;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 o = Screen.width > Screen.height ? offset * landscapeZoomOut : offset;
        Vector3 goal = target.position + o;
        if (!init) { basePos = goal; init = true; }
        basePos = Vector3.Lerp(basePos, goal, smooth * Time.deltaTime);

        Vector3 shake = Vector3.zero;
        if (shakeTime > 0f)
        {
            shakeTime -= Time.unscaledDeltaTime;
            shake = Random.insideUnitSphere * shakeMag;
        }
        transform.position = basePos + shake;
    }
}