extends RefCounted

enum Mode { LIGHT, CARRIER }

var mode: int
var capacity: int
var energy_cost: float
var movement_interval: int
var brood_cost: int
var development_ticks: int


func _init(selected: int) -> void:
	mode = selected
	var carrier := mode == Mode.CARRIER
	capacity = 2 if carrier else 1
	energy_cost = 0.00155 if carrier else 0.0011
	movement_interval = 2 if carrier else 1
	brood_cost = 7 if carrier else 5
	development_ticks = 104 if carrier else 76


static func accepts(value: Variant) -> bool:
	return typeof(value) == TYPE_INT and value >= Mode.LIGHT and value <= Mode.CARRIER
