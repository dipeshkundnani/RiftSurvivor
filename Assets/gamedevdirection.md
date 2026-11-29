# RIFT SURVIVOR: CURSED REALMS
## Game Development Direction & Design Document

**Document purpose:** This document defines the new direction of the existing Unity game project. Use it as the primary design reference when adapting the current project.

**Working title:** Rift Survivor: Cursed Realms  
**Genre:** 3D Fantasy Action Survival, Horde Combat, Exploration and Camp Progression  
**Platform:** Android mobile  
**Engine:** Unity  
**Camera:** Top-down 3D  
**Orientation:** Landscape  
**Core experience:** Survive monster hordes, defeat powerful realm bosses, explore dangerous dimensions, and develop a persistent dimensional camp.

---

# 1. GAME VISION

Rift Survivor: Cursed Realms is a fantasy survival game where the player controls a lone survivor travelling through dangerous magical realms.

Each realm is filled with hostile creatures, monsters, witches, goblins, demons and other supernatural enemies.

The player must survive increasingly difficult waves of enemies, collect resources, improve their abilities and eventually defeat the powerful boss controlling that realm.

However, the game is not just about fighting monsters.

The survivor possesses a special ability: the power to establish a **Dimensional Camp**.

This camp acts as a persistent personal sanctuary that travels with the survivor across different dimensions. It provides protection, recovery, storage and facilities that support long-term progression.

The player must balance three major activities:

1. **Survival:** Fight monsters, survive waves and defeat bosses.
2. **Progression:** Improve combat abilities, equipment and resources.
3. **Camp development:** Build and upgrade a permanent safe zone that supports future expeditions.

The overall experience should combine accessible survival combat with meaningful long-term progression.

## Core identity

The game should feel like:

- A large fantasy battle against monster hordes.
- A dangerous journey through different magical realms.
- A progression-based survival adventure.
- A persistent personal sanctuary that grows with the player.

It should not become a simple copy of an existing survival game. The Dimensional Camp and realm-based progression should be central parts of its identity.

---

# 2. GAME WORLD AND STORY FOUNDATION

## 2.1 The Survivor

The player controls a lone survivor capable of travelling between dimensions.

The survivor has an unusual power that allows them to summon and establish a Dimensional Camp in different realms.

The survivor enters dangerous dimensions to eliminate the threats controlling them.

The exact character appearance, backstory, name, dialogue and narrative presentation are still open for design.

## 2.2 The Realms

The game world consists of multiple magical dimensions.

Each realm has:

- Its own environment and visual identity.
- Different types of enemies.
- Unique combat challenges.
- Increasing difficulty.
- A powerful realm boss.
- Resources and rewards.
- A connection to the overall realm progression.

The player begins in the first realm and gradually unlocks additional realms.

Each realm should feel visually and mechanically different rather than simply changing the background.

## 2.3 Fantasy Theme

The visual direction should be accessible fantasy.

Players should immediately understand what they are fighting.

Examples of possible enemy categories:

- Goblins
- Skeletons
- Witches
- Trolls
- Demons
- Dark creatures
- Magical beasts
- Realm guardians

These are examples, not a finalized enemy roster.

---

# 3. CORE GAMEPLAY LOOP

The main gameplay loop is:

1. Enter an unlocked realm.
2. Explore the combat environment.
3. Establish or recall the Dimensional Camp.
4. Fight incoming monster waves.
5. Collect resources and rewards.
6. Improve combat capabilities.
7. Survive increasingly difficult encounters.
8. Face the realm boss.
9. Defeat the boss.
10. Receive rewards and unlock the next realm.
11. Recall the Dimensional Camp.
12. Enter the next realm and repeat.

The player should always have a meaningful reason to continue:

- Survive the next wave.
- Collect more resources.
- Improve their character.
- Strengthen their camp.
- Defeat the current boss.
- Unlock the next dimension.

The camp creates a persistent progression layer beyond individual battles.

