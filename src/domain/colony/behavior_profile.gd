extends RefCounted

enum Mode { BALANCED, EXPLORE, FOLLOW_TRAIL }

var mode: Mode:
	get: return _mode
var learned_route_bonus: float:
	get: return _learned_route_bonus

var _mode: Mode
var _trail_weight: float
var _learned_route_bonus: float


func _init(selected: int = Mode.BALANCED) -> void:
	assert(accepts(selected))
	_mode = selected as Mode
	match _mode:
		Mode.EXPLORE:
			_trail_weight = 0.25
			_learned_route_bonus = 0.5
		Mode.FOLLOW_TRAIL:
			_trail_weight = 1.8
			_learned_route_bonus = 1.35
		_:
			_trail_weight = 0.85
			_learned_route_bonus = 1.35


func trail_response(scouting: bool) -> float:
	return _trail_weight * (0.25 if scouting else 1.0)


static func accepts(value: Variant) -> bool:
	return value is int and value >= Mode.BALANCED and value <= Mode.FOLLOW_TRAIL
