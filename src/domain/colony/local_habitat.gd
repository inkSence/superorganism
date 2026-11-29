extends RefCounted

const Terrain = preload("res://src/domain/colony/terrain.gd")
const FoodPatch = preload("res://src/domain/colony/food_patch.gd")
const Worker = preload("res://src/domain/colony/worker.gd")
const NaturalWorker = preload("res://src/domain/colony/natural_worker.gd")
const CROWD_LIMIT := 4

var _terrain: Terrain
var _sources: Array[FoodPatch]
var _field: PackedFloat32Array
var _occupancy: Dictionary[Vector2i, Array] = {}


func _init(terrain: Terrain, sources: Array[FoodPatch], field: PackedFloat32Array) -> void:
	_terrain = terrain
	_sources = sources
	_field = field


func index_workers(workers: Array[Worker]) -> void:
	_occupancy.clear()
	for entry: Worker in workers:
		var worker: NaturalWorker = entry
		var tile := Vector2i(worker.position.round())
		if not _occupancy.has(tile):
			_occupancy[tile] = []
		_occupancy[tile].append(worker)


func sense(worker: NaturalWorker, tick: int = 0) -> Dictionary:
	var options := _terrain.neighbors_from(worker.cell)
	var left := PackedFloat32Array()
	var right := PackedFloat32Array()
	var crowd := PackedInt32Array()
	var food_direction := Vector2i.ZERO
	for option: Vector2i in options:
		var next := worker.cell + option
		var heading := Vector2(option).normalized() if _terrain.micro else Vector2(option)
		var antenna_scale := float(_terrain.resolution) if _terrain.micro else 1.0
		var antenna_base := worker.position + heading * 0.78 * antenna_scale
		var offset := heading.orthogonal() * 0.36 * antenna_scale
		left.append(_sample(antenna_base - offset))
		right.append(_sample(antenna_base + offset))
		var nearby := density(next)
		crowd.append(nearby)
		var food := food_at(next)
		if (
			food != null and food.stock() > 0 and nearby < CROWD_LIMIT
			and (food.kind != FoodPatch.Kind.INSECT or worker.responds_to_protein(tick))
		):
			food_direction = option
	if _terrain.micro:
		food_direction = _nearby_food_direction(worker, tick)
	return {
		"directions": options, "left": left, "right": right, "crowd": crowd,
		"food_direction": food_direction, "at_nest": in_chamber(worker.cell),
		"crowd_here": maxi(0, density(Vector2i(worker.position.round())) - 1),
	}


func food_at(cell: Vector2i) -> FoodPatch:
	for source: FoodPatch in _sources:
		if source.cell == cell:
			return source
	return null


func reachable_food(worker: NaturalWorker) -> FoodPatch:
	for source: FoodPatch in _sources:
		if worker.reaches_food(source.cell):
			return source
	return null


func density(cell: Vector2i) -> int:
	return _occupancy[cell].size() if _occupancy.has(cell) else 0


func can_approach_food(cell: Vector2i) -> bool:
	return _food_density(cell) <= CROWD_LIMIT


func _food_density(cell: Vector2i) -> int:
	if not _terrain.micro:
		return density(cell)
	var nearby := 0
	for y in range(-1, 2):
		for x in range(-1, 2):
			for worker: NaturalWorker in _occupancy.get(cell + Vector2i(x, y), []):
				if worker.reaches_food(cell):
					nearby += 1
	return nearby


func contacts(worker: NaturalWorker) -> Array[NaturalWorker]:
	var found: Array[NaturalWorker] = []
	var center := Vector2i(worker.position.round())
	var reach := worker.contact_range()
	var reach_squared := reach * reach
	var radius := ceili(reach) if _terrain.micro else 1
	for y in range(-radius, radius + 1):
		for x in range(-radius, radius + 1):
			for other: NaturalWorker in _occupancy.get(center + Vector2i(x, y), []):
				if other != worker and worker.position.distance_squared_to(other.position) <= reach_squared:
					found.append(other)
	return found


func in_chamber(cell: Vector2i) -> bool:
	var chamber_width := 16 if _terrain.micro else (8 if _terrain.fine else 4)
	return cell.y >= _terrain.nest.y and absi(cell.x - _terrain.nest.x) <= chamber_width


func _sample(point: Vector2) -> float:
	if _terrain.micro:
		point /= float(_terrain.resolution)
	var corner := Vector2i(point.floor())
	var weight := point - Vector2(corner)
	var top := lerpf(_concentration(corner), _concentration(corner + Vector2i.RIGHT), weight.x)
	var bottom := lerpf(
		_concentration(corner + Vector2i.DOWN), _concentration(corner + Vector2i.ONE), weight.x
	)
	return lerpf(top, bottom, weight.y)


func _concentration(cell: Vector2i) -> float:
	if _terrain.micro:
		var size: Vector2i = _terrain.trail_size()
		if cell.x < 0 or cell.y < 0 or cell.x >= size.x or cell.y >= size.y:
			return 0.0
		return _field[_terrain.trail_index_of(cell * _terrain.resolution)]
	if not _terrain.contains(cell):
		return 0.0
	return _field[_terrain.index_of(cell)]


func _nearby_food_direction(worker: NaturalWorker, tick: int) -> Vector2i:
	# Search only a short local neighborhood and follow walkable steps to food.
	var candidates: Dictionary = {}
	for source: FoodPatch in _sources:
		if (source.stock() > 0 and worker.cell.distance_squared_to(source.cell) <= 16
			and _food_density(source.cell) < CROWD_LIMIT
			and (source.kind != FoodPatch.Kind.INSECT or worker.responds_to_protein(tick))):
			candidates[source.cell] = true
	if candidates.is_empty():
		return Vector2i.ZERO
	var queue: Array[Vector2i] = [worker.cell]
	var first: Dictionary = {worker.cell: Vector2i.ZERO}
	var cursor := 0
	while cursor < queue.size():
		var current := queue[cursor]
		cursor += 1
		if candidates.has(current):
			return first[current]
		for direction: Vector2i in _terrain.neighbors_from(current):
			var next := current + direction
			if first.has(next) or worker.cell.distance_squared_to(next) > 16:
				continue
			first[next] = direction if current == worker.cell else first[current]
			queue.append(next)
	return Vector2i.ZERO
