# Player

Scene: `[GAME_LOOP]/Player` (tag `Player`), capsule primitive + `Rigidbody` + `CapsuleCollider`.
Children: `Head` → `Main Camera` (→ `GravityGun`), `Upgrades` (see [economy.md](economy.md)).

Components on Player: `PlayerInputReader, RigidbodyMovement, RigidbodyJump, MouseLook, Wallet, Health, HealthHud`.

## Scripts (`Assets/Scripts/...`)

| Script | Does | Notes |
|---|---|---|
| `Common/Input/PlayerInputReader.cs` | Single source of input. Legacy `Input` API: WASD move, mouse look, LShift run, Space jump, LMB grab (held), RMB shoot, Tab menu | `Blocked` → all gameplay input idle (menu open). `MenuPressed` ignores `Blocked`. New input → add a property here, don't read `Input` elsewhere |
| `Gameplay/Player/Movement/RigidbodyMovement.cs` | Accelerates horizontal velocity toward input dir (walk 4 / run 7, accel 20, decel 25) | `SetSpeedMultiplier(float)` — target of MoveSpeed upgrade. Keeps vertical velocity |
| `Gameplay/Player/Jump/RigidbodyJump.cs` | Jump of `jumpHeight` when grounded | Ground check = SphereCast under capsule. Input queued in Update, applied in FixedUpdate |
| `Gameplay/Player/Look/MouseLook.cs` | Yaw rotates body (`body.rotation` directly), pitch rotates camera pivot (`Head`, not the camera — the camera's own transform belongs to MoveBob/StrafeTilt); locks cursor on Start | Sets `body.rotation` per frame on purpose — `MoveRotation` per frame dropped input |
| `Gameplay/Player/ViewSway/MoveBob.cs` | Bobs its transform's localPosition by body horizontal speed (off when \|vy\| > 1) | On `Main Camera` and `GravityGun/Sway` with different amplitudes |
| `Gameplay/Player/ViewSway/StrafeTilt.cs` | Rolls its transform toward sideways velocity | Camera 2°, gun 5° |
| `Gameplay/Common/Health/HealthHud.cs` | IMGUI label `HP: N` at (10,35) | World-space HealthBar is invisible in first person, hence this |

`Assets/Settings/Inputs/InputSystem_Actions.inputactions` exists (template) but is **not used** — input is legacy `Input`.

Player has `Health` → enemies damage it via `MeleeAttack`. At 0 HP the Player GameObject is destroyed (no respawn / game over).