---

# 4. CAMERA, ORIENTATION AND MOVEMENT

## 4.1 Orientation

The game will use LANDSCAPE orientation.

This decision is based on the intended gameplay:

- Large enemy groups.
- Multiple enemies attacking from different directions.
- Large boss encounters.
- Wider combat environments.
- Exploration.
- Visible Dimensional Camp.
- Additional space for mobile controls and HUD.

The game should be designed around landscape from the beginning of the new direction.

Do not simply rotate the existing portrait UI. Reconsider the camera framing, gameplay space and HUD layout.

## 4.2 Camera

Use a top-down 3D camera with an angled view.

The player should be visible near the centre of the playable area.

The camera must provide enough visibility to understand:

- The survivor's position.
- Incoming enemies.
- Enemy attack directions.
- The boss.
- Environmental obstacles.
- The Dimensional Camp when nearby.

The camera should follow the player smoothly.

Avoid excessive camera movement, unnecessary zooming or effects that make combat difficult to understand.

The exact camera projection and angle should be determined through testing.

## 4.3 Movement

The survivor should move freely around the playable environment.

Recommended mobile control:

- Virtual joystick on the bottom-left.
- Character movement follows joystick direction.
- Responsive movement.
- Smooth animation transitions.
- Clear collision behaviour.

Movement must feel responsive even when many enemies are present.

## 4.4 Combat Controls

A suitable starting direction is:

- Basic attacks happen automatically.
- Special abilities can be activated manually.
- Player movement is controlled using the joystick.
- Combat abilities should be easy to activate with the right thumb.

Automatic attacks reduce control complexity during large battles.

However, the combat system should still reward positioning, movement and timing.

The final ability system and control layout can be refined after the first playable combat prototype.

---

# 5. COMBAT SYSTEM

Combat is one of the game's main pillars.

The player should fight numerous smaller enemies while occasionally facing stronger enemies and major bosses.

## 5.1 Combat Experience

Combat should provide:

- Continuous enemy pressure.
- Multiple enemy types.
- Increasing difficulty.
- Satisfying attack feedback.
- Visible damage feedback.
- Clear enemy defeat animations.
- Meaningful rewards.
- Opportunities to improve abilities.

The player should feel surrounded by enemies without losing visibility or control.

## 5.2 Basic Attacks

The initial recommended design is automatic basic attacks.

The system should:

1. Detect eligible enemies.
2. Select an appropriate target.
3. Perform an attack.
4. Apply damage.
5. Display appropriate feedback.
6. Repeat based on the attack interval.

The attack system should be modular so different weapons or attack types can be introduced later.

Do not hard-code every weapon into the player controller.

## 5.3 Special Abilities

Special abilities provide additional combat options.

Possible examples:

- Area damage.
- Magical projectile.
- Temporary defensive shield.
- Short-range explosion.
- Damage enhancement.
- Enemy slowing effect.

These are proposed ability directions, not finalized abilities.

Abilities should have understandable effects, cooldowns and visual feedback.

## 5.4 Damage and Health

The player and enemies need independent health systems.

At minimum:

- Maximum health.
- Current health.
- Damage received.
- Death state.
- Health UI.
- Appropriate combat feedback.

The camp shield is a separate protection system and must not be confused with the survivor's normal health.

---

# 6. ENEMY SYSTEM

Enemies are the primary source of combat pressure.

The game should support multiple enemy types with different behaviours.

## 6.1 Basic Enemies

Basic enemies should be easy to understand and relatively easy to defeat individually.

Examples:

**Goblin**
- Small fantasy creature.
- Approaches the player.
- Attacks at close range.
- Appears in groups.

**Skeleton**
- Undead enemy.
- Basic melee or ranged behaviour depending on its variant.

**Dark Creature**
- Aggressive enemy.
- Focuses on approaching and attacking the survivor.

## 6.2 Special Enemies

Special enemies should introduce additional challenges.

