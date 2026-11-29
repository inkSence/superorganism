extends SceneTree

const World = preload("res://src/domain/simulation/nest_world.gd")
const Earthworks = preload("res://src/domain/nest/earthworks.gd")
const Terrain = preload("res://src/domain/nest/volume_terrain.gd")
const Ant = preload("res://src/domain/colony/ant.gd")
const Worker = preload("res://src/domain/nest/nest_worker.gd")
const Design = preload("res://src/domain/colony/body_design.gd")
const Soil = preload("res://src/domain/nest/soil.gd")

const PHASES := ["inspect", "brace", "cut", "load", "haul", "unload"]
const MAX_TICKS := 12000

var _errors := 0


func _initialize() -> void:
	_check_contact_history()
	_check_local_regulation()
	_check_reinforcement()
	_check_equal_faces()
	_check_depth_limit()
	_check_soil_contention()
	for seed: int in [17, 42, 73]:
		_check_excavation(seed)
	_check_branching_and_ablations()
	if _errors == 0:
		print("Decentralized earthworks tests passed.")
	quit(0 if _errors == 0 else 1)


func _check_excavation(seed: int) -> void:
	var world: World = World.founding(Earthworks.new(2.0, 1), seed)
	var observed := {}
	var workers := {}
	var opened := false
	for tick: int in MAX_TICKS:
		world.step()
		var earth := world.read_construction()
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
		if opened and observed.size() == PHASES.size():
			break
	_expect(opened, "Seed %d: workers open a complete soil voxel" % seed)
	for phase: String in PHASES:
		_expect(observed.has(phase), "Seed %d: natural excavation reaches %s" % [seed, phase])
	print("Seed %d · ticks %d · opened %d · workers %d · phases %s"
		% [seed, world._tick, int(world.read_view().earthworks.opened), workers.size(), str(observed.keys())])


func _check_branching_and_ablations() -> void:
	var branches := 0
	var reduced_activity := 0
	var distinct_shapes := {}
	var changes := {}
	for seed: int in [17, 42, 73]:
		var experiment := _run_experiment(seed, 36, 3, 3)
		print("Seed %d · soil by tick 4500/6750/9000: %s · cells %d · lateral reach %d · separated columns %d"
			% [seed, str(experiment.mass), experiment.opened, experiment.reach, experiment.arms])
		_expect(experiment.opened >= 8 and experiment.reach >= 3, "Local excavation expands beyond the original chamber")
		branches += int(experiment.arms >= 2)
		reduced_activity += int(experiment.mass[2] - experiment.mass[1] < experiment.mass[1] - experiment.mass[0])
		distinct_shapes[experiment.shape] = true
		for variant: Array in [[0, 3, 3], [36, 0, 3], [36, 3, 0]]:
			var control := _run_experiment(seed, variant[0], variant[1], variant[2])
			print("  %s · soil %s · cells %d · reach %d · separated columns %d"
				% [str(variant), str(control.mass), control.opened, control.reach, control.arms])
			if control.shape != experiment.shape or control.mass != experiment.mass:
				changes[str(variant)] = true
	_expect(branches >= 2, "Excavation creates two gallery arms separated by intact earth across multiple seeds")
	_expect(reduced_activity >= 2, "The excavation rate declines in the later window in most natural runs")
	_expect(distinct_shapes.size() > 1, "Seeded trajectories produce different terrain")
	_expect(changes.size() == 3, "Contact, social and fidelity ablations each affect the excavation trace")


func _run_experiment(seed: int, sensitivity: int, social: int, fidelity: int) -> Dictionary:
	var world: World = World.founding(Earthworks.new(1000.0, 1, sensitivity, social, fidelity), seed)
	var mass := []
	for tick: int in 9000:
		world.step()
		if tick + 1 in [4500, 6750, 9000]:
			mass.append(world.read_construction().removed)
	var den := world._depot
	var opened := world._earthworks.opened_cells()
	opened.sort()
	var reach := 0
	var arms := 0
	for point: Vector3i in opened:
		reach = maxi(reach, absi(point.x - den.x))
	for distance: int in range(-reach, reach + 1):
		var center := den + Vector3i.RIGHT * distance
		if world._terrain.is_earth(center) and center + Vector3i.FORWARD in opened and center + Vector3i.BACK in opened:
			arms += 1
	if seed == 42 and sensitivity == 36 and social == 3 and fidelity == 3:
		var restored := World.restore(Earthworks.new(1000.0, 1), world.capture())
		_expect(restored != null and restored.capture() == world.capture(), "A grown network and individual memory survive restoration")
	return {"mass": mass, "opened": opened.size(), "shape": str(opened), "reach": reach, "arms": arms}


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_errors += 1
		push_error(message)


