extends RefCounted

const FoodStock = preload("res://src/domain/foraging/food_stock.gd")

var kind: FoodStock.Kind:
	get: return _kind
var column: int:
	get: return _column
var height: int:
	get: return _height
var depth: int:
	get: return _depth

var _kind: FoodStock.Kind
var _column: int
var _height: int
var _depth: int
var _stock: FoodStock


func _init(food_kind: FoodStock.Kind, x: int, y: int, z: int) -> void:
	_kind = food_kind
	_column = x
	_height = y
	_depth = z
	_stock = FoodStock.new(FoodStock.CAPACITY, 0 if _kind == FoodStock.Kind.INSECT else FoodStock.RENEWAL_INTERVAL)


func harvest(capacity: int) -> int:
	return _stock.harvest(capacity)


func is_at(x: int, y: int, z: int) -> bool:
	return _column == x and _height == y and _depth == z


func regrow(tick: int) -> void:
	_stock.regrow(tick)


func stock() -> int:
	return _stock.stock()


func restore_stock(amount: int) -> void:
	_stock.restore_stock(amount)
