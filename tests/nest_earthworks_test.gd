extends SceneTree

const World = preload("res://src/domain/nest_3d/nest_world.gd")
const Earthworks = preload("res://src/domain/nest_3d/earthworks.gd")
const Terrain = preload("res://src/domain/nest_3d/volume_terrain.gd")
const Ant = preload("res://src/domain/colony/ant.gd")
const Worker = preload("res://src/domain/nest_3d/nest_worker.gd")
const Design = preload("res://src/domain/colony/body_design.gd")
const Soil = preload("res://src/domain/nest_3d/soil.gd")
const SaveFile = preload("res://src/adapters/outbound/colony_save_file.gd")

const PHASES := ["inspect", "brace", "cut", "load", "haul", "unload"]
const MAX_TICKS := 12000

var _errors := 0
var _saved := false


func _initialize() -> void:
	_check_local_regulation()
	_check_depth_limit()
	_check_soil_contention()
	for seed: int in [17, 42, 73]:
		_check_excavation(seed)
	_check_branching()
	_expect(_saved, "A loaded worker was saved and restored")
	if _errors == 0:
		print("Decentralized earthworks and persistence passed.")
	quit(0 if _errors == 0 else 1)


func _check_excavation(seed: int) -> void:
	var world: World = World.founding(Earthworks.new(2.0, 1), seed)
	var observed := {}
	var workers := {}
	var opened := false
	for tick: int in MAX_TICKS:
		world.step()
		var earth: Dictionary = world.read_view().earthworks
		var removed: int = earth.removed
		var loose: int = earth.loose
		var carried: int = earth.carried
		var deposited: int = earth.deposited
		if removed < 0 or loose < 0 or carried < 0 or deposited < 0 or removed != loose + carried + deposited:
			_expect(false, "Seed %d tick %d: excavated material is conserved" % [seed, tick + 1])
			return
		if not world._founding.reopened and removed != 0:
			_expect(false, "Seed %d: workers expand only once they can evacuate through the reopened entrance" % seed)
			return
		opened = opened or int(earth.opened) > 0
		var active := {}
		for job: Dictionary in earth.jobs:
			var worker: int = job.worker
			var phase: String = job.phase
			if phase in ["inspect", "brace", "cut"]:
				var face: Vector3i = job.face
				_expect(face.z in [5, 6, 7], "New excavation stays within the founding corridor")
			_expect(not active.has(worker), "A worker has at most one excavation job")
			active[worker] = true
			_expect(phase in PHASES, "Excavation phase is recognized: " + phase)
			observed[phase] = true
			if not workers.has(worker):
				workers[worker] = {}
			workers[worker][phase] = true
		if not _saved and carried > 0:
			_check_save(world)
		if opened and observed.size() == PHASES.size() and (_saved or seed != 17):
			break
	_expect(opened, "Seed %d: workers open a complete soil voxel" % seed)
	for phase: String in PHASES:
		_expect(observed.has(phase), "Seed %d: natural excavation reaches %s" % [seed, phase])
	print("Seed %d · ticks %d · opened %d · workers %d · phases %s"
		% [seed, world._tick, int(world.read_view().earthworks.opened), workers.size(), str(observed.keys())])


func _check_branching() -> void:
	var world: World = World.founding(Earthworks.new(1000.0, 1), 42)
	for tick: int in 9000:
		world.step()
	var den := world._founding.den()
	var terrain := world._terrain
	var parallel_columns := 0
	for distance: int in range(2, 4):
		var middle := den + Vector3i.RIGHT * distance
		if terrain.is_earth(middle) and terrain.is_air(middle + Vector3i.FORWARD) and terrain.is_air(middle + Vector3i.BACK):
			parallel_columns += 1
	_expect(parallel_columns == 2, "The founding chamber grows two separate gallery arms")
	_expect(world.read_construction().opened >= 12, "The normal colony grows beyond its founding chamber")
	var restored := World.restore(Earthworks.new(1000.0, 1), world.capture())
	_expect(restored != null and restored.capture() == world.capture(), "A branched tunnel network survives restoration")


