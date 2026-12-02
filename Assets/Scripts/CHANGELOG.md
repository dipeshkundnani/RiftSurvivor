# Rift Walker - CHANGELOG (newest first)

Claude appends an entry after every change. The user can copy each entry as the Git commit message.

## 2026-12-02 (vault, part 1 of 5)
- New scripts SkillData.cs (SkillId, SkillKind, SkillDef, SkillLibrary: Bow, Spinning Blade, Fire Burst, Ice Slow, Speed Boost with level scaling and descriptions) and VaultInventory.cs (owned items and levels, active weapon, per-skill cooldowns, queued magic cast, 10 s vault open cooldown). Nothing uses them yet; the old grid still runs.
- Vault decisions: level-up cards offer new items and upgrades plus a few stat cards; the player starts a run with the Bow only.

## 2026-11-30 (branch rift-survivor-realms, landscape groundwork)
- Camera: CameraFollow3D has Landscape Zoom Out (0.9 on wide screens) and an optional Field Of View override.
- Spawning: WaveSpawner spawns enemies just outside the camera view (computed from the camera, new Cam field); bosses accept any spot after 8 tries.
- Input: FloatingJoystick covers the whole screen by default (tick Left Half Only in the Inspector to restrict it) and tracks one finger, so a second touch can't cancel movement.
- UI: new SafeAreaFitter script (put it on a full-screen panel holding the HUD); SanctuaryUI lays the upgrade rows out in two columns.
- Decisions: the Skill Grid is replaced by a vault of weapons and magic skills (opens anytime, game pauses, 10 s cooldown). Build order: landscape, vault, enemy setup, realms and bosses, camp.

## 2026-11-29
- Wording: Survivor.io-style plain names in scripts (RelicData, LevelUpUI, VaultUI, VaultCalc, MetaUpgrades, SanctuaryUI, HomeStats, RunRewards, WaveSpawner, VoidTitan, TutorialHints). Gems, XP Orbs, Skill Vault, Skill Upgrades, Warden, Boss. Wave 3 banner "WARDEN COMING!", enrage banner "THE BOSS IS ANGRY!".
- Heroes: HeroApply.cs now has Kael Model and Lyra Model slots and turns on the one matching the selected hero (falls back to the old colour tint if the slots are empty).
- Player prefab (user, in Unity): Model_Kael = Soldier_Male, Model_Lyra = Soldier_Female, slots filled.
- Tool: Assets/Editor/ExportCanvasHierarchy.cs (Tools > Export Canvas Hierarchy) writes the open scene's Canvas tree to Assets/CanvasHierarchy.txt. Safe to delete.
- Docs: CONTEXT.md created (game memory, design numbers, roadmap, script map, coding conventions, release checklist).
- Unity (user): scene and prefab labels updated to the new wording; MainMenu panel title now SKILL UPGRADES.
