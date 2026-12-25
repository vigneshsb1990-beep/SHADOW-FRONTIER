extends CharacterBody3D
class_name SFPlayerController

@export_group("Movement")
@export var walk_speed := 4.5
@export var sprint_speed := 7.2
@export var acceleration := 18.0
@export var gravity := 22.0
@export var turn_speed := 10.0

@export_group("Rig")
@export var visual_root: Node3D
@export var animator: AnimationPlayer
@export var camera_pivot: Node3D

var move_input := Vector2.ZERO
var sprinting := false
var aiming := false
var dead := false

func set_move_input(value: Vector2) -> void:
    move_input = value.limit_length(1.0)

func set_sprinting(value: bool) -> void:
    sprinting = value

func set_aiming(value: bool) -> void:
    aiming = value

func _physics_process(delta: float) -> void:
    if dead:
        velocity.x = move_toward(velocity.x, 0.0, acceleration * delta)
        velocity.z = move_toward(velocity.z, 0.0, acceleration * delta)
        if not is_on_floor():
            velocity.y -= gravity * delta
        move_and_slide()
        return

    var basis := camera_pivot.global_basis if camera_pivot else global_basis
    var forward := -basis.z
    var right := basis.x
    forward.y = 0.0
    right.y = 0.0
    forward = forward.normalized()
    right = right.normalized()

    var direction := (right * move_input.x + forward * -move_input.y).normalized()
    var speed := sprint_speed if sprinting and not aiming else walk_speed
    var target := direction * speed
    velocity.x = move_toward(velocity.x, target.x, acceleration * delta)
    velocity.z = move_toward(velocity.z, target.z, acceleration * delta)

    if not is_on_floor():
        velocity.y -= gravity * delta
    elif velocity.y < 0.0:
        velocity.y = -0.5

    if direction.length_squared() > 0.001 and visual_root:
        var target_rotation := atan2(-direction.x, -direction.z)
        visual_root.rotation.y = lerp_angle(visual_root.rotation.y, target_rotation, turn_speed * delta)

    _update_animation(direction.length() * (speed / maxf(walk_speed, 0.01)))
    move_and_slide()

func _update_animation(speed_value: float) -> void:
    if animator == null:
        return
    if animator.has_animation("Run") and speed_value > 1.2:
        if animator.current_animation != "Run":
            animator.play("Run")
    elif animator.has_animation("Idle") and animator.current_animation != "Idle":
        animator.play("Idle")

func apply_damage(amount: float) -> void:
    if dead or amount <= 0.0:
        return
    # Health component owns health values; this signal point is for hit reactions.
    if animator and animator.has_animation("Hit"):
        animator.play("Hit")

func set_dead() -> void:
    dead = true
    if animator and animator.has_animation("Death"):
        animator.play("Death")
