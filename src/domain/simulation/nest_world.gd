extends RefCounted

const Ant = preload("res://src/domain/colony/ant.gd")
const Snapshot = preload("res://src/domain/simulation/state/colony_snapshot.gd")
const Earthworks = preload("res://src/domain/nest/earthworks.gd")
const Checkpoint = preload("res://src/domain/simulation/state/spatial_checkpoint.gd")
const Founding = preload("res://src/domain/simulation/colony_founding.gd")
const Terrain = preload("res://src/domain/nest/volume_terrain.gd")
const Worker = preload("res://src/domain/nest/nest_worker.gd")
const Trail = preload("res://src/domain/nest/trail_volume.gd")
const Nursery = preload("res://src/domain/colony/nursery.gd")
const FoodStock = preload("res://src/domain/foraging/food_stock.gd")
const FoodSource = preload("res://src/domain/foraging/food_source.gd")
const BodyDesign = preload("res://src/domain/colony/body_design.gd")
const BehaviorProfile = preload("res://src/domain/colony/behavior_profile.gd")

const DEPOT := Vector3i(10, 2, 2)
const NURSERY := Vector3i(12, 2, 2)
const SOURCE_CELLS: Array[Vector3i] = [Vector3i(11, 6, 2), Vector3i(13, 2, 2), Vector3i(5, 6, 2)]
const SURFACE_SOURCES: Array[Vector3i] = [Terrain.SURFACE_EXIT + Vector3i(1, 1, 0), Vector3i(13, 2, 2), Vector3i(5, 6, 2)]
const SHAFT := Terrain.EXTENSION_SHAFT
const FINE_DEPOT := Vector3i(20, 4, 5)
const FINE_NURSERY := Vector3i(24, 4, 5)
const FINE_SOURCES: Array[Vector3i] = [Vector3i(25, 20, 7), Vector3i(26, 4, 5), Vector3i(10, 12, 5)]
const LEGACY_DEPOT := Vector3i(10, 2, 12)
const LEGACY_NURSERY := Vector3i(12, 2, 12)
const LEGACY_SOURCES: Array[Vector3i] = [Vector3i(9, 6, 7), Vector3i(9, 2, 15), Vector3i(7, 6, 7)]
const LEGACY_SHAFT: Array[Vector3i] = [Vector3i(8, 4, 7), Vector3i(8, 5, 7)]
const INITIAL_WORKERS := 22
const MAX_WORKERS := 1000
const SAVE_SCHEMA := Terrain.FINE_LAYOUT

var _earthworks: Earthworks
var _terrain: Terrain
var _founding: Founding
var _depot: Vector3i
var _nursery_cell: Vector3i
var _shaft: Array[Vector3i]
var _schema: int
var _range_scale_squared: int
var _trail := Trail.new()
var _nursery: Nursery = Nursery.new()
var _workers: Array[Worker] = []
var _sources: Dictionary[Vector3i, FoodSource] = {}
var _occupants: Dictionary[Vector3i, Array] = {}
var _walk_cache: Dictionary[Vector3i, Array] = {}
# Per-tick observations shared by workers standing at the same waypoint.
var _movement_samples: Dictionary[Vector3i, Array] = {}
var _stimulus_visibility: Dictionary[Vector3i, Dictionary] = {}
var _random := RandomNumberGenerator.new()
var _future_body := BodyDesign.new(BodyDesign.Mode.LIGHT)
var _behavior := BehaviorProfile.new()
var _tick := 0
var _marked := false
var _loose := 0
var _shared := 0
var _delivered := 0


