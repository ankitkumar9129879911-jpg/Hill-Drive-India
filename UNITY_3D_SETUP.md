# Hill Drive India — Unity 3D Development Plan

This is an original, independent hill-driving game. The Unity project does not modify or reuse proprietary game source code, models, textures, sounds or levels.

## Project setup

- Unity version: **6000.3.29f1 (Unity 6.3 LTS)**.
- Project folder: `UnityProject/`.
- Startup scene: `Assets/Scenes/Main.unity`.
- Runtime entry point: `Assets/Scripts/HillDriveGame.cs`.
- The scene is intentionally minimal; the script bootstraps the terrain, vehicle, camera, HUD, pickups and UI after scene load.
- The project uses Unity's built-in 3D physics and legacy Input Manager APIs.

Install Unity Hub and Unity 6.3 LTS. Add Android Build Support with SDK & NDK Tools and OpenJDK to the same Editor install. Add `UnityProject` from disk in Unity Hub, open the Main scene and press Play.

## Current integrated gameplay milestone

| Feature | Current implementation | Validation state |
|---|---|---|
| 3D hills and road | Procedural mesh with hill profile, road strip, shoulders and distant hills | Code added; needs Editor collision/mesh check |
| Thar-style model | Original procedural SUV blockout with cabin, glass, grille, bumpers, lights, mirrors, roof rack and spare tyre | Blockout only; not photorealistic |
| Scorpio/Bolero and other Indian cars | Separate SUV/utility vehicle profiles and paint | Generic blockouts; not exact models |
| BMW/Mercedes/Audi-style cars | GT, luxury sedan and sportback profiles | Style placeholders only; no authentic meshes/logos |
| Splendor/KTM and other bikes | Commuter, sport, adventure and cruiser profiles | Generic low-poly motorcycle blockouts |
| Driving physics | Rigidbody plus two WheelColliders, friction curves, motor torque and roll assistance | Prototype; must be tuned in Unity |
| Suspension / wheel visuals | WheelCollider spring/damper and wheel-pose syncing | Needs in-Editor physical testing |
| Garage | Scrollable vehicle selection and coin prices | Code integrated; device UI testing needed |
| Vehicle purchase | Starter owned; other vehicles are coin-locked and save unlock flags | Code integrated; persistence test needed |
| Unlimited currency | HUD displays unlimited coins and diamonds; collected coins are tracked for the run | Test economy only |
| Fuel | Fuel drains under throttle, refill pickups, larger tank upgrades and manual reset refill | Code integrated; balance test needed |
| Coin pickups | Rotating coin pickups along each map | Code integrated; collection test needed |
| Power-ups | Temporary boost, coin magnet and shield | Code integrated; effect test needed |
| Maps | Village, Himalayan, Desert and Coastal biome profiles with different colors and terrain settings | Prototype maps; art polish needed |
| Upgrades | Engine torque, suspension and fuel capacity; levels saved in PlayerPrefs | Code integrated; balance test needed |
| Audio | Procedurally generated engine/pickup tones with sound toggle | Placeholder tones, not recorded engine audio |
| Mobile optimization | 60 FPS cap, shared material cache, low-poly geometry, touch controls | Not profiled on real hardware |
| Android 3D APK | Dedicated GameCI workflow | Requires Unity license secret and a successful run |
| Android device test | Not run yet | Remaining |

## Vehicle economy — do not change this rule

- Starter Thar-style 4x4 is unlocked.
- Every other car and bike is locked behind an in-game coin price.
- Coins and diamonds are unlimited in development mode, so the BUY action unlocks the selected vehicle immediately.
- No real-money charges, billing SDK or payment service is involved.
- Vehicle unlocks and upgrade levels are stored using PlayerPrefs.

## GitHub Actions — native 3D Android build

Workflow file: `.github/workflows/build-unity-android.yml`.

1. Activate a Unity Personal license file using Unity's official process.
2. In the repository settings, add an Actions secret called `UNITY_LICENSE` with the license file text.
3. Open GitHub Actions and manually run **Build Unity 3D Android APK**.
4. Download the `Hill-Drive-India-3D-Android-APK` artifact only after the workflow succeeds.

This is separate from `.github/workflows/build-apk.yml`, which builds the older Android WebView/Canvas 2D version. A 2D APK must not be described as the Unity 3D game.

## Ordered remaining work

1. Import and compile the Unity project; fix any compiler or scene import errors.
2. Validate terrain mesh, road collision, WheelCollider axis/orientation, suspension and driving controls.
3. Replace temporary primitive blockouts with original or properly licensed detailed vehicle models. Build distinct Thar, Scorpio, Bolero, commuter bike and sport/adventure bike meshes, including interiors and working lights.
4. Tune unique vehicle handling, braking, reverse, steering assistance, suspension and camera response.
5. Add obstacle/prop variety (ramps, rocks, bridges, village details), map-specific decoration and later more environments.
6. Add pickup/upgrade balancing, pickup effects, engine/road/ambient sound assets and settings.
7. Profile draw calls, memory, thermal behavior and frame rate on target Android devices. Pool scenery/pickups and reduce material/shader overhead as required.
8. Run the Unity Android workflow, install its APK on a real Android device, and fix device-specific problems.
9. Add release signing and store preparation only after the game has passed testing.

## Controls

- Right Arrow / D: drive.
- Left Arrow / A: reverse.
- R: reset/refill.
- G: open/close garage.
- M: switch to the next map.
- On-screen buttons: hold DRIVE or REVERSE.
- Garage tabs: vehicles, maps and upgrades.
- Sound button: toggle audio.

## Technical notes

- Car and bike bodies share the current two-wheel WheelCollider side-view controller. This is a prototype controller, not a final simulation for every vehicle class.
- Vehicle and map values are illustrative tuning values, not verified manufacturer specifications.
- Generated tones are placeholders, not recordings.
- The current scripts use runtime-created primitive geometry and materials. Unity Editor import/compilation, scene loading, Android building, touch testing and device profiling are still required.
- Keep all visual/audio assets original or properly licensed. Do not reuse extracted content from the reference XAPK.
