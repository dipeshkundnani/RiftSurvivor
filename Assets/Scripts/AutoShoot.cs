using UnityEngine;

public class AutoShoot : MonoBehaviour
{
    public Bullet3D bulletPrefab;
    public float fireRate = 3f;
    public float range = 7f;
    public float damageMultiplier = 1f;
    float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        var inv = VaultInventory.Instance;
        if (inv != null && inv.ActiveWeapon != SkillId.Bow) return;

        EnemyHealth target = FindTarget();
        if (target == null) return;

        Vector3 dir = target.transform.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) return;

        int bowLevel = inv != null ? inv.Level(SkillId.Bow) : 1;
        float bowMult = SkillLibrary.BowDamageMult(bowLevel);
        int count = 1 + SkillLibrary.BowExtraArrows(bowLevel);

        for (int i = 0; i < count; i++)
        {
            float offset = (i - (count - 1) * 0.5f) * 9f;
            var b = Instantiate(bulletPrefab, transform.position, Quaternion.LookRotation(dir) * Quaternion.Euler(0f, offset, 0f));
            b.damage *= damageMultiplier * bowMult;
            b.pierce = 1;
            b.AimAt(target);
        }

        float speedMult = SkillCombat.Instance != null ? SkillCombat.Instance.SpeedMultiplier : 1f;
        SoundManager.Play(Sfx.Shoot, 0.6f);
        timer = 1f / (fireRate * speedMult);
    }

    EnemyHealth FindTarget()
    {
        EnemyHealth best = null;
        EnemyHealth bestPriority = null;
        float bestSqr = range * range;
        float bestPrioSqr = range * range;
        foreach (var e in EnemyHealth.All)
        {
            float d = (e.transform.position - transform.position).sqrMagnitude;
            if (d < bestSqr) { bestSqr = d; best = e; }
            if (e.priorityTarget && d < bestPrioSqr) { bestPrioSqr = d; bestPriority = e; }
        }
        return bestPriority != null ? bestPriority : best;
    }
}