func _init(earthworks: Earthworks, seed: int = 42, population: int = INITIAL_WORKERS, layout: int = SAVE_SCHEMA) -> void:
	_earthworks = earthworks
	_terrain = Terrain.new(layout)
	var legacy := layout == Terrain.DEEP_LAYOUT
	_depot = LEGACY_DEPOT if legacy else DEPOT
	_nursery_cell = LEGACY_NURSERY if legacy else NURSERY
	_shaft = LEGACY_SHAFT if legacy else SHAFT
	var source_cells: Array[Vector3i]
	match layout:
		Terrain.FOUNDING_LAYOUT:
			_founding = Founding.new(14 + posmod(seed, 6))
			source_cells = [Vector3i(24, 20, 6), Vector3i(13, 20, 6), Vector3i(28, 20, 6)]
			_shaft = []
			population = 0
		Terrain.FINE_LAYOUT:
			_depot = FINE_DEPOT
			_nursery_cell = FINE_NURSERY
			source_cells = FINE_SOURCES
			_shaft = Terrain.FINE_SHAFT
		Terrain.DEEP_LAYOUT:
			source_cells = LEGACY_SOURCES
		Terrain.SURFACE_LAYOUT, Terrain.CONNECTED_LAYOUT:
			source_cells = SURFACE_SOURCES
		_:
			source_cells = SOURCE_CELLS
	# Layout slots follow the food-kind order used in existing save records.
	for kind: FoodStock.Kind in FoodStock.Kind.values():
		var cell := source_cells[kind]
		var source := FoodSource.new(kind, cell.x, cell.y, cell.z)
		_sources[Vector3i(source.column, source.height, source.depth)] = source
	_range_scale_squared = 4 if layout in [Terrain.FINE_LAYOUT, Terrain.FOUNDING_LAYOUT] else 1
	_schema = layout
	_random.seed = seed
	for index: int in clampi(population, 0, MAX_WORKERS):
		var individual := Ant.adult_worker(index, _future_body)
		_workers.append(Worker.new(index, individual, _depot, _terrain.cell_size()))


static func founding(earthworks: Earthworks, seed: int) -> RefCounted:
	return new(earthworks, seed, 0, Terrain.FOUNDING_LAYOUT)


func read_construction() -> Dictionary:
	return _earthworks.read_view()


func observe_side_on_inspection() -> int:
	return _earthworks.side_on_inspection()


func observe_excavation_reach() -> int:
	var reach := 0
	for cell: Vector3i in _earthworks.opened_cells():
		reach = maxi(reach, absi(cell.x - _depot.x))
	return reach


func founding_milestone() -> int:
	return _founding.read_milestone() if _founding != null else -1


func set_marked(marked: bool) -> void:
	_marked = marked and _founding == null and _shaft_progress() < _shaft.size()


func _shaft_progress() -> int:
	if _founding == null:
		return _terrain.revision()
	var count := 0
	for cell: Vector3i in _shaft:
		if _terrain.is_air(cell):
			count += 1
	return count


func _reset_terrain_queries() -> void:
	_walk_cache.clear()
	_stimulus_visibility.clear()
	_movement_samples.clear()


func _set_founder_interior() -> void:
	_depot = _founding.den()
	_nursery_cell = _depot
	_shaft = [_depot + Vector3i.RIGHT * 2, _depot + Vector3i.RIGHT * 3]


func set_behavior(mode: int) -> void:
	if BehaviorProfile.accepts(mode):
		_behavior = BehaviorProfile.new(mode)


func set_morphology(mode: int) -> void:
	if BodyDesign.accepts(mode):
		_future_body = BodyDesign.new(mode)


func step() -> void:
	_tick += 1
	_occupants.clear()
	_movement_samples.clear()
	for worker: Worker in _workers:
		if worker.tick() and worker.leaves_trail():
			_trail.deposit(worker.cell)
		if not _occupants.has(worker.cell):
			_occupants[worker.cell] = []
		_occupants[worker.cell].append(worker)
	if _tick % 9 == 0:
		_trail.diffuse(_terrain)
	for cell: Vector3i in _sources:
		_sources[cell].regrow(_tick)
	if _founding != null:
		var before := _terrain.topology_revision()
		_founding.step(_terrain, _tick, _future_body, _workers, _nursery, MAX_WORKERS)
		if _founding.site >= 0 and _shaft.is_empty():
			_set_founder_interior()
		if _terrain.topology_revision() != before:
			_reset_terrain_queries()
	_earthworks.begin_tick()
	var earthwork_enabled := _founding != null and _founding.reopened
	if earthwork_enabled:
		for worker: Worker in _workers:
			if worker.cell.y == _depot.y and (_tick + worker.slot) % 4 == 0:
				_earthworks.observe_contacts(worker, _occupants)
			elif worker.cell.y != _depot.y:
				worker.notice_contact(false, 0)
	for worker: Worker in _workers:
		var topology := _terrain.topology_revision()
		if _earthworks.tick_worker(worker, _terrain):
			if _terrain.topology_revision() != topology:
				_reset_terrain_queries()
			continue
		_finish_dig(worker)
		_decide(worker)
	_earthworks.finish_tick()
	if _founding == null:
		for individual: Ant in _nursery.tick(_future_body, MAX_WORKERS - _workers.size()):
			_workers.append(Worker.new(_workers.size(), individual, _depot, _terrain.cell_size()))


