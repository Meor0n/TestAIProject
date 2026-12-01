# Gravity gun

Scene: `Player/Head/Main Camera/GravityGun` (`GravityGun` component, `aim` = camera). Its position is the hold-point origin, so animate only children.
Visual chain: `GravityGun/Sway` (MoveBob + StrafeTilt) → `Kick` (`GunKick`) → `Model` (scale 0.18, yaw 172) → `Lightning Gun` (`Resources/Weapons/Meshes/Lightning Gun.fbx`, shadows off). One writer per transform.
Muzzle VFX: `Kick/MuzzleElectric` = `Resources/Prefabs/Vfx/MuzzleElectric.prefab` (Glow halo + white Core + Sparks particles in local space, `Arcs` = `Gameplay/Player/GunVfx/LightningArcs.cs` (LineRenderer jagged arcs re-randomised every 0.05 s), cyan point light). Materials `Resources/Materials/Vfx_ElectricAdditive.mat` (particles) and `Vfx_ElectricLine.mat` (arcs, no texture) — URP Particles/Unlit additive, HDR base colour → Bloom in Global Volume. Shown only while LMB held: `ActiveWhileGrabHeld` on `Kick` toggles the instance (saved inactive in scene). Camera near clip lowered to 0.05 so the gun's back end doesn't clip on kick.
Grab beam: `Kick/GrabBeam` (`Gameplay/Player/GunVfx/GrabBeam.cs`, material `Vfx_ElectricLine.mat`) draws halo + core + 4 wavy strands (world-space LineRenderers) from the muzzle to `GravityGun.Held.worldCenterOfMass` along a quadratic Bezier whose control point is on the muzzle's forward axis (`straightness`), so it leaves straight and bends toward off-axis objects. Visible only while `Held != null`. Beam ends on the held body's surface (raycast control→COM against its own colliders, COM fallback). `endEffect` = child `GrabEndOrb` (`Resources/Prefabs/Vfx/GrabEndOrb.prefab`: Core + Halo + orbiting Wisps + light, scale 1.5 with Hierarchy scaling) placed there, pulled `endEffectLift` toward the gun so the object doesn't hide it; toggled with the beam.
`Gameplay/Player/GunKick/GunKick.cs`: while LMB held eases gun back + muzzle up, eases back on release; RMB while held adds a punch.
Script: `Assets/Scripts/Gameplay/Player/GravityGun/GravityGun.cs`.

## Behaviour
- **Hold LMB**: grab the non-kinematic rigidbody nearest the crosshair (aim assist: `SphereCastAll` radius `aimRadius`, searched up to first obstacle + 1 m so it reaches over the cart rim but not through walls). Owner's own rigidbody is skipped. Ragdoll limbs of downed/dead zombies are grabbable; if the held body turns kinematic (ragdoll stands up, corpse sinks) the gun drops it.
- **Pull**: force toward `gun + aim.forward * holdDistance`, capped by `maxLiftMass * g` → light objects fly in, heavier than `maxLiftMass` (60) only drag on the ground. Desired speed = min(`pullSpeed`, dist·`followGain`, √(2·brake·dist)) with brake = half the spare (force cap − gravity) acceleration, so it slows in time and doesn't wobble around the hold point. Plus the hold point's own velocity (smoothed) as feed-forward, so the body moves with the player instead of lagging behind. Angular velocity damped by `angularDamping` (1/s). Releases if target point is farther than `range` (20).
- **Release LMB**: object keeps velocity, clamped to `maxThrowSpeed` (throw).
- **RMB while holding**: shoot — `speed = min(shootImpulse / mass, maxShootSpeed)` (same impulse for all → heavy launches slower). After a shot, no re-grab until LMB is released (`waitForGrabRelease`).
- Input polled in Update, physics in FixedUpdate.

## Public API
- `Held` (read-only) — currently held rigidbody or null; used by `GrabBeam`.

## Upgrade hooks
- `SetRange(float)` ← GrabRange upgrade.
- `SetMaxLiftMass(float)` ← LiftMass upgrade; also scales `shootImpulse` proportionally (user request: after doubling lift, 40 kg flies like 20 kg did).

## Debug
`debugLog` (on by default) logs `[GravityGun] ...` only when a stage message changes (input / grab / shot / release). Use it to diagnose "gun stopped working".

## LaunchSpeedLimit
`Gameplay/Cart/LaunchSpeedLimit/LaunchSpeedLimit.cs` — `MaxSpeed` caps shot and throw speed of that body (GravityGun reads it). Cart: 5 m/s, so the light (15 kg) cart is easy to carry but doesn't fly off when shot.

## FaceHolder (cart)
`Assets/Scripts/Gameplay/Cart/FaceHolder/FaceHolder.cs` — on a held object, GravityGun calls `FaceToward(gunPos)` every physics step; it spins the body around Y so `localSide` faces the player. Used on `Cart`.

## Impact link
Thrown/shot objects hitting enemies → `ImpactSensor` → damage/knockdown (see [enemies.md](enemies.md)). `ImpactSensor.minHitterSpeed` (2.8) is tuned **below** the slowest shot (300 N·s / 100 kg = 3 m/s) — changing `shootImpulse` or box masses can break that.

Test objects: `[ENVIRONMENT]/ThrowableObjects/PhysBox_{1,10,40,100}kg`.
