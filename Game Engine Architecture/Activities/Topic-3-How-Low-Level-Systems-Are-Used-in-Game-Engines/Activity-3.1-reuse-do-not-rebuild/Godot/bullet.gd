# bullet.gd
# Put this on the root node (Node2D) of your bullet scene: bullet.tscn
extends Node2D

@export var speed := 400.0
@export var lifetime := 3.0

var age := 0.0
var pool: Node = null      # stays null when we do not use a pool

# The spawner calls this every time the bullet is fired.
func launch(owner_pool: Node, start: Vector2) -> void:
	pool = owner_pool
	age = 0.0                        # reset! Old values stay in a reused object
	global_position = start
	show()
	set_process(true)

func _process(delta: float) -> void:
	position.x += speed * delta
	age += delta
	if age < lifetime:
		return
	if pool != null:
		pool.give_back(self)         # back on the shelf
	else:
		queue_free()                 # thrown away
