# Hill Drive India — Unity QA checklist

Use this checklist after opening the project in Unity 6000.3.30f1. The code changes are committed, but these checks are not marked passed until they are run in the Editor or on a real Android device.

## 1. Editor import and compile

- [ ] Install Unity 6000.3.30f1.
- [ ] Add Android Build Support, Android SDK & NDK Tools, and OpenJDK in Unity Hub.
- [ ] Open the UnityProject folder from Unity Hub.
- [ ] Wait for asset import and confirm the Console has no red compiler errors.
- [ ] Select Hill Drive India → Validate Project.
- [ ] Open Assets/Scenes/Main.unity and press Play.

## 2. Gameplay smoke test

- [ ] Vehicle spawns on the road with both WheelColliders grounded.
- [ ] Drive and reverse controls move the vehicle in the correct direction.
- [ ] Nose-up / nose-down controls rotate the chassis without uncontrollable spinning.
- [ ] Steering controls change the front-wheel angle and produce a stable response.
- [ ] Wheel visuals follow WheelCollider suspension movement and spin.
- [ ] Reset returns the vehicle to the road and refills fuel.
- [ ] Vehicle unlocks survive an Editor restart (PlayerPrefs).
- [ ] Coins and diamonds show unlimited test balances; vehicles remain coin-locked until BUY is pressed.

## 3. Content test

- [ ] Inspect all 15 vehicle profiles; check car and bike body/wheel proportions.
- [ ] Drive across the Indian Village, Himalayan Pass, Rajasthan Desert, and Coastal Highway maps.
- [ ] Hit each obstacle type at slow and moderate speed; confirm the vehicle remains recoverable.
- [ ] Collect coins, fuel, boost, magnet, and shield pickups.
- [ ] Confirm upgrades change engine response, suspension spring/damper settings, and fuel capacity.
- [ ] Toggle sound and confirm engine, ambience, pickup, and obstacle effects mute/unmute.

## 4. Android build and device test

- [ ] Add the appropriate Unity license secrets as described in UNITY_LICENSE_GUIDE.md.
- [ ] Run Build Unity 3D Android APK from GitHub Actions.
- [ ] Confirm the job succeeds and the APK artifact is present.
- [ ] Install the APK on the target Android device.
- [ ] Check landscape orientation, touch targets, safe-area layout, garage scrolling, and audio.
- [ ] Use Unity Profiler / Android Logcat to measure frame time, memory, and runtime errors.
- [ ] Test a longer driving session for stability and heat; adjust quality settings if needed.

## Acceptance notes

- Procedural vehicles are original, detailed low-poly prototypes. They are not photorealistic, manufacturer-approved, or exact CAD replicas.
- Engine and environment audio are synthesized placeholders, not real vehicle recordings.
- Unity Editor compile, Play Mode behavior, APK build, and physical-device performance remain unverified until the checklist is actually run.
