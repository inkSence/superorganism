extends SceneTree

const Session = preload("res://src/application/simulation/simulation_session.gd")
const SimulationClock = preload("res://src/application/simulation/simulation_clock.gd")
const SavePort = preload("res://src/application/simulation/ports/outbound/colony_save_port.gd")

class MemorySave extends SavePort:
	var saved: Snapshot

	func write(snapshot: Snapshot) -> Status:
		saved = snapshot
		return Status.SUCCESS

	func read() -> LoadResult:
		if saved == null:
			return LoadResult.new(Status.NOT_FOUND)
		return LoadResult.new(Status.SUCCESS, saved)


var _failed := 0


func _initialize() -> void:
	_check_fixed_step_clock()
	_check_clock_and_session()
	_check_save_port()
	_check_spatial_read_models()
	_check_earthworks_observation()
	if _failed == 0:
		print("Application session and clock tests passed.")
	quit(0 if _failed == 0 else 1)


func _check_fixed_step_clock() -> void:
	var clock := SimulationClock.new()
	var ticks: Array[int] = []
	var advance_tick := func() -> void: ticks.append(ticks.size())
	var tick_seconds := SimulationClock.TICK_SECONDS
	_expect(clock.advance(tick_seconds * 0.75, advance_tick) == 0, "Partial time does not advance.")
	_expect(clock.advance(tick_seconds * 9.5, advance_tick) == 8, "A stalled frame advances at most eight ticks.")
	_expect(clock.backlog() == 2 and ticks.size() == 8, "The unprocessed whole ticks stay pending.")
	_expect(clock.advance(0.0, advance_tick) == 2, "An update can process retained ticks without new time.")
	_expect(clock.backlog() == 0 and ticks.size() == 10, "Draining pending ticks preserves the fractional remainder.")
	_expect(clock.advance(tick_seconds * 0.5, advance_tick) == 0, "The remaining fraction does not overspend.")
	_expect(clock.advance(tick_seconds * 0.25, advance_tick) == 1, "Fractions accumulate to a whole tick.")
	_expect(ticks.size() == 11 and clock.backlog() == 0, "Each due tick executes exactly once.")


func _check_clock_and_session() -> void:
	var normal_port := MemorySave.new()
	var fast_port := MemorySave.new()
	var normal := Session.new(normal_port)
	var fast := Session.new(fast_port)
	normal.start_founding(42)
	fast.start_founding(42)
	for step: int in 960:
		normal.step()
	var clock := SimulationClock.new()
	for frame: int in 120:
		clock.advance(SimulationClock.MAX_TICKS_PER_ADVANCE * SimulationClock.TICK_SECONDS, fast.step)
	_expect(normal.save() == Session.SaveStatus.SUCCESS and fast.save() == Session.SaveStatus.SUCCESS
		and normal_port.saved.to_record() == fast_port.saved.to_record(),
		"Batched video frames preserve the simulation state at the same tick")
	var expected_tick: int = fast.read_view().tick + 3
	var count := clock.advance(SimulationClock.MAX_TICKS_PER_ADVANCE * SimulationClock.TICK_SECONDS, fast.step,
		func() -> bool: return fast.read_view().tick == expected_tick)
	_expect(count == 3 and fast.read_view().tick == expected_tick and clock.backlog() == 0,
		"An observation milestone stops acceleration exactly at its tick")


func _check_save_port() -> void:
	var slot := MemorySave.new()
	var session := Session.new(slot)
	session.start_founding(17)
	for tick: int in 40:
		session.step()
	_expect(session.load_saved() == Session.SaveStatus.NOT_FOUND, "A missing save leaves the session running")
	var view := session.read_view()
	view.founding.queen.position.x = -1
	_expect(session.read_view().founding.queen.position.x >= 0, "The founding read model is detached")
	_expect(session.save() == Session.SaveStatus.SUCCESS, "The session saves through its port")
	session.step()
	_expect(session.load_saved() == Session.SaveStatus.SUCCESS and session.read_view().tick == 40,
		"The session restores the saved tick through its port")
	slot.saved.loose = -1
	_expect(session.load_saved() == Session.SaveStatus.INVALID and session.read_view().tick == 40,
		"The domain rejects invalid data before the session is replaced")


func _check_spatial_read_models() -> void:
	var session := Session.new(MemorySave.new())
	var view := session.read_view()
	var position: Array = view.workers[0].position
	var initial_x: float = position[0]
	position[0] = -1.0
	_expect(position.size() == 3 and session.read_view().workers[0].position[0] == initial_x,
		"The worker position is a detached coordinate triple")
	var geometry := session.read_geometry(-1)
	_expect(geometry.size == [40, 20, 10] and geometry.blocks[0].origin == [0, 0, 0],
		"Geometry exposes dimensions and block coordinates as integer triples")
	_expect(session.read_geometry(geometry.revision).blocks.is_empty(),
		"An up-to-date reader receives no duplicate blocks")
	for tick: int in 200:
		session.step()
	var samples := session.read_trails()
	_expect(not samples.is_empty() and samples[0].size() == 4
		and samples[0][0] is int and samples[0][3] is float,
		"Trail samples contain three integer coordinates and a strength")


func _check_earthworks_observation() -> void:
	var watched_port := MemorySave.new()
	var control_port := MemorySave.new()
	var watched := Session.new(watched_port)
	var control := Session.new(control_port)
	var demo := watched.start_earthworks_demo()
	_expect(demo.found and demo == control.start_earthworks_demo(), "The demo selects the same worker and tick")
	if not demo.found:
		return
	watched.observe_ant(demo.ant_id)
	for tick: int in 320:
		watched.step()
		control.step()
	var report := watched.read_ant_observation(demo.ant_id)
	var phases := {}
	for event: Dictionary in report.history:
		phases[event.activity] = true
	_expect(phases.has("cut") and phases.has("haul") and phases.has("unload"), "Observation captures the physical work phases")
	report.history.clear()
	_expect(not watched.read_ant_observation(demo.ant_id).history.is_empty(), "Observation reads are detached")
	watched.save()
	control.save()
	_expect(watched_port.saved.to_record() == control_port.saved.to_record(), "Observation does not influence simulation or saves")
	watched.load_saved()
	_expect(watched.read_ant_observation(demo.ant_id).history.is_empty(), "Loading resets observation history")


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_failed += 1
		push_error(message)