func _finish_dig(worker: Worker) -> void:
	var target := worker.take_finished_dig()
	if target == Terrain.NO_CELL:
		return
	var opens_exit := _founding != null and not _founding.reopened and target == _founding.mouth()
	var progress := _shaft_progress()
	if not opens_exit and (not _marked or progress >= _shaft.size() or target != _shaft[progress]):
		return
	if _terrain.excavate(worker.cell, target):
		worker.lift_earth()
		_reset_terrain_queries()
		if opens_exit:
			_founding.reopened = true
		elif _shaft_progress() == _shaft.size():
			_marked = false


func _decide(worker: Worker) -> void:
	if not worker.available():
		return
	if _founding != null and _founding.direct_worker(worker, _terrain, _nursery):
		return
	if worker.cell == _depot:
		if worker.is_returning():
			if worker.deliver_shaft_earth():
				_loose += 1
				return
			var delivery := worker.deliver_food()
			if delivery != null:
				if delivery.is_liquid():
					_nursery.accept_sugar(delivery.units)
				else:
					var nutrition := 1 if _founding == null else Founding.Queen.INSECT_NUTRITION
					_nursery.accept_protein(delivery.units * nutrition)
				_delivered += delivery.units
			return
		if worker.needs_nursery_food():
			if _nursery.feed_worker():
				worker.feed_from_nursery()
				return
			elif _founding == null:
				worker.service("rest")
				return
	if worker.can_offer_sugar() and _share_nearby(worker):
		return
	var food: FoodSource = _sources.get(worker.cell)
	if food != null and worker.responds_to_food(food.kind) and worker.can_collect(_occupants[worker.cell].size() - 1) and food.stock() > 0:
		worker.collect(food)
		return
	if _founding != null and _founding.reopened and _earthworks.try_start(worker, _terrain, _occupants, _depot, _tick):
		return
	if not _walk_cache.has(worker.cell):
		_walk_cache[worker.cell] = _terrain.neighbors(worker.cell)
	var options: Array[Vector3i] = _walk_cache[worker.cell]
	var stimulus := _sense_target(worker)
	if worker.wants_to_mine() and _marked and stimulus == worker.cell:
		worker.dig(_shaft[_shaft_progress()])
		return
	var next := _step_toward(worker.cell, stimulus, options)
	if next == Terrain.NO_CELL and _founding != null and _founding.reopened:
		next = _earthworks.nearby_front(worker, options, _terrain, _occupants, _depot, _tick)
	var samples := _sample_movement(worker.cell, options)
	worker.move(options, samples[0], samples[1], next, _behavior, _random, _terrain)


func _shaft_stand(progress: int) -> Vector3i:
	var target := _shaft[progress]
	return target + (Vector3i.LEFT if _founding != null else Vector3i.DOWN)


func _sample_movement(cell: Vector3i, options: Array[Vector3i]) -> Array:
	if not _movement_samples.has(cell):
		var scents := PackedFloat32Array()
		var crowd := PackedFloat32Array()
		for neighbor: Vector3i in options:
			scents.append(_trail.at(neighbor))
			crowd.append(float(_occupants.get(neighbor, []).size()) + (3.0 if _earthworks.occupies_workplace(neighbor) else 0.0))
		_movement_samples[cell] = [scents, crowd]
	return _movement_samples[cell]


func _share_nearby(worker: Worker) -> bool:
	if _share_in_cell(worker, worker.cell):
		return true
	# Contacts use actual nearness. Moving workers defer until their waypoint.
	for offset: Vector3i in Terrain.FACES:
		var neighbor := worker.cell + offset
		if _occupants.has(neighbor) and _terrain.clear_contact(worker.cell, neighbor) and _share_in_cell(worker, neighbor):
			return true
	return false


func _share_in_cell(worker: Worker, cell: Vector3i) -> bool:
	for candidate: Worker in _occupants.get(cell, []):
		if candidate != worker and worker.share_with(candidate):
			_shared += 1
			return true
	return false


