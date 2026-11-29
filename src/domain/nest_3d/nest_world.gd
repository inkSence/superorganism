extends RefCounted

const Terrain = preload("res://src/domain/nest_3d/volume_terrain.gd")
const Worker = preload("res://src/domain/nest_3d/nest_worker.gd")
const Trail = preload("res://src/domain/nest_3d/trail_volume.gd")
const Nursery = preload("res://src/domain/nest_3d/nursery.gd")
const FoodStock = preload("res://src/domain/colony/food_stock.gd")
const BodyDesign = preload("res://src/domain/colony/body_design.gd")

const DEPOT := Vector3i(10, 2, 12)
const NURSERY := Vector3i(12, 2, 12)
const SOURCE_CELLS: Array[Vector3i] = [Vector3i(9, 6, 7), Vector3i(9, 2, 15), Vector3i(7, 6, 7)]
const SHAFT: Array[Vector3i] = [Vector3i(8, 4, 7), Vector3i(8, 5, 7)]
const INITIAL_WORKERS := 22
const MAX_WORKERS := 1000
const SAVE_SCHEMA := 1

var _terrain := Terrain.new()
var _trail := Trail.new()
var _nursery: Nursery = Nursery.new()
var _workers: Array[Worker] = []
var _sources: Array[FoodStock] = [
	FoodStock.new(), FoodStock.new(), FoodStock.new(FoodStock.CAPACITY, 0),
]
var _occupants: Dictionary[Vector3i, Array] = {}
var _walk_cache: Dictionary[Vector3i, Array] = {}
var _random := RandomNumberGenerator.new()
var _future_body := BodyDesign.new(BodyDesign.Mode.LIGHT)
var _behavior := 0
var _tick := 0
var _marked := false
var _loose := 0
var _shared := 0
var _delivered := 0


func _init(seed: int = 42, population: int = INITIAL_WORKERS) -> void:
	_random.seed = seed
	for index: int in clampi(population, 0, MAX_WORKERS):
		_workers.append(Worker.new(index, _future_body, DEPOT))


func set_marked(marked: bool) -> void:
	_marked = marked and _terrain.revision() < SHAFT.size()


func set_behavior(mode: int) -> void:
	if mode >= 0 and mode <= 2:
		_behavior = mode


func set_morphology(mode: int) -> void:
	if BodyDesign.accepts(mode):
		_future_body = BodyDesign.new(mode)


func step() -> void:
	_tick += 1
	_occupants.clear()
	for worker: Worker in _workers:
		if worker.tick() and worker.leaves_trail():
			_trail.deposit(worker.cell)
		if not _occupants.has(worker.cell):
			_occupants[worker.cell] = []
		_occupants[worker.cell].append(worker)
	if _tick % 9 == 0:
		_trail.diffuse(_terrain)
	for source: FoodStock in _sources:
		source.regrow(_tick)
	for worker: Worker in _workers:
		_finish_dig(worker)
		_decide(worker)
	for design: BodyDesign in _nursery.tick(_future_body, MAX_WORKERS - _workers.size()):
		_workers.append(Worker.new(_workers.size(), design, DEPOT))


func _finish_dig(worker: Worker) -> void:
	var target := worker.take_finished_dig()
	if not _marked or target == Terrain.NO_CELL or target != SHAFT[_terrain.revision()]:
		return
	if _terrain.excavate(worker.cell, target):
		worker.lift_earth()
		# Existing paths stay intact at this test site. Recompute the affected edges
		# lazily after the soil face becomes a floor opening.
		_walk_cache.clear()
		if _terrain.revision() == SHAFT.size():
			_marked = false


func _decide(worker: Worker) -> void:
	if not worker.available():
		return
	if worker.cell == DEPOT:
		if worker.is_returning():
			var delivery := worker.take_delivery()
			match delivery.x:
				Worker.EARTH:
					_loose += delivery.y
				FoodStock.Kind.INSECT:
					_nursery.accept_protein(delivery.y)
					_delivered += delivery.y
				FoodStock.Kind.HONEYDEW, FoodStock.Kind.NECTAR:
					_nursery.accept_sugar(delivery.y)
					_delivered += delivery.y
			return
		if worker.needs_nursery_food():
			if _nursery.feed_worker():
				worker.feed_from_nursery()
			else:
				worker.service("rest")
			return
	if worker.can_offer_sugar() and _share_nearby(worker):
		return
	var kind := SOURCE_CELLS.find(worker.cell)
	if kind >= 0 and worker.responds_to_food(kind) and worker.can_collect(_occupants[worker.cell].size() - 1) and _sources[kind].stock() > 0:
		worker.collect(kind, _sources[kind])
		return
	if not _walk_cache.has(worker.cell):
		_walk_cache[worker.cell] = _terrain.neighbors(worker.cell)
	var options: Array[Vector3i] = _walk_cache[worker.cell]
	var stimulus := _sense_target(worker)
	if worker.wants_to_mine() and _marked and stimulus == worker.cell:
		worker.dig(SHAFT[_terrain.revision()])
		return
	var next := _step_toward(worker.cell, stimulus, options)
	var scents := PackedFloat32Array()
	var crowd := PackedFloat32Array()
	for neighbor: Vector3i in options:
		scents.append(_trail.at(neighbor))
		crowd.append(float(_occupants.get(neighbor, []).size()))
	worker.move(options, scents, crowd, next, _behavior, _random, _terrain)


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
	if _marked and worker.wants_to_mine():
		var stand := SHAFT[_terrain.revision()] + Vector3i.DOWN
		if _can_sense(worker.cell, stand, 25):
			return stand
	var nearest := Terrain.NO_CELL
	var nearest_distance := 10
	for kind: int in SOURCE_CELLS.size():
		var source := SOURCE_CELLS[kind]
		var distance := (worker.cell - source).length_squared()
		if (
			(distance < nearest_distance or (distance == nearest_distance and kind == FoodStock.Kind.INSECT))
			and distance <= 9 and worker.responds_to_food(kind) and _sources[kind].stock() > 0
			and worker.can_collect(_occupants.get(source, []).size()) and _terrain.clear_contact(worker.cell, source)
		):
			nearest = source
			nearest_distance = distance
	return nearest


