# SHADOW FRONTIER - Build validation

**Branch:** `fix/build-safety-maintenance-audit` (based on `build-safety/no-auto-scene-regeneration` @ `b8314f7`)
**Unity version:** `6000.0.60f1` (URP `17.0.4`, glTFast `6.15.1`, Netcode for GameObjects `2.7.0`, Transport `2.5.1`, Services Core `1.13.0`, Authentication `3.4.0`, Relay `1.2.0`)
**Last audit date:** `2026-12-25`

## Summary of Build Result

- **Baseline Android APK:** **NOT GENERATED (BLOCKED / PENDING EXPLICIT SCENE PREP & CLOUD BUILD SETUP)**
  - Unity Editor `6000.0.60f1`, Blender, and the Android NDK are not installed in the remote Linux verification environment.
  - All six committed `.unity` scene files are still 3,107-byte blank templates (`md5=25c210595c`) and `Assets/ShadowFrontier/Prefabs/TrainingEnemy.prefab` is missing, so `ShadowFrontierSceneBootstrap.OnPreprocessBuild` now **intentionally stops builds safely** with `BuildFailedException` instead of auto-regenerating scenes.
  - GitHub Actions workflow `.github/workflows/android-build.yml` (`SHADOW FRONTIER Android Build`, latest run `51789730768` on `f9264be`, branch `feature/realistic-hero-roster`) failed before Unity started with:
    `Missing Unity License File and no Serial was found.`
  - `android-build.yml` only triggers on `workflow_dispatch` or pushes to `feature/realistic-hero-roster`. Unity `6000.0` manual offline `.alf` -> `.ulf` activation does not support Unity Personal (requires desktop Unity Hub), so GitHub Actions cannot be used on Android mobile alone.
- **No Unity Editor compile, GLB import, APK export, or on-device test is claimed.**

## Changes Completed Across Passes

### Stage 1 — URP 17.0.4 Pipeline Setup (`a5f59bb`)
- Added `Assets/Editor/ShadowFrontierURPSetup.cs` (+ `.meta`) using official Unity 6 / URP `17.0.4` Editor APIs (`ScriptableObject.CreateInstance<UniversalRendererData>()`, `UniversalRenderPipelineAsset.Create(rendererData)`, `GraphicsSettings.defaultRenderPipeline`, `QualitySettings.renderPipeline` across all quality levels).
  - Creates `Assets/ShadowFrontier/Settings/ShadowFrontier_UniversalRenderer.asset` and `Assets/ShadowFrontier/Settings/ShadowFrontier_URPAsset.asset` when missing.
  - Preserves any existing assigned `UniversalRenderPipelineAsset`.
  - Avoids hand-edited `ProjectSettings/*.asset` YAML files (which require Unity 6 to serialize safely).
- Hooked `ShadowFrontierURPSetup.EnsureConfigured()` into `ShadowFrontierSceneGenerator.GenerateAllScenes()` (before material creation), `ShadowFrontierCloudBuild.BuildAndroid()`, and `ShadowFrontierCloudBuild.PrepareForCloudBuild()`.

### Stage 2 — Static Audit, Animation Wiring, Combat Safety & CI Path Fix (`f036511`)
- Fixed a runtime `NameError` (`Nonebpy`) on line 62 of `Tools/Blender/SF_Realistic_Cinematic_Hero_Roster.py`.
- Updated `Assets/Editor/ShadowFrontierHeroImporter.cs` so imported hero Animator Controllers include `Speed` (Float), `Attack`, `Hit`, and `Die` (Trigger) parameters and transitions (`Idle <-> Run`, `AnyState -> Attack/Hit/Death`, `Attack/Hit -> Idle`), guarded so missing clips do not throw.
- Updated `Assets/ShadowFrontier/Scripts/Combat/PlayerHealth.cs` to auto-discover an `Animator` and trigger `Hit` on non-lethal damage and `Die` on defeat.
- Updated `Assets/ShadowFrontier/Scripts/Combat/EnemyAI.cs` to cache `EnemyHealth`, stop pending attack coroutines, and skip movement/animation/damage once `enemyHealth.IsDead` is true.
- Updated `.github/workflows/android-build.yml` to align `buildsPath: Build` and `customParameters: -buildPath Build/SHADOW_FRONTIER.apk` with `upload-artifact` path `Build/SHADOW_FRONTIER.apk` and `ShadowFrontierCloudBuild.DefaultBuildPath`.

