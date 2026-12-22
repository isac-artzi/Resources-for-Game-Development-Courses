# texture_cache.gd
# Put this on a Label node. Put your images in the folder res://textures
# Type their names in the Inspector, for example: ground.png
extends Label

@export var texture_names: Array[String] = []

var cache := {}          # name -> texture
var loads := 0           # came from the disk
var hits := 0            # was already in memory

func get_texture_by_name(texture_name: String) -> Texture2D:
	# 1. Do we have it already?
	if cache.has(texture_name):
		hits += 1
		return cache[texture_name]

	# 2. No. Load it.
	var path := "res://textures/" + texture_name
	if not ResourceLoader.exists(path):
		push_error("I cannot find " + path + ". In the folder I see: "
			+ str(ResourceLoader.list_directory("res://textures")))
		return null

	# 3. Remember it for next time.
	loads += 1
	cache[texture_name] = load(path)
	return cache[texture_name]

func _unhandled_key_input(event: InputEvent) -> void:
	if not event.is_pressed() or event.is_echo():
		return
	if event.keycode == KEY_L:                  # L = load everything
		for n in texture_names:
			get_texture_by_name(n)
	if event.keycode == KEY_C:                  # C = clear the cache
		cache.clear()                           # nobody uses them now, so Godot frees them

func _process(_delta: float) -> void:
	var mb := Performance.get_monitor(Performance.RENDER_TEXTURE_MEM_USED) / 1048576.0
	text = "L = load all   C = clear\nLoads from disk: %d\nCache hits: %d\nTexture memory: %.1f MB" % [
		loads, hits, mb]
