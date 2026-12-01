# Scene layout & assets

Scene `Assets/Scenes/SampleScene.unity`. Root folders (empty GameObjects named in brackets):

```
[ENVIRONMENT]
  Light/Directional Light
  Ground, Water            (MeshCollider)
  ThrowableObjects/PhysBox_{1,10,40,100}kg
  Samples/                 one of each city kit piece — templates to duplicate
  City/Roads (~650), City/Buildings (~230)   built from Samples to match a reference image
  Valuables/               Gem×3, GoldBar×3, GoldStatue
[GLOBAL]  Global Volume
[UI]      (empty — UI is IMGUI)
[GAME_LOOP]
  Player #Player  → Main Camera #MainCamera → GravityGun;  Upgrades → GrabRange/LiftMass/MoveSpeed
  Enemies/Enemy_1..3
  Base/Gate, Base/Flag
  Cart
  SellZone
```

Note: `transform.root` of scene objects is the bracket folder, not the object — don't use `root` to find the owner (GravityGun uses `GetComponentInParent<Rigidbody>`).

Tags used: `Player`, `MainCamera`. Layers: defaults only.

## Assets (`Assets/Resources/`)
- `Prefabs/` — `Base, Cart, Zombie_Basic`, `Valuables/{Gem,GoldBar,GoldStatue}`
- `Animations/` — `Zombie_Basic.controller`
- `Configs/` — `WaveConfig`
- `Materials/` — `Cart, Flag, FlagPole, Gate, Gem, Gold, HealthBarBackground, HealthBarFill, SellZone`
- `Characters/Meshes/` — survivors (`Characters_{GermanShepherd,Lis,Matt,Pug,Sam,Shaun}`) and zombies (`Zombie_{Arm,Basic,Chubby,Ribcage}`); `Characters/Textures/Zombie_Atlas.png`
- `Environments/Meshes/City/` — modular city kit (Brick_*, Building_*, Cornice_*, Decal_*, Door*, Street_*, …), `Environments/Textures/City/`, `Environments/Materials/{WaterMat, New Material}`

Note: the city/character packs use `Resources/<Pack>/<Type>/` instead of the CLAUDE.md `Resources/<Type>/` split — keep packs as they are, put new project assets in `Resources/<Type>/`.

Packages of note: URP 17, Input System 1.14 (unused, legacy Input active), AI Navigation (unused), Pipeline (`unity` CLI).
