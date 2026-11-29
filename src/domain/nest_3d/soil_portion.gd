extends RefCounted

const Soil = preload("res://src/domain/nest_3d/soil.gd")

var kind: int:
	get: return _kind
var mass: int:
	get: return _mass

var _kind: int
var _mass: int


func _init(material: int, amount: int) -> void:
	assert(material in Soil.KINDS and amount > 0 and amount <= Soil.CELL_MASS)
	_kind = material
	_mass = amount
