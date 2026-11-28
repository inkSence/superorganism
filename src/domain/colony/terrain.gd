extends RefCounted

const SIZE := Vector2i(48, 24)
const SURFACE_Y := 6
const NEST := Vector2i(24, 16)
const FOOD_CELLS: Array[Vector2i] = [Vector2i(11, SURFACE_Y), Vector2i(37, SURFACE_Y)]
const DIRECTIONS: Array[Vector2i] = [Vector2i.UP, Vector2i.RIGHT, Vector2i.DOWN, Vector2i.LEFT]

var _walkable := PackedByteArray()


func _init() -> void:
	_walkable.resize(SIZE.x * SIZE.y)
	for y in range(SIZE.y):
		for x in range(SIZE.x):
			var cell := Vector2i(x, y)
			if contains(cell):
				_walkable[index_of(cell)] = 1


func contains(cell: Vector2i) -> bool:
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
	return cell.x + cell.y * SIZE.x


func read_walkable() -> PackedByteArray:
	return _walkable.duplicate()
