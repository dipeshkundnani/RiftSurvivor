using UnityEngine;

public class SpitterAI : MonoBehaviour
{
    public GameObject thornPrefab;
    public float speed = 2.5f;
    public float stopRange = 9f;
    public float retreatRange = 6f;
    public float fireInterval = 2.5f;
    public float arenaHalf = 24f;
    float fireTimer = 1f;

    readonly System.Collections.Generic.List<GameObject> thorns = new System.Collections.Generic.List<GameObject>();

    void OnDestroy()
    {
        foreach (var t in thorns)
            if (t != null) Destroy(t);
    }

    void Update()
    {
        var p = PlayerHealth.Instance;
        if (p == null || p.IsDead) return;

        Vector3 to = p.transform.position - transform.position;
        to.y = 0f;
        float dist = to.magnitude;
        if (dist < 0.01f) return;
        Vector3 dir = to / dist;

        if (dist > stopRange) transform.position += dir * speed * Time.deltaTime;
        else if (dist < retreatRange) transform.position -= dir * speed * Time.deltaTime;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -arenaHalf, arenaHalf);
        pos.z = Mathf.Clamp(pos.z, -arenaHalf, arenaHalf);
        transform.position = pos;

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 8f * Time.deltaTime);

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f && dist <= stopRange + 2f && thornPrefab != null)
        {
            fireTimer = fireInterval;
            thorns.Add(Instantiate(thornPrefab, transform.position, Quaternion.LookRotation(dir)));
        }
    }
}