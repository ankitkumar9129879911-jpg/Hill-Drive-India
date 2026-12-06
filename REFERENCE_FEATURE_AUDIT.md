# Reference audit and feature implementation plan

Audit date: 2026-12-06

## Scope and source boundaries

This is a clean-room feature plan for Hill Drive India. It does not copy proprietary code, art, models, sounds, level layouts, UI artwork, or paid/unlocked content from another game.

### Craft Anything repository review

Repository reviewed: `ankitkumar9129879911-jpg/craft-anything`.

Its README describes Craft Anything as an early-alpha, Rust-based clean-room recreation/building tool for inspecting how websites, apps, or games behave and then building a separate implementation. The README advertises an MIT OR Apache-2.0 license.

Useful high-level workflow ideas:
- inspect observable behavior and document features;
- build a separate implementation from scratch;
- compare the new implementation against a feature checklist;
- iterate on missing behavior and quality.

It is not a Unity vehicle asset pack or a ready-made Hill Climb Racing game module. Its Rust application architecture is not directly reusable in this Unity/C# project. No Craft Anything source code was imported into Hill Drive India.

### Hill Climb XAPK review status

The previously mentioned `com.fingersoft.hillclimb_1.73.2.xapk` was not available among the files accessible for this audit. Therefore no APK manifest, package metadata, permissions, resource inventory, or app behavior has been inspected in this pass. Re-upload the XAPK if you want a limited technical inventory. Any review will stay at the level of package metadata and observable feature categories; proprietary assets/code will not be copied or extracted for reuse.

## Feature checklist for our independent implementation

| Feature category | Hill Drive India implementation plan | Current status |
|---|---|---|
| Vehicle garage | Original selectable car and bike roster | Prototype exists |
| Vehicle handling | Acceleration, braking/reverse, terrain response | Simplified prototype; needs tuning |
| Fuel | Fuel meter, fuel consumption, fuel pickups | Present in saved HTML v3 prototype; not yet integrated into Unity gameplay |
| Currency | Unlimited coins/diamonds in development build | Prototype HUD only; no real-money purchases |
| Upgrades | Engine, suspension, fuel capacity | Present in saved HTML v3 prototype; persistent test values |
| Environments | Village, Himalayan, desert, highway | Visual themes in saved HTML v3 prototype; not finished Unity scenes |
| Progress | Distance, best distance, local save | Present in saved HTML v3 prototype |
| Audio | Toggleable synthesized engine tone | Prototype only; replace with original/licensed audio |
| Missions | Distance goals, checkpoints, terrain challenges | Planned |
| Mobile controls | Hold-to-accelerate and brake/reverse | Prototype exists; needs device testing |
| 3D showroom | Original low-poly SUV and bike previews | Procedural Unity blockout exists |
| 3D driving | WheelCollider suspension and terrain physics | Early prototype; needs Unity playtesting |

## Recommended development order

1. Stabilize the existing Unity project and confirm it compiles in the selected Unity LTS version.
2. Add a Unity-native game state/save system for vehicle selection, best distance, fuel, and upgrade levels.
3. Implement fuel pickups and checkpoint/distance missions in the Unity gameplay scene.
4. Build the five original environment sets: Himalayan mountains, Indian village roads, desert roads, mud/rock tracks, and bridges/ramps.
5. Connect the garage vehicle catalogue to the gameplay vehicle spawner.
6. Profile low-end Android performance; reduce material variants, unnecessary colliders, overdraw, and object counts.
7. Build and test an Android APK only after Unity compilation and device testing.

## Asset and licensing rules

- Use original procedural meshes, original artwork/audio, or assets with a clear license that permits the intended distribution.
- Keep a per-asset record of source, author, license, attribution requirements, and any restrictions.
- Do not use extracted XAPK resources, proprietary game files, logos, or copied level designs.
- Vehicle names may be used as descriptive labels where appropriate, but do not imply manufacturer endorsement or use unlicensed logos/trademarks.

## Important build note

The repository's existing GitHub Actions APK workflow builds the older Android WebView/HTML prototype. It does not compile the separate Unity project. The Unity garage/gameplay scripts are source prototypes and must be imported, compiled, and tested in Unity before a Unity Android APK can be produced.


## XAPK package inventory (metadata only)

The user re-uploaded `com.fingersoft.hillclimb_1.73.2.xapk`. The outer XAPK archive was readable and contained:
- Base package: `com.fingersoft.hillclimb.apk`
- Configuration splits: `config.hdpi.apk`, `config.arm64_v8a.apk`, `config.en.apk`
- Package name: `com.fingersoft.hillclimb`
- Display name: `Hill Climb Racing`
- Version: `1.73.2` (version code `1016`)
- Declared minimum SDK: `32`; target SDK: `36`
- Package size reported in the XAPK manifest: approximately 164 MB

The base APK archive inventory showed 3,719 entries, including 2,399 under `assets/`. Asset path categories include stage/environment content, garage and vehicle-related content, vehicle model data, power-ups, audio, skins, shop, events, mission cards, particles, and shaders. The asset extension inventory includes PNG, OGG, JSON, PO, plist, and shader files.

This is a filename/category inventory only. No proprietary source code, artwork, 3D models, level data, or audio was extracted for reuse, decoded, copied, or imported into Hill Drive India. The inventory suggests useful *generic feature categories* to consider:
- multiple themed stages/environments;
- garage, vehicle selection and vehicle tuning;
- vehicle-specific parts/tires;
- pickups and temporary power-up categories;
- missions/challenges and event progression;
- collectibles, shop/progression UI;
- sound effects, music and settings.

These are design observations from archive path names, not confirmation of exact gameplay behavior. The XAPK manifest's permissions and split names are package metadata, not a gameplay feature list.

## Next clean-room implementation priorities based on this inventory

1. Add stage selection and a progression map with original environments.
2. Add collectible coins and fuel pickups; keep development currency unlimited without real-money billing.
3. Add vehicle part upgrades (engine, tires/grip, suspension, fuel capacity) using original UI and game logic.
4. Add optional temporary boosts with balanced cooldown/duration and clear UI.
5. Add mission cards, daily-style challenges, and event stages using original objectives and layouts.
6. Add separate sound/music toggles and original or properly licensed audio.
7. Connect these systems to Unity save data and the 3D garage rather than treating the HTML v3 demo as the final Unity implementation.
