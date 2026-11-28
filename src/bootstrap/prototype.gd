extends Control

const SimulationSession = preload("res://src/application/simulation_session.gd")
const SimulationClock = preload("res://src/application/simulation_clock.gd")
const ForegroundState = preload("res://src/adapters/inbound/foreground_state.gd")
const PrototypeView = preload("res://src/adapters/inbound/prototype_view.gd")

const WARMUP_SECONDS := 30.0
const WINDOW_SECONDS := 60.0
const WINDOW_COUNT := 3

var _session: SimulationSession
var _clock: SimulationClock
var _view: PrototypeView
var _population: int
var _seed: int
var _render_only: bool
var _foreground: ForegroundState
var _last_frame_usec := 0
var _total_ticks := 0
var _elapsed := 0.0
var _current_window := 0
var _window_elapsed := 0.0
var _window_ticks := 0
var _start_backlog := 0
var _peak_backlog := 0
var _next_metrics := 0.0
var _frame_times := PackedFloat64Array()
var _tick_times := PackedFloat64Array()
var _results := PackedStringArray()
var _invalid_reason := ""
var _sampling_ticks := false


func _ready() -> void:
	_foreground = ForegroundState.new()
	add_child(_foreground)
	_view = PrototypeView.new()
	add_child(_view)
	_view.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_view.run_requested.connect(_start)
	_view.framing_changed.connect(func() -> void: _invalidate("Camera framing changed"))
	_start(100, 42, false)
	_foreground.changed.connect(_on_foreground_changed)


func _on_foreground_changed(active: bool) -> void:
	_last_frame_usec = Time.get_ticks_usec()
	if not active:
		_view.cancel_gestures()
		_invalidate("Window left the foreground")


func _start(population: int, seed: int, render_only: bool) -> void:
	_population = population
	_seed = seed
	_render_only = render_only
	_session = SimulationSession.new(population, seed)
	_clock = SimulationClock.new()
	for _tick in range(40):
		_session.step()
	_publish()
	_view.fit_world()
	_total_ticks = 0
	_elapsed = 0.0
	_current_window = 0
	_reset_window()
	_next_metrics = 0.0
	_results.clear()
	_invalid_reason = ""
	_last_frame_usec = Time.get_ticks_usec()
	_view.show_metrics("Warming up · 30 s")


func _process(_delta: float) -> void:
	if _session == null or not _foreground.active:
		return
	var now := Time.get_ticks_usec()
	var seconds := (now - _last_frame_usec) / 1000000.0
	_last_frame_usec = now
	var measuring := (
		_elapsed >= WARMUP_SECONDS and _current_window < WINDOW_COUNT and _invalid_reason.is_empty()
	)
	if measuring and _frame_times.is_empty():
		_start_backlog = _clock.backlog()
		_peak_backlog = _start_backlog
	var steps := 0
	if not _render_only:
		_sampling_ticks = measuring
		steps = _clock.advance(seconds, _advance_tick)
		_total_ticks += steps
		if steps > 0:
			_publish()
	_elapsed += seconds
	if measuring:
		_record_window(seconds, steps)
	if _elapsed >= _next_metrics:
		_next_metrics = _elapsed + 1.0
		_update_metrics()


func _advance_tick() -> void:
	if _sampling_ticks:
		var tick_started := Time.get_ticks_usec()
		_session.step()
		_tick_times.append((Time.get_ticks_usec() - tick_started) / 1000.0)
	else:
		_session.step()


func _publish() -> void:
	_view.present(
		_session.read_positions(), _session.read_pheromones(), SimulationSession.GRID_SIZE
	)


func _record_window(seconds: float, steps: int) -> void:
	_window_elapsed += seconds
	_frame_times.append(seconds * 1000.0)
	_window_ticks += steps
	var backlog := _clock.backlog()
	_peak_backlog = maxi(_peak_backlog, backlog)
	if _window_elapsed < WINDOW_SECONDS:
		return
	_current_window += 1
	var mode := "render only" if _render_only else "integrated"
	var expected_ticks := 0 if _render_only else roundi(_window_elapsed / SimulationClock.TICK_SECONDS)
	var visible := _view.visible_count()
	var result := (
		"%s %d/%d · %d/%d visible · %.3f FPS\nFrame p95 %.1f ms · %d/%d ticks · tick p95 %.2f ms\nBacklog %d→%d (max %d) · dropped 0"
		% [mode, _current_window, WINDOW_COUNT, visible, _population, _frame_times.size() / _window_elapsed,
			_p95(_frame_times), _window_ticks, expected_ticks,
			_p95(_tick_times), _start_backlog, backlog, _peak_backlog]
	)
	_results.append(result)
	print(
		"Superorganism population=%d seed=%d grid=%dx%d duration=%.3fs frames=%d\n%s"
		% [_population, _seed, SimulationSession.GRID_SIZE, SimulationSession.GRID_SIZE,
			_window_elapsed, _frame_times.size(), result]
	)
	_reset_window()


func _invalidate(reason: String) -> void:
	if _current_window == WINDOW_COUNT or not _invalid_reason.is_empty():
		return
	_invalid_reason = reason
	print("Superorganism benchmark interrupted: %s" % reason)


func _reset_window() -> void:
	_window_elapsed = 0.0
	_window_ticks = 0
	_start_backlog = _clock.backlog()
	_peak_backlog = _start_backlog
	_frame_times.clear()
	_tick_times.clear()


func _update_metrics() -> void:
	var status := "Warming up · %d s" % ceili(WARMUP_SECONDS - _elapsed)
	if not _invalid_reason.is_empty():
		status = "%s · Start to measure again" % _invalid_reason
	elif _current_window == WINDOW_COUNT:
		status = "Measurement complete"
	elif _elapsed >= WARMUP_SECONDS:
		status = "Measuring %d/%d · %d s" % [
			_current_window + 1, WINDOW_COUNT, ceili(WINDOW_SECONDS - _window_elapsed)
		]
	var summary := "%s\n%d simulated ticks · backlog %d" % [status, _total_ticks, _clock.backlog()]
	if not _results.is_empty():
		summary += "\n\n" + "\n\n".join(_results)
	_view.show_metrics(summary)


func _p95(samples: PackedFloat64Array) -> float:
	if samples.is_empty():
		return 0.0
	samples.sort()
	return samples[ceili(samples.size() * 0.95) - 1]
