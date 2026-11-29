extends SceneTree

const ColonyView := preload("res://src/adapters/inbound/colony_view.gd")

var _failures := 0
var _events: Array[Variant] = []


func _initialize() -> void:
	_run.call_deferred()


func _run() -> void:
	var view := ColonyView.new()
	view.size = Vector2(960, 540)
	root.add_child(view)
	view.behavior_requested.connect(func(mode: int) -> void: _events.append(mode))
	view.morphology_requested.connect(func(mode: int) -> void: _events.append(mode))
	view.pause_requested.connect(func() -> void: _events.append("pause"))
	view.new_requested.connect(func() -> void: _events.append("new"))
	view.save_requested.connect(func() -> void: _events.append("save"))
	view.load_requested.connect(func() -> void: _events.append("load"))
	view.benchmark_requested.connect(func() -> void: _events.append("benchmark"))
	var snapshot := _snapshot()
	view.present(snapshot)
	view.show_message("Spielstand wurde gespeichert.")
	await process_frame
	await process_frame

	_expect(view._statistics["workers"].text == "2", "Worker count follows the read model")
	_expect(view._statistics["reserve"].text == "26", "Food reserve follows the read model")
	_expect(view._behavior.selected == 2 and view._morphology.selected == 1,
		"Restored behavior and morphology update the controls")
	_expect(view._goal_progress.value == 20 and view._goal_progress.max_value == 120,
		"Sustained-goal progress follows the read model")
	_expect(not view._supply_row.visible and not view._goal.text.contains("Versiegen"),
		"Legacy snapshots have no supply strip or depletion objective")
	_expect(view._message.visible and view._message.text.contains("gespeichert"),
		"Storage feedback is visible in the control panel")
	_expect(view._board._passages.size() == 2 and view._board._trail_texture != null,
		"The same walkable terrain and pheromone field reach the board")
	_expect(_events.is_empty(), "Reading a snapshot does not emit player commands")

	view._behavior.item_selected.emit(1)
	view._morphology.item_selected.emit(0)
	for caption: String in ["Pause", "Neu starten", "Speichern", "Laden", "Techniktest"]:
		var button := _find_button(view, caption)
		_expect(button != null and Rect2(Vector2.ZERO, view.size).encloses(button.get_global_rect()),
			"Action fits the compact landscape layout: %s" % caption)
		if button != null:
			button.pressed.emit()
	_expect(_events == [1, 0, "pause", "new", "save", "load", "benchmark"],
		"All player actions emit their application requests")

	snapshot["supply"] = {"income": 3, "consumed": 5, "empty_returns": 2, "window_ticks": 100}
	snapshot["supply_crisis"] = true
	snapshot["sources"][0].merge({"finite": true, "initial_stock": 15, "stock": 0}, true)
	snapshot["workers"][0]["empty_return"] = true
	view.present(snapshot)
	await process_frame
	await process_frame
	_expect(view._supply_row.visible and view._supply_window.text == "Letzte 5 s",
		"The rolling window is visible with current crisis data")
	_expect(view._supply_income.text == "Zufluss +3" and view._supply_consumed.text == "Verbrauch 5",
		"The supply strip distinguishes arrivals and spending")
	_expect(view._supply_net.text == "Saldo -2" and view._supply_empty_returns.text == "Leer zurück 2",
		"The supply strip shows a deficit and completed empty returns")
	_expect(view._goal.text.contains("Versiegen") and view._goal.text.contains("gedecktem Verbrauch"),
		"The goal describes depletion and the covered supply balance")
	_expect(view._board._sources[0]["stock"] == 0 and view._board._workers[0]["empty_return"],
		"Exhausted source and empty-returning worker data reach the board")
	_expect(Rect2(Vector2.ZERO, view.size).encloses(view._supply_row.get_global_rect()),
		"The supply strip fits the compact landscape layout")
	var pause_button := _find_button(view, "Pause")
	_expect(pause_button != null and Rect2(Vector2.ZERO, view.size).encloses(pause_button.get_global_rect()),
		"Pause fits alongside the crisis objective")

	snapshot["supply"]["income"] = 8
	view.present(snapshot)
	_expect(view._supply_net.text == "Saldo +3", "A recovered supply displays a positive saldo")

	snapshot["goal_met"] = true
	view.present(snapshot)
	view.show_paused(true)
	view.show_message("")
	_expect(view._goal.text == "Kolonieziel erreicht" and view._goal_progress.value == 120,
		"The target state is visible at full progress")
	_expect(view._pause.text == "Fortsetzen" and not view._message.visible,
		"Pause and cleared feedback are reflected")

	view.size = Vector2(1260, 540)
	await process_frame
	await process_frame
	var board := view._board
	var original := board._world_rect()
	_expect(Rect2(Vector2.ZERO, board.size).encloses(original), "The whole cross-section fits")
	var origin := board.global_position + Vector2(100, 100)
	var first := origin + Vector2(80, 10)
	var second := first + Vector2(45, 0)
	_touch(0, origin, true)
	_drag(0, first)
	_expect(board._world_rect().position.is_equal_approx(original.position + Vector2(80, 10)),
		"One-finger movement pans the cross-section")
	_touch(1, second, true)
	_drag(1, second + Vector2(30, 0))
	_expect(board._world_rect().size.x > original.size.x, "A pinch zooms in")
	_touch(0, first, false)
	_touch(1, second + Vector2(30, 0), false)
	var overview := _find_button(view, "Gesamtansicht")
	_expect(overview != null, "An overview button is available")
	if overview != null:
		overview.pressed.emit()
	_expect(board._world_rect().is_equal_approx(original), "Overview restores the original frame")
	_test_formicarium_view(view, snapshot)
	await _test_fine_view(view)
	_test_micro_view(view)

	if _failures == 0:
		print("Colony view tests passed.")
	quit(0 if _failures == 0 else 1)