### Stage 3 — Personal License Workflow Mapping (`e33f549`) & UBA Pre-Export Hook (`b18aa90`, `f9264be`)
- Updated `.github/workflows/android-build.yml` (`e33f549`) to pass `UNITY_EMAIL` and `UNITY_PASSWORD` alongside `UNITY_LICENSE` (no `UNITY_SERIAL`).
- Added `ShadowFrontierCloudBuild.PrepareForCloudBuild()` as a separate **parameterless** pre-export hook for **Unity Build Automation (UBA)** to configure URP, apply Android Player Settings (`LandscapeLeft`, `IL2CPP`, `ARM64`, `Vulkan` / `OpenGLES3`, `com.shadowfrontier.game`), flush assets with `AssetDatabase.SaveAssets()`, and verify six enabled scenes without calling `BuildPipeline.BuildPlayer(...)`.
- Preserved `ShadowFrontierCloudBuild.BuildAndroid()` for CLI / GitHub Actions builds.

### Stage 4 — Build Safety: No Auto Scene Regeneration (`1f827be`, `b8314f7`)
- Removed automatic `ShadowFrontierSceneGenerator.GenerateAllScenes()` calls from both `ShadowFrontierCloudBuild.BuildAndroid()` and `ShadowFrontierCloudBuild.PrepareForCloudBuild()` (`1f827be`).
- Updated `ShadowFrontierSceneBootstrap.EnsureScenesAreGenerated()` (`b8314f7`) to remove `EditorApplication.delayCall` recursion and automatic scene generation. It now throws `BuildFailedException` if Unity is still compiling/importing or if `ScenesNeedGeneration()` returns `true`, directing developers to review/back up scenes and run **Shadow Frontier > Generate All Game Scenes** explicitly.

### Stage 5 — Maintenance Audit Fixes (`fix/build-safety-maintenance-audit`, uncommitted)
- `Assets/ShadowFrontier/Scripts/UI/ShadowFrontierRuntimeRecovery.cs`: passed `Scene` into `EnsureWorldVisible(Scene scene)` and guarded recovery spawns against existing `"{scene.name} Ground"` / `"Ground"` and `PlayerMotor` / `"Player"` so duplicate ground planes and player capsules are not spawned inside valid world scenes.
- `Assets/ShadowFrontier/Scripts/Online/OnlinePlayerAvatar.cs`: guarded `Input.GetAxisRaw(...)` with `#if ENABLE_LEGACY_INPUT_MANAGER` (matching `PlayerMotor.cs`) and null-checked `playerRenderers` in `SetVisible(bool)` to prevent `NullReferenceException` when unassigned on `OnlinePlayer.prefab`.
- `Assets/Editor/ShadowFrontierSceneGenerator.cs`: cleared `text.text = string.Empty;` in `CreateInputField(...)` so the `"ENTER HOST JOIN CODE"` placeholder remains visible instead of being obscured by `"Input Text"`.
- `Assets/ShadowFrontier/Scripts/Online/OnlineSessionManager.cs`: replaced deprecated `allocation.RelayServer` 7-argument `UnityTransport.SetRelayServerData(...)` calls with `new RelayServerData(allocation, "dtls")` (`using Unity.Networking.Transport.Relay;`) for NGO `2.7.0` / Transport `2.5.1` / Relay `1.2.0`.

## Static Verification Results (Non-Unity Environment)

