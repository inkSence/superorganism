extends "res://src/domain/colony/food_stock.gd"

var kind: Kind
var cell: Vector2i


func _init(
	location: Vector2i, initial_stock: int = CAPACITY, renewal_interval: int = RENEWAL_INTERVAL,
	food_kind: Kind = Kind.HONEYDEW
) -> void:
	super(initial_stock, renewal_interval)
	cell = location
	kind = food_kind


func read_view() -> Dictionary:
	return {"cell": cell, "stock": _stock, "initial_stock": _initial_stock, "finite": _renewal_interval == 0,
		"kind": ["honeydew", "nectar", "insect"][kind]}
