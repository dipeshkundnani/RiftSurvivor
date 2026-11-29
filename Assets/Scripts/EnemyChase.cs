using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public float speed = 3f;
    public float damage = 10f;
    public float touchRange = 1.3f;
    public float stopDistance = 1f;
    public float hitCooldown = 1f;
    float cooldown;

    void Update()
    {
        var p = PlayerHealth.Instance;
        if (p == null || p.IsDead) return;

        Vector3 to = p.transform.position - transform.position;
        to.y = 0f;
        float dist = to.magnitude;

        if (dist > stopDistance)
        {
            Vector3 dir = to / dist;
            transform.position += dir * speed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
        }

        cooldown -= Time.deltaTime;
        if (dist < touchRange && cooldown <= 0f)
        {
            p.TakeDamage(damage);
            cooldown = hitCooldown;
        }
    }
}