| Check | Result |
| --- | --- |
| Unity `.meta` files & GUID uniqueness | **PASS** — 47 unique valid 32-hex GUIDs, 0 missing, 0 orphan, 0 duplicate |
| `EditorBuildSettings.asset` scene GUIDs | **PASS** — all 6 scenes enabled, files exist, GUIDs match `.unity.meta` |
| C# scene name references | **PASS** — all scene references match the 6 registered scenes |
| Auto scene generation calls | **PASS** — 0 callers of `ShadowFrontierSceneGenerator.GenerateAllScenes()` outside its own menu method |
| C# brace/paren balance & deprecated checks | **PASS** — 29 `.cs` files checked; no `Arial.ttf`, no `FindObjectOfType`/`FindObjectsOfType`, no `allocation.RelayServer`, no unguarded `Input.GetAxisRaw`, balanced braces/parens |
| Animator parameter consistency | **PASS** — `Speed`, `Attack`, `Hit`, `Die` match across scripts and setup tools |
| Blender Python syntax & AST check | **PASS** — both `Tools/Blender/*.py` parse cleanly |
| Committed `.unity` scenes & `TrainingEnemy.prefab` | **EXPECTED BUILD-SAFETY BLOCK** — all 6 files are 3,107-byte blank templates (`md5=25c210595c`) and `TrainingEnemy.prefab` is missing; `ShadowFrontierSceneBootstrap.OnPreprocessBuild` will intentionally fail builds until explicitly prepared |
| Hero GLBs, hero prefabs, `OnlinePlayer.prefab`, URP assets, `Materials/` | **NOT YET GENERATED** — must be generated/imported in Blender and Unity 6 |

## Known Warnings & Scope Limitations (Not Modified)

- `com.unity.services.relay` (`1.2.0`) standalone package is deprecated in Unity 6 in favor of `com.unity.services.multiplayer` (migrating packages is intentionally out of scope; `OnlineSessionManager.cs` now uses `RelayServerData(allocation, "dtls")`).
- `ShadowFrontierCloudBuild.PrepareForCloudBuild()` has a stale XML summary comment mentioning starter scene generation, and does not run content validation prior to switching build targets (builds still fail safely in `ShadowFrontierSceneBootstrap.OnPreprocessBuild`).
- `ShadowFrontierCloudBuild.BuildAndroid()` does not explicitly set `EditorUserBuildSettings.buildAppBundle = false`, `minSdkVersion`, or `targetSdkVersion`, and does not guard `SwitchActiveBuildTarget` with `activeBuildTarget != BuildTarget.Android`.
- `ShadowFrontierSceneBootstrap.ValidateScenesOrFailBuild()` contains a redundant/unreachable second `ScenesNeedGeneration()` check with a stale error message referencing `ShadowFrontierSceneGenerator`.
- `OnlinePlayerAvatar.cs` still uses legacy keyboard axes when `ENABLE_LEGACY_INPUT_MANAGER` is active and is not wired to mobile controls, hero Animator, combat, health, enemies, or world selection.
- `ShadowFrontierEnemyAnimatorSetup.cs` creates `ShadowWarrior.controller` with parameters and transitions, but assigns no `AnimationClip` assets.
- `Tools/Blender/SF_Shadow_Warrior_Generator.py` does not push actions to NLA tracks before GLB export (use `SF_Realistic_Cinematic_Hero_Roster.py` for the 5-hero roster).
- `ShadowFrontierSceneGenerator.cs` currently spawns capsule primitives for `Player` and `TrainingEnemy.prefab` until hero GLBs are imported and wired to a hero selector.
- `ProjectSettings/ProjectSettings.asset`, `GraphicsSettings.asset`, `QualitySettings.asset`, `InputManager.asset`, `TagManager.asset`, and `Packages/packages-lock.json` are not yet committed; Unity 6 creates defaults on first open and `ShadowFrontierURPSetup` assigns the URP asset automatically.
- `index-fixed.js` and `SHADOW_FRONTIER_Phase1_Android_Starter.zip` at the repository root are unrelated to the Unity build.

## Steps to Build a Free Baseline Android APK

