# SHADOW FRONTIER - Build validation

## Audit performed

- Unity project version: 6000.0.60f1.
- Android target: `SHADOW_FRONTIER_ANDROID` (Unity Cloud Build target).
- Required scenes: MainMenu, WorldSelect, FantasyWorld, MilitaryWorld, SurvivalWorld, CityWorld.
- The committed scene YAML files were inspected and were empty default scene templates. They are not playable scenes until the Editor generator runs.
- The project contained three separate Cloud Build scene-generation entry points. Two redundant entry points were removed; `ShadowFrontierSceneBootstrap` is now the single generation/validation owner.
- The bootstrap checks that scene files exist and contain expected objects, then checks that all six scenes are enabled in Build Settings before export.
- Scene metadata GUIDs match the GUIDs referenced by EditorBuildSettings.
- Unity Editor version is pinned to 6000.0.60f1.
- The current project uses the built-in Unity UI package and standard Unity modules listed in Packages/manifest.json.

## What this does not prove

A GitHub source audit cannot run Unity Editor, compile the C# assemblies, execute the scene generator, render scenes, or install/test the APK. A green Cloud Build result is required, followed by an actual device launch test. The current generated environments are primitive-based starter environments, not final production art.

## Required verification after Cloud Build

1. Confirm the build uses branch `feature/realistic-hero-roster`.
2. Confirm the build log contains:
   - `all six scenes passed content validation`
   - `pre-build scene validation passed for all six scenes`
3. Confirm the build result is Success and an APK artifact is produced.
4. Install the newly produced APK (not an older downloaded APK).
5. Launch and verify Main Menu, Offline Play, all four world buttons, camera movement, joystick, jump, sprint, attack, enemy damage, and player defeat UI.
6. If any check fails, download the full plain-text Cloud Build log and fix the first actual compiler/runtime error before rebuilding.

## Known scope limitations

- Online multiplayer is a placeholder.
- Hero GLB/FBX assets and their rigged animations are not yet integrated into these generated scenes.
- The four worlds currently use simple generated primitives and training enemies.
- No successful Unity Editor compile or on-device gameplay test is claimed by this audit.
