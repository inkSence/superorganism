extends SceneTree

const Game = preload("res://src/bootstrap/game.tscn")

var _failed := 0


func _initialize() -> void:
	_run.call_deferred()


func _run() -> void:
	var game = Game.instantiate()
	root.add_child(game)
	await _wait_for_frames()
	_expect(game._session.read_view()["tick"] > 0, "The game starts and advances automatically")
	_expect(game._session.read_view()["world_size"] == Vector2i(384, 192), "The main game starts on the micro terrain")
	game._foreground.notification(Node.NOTIFICATION_APPLICATION_FOCUS_OUT)
	var background_tick: int = game._session.read_view()["tick"]
	await _wait_for_frames()
	_expect(game._session.read_view()["tick"] == background_tick, "Losing foreground pauses the world")
	game._foreground.notification(Node.NOTIFICATION_APPLICATION_FOCUS_IN)
	await _wait_for_frames()
	var resumed_ticks: int = game._session.read_view()["tick"] - background_tick
	_expect(resumed_ticks > 0 and resumed_ticks <= 4, "Returning resumes without background catch-up")

	game._view.pause_requested.emit()
	var paused_tick: int = game._session.read_view()["tick"]
	await _wait_for_frames()
	_expect(game._session.read_view()["tick"] == paused_tick, "Pause holds the current tick")
	game._view.behavior_requested.emit(2)
	game._view.morphology_requested.emit(1)
	_expect(game._session.read_view()["behavior"] == 2, "Behavior control reaches the domain")
	_expect(game._session.read_view()["morphology"] == 1, "Morphology control reaches the domain")

	game._view.benchmark_requested.emit()
	await _wait_for_frames()
	_expect(is_instance_valid(game._benchmark), "Technical benchmark opens from the playable game")
	_expect(game._session.read_view()["tick"] == paused_tick, "Benchmark preserves the colony")
	game._close_benchmark()
	await process_frame
	await process_frame
	_expect(not is_instance_valid(game._benchmark), "Closing the benchmark returns to the game")
	_expect(game._view.visible and game._paused, "Returning restores the previous pause state")

	game._view.new_requested.emit()
	_expect(game._session.read_view()["tick"] == 0, "New colony resets the world")
	_expect(game._session.read_view()["behavior"] == 0, "New colony resets the behavior")
	await _wait_for_frames()
	_expect(game._session.read_view()["tick"] > 0, "New colony starts to advance")
	if _failed == 0:
		print("Playable game integration tests passed.")
	quit(0 if _failed == 0 else 1)


func _wait_for_frames() -> void:
	var end := Time.get_ticks_msec() + 125
	while Time.get_ticks_msec() < end:
		await process_frame


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_failed += 1
		push_error(message)
