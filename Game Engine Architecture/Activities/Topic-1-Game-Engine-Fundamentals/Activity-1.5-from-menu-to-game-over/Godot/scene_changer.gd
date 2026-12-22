# scene_changer.gd
# Put this on a Button. Type the next scene's path in the Inspector, for example
# res://game.tscn
extends Button

@export_file("*.tscn") var next_scene: String

func _ready() -> void:
	pressed.connect(_on_pressed)

func _on_pressed() -> void:
	if next_scene == "":
		push_warning("Choose a scene in the Inspector first.")
		return
	get_tree().change_scene_to_file(next_scene)
