# Rift Walker - CHANGELOG (newest first)

Claude appends an entry after every change. The user can copy each entry as the Git commit message.

## 2026-11-29
- Wording: Survivor.io-style plain names in scripts (RelicData, LevelUpUI, VaultUI, VaultCalc, MetaUpgrades, SanctuaryUI, HomeStats, RunRewards, WaveSpawner, VoidTitan, TutorialHints). Gems, XP Orbs, Skill Vault, Skill Upgrades, Warden, Boss. Wave 3 banner "WARDEN COMING!", enrage banner "THE BOSS IS ANGRY!".
- Heroes: HeroApply.cs now has Kael Model and Lyra Model slots and turns on the one matching the selected hero (falls back to the old colour tint if the slots are empty).
- Player prefab (user, in Unity): Model_Kael = Soldier_Male, Model_Lyra = Soldier_Female, slots filled.
- Tool: Assets/Editor/ExportCanvasHierarchy.cs (Tools > Export Canvas Hierarchy) writes the open scene's Canvas tree to Assets/CanvasHierarchy.txt. Safe to delete.
- Docs: CONTEXT.md created (game memory, design numbers, roadmap, script map, coding conventions, release checklist).
- Unity (user): scene and prefab labels updated to the new wording; MainMenu panel title now SKILL UPGRADES.
