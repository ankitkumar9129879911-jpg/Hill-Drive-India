# Hill Drive India — Unity 3D setup and implementation notes

This is an original, independent side-view 3D hill-driving project. It does not modify or reuse proprietary game code, artwork, models, sounds, or levels.

## Project setup

- Unity version: **6000.3.30f1 (Unity 6.3 LTS)**.
- Project folder: UnityProject/.
- Startup scene: Assets/Scenes/Main.unity.
- Runtime entry point: Assets/Scripts/HillDriveGame.cs.
- Procedural vehicle builder: Assets/Scripts/HDIProceduralVehicleFactory.cs.
- Editor validation menu: Assets/Editor/HDIProjectValidator.cs.
- The scene bootstraps the terrain, vehicles, pickups, camera, HUD, and menus after scene load.
- Built-in Unity 3D physics and the legacy Input Manager are used; no extra Unity packages are required by Packages/manifest.json.

Install Unity Hub and Unity 6000.3.30f1. Add Android Build Support with Android SDK & NDK Tools and OpenJDK. Add the UnityProject folder from disk in Unity Hub, open Assets/Scenes/Main.unity, and press Play.

## Integrated gameplay prototype

| Feature | Current implementation | Validation state |
|---|---|---|
| 3D terrain and road | Procedural hill mesh, road strip, shoulders, mesh collision, and distant scenery | Code added; Editor validation required |
| Biome art | Village buildings, Himalayan rocks, desert cactus props, coastal palms | Original low-poly props; needs visual review |
| Thar-style SUV | Original procedural body, cabin, glass, grille, bumper, rack, spare tyre, interior details, lights | Detailed low-poly prototype; not photorealistic |
| Scorpio / Bolero styles | Vehicle-specific body proportions and rear / utility details | Procedural prototypes; not exact manufacturer models |
| Global car styles | GT, sedan, sportback, rally body profiles | Style-inspired prototypes; no brand logos |
| Indian / global bike styles | Commuter, sport, adventure, cruiser geometry, frame, tank, engine, fork, chain, fairings, panniers | Detailed low-poly prototypes; not production meshes |
| Driving physics | Rigidbody, WheelColliders, motor torque, brake drag, grip curves, recovery assistance | Prototype; needs Play Mode tuning |
| Steering and pitch | Front WheelCollider steering plus keyboard/touch steering; nose-up/nose-down chassis control | Code added; behavior needs physical testing |
| Suspension animation | WheelCollider spring/damper and live GetWorldPose wheel syncing | Code added; compression and stability need testing |
| Obstacles | Nine physical ramp, rock, and log placements with collision feedback | Code added; recovery/balance needs testing |
| Garage / vehicle selection | Scrollable vehicle list, price labels, owned/selected state | Code integrated; UI needs device testing |
| Vehicle purchase | Starter Thar-style 4x4 owned; other vehicles coin-locked | PlayerPrefs persistence needs testing |
| Unlimited currency | Coins and diamonds displayed as unlimited in test HUD; run coin pickups tracked separately | Test economy only |
| Fuel and pickups | Fuel drain/refill, coin pickups, boost, magnet, shield | Code added; gameplay balance needs testing |
| Maps | Village, Himalayan, Desert, Coastal biome profiles | Four procedural map variants; art polish needed |
| Upgrades | Engine torque, suspension spring/damper, fuel capacity; levels saved in PlayerPrefs | Code added; balance needs testing |
| Sounds | Synthesized engine harmonics, low-level road ambience, pickup and obstacle tones | Original placeholders, not real recordings |
| Mobile optimization | Landscape orientation, shared material caches, no realtime shadows, touch controls, 30-FPS fallback on low-core devices | Settings added; profile on a real phone |
| Android 3D APK | Dedicated GameCI Unity Builder workflow | Requires Unity license secrets and successful run |
| Android device test | Not run | Remaining |

## Vehicle economy — preserve this rule

- Starter Thar-style 4x4 is unlocked.
- Every other car and bike remains coin-locked until bought from the garage.
- Coins and diamonds are unlimited in the development/test build, so the BUY action immediately unlocks a selected vehicle.
- No real-money charges, billing SDK, or payment provider is involved.
- Unlock flags and upgrade levels are stored using PlayerPrefs.

## Controls

- Right Arrow / D: drive.
- Left Arrow / A: reverse.
- Q / E: steer left / right.
- Up Arrow / Down Arrow: pitch the nose up / down for hill balancing.
- R: reset and refill fuel.
- G: open / close garage.
- M: switch to the next map.
- Touch buttons: DRIVE, REVERSE, STEER left/right, NOSE UP, NOSE DOWN.
- Garage tabs: vehicles, maps, upgrades.
- Sound button: toggle engine, ambience, pickup, and obstacle sounds.

## GitHub Actions — native 3D Android build

Workflow: .github/workflows/build-unity-android.yml.

The workflow supports Unity Personal and Professional licensing. Follow UNITY_LICENSE_GUIDE.md. For Personal, GameCI currently documents UNITY_LICENSE, UNITY_EMAIL, and UNITY_PASSWORD. For Professional, use UNITY_EMAIL, UNITY_PASSWORD, and UNITY_SERIAL. Secrets must be created by the repository owner under GitHub Settings → Secrets and variables → Actions. Never commit credentials or send them in chat.

The build workflow uses Unity 6000.3.30f1. It runs only when manually dispatched. A successful APK has not yet been verified.

## Ordered validation work still required

1. Open the project in Unity 6000.3.30f1 and wait for import/compilation.
2. Run **Hill Drive India → Validate Project** in the Editor and fix all Console errors.
3. Enter Play Mode and check spawn height, wheel contact, driving/reverse, steering, pitch control, suspension compression, collision, and reset.
4. Inspect each vehicle profile. The current meshes are original low-poly geometry; production-quality realistic 3D models will need further modeling, texturing, UVs, and properly licensed assets.
5. Check each map, obstacle, pickup, garage purchase, upgrade, and PlayerPrefs persistence.
6. Review audio mix. Current engine and environment sounds are synthesized placeholders; authentic sounds would need original recordings or properly licensed audio.
7. Configure Unity license secrets, run the GitHub Actions Android workflow, and inspect the build logs.
8. Install the APK on a real Android device. Check landscape layout, touchscreen input, audio, crashes, frame rate, memory, and heat with Unity Profiler / Android Logcat.
9. Optimize based on measured device results; do not assume the current settings guarantee 60 FPS.

## Technical notes

- The car and bike classes currently share a side-view physics controller with two WheelColliders. This is a gameplay prototype, not a full 4-wheel vehicle simulator.
- Procedural geometry is generated from Unity primitives at runtime. The vehicles are detailed low-poly prototypes, not photorealistic or manufacturer-exact replicas.
- Vehicle tuning values are illustrative game parameters, not manufacturer specifications.
- The engine and environment sounds are synthesized, not recordings.
- The code, Unity Editor import, Play Mode, Android build, and real-device performance remain unverified until the QA checklist is completed.
