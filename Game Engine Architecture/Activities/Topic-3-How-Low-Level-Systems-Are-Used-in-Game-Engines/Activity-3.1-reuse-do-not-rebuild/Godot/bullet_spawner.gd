# bullet_spawner.gd
# Put this on a Node2D called "Spawner", BELOW the Pool node in the scene tree.
# Leave "Pool" empty = create and free. Choose the Pool node = reuse.
extends Node2D

@export var bullet_scene: PackedScene
@export var pool: Node               # may stay empty
@export var bullets_per_second := 20.0

var waiting := 0.0

func _process(delta: float) -> void:
	waiting += delta * bullets_per_second
	while waiting >= 1.0:            # "while" also catches up after a slow frame
		waiting -= 1.0
		var b: Node
		if pool != null:
			b = pool.take()
		else:
			b = bullet_scene.instantiate()
			get_parent().add_child(b)
		b.launch(pool, global_position)
