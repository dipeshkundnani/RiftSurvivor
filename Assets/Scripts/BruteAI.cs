using UnityEngine;

public class BruteAI : MonoBehaviour
{
    public static int Alive;

    public float walkSpeed = 2.2f;
    public float chargeSpeed = 14f;
    public float chargeDistance = 8f;
    public float chargeEvery = 4f;
    public float telegraphTime = 0.8f;
    public float recoverTime = 0.6f;
    public float chargeDamage = 25f;
    public float contactDamage = 10f;
    public float arenaHalf = 24f;
    public float contactRadius = 1.8f;
    public float chargeHitRadius = 1.6f;


    public GameObject telegraph;
    public string bossTitle;

    enum State { Walk, Telegraph, Charge, Recover }
    State state = State.Walk;
    float timer;
    float travelled;
    Vector3 chargeDir;
    bool hitThisCharge;
    float contactCooldown;

    void OnEnable() { Alive++; }
    void OnDisable() { Alive--; }

    void Start()
    {
        timer = chargeEvery;
        if (telegraph != null) telegraph.SetActive(false);
        if (!string.IsNullOrEmpty(bossTitle) && BossBar.Instance != null)
        BossBar.Instance.Show(bossTitle, GetComponent<EnemyHealth>());
    }

    void StartTelegraph(Vector3 to)
    {
        chargeDir = to.sqrMagnitude > 0.01f ? to.normalized : transform.forward;
        chargeDir.y = 0f;
        transform.rotation = Quaternion.LookRotation(chargeDir);
        state = State.Telegraph;
        timer = telegraphTime;
        if (telegraph != null) telegraph.SetActive(true);
    }

    void StartCharge()
    {
        state = State.Charge;
        travelled = 0f;
        hitThisCharge = false;
        if (telegraph != null) telegraph.SetActive(false);
    }

    void Update()
    {
        var p = PlayerHealth.Instance;
        if (p == null || p.IsDead) return;

        Vector3 to = p.transform.position - transform.position;
        to.y = 0f;
        float dist = to.magnitude;
        contactCooldown -= Time.deltaTime;

        switch (state)
        {
            case State.Walk:
            {
                if (dist > 0.01f)
                {
                    Vector3 dir = to / dist;
                    transform.position += dir * walkSpeed * Time.deltaTime;
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 6f * Time.deltaTime);
                }
                if (dist < contactRadius && contactCooldown <= 0f)
                {
                    p.TakeDamage(contactDamage);
                    contactCooldown = 1f;
                }
                timer -= Time.deltaTime;
                if (timer <= 0f) StartTelegraph(to);
                break;
            }
            case State.Telegraph:
            {
                timer -= Time.deltaTime;
                if (timer <= 0f) StartCharge();
                break;
            }
            case State.Charge:
            {
                float step = chargeSpeed * Time.deltaTime;
                transform.position += chargeDir * step;
                travelled += step;
                if (!hitThisCharge && dist < chargeHitRadius)
                {
                    hitThisCharge = true;
                    p.TakeDamage(chargeDamage);
                }
                if (travelled >= chargeDistance)
                {
                    state = State.Recover;
                    timer = recoverTime;
                }
                break;
            }
            case State.Recover:
            {
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    state = State.Walk;
                    timer = chargeEvery;
                }
                break;
            }
        }

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -arenaHalf, arenaHalf);
        pos.z = Mathf.Clamp(pos.z, -arenaHalf, arenaHalf);
        transform.position = pos;
    }
}