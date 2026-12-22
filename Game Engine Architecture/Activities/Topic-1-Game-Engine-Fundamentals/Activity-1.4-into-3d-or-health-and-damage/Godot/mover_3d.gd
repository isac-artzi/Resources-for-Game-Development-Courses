# mover_3d.gd
# Put this on a MeshInstance3D (a box). It moves on the ground with the arrow keys.
extends Node3D

@export var speed := 5.0   # meters per second

func _process(delta: float) -> void:
	var d := Input.get_vector("ui_left", "ui_right", "ui_up", "ui_down")
	# y is up in Godot, so we move on x and z. Forward is MINUS z.
	position += Vector3(d.x, 0.0, d.y) * speed * delta
