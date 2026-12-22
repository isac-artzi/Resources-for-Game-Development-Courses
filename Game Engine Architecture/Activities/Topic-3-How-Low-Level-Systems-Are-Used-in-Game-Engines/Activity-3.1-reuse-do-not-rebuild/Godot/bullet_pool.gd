# bullet_pool.gd
# Put this on a Node called "Pool". Drag bullet.tscn into the slot in the Inspector.
extends Node

@export var bullet_scene: PackedScene
@export var start_size := 100
var created := 0
var shelf: Array[Node] = []          # bullets that wait

func _ready() -> void:
	for i in start_size:
		give_back(create())

func create() -> Node:
	var b := bullet_scene.instantiate()
	add_child(b)
	created += 1
	return b

func take() -> Node:
	if shelf.is_empty():
		push_warning("Pool is empty. I make one more bullet. Try a bigger start size.")
		return create()
	return shelf.pop_back()          # reuse

func give_back(b: Node) -> void:
	b.hide()                         # hide it, keep it
	b.set_process(false)
	shelf.append(b)
