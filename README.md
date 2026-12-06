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


## Vehicle economy rules
- Vehicles are not all free: the starter Thar-style SUV is unlocked, and other prototype vehicles require an in-game coin purchase.
- Coins and diamonds are unlimited in test mode.
- Vehicle unlocks are saved locally on the device.
- No real-money payments or payment SDK are used.

## Unity 3D garage prototype
A separate Unity 3D garage prototype is in `UnityProject/Assets/Scripts/GarageShowroom.cs`. It adds detailed generic SUV and three motorcycle blockouts, dashboard/seats, door handles/mirrors, alloy-style wheels, indicators, roof rails/roll bars, bike chain/exhaust/fairing/windshield details, drag rotation, pinch/button zoom, paint cycling, wheel-spin preview, bike steering controls and vehicle spec cards. It uses original low-poly Unity primitives. See `UNITY_3D_SETUP.md`. Source code has not yet been compiled or tested in Unity, mobile performance still needs profiling, and it is not included in the existing 2D Android APK workflow.
