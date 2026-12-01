---
name: project-map
description: Map of this Unity project (first-person gravity-gun base-defense game with zombies, loot selling and upgrades). Load before any task in this project to find which scripts, scene objects and prefabs a feature lives in, how systems connect, and known gotchas. Points to per-system reference files.
---

# Project map

Unity 6 (6000.0.58f2), URP, single scene `Assets/Scenes/SampleScene.unity`.
Game: first-person player with a **gravity gun** grabs/throws/shoots physics objects. **Zombies** walk to the **base** (Gate → Flag) and attack it or the player; thrown objects damage and knock them down. Player collects **valuables**, sells them in a **sell zone** (cart helps carry), spends **coins** on **upgrades**.

Read only the file for the system you touch:

| System | File | Scripts |
|---|---|---|
| Player: input, move, jump, look, HP HUD | [player.md](player.md) | `Common/Input/PlayerInputReader`, `Gameplay/Player/{Movement,Jump,Look}` |
| Gravity gun (grab, throw, shoot) + cart facing | [gravity-gun.md](gravity-gun.md) | `Gameplay/Player/GravityGun`, `Gameplay/Cart/FaceHolder` |
| Enemies: AI, movement, attack, damage, knockdown, death/corpses, waves, pool | [enemies.md](enemies.md) | `Gameplay/Enemies/*`, `Gameplay/Common/{Health,Impact}` |
| Economy: wallet, valuables, sell zone, upgrades | [economy.md](economy.md) | `Gameplay/Player/{Wallet,Upgrades}`, `Gameplay/Valuables/Sell` |
| Scene layout, prefabs, assets, city | [scene-and-assets.md](scene-and-assets.md) | — |
| Unity CLI workflow, testing in play mode, history | [workflow.md](workflow.md) | — |

Script paths above are relative to `Assets/Scripts/`.

## Cross-system contracts (read before changing shared code)

- `Health` (`Gameplay/Common/Health`) is used by player, enemies, Gate and Flag. At 0 HP it raises `Died`; with `destroyOnDeath` (default true: Gate, Flag) it **destroys the GameObject** — `ObjectiveSequence` relies on that to advance Gate → Flag. Zombies have it off: they become corpses (`EnemyDeath`). Player has it off too (Main Camera is a child of Player/Head). HP resets in `OnEnable`.
- Lose: `Common/GameOver/GameOver` on `[UI]/GameOver` listens to `Died` of `loseOnDeath` (Player, Flag) → `Time.timeScale = 0`, `input.Blocked`, disables `disableOnLose` (UpgradeMenu), frees cursor, draws a Hud panel `GAME OVER` + reason + `RESTART` (reload active scene, timeScale 1) / `QUIT` (stops play mode in Editor, `Application.Quit` in a build).
- Zombies are pooled (`Common/Pool/PrefabPool`): `Get` activates a parked instance, `Release` deactivates it. Every stateful enemy component must reset in `OnEnable`/`OnDisable`, not `Awake`.
- `ImpactSensor.Hit(Collision, force)` feeds both `ImpactDamage` and `Knockdown`. `ImpactDamage` multiplies by the hitter's `SpinCharge.DamageMultiplier`.
- `PlayerInputReader.Blocked` mutes all gameplay input while the upgrade menu is open. All player scripts read input only through it.
- Upgrades call setters through inspector UnityEvents (`StatUpgrade.apply`) — renaming `SetRange`, `SetMaxLiftMass`, `SetSpeedMultiplier` silently breaks the wiring.
- UI is IMGUI (`OnGUI`). HUD draws through `Common/UI/Hud` (static): `Hud.Begin()` = 1080-high virtual canvas (`Hud.Width/Height`), `Box` (rounded via `GUI.DrawTexture` borderRadius), `Panel`, outlined `Text`, `Heart`/`Coin` icons, `Style(size, anchor, font)` with Roboto Black fonts from `Resources/Fonts/`. Layout: HP panel bottom-left (`HealthHud`), coins top-right (`WalletHud`) + `[Tab] Upgrades` hint under it (`UpgradeMenu`), wave label+pill top-center (`WaveTimerHud`), crosshair at center (`CrosshairHud`), `FIGHT!` at 30% height (`WaveStartBanner`). Upgrade shop (`UpgradeMenu`) is a centered Hud panel: dim backdrop, orange `UPGRADES` header, a row per upgrade with level pips and a green buy pill (coin + cost; grey when unaffordable/MAX; clicks via invisible `GUI.Button`).

## Not implemented yet (don't assume they exist)

Win screen, coin rewards for kills (zombies drop a sellable GoldTrashBag instead), save/load, audio, hit animations, zombie types other than Basic, NavMesh (package installed, unused).

## Keep this map current

When you add or change a system, update the matching file here (and this table if a new system appears). Keep entries short: what, where, how it connects, gotchas.