### Prerequisite — Explicit Scene Preparation (Required Under Build Safety)
Because builds no longer auto-regenerate scenes:
1. Open the repository in **Unity `6000.0.60f1`** (with Android Build Support + IL2CPP).
2. Wait for package resolution and confirm **0 console errors**.
3. Run **Shadow Frontier > Configure URP Pipeline**.
4. Review/back up existing scenes, then **explicitly** run **Shadow Frontier > Generate All Game Scenes** if you intend to populate the six starter scenes and `Assets/ShadowFrontier/Prefabs/TrainingEnemy.prefab`.
5. (Optional) Generate the 5 hero `.glb` files in Blender via `Tools/Blender/SF_Realistic_Cinematic_Hero_Roster.py`, copy them to `Assets/ShadowFrontier/Characters/Source/`, and run **Shadow Frontier > Import Cinematic Hero GLBs**.
6. Inspect and commit the generated scenes, `TrainingEnemy.prefab`, URP assets, and materials **before** triggering any cloud build (UBA or GitHub Actions).

### Option A — Unity Build Automation (₹0, Android-Only, No `.ulf` File)
Use Unity's official **DevOps Free Tier** from your browser (do **not** click Upgrade or enable Pay-As-You-Go):
1. Open `https://cloud.unity.com` and sign in with your Unity ID.
2. Select or create a free **Unity Cloud Personal** project and confirm DevOps free monthly minutes.
3. Open **Development** → **Build Automation** and connect `vigneshsb1990-beep/SHADOW-FRONTIER` under **Settings → Source control**.
4. Under **Configurations → Add new build target**:
   - **Platform:** `Android`
   - **Branch:** branch containing the explicitly prepared scenes & `TrainingEnemy.prefab`
   - **Unity version:** `6000.0.60f1`
   - **Builder OS:** `Windows`
   - **Android SDK version:** maximum available SDK for `6000.0`
   - **Credentials / Keystore:** default debug signing for baseline testing
   - **Auto-build:** Off initially to conserve free minutes
5. Under **Advanced Settings → Pre-Export Method Name**, enter exactly:
   `ShadowFrontierCloudBuild.PrepareForCloudBuild`
6. Save and run the build only when ready.

### Option B — GitHub Actions (₹0 Public Runner, Requires One-Time Desktop Unity Hub)
- Add `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD` under **Settings > Secrets and variables > Actions** (do **not** add `UNITY_SERIAL` for Personal).
- Ensure the target branch contains explicitly generated scenes and `TrainingEnemy.prefab`, and update/dispatch **SHADOW FRONTIER Android Build** (uses `ShadowFrontierCloudBuild.BuildAndroid`).

### Option C — Local Unity 6 (Desktop)
- After completing the Prerequisite steps above, build Android ARM64 APK (`Build/SHADOW_FRONTIER.apk`) via **File > Build Profiles > Android** or `ShadowFrontierCloudBuild.BuildAndroid`.

## Post-Build Log Checks & On-Device Verification

1. Confirm the build log contains:
   - `SHADOW FRONTIER active render pipeline: ShadowFrontier_URPAsset` (not `None (Built-in fallback)`)
   - `SHADOW FRONTIER: all six scene files passed content validation; no scene regeneration performed.`
   - `SHADOW FRONTIER: pre-build scene validation passed for all six scenes.`
   - `SHADOW FRONTIER pre-export preparation complete for Unity Build Automation (6 enabled scenes).` *(Option A)* or `SHADOW FRONTIER build summary: result=Succeeded` *(Options B/C)*
2. Confirm the build succeeds and download the newly produced `.apk`.
3. Install the APK on Android and verify `MainMenu` (including visible `"ENTER HOST JOIN CODE"` placeholder), `WorldSelect`, all 4 worlds (confirm no duplicate ground/player capsule), camera look, joystick, jump, sprint, attack, enemy damage/death (dead enemies stop attacking), enemy respawn, and player defeat UI.
