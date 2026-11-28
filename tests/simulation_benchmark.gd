extends SceneTree

const SimulationSession = preload("res://src/application/simulation_session.gd")
const INITIAL_TICKS := 40
const WARMUP_TICKS := 600
const WINDOW_TICKS := 1200
const WINDOW_COUNT := 3
const SMOKE_TICKS := 200
const SEED := 42


func _initialize() -> void:
	var arguments := OS.get_cmdline_user_args()
	if not arguments.is_empty() and arguments != PackedStringArray(["--smoke"]):
		push_error("Usage: simulation_benchmark.gd [-- --smoke]")
		quit(2)
		return
	var smoke := arguments.has("--smoke")
	for population: int in [100, 1000]:
		_run(population, smoke)
	quit()


func _run(population: int, smoke: bool) -> void:
	var session := SimulationSession.new(population, SEED)
	for tick: int in INITIAL_TICKS:
		session.step()
	if smoke:
		_measure(session, population, SMOKE_TICKS, 1, 1, "offline_smoke")
		return
	for tick: int in WARMUP_TICKS:
		session.step()
	for window: int in WINDOW_COUNT:
		_measure(session, population, WINDOW_TICKS, window + 1, WINDOW_COUNT, "offline_protocol")


func _measure(session: SimulationSession, population: int, samples: int, window: int, windows: int, mode: String) -> void:
	var durations := PackedInt64Array()
	var total_usec: int = 0
	for tick: int in samples:
		var start_usec := Time.get_ticks_usec()
		session.step()
		var duration_usec := Time.get_ticks_usec() - start_usec
		durations.append(duration_usec)
		total_usec += duration_usec
	durations.sort()
	var percentile_index := ceili(samples * 0.95) - 1
	var mean_ms := float(total_usec) / samples / 1000.0
	var p95_ms := float(durations[percentile_index]) / 1000.0
	print(("mode=%s population=%d seed=%d raster=%dx%d window=%d/%d samples=%d "
		+ "initial_ticks=%d warmup_ticks=%d mean_ms=%.3f p95_ms=%.3f") % [
		mode, population, SEED, SimulationSession.GRID_SIZE, SimulationSession.GRID_SIZE,
		window, windows, samples, INITIAL_TICKS, 0 if mode == "offline_smoke" else WARMUP_TICKS,
		mean_ms, p95_ms,
	])
