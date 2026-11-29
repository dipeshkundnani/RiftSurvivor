using UnityEngine;

public class VoidTitan : MonoBehaviour
{
    public GameObject spikePrefab;
    public GameObject crawlerPrefab;
    public Material shockwaveMaterial;
    public Transform visual;
    public Renderer coreRenderer;

    public float hoverHeight = 3f;
    public float moveSpeed = 1.2f;
    public float holdDistance = 11f;
    public float arenaHalf = 24f;
    public float attackInterval = 4f;
    public float windUp = 0.7f;
    public float summonInterval = 15f;
    public int summonCount = 6;
    public float stompDamage = 30f;
    public int spikeCount = 12;

    EnemyHealth health;
    bool phase2;
    float attackTimer = 3f;
    float summonTimer = 8f;
    float windTimer;
    int nextAttack;
    int pendingAttack = -1;
    float barrageOffset;

    void Start()
    {
        health = GetComponent<EnemyHealth>();
        health.OnDied += Died;
        if (BossBar.Instance != null) BossBar.Instance.Show("BOSS", health);
    }

    void Died()
    {
        if (VictoryUI.Instance != null) VictoryUI.Instance.Show();
    }

    void EnterPhase2()
    {
        phase2 = true;
        attackInterval *= 0.6f;
        summonInterval *= 0.75f;
        moveSpeed *= 1.5f;
        windUp *= 0.8f;
        spikeCount = 16;
        if (WaveBanner.Instance != null) WaveBanner.Instance.Show("THE BOSS IS ANGRY!");
        if (coreRenderer != null)
            coreRenderer.material.SetColor("_EmissionColor", new Color(1f, 0.25f, 1f) * 5f);
    }

    void Update()
    {
        var p = PlayerHealth.Instance;
        if (p == null || p.IsDead) return;

        if (!phase2 && health.HealthFraction <= 0.5f) EnterPhase2();

        Vector3 to = p.transform.position - transform.position;
        to.y = 0f;
        float dist = to.magnitude;

        Vector3 pos = transform.position;
        if (dist > holdDistance && dist > 0.01f) pos += (to / dist) * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -arenaHalf, arenaHalf);
        pos.z = Mathf.Clamp(pos.z, -arenaHalf, arenaHalf);
        pos.y = hoverHeight + Mathf.Sin(Time.time * 1.5f) * 0.3f;
        transform.position = pos;

        if (dist > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to / dist), 2f * Time.deltaTime);

        if (pendingAttack >= 0)
        {
            windTimer -= Time.deltaTime;
            float k = 1f + 0.15f * (1f - Mathf.Clamp01(windTimer / windUp));
            if (visual != null) visual.localScale = Vector3.one * k;
            if (windTimer <= 0f)
            {
                if (visual != null) visual.localScale = Vector3.one;
                if (pendingAttack == 0) DoBarrage(); else DoStomp();
                pendingAttack = -1;
            }
        }
        else
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                pendingAttack = nextAttack;
                nextAttack = 1 - nextAttack;
                windTimer = windUp;
                attackTimer = attackInterval;
            }
        }

        summonTimer -= Time.deltaTime;
        if (summonTimer <= 0f)
        {
            summonTimer = summonInterval;
            Summon();
        }
    }

    void DoBarrage()
    {
        if (spikePrefab == null) return;
        float step = 360f / spikeCount;
        barrageOffset += step * 0.5f;
        for (int i = 0; i < spikeCount; i++)
        {
            float a = (barrageOffset + i * step) * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            Vector3 origin = new Vector3(transform.position.x, 1f, transform.position.z) + dir * 3.2f;
            Instantiate(spikePrefab, origin, Quaternion.LookRotation(dir));
        }
    }

    void DoStomp()
    {
        var go = new GameObject("Shockwave");
        go.transform.position = new Vector3(transform.position.x, 0.12f, transform.position.z);
        var sw = go.AddComponent<Shockwave>();
        sw.lineMaterial = shockwaveMaterial;
        sw.damage = stompDamage;
        if (CameraFollow3D.Instance != null) CameraFollow3D.Instance.Shake(0.3f, 0.35f);
    }

    void Summon()
    {
        if (crawlerPrefab == null) return;
        for (int i = 0; i < summonCount; i++)
        {
            float a = i * Mathf.PI * 2f / summonCount;
            Vector3 p = transform.position + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 6f;
            p.x = Mathf.Clamp(p.x, -arenaHalf, arenaHalf);
            p.z = Mathf.Clamp(p.z, -arenaHalf, arenaHalf);
            p.y = 1f;
            Instantiate(crawlerPrefab, p, Quaternion.identity);
        }
    }
}