func _sense_target(worker: Worker) -> Vector3i:
	if worker.is_returning():
		return Terrain.NO_CELL
	if _founding != null and not _founding.reopened:
		return _founding.worker_stimulus(worker, _terrain)
	if _marked and worker.wants_to_mine():
		var stand := _shaft_stand(_shaft_progress())
		if _can_sense(worker.cell, stand, 25):
			return stand
	var nearest := Terrain.NO_CELL
	var nearest_distance := 9 * _range_scale_squared + 1
	for cell: Vector3i in _sources:
		var distance := (worker.cell - cell).length_squared()
		if distance > nearest_distance or distance > 9 * _range_scale_squared:
			continue
		var source := _sources[cell]
		var kind := source.kind
		if (
			(distance < nearest_distance or kind == FoodStock.Kind.INSECT)
			and worker.responds_to_food(kind) and source.stock() > 0
			and worker.can_collect(_occupants.get(cell, []).size()) and _sees_stimulus(worker.cell, cell)
		):
			nearest = cell
			nearest_distance = distance
	return nearest


func _can_sense(from: Vector3i, to: Vector3i, range_squared: int) -> bool:
	return (from - to).length_squared() <= range_squared * _range_scale_squared and _sees_stimulus(from, to)


func _sees_stimulus(from: Vector3i, target: Vector3i) -> bool:
	# The food and active dig face stay at fixed sites between excavations.
	if not _stimulus_visibility.has(target):
		_stimulus_visibility[target] = {}
	var visibility: Dictionary = _stimulus_visibility[target]
	if not visibility.has(from):
		visibility[from] = _terrain.clear_contact(from, target)
	return visibility[from]


func _step_toward(cell: Vector3i, target: Vector3i, options: Array[Vector3i]) -> Vector3i:
	var chosen := Terrain.NO_CELL
	if target != Terrain.NO_CELL:
		var distance := (target - cell).length_squared()
		for candidate: Vector3i in options:
			var next_distance := (target - candidate).length_squared()
			if next_distance < distance:
				distance = next_distance
				chosen = candidate
	return chosen


func observe_worker(id: int) -> Dictionary:
	for worker: Worker in _workers:
		if worker.ant.id != id:
			continue
		var pose := worker.read_pose()
		var observation := worker.excavation_observation()
		var work := _earthworks.observe_worker(id)
		var stimulus := _earthworks.contact(worker.cell, _terrain, _occupants)
		observation.merge({
			"tick": _tick, "activity": work.get("activity", pose.activity),
			"energy": pose.energy, "cargo": pose.cargo, "crop": pose.crop,
			"soil_load": work.get("soil_load", 0), "reason": work.get("reason", ""),
			"drive": work.get("drive", -1), "threshold": worker.earth_response_threshold(),
			"contacts": maxi(0, stimulus.occupants - 1), "space": stimulus.free_cells,
			"cutters": stimulus.nearby_cutters,
		}, true)
		return observation
	return {}


