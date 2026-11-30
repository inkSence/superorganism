extends RefCounted

const Terrain = preload("res://src/domain/nest/volume_terrain.gd")
const Worker = preload("res://src/domain/nest/nest_worker.gd")
const Soil = preload("res://src/domain/nest/soil.gd")
const SoilPortion = preload("res://src/domain/nest/soil_portion.gd")
const ExcavationFace = preload("res://src/domain/nest/excavation_face.gd")
const DiggingStimulus = preload("res://src/domain/nest/digging_stimulus.gd")
const NO_CELL := Terrain.NO_CELL
const CONTACT_OFFSETS: Array[Vector3i] = [Vector3i.ZERO, Vector3i.RIGHT, Vector3i.LEFT, Vector3i.FORWARD, Vector3i.BACK]
const HORIZONTAL: Array[Vector3i] = [Vector3i.RIGHT, Vector3i.LEFT, Vector3i.FORWARD, Vector3i.BACK]
enum Phase { INSPECT, BRACE, CUT, LOAD, HAUL, UNLOAD }
const PHASES := ["inspect", "brace", "cut", "load", "haul", "unload"]

class Job:
	var stand: Vector3i
	var face: Vector3i
	var stamp: Vector3i = Terrain.NO_CELL
	var last_cell: Vector3i
	var phase := Phase.INSPECT
	var left := 0
	var duration := 0
	var portion: SoilPortion
	var load: int:
		get: return portion.mass if portion != null else 0
	var kind := 0
	var pressure := 0

	func next(stage: int, ticks: int) -> void:
		phase = stage
		duration = ticks
		left = duration


# A face keeps its removed and currently loose mass, even after it opens.
var _faces: Dictionary[Vector3i, ExcavationFace] = {}
var _opened: Array[Vector3i] = []
var _piles: Dictionary[Vector4i, int] = {}
# Interrupted loads retain both their cell and material type.
var _drops: Dictionary[Vector4i, int] = {}
var _jobs: Dictionary[int, Job] = {}
var _stands: Dictionary[Vector3i, int] = {}
var _targets: Dictionary[Vector3i, int] = {}
var _decisions: Dictionary[int, Dictionary] = {}
var _outcomes: Dictionary[int, String] = {}
var _contact_sensitivity: int
var _social_gain: int
var _fidelity: int
var _window_ticks := 0
var _window_mass := 0
var _previous_window_mass := 0
var _exit_gradient: Dictionary[Vector3i, int] = {}
var _gradient_revision := -1
var _seen: Dictionary[int, bool] = {}
var _restraints: Dictionary[String, int] = {}
var _samples: Dictionary[Vector3i, DiggingStimulus] = {}
var _untouched := ExcavationFace.new()
var _speed: float
var _depth_radius: int


func _init(speed: float, depth_radius: int, contact_sensitivity: int = 36, social_gain: int = 3, fidelity: int = 3) -> void:
	_speed = maxf(0.5, speed)
	_depth_radius = maxi(0, depth_radius)
	_contact_sensitivity = maxi(0, contact_sensitivity)
	_social_gain = maxi(0, social_gain)
	_fidelity = maxi(0, fidelity)


func _work_ticks(base_ticks: int) -> int:
	return maxi(2, ceili(float(base_ticks) / _speed))


func begin_tick() -> void:
	if _window_ticks == 120:
		_previous_window_mass = _window_mass
		_window_mass = 0
		_window_ticks = 0
	_window_ticks += 1
	_samples.clear()
	_seen.clear()
	_restraints.clear()
	_decisions.clear()
	_outcomes.clear()


func finish_tick() -> void:
	for id: int in _jobs.keys():
		if not _seen.has(id):
			_record_restraint("absent")
			var job := _jobs[id]
			_release_position(job)
			_release_load(job)
			_jobs.erase(id)


func contact(stand: Vector3i, terrain: Terrain, occupants: Dictionary) -> DiggingStimulus:
	if not _samples.has(stand):
		var free := 1
		var crowd: int = occupants.get(stand, []).size()
		var active := _cutters_at(occupants.get(stand, []))
		for neighbor: Vector3i in terrain.neighbors(stand):
			if neighbor.y != stand.y:
				continue
			free += 1
			crowd += occupants.get(neighbor, []).size()
			active += _cutters_at(occupants.get(neighbor, []))
		_samples[stand] = DiggingStimulus.new(crowd, free, active)
	return _samples[stand]


