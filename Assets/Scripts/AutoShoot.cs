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

        EnemyHealth target = FindTarget();
        if (target == null) return;

        Vector3 dir = target.transform.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) return;

        WeaponResult bow = null;
        float speedBonus = 0f;
        var vm = VaultManager.Instance;
        if (vm != null && vm.Summary != null)
        {
            speedBonus = vm.Summary.attackSpeedBonus;
            foreach (var w in vm.Summary.weapons)
                if (w.relic.def.id == RelicId.StarlightBow) bow = w;
        }

        int count = 1 + (bow != null ? bow.extraProjectiles : 0);
        for (int i = 0; i < count; i++)
        {
            float offset = (i - (count - 1) * 0.5f) * 9f;
            var b = Instantiate(bulletPrefab, transform.position, Quaternion.LookRotation(dir) * Quaternion.Euler(0f, offset, 0f));
            b.damage *= damageMultiplier * (1f + (bow != null ? bow.damageBonus : 0f));
            b.pierce = 1;
            if (bow != null && bow.burn) { b.burnDps = 6f; b.burnTime = 3f; }
            if (bow != null && bow.slow > 0f) { b.slow = bow.slow; b.chillTime = 2f; }
            b.AimAt(target);
        }

        SoundManager.Play(Sfx.Shoot, 0.6f);
        timer = 1f / (fireRate * (1f + speedBonus));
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