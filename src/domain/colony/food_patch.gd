extends RefCounted

const CAPACITY := 30
const RENEWAL_INTERVAL := 18

var cell: Vector2i
var _stock: int


func _init(location: Vector2i, initial_stock: int = CAPACITY) -> void:
	cell = location
	_stock = clampi(initial_stock, 0, CAPACITY)


func harvest(capacity: int) -> int:
	var amount := clampi(capacity, 0, _stock)
	_stock -= amount
	return amount


func regrow(tick: int) -> void:
	if tick % RENEWAL_INTERVAL == 0 and _stock < CAPACITY:
		_stock += 1


func stock() -> int:
	return _stock
