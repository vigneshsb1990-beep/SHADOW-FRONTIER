extends Node3D
class_name SFWeaponController

signal ammo_changed(current: int, reserve: int)
signal hit_confirmed(target: Node, point: Vector3)

@export var aim_camera: Camera3D
@export var muzzle: Node3D
@export var character_animator: AnimationPlayer
@export var muzzle_flash: GPUParticles3D
@export var impact_particles: PackedScene
@export var fire_audio: AudioStreamPlayer3D
@export var reload_audio: AudioStreamPlayer3D
@export var damage := 28.0
@export var range := 180.0
@export var rounds_per_minute := 540.0
@export var magazine_size := 30
@export var reserve_ammo := 120
@export var reload_seconds := 1.8

var ammo := 30
var reloading := false
var next_fire_time := 0.0

func _ready() -> void:
    ammo = magazine_size
    ammo_changed.emit(ammo, reserve_ammo)

func fire() -> void:
    if reloading or Time.get_ticks_msec() / 1000.0 < next_fire_time:
        return
    if ammo <= 0:
        reload()
        return
    if aim_camera == null or muzzle == null:
        push_warning("Weapon requires Aim Camera and Muzzle references.")
        return

    next_fire_time = Time.get_ticks_msec() / 1000.0 + 60.0 / rounds_per_minute
    ammo -= 1
    ammo_changed.emit(ammo, reserve_ammo)
    if muzzle_flash:
        muzzle_flash.restart()
        muzzle_flash.emitting = true
    if fire_audio:
        fire_audio.play()
    if character_animator and character_animator.has_animation("Fire"):
        character_animator.play("Fire")

    var origin := aim_camera.global_position
    var direction := -aim_camera.global_basis.z
    var query := PhysicsRayQueryParameters3D.create(origin, origin + direction * range)
    query.exclude = [get_parent().get_rid()] if get_parent() is CollisionObject3D else []
    var result := get_world_3d().direct_space_state.intersect_ray(query)
    if not result.is_empty():
        var collider: Object = result.get("collider")
        if collider and collider.has_method("apply_damage"):
            collider.apply_damage(damage)
        if impact_particles:
            var impact := impact_particles.instantiate() as Node3D
            get_tree().current_scene.add_child(impact)
            impact.global_position = result.position
            impact.look_at(result.position + result.normal)
        hit_confirmed.emit(collider, result.position)

func reload() -> void:
    if reloading or ammo == magazine_size or reserve_ammo <= 0:
        return
    reloading = true
    if character_animator and character_animator.has_animation("Reload"):
        character_animator.play("Reload")
    if reload_audio:
        reload_audio.play()
    await get_tree().create_timer(reload_seconds).timeout
    var needed := magazine_size - ammo
    var loaded := mini(needed, reserve_ammo)
    ammo += loaded
    reserve_ammo -= loaded
    reloading = false
    ammo_changed.emit(ammo, reserve_ammo)
