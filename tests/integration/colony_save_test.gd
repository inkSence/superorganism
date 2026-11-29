extends SceneTree

const Terrain = preload("res://src/domain/nest/volume_terrain.gd")
const World = preload("res://src/domain/simulation/nest_world.gd")
const Earthworks = preload("res://src/domain/nest/earthworks.gd")
const SaveFile = preload("res://src/adapters/outbound/save_file/colony_save_file.gd")
const Session = preload("res://src/application/simulation/simulation_session.gd")

var _failed := 0


func _initialize() -> void:
	_check_persistence()
	_check_founding_save()
	_check_legacy_identity()
	_check_earthworks_save()
	if _failed == 0:
		print("File adapter and deterministic save tests passed.")
	quit(0 if _failed == 0 else 1)


func _check_persistence() -> void:
	var file_path := "user://nest-3d-test-%d.json" % OS.get_process_id()
	var save_file := SaveFile.new(file_path)
	var session := Session.new(save_file)
	_expect(session.load_saved() == SaveFile.Status.NOT_FOUND, "Missing slot returns an error")
	_expect(session.save() == SaveFile.Status.SUCCESS, "The 3D save adapter writes an initial colony")
	session.set_marked(true)
	for tick: int in 350:
		session.step()
	var state := session._world.capture()
	_expect(state.opened.size() == Terrain.FINE_SHAFT.size(), "The save fixture contains all four excavations")
	_expect(session.save() == SaveFile.Status.SUCCESS, "A second save replaces the slot")
	var document: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(file_path))
	_expect(document.version == SaveFile.FORMAT_VERSION and document.colony.layout == Terrain.FINE_LAYOUT,
		"File format and map layout are separate")
	_expect(document.colony.random == str(state.random) and document.colony.workers[0].cell is Array
		and not document.colony.trails.is_empty(), "Portable JSON preserves coordinates, exact RNG state and trail samples")
	var oversized := session._world.capture_snapshot()
	oversized.workers[0].activity = "x".repeat(SaveFile.MAX_FILE_BYTES)
	_expect(save_file.write(oversized) == SaveFile.Status.INVALID, "Oversize is rejected before replacement")
	var loaded := Session.new(SaveFile.new(file_path))
	_expect(loaded.load_saved() == SaveFile.Status.SUCCESS and state == loaded._world.capture(), "Save/load preserves the terrain, memory and state")
	for tick: int in 150:
		session.step()
		loaded.step()
		if (tick + 1) % 50 == 0:
			_expect(session._world.capture() == loaded._world.capture(), "The same state resumes deterministically")
	var legacy := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.DEEP_LAYOUT)
	legacy.set_marked(true)
	for tick: int in 120:
		legacy.step()
	var previous_format := document.duplicate(true)
	previous_format.version = 1
	for worker: Dictionary in previous_format.colony.workers:
		for key: String in ["ant_id", "size", "seeks_protein"]:
			worker.erase(key)
	_put_save_text(file_path, JSON.stringify(previous_format, "", true, true))
	_expect(loaded.load_saved() == SaveFile.Status.SUCCESS and loaded._world.capture() == state,
		"The previous JSON format remains readable for existing test nests")
	var old_state := legacy.capture()
	_expect(old_state.schema == 1 and old_state.opened.size() == 2, "The old layout save fixture includes excavated tunnels")
	_expect(save_file.write(legacy.capture_snapshot()) == SaveFile.Status.SUCCESS and loaded.load_saved() == SaveFile.Status.SUCCESS
		and loaded._world.capture() == old_state, "The portable format retains the selected layout and worker paths")
	var gallery_world := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.GALLERIES_LAYOUT)
	for tick: int in 120:
		gallery_world.step()
	var gallery_state := gallery_world.capture()
	var old_gallery := World.restore(Earthworks.new(2.0, 1), gallery_state)
	_expect(old_gallery != null and old_gallery.capture() == gallery_state,
		"Earlier shallow map saves preserve worker routes through the original galleries")
	var chambers := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.CHAMBERS_LAYOUT)
	for tick: int in 120:
		chambers.step()
	var chambers_state := chambers.capture()
	var old_chambers := World.restore(Earthworks.new(2.0, 1), chambers_state)
	_expect(old_chambers != null and old_chambers.capture() == chambers_state
		and old_chambers.read_geometry(-1).surface_exit == Terrain.NO_CELL,
		"Earlier shallow chamber saves keep their original map and food locations")
	var surface_world := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.SURFACE_LAYOUT)
	var old_surface := World.restore(Earthworks.new(2.0, 1), surface_world.capture())
	_expect(old_surface != null and old_surface.capture() == surface_world.capture(),
		"Earlier surface maps still restore with their original excavation state")
	var connected_world := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.CONNECTED_LAYOUT)
	connected_world.set_marked(true)
	for tick: int in 230:
		connected_world.step()
	var connected_state := connected_world.capture()
	var restored_connected := World.restore(Earthworks.new(2.0, 1), connected_state)
	_expect(restored_connected != null and restored_connected.capture() == connected_state
		and restored_connected.read_geometry(-1).cell_size == 1.0,
		"The previous connected layout retains its exact excavation and worker coordinates")
	state.loose = -1
	_expect(World.restore(Earthworks.new(2.0, 1), state) == null, "Impossible soil totals are rejected")
	var prior := loaded._world.capture()
	_put_save_text(file_path, JSON.stringify({"version": SaveFile.FORMAT_VERSION + 1, "colony": {}}))
	_expect(loaded.load_saved() == SaveFile.Status.UNSUPPORTED, "Unknown save format is rejected")
	var invalid := session._world.capture_snapshot()
	invalid.loose = -1
	_expect(save_file.write(invalid) == SaveFile.Status.SUCCESS and loaded.load_saved() == SaveFile.Status.INVALID, "Invalid domain data is rejected")
	_put_save_text(file_path, '{"version":1,"colony":')
	_expect(loaded.load_saved() == SaveFile.Status.INVALID, "Truncated JSON is rejected")
	_reject_save_record(file_path, loaded, document, "random", "9223372036854775808")
	_reject_save_record(file_path, loaded, document, "random", int(document.colony.random))
	_reject_save_record(file_path, loaded, document, "opened", [[0, 1.5, 2]])
	_reject_save_record(file_path, loaded, document, "tick", 1.5)
	_reject_save_record(file_path, loaded, document, "stock", [false, 0, 0])
	_reject_save_record(file_path, loaded, document, "nursery", {})
	var invalid_nursery: Dictionary = document.colony.nursery.duplicate()
	invalid_nursery.queen = "7ff0000000000000"
	_reject_save_record(file_path, loaded, document, "nursery", invalid_nursery)
	var duplicate_trails: Array = document.colony.trails.duplicate()
	duplicate_trails.append(duplicate_trails[0])
	_reject_save_record(file_path, loaded, document, "trails", duplicate_trails)
	_expect(loaded._world.capture() == prior, "Failed loads preserve the running 3D colony")

	for random: int in [-9223372036854775807 - 1, 9223372036854775807]:
		var boundary := session._world.capture_snapshot()
		boundary.random = random
		_expect(save_file.write(boundary) == SaveFile.Status.SUCCESS, "Both signed 64-bit RNG boundaries can be written")
		var result := save_file.read()
		_expect(result.status == SaveFile.Status.SUCCESS and result.snapshot.random == random, "RNG boundaries round-trip exactly")
	DirAccess.remove_absolute(file_path)


