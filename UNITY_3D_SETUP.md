# Hill Drive India — 3D Side-View Prototype

This repository is being developed as an original 3D hill-driving game. It is not a modified copy of Hill Climb Racing and does not use its proprietary code, art, models, sounds, or other assets.

## Selected direction
- 3D physics world viewed from the side (orthographic camera)
- Hilly off-road terrain
- Drive / reverse controls, reset, distance counter
- Unlimited coins and diamonds in the development test build; vehicles use an in-game coin unlock system, with no real-money payments
- Original Indian and international vehicle roster planned

## Current status
The existing Android WebView/HTML build is an early 2D prototype. The new `UnityProject/Assets/Scripts/HillDriveGame.cs` is the first Unity 3D gameplay prototype. It creates a basic scene at runtime using Unity primitives and procedural terrain. It is a starting point, not a finished or tested APK.

## 3D garage milestone (upgraded)
`UnityProject/Assets/Scripts/GarageShowroom.cs` builds an original procedural showroom and four low-poly vehicle blockouts. The SUV includes cabin dashboard/seats, door handles, mirrors, alloy-style rims, front/rear lights and indicators, roof rails/roll-cage bars, bumpers and a rear spare tyre. Motorcycle variants include chain/sprocket visuals, exhaust, sport fairings, an adventure windshield and a steerable front fork assembly. Garage UI shows vehicle name/category and placeholder speed, power, weight and grip values. Preview supports drag-to-rotate, pinch or buttons to zoom, paint cycling, vehicle selection, animated wheel spin and steering buttons. Touch and mouse input are supported.

To run the garage, create/open a Unity 3D Core project, copy `GarageShowroom.cs` into `Assets/Scripts`, create an empty GameObject named `GarageBootstrap`, attach the `GarageShowroom` component, and press Play. The script creates its own showroom camera if the scene has no Main Camera. All geometry is made from Unity primitives: original low-poly blockouts, not manufacturer-accurate models or licensed production assets.

## Vehicle economy (prototype)
The driving garage starts with the Thar-style SUV available. Other prototype vehicles are locked and display an in-game coin price. Because the development build has an unlimited coin balance, selecting BUY unlocks the vehicle immediately and saves the unlock locally with PlayerPrefs. This is an in-game progression simulation only: it does not charge money or connect to a payment service. The current Unity driving prototype has seven generic vehicle classes; it is not yet the full planned Indian/global vehicle roster. Diamond balance is displayed as unlimited for testing but is not yet used by a gameplay feature.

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
4. Build the dedicated 3D garage and procedural vehicle previews (first blockout added; requires Unity testing).
5. Add game environments: Himalayan mountains, village roads, desert, mud/rock tracks, bridges and ramps.
6. Replace procedural blockouts with original or properly licensed production assets, then profile and test on Android.

## Controls
- Right Arrow / D: drive
- Left Arrow / A: reverse
- R: reset vehicle
- On-screen buttons: hold REVERSE or DRIVE; GARAGE opens vehicle selection; RESET returns the vehicle to the start.

## Physics, mobile and art notes
The garage uses low-poly Unity primitives and removes primitive colliders from cosmetic parts to reduce overhead. This is a mobile-conscious first pass, not full optimization: materials are currently assigned per part, and draw calls, memory and frame rate still need profiling on target Android devices. Vehicle specification numbers are illustrative gameplay placeholders, not verified real-world specifications. The showroom wheel-spin and bike fork steering are preview animations; the separate driving prototype's WheelCollider suspension still needs in-editor testing and tuning. Models are blockouts, not realistic manufacturer-specific assets.

All vehicles, brands and badges will need appropriately licensed or original assets before public release.