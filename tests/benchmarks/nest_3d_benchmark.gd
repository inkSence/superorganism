extends SceneTree

const MainScene = preload("res://src/bootstrap/godot/main.tscn")
const World = preload("res://src/domain/simulation/nest_world.gd")
const Earthworks = preload("res://src/domain/nest/earthworks.gd")
const Mesher = preload("res://src/adapters/inbound/godot/nest_3d/terrain_mesh.gd")
const TICKS := 360


func _initialize() -> void:
	var arguments := OS.get_cmdline_user_args()
	if "--earthworks" in arguments:
		_measure_earthworks()
		quit()
		return
	if "--render" in arguments:
		if DisplayServer.get_name() == "headless":
			push_error("The integrated 3D benchmark needs a display.")
			quit(1)
			return
		_render.call_deferred()
		return
	for population: int in [100, 1000]:
		_measure(population)
	quit()


func _measure_earthworks() -> void:
	var world: World = World.founding(Earthworks.new(1000.0, 1), 42)
	for tick: int in 3300:
		world.step()
	var samples := PackedInt64Array()
	for tick: int in 1000:
		var start := Time.get_ticks_usec()
		world.step()
		samples.append(Time.get_ticks_usec() - start)
	samples.sort()
	print("Founding world · seed 42 · ticks 3301–4300 · p50/p95/max µs: ",
		[samples[500], samples[950], samples[-1]])


func _measure(population: int) -> void:
	var world := World.new(Earthworks.new(2.0, 1), 42, population)
	var mesher := Mesher.new()
	var before := Time.get_ticks_usec()
	var initial := world.read_geometry(-1)
	var triangles := _mesh(initial, mesher)
	var initial_ms := (Time.get_ticks_usec() - before) / 1000.0
	var step_times := PackedInt64Array()
	var geometry_times := PackedFloat64Array()
	var revision := 0
	world.set_marked(true)
	for tick: int in TICKS:
		before = Time.get_ticks_usec()
		world.step()
		step_times.append(Time.get_ticks_usec() - before)
		var update := world.read_geometry(revision)
		if update.revision != revision:
			revision = update.revision
			before = Time.get_ticks_usec()
			_mesh(update, mesher)
			geometry_times.append((Time.get_ticks_usec() - before) / 1000.0)
	step_times.sort()
	print("3D · %d workers · %d ticks · p50 %.2f ms · p95 %.2f ms · max %.2f ms" % [
		population, TICKS, step_times[int(TICKS * 0.5)] / 1000.0, step_times[int(TICKS * 0.95)] / 1000.0,
		step_times[-1] / 1000.0,
	])
	print("Terrain · %d triangles · initial %.2f ms · excavation mesh rebuilds %s ms" % [
		triangles, initial_ms, geometry_times,
	])


func _mesh(geometry: Dictionary, mesher: Mesher) -> int:
	var triangles := 0
	for block: Dictionary in geometry.blocks:
		var mesh := mesher.build(block, -1, 0.0, geometry.cell_size)
		if mesh.get_surface_count() != 0:
			triangles += int(mesh.surface_get_array_index_len(0) / 3.0)
	return triangles


func _render() -> void:
	root.size = Vector2i(960, 540)
	DisplayServer.window_set_vsync_mode(DisplayServer.VSYNC_DISABLED)
	var main := MainScene.instantiate()
	root.add_child(main)
	var game: Control = main.get_node("Nest3D")
	for count: int in [100, 1000]:
		await _measure_render(game, count)
	quit()


func _measure_render(mode: Control, count: int) -> void:
	mode._session._world = World.new(Earthworks.new(2.0, 1), 42, count)
	mode._scene.overview()
	mode._session.set_marked(true)
	mode._refresh(true)
	await create_timer(1.8).timeout
	var first_tick: int = mode._session.read_view().tick
	var started := Time.get_ticks_usec()
	var previous := started
	var durations := PackedInt64Array()
	while previous - started < 3000000:
		await RenderingServer.frame_post_draw
		var now := Time.get_ticks_usec()
		durations.append(now - previous)
		previous = now
	durations.sort()
	var ants: Node3D = mode._scene._ants
	var instances: int = ants._body[0].visible_instance_count + ants._overview.visible_instance_count
	print("3D display · %d workers · %.1f FPS · p95 %.1f ms · %d ticks · %d backlog · %d instances" % [
		count, durations.size() * 1000000.0 / (previous - started),
		durations[int(durations.size() * 0.95)] / 1000.0,
		mode._session.read_view().tick - first_tick, mode._clock.backlog(), instances,
	])