func _put_save_text(file_path: String, content: String) -> void:
	var file := FileAccess.open(file_path, FileAccess.WRITE)
	if file == null:
		_expect(false, "The test can write a save fixture")
		return
	file.store_string(content)
	file.close()


func _reject_save_record(file_path: String, session: Session, document: Dictionary, field: String, value: Variant) -> void:
	var invalid := document.duplicate(true)
	invalid.colony[field] = value
	_put_save_text(file_path, JSON.stringify(invalid, "", true, true))
	_expect(session.load_saved() == SaveFile.Status.INVALID, "Invalid save field is rejected: " + field)


func _check_founding_save() -> void:
	var world: World = World.founding(Earthworks.new(2.0, 1), 42)
	var file_path := "user://founding-test-%d.json" % OS.get_process_id()
	var save := SaveFile.new(file_path)
	var checked: Dictionary[String, bool] = {}
	for tick: int in 3500:
		world.step()
		var activity := world._founding.queen.activity
		if activity not in ["dig", "carry", "seal", "feed", "move_brood", "receive"] or checked.has(activity):
			continue
		checked[activity] = true
		_expect(save.write(world.capture_snapshot()) == SaveFile.Status.SUCCESS, "Can save mid-action: " + activity)
		var result := save.read()
		var restored := World.restore_snapshot(Earthworks.new(2.0, 1), result.snapshot) if result.status == SaveFile.Status.SUCCESS else null
		_expect(restored != null and restored.capture() == world.capture(), "Mid-action round trip: " + activity)
		if restored != null:
			var reference := World.restore(Earthworks.new(2.0, 1), world.capture())
			for step: int in 25:
				restored.step()
				reference.step()
			_expect(restored.capture() == reference.capture(), "Deterministic continuation: " + activity)
	_expect(checked.size() == 6, "All action checkpoints were exercised")
	DirAccess.remove_absolute(file_path)