Examples:

**Witch**
- Uses magical attacks.
- Can attack from a distance.
- May require the player to keep moving.

**Armoured Monster**
- Has higher health.
- Moves more slowly.
- Requires more attacks to defeat.

**Elite Creature**
- Stronger version of an existing enemy.
- Has improved attributes or a special attack.

These examples can be expanded into a proper enemy roster.

## 6.3 Enemy Architecture

Create a reusable enemy architecture.

Recommended components:

- Enemy health.
- Enemy movement.
- Enemy attack.
- Enemy targeting.
- Damage handling.
- Death behaviour.
- Reward handling.
- Enemy configuration data.

Use reusable prefabs and configurable enemy data.

Avoid creating a completely separate movement and health implementation for every monster.

## 6.4 Enemy Spawning

Enemies should appear in controlled waves.

The spawning system should support:

- Different spawn locations.
- Multiple enemy types.
- Spawn intervals.
- Increasing enemy counts.
- Difficulty scaling.
- Elite enemy appearances.
- Boss encounter transitions.

Use object pooling where appropriate to reduce mobile performance overhead from repeated spawning and destruction.

Do not create unnecessarily large numbers of enemies if doing so compromises performance.

---

# 7. WAVE AND PROGRESSION SYSTEM

Each realm contains multiple waves.

The player must survive them before reaching the final boss encounter.

## 7.1 Wave Structure

A possible structure:

- Early waves: Basic enemies.
- Middle waves: Mixed enemy groups.
- Later waves: Stronger and more numerous enemies.
- Final stage: Realm boss.

The exact number of waves and duration should be determined through gameplay testing.

## 7.2 Difficulty Scaling

Difficulty can increase through:

- Enemy health.
- Enemy damage.
- Enemy movement speed.
- Enemy count.
- Spawn frequency.
- Enemy combinations.
- Special enemy appearances.

Difficulty should increase gradually.

Avoid making later waves difficult simply by multiplying enemy health excessively.

Introduce different challenges instead.

## 7.3 Wave UI

Display:

- Current wave.
- Total waves, when applicable.
- Wave progress.
- Boss encounter indicator.
- Relevant combat notifications.

Players should understand how far they have progressed.

---

# 8. REALM BOSS SYSTEM

Each realm ends with a major boss encounter.

The boss represents the primary threat controlling that dimension.

## 8.1 Boss Characteristics

Bosses should be significantly stronger than regular enemies.

They may have:

- Large visual presence.
- Higher health.
- Unique attack patterns.
- Multiple attack types.
- Special abilities.
- Distinct animations.
- Dedicated health bar.
- Different combat phases.

The boss should feel like a meaningful final challenge.

## 8.2 Boss Encounter

When the player reaches the final stage:

1. Regular wave progression transitions into the boss encounter.
2. The boss appears.
3. The boss health bar becomes visible.
4. The player fights while managing their health and camp protection.
5. The player defeats the boss.
6. Victory rewards are granted.
7. The next realm becomes available.

The exact transition and arena design remain open for implementation.

## 8.3 Boss and Dimensional Camp Interaction

This is a unique part of the game.

Regular realm monsters cannot break the Dimensional Camp's protection.

However, a powerful boss can damage the camp shield.

If the player establishes the camp too close to the boss encounter, the boss may threaten its shield.

A boss can reduce the shield's power and eventually break it.

Important restrictions:

- The boss can destroy ONLY the shield.
- The camp itself cannot be destroyed.
- The Dimensional Core cannot be destroyed.
- Buildings cannot be destroyed.
- Stored resources cannot be destroyed.
- Camp upgrades cannot be destroyed.
- Camp facilities remain safe.

When the shield breaks, the survivor loses camp protection and becomes vulnerable.

The player can continue fighting the boss. The boss simply becomes a greater threat because the camp no longer protects the survivor.

The camp's internal progression must remain safe.

---

