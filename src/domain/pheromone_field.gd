extends RefCounted

const DIRECTIONS: Array[Vector2i] = [Vector2i.UP, Vector2i.RIGHT, Vector2i.DOWN, Vector2i.LEFT]
const RETENTION := 0.97
const DEPOSIT := 0.15

var _bounds: Rect2i
var _concentrations := PackedFloat32Array()


func _init(bounds: Rect2i) -> void:
	assert(bounds.size.x > 0 and bounds.size.y > 0)
	_bounds = bounds
	_concentrations.resize(_bounds.get_area())


func stronger_direction_from(cell: Vector2i) -> Vector2i:
	var strongest: float = _concentrations[_index_of(cell)]
	var direction := Vector2i.ZERO
	for candidate_direction: Vector2i in DIRECTIONS:
		var neighbor: Vector2i = cell + candidate_direction
		if _bounds.has_point(neighbor):
			var concentration: float = _concentrations[_index_of(neighbor)]
			if concentration > strongest:
				strongest = concentration
				direction = candidate_direction
	return direction


func decay() -> void:
	for index: int in _concentrations.size():
		_concentrations[index] *= RETENTION


func receive_trail(cell: Vector2i) -> void:
	var index := _index_of(cell)
	_concentrations[index] = minf(1.0, _concentrations[index] + DEPOSIT)


func read_concentrations() -> PackedFloat32Array:
	return _concentrations.duplicate()


func _index_of(cell: Vector2i) -> int:
	assert(_bounds.has_point(cell))
	var relative_cell: Vector2i = cell - _bounds.position
	return relative_cell.y * _bounds.size.x + relative_cell.x
