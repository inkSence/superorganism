extends RefCounted

const FoodStock = preload("res://src/domain/foraging/food_stock.gd")

var kind: FoodStock.Kind:
	get: return _kind
var units: int:
	get: return _units

var _kind: FoodStock.Kind
var _units: int


func _init(food_kind: FoodStock.Kind, amount: int, carrying_capacity: int) -> void:
	assert(food_kind in FoodStock.Kind.values())
	assert(amount > 0 and amount <= capacity_for(carrying_capacity, food_kind))
	_kind = food_kind
	_units = amount


static func capacity_for(carrying_capacity: int, food_kind: int) -> int:
	return carrying_capacity + int(food_kind != FoodStock.Kind.INSECT)


func is_liquid() -> bool:
	return _kind == FoodStock.Kind.HONEYDEW or _kind == FoodStock.Kind.NECTAR


func give_unit() -> void:
	assert(_units > 0)
	_units -= 1
