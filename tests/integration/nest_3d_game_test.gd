extends SceneTree

const World = preload("res://src/domain/simulation/nest_world.gd")
const Earthworks = preload("res://src/domain/nest/earthworks.gd")
const Terrain = preload("res://src/domain/nest/volume_terrain.gd")
const SaveFile = preload("res://src/adapters/outbound/save_file/colony_save_file.gd")
const ConstructionSettings = preload("res://src/application/config/construction_settings.gd")

var _failed := 0


func _initialize() -> void:
	_run.call_deferred()


func _run() -> void:
	var error := change_scene_to_file(ProjectSettings.get_setting("application/run/main_scene"))
	if error != OK:
		push_error("The configured main scene could not start.")
		quit(1)
		return
	await scene_changed
	var nest = current_scene.get_node("Nest3D")
	await _frames()
	_expect(nest._session.read_view().tick > 0, "The normal entry starts the 3D nest")
	_check_founding_entry(nest)
	nest._test_nest = true
	nest._restart()
	await _frames()
	_expect(nest._scene.revision == 0 and not nest._scene._surfaces.is_empty(), "The 3D adapter receives initial block geometry")
	_expect(nest._trails.button_pressed and nest._scene._trail.visible, "The pheromone overlay is enabled on entry")
	_check_map_legend(nest)
	_check_colony_metrics(nest)
	var initial_sugar: String = nest._sugar_metric.value.text
	nest._toggle_pause()
	var frozen_tick: int = nest._session.read_view().tick
	await _frames()
	_expect(nest._session.read_view().tick == frozen_tick, "Pause stops only the simulation")
	_check_colony_settings(nest)
	var scene = nest._scene
	_expect(scene._landscape._surface != null and scene._landscape._stocks.size() == 3,
		"The 3D scene mounts the original plant art and each of the food types")
	_expect(scene._landscape._stock_canvases[0].fraction == nest._session.read_view().food[0].fullness,
		"Food appearance reflects the stored quantity")
	_expect(scene._surface_exit == Terrain.FINE_EXIT and scene._landscape._stock_canvases[0].surface_plant,
		"The normal side cut includes the exit and the surface honeydew plant")
	_expect(scene._cell_size == 0.5 and scene._ground_y() == 9.5
		and is_equal_approx(scene._cut_z(), 3.495),
		"Rendering preserves the physical dimensions of the side cut")
	var camera_position: Vector3 = scene._camera.position
	var radius: float = scene._camera.size
	_touch(scene, 0, Vector2(180, 160))
	_drag(scene, 0, Vector2(195, 152), Vector2(15, -8))
	_expect(camera_position != scene._camera.position, "One finger pans across the cut")
	_touch(scene, 1, Vector2(250, 150))
	_drag(scene, 1, Vector2(300, 160), Vector2(50, 10))
	_expect(scene._camera.size < radius, "Pinch zoom works on the 3D scene")
	_expect(scene._camera.basis.is_equal_approx(Basis.IDENTITY), "The camera stays perpendicular to the side during touch input")
	_expect(scene._slice == 7 and not nest._legacy_cut.visible, "The standard cut exposes all six air layers without a depth selector")
	var ants: MultiMesh = scene._ants._body[0]
	_expect(ants.visible_instance_count + scene._ants._overview.visible_instance_count
		== nest._session.read_view().workers.size() + 1,
		"The side cut includes every worker and the queen")
	var reached_surface := false
	var returned_with_honeydew := false
	for tick: int in 450:
		nest._session.step()
		nest._refresh()
		var view: Dictionary = nest._session.read_view()
		for pose: Dictionary in view.workers:
			reached_surface = reached_surface or pose.position[1] >= 19.9
			returned_with_honeydew = returned_with_honeydew or (pose.cargo == 0 and pose.position[1] < 6.0)
		if returned_with_honeydew:
			break
	_expect(reached_surface and returned_with_honeydew and scene.revision == 0,
		"The default game exposes a working route from the starting gallery to the surface and back without digging")
	_expect(scene._trail.mesh != null, "Foragers create a visible trail during normal play")
	nest._trails.button_pressed = false
	_expect(not scene._trail.visible, "The trail can be hidden")
	nest._trails.button_pressed = true
	_expect(scene._trail.visible and scene._trail.mesh != null, "The switch restores the current trail while paused")
	nest._restart()
	_expect(scene._trail.mesh == null, "Starting a new colony clears the old trail")
	nest._toggle_pause()
	nest._mark_shaft(true)
	_expect(scene._camera.size < radius and scene._slice == 7, "The construction action zooms in without changing the cut")
	for tick: int in 300:
		nest._session.step()
	nest._refresh()
	_expect(nest._session.read_view().opened == Terrain.FINE_SHAFT.size() and scene.revision == Terrain.FINE_SHAFT.size(),
		"The rendered geometry follows each fine excavation")
	_expect(nest._dig.disabled, "The digging control shows that the shaft is open")
	_expect(nest._goal_progress.value == nest._goal_progress.max_value and nest._goal.text == "Zweiter Schacht geöffnet",
		"The objective shows the completed excavation")
	_check_colony_metrics(nest)
	_expect(nest._sugar_metric.value.text != initial_sugar, "Sugar deliveries update the displayed reserve")
	nest._session._world = World.new(Earthworks.new(2.0, 1), 42, 22, 1)
	nest._refresh(true)
	_expect(nest._legacy_cut.visible and nest._slice.value == 13, "A deep-layout save opens with a depth selector")
	_expect(nest._goal_progress.value == 0 and nest._goal_progress.max_value == World.LEGACY_SHAFT.size(),
		"The excavation goal uses the loaded layout's shaft size")
	nest._slice.value = 7
	_expect(scene._slice == 7, "Older maps can expose another layer in the side view")
	_check_trail_cut(nest)
	nest._restart()
	_expect(not nest._legacy_cut.visible and scene._slice == 7, "Restart returns to the shallow side cut")
	_check_analysis(nest)
	_check_excavation_observation(nest)
	if _failed == 0:
		print("3D game entry and observation tests passed.")
	quit(0 if _failed == 0 else 1)


