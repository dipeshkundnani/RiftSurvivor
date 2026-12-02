using System;
using System.Collections.Generic;
using UnityEngine;

// What the player owns during a run: weapons and magic skills with their levels,
// which weapon is active, each magic skill's own cooldown, and the vault's open cooldown.
// One of these lives in the Game scene. It resets every run.
public class VaultInventory : MonoBehaviour
{
    public static VaultInventory Instance;

    public SkillId startWeapon = SkillId.Bow;
    [Tooltip("Seconds before the vault can be opened again after it is closed.")]
    public float openCooldown = 10f;

    public event Action OnChanged;

    readonly Dictionary<SkillId, int> levels = new Dictionary<SkillId, int>();
    readonly Dictionary<SkillId, float> magicCooldowns = new Dictionary<SkillId, float>();

    float openTimer;
    bool hasPending;
    SkillId pending;

    public SkillId ActiveWeapon { get; private set; }
    public bool CanOpen { get { return openTimer <= 0f; } }
    public float OpenCooldownRemaining { get { return Mathf.Max(0f, openTimer); } }
    public bool HasPendingCast { get { return hasPending; } }
    public SkillId PendingCast { get { return pending; } }

    void Awake()
    {
        Instance = this;
        Add(startWeapon);
        ActiveWeapon = startWeapon;
    }

    void Update()
    {
        if (openTimer > 0f) openTimer -= Time.deltaTime;

        if (magicCooldowns.Count > 0)
        {
            var keys = new List<SkillId>(magicCooldowns.Keys);
            foreach (var k in keys)
                if (magicCooldowns[k] > 0f) magicCooldowns[k] -= Time.deltaTime;
        }
    }

    // ----- What the player owns -----
    public bool Owns(SkillId id) { return levels.ContainsKey(id); }

    public int Level(SkillId id)
    {
        int l;
        return levels.TryGetValue(id, out l) ? l : 0;
    }

    public bool CanUpgrade(SkillId id)
    {
        var def = SkillLibrary.Get(id);
        return def != null && Owns(id) && Level(id) < def.maxLevel;
    }

    public void Add(SkillId id)
    {
        if (Owns(id)) return;
        levels[id] = 1;
        magicCooldowns[id] = 0f;
        Changed();
    }

    public void Upgrade(SkillId id)
    {
        if (!CanUpgrade(id)) return;
        levels[id] = Level(id) + 1;
        Changed();
    }

    public List<SkillId> Owned(SkillKind kind)
    {
        var list = new List<SkillId>();
        foreach (var d in SkillLibrary.All)
            if (d.kind == kind && Owns(d.id)) list.Add(d.id);
        return list;
    }

    // ----- Weapons -----
    public void SetActiveWeapon(SkillId id)
    {
        var def = SkillLibrary.Get(id);
        if (def == null || def.kind != SkillKind.Weapon || !Owns(id)) return;
        if (ActiveWeapon == id) return;
        ActiveWeapon = id;
        Changed();
    }

    // ----- Magic skills -----
    public float MagicCooldownRemaining(SkillId id)
    {
        float t;
        return magicCooldowns.TryGetValue(id, out t) ? Mathf.Max(0f, t) : 0f;
    }

    public bool MagicReady(SkillId id)
    {
        var def = SkillLibrary.Get(id);
        return def != null && def.kind == SkillKind.Magic && Owns(id) && MagicCooldownRemaining(id) <= 0f;
    }

    // Choose a magic skill in the vault. It fires when the vault closes.
    public bool QueueCast(SkillId id)
    {
        if (!MagicReady(id)) return false;
        hasPending = true;
        pending = id;
        Changed();
        return true;
    }

    public void ClearPendingCast()
    {
        if (!hasPending) return;
        hasPending = false;
        Changed();
    }

    // Called by the skill itself when it fires: starts that skill's own cooldown.
    public void StartMagicCooldown(SkillId id)
    {
        magicCooldowns[id] = SkillLibrary.Cooldown(id, Level(id));
    }

    // ----- The vault's own cooldown -----
    public void StartOpenCooldown() { openTimer = openCooldown; }

    void Changed()
    {
        if (OnChanged != null) OnChanged();
    }
}