func read_view() -> Dictionary:
	var earth := read_construction()
	if _founding != null and _founding.reopened:
		var sample := _earthworks.contact(_depot, _terrain, _occupants)
		earth["occupancy"] = sample.occupants
		earth["space"] = sample.free_cells
		earth["pressure"] = sample.pressure()
	earth["decisions"] = _earthworks.decisions()
	var decision_workers := {}
	for decision: Dictionary in earth.decisions:
		decision_workers[decision.worker] = decision
	var construction_by_worker := {}
	for job: Dictionary in earth.jobs:
		construction_by_worker[job.worker] = job
	var poses: Array[Dictionary] = []
	for worker: Worker in _workers:
		var pose := worker.read_pose()
		if decision_workers.has(worker.ant.id):
			decision_workers[worker.ant.id].merge(worker.excavation_observation())
		if construction_by_worker.has(worker.ant.id):
			var job: Dictionary = construction_by_worker[worker.ant.id]
			pose.activity = job.phase
			pose.action_progress = job.progress
			pose["soil_load"] = job.load
			pose["soil_kind"] = job.kind
			pose["soil_face"] = job.face
			pose["soil_route"] = worker.next_waypoint()
			pose["soil_pressure"] = job.pressure
			job["position"] = worker.cell
			var sample := _earthworks.contact(worker.cell, _terrain, _occupants)
			job["contacts"] = maxi(0, sample.occupants - 1)
			job["clearance"] = sample.free_cells
			job["activation"] = worker.excavation_observation().activation
			job["cutters"] = sample.nearby_cutters
			if job.load > 0:
				pose.cargo = Worker.EARTH
		if _founding != null:
			pose["size"] = worker.ant.body.scale()
		poses.append(pose)
	var food: Array[Dictionary] = []
	for cell: Vector3i in _sources:
		var source := _sources[cell]
		var stock := source.stock()
		food.append({
			"cell": cell, "kind": source.kind, "stock": stock,
			"fullness": float(stock) / FoodStock.CAPACITY,
		})
	var progress := _shaft_progress()
	var view := {
		"shaft_base": _depot if _shaft.is_empty() else _shaft[0],
		"tick": _tick, "workers": poses, "food": food, "nursery": _nursery.read_view(), "nursery_cell": _nursery_cell,
		"depot": _depot, "shared": _shared, "delivered": _delivered, "opened": progress,
		"loose": _loose, "shaft": _shaft.size(), "mark": _shaft[progress] if _marked else Terrain.NO_CELL,
		"behavior": _behavior.mode, "morphology": _future_body.mode, "earthworks": earth,
	}
	if _founding != null:
		var observation := _founding.observe()
		var stages: Array[String] = []
		for child: Dictionary in observation.brood:
			stages.append(child.stage)
		view.nursery.stages = stages
		view.nursery.grown = _founding.born + int(stages.count("callow"))
		view["founding"] = observation
		view.nursery_cell = _founding.queen_cell() if _founding.seal_at < 0 else _nursery_cell
	return view


func read_trails() -> Dictionary:
	return _trail.read_values()


func read_geometry(after: int) -> Dictionary:
	var blocks: Array[Dictionary] = []
	for block: Vector3i in _terrain.changed_blocks(after):
		blocks.append(_terrain.read_block(block))
	return {"size": _terrain.dimensions(), "revision": _terrain.revision(), "blocks": blocks, "surface_exit": _terrain.surface_exit(), "cell_size": _terrain.cell_size(), "section_depth": Founding.DEPTH if _founding != null else -1}


func capture_snapshot() -> Snapshot:
	return Checkpoint.capture(capture())


static func restore_snapshot(earthworks: Earthworks, snapshot: Snapshot) -> RefCounted:
	return restore(earthworks, Checkpoint.reconstruct(snapshot))


func _restore_excavations(opened: Array) -> bool:
	if _founding == null:
		if opened.size() > _shaft.size():
			return false
		for index: int in opened.size():
			if opened[index] != _shaft[index] or not _terrain.excavate(_shaft_stand(index), _shaft[index]):
				return false
		return true
	if _founding.site >= 0:
		_set_founder_interior()
	var initial := _founding.dug
	var primary := initial + int(_founding.reopened)
	if opened.size() < primary or opened.size() > primary + (_shaft.size() if _founding.reopened else 0):
		return false
	for index: int in initial:
		var cell := _founding.dig_cell(index)
		if opened[index] != cell or not _terrain.excavate(_founding.dig_stand(index), cell):
			return false
	var plug := _founding.mouth()
	var stand := plug + Vector3i.DOWN
	if _founding.seal_at >= 0 and not _terrain.close_foundation_exit(stand):
		return false
	if _founding.reopened and (opened[initial] != plug or not _terrain.excavate(stand, plug)):
		return false
	for index: int in range(primary, opened.size()):
		var expansion := index - primary
		if opened[index] != _shaft[expansion] or not _terrain.excavate(_shaft_stand(expansion), _shaft[expansion]):
			return false
	var from := _founding.queen_cell()
	var to := Vector3i(_founding.queen.target_x, _founding.queen.target_y, Founding.DEPTH)
	return _terrain.is_air(from) and _terrain.is_air(to) and (from == to or _terrain.movement_support(from, to) != Vector3i.ZERO)


