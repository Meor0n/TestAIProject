# Scene layout & assets

Scene `Assets/Scenes/SampleScene.unity`. Root folders (empty GameObjects named in brackets):

```
[ENVIRONMENT]
  Light/Moon Light         night directional light (cold blue, 0.35, rot 40/200); Skybox_Night draws the moon opposite its forward
  Ground, Water            (MeshCollider)
  ThrowableObjects/PhysBox_{1,10,40,100}kg
  ThrowableObjects/ParkingScatter/{Heavy 2,Medium 9,Light 24,Ultralight 68}  Prefabs/Throwables/* randomly scattered on the lot (seeded, overlap-checked vs cars/medians/base, 5 m clear of Player)
  ThrowableObjects/Cars     9 heaviest throwables (Prefabs/Vehicles/*): 7 parked in stalls (nose to aisle), wreck + crooked car in aisles
  Samples/                 one of each city kit piece — templates to duplicate
  City/Roads (~650), City/Buildings (~230)   old city, now INACTIVE (kept for reference)
  Parking/                 active location, root at (-65,0,125), 168×120 m. Built by an eval script (Kenney road kit tiles 1×1 m, scaled ×8; flat tiles y-scale 4, no colliders — Ground's collider is the floor)
    Roads        ring road (local x ±64, z ±40), bends at corners; 4 entrances (T-intersection + driveway, fence gap): (0,±z), (±x, z=-24)
    Sidewalks    tile-low ring between road and lot
    Lot          Asphalt quad x[-52,52] z[-28,28] (mat ParkingAsphalt), 8 Medians (tile-high, BoxCollider) at x ±23/±42, Lines (ParkingLine quads, 7 stalls per side)
    Fence        ToonShooter Barrier_Fixed/Barrier_Large (random, random 180° flip, x-stretched to fit segments; BoxColliders) on lot edge, 3.18 m high; 8 m gaps at the 4 entrances
    Buildings    City Building_* fbx around the ring road (BoxColliders, rows overlap 1 m so no seams), fronts face the road — they hide the map edge
    Props        street/median lights, traffic lights, dumpsters, cones, barriers
    LampLights   22× `Prefabs/Lights/LampLight` at bulb heads: both heads of every median lamp + every other street lamp
  Valuables/               Gem×3, GoldBar×3, GoldStatue
[GLOBAL]  Global Volume
[UI]      (empty — UI is IMGUI)
[GAME_LOOP]
  Player #Player  → Main Camera #MainCamera → GravityGun;  Upgrades → GrabRange/LiftMass/MoveSpeed
  Enemies/Enemy_1..3
  Base/Gate, Base/Flag     Gate in a lot entrance gap (user places it by hand; check its position before relying on it)
  Enemies/WaveSpawner/SpawnPoint_1..3 on the driveways of the 3 entrances without the Gate (spawner picks one at random; any count works)
  Cart
  SellZone
```

Note: `transform.root` of scene objects is the bracket folder, not the object — don't use `root` to find the owner (GravityGun uses `GetComponentInParent<Rigidbody>`).

Tags used: `Player`, `MainCamera`. Layers: defaults only.

## Assets (`Assets/Resources/`)
- `Prefabs/Base`: Gate/Body = BoxCollider hitbox fitted to child `Model` (ToonShooter `Barrier_Trash.fbx`, uniform scale to 8 m wide, 4.47 h, 2.33 deep, bottom on ground); Gate/HealthBar y 2.9. Flag/Body = same pattern with `ZombieApocalypse/WaterTower.fbx` (native size 2.65×9.38×2.71, pole/cloth removed), Flag/HealthBar y 9.88. Scene overrides Gate/Body x/z + 180° Y rotation
- `Prefabs/` — `Base, Cart, Zombie_Basic`, `Valuables/{Gem,GoldBar,GoldStatue}`
- `Animations/` — `Zombie_Basic.controller`
- `Configs/` — `WaveConfig`
- `Materials/` — `Cart, Flag, FlagPole, Gate, Gem, Gold, HealthBarBackground, HealthBarFill, SellZone`
- `Characters/Meshes/` — survivors (`Characters_{GermanShepherd,Lis,Matt,Pug,Sam,Shaun}`) and zombies (`Zombie_{Arm,Basic,Chubby,Ribcage}`); `Characters/Textures/Zombie_Atlas.png`
- `Environments/Meshes/Parking/` + `Textures/Parking/colormap.png` — Kenney road kit (roads, tile-low/high, lights, fences, cones, dumpster, signs, traffic lights); all share `colormap`
- `Prefabs/Lights/LampLight` — Spot (down, warm, 25, range 18, no shadows) + `Glow` halo and `Moths` specks particles (`Materials/Vfx_LampGlow`, additive, built-in soft dot; scalingMode Local)
- `Materials/Skybox_Night` — shader `Resources/Shaders/Skybox_NightStars` (gradient, hashed twinkling stars fading at the horizon, moon disk + halo at `_WorldSpaceLightPos0`). RenderSettings ambient = skybox ×0.45. Global Volume has Bloom (makes the lamp glow)
- `Prefabs/Vehicles/{Vehicle_Pickup,Vehicle_Sports,Vehicle_Truck}[_Armored], Debris_BrokenCar` — unpacked fbx + BoxCollider fitted to all meshes + Rigidbody copied from PhysBox_100kg (mass 80, > maxLiftMass 60 → dragged, not lifted). Meshes in `Environments/Meshes/Vehicles/` (Atlas mat uses Zombie_Atlas)
- `Prefabs/Throwables/{Ultralight,Light,Medium,Heavy}/*` — from `Environments/Meshes/ThrowableObjects/<same>/*.fbx`: empty root (pivot = mesh bounds centre, no rotation) + fbx child + BoxCollider fitted + Rigidbody mass 1/10/40/80 (same as PhysBox_1/10/40/100kg). Ultralight also has `SpinCharge` + inactive `VFX_SpinSwirl` child (spin ability works only on them)
- `Materials/ParkingAsphalt`, `Materials/ParkingLine` — lot surface and stall paint
- `Environments/Meshes/ToonShooter/Barrier_*` — embedded materials; `Texture_Fence` is remapped (ModelImporter external object) to `Materials/ToonFence` (URP Lit, `Textures/ToonShooter/Fence.png`, alpha clip, double-sided) on Barrier_Fixed/Large only
- `Environments/Meshes/City/` — modular city kit (Brick_*, Building_*, Cornice_*, Decal_*, Door*, Street_*, …), `Environments/Textures/City/`, `Environments/Materials/{WaterMat, New Material}`

Note: the city/character packs use `Resources/<Pack>/<Type>/` instead of the CLAUDE.md `Resources/<Type>/` split — keep packs as they are, put new project assets in `Resources/<Type>/`.

Packages of note: URP 17, Input System 1.14 (unused, legacy Input active), AI Navigation (unused), Pipeline (`unity` CLI).
