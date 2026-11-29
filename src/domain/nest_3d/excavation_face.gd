extends RefCounted

const Soil = preload("res://src/domain/nest_3d/soil.gd")
const SoilPortion = preload("res://src/domain/nest_3d/soil_portion.gd")

var removed: int:
	get: return _removed
var loose: int:
	get: return _loose

var _removed: int
var _loose: int


func _init(removed_mass: int = 0, loose_mass: int = 0) -> void:
	assert(accepts(removed_mass, loose_mass))
	_removed = removed_mass
	_loose = loose_mass


func cut(amount: int) -> void:
	assert(_loose == 0 and amount > 0 and amount <= remaining())
	_removed += amount
	_loose += amount


func remaining() -> int:
	return Soil.CELL_MASS - _removed


func take_loose(kind: int, capacity: int) -> SoilPortion:
	var amount := mini(_loose, capacity)
	if amount <= 0:
		return null
	_loose -= amount
	return SoilPortion.new(kind, amount)


static func accepts(removed_mass: int, loose_mass: int) -> bool:
	return removed_mass >= 0 and removed_mass <= Soil.CELL_MASS and loose_mass >= 0 and loose_mass <= removed_mass
