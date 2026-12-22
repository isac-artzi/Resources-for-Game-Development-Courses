# enemy_factory.gd
# Put this on a Node called "Factory". Drag enemy.tscn into the slot.
# FACTORY PATTERN: this is the only place that knows how to build an enemy.
class_name EnemyFactory
extends Node

@export var enemy_scene: PackedScene

func create(type: String, place: Vector2) -> Enemy:
	var e: Enemy = enemy_scene.instantiate()
	e.position = place
	match type:
		"grunt": setup(e, 10, 1, 1.0)
		"runner": setup(e, 5, 2, 0.6)
		"boss": setup(e, 50, 10, 2.5)
		# TODO (you): add your own enemy type
	add_child(e)
	return e

func setup(e: Enemy, health: int, points: int, size: float) -> void:
	e.health = health
	e.points = points
	e.scale = Vector2.ONE * size
