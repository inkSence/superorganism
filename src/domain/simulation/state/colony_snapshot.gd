extends RefCounted

# Transfer values for a complete colony. These contain no engine geometry or live entities.
const FoundingState = preload("res://src/domain/colony/founding_snapshot.gd")
const MAX_SAFE_INTEGER := 9007199254740991
const COLONY_INTS := ["layout", "tick", "loose", "shared", "delivered", "behavior", "morphology"]
const WORKER_INTS := ["id", "ant_id", "body", "size", "cargo", "units", "wait"]
const WORKER_NUMBERS := ["progress", "travel", "energy"]
const WORKER_CELLS := ["cell", "target", "previous", "direction", "support", "dig", "dig_memory"]
const WORKER_PATHS := ["path", "memory", "dig_route"]
const NURSERY_INTS := ["sugar", "protein", "delay", "grown", "next_brood"]
const BROOD_INTS := ["id", "body", "age", "growth"]

class Cell:
	var x: int
	var y: int
	var z: int

	func _init(column: int, height: int, depth: int) -> void:
		x = column
		y = height
		z = depth

	func components() -> Array[int]:
		return [x, y, z]


class WorkerState:
	var id: int
	var ant_id: int
	var body: int
	var size: int
	var seeks_protein: bool
	var cell: Cell
	var target: Cell
	var previous: Cell
	var progress: float
	var travel: float
	var direction: Cell
	var support: Cell
	var energy: float
	var cargo: int
	var units: int
	var returning: bool
	var activity: String
	var wait: int
	var dig: Cell
	var path: Array[Cell]
	var memory: Array[Cell]
	var dig_route: Array[Cell]
	var dig_memory: Cell
	var dig_state: Array[int]


class BroodState:
	var id: int
	var body: int
	var age: int
	var growth: int


class NurseryState:
	var sugar: int
	var protein: int
	var queen: float
	var delay: int
	var grown: int
	var next_brood: int
	var brood: Array[BroodState]


class TrailSample:
	var cell: Cell
	var strength: float


var layout: int
var tick: int
var random: int
var marked: bool
var opened: Array[Cell]
var loose: int
var shared: int
var delivered: int
var behavior: int
var morphology: int
var trails: Array[TrailSample]
var stock: Array[int]
var nursery: NurseryState
var workers: Array[WorkerState]
var founding: FoundingState
var earthworks: Dictionary


func to_record() -> Dictionary:
	var result := _fields(self, COLONY_INTS)
	if founding != null:
		result["founding"] = founding.to_record()
	if not earthworks.is_empty():
		result["earthworks"] = earthworks.duplicate(true)
	result.merge({
		"random": random, "marked": marked, "opened": _path_record(opened),
		"stock": stock.duplicate(), "nursery": _nursery_record(nursery), "workers": [], "trails": [],
	})
	for worker: WorkerState in workers:
		var record := _fields(worker, WORKER_INTS + WORKER_NUMBERS + ["returning", "activity", "seeks_protein"])
		for key: String in WORKER_CELLS:
			record[key] = worker.get(key).components()
		for key: String in WORKER_PATHS:
			record[key] = _path_record(worker.get(key))
		record["dig_state"] = worker.dig_state.duplicate()
		result.workers.append(record)
	for sample: TrailSample in trails:
		result.trails.append({"cell": sample.cell.components(), "strength": sample.strength})
	return result


static func from_record(record: Variant) -> RefCounted:
	if not record is Dictionary or not record.get("random") is int or not record.get("marked") is bool:
		return null
	var snapshot := new()
	if not _read_integers(record, snapshot, COLONY_INTS):
		return null
	snapshot.random = record.random
	snapshot.marked = record.marked
	if record.has("founding"):
		snapshot.founding = FoundingState.from_record(record.founding)
		if snapshot.founding == null:
			return null
	if record.has("earthworks"):
		snapshot.earthworks = _read_earthworks(record.earthworks)
		if snapshot.earthworks.is_empty():
			return null
	if not _read_path(record.get("opened"), snapshot.opened) or not record.get("stock") is Array:
		return null
	for amount: Variant in record.stock:
		if not is_safe_integer(amount):
			return null
		snapshot.stock.append(int(amount))
	snapshot.nursery = _read_nursery(record.get("nursery"))
	if snapshot.nursery == null or not record.get("workers") is Array or not record.get("trails") is Array:
		return null
	for entry: Variant in record.workers:
		var worker := _read_worker(entry)
		if worker == null:
			return null
		snapshot.workers.append(worker)
	for entry: Variant in record.trails:
		if not entry is Dictionary or not _is_number(entry.get("strength")):
			return null
		var sample := TrailSample.new()
		sample.cell = _read_cell(entry.get("cell"))
		if sample.cell == null:
			return null
		sample.strength = float(entry.strength)
		snapshot.trails.append(sample)
	return snapshot


