using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public static readonly List<EnemyHealth> All = new List<EnemyHealth>();
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    public float maxHealth = 30f;
    public GameObject deathEffect;
    public GameObject damageTextPrefab;
    public GameObject gemPrefab;
    public int gemCount = 1;
    public bool priorityTarget;
    public System.Action OnDied;
    public float HealthFraction { get { return maxHealth > 0f ? health / maxHealth : 0f; } }

    float health;
    bool dead;
    float flashTimer;
    float burnTimer, burnTick, burnDps;
    float chillTimer;
    float baseChase, baseSpitter, baseBrute;
    int tint;
    Renderer[] rends;
    MaterialPropertyBlock mpb;
    EnemyChase chase;
    SpitterAI spitter;
    BruteAI brute;

    void Awake()
    {
        rends = GetComponentsInChildren<Renderer>();
        mpb = new MaterialPropertyBlock();
        chase = GetComponent<EnemyChase>();
        spitter = GetComponent<SpitterAI>();
        brute = GetComponent<BruteAI>();
    }

    void OnEnable() { health = maxHealth; All.Add(this); }
    void OnDisable() { All.Remove(this); }

    public void SetMaxHealth(float m)
    {
        maxHealth = m;
        health = m;
    }

    public void ApplyBurn(float dps, float duration)
    {
        burnDps = Mathf.Max(burnDps, dps);
        burnTimer = Mathf.Max(burnTimer, duration);
    }

    public void ApplyChill(float slow, float duration)
    {
        if (chillTimer <= 0f)
        {
            if (chase != null) { baseChase = chase.speed; chase.speed = baseChase * (1f - slow); }
            if (spitter != null) { baseSpitter = spitter.speed; spitter.speed = baseSpitter * (1f - slow); }
            if (brute != null) { baseBrute = brute.walkSpeed; brute.walkSpeed = baseBrute * (1f - slow); }
        }
        chillTimer = Mathf.Max(chillTimer, duration);
    }

    void EndChill()
    {
        if (chase != null) chase.speed = baseChase;
        if (spitter != null) spitter.speed = baseSpitter;
        if (brute != null) brute.walkSpeed = baseBrute;
    }

    void SetTint(int state)
    {
        if (state == tint) return;
        tint = state;
        if (state == 0)
        {
            foreach (var r in rends) r.SetPropertyBlock(null);
            return;
        }
        mpb.SetColor(BaseColorId, state == 1 ? new Color(0.9f, 0.35f, 0.1f) : new Color(0.3f, 0.7f, 0.9f));
        foreach (var r in rends) r.SetPropertyBlock(mpb);
    }

    void Update()
    {
        if (dead) return;

        if (burnTimer > 0f)
        {
            burnTimer -= Time.deltaTime;
            burnTick -= Time.deltaTime;
            if (burnTick <= 0f)
            {
                burnTick = 0.5f;
                TakeDamage(burnDps * 0.5f, true);
                if (dead) return;
            }
            if (burnTimer <= 0f) burnDps = 0f;
        }

        if (chillTimer > 0f)
        {
            chillTimer -= Time.deltaTime;
            if (chillTimer <= 0f) EndChill();
        }

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f) tint = -1;
            return;
        }

        SetTint(burnTimer > 0f ? 1 : (chillTimer > 0f ? 2 : 0));
    }

    public void TakeDamage(float dmg, bool quiet = false)
    {
        if (dead) return;
        health -= dmg;

        if (!quiet)
        {
            SoundManager.Play(Sfx.Hit, 0.5f);
            mpb.SetColor(BaseColorId, Color.white);
            foreach (var r in rends) r.SetPropertyBlock(mpb);
            flashTimer = 0.08f;
            tint = -1;

            if (damageTextPrefab != null)
            {
                var g = Instantiate(damageTextPrefab, transform.position + Vector3.up * 1.8f, Quaternion.identity);
                var ft = g.GetComponent<FloatingText>();
                if (ft != null) ft.Setup(Mathf.RoundToInt(dmg).ToString());
            }
        }

        if (health <= 0f)
        {
            dead = true;
            SoundManager.Play(Sfx.Die, 0.7f);
            RunStats.Kills++;
            if (deathEffect != null) Instantiate(deathEffect, transform.position, Quaternion.identity);
            if (gemPrefab != null)
            {
                for (int i = 0; i < gemCount; i++)
                {
                    Vector2 off = gemCount > 1 ? Random.insideUnitCircle * 2.5f : Vector2.zero;
                    Instantiate(gemPrefab, new Vector3(transform.position.x + off.x, 0.5f, transform.position.z + off.y), Quaternion.identity);
                }
            }
            if (OnDied != null) OnDied();
            Destroy(gameObject);
        }
    }
}