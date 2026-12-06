# Hill Drive India

An original, independent 2D hill-driving game prototype for Android. It uses original code and simple vector-drawn vehicles/terrain; it does not include assets or code from Hill Climb Racing or other proprietary games.

## Build APK
1. Open the **Actions** tab.
2. Select **Build Android APK**.
3. Run workflow (or push a commit to `main`).
4. Download **Hill-Drive-India-debug-apk** from the completed run's Artifacts section.

The build creates a debug APK using GitHub Actions. It is a playable 2D WebView game, not a native 3D title.

## Current features
- Landscape touch controls and keyboard controls
- Hills, fuel pickups, coins, distance and simple vehicle physics
- Car selection: Thar-inspired SUV, hatchback, sports coupe, rally car
- Unlimited test coins and diamonds
- Local best-distance save
- No payments or real-money purchases


## Unity 3D garage prototype
A separate Unity 3D garage blockout is in `UnityProject/Assets/Scripts/GarageShowroom.cs`. It creates an original SUV-style preview and three motorcycle categories from low-poly Unity primitives, with an auto-rotating display, wheel-spin animation, vehicle selection and basic specification cards. See `UNITY_3D_SETUP.md`. This is source code only; it has not yet been compiled or tested in Unity, and it is not included in the existing 2D Android APK workflow.
