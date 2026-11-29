extends SceneTree

const Game = preload("res://src/bootstrap/game_modes.tscn")

var _failed := 0


func _initialize() -> void:
	_run.call_deferred()


func _run() -> void:
	var game := Game.instantiate()
	root.add_child(game)
	var nest = game._spatial
	await _frames()
	_expect(nest._session.read_view().tick > 0, "The normal entry starts the 3D nest")
	_expect(nest._scene.revision == 0 and not nest._scene._surfaces.is_empty(), "The 3D adapter receives initial block geometry")
	nest._toggle_pause()
	var frozen_tick: int = nest._session.read_view().tick
	await _frames()
	_expect(nest._session.read_view().tick == frozen_tick, "Pause stops only the simulation")
	var scene = nest._scene
	var camera_position: Vector3 = scene._camera.position
	var radius: float = scene._camera.size
	_touch(scene, 0, Vector2(180, 160))
	_drag(scene, 0, Vector2(195, 152), Vector2(15, -8))
	_expect(camera_position != scene._camera.position, "One finger orbits the volume")
	_touch(scene, 1, Vector2(250, 150))
	_drag(scene, 1, Vector2(300, 160), Vector2(50, 10))
	_expect(scene._camera.size < radius, "Pinch zoom works on the 3D scene")
	nest._slice.value = 12
	_expect(scene._slice == 12, "Changing the cut updates the adapter while paused")
	nest._mark_shaft(true)
	_expect(scene._slice == 7, "The construction action focuses the shaft cut")
	for tick: int in 180:
		nest._session.step()
	nest._refresh()
	_expect(nest._session.read_view().opened == 2 and scene.revision == 2, "The rendered geometry follows both domain excavations")
	_expect(nest._dig.disabled, "The digging control shows that the shaft is open")
	var finished_tick: int = nest._session.read_view().tick
	nest.legacy_requested.emit()
	await _frames()
	_expect(game._legacy.visible and game._legacy._session.read_view().tick > 0, "The previous colony is accessible")
	game._legacy._view.spatial_requested.emit()
	await _frames()
	_expect(nest.visible and nest._session.read_view().tick == finished_tick, "Switching back preserves the paused 3D world")
	if _failed == 0:
		print("3D game entry and observation tests passed.")
	quit(0 if _failed == 0 else 1)


func _touch(scene: Control, finger: int, point: Vector2) -> void:
	var event := InputEventScreenTouch.new()
	event.index = finger
	event.position = point
	event.pressed = true
	scene._gui_input(event)


func _drag(scene: Control, finger: int, point: Vector2, delta: Vector2) -> void:
	var event := InputEventScreenDrag.new()
	event.index = finger
	event.position = point
	event.relative = delta
	scene._gui_input(event)


func _frames() -> void:
	var end := Time.get_ticks_msec() + 130
	while Time.get_ticks_msec() < end:
		await process_frame


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_failed += 1
		push_error(message)
