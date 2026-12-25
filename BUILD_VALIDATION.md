# SHADOW FRONTIER - Build validation

**Branch:** `feature/realistic-hero-roster`
**Unity version:** `6000.0.60f1` (URP `17.0.4`, glTFast `6.15.1`, Netcode for GameObjects `2.7.0`, Transport `2.5.1`, Services Core `1.13.0`, Authentication `3.4.0`, Relay `1.2.0`)
**Last audit date:** `2026-12-25`

## Summary of Build Result

- **Baseline Android APK:** **NOT GENERATED (BLOCKED / PENDING CLOUD BUILD SETUP)**
  - Unity Editor `6000.0.60f1` and Blender are not installed in the remote Linux verification environment.
  - GitHub Actions workflow `.github/workflows/android-build.yml` (`SHADOW FRONTIER Android Build`, latest run `51782015851` on `e33f549`) failed before Unity started with:
    `Missing Unity License File and no Serial was found.`
  - Repository GitHub Actions secrets list returned `{"total_count":0,"secrets":[]}`. Unity `6000.0` manual offline `.alf` -> `.ulf` activation does not support Unity Personal (requires desktop Unity Hub), so GitHub Actions cannot be used on Android mobile alone.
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

### Stage 3 — Personal License Workflow Mapping (`e33f549`) & UBA Pre-Export Preparation (unpushed)
- Updated `.github/workflows/android-build.yml` (`e33f549`) to pass `UNITY_EMAIL` and `UNITY_PASSWORD` alongside `UNITY_LICENSE` (no `UNITY_SERIAL`).
- Added `ShadowFrontierCloudBuild.PrepareForCloudBuild()` as a separate **parameterless** pre-export method for **Unity Build Automation (UBA)** so UBA can configure URP, generate all six starter scenes, apply Android Player Settings (`LandscapeLeft`, `IL2CPP`, `ARM64`, `Vulkan` / `OpenGLES3`, `com.shadowfrontier.game`), and validate enabled scene count without calling `BuildPipeline.BuildPlayer(...)`.
- Preserved `ShadowFrontierCloudBuild.BuildAndroid()` unchanged for CLI / GitHub Actions builds.
- Preserved all five hero roster requirements (`Shadow_Warrior`, `Royal_Paladin`, `Night_Assassin`, `Arcane_Battle_Mage`, `Storm_Archer`) and existing capsule placeholders.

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

## Steps to Build a Free Baseline Android APK

### Option A — Unity Build Automation (₹0, Android-Only, No `.ulf` File)
Use Unity's official **DevOps Free Tier** from your Android browser (do **not** click Upgrade or enable Pay-As-You-Go; free-tier usage pauses automatically if a monthly limit is reached):

1. Open `https://cloud.unity.com` (enable **Desktop site** in Chrome if needed) and sign in with your Unity ID.
2. Select or create a free **Unity Cloud Personal** project.
3. Open **Manage organization** → **Usage allowance** → **DevOps** and confirm free monthly minutes (e.g., `200` Windows Micro min/mo, `100` Mac Standard min/mo). Do **not** add billing or opt in to Pay-As-You-Go.
4. Open the menu → **Development** → **Build Automation** *(if missing under Shortcuts, tap `+` next to Shortcuts and add Build Automation)*.
5. Under **Settings → Source control**, choose **GitHub**, authorize with a read-only Personal Access Token (PAT) or SSH key, select repository `vigneshsb1990-beep/SHADOW-FRONTIER`, and save.
6. Under **Configurations → Add new build target**:
   - **Platform:** `Android`
   - **Branch:** `feature/realistic-hero-roster`
   - **Unity version:** `6000.0.60f1` *(if unavailable, record the closest `6000.0.x` patch listed and review before upgrading)*
   - **Builder OS:** `Windows` *(uses the 200 free min/mo allowance)*
   - **Android SDK version:** select the **maximum available** SDK for `6000.0` (required by UBA docs)
   - **Credentials / Keystore:** leave default debug signing for baseline testing
   - **Auto-build:** keep **Off** initially to conserve free minutes
7. Under **Advanced Settings → Pre-Export Method Name**, enter exactly:
   `ShadowFrontierCloudBuild.PrepareForCloudBuild`
8. Save changes. Run the build **only when ready** from **Configurations → Build**.
9. Note: UBA builds the current capsule-placeholder baseline APK; it cannot run Blender to generate the five hero `.glb` files.

### Option B — GitHub Actions (₹0 Public Runner, Requires One-Time Desktop Unity Hub)
Only usable if you later access Windows/macOS/Linux once to activate Unity Personal in Unity Hub and copy `Unity_lic.ulf`:
- Add `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD` under **Settings > Secrets and variables > Actions** (do **not** add `UNITY_SERIAL` for Personal).
- Consider freeing unused preinstalled runner disk space before `game-ci/unity-builder@v4` due to the 14 GB SSD limit on `ubuntu-latest`.
- Dispatch **SHADOW FRONTIER Android Build** on branch `feature/realistic-hero-roster` (uses `ShadowFrontierCloudBuild.BuildAndroid`).

### Option C — Local Unity 6 (Desktop)
- Open the repo in **Unity `6000.0.60f1`** with Android Build Support + IL2CPP.
- Wait for package resolution; confirm 0 console errors.
- Run **Shadow Frontier > Configure URP Pipeline** and **Shadow Frontier > Generate All Game Scenes**.
- Generate the 5 hero `.glb` files in Blender via `Tools/Blender/SF_Realistic_Cinematic_Hero_Roster.py`, copy them to `Assets/ShadowFrontier/Characters/Source/`, and run **Shadow Frontier > Import Cinematic Hero GLBs**.
- Build Android ARM64 APK (`Build/SHADOW_FRONTIER.apk`) via **File > Build Profiles > Android** or `ShadowFrontierCloudBuild.BuildAndroid`.

## Post-Build Log Checks & On-Device Verification

1. Confirm the build log contains:
   - `SHADOW FRONTIER active render pipeline: ShadowFrontier_URPAsset` (not `None (Built-in fallback)`)
   - `SHADOW FRONTIER pre-export preparation complete for Unity Build Automation (6 enabled scenes).` *(Option A)* or `SHADOW FRONTIER build summary: result=Succeeded` *(Options B/C)*
   - `pre-build scene validation passed for all six scenes`
2. Confirm the build succeeds and download the newly produced `.apk` from **Build history** (UBA) or **Actions** artifacts (GitHub Actions).
3. Install the new APK on Android and verify `MainMenu`, `WorldSelect`, all 4 worlds, camera look, joystick, jump, sprint, attack, enemy damage/death (confirm dead enemies stop attacking), enemy respawn, and player defeat UI.
