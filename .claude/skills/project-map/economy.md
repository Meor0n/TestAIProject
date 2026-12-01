# Economy: coins, valuables, selling, upgrades

## Wallet
`Assets/Scripts/Gameplay/Player/Wallet/Wallet.cs` on Player. Starts with `coins` (500, set in inspector). `Add`, `TrySpend`, `Changed` event. No kill rewards yet. `WalletHud.cs` (same folder, on Player) draws the top-right coin panel.

## Valuables & selling
- `Gameplay/Valuables/Sell/Valuable.cs` — marker with `price` (default 50) on a rigidbody.
- `Gameplay/Valuables/Sell/SellZone.cs` — trigger: a `Valuable` entering (thrown or riding in cart) → `wallet.Add(price)`, destroy. Disables the Valuable first so multi-collider objects sell once.
- Prefabs: `Resources/Prefabs/Valuables/{Gem,GoldBar,GoldStatue,GoldTrashBag}.prefab` (materials `Gem.mat`, `Gold.mat`).
- `GoldTrashBag` = unpacked copy of `Throwables/Ultralight/TrashBag_1` at root scale 0.5, mesh on `Gold.mat`, `Valuable` (price 50), keeps `SpinCharge`. Dropped by zombies (`LootDrop`, see enemies.md).
- Scene: `[ENVIRONMENT]/Valuables/*` (3 Gem, 3 GoldBar, 1 GoldStatue), `[GAME_LOOP]/SellZone` (root: trigger BoxCollider 4×2×4 + `SellZone`, no renderer; child `Decal` = Quad at y 0.07 — must stay above the city `Asphalt` mesh at y 0.05 — with `SellZone.mat` (URP Unlit transparent, green tint) on `Textures/SellZoneDecal.png`: white rounded-square frame + "SELL" baked from Roboto Black, no TMP in the project). Decal yaw faces the player spawn.

## Cart
`[GAME_LOOP]/Cart` (prefab `Prefabs/Cart.prefab`, scaled 1.5× per user request): dynamic `Rigidbody` (15 kg, drag 2) + `FaceHolder` + `LaunchSpeedLimit` (5 m/s), child `Model` (`ZombieApocalypse/shopping-cart.fbx`, native size, rotated +90 Y so the handle is on -X = FaceHolder.localSide) + invisible BoxColliders fitted to its wire basket: Floor (y 0.5), 4 walls (rim 0.92), Chassis (ground to basket). Basket is small now (≈1.26×0.81 m after the 1.5 root scale); model material is plain grey (no texture in the fbx). Grabbed by the gravity gun to carry valuables to the SellZone; valuables can be grabbed out of it (aim assist reaches over the rim).

## Upgrades
- `Gameplay/Player/Upgrades/StatUpgrade.cs` — one stat: `values[]` per level (values[0] applied on Start), `costs[i]` buys `values[i+1]`, `apply` UnityEvent<float> wired in inspector.
- `Gameplay/Player/Upgrades/UpgradeMenu.cs` — Tab toggles IMGUI shop, unlocks cursor, sets `PlayerInputReader.Blocked`. Always shows the `[Tab] Upgrades` hint under the coin panel; the shop is a centered Hud panel (rows: title, level pips, buy pill with cost / MAX).
- Scene: `Player/Upgrades` [UpgradeMenu] with children:
  - `GrabRange` → `GravityGun.SetRange`
  - `LiftMass` → `GravityGun.SetMaxLiftMass` (also scales shoot impulse)
  - `MoveSpeed` → `RigidbodyMovement.SetSpeedMultiplier`

New upgrade = new child GameObject with `StatUpgrade`, a public `SetX(float)` on the target component, wire `apply`, add to `UpgradeMenu.upgrades`.
