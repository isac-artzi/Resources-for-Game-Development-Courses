# pattern_test.gd
# Put this on a Label node. Choose the Factory node in the Inspector.
# 1, 2, 3 = create an enemy.  Space = hit all enemies.
# OBSERVER PATTERN, the part that listens.
extends Label

@export var factory: EnemyFactory
var score := 0

func _ready() -> void:
	text = "Score: 0"

func _unhandled_key_input(event: InputEvent) -> void:
	if not event.is_pressed() or event.is_echo():
		return
	match event.keycode:
		KEY_1: spawn("grunt")
		KEY_2: spawn("runner")
		KEY_3: spawn("boss")
		KEY_SPACE:
			for child in factory.get_children():
				child.take_damage(10)

func spawn(type: String) -> void:
	var place := Vector2(randf_range(100, 900), randf_range(100, 500))
	var enemy := factory.create(type, place)
	enemy.died.connect(_on_enemy_died)          # subscribe

func _on_enemy_died(enemy: Enemy) -> void:
	score += enemy.points
	text = "Score: %d" % score
