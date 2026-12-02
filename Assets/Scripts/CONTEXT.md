# Rift Walker: Relic Survivor - CONTEXT (read first, every session)

NEW DIRECTION (Nov 30, 2026): work is on branch rift-survivor-realms, see Assets/gamedevdirection.md (Cursed Realms: landscape, realms, Dimensional Camp). The Skill Vault grid is replaced by a vault of weapons and magic skills (opens anytime, game pauses, 10 s cooldown). Build order: landscape, vault, enemy setup, realms and bosses, camp. Sections below describe the previous concept until updated.

Single source of truth for the game. Read it fully before any work, then read CHANGELOG.md in this folder. When a decision or day changes, confirm with the user, then update memory, this file and CHANGELOG.md.

## 1. Working rules
- Ask questions and clear doubts BEFORE writing code or moving to the next step.
- Unity steps: exact click paths, what to look for, step by step. The user is a complete beginner in Unity.
- Claude writes the code; the user assembles and tests it in Unity and on the phone.
- With every feature, also raise UI, UX and visual design toward professional studio quality (Z Survivor / Survivor.io).
- Usage limit is low: favor the shortest path to release; art polish can come later.
- Keep this file updated after each Day. When the file connector is on, re-read Assets\Scripts directly instead of asking the user to paste code.

## 2. Project snapshot
- Top-down 3D mobile survivor with its own story. Title "Rift Walker: Relic Survivor" (alt "Aether Vault"). Solo dev, about 3 h/day.
- Unity 6000.3.27f2, URP, Android / Google Play, portrait one-thumb, new Input System. Test phone: Redmi (Android 15).
- Story: Kael (M) or Lyra (F) is pulled through a rift into Aethelgard, the Shattered Realm; talking artifact Astral Core; goal is to light 7 Primal Beacons. Release one = Chapter 1 only.
- Twist: Aether Vault grid inventory with adjacency synergies, plus Rift Dash. Astral Overdrive (line-of-4 bonus) waits for an update.
- Money: rewarded ads only (AdMob and Play Console accounts ready). Launch ads: Phoenix Rebirth revive (once per run) and double Astral Shards. Goal: $100 payout minimum, ideally $150-200/month.
- Dev PC: Windows 11, 16 GB, AMD Radeon 740M. Open Unity from the desktop shortcut with -force-d3d11 (Direct3D 12 crashes it). Ctrl+S often, back up the folder daily.
- Path: D:\XByte Studios Games\Rift Walker Relic Survivor\Rift Walker Relic Survivor (Assets\Scripts, Assets\Editor, Assets\Prefabs).

## 2b. In-game wording (Survivor.io style, plain words; player-visible text only, script names stay)
- Skill Cards (relic cards), Skill Vault (Aether Vault), Gems (the currency, was Astral Shards), XP Orbs (the cyan XP pickups; never call them gems), Skill Upgrades (Sanctuary), Dash (Rift Dash; "Boost" was cancelled), Revive, Double Gems, Expanded Vault.
- Upgrade names: Max Health, Move Speed, Magnet Range, Damage. Banners: WAVE 1, WAVE 2, WARDEN COMING!, SWARM, BOSS. End screens: DEFEAT / VICTORY. Menus: Daily Rewards, Daily Missions, Chest.
- TEMPORARY names, the user will revise later: weapon skills Bow / Spinning Blade; support skills Fire Stone / Ice Stone / Speed Rune; enemies use the model pack names (draft Goblin / Witch / Knight); mini boss is Warden, final boss is Boss; banner "THE BOSS IS ANGRY!".
- Script text and Unity scene/prefab labels are updated to these names (done). Later sections still use the old internal names (Vault, Shards, Sanctuary, Titan); in player text use the names above.