func _check_legacy_identity() -> void:
	var world: World = World.founding(Earthworks.new(2.0, 1), 42)
	while world._tick < 3000 and world._founding.worker_partner < 0:
		world.step()
	var state := world.capture_snapshot()
	var donor_slot := -1
	for worker: World.Snapshot.WorkerState in state.workers:
		if worker.ant_id == state.founding.counters.worker_partner:
			donor_slot = worker.id
	_expect(donor_slot >= 0 and not state.founding.children.is_empty(),
		"The legacy fixture has both a food donor and brood")
	if donor_slot < 0 or state.founding.children.is_empty():
		return
	# A later egg can enter the active population before an older sibling.
	var old_donor := state.workers[donor_slot].ant_id
	var new_donor: int = state.founding.children[0].id
	state.workers[donor_slot].ant_id = new_donor
	state.workers[donor_slot].seeks_protein = true
	state.founding.children[0].id = old_donor
	state.founding.counters.worker_partner = new_donor
	var file_path := "user://founding-legacy-%d.json" % OS.get_process_id()
	var save := SaveFile.new(file_path)
	_expect(save.write(state) == SaveFile.Status.SUCCESS, "Can write the lineage fixture")
	var document: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(file_path))
	document.version = 3
	var record: Dictionary = document.colony.founding
	record.adult_ids = []
	record.adult_sizes = []
	record.protein_foragers = []
	record.counters.worker_partner = donor_slot
	for worker: Dictionary in document.colony.workers:
		record.adult_ids.append(worker.ant_id)
		record.adult_sizes.append(worker.size)
		if worker.seeks_protein:
			record.protein_foragers.append(worker.id)
		for key: String in ["ant_id", "size", "seeks_protein"]:
			worker.erase(key)
	for job: Array in document.colony.earthworks.jobs:
		job[0] = record.adult_ids.find(job[0])
	var file := FileAccess.open(file_path, FileAccess.WRITE)
	file.store_string(JSON.stringify(document))
	file.close()
	var result := save.read()
	var restored: World = World.restore_snapshot(Earthworks.new(2.0, 1), result.snapshot) if result.status == SaveFile.Status.SUCCESS else null
	_expect(restored != null and restored.capture_snapshot().to_record() == state.to_record(),
		"Version 3 maps size, task preference and donor slot to the individual Ant")
	if restored != null:
		state.workers[donor_slot].ant_id = old_donor
		_expect(World.restore_snapshot(Earthworks.new(2.0, 1), state) == null,
			"Restore rejects the same Ant identity in brood and the active population")
	DirAccess.remove_absolute(file_path)


func _check_earthworks_save() -> void:
	var world: World = World.founding(Earthworks.new(2.0, 1), 17)
	while world._tick < 12000 and world.read_construction().carried == 0:
		world.step()
	if world.read_construction().carried == 0:
		_expect(false, "The fixture reaches an active soil haul")
		return
	var file_path := "user://earthworks-test-%d.json" % OS.get_process_id()
	var save := SaveFile.new(file_path)
	var saved_earthworks := world._earthworks.capture()
	_expect(save.write(world.capture_snapshot()) == SaveFile.Status.SUCCESS, "Can save while a worker carries soil")
	var result := save.read()
	var restored := World.restore_snapshot(Earthworks.new(2.0, 1), result.snapshot) if result.status == SaveFile.Status.SUCCESS else null
	_expect(restored != null and restored.capture() == world.capture(), "Earthworks survive a portable save round trip")
	if restored != null:
		for step: int in 120:
			restored.step()
			world.step()
		_expect(restored.capture() == world.capture(), "Restored excavation and contact memory continue deterministically")
	var old_document: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(file_path))
	for worker: Dictionary in old_document.colony.workers:
		worker.erase("dig_state")
		worker.erase("dig_route")
		worker.erase("dig_memory")
	_put_save_text(file_path, JSON.stringify(old_document))
	var old_result := save.read()
	var old_world := World.restore_snapshot(Earthworks.new(2.0, 1), old_result.snapshot) if old_result.status == SaveFile.Status.SUCCESS else null
	_expect(old_world != null and old_world._earthworks.capture() == saved_earthworks,
		"A previous-format worker record retains unfinished work and material")
	DirAccess.remove_absolute(file_path)


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_failed += 1
		push_error(message)
