extends RefCounted

var occupants: int:
	get: return _occupants
var free_cells: int:
	get: return _free_cells

var nearby_cutters: int:
	get: return _nearby_cutters

var _occupants: int
var _free_cells: int
var _nearby_cutters: int


func _init(crowd: int, clearance: int, cutters: int) -> void:
	assert(crowd >= 0 and clearance >= 1 and cutters >= 0 and cutters <= crowd)
	_occupants = crowd
	_free_cells = clearance
	_nearby_cutters = mini(cutters, 2)


func pressure() -> int:
	return clampi(3 * (_occupants - 1) - 2 * _free_cells, -12, 12)
