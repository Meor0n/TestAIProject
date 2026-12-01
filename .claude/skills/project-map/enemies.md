# Enemies (zombies) & base

Prefab `Assets/Resources/Prefabs/Zombie_Basic.prefab` (was `Enemy.prefab`, same GUID), spawned by `WaveSpawner`. Scene `[GAME_LOOP]/Enemies/Enemy_1..3` are inactive instances of it.
Root: capsule collider (h 2, pivot at center), kinematic `Rigidbody`, `Health` (destroyOnDeath off), `ImpactSensor, ImpactDamage, HitMomentum, Knockdown, KinematicMover, ObjectiveSequence, TargetDetector, ChaseLeash, EnemyBrain, MeleeAttack, EnemyAnimator, EnemyDeath, CorpseSink, Ragdoll, ImpactVfx, GroundEmerge` (GroundEmerge must stay **last**: its OnEnable runs after the others reset) + children `HealthBar` (Background/Trail/Fill quads) and `Model` (Zombie_Basic.fbx at y -1, scale 1.6, `Animator` with `Resources/Animations/Zombie_Basic.controller`, no root motion). Prefab bones are saved in the Idle pose.
Ragdoll bodies on bones (Rigidbody + collider + `CharacterJoint`, kinematic with colliders off while animated): Hips (free), Torso, Head, UpperArm/LowerArm/UpperLeg/LowerLeg/Foot .L/.R, total 72 kg. Rig quirk: `UpperLeg` is a child of `Body` (not Hips) and `Foot` of `Root` (IK rig), so feet have their own bodies jointed to LowerLeg. All bone colliders ignore each other.

Base: `[GAME_LOOP]/Base` (prefab `Prefabs/Base.prefab`) → `Gate` [Health] then `Flag` [Health], each with a `HealthBar`.

## Flow
`TargetDetector` (player within 8 m, lost beyond 12 m) → `EnemyBrain` sets `KinematicMover.Target` = player if detected, else `ObjectiveSequence.Current` (first non-destroyed of Gate, Flag) → `MeleeAttack` hits whatever `mover.Target` is.

## Death, corpses, waves, pool
`Health.Died` → `EnemyDeath` disables its `disableOnDeath` list (AI/sensor components, **not** Knockdown), hides `HealthBar`; `Knockdown` drops the body into ragdoll for good (the killing hit, delivered in the same `Hit` event after `ImpactDamage`, still pushes the corpse). Corpses are physical: gravity gun can grab limbs. Corpse stays until the wave ends.
Spawn points `WaveSpawner/SpawnPoint_1..3` (y 1, ground at 0) each have a child `VFX_AcidFog` (local y -1): looping prefab `Resources/Prefabs/Vfx/VFX_AcidFog.prefab` hiding the ground zombies emerge from — `FloorCover` (flat horizontal puffs), `Fog` (billboard puffs), `Glow` (additive), mats `Materials/VFX_Acid{Fog,Glow}` (copies of `VFX_Dust`), texture `Textures/VFX_SmokeNoise.png` (generated Perlin). No script.
`[ENVIRONMENT]/VFX_AcidFogRing` (prefab `Prefabs/Vfx/VFX_AcidFogRing.prefab`, at parking centre -65,0,125): same three layers on Box shapes over the 8 m ring road around the parking (sides Bottom/Top 136×8, Left/Right 8×72), sparser, ~1.6k particles. Sizes are hard-coded to this road — rebuild if the road moves.
`WaveSpawner` (`Waves/`, config `Resources/Configs/WaveConfig.asset`, HUD `WaveTimerHud`) spawns via `PrefabPool.Get`, waits until all spawned `Health.IsDead`, then calls `CorpseSink.Sink()` (random delay ≤1 s, `Ragdoll.Freeze()`, sinks 2 m over 3 s, `PrefabPool.Release`). Reuse: `EnemyDeath.OnEnable` re-enables everything; Health/ImpactSensor/Knockdown/EnemyAnimator/Ragdoll reset in `OnEnable`; MeleeAttack/Knockdown/ChaseLeash clean up in `OnDisable`. `ImpactSensor`/`Knockdown` ignore hits while disabled (collision messages reach disabled scripts).

## Scripts (`Assets/Scripts/Gameplay/...`)

