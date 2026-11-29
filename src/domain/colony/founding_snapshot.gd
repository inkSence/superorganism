extends RefCounted

const COUNTERS := [
	"site", "dug", "seal_at", "loose_surface", "first_hatch", "first_worker", "first_food",
	"born", "next_egg", "next_id", "working_brood", "worker_partner", "temperature",
]
const QUEEN_VALUES := [
	"energy", "fat", "muscle", "protein", "water", "support", "hygiene", "x", "y",
	"target_x", "target_y", "heading_x", "heading_y", "wait", "duration", "brood_target",
]
const CHILD_VALUES := ["id", "body", "location", "development", "nutrition", "care"]

var counters: Dictionary[String, int]
var queen: Dictionary[String, int]
var queen_action: String
var queen_earth: bool
var reopened: bool
var children: Array[Dictionary]


func to_record() -> Dictionary:
	return {
		"counters": counters.duplicate(), "queen": queen.duplicate(),
		"queen_action": queen_action, "queen_earth": queen_earth, "reopened": reopened,
		"children": children.duplicate(true),
	}


static func from_record(record: Variant) -> RefCounted:
	if not record is Dictionary or not record.get("queen_action") is String:
		return null
	if not record.get("queen_earth") is bool or not record.get("reopened") is bool:
		return null
	var state := new()
	if not _read_values(record.get("counters"), COUNTERS, state.counters):
		return null
	if not _read_values(record.get("queen"), QUEEN_VALUES, state.queen):
		return null
	state.queen_action = record.queen_action
	state.queen_earth = record.queen_earth
	state.reopened = record.reopened
	if not record.get("children") is Array or record.children.size() > 8:
		return null
	for entry: Variant in record.children:
		var child: Dictionary[String, int] = {}
		if not _read_values(entry, CHILD_VALUES, child):
			return null
		state.children.append(child)
	return state


static func _read_values(record: Variant, keys: Array, destination: Dictionary[String, int]) -> bool:
	if not record is Dictionary:
		return false
	for key: String in keys:
		var value: Variant = record.get(key)
		if not _is_integer(value):
			return false
		destination[key] = int(value)
	return true


static func _is_integer(value: Variant) -> bool:
	return (value is int or value is float) and absf(value) <= 9007199254740991 and floorf(value) == value