func _cutters_at(workers: Array) -> int:
	var total := 0
	for worker: Worker in workers:
		var job := _jobs.get(worker.ant.id) as Job
		if job != null and job.phase in [Phase.BRACE, Phase.CUT, Phase.LOAD]:
			total += 1
	return total


func observe_contacts(worker: Worker, occupants: Dictionary) -> void:
	# Short-range body encounters are sampled using the existing waypoint buckets.
	var location := worker.position
	for offset: Vector3i in CONTACT_OFFSETS:
		var peers: Array = occupants.get(worker.cell + offset, [])
		for index: int in mini(peers.size(), 6):
			var other: Worker = peers[index]
			if other != worker and location.distance_squared_to(other.position) < 0.28:
				worker.notice_contact(true, _contact_sensitivity)
				return
	worker.notice_contact(false, _contact_sensitivity)


func try_start(worker: Worker, terrain: Terrain, occupants: Dictionary, den: Vector3i, tick: int) -> bool:
	if worker.cell.y != den.y and _drops.is_empty():
		return false
	if not worker.can_begin_earthwork():
		_record_restraint("needs")
		_outcomes[worker.ant.id] = "needs"
		return false
	if not _drops.is_empty() and _recover_drop(worker):
		return true
	if worker.cell.y != den.y:
		return false
	var choice := _choose_face(worker, worker.cell, terrain, occupants, den, tick)
	_decisions[worker.ant.id] = choice
	if choice.face == NO_CELL:
		_record_restraint(choice.reason)
		return false
	var job := Job.new()
	job.stand = worker.cell
	job.last_cell = worker.cell
	job.face = choice.face
	job.kind = Soil.at(job.face).kind
	job.pressure = choice.drive
	_jobs[worker.ant.id] = job
	_claim_position(job)
	_seen[worker.ant.id] = true
	worker.start_earthwork(job.face)
	if _faces.get(job.face, _untouched).loose > 0:
		job.next(Phase.LOAD, _work_ticks(5))
	else:
		job.next(Phase.INSPECT, _work_ticks(4))
	return true


func nearby_front(worker: Worker, options: Array[Vector3i], terrain: Terrain, occupants: Dictionary, den: Vector3i, tick: int) -> Vector3i:
	if not worker.can_begin_earthwork():
		return NO_CELL
	# A worker following a remembered route yields to food and brood cues in the world.
	if _fidelity > 0 and worker.earth_response_threshold() <= 5 and tick % 5 != 0:
		var remembered := worker.remembered_approach(options)
		if remembered != NO_CELL and not _stands.has(remembered):
			return remembered
	if worker.cell.y != den.y:
		return NO_CELL
	var chosen := NO_CELL
	var best := -1
	for stand: Vector3i in options:
		if stand.y != den.y or worker.cell.distance_squared_to(stand) != 1:
			continue
		var sample := contact(stand, terrain, occupants)
		# Exploration handles neutral walls. Appeal here must be locally detectable.
		if sample.nearby_cutters == 0 and not _faces.has(stand):
			continue
		var choice := _choose_face(worker, stand, terrain, occupants, den, tick)
		if choice.face != NO_CELL and choice.drive > best:
			best = choice.drive
			chosen = stand
	return chosen