func _test_formicarium_view(view: ColonyView, snapshot: Dictionary) -> void:
	var board := view._board
	view.show_paused(false)
	snapshot["behavior"] = 1
	snapshot["biology"] = {"exploration_choices": 1}
	snapshot["tick"] = 40
	snapshot["workers"][0].merge({
		"id": 7, "position": Vector2(1.1, 2), "orientation": 0.0,
		"speed": 0.25, "activity": "trail", "crop": 1,
	}, true)
	view.present(snapshot)
	_expect(view._behavior_detail.text.contains("gelernte Wege"),
		"The natural exploration setting explains its effect on route memory")
	var pose = board._poses[7]
	var first_phase: float = pose.phase
	snapshot["tick"] = 41
	snapshot["workers"][0]["position"] = Vector2(1.35, 2)
	snapshot["workers"].reverse()
	view.present(snapshot)
	_expect(board._poses[7] == pose and pose.sample_position(0.5).is_equal_approx(Vector2(1.225, 2)),
		"Pose interpolation follows the worker ID across reordered snapshots")
	_expect(not is_equal_approx(first_phase, pose.phase), "Gait advances with actual movement")
	view.present(snapshot)
	_expect(pose.sample_position(0.5).is_equal_approx(Vector2(1.225, 2)),
		"Refreshing the same tick preserves the current interpolation")
	_expect(pose.crop == 1 and not pose.carrying, "Liquid carried in the crop is not shown as an object in the jaws")
	var walking_phase: float = pose.phase
	snapshot["tick"] = 42
	snapshot["workers"][1].merge({"activity": "share", "speed": 0.0, "orientation": PI, "interaction_partner": 8}, true)
	snapshot["workers"][0].merge({
		"id": 8, "position": Vector2(1.35, 2), "orientation": 0.0,
		"speed": 0.0, "activity": "share", "interaction_partner": 7, "crop": 0,
	}, true)
	snapshot["queen"] = {"position": Vector2(1, 1.6), "activity": "rest"}
	snapshot["brood_items"] = [{"position": Vector2(1.5, 1.8), "stage": "egg"}]
	view.present(snapshot)
	_expect(pose.activity == "share" and pose.speed == 0.0 and pose.phase == walking_phase,
		"A stationary sharing interaction keeps the gait stopped")
	_expect(pose.sample_position(0.0) == pose.position,
		"A stationary tick does not replay the previous movement")
	var partner = board._sharing_partner(pose)
	var rect := board._world_rect()
	_expect(partner == board._poses[8] and not board._display_center(pose, rect, 20.0, 1.0).is_equal_approx(
		board._display_center(partner, rect, 20.0, 1.0)), "Confirmed sharing partners remain distinguishable in the same tunnel cell")
	_expect(pose.position == Vector2(1.35, 2) and partner.position == pose.position,
		"The contact drawing does not change either simulated position")
	_expect(board._queen != null and board._brood_items.size() == 1,
		"Optional queen and brood records are projected to the board")
	var analysis := view.find_child("AnalysisOverlay", true, false) as OptionButton
	_expect(analysis != null, "Analysis can be selected in the HUD")
	if analysis:
		analysis.item_selected.emit(3)
	_expect(board._analysis == 3, "Analysis selection only changes the presentation")
	view.show_paused(true)
	_expect(board._paused and is_equal_approx(board._snapshot_age, board.STEP_SECONDS),
		"Pause freezes the displayed simulation state")


