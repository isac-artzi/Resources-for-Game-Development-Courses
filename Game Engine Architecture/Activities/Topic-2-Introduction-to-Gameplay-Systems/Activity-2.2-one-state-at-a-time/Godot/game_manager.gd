# game_manager.gd
# Put this on a Label node called "Game". The game is always in exactly ONE state.
extends Label

enum GameState { MENU, PLAYING, PAUSED, GAME_OVER, VICTORY }

@export var score_to_win := 5
var state := GameState.MENU
var score := 0

func _ready() -> void:
	add_to_group("game")                         # other nodes can find the manager here
	process_mode = Node.PROCESS_MODE_ALWAYS      # the manager still works while paused
	change_state(GameState.MENU)

func _unhandled_key_input(event: InputEvent) -> void:
	if not event.is_pressed() or event.is_echo():
		return
	var key: int = event.keycode
	match state:
		GameState.MENU:
			if key == KEY_SPACE: change_state(GameState.PLAYING)
		GameState.PLAYING:
			if key == KEY_P: change_state(GameState.PAUSED)
			if key == KEY_G: change_state(GameState.GAME_OVER)   # test key
		GameState.PAUSED:
			if key == KEY_P: change_state(GameState.PLAYING)
		GameState.GAME_OVER, GameState.VICTORY:
			pass   # TODO (you): go back to the menu when the player presses R

# Every change goes through this one function.
func change_state(next: GameState) -> void:
	print(GameState.keys()[state], " -> ", GameState.keys()[next])
	state = next
	get_tree().paused = state != GameState.PLAYING   # stops the game world
	show_text()

func add_score(points: int) -> void:
	score += points
	show_text()
	if score >= score_to_win:
		change_state(GameState.VICTORY)

func show_text() -> void:
	text = "%s   Score: %d\nSpace = start   P = pause   G = test game over" % [
		GameState.keys()[state], score]
