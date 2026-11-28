extends RefCounted

enum Kind { HONEYDEW, NECTAR, INSECT }

const CAPACITY := 30
const RENEWAL_INTERVAL := 18

var kind: Kind
var cell: Vector2i
var _stock: int
var _initial_stock: int
var _renewal_interval: int


func _init(
	location: Vector2i, initial_stock: int = CAPACITY, renewal_interval: int = RENEWAL_INTERVAL,
	food_kind: Kind = Kind.HONEYDEW
) -> void:
	cell = location
	kind = food_kind
	_initial_stock = clampi(initial_stock, 0, CAPACITY)
	_stock = _initial_stock
	_renewal_interval = renewal_interval


func harvest(capacity: int) -> int:
	var amount := clampi(capacity, 0, _stock)
	_stock -= amount
	return amount


func regrow(tick: int) -> void:
	if _renewal_interval > 0 and tick % _renewal_interval == 0 and _stock < CAPACITY:
		_stock += 1


func stock() -> int:
	return _stock


func is_exhausted() -> bool:
	return _renewal_interval == 0 and _stock == 0


func restore_stock(amount: int) -> void:
	assert(amount >= 0 and amount <= (_initial_stock if _renewal_interval == 0 else CAPACITY))
	_stock = amount


func read_view() -> Dictionary:
	return {"cell": cell, "stock": _stock, "initial_stock": _initial_stock, "finite": _renewal_interval == 0,
		"kind": ["honeydew", "nectar", "insect"][kind]}
