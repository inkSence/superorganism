extends RefCounted

const SIZE := Vector2i(48, 24)
const SURFACE_Y := 6
const NEST := Vector2i(24, 16)
const FOOD_CELLS: Array[Vector2i] = [Vector2i(11, SURFACE_Y), Vector2i(37, SURFACE_Y)]
const DIRECTIONS: Array[Vector2i] = [Vector2i.UP, Vector2i.RIGHT, Vector2i.DOWN, Vector2i.LEFT]
const FINE_CENTERS: Array[int] = [48, 48, 47, 46, 45, 44, 44, 45, 46, 47, 48, 49, 50, 50, 49, 48, 48]
const FINE_BRANCH_CENTERS: Array[int] = [64, 64, 63, 62, 61, 60, 59, 58, 57, 56, 55, 54, 53, 52, 51, 50, 49]

var _walkable := PackedByteArray()
var _original_walkable := PackedByteArray()
var size: Vector2i
var surface_y: int
var nest: Vector2i
var fine: bool


func _init(use_fine: bool = false) -> void:
	fine = use_fine
	size = Vector2i(96, 48) if fine else SIZE
	surface_y = 12 if fine else SURFACE_Y
	nest = Vector2i(48, 32) if fine else NEST
	_walkable.resize(size.x * size.y)
	for y in range(size.y):
		for x in range(size.x):
			var cell := Vector2i(x, y)
			if _fine_contains(cell) if fine else _legacy_contains(cell):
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
	if cell.y == surface_y:
		return true
	# Each successive center differs by at most one cell, keeping the bend
	# connected with cardinal movement while providing a wider passage.
	if cell.y > surface_y and cell.y < 30:
		var row := cell.y - surface_y - 1
		return absi(cell.x - FINE_CENTERS[row]) <= 1 or absi(cell.x - FINE_BRANCH_CENTERS[row]) <= 1
	if cell.y == 30:
		return cell.x >= 45 and cell.x <= 51
	if cell.y == 31 or cell.y == 32:
		return cell.x >= 44 and cell.x <= 52
	return false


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
		if contains(cell + direction):
			directions.append(direction)
	return directions


func index_of(cell: Vector2i) -> int:
	return cell.x + cell.y * size.x


func read_walkable() -> PackedByteArray:
	return _walkable.duplicate()