| Script | Does |
|---|---|
| `Enemies/Brain/EnemyBrain.cs` | Picks target: detected player > current objective |
| `Enemies/Detection/TargetDetector.cs` | Finds object by `targetTag` ("Player") once in Start; hysteresis detect/lose radius; `Ignore(seconds)` |
| `Enemies/Detection/ChaseLeash.cs` | If chasing drags enemy > 6 m off the segment chaseStart→objective, ignore player for 5 s (player can't kite them away from the base) |
| `Enemies/Objective/ObjectiveSequence.cs` | `Current` = first non-null in `objectives[]`; advances because `Health` destroys objects at 0 |
| `Enemies/Movement/KinematicMover.cs` | Straight-line walk (prefab 3.5 m/s, matches Run_Arms clip ≈3.4 m/s; Walk clip fits only ≈1.3) to nearest point of target's collider, stops at 1.2 m. No pathfinding (shortcut; NavMesh if walls matter). Paused while knocked down |
| `Enemies/MeleeAttack/MeleeAttack.cs` | `AttackStarted` event at wind-up start. Target within `range` 1.8 and frontal cone `angle` 45° → freeze mover for `windUp` 1 s (`AttackStarted` = swing anim fires `swingTime` 0.38 s before the hit, matching the Punch fist contact) → 10 dmg if still in range (dodgeable). Damage via `GetComponentInParent<Health>` |
| `Enemies/Animation/EnemyAnimator.cs` | Sets Animator `Speed` from body's planar velocity; `Attack` trigger on `MeleeAttack.AttackStarted`. Controller: Idle ⇄ Run (Run_Arms clip, Speed 0.2), Any → Attack (Punch clip) → Idle; `Crawl` state with no transitions (played by GroundEmerge). No death animation (ragdoll) |
| `Enemies/Spawn/GroundEmerge.cs` | Every (re)spawn: AI (`disableWhileEmerging`) + capsule off, root starts `depth` 1 m below, plays Crawl and crossfades to Idle while rising over `duration` 0.5 s; then AI/capsule on. First frame parks the body 2 m deeper because the child Animator isn't running yet in the root's OnEnable |
| `Enemies/Ragdoll/Ragdoll.cs` | `Enable()` bones → physics (capsule + Animator off); `Push(point, impulse)` velocity kick clamped to `maxPushSpeed` 8 m/s (impulse off a kinematic capsule ≈ 2·m·v); `StandUp(time, y)` moves root under hips and blends fallen pose → animation in world space (Update restores rest local pose each blend frame because clips don't key every bone position, esp. free Hips); `Freeze()` for sinking. Kinematic bones must not interpolate (they'd stick in place) |
| `Enemies/HitMomentum/HitMomentum.cs` | Root is kinematic (infinite mass), so on `ImpactSensor.Hit` sets hitter velocity to a plastic collision with `bodyMass` 72: only hitters ≥ `minMass` 20 kg (lighter ones keep the normal bounce), heavy objects keep going |
| `Enemies/ImpactDamage/ImpactDamage.cs` | Hit force ≥ 300 N → damage = force × 0.01 × hitter `SpinCharge.DamageMultiplier` |
| `Enemies/Knockdown/Knockdown.cs` | Force ≥ 2500 N → `Ragdoll.Enable` + `Push`; after 3 s `StandUp` (0.6 s blend). On `Health.Died` falls for good. `IsDown` read by mover/attack. standHeight = spawn y (flat ground) |
| `Common/Impact/ImpactSensor.cs` | `OnCollisionEnter` from other rigidbodies → `Hit(collision, force)`; force = hitter's share × impulse / dt. Tracks own velocity from position (kinematic). Ignores hitters slower than 2.8 m/s |
| `Common/Health/Health.cs` | `max` HP, `TakeDamage`, `Changed` / `Damaged(amount)` events, **Destroy at 0** |
| `Common/Impact/ImpactVfx.cs` | On `ImpactSensor.Hit` ≥ 300 N spawns `Resources/Prefabs/Vfx/VFX_HitImpact.prefab` (comic burst: starburst flash + white core + jagged yellow spikes + dark streaks + sparks; textures `Textures/VFX_Hit{Burst,Spike}.png`, alpha-blend mats `Vfx_Hit{Burst,Spike,Dark}`) at the contact pulled 0.4 m toward the camera, scaled 0.3–0.7 by force (300→2500 N), destroyed after 1 s. Not pooled |
| `Common/Health/HealthBar.cs` | World-space bar, Fill eases to new HP; optional white `Trail` quad (`HealthBarTrail.mat`, z between Background and Fill) holds the lost chunk 0.4 s then shrinks; heal/reset snaps. Scales bars on X from left, billboards to camera, keeps fixed height above parent; optional `follow` (zombie: Hips) for horizontal position |

## Assets
Zombie meshes `Resources/Characters/Meshes/Zombie_{Basic,Chubby,Ribcage,Arm}.fbx` (Generic rig, no avatar, ~1/100 scale children; embedded `Atlas` URP material already uses `Zombie_Atlas.png`). Clips `CharacterArmature|{Idle,Walk,Run,Punch,HitReact,Death,...}`; Basic has Idle/Run_Arms/Crawl loopTime on. Heights: Basic 1.2 m, Arm 1.45, Chubby 1.5, Ribcage 0.93. Only Basic is used so far.