func capture() -> Dictionary:
	var workers: Array[Dictionary] = []
	for worker: Worker in _workers:
		workers.append(worker.capture())
	var stock: Array[int] = []
	for cell: Vector3i in _sources:
		stock.append(_sources[cell].stock())
	var opened := _terrain.openings()
	for cell: Vector3i in _earthworks.opened_cells():
		opened.erase(cell)
	var state := {
		"schema": _schema, "tick": _tick, "random": _random.state, "marked": _marked,
		"opened": opened, "loose": _loose, "shared": _shared, "delivered": _delivered,
		"behavior": _behavior.mode, "morphology": _future_body.mode, "trails": _trail.read_values(),
		"stock": stock, "nursery": _nursery.capture(), "workers": workers,
	}
	if _founding != null:
		state["founding"] = _founding.capture()
		state["earthworks"] = _earthworks.capture()
	return state


static func restore(earthworks: Earthworks, data: Dictionary) -> RefCounted:
	if not data.get("schema") is int or data.schema not in [
		Terrain.DEEP_LAYOUT, Terrain.GALLERIES_LAYOUT, Terrain.CHAMBERS_LAYOUT, Terrain.SURFACE_LAYOUT,
		Terrain.CONNECTED_LAYOUT, SAVE_SCHEMA, Terrain.FOUNDING_LAYOUT,
	]:
		return null
	if not data.get("random") is int or not data.get("marked") is bool:
		return null
	for key: String in ["tick", "loose", "shared", "delivered", "behavior"]:
		if not data.get(key) is int or data[key] < 0:
			return null
	if not BehaviorProfile.accepts(data.behavior) or not BodyDesign.accepts(data.get("morphology")):
		return null
	var world := new(earthworks, 42, 0, data.schema)
	if (
		not data.get("opened") is Array or data.loose > data.opened.size()
		or not data.get("trails") is Dictionary or not data.get("nursery") is Dictionary
		or not data.get("stock") is Array or data.stock.size() != world._sources.size()
		or not data.get("workers") is Array or data.workers.size() > MAX_WORKERS
	):
		return null
	var founding := world._founding
	var founding_state: Founding.State = Founding.State.from_record(data.get("founding")) if founding != null else null
	if founding != null and not founding.restore(founding_state, data.tick, data.workers.size()):
		return null
	if founding == null and data.has("founding"):
		return null
	if not world._restore_excavations(data.opened) or (data.marked and (world._shaft_progress() >= world._shaft.size() or (founding != null and not founding.reopened))):
		return null
	if data.has("earthworks"):
		if founding == null or (not founding.reopened and data.earthworks.values().any(func(entries: Array) -> bool: return not entries.is_empty())):
			return null
		if not world._earthworks.restore_terrain(data.earthworks, world._terrain, world._depot):
			return null
	var nursery: Nursery = Nursery.restore(data.nursery)
	if nursery == null or not world._trail.restore(data.trails, world._terrain):
		return null
	world._nursery = nursery
	var carried := 0
	var identities: Dictionary[int, bool] = {}
	for record: Variant in data.workers:
		if not record is Dictionary:
			return null
		var worker := Worker.restore(record, world._terrain, world._depot)
		if worker == null or worker.slot != world._workers.size() or identities.has(worker.ant.id):
			return null
		if founding == null and (
			worker.ant.body.was_raised() or worker.seeks_protein
			or (worker.ant.id != worker.slot and not nursery.recognizes_adult(worker.ant.id))
		):
			return null
		identities[worker.ant.id] = true
		carried += int(record.cargo == Worker.EARTH)
		world._workers.append(worker)
	var worker_excavations: int = data.opened.size()
	if founding != null:
		if not founding.accepts_workers(world._workers):
			return null
		worker_excavations -= founding.dug
	if data.has("earthworks") and not world._earthworks.restore_loads(data.earthworks, world._terrain, world._workers, world._depot):
		return null
	if data.loose + carried != worker_excavations:
		return null
	var source_cells := world._sources.keys()
	for index: int in data.stock.size():
		if not data.stock[index] is int or data.stock[index] < 0 or data.stock[index] > FoodStock.CAPACITY:
			return null
		world._sources[source_cells[index]].restore_stock(data.stock[index])
	world._tick = data.tick
	world._random.state = data.random
	world._marked = data.marked and founding == null
	world._loose = data.loose
	world._shared = data.shared
	world._delivered = data.delivered
	world._behavior = BehaviorProfile.new(data.behavior)
	world._future_body = BodyDesign.new(data.morphology)
	return world
