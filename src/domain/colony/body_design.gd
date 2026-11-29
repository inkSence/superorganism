extends RefCounted

enum Mode { LIGHT, CARRIER }

var mode: int:
	get: return _mode
var capacity: int:
	get: return 2 if _mode == Mode.CARRIER else 1
var energy_cost: float:
	get: return 0.00155 if _mode == Mode.CARRIER else 0.0011
var brood_cost: int:
	get: return 7 if _mode == Mode.CARRIER else 5
var development_ticks: int:
	get: return 104 if _mode == Mode.CARRIER else 76

var _mode: Mode


func _init(selected: int) -> void:
	assert(accepts(selected))
	_mode = selected as Mode


static func accepts(value: Variant) -> bool:
	return typeof(value) == TYPE_INT and value >= Mode.LIGHT and value <= Mode.CARRIER