func _choose_face(worker: Worker, stand: Vector3i, terrain: Terrain, occupants: Dictionary, den: Vector3i, tick: int) -> Dictionary:
	var sample := contact(stand, terrain, occupants)
	var pressure := sample.pressure()
	var result := {"face": NO_CELL, "reason": "reach", "drive": worker.excavation_drive(pressure, 0, 0),
		"pressure": pressure, "cutters": sample.nearby_cutters, "clearance": sample.free_cells,
		"energy": worker.excavation_energy()}
	if _stands.has(stand):
		result.reason = "busy"
		return result
	var best := -10000
	var max_drive: int = result.drive
	var saw_face := false
	var workable := false
	var busy := false
	for offset: Vector3i in HORIZONTAL:
		var target := stand + offset
		var face := _faces.get(target, _untouched) as ExcavationFace
		var loose := face.loose > 0
		if target == _shaft_support(den):
			continue
		if not loose and (absi(target.z - den.z) > _depth_radius or not terrain.can_excavate(stand, target)):
			continue
		saw_face = true
		var resistance := Soil.at(target).resistance()
		if not loose and not worker.can_cut_soil(resistance):
			continue
		if _targets.has(target):
			busy = true
			continue
		workable = true
		# A worked wall and nearby workers are local physical cues. Their boost is bounded.
		var side_openings := _side_openings(stand, target, terrain)
		var front := face.removed > 0 or (_faces.has(stand) and side_openings == 0)
		var tip := _faces.has(stand) and side_openings == 0
		var front_reinforcement := 2 if front and sample.occupants >= 2 else int(front)
		var social := mini(_social_gain, front_reinforcement + sample.nearby_cutters * 2)
		if tip and sample.occupants >= 2:
			social += _social_gain
		var memory := worker.excavation_memory(stand, target, _fidelity)
		var clearance_cost := worker.excavation_clearance_cost(sample.free_cells)
		# Multiple accessible sides indicate an existing gap around this piece of wall.
		var existing_space := 8 if side_openings >= 2 else 0
		if side_openings > 0 and _between_air_pockets(target, terrain):
			existing_space += 10
		var drive := worker.excavation_drive(pressure, social, memory) - clearance_cost - existing_space
		max_drive = maxi(max_drive, drive)
		# A familiar or active front cannot keep a solitary worker digging indefinitely.
		if not loose and (drive < worker.earth_response_threshold() or sample.occupants == 0):
			continue
		var variation := posmod(hash(Vector4i(target.x, target.y, target.z, worker.ant.id * 31 + tick / 13)), 7)
		var score := (100 if loose else 0) + 2 * face.removed - resistance + variation + 2 * drive
		# A thin wall between nearby passages offers less new working room.
		score -= 6 * side_openings
		if side_openings == 0 and _faces.has(stand):
			score += 8
		if score > best:
			result.face = target
			result.drive = drive
			best = score
	if result.face == NO_CELL:
		result.drive = max_drive
		result.reason = "room" if workable else ("busy" if busy else ("hard" if saw_face else "reach"))
	else:
		result.reason = "loose" if _faces.get(result.face, _untouched).loose > 0 else "accepted"
	return result


func _claim_position(job: Job) -> void:
	_stands[job.stand] = _stands.get(job.stand, 0) + 1
	_targets[job.face] = _targets.get(job.face, 0) + 1


func _release_position(job: Job) -> void:
	if job.phase < Phase.HAUL:
		_release_claim(_stands, job.stand)
		_release_claim(_targets, job.face)


static func _release_claim(claims: Dictionary, cell: Vector3i) -> void:
	claims[cell] -= 1
	if claims[cell] == 0:
		claims.erase(cell)


static func _side_openings(stand: Vector3i, target: Vector3i, terrain: Terrain) -> int:
	var air := 0
	for offset: Vector3i in HORIZONTAL:
		var other := target + offset
		if other != stand and terrain.is_air(other):
			air += 1
	return air


static func _between_air_pockets(target: Vector3i, terrain: Terrain) -> bool:
	return (terrain.is_air(target + Vector3i.FORWARD) and terrain.is_air(target + Vector3i.BACK)
		or terrain.is_air(target + Vector3i.LEFT) and terrain.is_air(target + Vector3i.RIGHT))


func _record_restraint(reason: String) -> void:
	_restraints[reason] = _restraints.get(reason, 0) + 1


func _recover_drop(worker: Worker) -> bool:
	# Cargo dropped by a dead or interrupted worker is recoverable on contact.
	for kind: int in Soil.KINDS:
		var key := _drop_key(worker.cell, kind)
		var amount := mini(_drops.get(key, 0), worker.earth_capacity())
		if amount <= 0:
			continue
		_subtract_drop(key, amount)
		var job := Job.new()
		job.stand = worker.cell
		job.last_cell = worker.cell
		job.face = worker.cell
		job.kind = kind
		job.portion = SoilPortion.new(kind, amount)
		job.next(Phase.HAUL, 0)
		_jobs[worker.ant.id] = job
		_seen[worker.ant.id] = true
		worker.start_earthwork(worker.cell)
		worker.pick_up_soil(job.portion)
		return true
	return false


