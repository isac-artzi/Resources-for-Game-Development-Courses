# collectible.gd
# Put this on an Area2D with a CollisionShape2D and a Sprite2D as children.
# The player is an Area2D in the group "player".
extends Area2D

@export var points := 1

func _ready() -> void:
	area_entered.connect(_on_area_entered)

func _on_area_entered(area: Area2D) -> void:
	if not area.is_in_group("player"):
		return
	get_tree().call_group("game", "add_score", points)   # tell the manager
	queue_free()                                         # remove this coin
