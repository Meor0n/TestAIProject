# Economy: coins, valuables, selling, upgrades

## Wallet
`Assets/Scripts/Gameplay/Player/Wallet/Wallet.cs` on Player. Starts with `coins` (500, set in inspector). `Add`, `TrySpend`, `Changed` event. No kill rewards yet.

## Valuables & selling
- `Gameplay/Valuables/Sell/Valuable.cs` — marker with `price` (default 50) on a rigidbody.
- `Gameplay/Valuables/Sell/SellZone.cs` — trigger: a `Valuable` entering (thrown or riding in cart) → `wallet.Add(price)`, destroy. Disables the Valuable first so multi-collider objects sell once.
- Prefabs: `Resources/Prefabs/Valuables/{Gem,GoldBar,GoldStatue}.prefab` (materials `Gem.mat`, `Gold.mat`).
- Scene: `[ENVIRONMENT]/Valuables/*` (3 Gem, 3 GoldBar, 1 GoldStatue), `[GAME_LOOP]/SellZone` (`SellZone.mat`).

## Cart
`[GAME_LOOP]/Cart` (prefab `Prefabs/Cart.prefab`, scaled 1.5× per user request): dynamic `Rigidbody` (15 kg, drag 2) + `FaceHolder` + `LaunchSpeedLimit` (5 m/s), children Floor + 4 walls (BoxColliders). Grabbed by the gravity gun to carry valuables to the SellZone; valuables can be grabbed out of it (aim assist reaches over the rim).

## Upgrades
- `Gameplay/Player/Upgrades/StatUpgrade.cs` — one stat: `values[]` per level (values[0] applied on Start), `costs[i]` buys `values[i+1]`, `apply` UnityEvent<float> wired in inspector.
- `Gameplay/Player/Upgrades/UpgradeMenu.cs` — Tab toggles IMGUI shop, unlocks cursor, sets `PlayerInputReader.Blocked`. Always shows `Coins: N  [Tab] Upgrades` at top-left.
- Scene: `Player/Upgrades` [UpgradeMenu] with children:
  - `GrabRange` → `GravityGun.SetRange`
  - `LiftMass` → `GravityGun.SetMaxLiftMass` (also scales shoot impulse)
  - `MoveSpeed` → `RigidbodyMovement.SetSpeedMultiplier`

New upgrade = new child GameObject with `StatUpgrade`, a public `SetX(float)` on the target component, wire `apply`, add to `UpgradeMenu.upgrades`.