# 9. THE DIMENSIONAL CAMP — CORE UNIQUE FEATURE

The Dimensional Camp is the game's defining progression feature.

It is the survivor's persistent personal sanctuary.

The camp can be established in different realms and recalled before travelling to another dimension.

It is not a temporary camp that gets replaced every time the player changes realms.

It belongs to the survivor and remains part of the overall game progression.

## 9.1 Main Purpose

The camp provides:

- A safe place for the survivor.
- A place to recover.
- Access to persistent facilities.
- Storage.
- Upgrade opportunities.
- Long-term progression.
- A location for saving and continuing the game.

It should create a feeling of having a personal home in an otherwise dangerous world.

## 9.2 Camp Placement

The survivor can establish the Dimensional Camp in a realm.

The player should be able to recall and reinstall it freely, subject to a cooldown.

The camp should be visually identifiable within the world.

Possible future design considerations:

- Suitable placement areas.
- Placement range.
- Collision with terrain and obstacles.
- Boss encounter proximity.
- Visual placement preview.

These restrictions and placement rules still require design decisions.

## 9.3 Camp Protection

The camp has a protective shield.

This shield protects the survivor while they are inside the camp's protected area.

Regular realm monsters cannot break this protection.

A powerful boss can damage the shield.

The shield has its own independent power value.

Example:

- Shield Power: 100%.
- Boss damages the shield.
- Shield Power: 65%.
- Further boss damage reduces it.
- Shield reaches 0%.
- Camp protection is lost.

The exact values and damage rates should be balanced during testing.

## 9.4 Shield Power and Camp Energy Are Separate

There are two independent systems.

**A. Shield Power**

Purpose:
- Protects the survivor.
- Determines how much boss damage the camp can withstand.
- Can be reduced during boss encounters.
- Can be partially restored when recalling the camp.
- Full restoration requires resources.

**B. Dimensional Camp Energy**

Purpose:
- Powers camp facilities.
- Supports special camp functions.
- Provides the energy needed for camp operations and upgrades.

Dimensional Camp Energy is not the same as Shield Power.

Destroying the shield must not destroy or remove camp energy.

The camp's internal systems remain safe even when the shield breaks.

## 9.5 Camp Recall and Relocation

Confirmed behaviour:

- The player can recall the camp.
- The player can reinstall it in another suitable location.
- Relocation has a cooldown.
- Recalling the camp does not destroy it.
- Camp buildings and upgrades remain intact.
- Stored resources remain intact.
- Dimensional Camp Energy is retained.
- Shield Power partially restores on recall.
- Full shield restoration requires resources.

## 9.6 Moving Between Realms

After defeating a realm boss:

1. The player receives the victory rewards.
2. The next realm is unlocked.
3. The survivor recalls the Dimensional Camp.
4. The camp's persistent state is retained.
5. The survivor enters the next realm.
6. The player can establish the camp again.

This creates continuity between different dimensions.

---

# 10. CAMP FACILITIES AND UPGRADES

The camp should eventually provide facilities that improve the player's long-term progression.

The following are possible facility concepts, not yet finalized requirements.

## 10.1 Dimensional Core

The central structure of the camp.

Possible responsibilities:

- Camp identity.
- Camp energy management.
- Maximum shield capacity.
- Camp progression.
- Unlocking additional facilities.

It should be the visual centre of the camp.

## 10.2 Energy Generator

A facility that supports Dimensional Camp Energy.

Possible functions:

- Generate energy over time.
- Improve energy capacity.
- Increase energy efficiency.

The actual resource-generation model needs balancing.

## 10.3 Healing Facility

A place where the survivor can recover.

Possible functions:

- Restore health.
- Improve healing effectiveness.
- Provide recovery between expeditions.

## 10.4 Storage

Stores collected resources and other progression items.

Stored items must remain protected.

Even if the camp shield breaks, storage contents cannot be destroyed.

## 10.5 Weapon or Equipment Facility

A possible future facility for:

- Equipment improvements.
- Weapon upgrades.
- Crafting.
- Combat progression.

## 10.6 Defensive or Magical Facility

A possible facility for:

- Shield upgrades.
- Camp protection improvements.
- Special camp abilities.

Do not implement all facilities immediately.

Start with the core camp functionality and expand only after the main gameplay loop is stable.

---

# 11. RESOURCE AND REWARD SYSTEM

The game requires a reward system to connect combat progression with camp progression.

Possible resource categories:

- Basic materials.
- Magical materials.
- Realm-specific resources.
- Boss rewards.
- Camp energy-related resources.

Resources may be obtained through:

- Defeating enemies.
- Completing waves.
- Defeating bosses.
- Exploring realms.
- Special encounters.

Resources should have clear purposes.

Examples:

- Upgrade character abilities.
- Restore camp shield.
- Improve camp facilities.
- Unlock camp functions.
- Craft equipment.

The final resource names, quantities, drop rates and economy are not yet approved.

Avoid introducing too many currencies.

The resource system should be simple enough for mobile players to understand.

---

# 12. REALM DESIGN AND CHAPTER PROGRESSION

Each realm should have its own atmosphere, enemies and boss.

Possible realm concepts:

| Realm | Environment | Possible Enemies | Possible Boss |
|---|---|---|---|
| Greenwood Forest | Ancient forest | Goblins, forest creatures | Goblin King |
| Cursed Swamp | Dark wetlands | Witches, undead creatures | Witch Queen |
| Shadow Mountains | Rocky dark mountains | Trolls, armoured monsters | Ancient Troll |
| Burning Wastes | Volcanic landscape | Fire creatures, demons | Fire Demon |
| Abyssal Realm | Supernatural dark dimension | Powerful demons | Abyss Lord |

These are illustrative examples only.

The final realm list and order are not yet decided.

Each realm should introduce something new through:

- Environment.
- Enemy composition.
- Boss behaviour.
- Visual atmosphere.
- Combat challenges.
- Rewards.

The player should feel that travelling to another dimension is meaningful.

---

# 13. PLAYER PROGRESSION

The player needs progression beyond simply completing waves.

Possible progression systems include:

## Character Progression
- Maximum health.
- Attack damage.
- Attack speed.
- Movement speed.
- Special ability improvements.

## Equipment Progression
- Weapons.
- Armour.
- Accessories.
- Equipment upgrades.

## Ability Progression
- Unlock new abilities.
- Improve existing abilities.
- Reduce cooldowns.
- Improve attack effects.

## Camp Progression
- Improve the Dimensional Core.
- Increase shield capacity.
- Improve energy systems.
- Unlock facilities.
- Expand camp functionality.

These systems should be introduced gradually.

Do not build a complicated RPG progression system before the basic survival and camp loops work.

---

# 14. SAVE AND CONTINUE SYSTEM

Saving is important because the game contains persistent camp progression and multiple realms.

The player should be able to leave the game and continue later without losing meaningful progress.

The save system should preserve relevant state, including:

**Player**
- Character progression.
- Health or appropriate recovery state.
- Equipment.
- Unlocked abilities.
- Resources.

**Realm**
- Unlocked realms.
- Current realm.
- Completed progression.
- Current wave or checkpoint.
- Relevant rewards.

**Dimensional Camp**
- Camp level.
- Camp facilities.
- Facility upgrades.
- Stored resources.
- Dimensional Camp Energy.
- Shield Power.
- Camp upgrade progress.

The game should restore the player to a sensible continuation point.

The camp is the primary safe location for saving and resuming.

The exact checkpoint rules for leaving during active combat still need to be designed.

Do not assume that every enemy's real-time position must be saved. Use a practical checkpoint system suitable for mobile gameplay.

The save system should be reliable and resistant to corrupted or incomplete save data.

---

# 15. USER INTERFACE AND MOBILE HUD

The game uses landscape orientation.

