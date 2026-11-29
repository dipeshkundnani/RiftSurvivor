using UnityEngine;

public enum RelicKind { Weapon, Core, Rune }
public enum RelicId { StarlightBow, SunfireCore, CryoCrystal, EchoRune, OrbitingChakram }

public class RelicDef
{
    public RelicId id;
    public string name;
    public RelicKind kind;
    public int width;
    public int height;
    public Color color;
    public string blurb;
}

public static class RelicLibrary
{
    public static readonly RelicDef[] All = new RelicDef[]
    {
        new RelicDef { id = RelicId.StarlightBow, name = "Bow", kind = RelicKind.Weapon, width = 3, height = 1,
            color = new Color(1f, 0.76f, 0.29f), blurb = "Shoots piercing arrows." },
        new RelicDef { id = RelicId.SunfireCore, name = "Fire Stone", kind = RelicKind.Core, width = 2, height = 2,
            color = new Color(1f, 0.48f, 0.16f), blurb = "Burns nearby enemies. Touching weapons get more damage and burn." },
        new RelicDef { id = RelicId.CryoCrystal, name = "Ice Stone", kind = RelicKind.Core, width = 1, height = 2,
            color = new Color(0.1f, 0.9f, 1f), blurb = "Less damage taken. Touching weapons slow enemies." },
        new RelicDef { id = RelicId.EchoRune, name = "Speed Rune", kind = RelicKind.Rune, width = 1, height = 1,
            color = new Color(0.61f, 0.36f, 1f), blurb = "Faster attacks. Touching weapons shoot an extra shot." },
        new RelicDef { id = RelicId.OrbitingChakram, name = "Spinning Blade", kind = RelicKind.Weapon, width = 2, height = 1,
            color = new Color(0.96f, 0.97f, 1f), blurb = "A blade that circles you. Touching 2 stones makes it bigger and blocks shots." }
    };

    public static RelicDef Get(RelicId id)
    {
        foreach (var d in All)
            if (d.id == id) return d;
        return null;
    }
}