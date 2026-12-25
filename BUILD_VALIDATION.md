# SHADOW FRONTIER - Build validation

**Branch:** `feature/realistic-hero-roster`
**Unity version:** `6000.0.60f1` (URP `17.0.4`, glTFast `6.15.1`, Netcode for GameObjects `2.7.0`, Transport `2.5.1`, Services Core `1.13.0`, Authentication `3.4.0`, Relay `1.2.0`)
**Last audit date:** `2026-12-25`

## Summary of Build Result

- **Baseline Android APK:** **NOT GENERATED (BLOCKED)**
  - Unity Editor `6000.0.60f1` and Blender are not installed in the remote Linux verification environment.
  - GitHub Actions workflow `.github/workflows/android-build.yml` (`SHADOW FRONTIER Android Build`, latest inspected run `51739371273` on `4b8a0e3`) fails before Unity starts with:
    `Missing Unity License File and no Serial was found.`
  - Repository GitHub Actions secrets list is currently empty (`[]`); `UNITY_LICENSE` (or `UNITY_SERIAL`, `UNITY_EMAIL`, `UNITY_PASSWORD`) is required to run `game-ci/unity-builder@v4`.
- **No Unity Editor compile, GLB import, APK export, or on-device test is claimed.**

## Changes Completed in This Pass

### Stage 1 — URP 17.0.4 Pipeline Setup (`a5f59bb`)
- Added `Assets/Editor/ShadowFrontierURPSetup.cs` (+ `.meta`) using official Unity 6 / URP `17.0.4` Editor APIs (`ScriptableObject.CreateInstance<UniversalRendererData>()`, `UniversalRenderPipelineAsset.Create(rendererData)`, `GraphicsSettings.defaultRenderPipeline`, `QualitySettings.renderPipeline` across all quality levels).
  - Creates `Assets/ShadowFrontier/Settings/ShadowFrontier_UniversalRenderer.asset` and `Assets/ShadowFrontier/Settings/ShadowFrontier_URPAsset.asset` when missing.
  - Preserves any existing assigned `UniversalRenderPipelineAsset`.
  - Avoids hand-edited `ProjectSettings/*.asset` YAML files (which require Unity 6 to serialize safely).
- Hooked `ShadowFrontierURPSetup.EnsureConfigured()` into `ShadowFrontierSceneGenerator.GenerateAllScenes()` (before material creation) and `ShadowFrontierCloudBuild.BuildAndroid()`.

### Stage 2 — Static Audit, Animation Wiring, Combat Safety & CI Path Fix (`f036511`)
- Fixed a runtime `NameError` (`Nonebpy`) on line 62 of `Tools/Blender/SF_Realistic_Cinematic_Hero_Roster.py` (`rig.animation_data.action=None;bpy.context.scene.frame_end=24`).
- Updated `Assets/Editor/ShadowFrontierHeroImporter.cs` so imported hero Animator Controllers include `Speed` (Float), `Attack`, `Hit`, and `Die` (Trigger) parameters and transitions (`Idle <-> Run`, `AnyState -> Attack/Hit/Death`, `Attack/Hit -> Idle`), guarded so missing clips do not throw.
- Updated `Assets/ShadowFrontier/Scripts/Combat/PlayerHealth.cs` to auto-discover an `Animator` and trigger `Hit` on non-lethal damage and `Die` on defeat.
- Updated `Assets/ShadowFrontier/Scripts/Combat/EnemyAI.cs` to cache `EnemyHealth`, stop pending attack coroutines, and skip movement/animation/damage once `enemyHealth.IsDead` is true (prevents dead enemies acting during `destroyDelay`).
- Updated `.github/workflows/android-build.yml` to align `buildsPath: Build` and `customParameters: -buildPath Build/SHADOW_FRONTIER.apk` with `upload-artifact` path `Build/SHADOW_FRONTIER.apk` and `ShadowFrontierCloudBuild.DefaultBuildPath`.

## Static Verification Results (Non-Unity Environment)

