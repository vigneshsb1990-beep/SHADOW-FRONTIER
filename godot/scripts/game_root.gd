extends Node3D
## Runtime entry point. Authored level scenes and character assets are instanced here.

@export var player_scene: PackedScene
@export var mission_scene: PackedScene

func _ready() -> void:
    if mission_scene:
        var mission := mission_scene.instantiate()
        add_child(mission)
    if player_scene:
        var player := player_scene.instantiate()
        add_child(player)