func _check_founding_entry(nest: Control) -> void:
	_check_construction_settings(nest)
	var view: Dictionary = nest._session.read_view()
	_expect(view.has("founding") and view.workers.is_empty() and nest._reserves_metric.visible,
		"The ordinary game starts with a single visible queen and founding metrics")
	_expect(nest._scene._ants._current.has(-1) and nest._follow_queen, "The opening camera follows the simulated queen")
	nest._toggle_pause()
	nest._scene._pan_by(Vector2(20, 0))
	_expect(not nest._follow_queen, "Manual motion cancels camera following")
	nest._focus_queen()
	_expect(nest._follow_queen, "The queen button resumes following")
	nest._speed.select(2)
	var hatch := false
	for tick: int in 4000:
		nest._session.step()
		if nest._check_milestone():
			nest._refresh()
			hatch = true
			break
	_expect(hatch and nest._speed.selected == 0, "Fast-forward returns to normal speed at the first hatch")
	view = nest._session.read_view()
	_expect(view.founding.milestone == 3 and nest._scene._ants._current.size() > 1 and view.workers.is_empty(),
		"A pale newly hatched ant is rendered before it counts as a working ant")
	_expect(nest._scene._surface_pile.visible and nest._scene._surface_exit == Terrain.NO_CELL,
		"The 3D scene reflects the soil pile and closed nest")
	var queen_depth: float = view.founding.queen.position.z
	_expect(nest._scene._slice == int(queen_depth) and nest._scene._ants._body[0].visible_instance_count > 0,
		"The cut plane passes through the chamber and leaves the queen visible")
	for tick: int in 1300:
		nest._session.step()
		if nest._session.milestone() == 6:
			break
	nest._refresh()
	_expect(nest._session.milestone() == 6 and nest._scene._surface_exit != Terrain.NO_CELL and nest._sugar_metric.visible,
		"The play UI shows the reopened entrance and switches to colony metrics")
	var file_path := "user://founding-game-test-%d.json" % OS.get_process_id()
	var save = nest._session._saves
	nest._session._saves = SaveFile.new(file_path)
	var captured: Dictionary = nest._session._world.capture()
	nest._save()
	nest._restart()
	_expect(nest._session.milestone() == 0, "Restart starts a fresh founding session")
	nest._load()
	_expect(nest._session._world.capture() == captured and nest._scene._surface_exit != Terrain.NO_CELL,
		"Loading through the game restores the founding state and the reconstructed geometry")
	_check_construction_settings(nest)
	nest._session._saves = save
	DirAccess.remove_absolute(file_path)


func _check_construction_settings(nest: Control) -> void:
	var earthworks: Earthworks = nest._session._world._earthworks
	_expect(earthworks._speed == maxf(0.5, ConstructionSettings.EARTHWORK_SPEED)
		and earthworks._depth_radius == maxi(0, ConstructionSettings.EXCAVATION_DEPTH_RADIUS),
		"The game supplies application construction settings on start and load")


