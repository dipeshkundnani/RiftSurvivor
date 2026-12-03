# Work Queue List 
## Next works to do remember list to perform next 

# RULE: add all work or steps to perform here and update with new work queue and old work status every time before touching code

To give Rift Survivor: Cursed Realms the polished look and feel of a modern Idle RPG / Fantasy Survival game (while staying aligned with gamedevdirection.md), here are the biggest remaining upgrades, ordered by impact:

1. Visual & Character Polish (Biggest "Look" Upgrade)
Swap Placeholder Enemies for Fantasy 3D Models: You already have fantasy .fbx models in Assets/Models/QuaterniusCharacters/ (Goblins, Witch, Knight, Zombie, Wizard). Replacing the placeholder enemy/boss meshes and wiring walk/attack animations will immediately transform the game's look.
UI Icons Instead of Text-Only Buttons: Add clean icons to DashButton, VaultButton, PauseButton, LevelUpPanel cards, VaultPanel skill cards, and HealthBar/XPBar/Gems so the UI reads like a mobile Idle RPG at a glance.
Combat VFX & Projectiles: Replace basic primitive shapes (capsules/cylinders) with stylized arrows, glowing blade trails, hit sparks, and colored floating damage numbers.

STATUS: 

2. The Dimensional Camp (Core Idle RPG Progression)

This is what makes the game feel like an Idle RPG rather than just an arena shooter:

In-World Sanctuary & Shield Dome: A visible Dimensional Core + glowing Protective Dome in the arena that visibly dims or cracks as a Boss damages Shield Power, while keeping the camp buildings intact.
Place / Recall Button: A third circular button in the bottom-right thumb arc to summon or recall the camp (with cooldown and partial shield restore).
Camp Facilities & Passive Generation:
Energy Generator (passively generates Dimensional Camp Energy).
Healing Facility (restores survivor HP when standing inside the camp).
Storage & Upgrade UI (spend collected realm resources to restore Shield Power, upgrade facilities, and boost stats permanently).

STATUS: 

3. Realm Selection & Multi-Chapter Loop
Realm Select / World Map in MainMenu: Instead of jumping straight into one arena, show a clean Realm Selector (e.g., Greenwood Forest → Cursed Swamp → Shadow Mountains) with locked/unlocked states, boss previews, and realm rewards.
Per-Realm Atmosphere: Distinct ground/cliff materials, lighting, and enemy pools per realm via RealmConfig ScriptableObjects.

STATUS: 

4. Audio & UI "Juice"
Real Fantasy Audio: Replace the code-generated placeholder beeps in SoundManager.cs (Assets/Audio is currently empty) with crisp bow, blade, magic, hit, and UI sounds + fantasy background music.
UI Polish: Add smooth pop-in animations on LevelUpPanel/VaultPanel, a delayed white/yellow "drain" bar behind HealthBar/BossBar, and animated Gem/Reward counters on VictoryPanel & GameOverPanel.

STATUS: 

--add more work queues here--