The HUD must leave enough screen space for combat and exploration.

Suggested initial layout:

## Top-Left
- Player health.
- Camp shield status when relevant.

## Top-Centre
- Current wave.
- Wave progress.
- Boss encounter information.

## Top-Right
- Resources.
- Pause button.

## Bottom-Left
- Movement joystick.

## Bottom-Right
- Special ability buttons.

## Main Screen
- Player.
- Enemies.
- Combat environment.
- Boss.
- Camp when nearby.

The UI should be:

- Clean.
- Modern.
- Readable.
- Mobile-friendly.
- Consistent.
- Unobtrusive.

Avoid oversized HUD elements.

Avoid covering important combat areas.

The camp should have a separate interaction interface for its facilities and upgrades.

---

# 16. VISUAL DIRECTION

The game should use a readable stylized 3D fantasy art direction.

The world should feel magical and dangerous without making the screen visually confusing.

## Environments

Each realm should have:

- Distinct terrain.
- Recognizable environmental objects.
- Realm-specific lighting.
- Appropriate atmosphere.
- Clear playable boundaries.

## Characters and Monsters

Characters and enemies should be distinguishable at mobile screen sizes.

Use different silhouettes, colours, sizes and attack animations to help players recognize enemy types.

## Dimensional Camp

The camp should visually contrast with dangerous realm environments.

It should feel like a magical sanctuary.

Its visual identity should communicate:

- Safety.
- Stability.
- Magic.
- Personal ownership.
- Persistent progression.

The shield should have a visible state.

For example, a stronger shield may appear brighter or more complete, while a damaged shield may show cracks or reduced intensity.

When the shield breaks, its visual protection disappears or becomes inactive.

However, the camp buildings and structures remain visually intact.

---

# 17. AUDIO AND GAME FEEDBACK

Audio should reinforce the fantasy survival experience.

Potential audio categories:

- Player movement.
- Basic attacks.
- Enemy attacks.
- Enemy death.
- Resource collection.
- Wave transitions.
- Boss appearance.
- Boss attacks.
- Boss defeat.
- Camp interactions.
- Shield damage.
- Shield breaking.
- Realm transitions.

Audio should provide useful feedback without becoming repetitive or overwhelming.

---

# 18. TECHNICAL DEVELOPMENT DIRECTION

The project is an existing Unity game. Do not automatically discard the current project or rewrite everything.

First inspect its architecture and identify what can be reused.

Recommended technical structure:

## Player Systems
- PlayerController
- PlayerHealth
- PlayerCombat
- PlayerAbilities
- PlayerProgression

## Enemy Systems
- EnemyController
- EnemyHealth
- EnemyMovement
- EnemyAttack
- EnemySpawner
- EnemyConfiguration

## Combat Systems
- DamageSystem
- TargetSelection
- ProjectileSystem
- AbilitySystem

## Realm Systems
- RealmManager
- WaveManager
- RealmProgression
- BossManager

## Camp Systems
- DimensionalCampManager
- CampPlacement
- CampRecall
- CampShield
- CampEnergy
- CampFacilities
- CampUpgrades

## Progression Systems
- ResourceManager
- RewardManager
- InventoryManager
- EquipmentManager

## Save Systems
- SaveManager
- SaveData
- SaveVersioning

## UI Systems
- GameplayHUD
- CampUI
- RealmUI
- BossHealthUI
- PauseUI
- ProgressionUI

These are suggested responsibilities, not mandatory class names.

Use the existing project's conventions where they are sound.

Avoid creating a monolithic manager responsible for the entire game.

Prefer modular systems with clear responsibilities.

Use ScriptableObjects or another appropriate data-driven approach for configurable enemies, abilities, waves and realm definitions.

For mobile performance:

- Use object pooling where beneficial.
- Avoid unnecessary Update loops.
- Optimize enemy detection and targeting.
- Avoid excessive physics calculations.
- Keep particle effects controlled.
- Test performance with realistic enemy counts.
- Avoid unnecessary allocations during combat.

