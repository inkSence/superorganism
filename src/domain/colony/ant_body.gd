extends RefCounted

const BodyDesign = preload("res://src/domain/colony/body_design.gd")

const MIN_RAISED_SIZE := 790
const MAX_RAISED_SIZE := 1230

var design: BodyDesign:
	get: return _design
var size_per_mille: int:
	get: return _size_per_mille

var _design: BodyDesign
var _size_per_mille: int


func _init(body_design: BodyDesign = null, raised_size: int = 0) -> void:
	assert(raised_size == 0 or accepts_raised_size(raised_size))
	_design = body_design
	_size_per_mille = raised_size


func completed_growth(raised_size: int) -> RefCounted:
	assert(not was_raised() and accepts_raised_size(raised_size))
	return new(_design, raised_size)


func was_raised() -> bool:
	return _size_per_mille != 0


func scale() -> float:
	return _size_per_mille / 1000.0 if was_raised() else 1.0


func soil_carry_capacity() -> int:
	return clampi(roundi(_design.capacity * 1.5 * scale()), 1, 3)


func soil_cut_capacity(resistance: int) -> int:
	var margin := 5 + roundi((1.0 + _design.capacity) * scale()) - resistance
	return mini(soil_carry_capacity(), maxi(0, margin + 1))


func soil_cut_duration(resistance: int) -> int:
	return maxi(5, 5 + resistance * 2 - soil_carry_capacity() * 2)


func soil_cut_energy_cost(amount: int, resistance: int) -> float:
	return _design.energy_cost * amount * resistance * 4.0


static func accepts_raised_size(size: int) -> bool:
	return size >= MIN_RAISED_SIZE and size <= MAX_RAISED_SIZE
