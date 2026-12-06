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
