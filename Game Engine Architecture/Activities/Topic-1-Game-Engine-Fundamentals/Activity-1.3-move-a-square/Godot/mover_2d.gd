# mover_2d.gd
# Put this on a Sprite2D (or any Node2D). It moves with the arrow keys.
extends Node2D

@export var speed := 300.0   # pixels per second. Change it in the Inspector!

func _process(delta: float) -> void:
	# 1. INPUT: which arrow keys are down?
	var direction := Input.get_vector("ui_left", "ui_right", "ui_up", "ui_down")

	# 2. UPDATE: move. delta makes the speed the same on every computer.
	position += direction * speed * delta

	# 3. RENDER: Godot draws the sprite for us.