func tick_worker(worker: Worker, terrain: Terrain) -> bool:
	if _jobs.is_empty():
		return false
	var job := _jobs.get(worker.ant.id) as Job
	if job == null:
		return false
	_seen[worker.ant.id] = true
	job.last_cell = worker.cell
	if worker.earth_exhausted() and worker.on_waypoint() and job.phase < Phase.UNLOAD:
		cancel(worker, "exhausted")
		return false
	if job.left > 0:
		job.left -= 1
		if job.left > 0:
			return true
	match job.phase:
		Phase.INSPECT:
			job.next(Phase.BRACE, _work_ticks(4))
		Phase.BRACE:
			var resistance := Soil.at(job.face).resistance()
			if not terrain.can_excavate(worker.cell, job.face) or not worker.can_cut_soil(resistance):
				cancel(worker, "face_changed")
			else:
				job.next(Phase.CUT, _work_ticks(worker.earth_cut_duration(resistance)))
		Phase.CUT:
			if terrain.can_excavate(worker.cell, job.face):
				_cut(worker, job, terrain)
			job.next(Phase.LOAD, _work_ticks(5))
		Phase.LOAD:
			var face: ExcavationFace = _faces.get(job.face)
			if face != null:
				job.portion = face.take_loose(job.kind, worker.earth_capacity())
			if job.portion == null:
				cancel(worker, "no_loose")
			else:
				worker.remember_earthwork(job.face)
				worker.pick_up_soil(job.portion)
				_release_position(job)
				job.next(Phase.HAUL, 0)
		Phase.HAUL:
			if worker.on_waypoint():
				_haul(worker, job, terrain)
		Phase.UNLOAD:
			var key := _drop_key(job.stamp, job.portion.kind)
			_piles[key] = _piles.get(key, 0) + job.portion.mass
			job.portion = null
			if job.stand != job.face:
				worker.reinforce_earthwork()
			cancel(worker, "deposited")
	return true


func _cut(worker: Worker, job: Job, terrain: Terrain) -> void:
	var face := _faces.get(job.face, _untouched) as ExcavationFace
	# Commit against the current mass. Other workers may have worked this face
	# since the action began. Leave existing loose soil for the loading phase.
	if face.loose > 0:
		return
	var resistance := Soil.at(job.face).resistance()
	var amount := mini(face.remaining(), worker.earth_cut_capacity(resistance))
	if amount <= 0 or not worker.pay_earth_cost(amount, resistance):
		return
	var opens_cell := amount == face.remaining()
	if opens_cell and not terrain.excavate(worker.cell, job.face):
		return
	if face == _untouched:
		face = ExcavationFace.new()
		_faces[job.face] = face
	face.cut(amount)
	_window_mass += amount
	if opens_cell:
		_opened.append(job.face)
	else:
		terrain.note_erosion(job.face, face.removed)


func _haul(worker: Worker, job: Job, terrain: Terrain) -> void:
	var mouth := terrain.surface_exit()
	if mouth == NO_CELL:
		cancel(worker, "no_route")
		return
	var surface := mouth + Vector3i.UP
	if worker.cell.y == surface.y and worker.cell != surface:
		job.stamp = worker.cell
		worker.face_deposit()
		job.next(Phase.UNLOAD, _work_ticks(7))
		return
	var chosen := NO_CELL
	if worker.cell == surface:
		var best := -100000
		for offset: Vector3i in HORIZONTAL:
			var stand := surface + offset
			if terrain.movement_support(surface, stand) == Vector3i.ZERO:
				continue
			var mass := _pile_mass(stand)
			var attraction := 24 - absi(12 - mass) if mass > 0 else (2 if offset.x != 0 else 0)
			if attraction > best:
				best = attraction
				chosen = stand
	else:
		_refresh_exit_gradient(terrain, surface)
		var nearest := int(_exit_gradient.get(worker.cell, 10000))
		for neighbor: Vector3i in terrain.neighbors(worker.cell):
			if _exit_gradient.get(neighbor, 10000) < nearest:
				nearest = _exit_gradient[neighbor]
				chosen = neighbor
	if chosen != NO_CELL:
		worker.haul_earth(chosen, terrain)
	else:
		cancel(worker, "no_route")


func _refresh_exit_gradient(terrain: Terrain, surface: Vector3i) -> void:
	if _gradient_revision == terrain.topology_revision():
		return
	_gradient_revision = terrain.topology_revision()
	_exit_gradient.clear()
	_exit_gradient[surface] = 0
	var queue: Array[Vector3i] = [surface]
	var index := 0
	while index < queue.size():
		var cell := queue[index]
		index += 1
		for neighbor: Vector3i in terrain.neighbors(cell):
			if neighbor.y >= surface.y or _exit_gradient.has(neighbor):
				continue
			_exit_gradient[neighbor] = _exit_gradient[cell] + 1
			queue.append(neighbor)


func _pile_mass(cell: Vector3i) -> int:
	var mass := 0
	for kind: int in Soil.KINDS:
		mass += _piles.get(_drop_key(cell, kind), 0)
	return mass


