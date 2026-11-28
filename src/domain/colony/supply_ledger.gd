extends RefCounted

const WINDOW_TICKS := 120

var _samples: Array[Vector3i] = []
var _total := Vector3i.ZERO
var _count := 0


func _init() -> void:
	_samples.resize(WINDOW_TICKS)
	_samples.fill(Vector3i.ZERO)


func record(tick: int, income: int, consumed: int, empty_returns: int) -> void:
	var index := (tick - 1) % WINDOW_TICKS
	var sample := Vector3i(income, consumed, empty_returns)
	_total += sample - _samples[index]
	_samples[index] = sample
	_count = mini(_count + 1, WINDOW_TICKS)


func is_sustained() -> bool:
	return _total.x > 0 and _total.x >= _total.y


func read_view() -> Dictionary:
	return {
		"income": _total.x, "consumed": _total.y, "empty_returns": _total.z,
		"window_ticks": _count,
	}


func capture() -> Dictionary:
	return {"samples": _samples.duplicate(), "count": _count}


func restore(snapshot: Dictionary) -> void:
	_count = snapshot.count
	for index in range(WINDOW_TICKS):
		_samples[index] = snapshot.samples[index]
		_total += _samples[index]


static func accepts(snapshot: Variant, tick: int, max_workers: int) -> bool:
	if not snapshot is Dictionary:
		return false
	var count: Variant = snapshot.get("count")
	var samples: Variant = snapshot.get("samples")
	if (
		typeof(count) != TYPE_INT or count < 0 or count > mini(tick, WINDOW_TICKS)
		or not samples is Array or samples.size() != WINDOW_TICKS
	):
		return false
	for index in range(WINDOW_TICKS):
		var sample: Variant = samples[index]
		if typeof(sample) != TYPE_VECTOR3I:
			return false
		if (
			sample.x < 0 or sample.x > max_workers * 2
			or sample.y < 0 or sample.y > max_workers + 7
			or sample.z < 0 or sample.z > max_workers
		):
			return false
		var age := posmod(tick - 1 - index, WINDOW_TICKS)
		if age >= count and sample != Vector3i.ZERO:
			return false
	return true
