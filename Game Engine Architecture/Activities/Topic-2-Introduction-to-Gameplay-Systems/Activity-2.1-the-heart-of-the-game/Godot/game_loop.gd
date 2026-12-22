# game_loop.gd
# Put this on a Label node. It shows the three parts of the game loop.
extends Label

var frame_count := 0
var game_time := 0.0
var paused := false

func _process(delta: float) -> void:
	# ---- 1. INPUT ----
	if Input.is_action_just_pressed("ui_accept"):   # Space or Enter
		paused = not paused

	# ---- 2. UPDATE ----
	if not paused:
		frame_count += 1
		game_time += delta

	# ---- 3. RENDER ---- (we write the text, Godot draws it)
	text = "Frame: %d\nGame time: %.1f s\nThis frame: %.1f ms\nFPS: %d\n%s  (Space)" % [
		frame_count, game_time, delta * 1000.0,
		Engine.get_frames_per_second(), "PAUSED" if paused else "RUNNING"]