func _test_fine_view(view: ColonyView) -> void:
	var mask := PackedByteArray()
	mask.resize(96 * 48)
	for cell: Vector2i in [Vector2i(10, 10), Vector2i(11, 10), Vector2i(11, 11), Vector2i(11, 12)]:
		mask[cell.y * 96 + cell.x] = 1
	var snapshot := _snapshot()
	snapshot.merge({
		"fine_terrain": true, "world_size": Vector2i(96, 48), "surface_y": 5,
		"walkable": mask, "protein_fed": 4,
		"sources": [{"cell": Vector2i(12, 5), "kind": "insect", "stock": 3}],
		"workers": [{"id": 12, "position": Vector2(11, 11), "activity": "carry_insect", "protein": 1, "crop": 2}],
	}, true)
	view.present(snapshot)
	var board := view._board
	var old_mask := board._fine_passages.get_image()
	_expect(old_mask.get_size() == Vector2i(384, 192) and old_mask.get_pixel(46, 46).a > 0.4,
		"Fine geometry paints a smooth mask around the walkable bend")
	_expect(board._passages.is_empty(), "Fine terrain does not use rectangular passage strips")
	_expect(board._poses[12].protein == 1 and board._poses[12].crop == 2,
		"Solid protein and liquid crop remain separate")
	_expect(view._nutrition.visible and view._nutrition.text.contains("4"),
		"Protein deliveries appear when provided")
	_expect(view._deliveries_tile.caption.text == "Zucker eingetragen"
		and view._deliveries_tile.value.text == "8" and view._statistics["reserve"].text == "26",
		"Returned sugar and current sugar reserves have distinct readouts")
	board.fit_world()
	_expect(Rect2(Vector2.ZERO, board.size).encloses(board._world_rect()), "Fine world fits the board")
	var passage_texture := board._fine_passages
	board._zoom_between(board.size * 0.38, board.size * 0.42, 3.0)
	var world := board._world_rect()
	var cell_size := world.size.x / 96.0
	_expect(board._soil_base.position.is_equal_approx(world.position + Vector2(0.0, 5.0 * cell_size))
		and board._soil_base.size.is_equal_approx(Vector2(world.size.x, 43.0 * cell_size)),
		"The profile stays anchored to the simulated surface after zooming and panning")
	_expect(board._fine_passages == passage_texture, "Camera movement reuses the passage mask")
	mask[12 * 96 + 11] = 0
	snapshot["walkable"] = mask
	view.present(snapshot)
	var new_mask := board._fine_passages.get_image()
	_expect(new_mask.get_pixel(46, 50).a == 0.0 and old_mask.get_pixel(46, 50).a > 0.0,
		"Changed terrain invalidates the cache and closes the solid cell center")
	var honeydew := Vector2i(14, 5)
	var nectar := Vector2i(16, 5)
	snapshot["tick"] = 12
	snapshot["sources"].append_array([{"cell": honeydew, "kind": "honeydew", "stock": 26},
		{"cell": nectar, "kind": "nectar", "stock": 16}])
	snapshot["workers"] = [
		{"id": 23, "position": Vector2(honeydew) + Vector2.LEFT, "activity": "drink",
			"drink_progress": 0.5, "drink_source": honeydew, "crop": 2},
		{"id": 24, "position": Vector2(nectar), "activity": "drink", "drink_progress": 0.5, "crop": 2},
	]
	view.present(snapshot)
	_expect(board._last_honeydew_drink.size() == 1 and board._last_honeydew_drink.get(honeydew) == 12
		and board._poses[23].drink_progress == 0.5, "A real drink highlights its honeydew source even from the next cell")
	view.reset_observation()
	snapshot["workers"] = []
	view.present(snapshot)
	_expect(board._last_honeydew_drink.is_empty(), "Switching saves at the same tick clears old feeding highlights")

	snapshot["tick"] = 13
	snapshot["workers"] = [
		{"id": 25, "position": Vector2(11, 10), "activity": "carry_brood"},
		{"id": 26, "position": Vector2(11, 11), "activity": "carry_soil"},
		{"id": 27, "position": Vector2(10, 10), "activity": "carry_insect", "protein": 1, "food_return_kind": "insect"},
		{"id": 28, "position": Vector2(11, 9), "activity": "return", "crop": 1, "food_return_kind": "sugar",
			"food_return_source_kind": "nectar"},
	]
	snapshot["brood_items"] = [{"id": 30, "cell": Vector2i(11, 10), "stage": "pupa", "carrier_id": 25}]
	snapshot["excavation"] = {"piles": [], "carried_by": [26]}
	view.present(snapshot)
	await process_frame
	await process_frame
	_expect(board._carried_brood == {25: "pupa"} and board._soil_carriers == [26] and board._poses[27].protein == 1,
		"The actual stage and matching carriers reach the ant renderer")
	_expect(board._poses[27].food_return_kind == "insect" and board._poses[28].food_return_kind == "sugar"
		and view._nutrition.text.contains("1 mit Zucker · 1 mit Insekt"),
		"Returning food determines the map badges and counts, separately from other carried objects")
	_expect(board._poses[28].liquid_color == ColonyView.NECTAR, "A nectar load uses the nectar legend color")
	snapshot["workers"][3]["food_return_source_kind"] = "honeydew"
	view.present(snapshot)
	_expect(board._poses[28].liquid_color == ColonyView.HONEYDEW, "A honeydew load uses the honeydew legend color")
	snapshot["brood_items"][0]["carrier_id"] = -1
	snapshot["workers"][2]["food_return_kind"] = ""
	snapshot["workers"][3]["food_return_kind"] = ""
	snapshot["excavation"]["carried_by"] = []
	snapshot["excavation"]["piles"] = [{"cell": Vector2i(11, 11), "units": 1}]
	view.present(snapshot)
	_expect(board._carried_brood.is_empty() and board._soil_carriers.is_empty() and board._soil_piles.size() == 1,
		"After placement, the payload leaves the jaws and returns to the ground")
	_expect(board._poses[27].food_return_kind.is_empty() and board._poses[28].food_return_kind.is_empty()
		and view._nutrition.text.contains("0 mit Zucker · 0 mit Insekt"),
		"A same-tick refresh removes map badges and counts after finishing food trips")