## 3. Progress and roadmap
- DONE (Days 1-21): setup, movement, joystick, auto-shoot, waves, golden-hour look, game feel, XP and level-ups, Rift Dash, Spitter, Brute, 5-wave stage, Warden, Void Titan, boss bar, victory, Aether Vault (D15-18), gamified UI, menu / pause / settings / sound, save and shards, Sanctuary, heroes, tutorial.
- IN PROGRESS NOW (user): art step. Kael = Soldier_Male (Model_Kael), Lyra = Soldier_Female (Model_Lyra), both children of Player; HeroApply toggles them by the selected hero (set up in the prefab, play-test pending). Next: enemy models, island and environment art.
- PENDING on the user's side, not yet in the project: ads + speed scripts (AdsManager, AdButtons, PerfSettings, FpsCounter, revive, double shards), Firebase, daily rewards.
- CHOSEN NEXT: Firebase Analytics + Crashlytics (events: run start/end, wave, level up, relic placed, ad reward, revive, double shards, sanctuary buy, hero pick), then daily reward (7-day streak 50/75/100/125/150/200/400 shards) and 3 daily missions (30-60 shards) with a DAILY button and red badge.
- ART DECISION (before Day 22): Survivor.io-like flat 2D cartoon sprites (big heads, thick outlines) as camera-facing sprites in the 3D game; free packs or self-made, no AI or artist. Enemies are two-legged monsters/demons. Proposed, NOT approved: Shade Imp (Crawler), Crystal Cultist (Spitter), Stone Golem (Brute), Horned Warden, Void Lord (Titan).
- RELEASE PLAN: D22 flat orthographic camera, bright flat colors, bold text outlines, 100x100 arena | D23 heart-orb healing, hero identity (Kael +10% damage, Lyra +10% speed) | D24 relic stars, mixed cards with NEW tags, auto-place button, bonus preview | D25 swarm events, elite chests, screen-clear bomb | D26 gentler stage (about 3.5 min, Titan about 1500 HP), adaptive difficulty | D27 story (beacon progress, 3 story cards, Astral Core hints, chapter list) | D28 permanent relic levels bought with shards | D29 full test pass and balance, then release.

## 4. Locked design numbers
- Player: 100 HP, speed 6, fire rate 3, range 7, bullet damage 10. Dash: 5 units, 0.4 s invulnerable, 3 s cooldown.
- XP: level 2 needs 10 XP, then +5 per level. Level-up shows 3 cards: relic cards first (placed in the Vault), stat cards after all 5 relics are placed. Vault grows 4x4 to 5x5 free at level 6.
- Waves start at 0 / 45 / 95 / 155 / 215 s: 1, 2 (Spitters), 3 Warden + Brutes, 4 Swarm, 5 Void Titan. Enemy HP +25%/min, crawler speed +10%/min (cap 5.5). Max 150 alive, 25 during a boss; other spawns slow down while a boss lives.
- Crawler 30 HP, 10 touch damage, speed 3. Spitter 40 HP, 8 damage homing thorn every 2.5 s. Brute 150 HP, 25 charge damage, max 6. Warden 600 HP, 1.8x size. Titan 2500 HP: stomp 30, 12-spike barrage (10 each), summons 6 crawlers every 15 s, enrages below 50%.
- Shards per run = kills / 5 + 10 per wave reached + 100 for victory. Sanctuary: Vitality +20 HP, Rift Velocity +10% speed, Aether Magnet +25%, Might +10% damage (max 5, cost 50 x next level); Expanded Grid (start 5x5, 500).
- Relics: Starlight Bow 3x1 (pre-placed), Orbiting Chakram 2x1, Sunfire Core 2x2 (+30% damage, burn, aura), Cryo Crystal 1x2 (40% slow, +15% armor), Echo Rune 1x1 (+1 projectile, +10% attack speed). Chakram touching 2 cores = big and deflects thorns.
- Look: golden-hour world, props only on the rim, gold bullet trails, rounded bars, player Visuals scaled 1.3. Palette: navy 14203A, card 1E2F52, gold FFC24A, cyan 19E6FF, red-pink FF3B6B, text F4F8FF. Arena 50x50 (AI clamps at 24, walls at 25.5).

## 5. Run flow
1. MainMenu: MenuManager loads Game. Hero and Sanctuary levels come from SaveManager.
2. Game start: MetaApply applies Sanctuary, HeroApply recolors the hero, RunRewards resets RunStats.
3. WaveSpawner runs the timeline; gems feed PlayerLevel, which opens LevelUpUI.
4. Titan dies -> VictoryUI.Show -> PlayerHealth.Win. Death -> PlayerHealth.Die. Both call RunRewards.Finish (saves shards, runs, best time).

