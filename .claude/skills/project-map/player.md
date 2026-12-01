# Player

Scene: `[GAME_LOOP]/Player` (tag `Player`), capsule primitive + `Rigidbody` + `CapsuleCollider`.
Children: `Head` [DamageShake] → `Main Camera`, `DamageVignette` (→ `GravityGun`), `Upgrades` (see [economy.md](economy.md)).

Components on Player: `PlayerInputReader, RigidbodyMovement, RigidbodyJump, MouseLook, Wallet, Health, HealthHud, WalletHud, CrosshairHud`.

## Scripts (`Assets/Scripts/...`)

| Script | Does | Notes |
|---|---|---|
| `Common/Input/PlayerInputReader.cs` | Single source of input. Legacy `Input` API: WASD move, mouse look, LShift run, Space jump, LMB grab (held), RMB shoot, Tab menu | `Blocked` → all gameplay input idle (menu open). `MenuPressed` ignores `Blocked`. New input → add a property here, don't read `Input` elsewhere |
| `Gameplay/Player/Movement/RigidbodyMovement.cs` | Accelerates horizontal velocity toward input dir (walk 4 / run 7, accel 20, decel 25) | `SetSpeedMultiplier(float)` — target of MoveSpeed upgrade. Keeps vertical velocity |
| `Gameplay/Player/Jump/RigidbodyJump.cs` | Jump of `jumpHeight` when grounded | Ground check = SphereCast under capsule. Input queued in Update, applied in FixedUpdate |
| `Gameplay/Player/Look/MouseLook.cs` | Yaw rotates body (`body.rotation` directly), pitch rotates camera pivot (`Head`, not the camera — the camera's own transform belongs to MoveBob/StrafeTilt); locks cursor on Start | Sets `body.rotation` per frame on purpose — `MoveRotation` per frame dropped input |
| `Gameplay/Player/ViewSway/MoveBob.cs` | Bobs its transform's localPosition by body horizontal speed (off when \|vy\| > 1) | On `Main Camera` and `GravityGun/Sway` with different amplitudes |
| `Gameplay/Player/ViewSway/StrafeTilt.cs` | Rolls its transform toward sideways velocity | Camera 2°, gun 5° |
| `Gameplay/Player/HitFeedback/DamageShake.cs` | On `Health.Damaged` one tilt-and-return of its rotation (x·e^(1-x) curve, 0.15°/dmg, max 2.5°) | On `Head`; works because MouseLook overwrites Head rotation every Update and shake is applied in LateUpdate |
| `Gameplay/Player/HitFeedback/DamageVignette.cs` | On `Health.Damaged` raises the weight of its global `Volume` (priority 10, profile `Resources/Configs/DamageVignetteProfile.asset`: bruise-purple/red vignette), fades 1.5/s | Child `Player/DamageVignette` |
| `Gameplay/Player/Crosshair/CrosshairHud.cs` | Screen-center crosshair (4 bars + dot, white with dark outline, via `Hud.Box`) | Hidden while `PlayerInputReader.Blocked` (shop open) |
| `Gameplay/Common/Health/HealthHud.cs` | Bottom-left `Hud.Panel` with heart icon + red HP bar (white trail shrinks after damage) + `cur / max` | World-space HealthBar is invisible in first person, hence this. Uses `Health.Max` |

`Assets/Settings/Inputs/InputSystem_Actions.inputactions` exists (template) but is **not used** — input is legacy `Input`.

Player has `Health` → enemies damage it via `MeleeAttack`. At 0 HP it is **not** destroyed (`destroyOnDeath` off, Main Camera is its child); `GameOver` pauses the game and shows the lose screen (see SKILL.md). No respawn.
