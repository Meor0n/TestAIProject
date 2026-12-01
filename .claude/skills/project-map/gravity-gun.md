# Gravity gun

Scene: `Player/Main Camera/GravityGun` (`GravityGun` component, `aim` = camera).
Script: `Assets/Scripts/Gameplay/Player/GravityGun/GravityGun.cs`.

## Behaviour
- **Hold LMB**: grab the non-kinematic rigidbody nearest the crosshair (aim assist: `SphereCastAll` radius `aimRadius`, searched up to first obstacle + 1 m so it reaches over the cart rim but not through walls). Owner's own rigidbody is skipped. Ragdoll limbs of downed/dead zombies are grabbable; if the held body turns kinematic (ragdoll stands up, corpse sinks) the gun drops it.
- **Pull**: force toward `gun + aim.forward * holdDistance`, capped by `maxLiftMass * g` → light objects fly in, heavier than `maxLiftMass` (60) only drag on the ground. Damps angular velocity. Releases if target point is farther than `range` (20).
- **Release LMB**: object keeps velocity, clamped to `maxThrowSpeed` (throw).
- **RMB while holding**: shoot — `speed = min(shootImpulse / mass, maxShootSpeed)` (same impulse for all → heavy launches slower). After a shot, no re-grab until LMB is released (`waitForGrabRelease`).
- Input polled in Update, physics in FixedUpdate.

## Upgrade hooks
- `SetRange(float)` ← GrabRange upgrade.
- `SetMaxLiftMass(float)` ← LiftMass upgrade; also scales `shootImpulse` proportionally (user request: after doubling lift, 40 kg flies like 20 kg did).

## Debug
`debugLog` (on by default) logs `[GravityGun] ...` only when a stage message changes (input / grab / shot / release). Use it to diagnose "gun stopped working".

## FaceHolder (cart)
`Assets/Scripts/Gameplay/Cart/FaceHolder/FaceHolder.cs` — on a held object, GravityGun calls `FaceToward(gunPos)` every physics step; it spins the body around Y so `localSide` faces the player. Used on `Cart`.

## Impact link
Thrown/shot objects hitting enemies → `ImpactSensor` → damage/knockdown (see [enemies.md](enemies.md)). `ImpactSensor.minHitterSpeed` (2.8) is tuned **below** the slowest shot (300 N·s / 100 kg = 3 m/s) — changing `shootImpulse` or box masses can break that.

Test objects: `[ENVIRONMENT]/ThrowableObjects/PhysBox_{1,10,40,100}kg`.
