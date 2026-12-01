# Workflow

## Unity CLI
- SessionStart hook `.claude/hooks/unity-connect.sh` reports connected Editors (installs Pipeline package if missing).
- `unity status` — editors; `unity recompile` — after script edits; `unity test` — tests (none exist yet).
- `unity cmd eval --result-only --file <script.cs>` — runs C# in the Editor; body is statements ending in `return <value>;`. Use for scene inspection/edits and play-mode probes.
- `unity cmd start` / `unity cmd stop` — enter/exit play mode. Pattern used before: start → wait few s → eval probe (e.g. read `Health.Current`, simulate a throw by setting a box's velocity) → stop.
- `unity cmd console.get --tail N --level log --result-only` — read console.
- `unity cmd` with no args lists all commands.
- Write eval scripts in the session scratchpad, not the project.
- **Gotcha:** an eval sent around play-mode start/stop can time out (30 s) and still run *later in edit mode*; a later `SaveOpenScenes` then bakes its test hacks into the scene (happened: GravityGun disabled, box made kinematic). Play-mode probes that mutate objects must start with `if (!Application.isPlaying) return "abort";`.
- After `recompile` or `cmd start` the Pipeline server is unreachable for a while (domain reload): `recompile` may return 400 and `eval` `PIPELINE_UNREACHABLE`. Wait until `unity status` shows `ready`, then retry.
- `eval --file` resolves relative paths against the project, so pass the scratchpad file by absolute path.
- Scene edits made via eval must be saved (EditorSceneManager.SaveOpenScenes) or they are lost.

## Conventions (from CLAUDE.md + past sessions)
- Start every session with the `ponytail` skill (full). Smallest complete change; `shortcut: <limit>, <when to upgrade>` comments.
- One component = one responsibility; `Scripts/Gameplay/<ObjectType>/<Behaviour>/`.
- Chat replies in Ukrainian; code and comments in English.
- Commit message style: `[TAI_<Feature>]-Short-description` or `[DEV]-Short-description` (hyphens instead of spaces).

## Feature history (git)
1. Player controller (move/run/jump/look) → gravity gun (grab/throw/drag by mass, range 20, RMB shoot by mass)
2. Static enemies with HP + impact damage; knockdown ("ragdoll-lite") + get-up
3. `TAI_BaseForDefecne` — base (Gate → Flag), enemies walk to it
4. `TAI_SimpleAIForEnemies` — detection, chase leash, melee attack (45° cone)
5. `TAI_CityEnvironment` — city built from Samples
6. `TAI_UpgradeSystem` — coins, upgrades, cart, valuables, sell zone, aim-assist grab fix
7. `[DEV]` — health bar fix, player Health + zombie attacks on player, zombie textures
8. Waves + wave timer UI; then styled HUD (`Common/UI/Hud`, heart HP, coins, wave pill, FIGHT banner).
9. Loot from zombies, sell zone VFX; zombies detour around cars/containers (`KinematicMover` + `HeavyPusher`); lose screen (`GameOver`: player 0 HP or Flag destroyed → Restart / Quit).
- Screenshot in play mode: eval `ScreenCapture.CaptureScreenshot("<abs scratchpad path>.png")`, then Read the png.
