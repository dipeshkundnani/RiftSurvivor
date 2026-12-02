using UnityEngine;

public class SkillRing : MonoBehaviour
{
    Color color;
    float maxRadius;
    float duration;
    float elapsed;
    LineRenderer lr;
    const int Segments = 48;

    public void Init(Color c, float r, float d)
    {
        color = c;
        maxRadius = r;
        duration = d;
        transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        lr = gameObject.AddComponent<LineRenderer>();
        lr.loop = true;
        lr.useWorldSpace = false;
        lr.positionCount = Segments;
        lr.alignment = LineAlignment.TransformZ;
        lr.widthMultiplier = 0.45f;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader != null) lr.material = new Material(shader);
        lr.startColor = color;
        lr.endColor = color;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        float r = Mathf.Lerp(0.5f, maxRadius, t);
        if (lr != null)
        {
            for (int i = 0; i < Segments; i++)
            {
                float a = i * Mathf.PI * 2f / Segments;
                lr.SetPosition(i, new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f));
            }
            Color c = color;
            c.a = color.a * (1f - t);
            lr.startColor = c;
            lr.endColor = c;
        }
        if (elapsed >= duration) Destroy(gameObject);
    }
}

