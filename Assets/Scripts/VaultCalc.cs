using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class WeaponResult
{
    public PlacedRelic relic;
    public float damageBonus;
    public bool burn;
    public float slow;
    public int extraProjectiles;
    public bool big;
    public bool deflect;
}

public class VaultSummary
{
    public List<WeaponResult> weapons = new List<WeaponResult>();
    public bool burnAura;
    public float armorBonus;
    public float attackSpeedBonus;
}

public static class VaultCalc
{
    public static VaultSummary Compute(VaultGrid grid)
    {
        var s = new VaultSummary();

        foreach (var p in grid.Placed)
        {
            switch (p.def.id)
            {
                case RelicId.SunfireCore: s.burnAura = true; break;
                case RelicId.CryoCrystal: s.armorBonus += 0.15f; break;
                case RelicId.EchoRune: s.attackSpeedBonus += 0.10f; break;
            }
        }

        foreach (var p in grid.Placed)
        {
            if (p.def.kind != RelicKind.Weapon) continue;

            var r = new WeaponResult { relic = p };
            int cores = 0;

            foreach (var t in grid.Touching(p))
            {
                switch (t.def.id)
                {
                    case RelicId.SunfireCore:
                        r.damageBonus += 0.30f;
                        r.burn = true;
                        cores++;
                        break;
                    case RelicId.CryoCrystal:
                        r.slow = 0.40f;
                        cores++;
                        break;
                    case RelicId.EchoRune:
                        r.extraProjectiles += 1;
                        break;
                }
            }

            if (p.def.id == RelicId.OrbitingChakram && cores >= 2)
            {
                r.big = true;
                r.deflect = true;
            }

            s.weapons.Add(r);
        }

        return s;
    }

    public static string Describe(VaultSummary s)
    {
        var sb = new StringBuilder();

        foreach (var w in s.weapons)
        {
            var parts = new List<string>();
            if (w.damageBonus > 0f) parts.Add("+" + Mathf.RoundToInt(w.damageBonus * 100f) + "% damage");
            if (w.burn) parts.Add("burn");
            if (w.slow > 0f) parts.Add("slow (" + Mathf.RoundToInt(w.slow * 100f) + "%)");
            if (w.extraProjectiles > 0) parts.Add("+" + w.extraProjectiles + " projectile" + (w.extraProjectiles > 1 ? "s" : ""));
            if (w.big) parts.Add("bigger");
            if (w.deflect) parts.Add("deflects projectiles");
            sb.AppendLine(w.relic.def.name + ": " + (parts.Count > 0 ? string.Join(", ", parts.ToArray()) : "no bonuses"));
        }

        var g = new List<string>();
        if (s.burnAura) g.Add("fire aura");
        if (s.armorBonus > 0f) g.Add("+" + Mathf.RoundToInt(s.armorBonus * 100f) + "% armor");
        if (s.attackSpeedBonus > 0f) g.Add("+" + Mathf.RoundToInt(s.attackSpeedBonus * 100f) + "% attack speed");
        sb.AppendLine("Extra: " + (g.Count > 0 ? string.Join(", ", g.ToArray()) : "none"));

        return sb.ToString();
    }
}