func _can_sense(from: Vector3i, to: Vector3i, range_squared: int) -> bool:
	return (from - to).length_squared() <= range_squared and _terrain.clear_contact(from, to)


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


func read_view() -> Dictionary:
	var poses: Array[Dictionary] = []
	for worker: Worker in _workers:
		poses.append(worker.read_pose())
	var food: Array[Dictionary] = []
	for index: int in SOURCE_CELLS.size():
		food.append({"cell": SOURCE_CELLS[index], "kind": index, "stock": _sources[index].stock()})
	return {
		"tick": _tick, "workers": poses, "food": food, "nursery": _nursery.read_view(), "nursery_cell": NURSERY,
		"depot": DEPOT, "shared": _shared, "delivered": _delivered, "opened": _terrain.revision(),
		"loose": _loose, "shaft": SHAFT.size(), "mark": SHAFT[_terrain.revision()] if _marked else Terrain.NO_CELL,
		"behavior": _behavior, "morphology": _future_body.mode,
	}


func read_trails() -> Dictionary:
	return _trail.read_values()


func read_geometry(after: int) -> Dictionary:
	var blocks: Array[Dictionary] = []
	for block: Vector3i in _terrain.changed_blocks(after):
		blocks.append(_terrain.read_block(block))
	return {"size": Terrain.SIZE, "revision": _terrain.revision(), "blocks": blocks}


func capture() -> Dictionary:
	var workers: Array[Dictionary] = []
	for worker: Worker in _workers:
		workers.append(worker.capture())
	var stock: Array[int] = []
	for source: FoodStock in _sources:
		stock.append(source.stock())
	return {
		"schema": SAVE_SCHEMA, "tick": _tick, "random": _random.state, "marked": _marked,
		"opened": _terrain.openings(), "loose": _loose, "shared": _shared, "delivered": _delivered,
		"behavior": _behavior, "morphology": _future_body.mode, "trails": _trail.read_values(),
		"stock": stock, "nursery": _nursery.capture(), "workers": workers,
	}


static func restore(data: Dictionary) -> RefCounted:
	if data.get("schema") != SAVE_SCHEMA or not data.get("random") is int or not data.get("marked") is bool:
		return null
	for key: String in ["tick", "loose", "shared", "delivered", "behavior"]:
		if not data.get(key) is int or data[key] < 0:
			return null
	if data.behavior > 2 or not BodyDesign.accepts(data.get("morphology")):
		return null
	if (
		not data.get("opened") is Array or data.opened.size() > SHAFT.size()
		or data.loose > data.opened.size() or (data.marked and data.opened.size() == SHAFT.size())
		or not data.get("trails") is Dictionary or not data.get("nursery") is Dictionary
		or not data.get("stock") is Array or data.stock.size() != SOURCE_CELLS.size()
		or not data.get("workers") is Array or data.workers.size() > MAX_WORKERS
	):
		return null
	var world := new(42, 0)
	for index: int in data.opened.size():
		if data.opened[index] != SHAFT[index] or not world._terrain.excavate(SHAFT[index] + Vector3i.DOWN, SHAFT[index]):
			return null
	var nursery: Nursery = Nursery.restore(data.nursery)
	if nursery == null or not world._trail.restore(data.trails, world._terrain):
		return null
	world._nursery = nursery
	var carried := 0
	for record: Variant in data.workers:
		if not record is Dictionary:
			return null
		var worker := Worker.restore(record, world._terrain, DEPOT)
		if worker == null or worker.id != world._workers.size():
			return null
		carried += int(worker.carries_earth())
		world._workers.append(worker)
	if data.loose + carried != data.opened.size():
		return null
	for index: int in data.stock.size():
		if not data.stock[index] is int or data.stock[index] < 0 or data.stock[index] > FoodStock.CAPACITY:
			return null
		world._sources[index].restore_stock(data.stock[index])
	world._tick = data.tick
	world._random.state = data.random
	world._marked = data.marked
	world._loose = data.loose
	world._shared = data.shared
	world._delivered = data.delivered
	world._behavior = data.behavior
	world._future_body = BodyDesign.new(data.morphology)
	return world
