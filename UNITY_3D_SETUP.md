# Hill Drive India — 3D Side-View Prototype

This repository is being developed as an original 3D hill-driving game. It is not a modified copy of Hill Climb Racing and does not use its proprietary code, art, models, sounds, or other assets.

## Selected direction
- 3D physics world viewed from the side (orthographic camera)
- Hilly off-road terrain
- Drive / reverse controls, reset, distance counter
- Unlimited coins and diamonds in the development test build
- Original Indian and international vehicle roster planned

## Current status
The existing Android WebView/HTML build is an early 2D prototype. The new `UnityProject/Assets/Scripts/HillDriveGame.cs` is the first Unity 3D gameplay prototype. It creates a basic scene at runtime using Unity primitives and procedural terrain. It is a starting point, not a finished or tested APK.

## Run the 3D prototype
1. Install Unity Hub and a current Unity 3D LTS editor.
2. Create a new **3D Core** project.
3. Copy `UnityProject/Assets/Scripts/HillDriveGame.cs` into the project's `Assets/Scripts` folder.
4. Open a new empty scene and press Play. The script bootstraps the test scene automatically.
5. For Android, install Android Build Support (SDK, NDK and OpenJDK) through Unity Hub, then switch the build platform to Android.

## Planned milestones
1. Improve WheelCollider suspension, spring/damper tuning and wheel friction curves (prototype tuning added).
2. Add distinct procedural placeholder shapes for SUV and bike classes, plus a selectable test garage (added; real 3D assets still needed).
3. Refine touch controls, camera follow and responsive HUD (first pass added).
4. Add more environments, obstacles, fuel, checkpoints and proper game economy.
5. Replace placeholder art with original/licensed vehicle models, then profile, optimize and test on Android before a release build.

## Controls
- Right Arrow / D: drive
- Left Arrow / A: reverse
- R: reset vehicle
- On-screen buttons: hold REVERSE or DRIVE; GARAGE opens vehicle selection; RESET returns the vehicle to the start.

## Physics and art notes
The current prototype uses Unity WheelCollider components with configurable spring, damper, suspension travel, forward friction and sideways friction. SUV and bike silhouettes are assembled from Unity primitive meshes at runtime. These are blockout visuals and starter handling values, not realistic manufacturer-specific simulations or final vehicle models. The bike handling and all suspension values need in-editor playtesting and tuning.

All vehicles, brands and badges will need appropriately licensed or original assets before public release.