func _check_analysis(nest: Control) -> void:
	nest._toggle_pause()
	var view: Dictionary = nest._session.read_view()
	var fixture := {
		"id": 0, "position": [20.0, 4.0, 5.0], "heading": [1.0, 0.0, 0.0], "up": [0.0, 1.0, 0.0],
		"activity": "return", "moving": false, "returning": true, "cargo": 0, "crop": 2,
	}
	var insect := fixture.merged({"id": 1, "position": [21.0, 4.0, 5.0], "cargo": 2, "crop": 0}, true)
	var earth := fixture.merged({"id": 2, "position": [22.0, 4.0, 5.0], "cargo": 3, "crop": 0}, true)
	var behind_cut := fixture.merged({"id": 3, "position": [20.0, 4.0, 8.0]}, true)
	nest._scene.present(view.merged({"workers": [fixture, insect, earth, behind_cut]}, true))
	nest._scene.animate(0.0, false)
	var overlay: Node2D = nest._scene._annotations
	_expect(overlay._marks.is_empty() and not nest._food_badges.button_pressed, "Food badges are off in the default view")

	nest._food_badges.button_pressed = true
	nest._scene.animate(0.0, false)
	var badges: Array = overlay._marks.map(func(mark: Dictionary) -> int: return mark.badge)
	_expect(badges == [0, 2], "Only visible workers returning with food receive badges")
	_expect(nest._scene._ants._cargo[3].visible_instance_count == 1, "The earth load remains visible on the ant")

	nest._analysis.item_selected.emit(2)
	nest._scene.animate(0.0, false)
	_expect(nest._activity_legend.visible and overlay._marks.size() == 3, "Activity colours mark each visible worker")
	nest._food_badges.button_pressed = false
	nest._analysis.item_selected.emit(3)
	nest._scene.animate(0.0, false)
	_expect(nest._crop_legend.visible and not nest._activity_legend.visible
		and overlay._marks.size() == 1 and overlay._marks[0].crop == 2,
		"The crop view marks the actual liquid load even with badges turned off")

	nest._trails.button_pressed = false
	nest._analysis.item_selected.emit(1)
	var material: ShaderMaterial = nest._scene._trail.material_override
	_expect(not nest._scene._trail.visible and is_equal_approx(material.get_shader_parameter("opacity"), 0.88),
		"Trail analysis heightens contrast independently of the trail visibility switch")
	nest._analysis.item_selected.emit(0)
	nest._scene.animate(0.0, false)
	_expect(overlay._marks.is_empty() and not nest._crop_legend.visible and nest._session.read_view() == view,
		"Returning to the natural view clears analysis while preserving colony state")


func _check_excavation_observation(nest: Control) -> void:
	var previous: Dictionary = nest._session.read_view()
	nest._open_demo()
	var view: Dictionary = nest._session.read_view()
	var observed := false
	for job: Dictionary in view.earthworks.jobs:
		if not nest._scene._ants._current.has(job.worker):
			continue
		var pose: Dictionary = nest._scene._ants._current[job.worker]
		if pose.activity == "inspect" and pose.activity == job.phase and pose.soil_load == job.load:
			observed = true
			break
	_expect(observed, "The excavation demo renders a real worker inspecting a face")
	_expect(nest._earth_details.visible and "Aktivierung" in nest._earth_details.text
		and "Abgetragen" in nest._earth_details.text, "The diagnostics show activation and recent material flow")
	for decision: Dictionary in view.earthworks.decisions:
		_expect(decision.face is Array and decision.memory is Array, "Excavation diagnostics pass engine-neutral coordinates")
	var camera = nest._scene._camera
	nest._scene.animate(0.0, false)
	var points: Dictionary = nest._scene._ants._pick_points
	if points.has(nest._demo_worker):
		var screen: Vector2 = camera.unproject_position(points[nest._demo_worker])
		var press := InputEventScreenTouch.new()
		press.pressed = true
		press.position = screen
		nest._scene._gui_input(press)
		press.pressed = false
		nest._scene._gui_input(press)
		_expect(nest._selected_worker == nest._demo_worker and nest._inspector.visible, "A tap opens the selected worker's observation")
		var drag := InputEventScreenDrag.new()
		drag.position = screen + Vector2(32, 0)
		drag.relative = Vector2(32, 0)
		press.pressed = true
		nest._scene._gui_input(press)
		nest._scene._gui_input(drag)
		press.pressed = false
		press.position = drag.position
		nest._scene._gui_input(press)
		_expect(nest._selected_worker == nest._demo_worker, "Dragging does not replace the worker selection")
	else:
		_expect(false, "The demo worker is included in the rendered pick projection")
	nest._single_tick()
	_expect(nest._paused and nest._session.read_view().tick == view.tick + 1,
		"The single-tick control advances exactly one tick and pauses")
	nest._open_demo()
	_expect(nest._session.read_view() == previous, "Leaving the demo recovers the original running colony")


