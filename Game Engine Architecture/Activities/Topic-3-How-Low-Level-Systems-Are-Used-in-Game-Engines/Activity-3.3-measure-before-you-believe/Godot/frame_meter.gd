# frame_meter.gd
# Put this on a Label node. It measures the average AND the worst frame.
extends Label

@export var measure_seconds := 10.0

var time := 0.0
var worst := 0.0
var frames := 0

func _ready() -> void:
	text = "Measuring..."

func _process(delta: float) -> void:
	time += delta
	frames += 1
	worst = max(worst, delta)
	if time < measure_seconds:
		return
	var mb := Performance.get_monitor(Performance.MEMORY_STATIC) / 1048576.0
	text = "Average: %.2f ms\nWorst: %.2f ms\nMemory: %.1f MB\nNodes: %d" % [
		time / frames * 1000.0, worst * 1000.0, mb,
		Performance.get_monitor(Performance.OBJECT_NODE_COUNT)]
	print(text)
	time = 0.0
	worst = 0.0
	frames = 0
