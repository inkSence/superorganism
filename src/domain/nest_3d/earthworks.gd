extends RefCounted

const Terrain = preload("res://src/domain/nest_3d/volume_terrain.gd")
const Worker = preload("res://src/domain/nest_3d/nest_worker.gd")
const Soil = preload("res://src/domain/nest_3d/soil.gd")
const SoilPortion = preload("res://src/domain/nest_3d/soil_portion.gd")
const ExcavationFace = preload("res://src/domain/nest_3d/excavation_face.gd")
const DiggingStimulus = preload("res://src/domain/nest_3d/digging_stimulus.gd")
const NO_CELL := Terrain.NO_CELL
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
var _exit_gradient: Dictionary[Vector3i, int] = {}
var _gradient_revision := -1
var _seen: Dictionary[int, bool] = {}
var _restraints: Dictionary[String, int] = {}
var _samples: Dictionary[Vector3i, DiggingStimulus] = {}
var _untouched := ExcavationFace.new()
var _speed: float
var _depth_radius: int


func _init(speed: float, depth_radius: int) -> void:
	_speed = maxf(0.5, speed)
	_depth_radius = maxi(0, depth_radius)


func _work_ticks(base_ticks: int) -> int:
	return ceili(float(base_ticks) / _speed)


func begin_tick() -> void:
	_samples.clear()
	_seen.clear()
	_restraints.clear()


func finish_tick() -> void:
	for id: int in _jobs.keys():
		if not _seen.has(id):
			_release_load(_jobs[id])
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
		if job != null and job.phase == Phase.CUT:
			total += 1
	return total


func try_start(worker: Worker, terrain: Terrain, occupants: Dictionary, den: Vector3i, tick: int) -> bool:
	# Feeding and brood care take precedence.
	if not worker.can_begin_earthwork():
		_record_restraint("needs")
		return false
	if not _drops.is_empty() and _recover_drop(worker):
		return true
	if worker.cell.y != den.y:
		return false
	var stimulus := contact(worker.cell, terrain, occupants)
	var motivation := stimulus.pressure()
	var chosen := NO_CELL
	var best := -1000
	var saw_face := false
	var workable := false
	for offset_index: int in HORIZONTAL.size():
		var offset := HORIZONTAL[posmod(offset_index + worker.slot + floori(tick / 11.0), HORIZONTAL.size())]
		var target := worker.cell + offset
		var face := _faces.get(target, _untouched) as ExcavationFace
		var loose := face.loose > 0
		# Keep one continuous grip wall across the junction with the entrance shaft.
		if target == _shaft_support(den):
			continue
		# Already loosened soil can still be collected from older excavations.
		if not loose and absi(target.z - den.z) > _depth_radius:
			continue
		if not loose and not terrain.can_excavate(worker.cell, target):
			continue
		saw_face = true
		var soil := Soil.at(target)
		if not loose and not worker.can_cut_soil(soil.resistance()):
			continue
		workable = true
		var stimulus_at_face := motivation + _front_stimulus(worker.cell, target, terrain)
		if not loose and stimulus_at_face < worker.earth_response_threshold():
			continue
		# Favor finishing one face and extending a passage into solid ground.
		var score := (100 if loose else 0) + 3 * face.removed - soil.resistance()
		if _side_openings(worker.cell, target, terrain) == 0:
			score += 6
		if offset.x != 0:
			score += 2
		if score > best:
			chosen = target
			best = score
	if chosen == NO_CELL:
		_record_restraint("room" if workable else ("hard" if saw_face else "reach"))
		return false
	var job := Job.new()
	job.stand = worker.cell
	job.last_cell = worker.cell
	job.face = chosen
	job.kind = Soil.at(chosen).kind
	job.pressure = motivation + _front_stimulus(worker.cell, chosen, terrain)
	_jobs[worker.ant.id] = job
	_seen[worker.ant.id] = true
	worker.start_earthwork(chosen)
	if _faces.get(chosen, _untouched).loose > 0:
		job.next(Phase.LOAD, _work_ticks(5))
	else:
		job.next(Phase.INSPECT, _work_ticks(4))
	return true


func nearby_front(worker: Worker, options: Array[Vector3i], terrain: Terrain, occupants: Dictionary, den: Vector3i) -> Vector3i:
	if worker.cell.y != den.y or not worker.can_begin_earthwork():
		return NO_CELL
	for stand: Vector3i in options:
		if stand.y != den.y or not _faces.has(stand):
			continue
		var local_pressure := contact(stand, terrain, occupants).pressure()
		for offset: Vector3i in HORIZONTAL:
			var target := stand + offset
			if target == _shaft_support(den) or absi(target.z - den.z) > _depth_radius:
				continue
			var front := _front_stimulus(stand, target, terrain)
			if front == 0 or local_pressure + front < worker.earth_response_threshold():
				continue
			if terrain.can_excavate(stand, target) and worker.can_cut_soil(Soil.at(target).resistance()):
				return stand
	return NO_CELL


func _front_stimulus(stand: Vector3i, target: Vector3i, terrain: Terrain) -> int:
	var progress := _faces.get(target, _untouched) as ExcavationFace
	if progress.removed > 0 and progress.removed < Soil.CELL_MASS:
		return 5
	if _faces.has(stand) and _side_openings(stand, target, terrain) == 0:
		return 6
	return 0


static func _side_openings(stand: Vector3i, target: Vector3i, terrain: Terrain) -> int:
	var air := 0
	for offset: Vector3i in HORIZONTAL:
		var other := target + offset
		if other != stand and terrain.is_air(other):
			air += 1
	return air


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
		cancel(worker)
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
				cancel(worker)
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
				cancel(worker)
			else:
				worker.pick_up_soil(job.portion)
				job.next(Phase.HAUL, 0)
		Phase.HAUL:
			if worker.on_waypoint():
				_haul(worker, job, terrain)
		Phase.UNLOAD:
			var key := _drop_key(job.stamp, job.portion.kind)
			_piles[key] = _piles.get(key, 0) + job.portion.mass
			job.portion = null
			cancel(worker)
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
	if opens_cell:
		_opened.append(job.face)
	else:
		terrain.note_erosion(job.face, face.removed)


func _haul(worker: Worker, job: Job, terrain: Terrain) -> void:
	var mouth := terrain.surface_exit()
	if mouth == NO_CELL:
		cancel(worker)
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
		cancel(worker)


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


func cancel(worker: Worker) -> void:
	var job := _jobs.get(worker.ant.id) as Job
	if job == null:
		return
	job.last_cell = worker.cell
	_release_load(job)
	_jobs.erase(worker.ant.id)
	worker.stop_earthwork()


func opened_cells() -> Array[Vector3i]:
	return _opened.duplicate()


func read_view() -> Dictionary:
	var view := {"removed": 0, "loose": 0, "carried": 0, "deposited": 0, "opened": _opened.size(), "piles": [], "jobs": [], "faces": [], "restraints": _restraints.duplicate()}
	for cell: Vector3i in _faces:
		var face := _faces[cell]
		view.removed += face.removed
		view.loose += face.loose
		if face.loose > 0:
			view.faces.append({"cell": cell, "amount": face.loose, "kind": Soil.at(cell).kind})
	for key: Vector4i in _piles:
		view.deposited += _piles[key]
		view.piles.append({"cell": Vector3i(key.x, key.y, key.z), "amount": _piles[key], "kind": key.w})
	for key: Vector4i in _drops:
		view.loose += _drops[key]
		view.piles.append({"cell": Vector3i(key.x, key.y, key.z), "amount": _drops[key], "kind": key.w})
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