The architecture should support additional realms, enemies, bosses and camp facilities without major rewrites.

---

# 19. DEVELOPMENT PRIORITIES

Do not attempt to build every feature simultaneously.

Develop in stages.

## Phase 1 — Direction Change and Project Audit

Before modifying code:

1. Inspect the existing Unity project.
2. Understand the previous game concept.
3. Identify existing scenes, scripts, prefabs and systems.
4. Identify reusable code.
5. Identify systems that conflict with the new direction.
6. Prepare a migration plan.
7. Confirm which changes require new assets or manual Unity Editor work.

Do not delete existing working systems without understanding their dependencies.

## Phase 2 — Landscape Gameplay Foundation

Establish:

- Landscape orientation.
- Camera framing.
- Player movement.
- Mobile joystick.
- Basic HUD.
- Combat environment.

The result should be a playable landscape scene.

## Phase 3 — Core Survival Combat

Implement:

- Player health.
- Basic automatic attacks.
- Enemy health.
- Enemy movement.
- Enemy attacks.
- Enemy spawning.
- Damage handling.
- Enemy death.
- Basic rewards.

The result should be a playable combat prototype.

## Phase 4 — Waves and Bosses

Implement:

- Wave progression.
- Enemy combinations.
- Difficulty scaling.
- Boss appearance.
- Boss health.
- Boss attacks.
- Boss defeat.
- Realm completion.

The result should be one complete playable realm combat loop.

## Phase 5 — Dimensional Camp Foundation

Implement:

- Camp placement.
- Camp recall.
- Camp protection area.
- Camp shield.
- Dimensional Camp Energy.
- Camp persistence.
- Boss damage to the shield.
- Protection loss when shield reaches zero.

Important: Only the shield can be destroyed. The camp itself and all internal facilities and stored resources remain safe.

## Phase 6 — Camp Progression

Add facilities gradually.

Start with the minimum necessary camp interactions.

Then introduce:

- Facility upgrades.
- Energy management.
- Shield restoration.
- Resource storage.
- Additional camp functionality.

## Phase 7 — Multiple Realms

Implement:

- Realm selection or unlocking.
- Realm-specific configurations.
- Enemy variations.
- Boss variations.
- Realm rewards.
- Camp relocation between realms.

## Phase 8 — Persistence and Polish

Implement:

- Reliable saving.
- Continue functionality.
- Progress restoration.
- Mobile optimization.
- UI polish.
- Audio and visual feedback.
- Testing and balancing.

---

# 20. GAME DESIGN RULES — IMPORTANT

The following decisions are confirmed and should not be changed without discussing them first.

1. The game is a top-down 3D mobile fantasy survival game.
2. The game uses landscape orientation.
3. The player survives against different monster types.
4. The game contains multiple realms or dimensions.
5. Each realm has waves of enemies and a powerful final boss.
6. Defeating the boss unlocks the next realm.
7. The survivor has a special ability to establish a Dimensional Camp.
8. The Dimensional Camp is persistent across the overall game.
9. The camp can be recalled and reinstalled, subject to a cooldown.
10. After defeating a boss, the survivor recalls the camp before entering the next realm.
11. The camp has two independent systems: Shield Power and Dimensional Camp Energy.
12. Regular monsters cannot break the camp's protection.
13. A powerful boss can damage and eventually break the camp shield.
14. When the shield breaks, the survivor loses camp protection but can continue fighting.
15. Only the shield can be destroyed.
16. The camp core, facilities, buildings, stored resources and upgrades cannot be destroyed.
17. Recalling the camp partially restores shield power.
18. Full shield restoration requires resources.
19. Dimensional Camp Energy is retained when the camp is recalled.
20. The game needs persistent saving and continuation.

---

# 21. OPEN DESIGN DECISIONS

Do not silently finalize these decisions.

