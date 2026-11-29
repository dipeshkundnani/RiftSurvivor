using UnityEngine;

public class Shockwave : MonoBehaviour
{
    public float speed = 9f;
    public float maxRadius = 24f;
    public float damage = 30f;
    public float thickness = 1.2f;
    public Material lineMaterial;

    const int Segments = 64;
    float radius;
    bool hit;
    LineRenderer lr;

    void Start()
    {
        SoundManager.Play(Sfx.Boom);
        transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        lr = gameObject.AddComponent<LineRenderer>();
        lr.loop = true;
        lr.useWorldSpace = false;
        lr.positionCount = Segments;
        lr.alignment = LineAlignment.TransformZ;
        lr.widthMultiplier = 0.9f;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (lineMaterial != null) lr.material = lineMaterial;
    }

    void Update()
    {
        radius += speed * Time.deltaTime;
        if (lr != null)
        {
            for (int i = 0; i < Segments; i++)
            {
                float a = i * Mathf.PI * 2f / Segments;
                lr.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f));
            }
        }

        var p = PlayerHealth.Instance;
        if (p != null && !p.IsDead && !hit)
        {
            Vector3 to = p.transform.position - transform.position;
            to.y = 0f;
            if (Mathf.Abs(to.magnitude - radius) < thickness * 0.5f && !p.Invulnerable)
            {
                hit = true;
                p.TakeDamage(damage);
            }
        }

        if (radius > maxRadius) Destroy(gameObject);
    }
}