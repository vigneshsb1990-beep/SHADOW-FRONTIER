extends CharacterBody3D
class_name SFEnemyController

@export var target: Node3D
@export var move_speed := 2.4
@export var detection_range := 32.0
@export var attack_range := 2.0
@export var attack_damage := 10.0
@export var attack_interval := 1.25
@export var animator: AnimationPlayer
@export var health := 100.0

var attack_clock := 0.0
var dead := false

func _physics_process(delta: float) -> void:
    if dead or not is_instance_valid(target):
        return
    attack_clock = maxf(0.0, attack_clock - delta)
    var offset := target.global_position - global_position
    offset.y = 0.0
    var distance := offset.length()
    if distance > detection_range:
        _apply_gravity(delta)
        return
    if distance > 0.05:
        look_at(global_position + offset, Vector3.UP)
    if distance > attack_range:
        velocity.x = offset.normalized().x * move_speed
        velocity.z = offset.normalized().z * move_speed
        if animator and animator.has_animation("Run") and animator.current_animation != "Run":
            animator.play("Run")
    else:
        velocity.x = move_toward(velocity.x, 0.0, move_speed * 4.0 * delta)
        velocity.z = move_toward(velocity.z, 0.0, move_speed * 4.0 * delta)
        if attack_clock <= 0.0:
            attack_clock = attack_interval
            if target.has_method("apply_damage"):
                target.apply_damage(attack_damage)
            if animator and animator.has_animation("Attack"):
                animator.play("Attack")
    _apply_gravity(delta)
    move_and_slide()

func _apply_gravity(delta: float) -> void:
    if not is_on_floor():
        velocity.y -= 22.0 * delta
    else:
        velocity.y = -0.5

func apply_damage(amount: float) -> void:
    if dead or amount <= 0.0:
        return
    health -= amount
    if health <= 0.0:
        dead = true
        velocity = Vector3.ZERO
        if animator and animator.has_animation("Death"):
            animator.play("Death")
        await get_tree().create_timer(4.0).timeout
        queue_free()
    elif animator and animator.has_animation("Hit"):
        animator.play("Hit")
