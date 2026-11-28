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
		var heading := Vector2(option)
		var antenna_base := worker.position + heading * 0.78
		var offset := heading.orthogonal() * 0.36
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


func density(cell: Vector2i) -> int:
	return _occupancy[cell].size() if _occupancy.has(cell) else 0


func can_approach_food(cell: Vector2i) -> bool:
	return density(cell) <= CROWD_LIMIT


func contacts(worker: NaturalWorker) -> Array[NaturalWorker]:
	var found: Array[NaturalWorker] = []
	var center := Vector2i(worker.position.round())
	var reach_squared := NaturalWorker.CONTACT_RANGE * NaturalWorker.CONTACT_RANGE
	for y in range(-1, 2):
		for x in range(-1, 2):
			for other: NaturalWorker in _occupancy.get(center + Vector2i(x, y), []):
				if other != worker and worker.position.distance_squared_to(other.position) <= reach_squared:
					found.append(other)
	return found


func in_chamber(cell: Vector2i) -> bool:
	var chamber_width := 8 if _terrain.fine else 4
	return cell.y >= _terrain.nest.y and absi(cell.x - _terrain.nest.x) <= chamber_width


func _sample(point: Vector2) -> float:
	var corner := Vector2i(point.floor())
	var weight := point - Vector2(corner)
	var top := lerpf(_concentration(corner), _concentration(corner + Vector2i.RIGHT), weight.x)
	var bottom := lerpf(
		_concentration(corner + Vector2i.DOWN), _concentration(corner + Vector2i.ONE), weight.x
	)
	return lerpf(top, bottom, weight.y)


func _concentration(cell: Vector2i) -> float:
	if not _terrain.contains(cell):
		return 0.0
	return _field[_terrain.index_of(cell)]
