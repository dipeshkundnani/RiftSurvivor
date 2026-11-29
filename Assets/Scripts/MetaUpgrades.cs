public class MetaDef
{
    public string id;
    public string name;
    public string desc;
    public int maxLevel;
}

public static class MetaUpgrades
{
    public static readonly MetaDef[] All =
    {
        new MetaDef { id = "vitality", name = "Max Health", desc = "+20 max health", maxLevel = 5 },
        new MetaDef { id = "velocity", name = "Move Speed", desc = "+10% move speed", maxLevel = 5 },
        new MetaDef { id = "magnet", name = "Magnet Range", desc = "+25% XP pickup range", maxLevel = 5 },
        new MetaDef { id = "might", name = "Damage", desc = "+10% damage", maxLevel = 5 },
        new MetaDef { id = "grid", name = "Expanded Vault", desc = "Start with a bigger vault (5x5)", maxLevel = 1 }
    };

    public static int Get(string id)
    {
        var d = SaveManager.Data;
        switch (id)
        {
            case "vitality": return d.vitality;
            case "velocity": return d.velocity;
            case "magnet": return d.magnet;
            case "might": return d.might;
            default: return d.grid;
        }
    }

    static void Set(string id, int v)
    {
        var d = SaveManager.Data;
        switch (id)
        {
            case "vitality": d.vitality = v; break;
            case "velocity": d.velocity = v; break;
            case "magnet": d.magnet = v; break;
            case "might": d.might = v; break;
            default: d.grid = v; break;
        }
    }

    public static int Cost(MetaDef def, int level)
    {
        return def.id == "grid" ? 500 : 50 * (level + 1);
    }

    public static bool TryBuy(MetaDef def)
    {
        int lv = Get(def.id);
        if (lv >= def.maxLevel) return false;
        int cost = Cost(def, lv);
        var d = SaveManager.Data;
        if (d.shards < cost) return false;
        d.shards -= cost;
        Set(def.id, lv + 1);
        SaveManager.Save();
        return true;
    }
}