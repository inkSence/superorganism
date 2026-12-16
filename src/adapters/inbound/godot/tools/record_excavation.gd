extends SceneTree

const Session := preload("res://src/application/simulation/simulation_session.gd")
const Clock := preload("res://src/application/simulation/simulation_clock.gd")
const TerrainMesh := preload("res://src/adapters/inbound/godot/nest_3d/terrain_mesh.gd")
const Settings := preload("res://src/application/config/formicarium_settings.gd")
const PHASES := ["inspect", "brace", "cut", "load", "haul", "unload"]


func _initialize() -> void:
	var args := OS.get_cmdline_user_args()
	if args.size() != 1:
		printerr("Supply the recording output path after --.")
		quit(1)
		return
	var session := Session.new(null)
	var start := session.start_earthworks_demo(Settings.DEMO_SEED)
	if not start.found:
		printerr("No side-on excavation found.")
		quit(1)
		return
	var first := session.read_view()
	var focus: Array = []
	for job: Dictionary in first.earthworks.jobs:
		if job.worker == start.ant_id:
			focus = job.position
	if focus.is_empty():
		printerr("No excavation job for the selected worker.")
		quit(1)
		return
	var revision := -1
	var previous_cut := -1
	var frames := []
	var phase_index := 0
	var builder := TerrainMesh.new()
	var focus_point := _point(focus)
	var initial_geometry := session.read_geometry(-1)
	var cell_size: float = initial_geometry.cell_size
	for index: int in 1200:
		var view := session.read_view()
		var observer: Dictionary = session.read_ant_observation(start.ant_id).current
		if phase_index < PHASES.size() and observer.get("activity") == PHASES[phase_index]:
			phase_index += 1
		var cut := previous_cut
		for worker: Dictionary in view.workers:
			if worker.id == start.ant_id:
				cut = roundi(worker.position[2])
				break
		var geometry := session.read_geometry(revision if cut == previous_cut else -1)
		previous_cut = cut
		var blocks := []
		for block: Dictionary in geometry.blocks:
			block.origin = Vector3i(block.origin[0], block.origin[1], block.origin[2])
			block.extent = Vector3i(block.extent[0], block.extent[1], block.extent[2])
			if block.origin.z > cut:
				continue
			var surfaces := [
				_mesh_data(builder.build(block, -1, 0.0, cell_size), cut, cell_size),
				_mesh_data(builder.build(block, cut, 0.49, cell_size)),
			]
			blocks.append({"key": str(block.block), "surfaces": surfaces})
		revision = geometry.revision
		for worker: Dictionary in view.workers:
			for field: String in ["position", "heading", "up"]:
				worker[field] = _point(worker[field])
		for pile: Dictionary in view.earthworks.piles:
			pile.cell = _point(pile.cell)
		frames.append({"cut": cut, "tick": view.tick, "revision": revision, "blocks": blocks,
			"workers": view.workers, "piles": view.earthworks.piles, "activity": observer.get("activity", ""),
			"removed": view.earthworks.removed, "deposited": view.earthworks.deposited})
		if phase_index == PHASES.size() and view.earthworks.deposited > first.earthworks.deposited \
				and observer.get("soil_load", 0) == 0:
			break
		session.step()
	if phase_index != PHASES.size() or frames.back().deposited <= first.earthworks.deposited:
		printerr("Incomplete excavation recording.")
		quit(1)
		return
	var output := FileAccess.open(args[0], FileAccess.WRITE)
	if output == null:
		printerr(error_string(FileAccess.get_open_error()))
		quit(1)
		return
	output.store_string(JSON.stringify({"format": "superorganism-excavation-v2", "seed": Settings.DEMO_SEED,
		"tick_rate": roundi(1.0 / Clock.TICK_SECONDS), "worker": start.ant_id, "focus": focus_point, "height": Settings.DEMO_FOCUS_HEIGHT,
		"cell_size": cell_size, "ground": initial_geometry.size[1], "frames": frames}))
	output.close()
	print("Recorded %d ticks for worker %d." % [frames.size(), start.ant_id])
	quit()


func _mesh_data(mesh: ArrayMesh, cut: int = -1, cell_size: float = 1.0) -> Dictionary:
	var vertices := []
	var shading := []
	var triangles := []
	if mesh.get_surface_count() == 0:
		return {"shading": shading, "vertices": vertices, "triangles": triangles}
	var arrays := mesh.surface_get_arrays(0)
	var colours: PackedColorArray = arrays[Mesh.ARRAY_COLOR]
	var points: PackedVector3Array = arrays[Mesh.ARRAY_VERTEX]
	var indices: PackedInt32Array = arrays[Mesh.ARRAY_INDEX]
	var cut_z := (cut + 0.99) * cell_size - 0.5
	var translated := {}
	for start: int in range(0, indices.size(), 3):
		if cut >= 0 and (points[indices[start]].z > cut_z or points[indices[start + 1]].z > cut_z
				or points[indices[start + 2]].z > cut_z):
			continue
		for offset: int in 3:
			var id := indices[start + offset]
			if not translated.has(id):
				var point := points[id]
				translated[id] = vertices.size()
				var colour := colours[id]
				shading.append({"x": colour.r, "y": colour.g, "z": colour.b})
				vertices.append({"x": point.x, "y": point.y, "z": -point.z})
			triangles.append(translated[id])
	return {"shading": shading, "vertices": vertices, "triangles": triangles}


func _point(values: Array) -> Dictionary:
	return {"x": values[0], "y": values[1], "z": values[2]}