## 6. Scripts (Assets\Scripts)
- Player: PlayerMove3D, FloatingJoystick, PlayerHealth (armor, Invulnerable, Win/Die), PlayerLevel (magnetRange, Vault expand), RiftDash, AutoShoot (boss priority, reads Vault), Bullet3D, CameraFollow3D (Shake), HeroApply, ModelAnimLoop.
- Enemies: EnemyHealth (static All, burn/chill, gems, OnDied, priorityTarget), EnemyChase (Crawler), SpitterAI + ThornProjectile, BruteAI (Brute/Warden, red telegraph, bossTitle), VoidTitan + Shockwave, WaveSpawner, BossBar.
- Vault: RelicData (RelicLibrary), VaultGrid (place, adjacency, Expand), VaultCalc (VaultSummary), VaultManager (4x4, Bow pre-placed), VaultUI (tap to place, rotate, pick up), RelicEffects (aura, Chakram blades), VaultTest (editor only).
- Progression: LevelUpUI, SaveManager (JSON in PlayerPrefs key save_v1), MetaUpgrades, MetaApply, SanctuaryUI, RunRewards, RunStats, HomeStats, TutorialHints, XPGem.
- Menus: MenuManager, GameFlow (pause, resume, restart, home, Esc), GameSettings + SettingsUI (SFX, music, vibration), VictoryUI.
- Audio/UI/world: SoundManager (code-generated sounds and music, optional clip overrides), FloatingText, WaveBanner, UIFloat / UIPopIn / UIPress, StyleGround, RimDecorator, CrystalRing, GlowGround (legacy night look).
- Editor tools (outside Scripts): GameUIBuilder (Tools/Game UI), ModelSwapWizard (Tools/Art/Swap Model Into Prefab).

## 7. Scene and prefab layout
- Game scene (index 1): Ground, Walls, 3 island cliffs, Player (CharacterController, Visuals child), Main Camera (offset 0,14,-8), warm Directional Light + DaySky, Global Volume (Bloom), WaveSpawner, LevelUpController, Canvas 1080x1920 (match 0.5).
- Canvas children: JoystickArea, DashButton, HealthBar, XPBar, LevelText, TimerText, WaveText, WaveBanner, BossBarGroup, HurtFlash, LevelUpPanel, VictoryPanel, GameOverPanel (keep LAST).
- MainMenu scene (index 0): Sanctuary, hero buttons, settings. The Enemy layer is excluded from the player's CharacterController.

## 8. Known issues and gaps
- Ads + speed scripts were given in chat but the user has not added them yet. Before building on ads, confirm they are in the project and which version.
- MenuManager.privacyUrl is still https://example.com/privacy; the user will replace it before release. Main menu subtitle stays "RELIC SURVIVOR" (decided).
- SoundManager uses generated placeholder sounds and music. Real art and models are still pending.

## 9. Coding conventions (observed in the current scripts; match them, and merge the user's own rules here)
- Simple, beginner-readable C#: one MonoBehaviour per file named like the class, foreach loops, no LINQ, no namespaces.
- Tunable values are public fields with defaults so the user can tweak them in the Inspector.
- Singletons: `public static X Instance` set in Awake. Enemy and projectile lists: static `All`, added in OnEnable, removed in OnDisable.
- Null-check every optional Inspector reference (`if (x != null)`) so a missing assignment never crashes.
- Gameplay uses Time.deltaTime; anything that must run while paused (UI, banners, camera shake) uses unscaled time. Pause = Time.timeScale 0.
- New Input System (Keyboard.current); debug keys only inside `#if UNITY_EDITOR`. Unity 6 APIs (FindFirstObjectByType).
- URP material names (_BaseColor, _BaseMap), MaterialPropertyBlock for tints, TextMeshPro for text. Sounds via SoundManager.Play, saves via SaveManager, settings via GameSettings. No object pooling yet (only if profiling shows a need).

## 10. Release checklist (verify current Google Play rules at release time)
- Real privacy policy URL, Play Data safety form and ads declaration, Google consent form working.
- Build an AAB, create a signing keystore and back it up in 2 places (losing it blocks updates).
- New personal developer accounts may need a closed test with testers before production; check the current numbers.
- Test on cheap phones (60 fps target), swap AdMob test IDs for real ones only at the end, final test pass and balance (Day 29).
