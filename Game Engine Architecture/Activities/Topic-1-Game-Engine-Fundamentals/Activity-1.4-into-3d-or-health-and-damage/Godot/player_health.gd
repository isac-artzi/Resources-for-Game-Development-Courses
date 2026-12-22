# player_health.gd
# Put this on an Area2D that has a CollisionShape2D and a Sprite2D as children.
# Arrow keys move the player. Damage zones are Area2D nodes in the group "damage".
extends Area2D

@export var speed := 300.0
var health := 100

func _ready() -> void:
	area_entered.connect(_on_area_entered)   # call our function when we touch an area
	print("Health: ", health)

func _process(delta: float) -> void:
	position += Input.get_vector("ui_left", "ui_right", "ui_up", "ui_down") * speed * delta

func _on_area_entered(area: Area2D) -> void:
	if area.is_in_group("damage"):
		health = max(0, health - 10)         # never below zero
		print("Health: ", health)
		if health == 0:
			print("GAME OVER")