func _check_save(world: World) -> void:
	_saved = true
	var file_path := "user://earthworks-test-%d.json" % OS.get_process_id()
	var save := SaveFile.new(file_path)
	_expect(save.write(world.capture_snapshot()) == OK, "Can save while a worker carries soil")
	var result := save.read()
	var restored := World.restore_snapshot(Earthworks.new(2.0, 1), result.snapshot) if result.error == OK else null
	_expect(restored != null and restored.capture() == world.capture(), "Earthworks survive a portable save round trip")
	if restored != null:
		var reference := World.restore(Earthworks.new(2.0, 1), world.capture())
		for step: int in 50:
			restored.step()
			reference.step()
		_expect(restored.capture() == reference.capture(), "Restored excavation continues deterministically")
	DirAccess.remove_absolute(file_path)


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_errors += 1
		push_error(message)


func _check_local_regulation() -> void:
	var crowded := _test_terrain()
	var roomy := _test_terrain()
	var stand := Vector3i(19, 16, 6)
	var neighbors: Array[Vector3i] = [
		stand + Vector3i.FORWARD, stand + Vector3i.BACK, stand + Vector3i.RIGHT,
		stand + Vector3i.FORWARD + Vector3i.RIGHT, stand + Vector3i.BACK + Vector3i.RIGHT,
	]
	for index: int in neighbors.size():
		var opening_from := stand if index < 3 else neighbors[2]
		_expect(roomy.excavate(opening_from, neighbors[index]), "Roomy fixture has more local clearance")
	var workers := _test_workers(stand, 4)
	var narrow_jobs := Earthworks.new(2.0, 1)
	var roomy_jobs := Earthworks.new(2.0, 1)
	var occupants := {stand: workers}
	var narrow_contact := narrow_jobs.contact(stand, crowded, occupants)
	var roomy_contact := roomy_jobs.contact(stand, roomy, occupants)
	_expect(narrow_contact.occupants == roomy_contact.occupants and narrow_contact.free_cells < roomy_contact.free_cells,
		"Both fixtures have the same local contacts")
	_expect(narrow_contact.pressure() > roomy_contact.pressure(), "Extra space reduces the local stimulus")
	_expect(not roomy_jobs.try_start(workers[0], roomy, occupants, stand, 0), "A roomy chamber does not trigger new work")
	_expect(narrow_jobs.try_start(workers[0], crowded, occupants, stand, 0), "The same worker responds to crowding")


func _check_depth_limit() -> void:
	var den := Vector3i(19, 16, 6)
	for direction: Vector3i in [Vector3i.FORWARD, Vector3i.BACK]:
		var terrain := _test_terrain()
		var stand := den + direction
		var outside := stand + direction
		_expect(terrain.excavate(den, stand), "The edge of the corridor is accessible")
		_expect(terrain.excavate(stand, stand + Vector3i.LEFT), "Fixture opens the western face")
		_expect(terrain.can_excavate(stand, outside), "The depth restriction is a worker rule, not a terrain boundary")
		var workers := _test_workers(stand, 12)
		workers[0] = _test_worker(0, stand, Design.Mode.CARRIER)
		workers[9] = _test_worker(9, stand, Design.Mode.CARRIER)
		_expect(workers[9].can_cut_soil(Soil.at(outside).resistance()), "The excluded face would be workable")
		var earth := Earthworks.new(2.0, 1)
		_expect(earth.try_start(workers[0], terrain, {stand: workers}, den, 0), "Workers can still dig sideways at either depth limit")
		var jobs: Array = earth.read_view().jobs
		_expect(jobs.size() == 1 and jobs[0].face == stand + Vector3i.RIGHT, "Only the eastern face remains eligible")
		_expect(terrain.excavate(stand, stand + Vector3i.RIGHT), "Fixture leaves only the face beyond the depth limit")
		earth = Earthworks.new(2.0, 1)
		_expect(not earth.try_start(workers[9], terrain, {stand: workers}, den, 0), "Workers do not dig further into depth even under pressure")


