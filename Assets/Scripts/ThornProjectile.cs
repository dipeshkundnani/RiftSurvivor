using UnityEngine;

public class ThornProjectile : MonoBehaviour
{
    public float speed = 6f;
    public float turnDegPerSec = 60f;
    public float damage = 8f;
    public float life = 4f;
    public float hitRadius = 0.8f;

    public static readonly System.Collections.Generic.List<ThornProjectile> All = new System.Collections.Generic.List<ThornProjectile>();
    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    void Start() { Destroy(gameObject, life); }

    void Update()
    {
        var p = PlayerHealth.Instance;
        if (p == null || p.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 to = p.transform.position - transform.position;
        to.y = 0f;
        float dist = to.magnitude;

        if (dist > 0.01f)
        {
            Quaternion want = Quaternion.LookRotation(to);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, want, turnDegPerSec * Time.deltaTime);
        }
        transform.position += transform.forward * speed * Time.deltaTime;

        if (dist < hitRadius && !p.Invulnerable)
        {
            p.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}