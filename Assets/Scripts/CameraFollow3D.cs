using UnityEngine;

public class CameraFollow3D : MonoBehaviour
{
    public static CameraFollow3D Instance;
    public Transform target;
    public Vector3 offset = new Vector3(0f, 14f, -8f);
    public float smooth = 8f;

    Vector3 basePos;
    bool init;
    float shakeTime;
    float shakeMag;

    void Awake() { Instance = this; }

    public void Shake(float duration, float magnitude)
    {
        shakeTime = duration;
        shakeMag = magnitude;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 goal = target.position + offset;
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