| Check | Result |
| --- | --- |
| Unity `.meta` files & GUID uniqueness | **PASS** — 47 unique valid 32-hex GUIDs, 0 missing, 0 orphan, 0 duplicate |
| `EditorBuildSettings.asset` scene GUIDs | **PASS** — all 6 scenes match their `.unity.meta` GUIDs |
| C# brace/paren balance & removed/deprecated checks | **PASS** — 29 `.cs` files checked; no `Arial.ttf`, no `FindObjectOfType`/`FindObjectsOfType`, balanced braces/parens |
| Animator parameter consistency | **PASS** — `Speed`, `Attack`, `Hit`, `Die` match across `PlayerMotor`, `PlayerCombat`, `PlayerHealth`, `EnemyAI`, `EnemyHealth`, `ShadowFrontierHeroImporter`, `ShadowFrontierEnemyAnimatorSetup` |
| Blender Python syntax & AST check | **PASS** — both `Tools/Blender/*.py` parse cleanly; `Nonebpy` bug removed |
| Committed `.unity` scenes | **TEMPLATE ONLY** — all 6 files are 3,107-byte default scenes until `ShadowFrontierSceneGenerator.GenerateAllScenes()` runs inside Unity |
| Hero GLBs, hero prefabs, `OnlinePlayer.prefab`, `TrainingEnemy.prefab`, URP assets, `Materials/` | **NOT YET GENERATED** — directories do not exist in git yet; must be generated/imported in Blender and Unity 6 |

## Known Warnings & Scope Limitations (Not Modified)

- `OnlineSessionManager.cs` uses `allocation.RelayServer` (deprecated in `com.unity.services.relay` `1.2.0` in favor of `ServerEndpoints`; may emit `CS0618` warning). Multiplayer changes are intentionally deferred.
- `OnlinePlayerAvatar.cs` uses legacy `Input.GetAxisRaw` and is not wired to mobile controls, hero Animator, combat, health, enemies, or world selection.
- `ShadowFrontierEnemyAnimatorSetup.cs` creates `ShadowWarrior.controller` with parameters and transitions, but assigns no `AnimationClip` assets.
- `Tools/Blender/SF_Shadow_Warrior_Generator.py` does not push actions to NLA tracks before GLB export (use `SF_Realistic_Cinematic_Hero_Roster.py` for the 5-hero roster).
- `ShadowFrontierSceneGenerator.cs` currently spawns capsule primitives for `Player` and `TrainingEnemy.prefab` until hero GLBs are imported and wired to a hero selector.
- `ProjectSettings/GraphicsSettings.asset` and `ProjectSettings/QualitySettings.asset` are not yet committed; Unity 6 creates them on first open and `ShadowFrontierURPSetup` assigns the URP asset automatically.
- `index-fixed.js` at the repository root is an unrelated MCP server example.

## Steps to Unblock & Verify Baseline Android APK

1. **GitHub Actions path:** Add `UNITY_LICENSE` (Personal `.ulf` contents) — or `UNITY_SERIAL`, `UNITY_EMAIL`, and `UNITY_PASSWORD` for Pro — under **Settings > Secrets and variables > Actions**, then run **SHADOW FRONTIER Android Build** on branch `feature/realistic-hero-roster`.
2. **Local Unity 6 path (alternative):**
   - Open the repo in **Unity `6000.0.60f1`** with Android Build Support + IL2CPP.
   - Wait for package resolution; confirm 0 console errors.
   - Run **Shadow Frontier > Configure URP Pipeline** (generates `Assets/ShadowFrontier/Settings/` assets and updates `ProjectSettings/GraphicsSettings.asset` / `QualitySettings.asset`).
   - Run **Shadow Frontier > Generate All Game Scenes** (populates all 6 scenes, URP materials, and `TrainingEnemy.prefab`).
   - Optionally generate the 5 hero `.glb` files in Blender on Windows via `Tools/Blender/SF_Realistic_Cinematic_Hero_Roster.py`, copy them to `Assets/ShadowFrontier/Characters/Source/`, and run **Shadow Frontier > Import Cinematic Hero GLBs**.
   - Build Android ARM64 APK (`Build/SHADOW_FRONTIER.apk`) via **File > Build Profiles > Android** or `ShadowFrontierCloudBuild.BuildAndroid`.
3. **Post-build log checks:**
   - Confirm active render pipeline logs `ShadowFrontier_URPAsset` (not `None (Built-in fallback)`).
   - Confirm `pre-build scene validation passed for all six scenes`.
   - Confirm `SHADOW FRONTIER build summary: result=Succeeded` and verify the APK artifact exists.
4. **On-device verification:**
   - Install the newly built APK and verify `MainMenu`, `WorldSelect`, all 4 worlds, camera look, joystick, jump, sprint, attack, enemy damage/death (confirm dead enemies stop attacking), enemy respawn, and player defeat UI.
