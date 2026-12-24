# Hero assets and online multiplayer setup

This branch now contains the integration code. The actual Blender GLB files are generated locally and must be imported before the prefabs exist.

## A. Import the five hero models

1. On the Windows PC with Blender installed, open and run `Tools/Blender/SF_Realistic_Cinematic_Hero_Roster.py`.
2. The script exports five GLBs and BLEND files into `SHADOW_FRONTIER_HERO_ASSETS` in the Windows user's home folder.
3. Copy these five GLBs into `Assets/ShadowFrontier/Characters/Source/` in this Unity project:
   - `Shadow_Warrior.glb`
   - `Royal_Paladin.glb`
   - `Night_Assassin.glb`
   - `Arcane_Battle_Mage.glb`
   - `Storm_Archer.glb`
4. Open the project in Unity 6. Wait for package resolution and asset import.
5. Choose **Shadow Frontier > Import Cinematic Hero GLBs**.
6. Confirm prefabs are created in `Assets/ShadowFrontier/Characters/Prefabs/`, controllers in `Assets/ShadowFrontier/Animations/HeroControllers/`, and `Assets/Resources/OnlinePlayer.prefab` exists.
7. Open each prefab and inspect its mesh, humanoid rig, materials, and all five animation states. Correct any import/rig mapping problems in the Model Importer before use.

The importer discovers clips by names containing Idle, Run, Attack, Hit, and Death. Missing clips are logged and are not fabricated. The procedural Blender models are prototypes, not finished AAA cinematic characters. Check skin weights and animation deformation manually.

## B. Configure Unity Gaming Services for online Relay

1. Open the Unity project in the Unity Editor and sign in to the Unity account.
2. In **Project Settings > Services**, link this project to a Unity Cloud project. This repository intentionally does not contain a project ID or credentials.
3. In the Unity Dashboard, enable Authentication and Relay for that Cloud project.
4. Resolve all Package Manager errors for Netcode for GameObjects, Unity Transport, Services Core, Authentication, and Relay.
5. Open **Shadow Frontier > Generate All Game Scenes** to regenerate the main menu with Host Online and Join Online controls.
6. Build and run on two separate devices. On device A tap Host Online; share the displayed Relay join code. On device B enter that code and tap Join Online.
7. Review Unity logs and Relay dashboard if connection fails. Relay join codes expire and a host must remain connected.

This implementation uses anonymous Unity Authentication and Relay join codes. It does not yet include a public matchmaking browser, Lobby discovery, accounts/friends, chat, dedicated servers, anti-cheat, reconnection, or production-grade lag compensation.

## C. Current multiplayer gameplay limitation

The online player prefab is registered from `Resources/OnlinePlayer.prefab`. The included avatar script provides a minimal server-authoritative movement prototype using the legacy keyboard axes. It is not yet wired to the on-screen joystick, combat, enemy spawning, world selection, or player health replication. Do not advertise this as complete multiplayer gameplay until those systems are networked and tested.

## D. Required validation

- Unity Editor resolves all packages without errors.
- All five hero GLBs import and each prefab has the expected Animator/controller.
- Network player prefab contains a root NetworkObject.
- Main menu host starts a Relay host and displays a join code.
- A second device joins using the code.
- Both devices see both player objects and movement synchronizes.
- Disconnect/reconnect, scene transitions, combat, health, and Android touch input are tested before release.

GitHub source changes alone cannot prove Unity compilation or live network connectivity. A real two-device test is mandatory.