They need further design discussion or prototype testing:

- Final survivor appearance and backstory.
- Final enemy roster.
- Final boss roster.
- Exact realm count and order.
- Exact number of waves per realm.
- Exact combat abilities.
- Weapon and equipment systems.
- Resource names and economy.
- Camp facility roster.
- Camp placement restrictions.
- Camp relocation cooldown duration.
- Shield capacity and boss damage balance.
- Camp energy generation and usage.
- Character progression structure.
- Exact save checkpoints.
- Art style and asset requirements.
- Camera projection and exact angle.

Suggestions in this document should be treated as design proposals unless explicitly listed as confirmed decisions.

---

# 22. INSTRUCTIONS FOR CLAUDE — ADAPTING THE EXISTING PROJECT

You are helping transform an existing Unity game project into the game described in this document.

The previous concept is no longer the primary direction.

Your responsibility is to help migrate the project toward **Rift Survivor: Cursed Realms** while preserving useful existing work.

Follow these instructions:

### A. First Understand the Existing Project

Inspect:

- Project folder structure.
- Unity scenes.
- Player scripts.
- Enemy scripts.
- Camera.
- Input system.
- UI and Canvas.
- Existing gameplay systems.
- Prefabs.
- ScriptableObjects.
- Dependencies.

Do not assume the existing architecture is suitable.

### B. Identify Reusable and Obsolete Systems

Prepare a clear assessment:

| Existing Component | Action |
|---|---|
| Reusable systems | Keep and adapt |
| Partially compatible systems | Refactor |
| Conflicting systems | Replace carefully |
| Unused systems | Remove only after dependency checks |
| Missing systems | Implement |

Do not delete assets simply because they belonged to the previous concept.

### C. Establish the New Foundation

Prioritize:

1. Landscape orientation.
2. Top-down 3D camera.
3. Player movement.
4. Enemy spawning.
5. Basic combat.
6. Wave progression.
7. Boss encounter.

Do not start with a complex camp-building system before the core combat loop is playable.

### D. Introduce the Dimensional Camp Correctly

The camp is not a disposable object.

It is a persistent game system.

Keep the following independent:

- Camp existence and state.
- Camp facilities and upgrades.
- Camp storage.
- Dimensional Camp Energy.
- Shield Power.

Shield destruction must never delete the camp or its internal progression.

### E. Work Incrementally

For every development stage:

1. Explain the intended changes.
2. Inspect existing dependencies.
3. Modify only the relevant systems.
4. Keep code modular.
5. Identify any Unity Editor tasks requiring manual work.
6. Explain how to test the changes.
7. Report what is implemented and what remains incomplete.

Do not claim a feature works until it has been tested.

### F. Protect the Existing Project

Before major refactoring:

- Check the current Git state.
- Ensure the existing work is committed or backed up.
- Avoid destructive changes without explanation.
- Keep the project in a buildable state whenever practical.

Do not replace the entire project with a new template unless there is a clear technical reason and the migration is agreed upon.

### G. Do Not Invent Final Design Decisions

When a design choice is not confirmed:

- Identify it as an open decision.
- Explain practical alternatives.
- Recommend the most feasible option.
- Wait for approval before making major irreversible design changes.

The goal is to build a coherent, playable game—not to implement every possible feature immediately.

---

# FINAL DEVELOPMENT OBJECTIVE

The first major milestone is a playable landscape prototype where:

- The survivor moves freely.
- Monsters spawn in waves.
- The survivor automatically attacks enemies.
- Enemies attack the survivor.
- The player can survive and defeat enemies.
- A final boss appears.
- The boss can be defeated.

After this foundation works, introduce the Dimensional Camp and its unique shield and energy systems.

The long-term goal is a polished fantasy survival game where players fight through dangerous dimensions while developing a persistent magical sanctuary that travels with them.

**Core identity: Fight through the realms. Defeat their rulers. Build your sanctuary. Survive the dimensions.**