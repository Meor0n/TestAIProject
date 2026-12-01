# Enemies (zombies) & base

Scene: `[GAME_LOOP]/Enemies/Enemy_1..3` (capsule primitives, kinematic `Rigidbody`), prefab `Assets/Resources/Prefabs/Enemy.prefab`.
Each enemy: `Health, ImpactSensor, ImpactDamage, Knockdown, KinematicMover, ObjectiveSequence, TargetDetector, ChaseLeash, EnemyBrain, MeleeAttack` + child `HealthBar` (Background/Fill quads).

Base: `[GAME_LOOP]/Base` (prefab `Prefabs/Base.prefab`) → `Gate` [Health] then `Flag` [Health], each with a `HealthBar`.

## Flow
`TargetDetector` (player within 8 m, lost beyond 12 m) → `EnemyBrain` sets `KinematicMover.Target` = player if detected, else `ObjectiveSequence.Current` (first non-destroyed of Gate, Flag) → `MeleeAttack` hits whatever `mover.Target` is.

## Scripts (`Assets/Scripts/Gameplay/...`)

| Script | Does |
|---|---|
| `Enemies/Brain/EnemyBrain.cs` | Picks target: detected player > current objective |
| `Enemies/Detection/TargetDetector.cs` | Finds object by `targetTag` ("Player") once in Start; hysteresis detect/lose radius; `Ignore(seconds)` |
| `Enemies/Detection/ChaseLeash.cs` | If chasing drags enemy > 6 m off the segment chaseStart→objective, ignore player for 5 s (player can't kite them away from the base) |
| `Enemies/Objective/ObjectiveSequence.cs` | `Current` = first non-null in `objectives[]`; advances because `Health` destroys objects at 0 |
| `Enemies/Movement/KinematicMover.cs` | Straight-line walk (2.5 m/s) to nearest point of target's collider, stops at 1.2 m. No pathfinding (shortcut; NavMesh if walls matter). Paused while knocked down |
| `Enemies/MeleeAttack/MeleeAttack.cs` | Target within `range` 1.8 and frontal cone `angle` 45° → freeze mover for `windUp` 1 s → 10 dmg if still in range (dodgeable). Damage via `GetComponentInParent<Health>` |
| `Enemies/ImpactDamage/ImpactDamage.cs` | Hit force ≥ 300 N → damage = force × 0.01 |
| `Enemies/Knockdown/Knockdown.cs` | Force ≥ 2500 N → body becomes dynamic, tipped at top; after 3 s lerps back upright (0.6 s). `IsDown` read by mover/attack. Assumes flat ground |
| `Common/Impact/ImpactSensor.cs` | `OnCollisionEnter` from other rigidbodies → `Hit(collision, force)`; force = hitter's share × impulse / dt. Tracks own velocity from position (kinematic). Ignores hitters slower than 2.8 m/s |
| `Common/Health/Health.cs` | `max` HP, `TakeDamage`, `Changed` event, **Destroy at 0** |
| `Common/Health/HealthBar.cs` | World-space bar, scales Fill on X from left, billboards to camera, keeps fixed height above parent even when lying down |

## Assets
Zombie meshes `Resources/Characters/Meshes/Zombie_{Basic,Chubby,Ribcage,Arm}.fbx`, texture `Characters/Textures/Zombie_Atlas.png` — imported, **not yet used** on enemies. Material `Resources/Materials/Enemy.mat`.
