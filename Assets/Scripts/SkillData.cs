using UnityEngine;

public enum SkillId { Bow, SpinningBlade, FireBurst, IceSlow, SpeedBoost }

public enum SkillKind { Weapon, Magic }

public class SkillDef
{
    public SkillId id;
    public string name;
    public SkillKind kind;
    public string blurb;
    public Color color;
    public int maxLevel = 5;
}

// Every weapon and magic skill in the game, plus how each one scales with its level (1 to 5).
public static class SkillLibrary
{
    public static readonly SkillDef[] All =
    {
        new SkillDef { id = SkillId.Bow, name = "Bow", kind = SkillKind.Weapon,
            color = new Color(1f, 0.76f, 0.29f), blurb = "Shoots piercing arrows." },
        new SkillDef { id = SkillId.SpinningBlade, name = "Spinning Blade", kind = SkillKind.Weapon,
            color = new Color(0.6f, 0.9f, 1f), blurb = "Blades circle you and cut enemies." },
        new SkillDef { id = SkillId.FireBurst, name = "Fire Burst", kind = SkillKind.Magic,
            color = new Color(1f, 0.45f, 0.15f), blurb = "Explodes around you." },
        new SkillDef { id = SkillId.IceSlow, name = "Ice Slow", kind = SkillKind.Magic,
            color = new Color(0.35f, 0.85f, 1f), blurb = "Slows every enemy nearby." },
        new SkillDef { id = SkillId.SpeedBoost, name = "Speed Boost", kind = SkillKind.Magic,
            color = new Color(0.7f, 1f, 0.4f), blurb = "Your weapon attacks much faster." },
    };

    public static SkillDef Get(SkillId id)
    {
        foreach (var d in All)
            if (d.id == id) return d;
        return null;
    }

    // ----- Weapons -----
    public static float BowDamageMult(int level) { return 1f + 0.2f * (level - 1); }
    public static int BowExtraArrows(int level) { return level >= 5 ? 2 : (level >= 3 ? 1 : 0); }

    public static int BladeCount(int level) { return 2 + (level - 1); }
    public static float BladeDamage(int level) { return 15f + 5f * (level - 1); }

    // ----- Magic skills -----
    public static float FireDamage(int level) { return 60f + 20f * (level - 1); }
    public static float FireRadius(int level) { return 6f + 0.5f * (level - 1); }
    public static float FireCooldown(int level) { return 12f - 1f * (level - 1); }

    public static float IceSlowPercent(int level) { return 50f + 5f * (level - 1); }
    public static float IceDuration(int level) { return 4f + 0.5f * (level - 1); }
    public static float IceRadius(int level) { return 8f + 0.5f * (level - 1); }
    public static float IceCooldown(int level) { return 15f - 1f * (level - 1); }

    public static float SpeedPercent(int level) { return 50f + 10f * (level - 1); }
    public static float SpeedDuration(int level) { return 5f + 0.5f * (level - 1); }
    public static float SpeedCooldown(int level) { return 20f - 1.5f * (level - 1); }

    public static float Cooldown(SkillId id, int level)
    {
        switch (id)
        {
            case SkillId.FireBurst: return FireCooldown(level);
            case SkillId.IceSlow: return IceCooldown(level);
            case SkillId.SpeedBoost: return SpeedCooldown(level);
            default: return 0f;
        }
    }

    // Short text for a card or the vault: what the item does at this level.
    public static string Describe(SkillId id, int level)
    {
        switch (id)
        {
            case SkillId.Bow:
                return "+" + Mathf.RoundToInt((BowDamageMult(level) - 1f) * 100f) + "% damage, +" + BowExtraArrows(level) + " arrows";
            case SkillId.SpinningBlade:
                return BladeCount(level) + " blades, " + Mathf.RoundToInt(BladeDamage(level)) + " damage each hit";
            case SkillId.FireBurst:
                return Mathf.RoundToInt(FireDamage(level)) + " damage in " + FireRadius(level).ToString("0.#") + " range, every " + FireCooldown(level).ToString("0.#") + "s";
            case SkillId.IceSlow:
                return "Slows " + Mathf.RoundToInt(IceSlowPercent(level)) + "% for " + IceDuration(level).ToString("0.#") + "s, every " + IceCooldown(level).ToString("0.#") + "s";
            case SkillId.SpeedBoost:
                return "+" + Mathf.RoundToInt(SpeedPercent(level)) + "% attack speed for " + SpeedDuration(level).ToString("0.#") + "s, every " + SpeedCooldown(level).ToString("0.#") + "s";
        }
        return "";
    }
}