func _check_colony_settings(nest: Control) -> void:
	_expect(nest._goal_progress.value == 0 and nest._goal_progress.max_value == Terrain.FINE_SHAFT.size(),
		"The excavation goal uses the starting layout")
	var starting_behavior: String = nest._behavior_detail.text
	var starting_body: String = nest._body_detail.text
	nest._behavior.item_selected.emit(2)
	nest._body.item_selected.emit(1)
	var view: Dictionary = nest._session.read_view()
	_expect(view.behavior == 2 and view.morphology == 1, "The sidebar controls update the simulation while paused")
	_expect(nest._behavior_detail.text != starting_behavior and nest._body_detail.text != starting_body,
		"The descriptions update immediately when the player changes a setting")
	nest._behavior.item_selected.emit(0)
	nest._body.item_selected.emit(0)


func _check_colony_metrics(nest: Control) -> void:
	var view: Dictionary = nest._session.read_view()
	var row: Control = nest._workers_metric.get_parent()
	var captions := ["Arbeiterinnen", "Zuckervorrat", "Brut", "Eiweißvorrat", "Futterweitergaben", "Geschlüpft"]
	var values := [view.workers.size(), view.nursery.sugar, view.nursery.stages.size(), view.nursery.protein, view.shared, view.nursery.grown]
	var scene_rect: Rect2 = nest._scene.get_global_rect()
	var visible: Array[Control] = []
	for child: Control in row.get_children():
		if child.is_visible_in_tree():
			visible.append(child)
	_expect(visible.size() == captions.size() and row.get_global_rect().end.y <= scene_rect.position.y
		and row.get_global_rect().end.x <= scene_rect.end.x, "All six tiles fit in the row above the 3D cut")
	for index: int in mini(visible.size(), captions.size()):
		var tile: PanelContainer = visible[index]
		_expect(tile.caption.text == captions[index] and tile.value.text == str(values[index]),
			"The %s tile matches the current colony state" % captions[index])


func _check_map_legend(nest: Control) -> void:
	var legend := nest.find_child("MapLegend", true, false) as HBoxContainer
	_expect(legend != null and legend.is_visible_in_tree(), "The 3D view shows its map legend")
	if legend == null:
		return
	var scene_rect: Rect2 = nest._scene.get_global_rect()
	var legend_rect := legend.get_global_rect()
	_expect(legend_rect.position.y >= scene_rect.end.y and legend_rect.position.x < scene_rect.get_center().x
		and legend_rect.end.x <= scene_rect.end.x, "The legend sits below the left side of the interactive map")
	var entries: Array[String] = []
	for item: Control in legend.get_children():
		var swatch := item.get_child(0) as ColorRect
		var label := item.get_child(1) as Label
		entries.append(label.text)
		_expect(swatch.color == label.get_theme_color("font_color"), "Each legend entry uses its swatch colour")
	_expect(entries == ["Nektar", "Honigtau", "Insekt", "Pheromonspur"], "The legend shows the four entries in map order")
	var trail_entry := legend.get_child(3) as Control
	var trail_label := trail_entry.get_child(1) as Label
	_expect(nest._trails.get_parent() == trail_entry and nest._trails.is_visible_in_tree()
		and nest._trails.get_global_rect().position.x >= trail_label.get_global_rect().end.x,
		"The trail switch sits directly after its legend label")
	var sidebar_scroll: Control = nest._panel.get_parent()
	_expect(nest._food_badges.get_global_rect().end.x <= scene_rect.end.x
		and sidebar_scroll.get_global_rect().end.x <= nest.get_global_rect().end.x,
		"The overlay controls fit underneath the map while the sidebar fits the window")


func _check_trail_cut(nest: Control) -> void:
	nest._scene.present_trails([
		[8, 6, 7, 0.10], [9, 6, 7, 0.30],
		[9, 6, 8, 0.40], [10, 6, 7, 0.01],
	])
	var mesh: ArrayMesh = nest._scene._trail.mesh
	_expect(mesh != null, "A scent cell lying exactly in the cut is visible")
	if mesh != null:
		var arrays := mesh.surface_get_arrays(0)
		var vertices: PackedVector3Array = arrays[Mesh.ARRAY_VERTEX]
		var colours: PackedColorArray = arrays[Mesh.ARRAY_COLOR]
		_expect(vertices.size() == 48 and mesh.get_aabb().position.z == 7.0,
			"Only the two visible cells contribute to the overlay")
		var shared_edge_count := 0
		for index: int in vertices.size():
			if vertices[index].is_equal_approx(Vector3(8.5, 6, 7)) and colours[index].a > 0.0:
				shared_edge_count += 1
		_expect(shared_edge_count == 4, "Both visible tiles carry scent at their shared edge")
		_expect(colours[0].a < colours[24].a, "Stronger simulated scent increases overlay opacity")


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