func _test_micro_view(view: ColonyView) -> void:
	var mask := PackedByteArray()
	mask.resize(384 * 192)
	mask[40 * 384 + 44] = 1
	var field := PackedFloat32Array()
	field.resize(96 * 48)
	field[12 * 96 + 11] = 0.04
	var snapshot := _snapshot()
	snapshot.merge({
		"fine_terrain": true, "terrain_resolution": 4, "world_size": Vector2i(384, 192),
		"field_size": Vector2i(96, 48), "field": field, "surface_y": 20, "walkable": mask,
		"workers": [{"id": 41, "position": Vector2(44, 40), "speed": 1.0, "activity": "trail"}],
	}, true)
	view.show_paused(false)
	view.present(snapshot)
	var board := view._board
	var image := board._fine_passages.get_image()
	_expect(image.get_size() == Vector2i(384, 192) and image.get_pixel(44, 40).a == 1.0
		and image.get_pixel(45, 40).a == 0.0, "Micro terrain preserves individual open and solid cells")
	_expect(board._trail_texture != null and board._trail_texture.get_size() == Vector2(96, 48),
		"The coarse pheromone field remains available across the micro world")
	var trail := board._trail_texture.get_image()
	_expect(trail.get_pixel(11, 12).a > 0.14 and trail.get_pixel(10, 12).a == 0.0,
		"The display makes faint trails visible and leaves empty cells transparent")
	var pose = board._poses[41]
	snapshot["tick"] = 1
	snapshot["workers"][0]["position"] = Vector2(45, 40)
	view.present(snapshot)
	_expect(board._poses[41] == pose and pose.sample_position(0.5) == Vector2(44.5, 40),
		"Micro-cell movement interpolates without resetting the ant pose")
	var world := board._world_rect()
	_expect(is_equal_approx(board._source_scale(world.size.x / 384.0),
		clampf(world.size.x / 96.0 * 0.096, 0.80, 4.2)), "Source artwork keeps its world scale")
	var old_texture = board._fine_passages
	board._zoom_between(board.size * 0.5, board.size * 0.5, 2.0)
	_expect(board._fine_passages == old_texture, "Camera movement reuses the micro terrain mask")
	mask[40 * 384 + 45] = 1
	snapshot["walkable"] = mask
	view.present(snapshot)
	_expect(board._fine_passages.get_image().get_pixel(45, 40).a == 1.0,
		"Excavation updates the corresponding micro terrain cell")


