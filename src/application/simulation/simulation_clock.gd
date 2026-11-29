extends RefCounted

const TICK_SECONDS := 0.05
const MAX_TICKS_PER_ADVANCE := 8

var _pending_ticks := 0.0


func advance(seconds: float, advance_tick: Callable, stop_after_tick: Callable = Callable()) -> int:
	if not is_finite(seconds) or seconds < 0.0:
		return 0
	_pending_ticks += seconds / TICK_SECONDS
	var steps := mini(backlog(), MAX_TICKS_PER_ADVANCE)
	for step: int in steps:
		_pending_ticks -= 1.0
		advance_tick.call()
		if stop_after_tick.is_valid() and stop_after_tick.call():
			_pending_ticks = 0.0
			return step + 1
	return steps


func backlog() -> int:
	return floori(_pending_ticks)