static func _read_earthworks(value: Variant) -> Dictionary:
	if not value is Dictionary:
		return {}
	var widths := {"opened": 3, "faces": 5, "piles": 5, "drops": 5, "jobs": 16}
	var result := {}
	for key: String in widths:
		if not value.get(key) is Array or value[key].size() > 8000:
			return {}
		var entries: Array[Array] = []
		for row: Variant in value[key]:
			if not row is Array or row.size() != widths[key]:
				return {}
			var entry: Array[int] = []
			for number: Variant in row:
				if not is_safe_integer(number) or number < -100000 or number > 100000:
					return {}
				entry.append(int(number))
			entries.append(entry)
		result[key] = entries
	return result


static func is_safe_integer(value: Variant) -> bool:
	if value is int:
		return value >= -MAX_SAFE_INTEGER and value <= MAX_SAFE_INTEGER
	return _is_number(value) and absf(value) <= MAX_SAFE_INTEGER and floorf(value) == value


static func _is_number(value: Variant) -> bool:
	return value is int or (value is float and is_finite(value))


static func _fields(source: RefCounted, keys: Array) -> Dictionary:
	var fields := {}
	for key: String in keys:
		fields[key] = source.get(key)
	return fields


static func _read_integers(record: Dictionary, target: RefCounted, keys: Array) -> bool:
	for key: String in keys:
		var value: Variant = record.get(key)
		if not is_safe_integer(value):
			return false
		target.set(key, int(value))
	return true


static func _read_cell(value: Variant) -> Cell:
	if not value is Array or value.size() != 3:
		return null
	for coordinate: Variant in value:
		if not is_safe_integer(coordinate) or coordinate < -2147483648 or coordinate > 2147483647:
			return null
	return Cell.new(int(value[0]), int(value[1]), int(value[2]))


static func _path_record(path: Array[Cell]) -> Array[Array]:
	var result: Array[Array] = []
	for cell: Cell in path:
		result.append(cell.components())
	return result


static func _read_path(value: Variant, path: Array[Cell]) -> bool:
	if not value is Array:
		return false
	for entry: Variant in value:
		var cell := _read_cell(entry)
		if cell == null:
			return false
		path.append(cell)
	return true


static func _read_worker(record: Variant) -> WorkerState:
	if not record is Dictionary or not record.get("returning") is bool or not record.get("activity") is String or not record.get("seeks_protein") is bool:
		return null
	var worker := WorkerState.new()
	if not _read_integers(record, worker, WORKER_INTS):
		return null
	for key: String in WORKER_NUMBERS:
		var value: Variant = record.get(key)
		if not _is_number(value):
			return null
		worker.set(key, float(value))
	for key: String in WORKER_CELLS:
		var cell := _read_cell(record.get(key, [-1, -1, -1] if key == "dig_memory" else null))
		if cell == null:
			return null
		worker.set(key, cell)
	for key: String in WORKER_PATHS:
		if not _read_path(record.get(key, [] if key == "dig_route" else null), worker.get(key)):
			return null
	var dig_state: Variant = record.get("dig_state", [0, 0, 0, 0])
	if not dig_state is Array or dig_state.size() != 4:
		return null
	for part: Variant in dig_state:
		if not is_safe_integer(part):
			return null
		worker.dig_state.append(int(part))
	worker.returning = record.returning
	worker.activity = record.activity
	worker.seeks_protein = record.seeks_protein
	return worker


static func _nursery_record(nursery_state: NurseryState) -> Dictionary:
	var result := _fields(nursery_state, NURSERY_INTS)
	result.queen = nursery_state.queen
	result.brood = []
	for individual: BroodState in nursery_state.brood:
		result.brood.append(_fields(individual, BROOD_INTS))
	return result


static func _read_nursery(record: Variant) -> NurseryState:
	if not record is Dictionary or not _is_number(record.get("queen")) or not record.get("brood") is Array:
		return null
	var nursery_state := NurseryState.new()
	if not _read_integers(record, nursery_state, NURSERY_INTS):
		return null
	nursery_state.queen = float(record.queen)
	for entry: Variant in record.brood:
		if not entry is Dictionary:
			return null
		var individual := BroodState.new()
		if not _read_integers(entry, individual, BROOD_INTS):
			return null
		nursery_state.brood.append(individual)
	return nursery_state
