extends RefCounted

const SIZE := Vector2i(48, 24)
const SURFACE_Y := 6
const NEST := Vector2i(24, 16)
const FOOD_CELLS: Array[Vector2i] = [Vector2i(11, SURFACE_Y), Vector2i(37, SURFACE_Y)]
const DIRECTIONS: Array[Vector2i] = [Vector2i.UP, Vector2i.RIGHT, Vector2i.DOWN, Vector2i.LEFT]
const WORKER_RADIUS := 0.92
const FINE_CENTERS: Array[int] = [48, 48, 47, 46, 45, 44, 44, 45, 46, 47, 48, 49, 50, 50, 49, 48, 48]
const FINE_BRANCH_CENTERS: Array[int] = [64, 64, 63, 62, 61, 60, 59, 58, 57, 56, 55, 54, 53, 52, 51, 50, 49]

var _walkable := PackedByteArray()
var _original_walkable := PackedByteArray()
var size: Vector2i
var surface_y: int
var nest: Vector2i
var fine: bool
var micro: bool
var resolution: int


func _init(use_fine: bool = false, use_micro: bool = false) -> void:
	micro = use_micro
	fine = use_fine or micro
	resolution = 4 if micro else 1
	size = Vector2i(96, 48) * resolution if fine else SIZE
	surface_y = 12 * resolution + 1 if micro else (12 if fine else SURFACE_Y)
	nest = Vector2i(48, 32) * resolution + Vector2i.ONE if micro else (Vector2i(48, 32) if fine else NEST)
	_walkable.resize(size.x * size.y)
	for y in range(size.y):
		for x in range(size.x):
			var cell := Vector2i(x, y)
			if _micro_contains(cell) if micro else (_fine_contains(cell) if fine else _legacy_contains(cell)):
				_walkable[index_of(cell)] = 1
	_original_walkable = _walkable.duplicate()


func contains(cell: Vector2i) -> bool:
	if not _inside(cell):
		return false
	return _walkable[index_of(cell)] == 1


func originally_contains(cell: Vector2i) -> bool:
	return _inside(cell) and _original_walkable[index_of(cell)] == 1


func open(cell: Vector2i) -> bool:
	if not _inside(cell) or _walkable[index_of(cell)] == 1:
		return false
	_walkable[index_of(cell)] = 1
	return true


func _inside(cell: Vector2i) -> bool:
	return cell.x >= 0 and cell.x < size.x and cell.y >= 0 and cell.y < size.y


func _fine_contains(cell: Vector2i) -> bool:
	if cell.y == 12:
		return true
	# Each successive center differs by at most one cell, keeping the bend
	# connected with cardinal movement while providing a wider passage.
	if cell.y > 12 and cell.y < 30:
		var row := cell.y - 13
		return absi(cell.x - FINE_CENTERS[row]) <= 1 or absi(cell.x - FINE_BRANCH_CENTERS[row]) <= 1
	if cell.y == 30:
		return cell.x >= 45 and cell.x <= 51
	if cell.y == 31 or cell.y == 32:
		return cell.x >= 44 and cell.x <= 52
	return false


func _micro_contains(cell: Vector2i) -> bool:
	if cell.y >= 48 and cell.y < 52:
		return true
	if cell.y >= 52 and cell.y < 120:
		var position := clampf((float(cell.y) - 53.5) / 4.0, 0.0, 16.0)
		var row := int(floor(position))
		var next := mini(row + 1, 16)
		var fraction := position - float(row)
		var main_center := lerpf(float(FINE_CENTERS[row]), float(FINE_CENTERS[next]), fraction) * 4.0 + 1.5
		var branch_center := lerpf(float(FINE_BRANCH_CENTERS[row]), float(FINE_BRANCH_CENTERS[next]), fraction) * 4.0 + 1.5
		return absf(float(cell.x) - main_center) < 6.0 or absf(float(cell.x) - branch_center) < 6.0
	return _fine_contains(cell / 4)


func _legacy_contains(cell: Vector2i) -> bool:
	if cell.y == SURFACE_Y:
		return cell.x >= 0 and cell.x < SIZE.x
	if cell.x == NEST.x:
		return cell.y > SURFACE_Y and cell.y <= NEST.y
	if cell.y == 10:
		return cell.x >= 18 and cell.x <= 30
	if cell.x == 18 or cell.x == 30:
		return cell.y > SURFACE_Y and cell.y < 10
	return cell.y == NEST.y and cell.x >= 20 and cell.x <= 28


func neighbors_from(cell: Vector2i) -> Array[Vector2i]:
	var directions: Array[Vector2i] = []
	for direction: Vector2i in DIRECTIONS:
		if (_has_body_clearance(cell + direction) if micro else contains(cell + direction)):
			directions.append(direction)
	if micro:
		for diagonal: Vector2i in [Vector2i(-1, -1), Vector2i(1, -1), Vector2i(1, 1), Vector2i(-1, 1)]:
			if _has_body_clearance(cell + diagonal) and _has_body_clearance(cell + Vector2i(diagonal.x, 0)) and _has_body_clearance(cell + Vector2i(0, diagonal.y)):
				directions.append(diagonal)
	return directions


func _has_body_clearance(cell: Vector2i) -> bool:
	if cell.x < 1 or cell.y < 1 or cell.x >= size.x - 1 or cell.y >= size.y - 1:
		return false
	for y in range(cell.y - 1, cell.y + 2):
		var start := (cell.x - 1) + y * size.x
		if _walkable[start] == 0 or _walkable[start + 1] == 0 or _walkable[start + 2] == 0:
			return false
	return true


# A swept square bounds the worker's footprint. Check each solid cell against
# the whole segment so a diagonal cannot clip a corner between ticks.
func segment_is_clear(from: Vector2, to: Vector2, radius: float = WORKER_RADIUS) -> bool:
	var padding := Vector2.ONE * (radius + 0.5)
	var low := Vector2i((from.min(to) - padding).ceil())
	var high := Vector2i((from.max(to) + padding).floor())
	if low.x < 0 or low.y < 0 or high.x >= size.x or high.y >= size.y:
		return false
	var delta := to - from
	for y in range(low.y, high.y + 1):
		for x in range(low.x, high.x + 1):
			var cell := Vector2i(x, y)
			if _walkable[index_of(cell)] == 1:
				continue
			var minimum := Vector2(cell) - padding
			var maximum := Vector2(cell) + padding
			var x_span := _axis_overlap(from.x, delta.x, minimum.x, maximum.x)
			var y_span := _axis_overlap(from.y, delta.y, minimum.y, maximum.y)
			if maxf(0.0, maxf(x_span.x, y_span.x)) <= minf(1.0, minf(x_span.y, y_span.y)):
				return false
	return true


static func _axis_overlap(start: float, delta: float, low: float, high: float) -> Vector2:
	if delta == 0.0:
		return Vector2(-INF, INF) if start >= low and start <= high else Vector2(INF, -INF)
	var first := (low - start) / delta
	var last := (high - start) / delta
	return Vector2(minf(first, last), maxf(first, last))


func trail_size() -> Vector2i:
	return size / resolution


func trail_index_of(cell: Vector2i) -> int:
	var coarse := cell / resolution
	return coarse.x + coarse.y * trail_size().x


func index_of(cell: Vector2i) -> int:
	return cell.x + cell.y * size.x


func read_walkable() -> PackedByteArray:
	return _walkable.duplicate()