func _check_contact_history() -> void:
	var stand := Vector3i(19, 16, 6)
	var ant := _test_worker(0, stand)
	ant.notice_contact(true, 36)
	var initial: int = ant.excavation_observation().activation
	for tick: int in 8:
		ant.tick()
		ant.notice_contact(true, 36)
	_expect(initial == 36 and ant.excavation_observation().activation < initial, "A continuous contact is a single event")
	ant.notice_contact(false, 36)
	ant.notice_contact(true, 36)
	_expect(ant.excavation_observation().activation > initial, "A new contact raises activation")
	for tick: int in 110:
		ant.tick()
	_expect(ant.excavation_observation().activation == 0, "Activation decays without new encounters")
	ant.remember_earthwork(stand + Vector3i.RIGHT)
	_expect(ant.excavation_memory(stand, stand + Vector3i.RIGHT, 3) == 0, "Loading alone does not reinforce a site")
	ant.reinforce_earthwork()
	_expect(ant.excavation_memory(stand, stand + Vector3i.RIGHT, 3) == 3, "Successful deliveries reinforce the remembered front")
	_expect(ant.excavation_memory(stand, stand + Vector3i.LEFT, 3) == 0, "Different faces do not inherit the same memory")
	_expect(ant.excavation_memory(stand, stand + Vector3i.RIGHT, 0) == 0, "Site fidelity can be disabled")
	ant._energy = 0.4
	var tired_drive := ant.excavation_drive(4, 2, 0)
	ant._energy = 1.0
	_expect(ant.excavation_drive(4, 2, 0) > tired_drive, "Low energy competes with excavation")
	ant.seeks_protein = true
	_expect(ant.earth_response_threshold() > 1, "An individual seeking protein has a higher excavation threshold")
	var before := ant.excavation_drive(4, 2, 0)
	_expect(ant.pay_earth_cost(ant.earth_cut_capacity(4), 4) and ant.excavation_drive(4, 2, 0) < before,
		"Cutting consumes energy and temporarily reduces excavation drive")


func _check_reinforcement() -> void:
	var terrain := _test_terrain()
	var stand := Vector3i(19, 16, 6)
	var active_stand := stand + Vector3i.LEFT
	var workers := _test_workers(stand, 4)
	var cutter := _test_worker(10, active_stand, Design.Mode.CARRIER)
	var occupants := {stand: workers, active_stand: [cutter]}
	var assisted := Earthworks.new(2.0, 1)
	var control := Earthworks.new(2.0, 1, 36, 0, 3)
	for earth: Earthworks in [assisted, control]:
		var job := Earthworks.Job.new()
		job.stand = active_stand
		job.face = active_stand + Vector3i.FORWARD
		job.next(Earthworks.Phase.CUT, 2)
		earth._jobs[cutter.ant.id] = job
	var supported := assisted._choose_face(workers[0], stand, terrain, occupants, stand, 0)
	var unassisted := control._choose_face(workers[0], stand, terrain, occupants, stand, 0)
	_expect(supported.face != Terrain.NO_CELL and supported.drive > unassisted.drive,
		"Visible neighboring excavation increases individual drive at an unclaimed face")


func _check_equal_faces() -> void:
	var terrain := Terrain.new(Terrain.FOUNDING_LAYOUT)
	var stand := Vector3i(6, 20, 6)
	for step: int in 4:
		_expect(terrain.excavate(stand, stand + Vector3i.DOWN), "Symmetric shaft fixture is reachable")
		stand += Vector3i.DOWN
	var workers := _test_workers(stand, 4)
	var earth := Earthworks.new(2.0, 1)
	var faces := {}
	for direction: Vector3i in Earthworks.HORIZONTAL:
		_expect(Soil.at(stand + direction).resistance() == 4, "The four faces have equal substrate")
	for sample: int in range(1, 17):
		var decision := earth._choose_face(workers[0], stand, terrain, {stand: workers}, stand, sample * 13)
		faces[decision.face] = true
	_expect(faces.size() > 1 and not faces.has(Terrain.NO_CELL), "Equal fresh walls need not always break the same way")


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
	_expect(not narrow_jobs.try_start(workers[0], crowded, {stand: [workers[0]]}, stand, 0),
		"A solitary idle worker does not cause compulsory growth")
	narrow_jobs.begin_tick()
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
	_expect(not earth.try_start(workers[1], terrain, occupants, stand, 0), "A second worker cannot claim a filled workplace")
	_expect(earth._restraints.get("busy") == 1, "A busy workplace is observable")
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