func _release_load(job: Job) -> void:
	if job.portion != null:
		var key := _drop_key(job.last_cell, job.portion.kind)
		_drops[key] = _drops.get(key, 0) + job.portion.mass


func cancel(worker: Worker, reason: String = "interrupted") -> void:
	var job := _jobs.get(worker.ant.id) as Job
	if job == null:
		return
	_record_restraint(reason)
	_outcomes[worker.ant.id] = reason
	job.last_cell = worker.cell
	_release_position(job)
	_release_load(job)
	_jobs.erase(worker.ant.id)
	worker.stop_earthwork()


func occupies_workplace(stand: Vector3i) -> bool:
	return _stands.has(stand)


func decisions() -> Array[Dictionary]:
	var result: Array[Dictionary] = []
	for id: int in _decisions:
		var decision := _decisions[id].duplicate()
		decision["worker"] = id
		result.append(decision)
	return result


func opened_cells() -> Array[Vector3i]:
	return _opened.duplicate()


func side_on_inspection() -> int:
	for id: int in _jobs:
		var job := _jobs[id]
		if job.phase == Phase.INSPECT and job.stand.z == job.face.z:
			return id
	return -1


func observe_worker(id: int) -> Dictionary:
	var result := {}
	var decision: Dictionary = _decisions.get(id, {})
	if not decision.is_empty():
		result.merge(decision)
	if _outcomes.has(id):
		result["reason"] = _outcomes[id]
	var job: Job = _jobs.get(id)
	if job != null:
		result["activity"] = PHASES[job.phase]
		result["soil_load"] = job.load
	return result


func read_view() -> Dictionary:
	var view := {"removed": 0, "loose": 0, "carried": 0, "deposited": 0, "opened": _opened.size(),
		"piles": [], "jobs": [], "faces": [], "restraints": _restraints.duplicate(),
		"recent_mass": _previous_window_mass}
	for cell: Vector3i in _faces:
		var face := _faces[cell]
		view.removed += face.removed
		view.loose += face.loose
		if face.loose > 0:
			view.faces.append({"cell": cell, "amount": face.loose, "kind": Soil.at(cell).kind})
	for key: Vector4i in _piles:
		view.deposited += _piles[key]
		view.piles.append({"cell": Vector3i(key.x, key.y, key.z), "amount": _piles[key], "kind": key.w, "deposited": true})
	for key: Vector4i in _drops:
		view.loose += _drops[key]
		view.piles.append({"cell": Vector3i(key.x, key.y, key.z), "amount": _drops[key], "kind": key.w, "deposited": false})
	for worker: int in _jobs:
		var job := _jobs[worker]
		view.carried += job.load
		view.jobs.append({"worker": worker, "phase": PHASES[job.phase], "face": job.face, "stand": job.stand,
			"progress": 1.0 - float(job.left) / maxi(1, job.duration), "load": job.load, "kind": job.kind,
			"pressure": job.pressure, "destination": job.stamp})
	return view


func capture() -> Dictionary:
	var record := {"faces": [], "opened": [], "piles": [], "drops": [], "jobs": []}
	for cell: Vector3i in _faces:
		record.faces.append(_coordinates(cell) + [_faces[cell].removed, _faces[cell].loose])
	for cell: Vector3i in _opened:
		record.opened.append(_coordinates(cell))
	for key: Vector4i in _piles:
		record.piles.append([key.x, key.y, key.z, _piles[key], key.w])
	for key: Vector4i in _drops:
		record.drops.append([key.x, key.y, key.z, key.w, _drops[key]])
	for worker: int in _jobs:
		var job := _jobs[worker]
		record.jobs.append([worker, job.phase, job.left, job.duration, job.load, job.kind, job.pressure]
			+ _coordinates(job.stand) + _coordinates(job.face) + _coordinates(job.stamp))
	return record


static func _shaft_support(den: Vector3i) -> Vector3i:
	return den + Vector3i.LEFT * 3


