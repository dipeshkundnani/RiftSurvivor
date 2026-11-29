using System.Collections.Generic;
using UnityEngine;

public class RelicEffects : MonoBehaviour
{
    public Material auraMaterial;
    public Material bladeMaterial;
    public float auraRadius = 3.5f;
    public float orbitRadius = 2.6f;
    public float spinSpeed = 200f;

    GameObject aura;
    readonly List<Transform> blades = new List<Transform>();
    float auraTimer;
    float bladeTimer;
    float angle;
    int bladeCount = -1;
    bool bladeBig;

    static float Flat(Vector3 v)
    {
        v.y = 0f;
        return v.magnitude;
    }

    void Start()
    {
        aura = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(aura.GetComponent<Collider>());
        aura.name = "BurnAura";
        aura.transform.localScale = new Vector3(auraRadius * 2f, 0.02f, auraRadius * 2f);
        if (auraMaterial != null) aura.GetComponent<Renderer>().sharedMaterial = auraMaterial;
        aura.SetActive(false);
    }

    void RebuildBlades(int n, bool big)
    {
        foreach (var b in blades)
            if (b != null) Destroy(b.gameObject);
        blades.Clear();
        for (int i = 0; i < n; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(go.GetComponent<Collider>());
            go.name = "ChakramBlade";
            float d = big ? 1.5f : 1f;
            go.transform.localScale = new Vector3(d, 0.05f, d);
            if (bladeMaterial != null) go.GetComponent<Renderer>().sharedMaterial = bladeMaterial;
            blades.Add(go.transform);
        }
        bladeCount = n;
        bladeBig = big;
    }

    void Update()
    {
        var vm = VaultManager.Instance;
        var ph = PlayerHealth.Instance;
        if (vm == null || vm.Summary == null || ph == null || ph.IsDead) return;

        var s = vm.Summary;
        float dt = Time.deltaTime;

        aura.SetActive(s.burnAura);
        if (s.burnAura)
        {
            aura.transform.position = new Vector3(transform.position.x, 0.06f, transform.position.z);
            auraTimer -= dt;
            if (auraTimer <= 0f)
            {
                auraTimer = 0.5f;
                foreach (var e in EnemyHealth.All)
                    if (Flat(e.transform.position - transform.position) < auraRadius)
                        e.ApplyBurn(5f, 1.5f);
            }
        }

        WeaponResult chak = null;
        foreach (var w in s.weapons)
            if (w.relic.def.id == RelicId.OrbitingChakram) chak = w;

        int want = chak == null ? 0 : 1 + chak.extraProjectiles;
        bool big = chak != null && chak.big;
        if (want != bladeCount || big != bladeBig) RebuildBlades(want, big);
        if (chak == null) return;

        angle += spinSpeed * dt;
        float r = orbitRadius * (big ? 1.3f : 1f);
        for (int i = 0; i < blades.Count; i++)
        {
            float a = (angle + i * 360f / blades.Count) * Mathf.Deg2Rad;
            blades[i].position = transform.position + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
        }

        bladeTimer -= dt;
        if (bladeTimer > 0f) return;
        bladeTimer = 0.3f;

        var shoot = GetComponent<AutoShoot>();
        float mult = shoot != null ? shoot.damageMultiplier : 1f;
        float dmg = 8f * mult * (1f + chak.damageBonus);
        float hitR = big ? 1.5f : 1f;

        foreach (var b in blades)
        {
            foreach (var e in EnemyHealth.All)
            {
                if (Flat(e.transform.position - b.position) < hitR + 0.4f)
                {
                    e.TakeDamage(dmg);
                    if (chak.burn) e.ApplyBurn(5f, 2f);
                    if (chak.slow > 0f) e.ApplyChill(chak.slow, 1.5f);
                }
            }
            if (chak.deflect)
            {
                foreach (var th in ThornProjectile.All.ToArray())
                    if (th != null && Flat(th.transform.position - b.position) < hitR + 0.6f)
                        Destroy(th.gameObject);
            }
        }
    }
}