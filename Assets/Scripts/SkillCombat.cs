using System.Collections.Generic;
using UnityEngine;

public class SkillCombat : MonoBehaviour
{
    public static SkillCombat Instance;

    public Material bladeMaterial;
    public float orbitRadius = 2.6f;
    public float spinSpeed = 220f;
    public float bladeHitInterval = 0.3f;

    readonly List<Transform> blades = new List<Transform>();
    int bladeCount = -1;
    float bladeAngle;
    float bladeTimer;

    float speedTimer;
    int speedLevel = 1;

    public float SpeedMultiplier
    {
        get { return speedTimer > 0f ? 1f + SkillLibrary.SpeedPercent(speedLevel) / 100f : 1f; }
    }

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        foreach (var b in blades)
            if (b != null) Destroy(b.gameObject);
        blades.Clear();
    }

    public void TryCastPending()
    {
        var inv = VaultInventory.Instance;
        if (inv == null || !inv.HasPendingCast) return;
        SkillId id = inv.PendingCast;
        inv.ClearPendingCast();
        if (!inv.MagicReady(id)) return;
        CastMagic(id, inv.Level(id));
        inv.StartMagicCooldown(id);
    }

    void CastMagic(SkillId id, int level)
    {
        switch (id)
        {
            case SkillId.FireBurst:
                DoFireBurst(level);
                break;
            case SkillId.IceSlow:
                DoIceSlow(level);
                break;
            case SkillId.SpeedBoost:
                speedLevel = level;
                speedTimer = SkillLibrary.SpeedDuration(level);
                SoundManager.Play(Sfx.Dash);
                SpawnRing(new Color(0.7f, 1f, 0.4f, 0.9f), 2.5f, 0.3f);
                break;
        }
    }

    void DoFireBurst(int level)
    {
        float dmg = SkillLibrary.FireDamage(level) * DamageMult();
        float radius = SkillLibrary.FireRadius(level);

        var copy = new List<EnemyHealth>(EnemyHealth.All);
        foreach (var e in copy)
        {
            if (e == null) continue;
            if (FlatDist(e.transform.position, transform.position) <= radius)
                e.TakeDamage(dmg);
        }

        SoundManager.Play(Sfx.Boom);
        if (CameraFollow3D.Instance != null) CameraFollow3D.Instance.Shake(0.2f, 0.25f);
        SpawnRing(new Color(1f, 0.45f, 0.15f, 0.95f), radius, 0.35f);
    }

    void DoIceSlow(int level)
    {
        float slow = SkillLibrary.IceSlowPercent(level) / 100f;
        float dur = SkillLibrary.IceDuration(level);
        float radius = SkillLibrary.IceRadius(level);

        foreach (var e in EnemyHealth.All)
        {
            if (e == null) continue;
            if (FlatDist(e.transform.position, transform.position) <= radius)
                e.ApplyChill(slow, dur);
        }

        SoundManager.Play(Sfx.Place);
        SpawnRing(new Color(0.35f, 0.85f, 1f, 0.95f), radius, 0.4f);
    }

    void Update()
    {
        var ph = PlayerHealth.Instance;
        if (ph == null || ph.IsDead) return;

        float dt = Time.deltaTime;
        if (speedTimer > 0f) speedTimer -= dt;

        var inv = VaultInventory.Instance;
        bool useBlades = inv != null && inv.ActiveWeapon == SkillId.SpinningBlade;
        int want = useBlades ? SkillLibrary.BladeCount(inv.Level(SkillId.SpinningBlade)) : 0;

        if (want != bladeCount) RebuildBlades(want);
        if (want <= 0) return;

        bladeAngle += spinSpeed * SpeedMultiplier * dt;
        for (int i = 0; i < blades.Count; i++)
        {
            float a = (bladeAngle + i * 360f / blades.Count) * Mathf.Deg2Rad;
            blades[i].position = transform.position + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * orbitRadius;
        }

        bladeTimer -= dt;
        if (bladeTimer > 0f) return;
        bladeTimer = bladeHitInterval;

        float dmg = SkillLibrary.BladeDamage(inv.Level(SkillId.SpinningBlade)) * DamageMult();
        var enemies = new List<EnemyHealth>(EnemyHealth.All);
        var thorns = new List<ThornProjectile>(ThornProjectile.All);

        foreach (var b in blades)
        {
            foreach (var e in enemies)
            {
                if (e != null && FlatDist(e.transform.position, b.position) < 1.4f)
                    e.TakeDamage(dmg);
            }
            foreach (var th in thorns)
            {
                if (th != null && FlatDist(th.transform.position, b.position) < 1.6f)
                    Destroy(th.gameObject);
            }
        }
    }

    void RebuildBlades(int count)
    {
        foreach (var b in blades)
            if (b != null) Destroy(b.gameObject);
        blades.Clear();

        for (int i = 0; i < count; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.name = "SpinningBlade";
            go.transform.localScale = new Vector3(1.1f, 0.06f, 1.1f);
            if (bladeMaterial != null)
            {
                go.GetComponent<Renderer>().sharedMaterial = bladeMaterial;
            }
            else
            {
                var r = go.GetComponent<Renderer>();
                r.material.SetColor("_BaseColor", new Color(0.6f, 0.9f, 1f));
            }
            blades.Add(go.transform);
        }
        bladeCount = count;
    }

    float DamageMult()
    {
        var shoot = GetComponent<AutoShoot>();
        return shoot != null ? shoot.damageMultiplier : 1f;
    }

    static float FlatDist(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    void SpawnRing(Color color, float maxRadius, float duration)
    {
        var go = new GameObject("SkillRing");
        go.transform.position = new Vector3(transform.position.x, 0.15f, transform.position.z);
        var ring = go.AddComponent<SkillRing>();
        ring.Init(color, maxRadius, duration);
    }
}