func restore_terrain(record: Dictionary, terrain: Terrain, den: Vector3i) -> bool:
	for entry: Array in record.opened:
		var cell := _cell(entry)
		if cell.y != den.y or cell == _shaft_support(den) or cell in _opened:
			return false
		var opened := false
		for offset: Vector3i in HORIZONTAL:
			if terrain.excavate(cell + offset, cell):
				opened = true
				break
		if not opened:
			return false
		_opened.append(cell)
	var completed := 0
	for entry: Array in record.faces:
		var cell := _cell(entry)
		if not terrain.inside(cell) or cell.y != den.y or cell == _shaft_support(den) or _faces.has(cell) or entry[3] < 1 or not ExcavationFace.accepts(entry[3], entry[4]):
			return false
		if terrain.is_air(cell) != (entry[3] == Soil.CELL_MASS) or (terrain.is_air(cell) and cell not in _opened):
			return false
		_faces[cell] = ExcavationFace.new(entry[3], entry[4])
		if entry[3] < Soil.CELL_MASS:
			terrain.note_erosion(cell, entry[3])
		else:
			completed += 1
	return completed == _opened.size()


func restore_loads(record: Dictionary, terrain: Terrain, workers: Array[Worker], den: Vector3i) -> bool:
	for entry: Array in record.piles:
		var cell := _cell(entry)
		var key := _drop_key(cell, entry[4])
		if not terrain.is_air(cell) or cell.y != terrain.dimensions().y or _piles.has(key) or entry[3] < 1 or entry[4] not in Soil.KINDS:
			return false
		_piles[key] = entry[3]
	for entry: Array in record.drops:
		var cell := _cell(entry)
		var key := _drop_key(cell, entry[3])
		if not terrain.is_air(cell) or _drops.has(key) or entry[3] not in Soil.KINDS or entry[4] < 1:
			return false
		_drops[key] = entry[4]
	var by_id: Dictionary[int, Worker] = {}
	for worker: Worker in workers:
		by_id[worker.ant.id] = worker
	for entry: Array in record.jobs:
		var id: int = entry[0]
		if not by_id.has(id) or _jobs.has(id) or entry[1] < 0 or entry[1] >= PHASES.size():
			return false
		var job := Job.new()
		job.phase = entry[1] as Phase
		job.left = entry[2]
		job.duration = entry[3]
		var carried_mass: int = entry[4]
		job.kind = entry[5]
		job.pressure = entry[6]
		job.stand = _cell(entry, 7)
		job.face = _cell(entry, 10)
		job.stamp = _cell(entry, 13)
		var worker := by_id[id]
		job.last_cell = worker.cell
		if (
			job.duration < 0 or job.duration > 100 or job.left < 0 or job.left > job.duration
			or job.kind not in Soil.KINDS or carried_mass < 0 or carried_mass > worker.earth_capacity()
			or ((job.phase >= Phase.HAUL) != (carried_mass > 0)) or not worker.can_restore_earthwork()
			or not terrain.is_air(job.stand) or (job.face - job.stand).length_squared() > 1
			or not (terrain.inside(job.face) or job.face == job.stand)
			or (job.face != job.stand and (job.face.y != den.y or job.stand.y != den.y or job.face == _shaft_support(den)))
			or (job.phase < Phase.HAUL and job.face == job.stand)
			or (job.phase < Phase.HAUL and (worker.cell != job.stand or not worker.on_waypoint()))
			or (job.phase == Phase.UNLOAD and (job.stamp != worker.cell or worker.cell.y != terrain.dimensions().y))
			or (job.phase != Phase.UNLOAD and job.stamp != NO_CELL)
		):
			return false
		if carried_mass > 0:
			job.portion = SoilPortion.new(job.kind, carried_mass)
		_jobs[id] = job
		if job.phase < Phase.HAUL:
			_claim_position(job)
		worker.restore_earthwork(job.portion)
	return _has_balanced_material()


func _has_balanced_material() -> bool:
	var balance := PackedInt32Array([0, 0, 0])
	for face: Vector3i in _faces:
		balance[Soil.at(face).kind] += _faces[face].removed - _faces[face].loose
	for key: Vector4i in _piles:
		balance[key.w] -= _piles[key]
	for key: Vector4i in _drops:
		balance[key.w] -= _drops[key]
	for job: Job in _jobs.values():
		if job.portion != null:
			balance[job.portion.kind] -= job.portion.mass
	return balance == PackedInt32Array([0, 0, 0])


static func _coordinates(cell: Vector3i) -> Array[int]:
	return [cell.x, cell.y, cell.z]


static func _cell(entry: Array, offset: int = 0) -> Vector3i:
	return Vector3i(entry[offset], entry[offset + 1], entry[offset + 2])


static func _drop_key(cell: Vector3i, kind: int) -> Vector4i:
	return Vector4i(cell.x, cell.y, cell.z, kind)


func _subtract_drop(key: Vector4i, amount: int) -> void:
	_drops[key] -= amount
	if _drops[key] == 0:
		_drops.erase(key)