func _snapshot() -> Dictionary:
	return {
		"world_size": Vector2i(4, 3), "surface_y": 1, "nest": Vector2i(1, 2),
		"walkable": PackedByteArray([0, 0, 0, 0, 1, 1, 1, 1, 0, 1, 1, 0]),
		"field": PackedFloat32Array([0, 0, 0, 0, 0, 0.5, 0, 0, 0, 0, 0, 0]),
		"sources": [{"cell": Vector2i(3, 1), "stock": 15}],
		"workers": [
			{"cell": Vector2i(1, 2), "cargo": 0, "energy": 0.75, "morphology": 0},
			{"cell": Vector2i(3, 1), "cargo": 2, "energy": 0.5, "morphology": 1},
		],
		"reserve": 26, "brood": 3, "deliveries": 8, "behavior": 2, "morphology": 1,
		"goal_workers": 18, "goal_reserve": 22, "goal_duration": 120,
		"goal_progress": 20, "goal_met": false,
	}


func _find_button(node: Node, caption: String) -> Button:
	if node is Button and node.text == caption:
		return node
	for child: Node in node.get_children():
		var match_button := _find_button(child, caption)
		if match_button != null:
			return match_button
	return null


func _touch(index: int, position: Vector2, pressed: bool) -> void:
	var event := InputEventScreenTouch.new()
	event.index = index
	event.position = position
	event.pressed = pressed
	root.push_input(event, true)


func _drag(index: int, position: Vector2) -> void:
	var event := InputEventScreenDrag.new()
	event.index = index
	event.position = position
	root.push_input(event, true)


func _expect(condition: bool, description: String) -> void:
	if not condition:
		_failures += 1
		push_error(description)
