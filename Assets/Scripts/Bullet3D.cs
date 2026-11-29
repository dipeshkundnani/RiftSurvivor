using UnityEngine;

public class Bullet3D : MonoBehaviour
{
    public float speed = 20f;
    public float damage = 10f;
    public float life = 2f;
    public int pierce = 0;
    public float burnDps;
    public float burnTime;
    public float slow;
    public float chillTime;
    EnemyHealth onlyHit;

    public void AimAt(EnemyHealth t)
    {
        if (t != null && t.priorityTarget) onlyHit = t;
    }

    void Start() { Destroy(gameObject, life); }

    void Update() { transform.position += transform.forward * speed * Time.deltaTime; }

    void OnTriggerEnter(Collider other)
    {
        var e = other.GetComponentInParent<EnemyHealth>();
        if (e == null) return;
        if (onlyHit != null && e != onlyHit) return;

        e.TakeDamage(damage);
        if (burnDps > 0f) e.ApplyBurn(burnDps, burnTime);
        if (slow > 0f) e.ApplyChill(slow, chillTime);

        if (pierce > 0)
        {
            pierce--;
            return;
        }
        Destroy(gameObject);
    }
}