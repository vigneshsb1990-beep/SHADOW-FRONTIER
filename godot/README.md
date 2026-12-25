# SHADOW FRONTIER — Godot Edition

This is the native Godot project root. Open the `godot/` folder as a project in Godot 4.

## Mobile rendering
The project uses the Compatibility renderer for broader Android GPU support. It is a starting renderer configuration, not a promise that every device will meet a particular frame rate.

## Current foundation
- Project configuration and main scene
- Third-person CharacterBody3D controller
- Camera-relative movement and animation hooks
- Hitscan weapon, ammunition and reload logic
- Enemy pursuit and melee attack logic

## Art integration requirements
The scripts intentionally do not create fake character meshes. Import original authored humanoid GLB/glTF assets with skeletons, animation clips and embedded textures. Assign the imported AnimationPlayer, weapon muzzle, camera and particle scenes in the Inspector.

## Mobile workflow
1. Download the repository ZIP or clone it in Termux.
2. Open the `godot/` folder in Godot Android Editor.
3. Let Godot import the project.
4. Check the Output panel for script parse errors.
5. Configure Android export templates and export an APK when the project is ready.

No Unity dependency. No paid API dependency.