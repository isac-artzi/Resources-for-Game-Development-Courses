# crowd.gd
# Put this on a Node3D. Choose a mesh in the Inspector (for example: New SphereMesh).
# It draws many copies of one mesh in two different ways, so you can compare.
extends Node3D

@export var mesh: Mesh
@export var count := 3000
@export var use_multimesh := false      # choose BEFORE you press Play

func _ready() -> void:
	var side := ceili(sqrt(count))
	var places: Array[Vector3] = []
	for i in count:
		places.append(Vector3(i % side, 0, i / side) * 1.5)

	if use_multimesh:                   # way 2: "draw this mesh 3000 times"
		var mm := MultiMesh.new()
		mm.transform_format = MultiMesh.TRANSFORM_3D
		mm.mesh = mesh
		mm.instance_count = count       # set this AFTER the format
		for i in count:
			mm.set_instance_transform(i, Transform3D(Basis(), places[i]))
		var node := MultiMeshInstance3D.new()
		node.multimesh = mm
		add_child(node)
	else:                               # way 1: one node for every copy
		for p in places:
			var node := MeshInstance3D.new()
			node.mesh = mesh
			node.position = p
			add_child(node)
