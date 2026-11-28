extends SceneTree

const PrototypeView := preload("res://src/adapters/inbound/prototype_view.gd")

var _failures: int = 0
var _framing_changes: int = 0


func _initialize() -> void:
	_test_framing.call_deferred()


func _test_framing() -> void:
	var view := PrototypeView.new()
	view.size = Vector2(1260, 540)
	view.framing_changed.connect(func() -> void: _framing_changes += 1)
	root.add_child(view)
	view.present(
		PackedVector2Array([Vector2.ZERO, Vector2.ONE]),
		PackedFloat32Array([0.0, 1.0, 0.0, 2.0]),
		2
	)

	await process_frame
	await process_frame
	var board := view._board
	var original := board._world_rect()
	_expect(_framing_changes == 0, "Initial layout does not invalidate a run")
	_expect(
		Rect2(Vector2.ZERO, board.size).encloses(original) and view.visible_count() == 2,
		"The full map and both markers fit a wide landscape view"
	)

	var start := board.global_position + Vector2(120, 120)
	var first_touch := start + Vector2(400, 10)
	var second_touch := first_touch + Vector2(55, 0)
	_touch(0, start, true)
	_drag(0, start)
	_expect(_framing_changes == 0, "A drag that leaves the camera still does not invalidate")
	_drag(0, first_touch)
	_expect(
		board._world_rect().position.is_equal_approx(original.position + Vector2(400, 10)),
		"One-finger drag moves the camera"
	)
	_expect(view.visible_count() == 1, "Pan leaves exactly one marker in the clip area")
	_expect(_framing_changes == 1, "Effective pan reports a framing change")

	_touch(1, second_touch, true)
	_drag(1, second_touch + Vector2(50, 0))
	_expect(board._world_rect().size.x > original.size.x, "Two-finger pinch zooms the map")
	_expect(_framing_changes == 2, "Effective zoom reports a framing change")
	_touch(0, first_touch, false)
	_touch(1, second_touch + Vector2(50, 0), false)

	view.fit_world()
	_expect(
		board._world_rect().is_equal_approx(original) and view.visible_count() == 2,
		"Programmatic reset restores camera and visible markers"
	)
	_expect(_framing_changes == 2, "Programmatic reset does not invalidate a new run")

	_touch(0, start, true)
	_drag(0, start + Vector2(50, 0))
	_touch(0, start + Vector2(50, 0), false)
	board.fit_world()
	_expect(_framing_changes == 4, "A user fit after panning reports the restored framing")

	view.size = Vector2(960, 540)
	await process_frame
	await process_frame
	_expect(_framing_changes > 4, "A later layout change reports new framing")
	_expect(view.visible_count() == 2, "The full map still fits after resizing")

	if _failures == 0:
		print("Prototype view tests passed")
	quit(1 if _failures > 0 else 0)


func _touch(index: int, position: Vector2, pressed: bool) -> void:
	var input := InputEventScreenTouch.new()
	input.index = index
	input.position = position
	input.pressed = pressed
	root.push_input(input, true)


func _drag(index: int, position: Vector2) -> void:
	var input := InputEventScreenDrag.new()
	input.index = index
	input.position = position
	root.push_input(input, true)


func _expect(condition: bool, description: String) -> void:
	if not condition:
		_failures += 1
		push_error(description)
