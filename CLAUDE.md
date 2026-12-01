# Project rules

- At the start of every session, invoke the `ponytail` skill (full level) and keep it active.
- Before working on a task, load the `project-map` skill to find where things live; update its files when you add or change a system.
- Drive the Unity Editor through the `unity` CLI (Pipeline package `com.unity.pipeline` is installed). A SessionStart hook reports connected Editors; if none are connected, ask before running `unity open .`.

## File structure (paths relative to `Assets/`)

- All scripts live in `Scripts/`.
  - `Scripts/Common/` — core systems the project needs to run: input, save/load, window manager, etc.
  - `Scripts/Gameplay/` — gameplay scripts.
- Behaviour tied to an object type goes in `Scripts/Gameplay/<ObjectType>/<Behaviour>/`, with every file that behaviour needs. Example: enemy shooting → `Scripts/Gameplay/Enemies/RangeAttack/`. Create missing folders.
- Component architecture: one component = one responsibility (a movement script only moves).
- Prefer reusable, generic scripts; extend or reuse existing ones before creating new ones.
- Scene object assets (materials, meshes, textures, prefabs, sounds, …) go in `Resources/`, split by asset type: `Resources/Materials/`, `Resources/Prefabs/`, `Resources/Textures/`, `Resources/Meshes/`, `Resources/Audio/`, etc.