func _check_soil_contention() -> void:
	var terrain := _test_terrain()
	var stand := Vector3i(19, 16, 6)
	var target := stand + Vector3i.RIGHT
	_expect(not terrain.excavate(stand, target + Vector3i.RIGHT), "An unreachable face cannot be removed")
	var workers := _test_workers(stand, 6)
	var earth := Earthworks.new(2.0, 1)
	var occupants := {stand: workers}
	var light := _test_worker(0, stand, Design.Mode.LIGHT, 810)
	workers[0] = light
	var carrier := _test_worker(99, stand, Design.Mode.CARRIER)
	_expect(carrier.earth_capacity() > light.earth_capacity(), "The larger morphology supports a heavier load")
	_expect(light.earth_cut_duration(Soil.at(Vector3i(20, 16, 5)).resistance()) > light.earth_cut_duration(4), "Harder substrate requires more work")
	# Leave only one contact face so both workers independently select it.
	_expect(terrain.excavate(stand, stand + Vector3i.FORWARD), "Fixture leaves eastern working face")
	_expect(terrain.excavate(stand, stand + Vector3i.BACK), "Fixture opens opposite wall")
	for worker: Worker in workers:
		worker._wait = 0
	_expect(earth.try_start(workers[0], terrain, occupants, stand, 0), "First worker commits")
	_expect(earth.try_start(workers[1], terrain, occupants, stand, 0), "Second worker commits at the same face")
	var loaded := false
	for tick: int in 50:
		earth.begin_tick()
		for worker: Worker in workers:
			earth.tick_worker(worker, terrain)
		earth.finish_tick()
		var totals := earth.read_view()
		_expect(totals.removed == totals.loose + totals.carried + totals.deposited, "Concurrent work conserves material")
		if totals.carried > 0:
			var holder: Worker
			for worker: Worker in workers:
				if worker.carries_earth():
					_expect(holder == null, "One worker owns the portion")
					holder = worker
			var job: Earthworks.Job = earth._jobs[holder.ant.id]
			_expect(holder._soil_load == job.portion and job.portion.mass == totals.carried,
				"Movement and the material balance refer to the same carried portion")
			_expect(totals.opened == 0 and terrain.is_earth(target), "A single portion does not open a passage")
			earth.begin_tick()
			for worker: Worker in workers:
				if worker != holder:
					earth.tick_worker(worker, terrain)
			earth.finish_tick()
			var dropped := earth.read_view()
			_expect(dropped.carried == 0 and dropped.removed == dropped.loose, "Removing the carrier leaves its material recoverable")
			holder.stop_earthwork()
			_expect(earth.try_start(workers[2], terrain, occupants, stand, 0), "Another worker can recover the abandoned load")
			_expect(earth.read_view().carried == dropped.loose, "Recovery transfers the same mass")
			earth.cancel(workers[2])
			_expect(earth.read_view().loose == dropped.loose, "A cancelled haul returns the portion to the world")
			loaded = true
			break
	_expect(loaded, "One worker loaded the exposed portion")


func _test_workers(stand: Vector3i, count: int) -> Array[Worker]:
	var workers: Array[Worker] = []
	for id: int in count:
		workers.append(_test_worker(id, stand))
	return workers


func _test_worker(id: int, stand: Vector3i, design: int = Design.Mode.LIGHT, raised_size: int = 0) -> Worker:
	return Worker.new(id, Ant.adult_worker(id, Design.new(design), raised_size), stand, 0.5)


func _test_terrain() -> Terrain:
	var terrain := Terrain.new(Terrain.FOUNDING_LAYOUT)
	var cell := Vector3i(17, 20, 6)
	for index: int in 4:
		terrain.excavate(cell, cell + Vector3i.DOWN)
		cell += Vector3i.DOWN
	for index: int in 2:
		terrain.excavate(cell, cell + Vector3i.RIGHT)
		cell += Vector3i.RIGHT
	return terrain
