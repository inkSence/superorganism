extends SceneTree

const Ant = preload("res://src/domain/ant.gd")
const PheromoneField = preload("res://src/domain/pheromone_field.gd")
const SimulationWorld = preload("res://src/domain/simulation_world.gd")
const SimulationSession = preload("res://src/application/simulation_session.gd")
const SimulationClock = preload("res://src/application/simulation_clock.gd")
const TEST_BOUNDS := Rect2i(0, 0, 8, 8)

var _failures: int = 0


func _initialize() -> void:
	_test_local_perception()
	_test_individual_state_and_boundaries()
	_test_deposit_and_decay()
	_test_reproducibility()
	_test_snapshot_isolation()
	_test_fixed_step_clock()
	if _failures == 0:
		print("Simulation tests passed.")
	quit(1 if _failures > 0 else 0)


func _test_local_perception() -> void:
	var cell := Vector2i(3, 3)
	var local_field := PheromoneField.new(TEST_BOUNDS)
	var distant_field := PheromoneField.new(TEST_BOUNDS)
	local_field.receive_trail(cell + Vector2i.RIGHT)
	distant_field.receive_trail(Vector2i(7, 3))
	var ant := Ant.new(0, cell, Vector2i.UP, TEST_BOUNDS)
	ant.move(local_field.stronger_direction_from(cell), _random(11))
	_expect(ant.cell() == cell + Vector2i.RIGHT, "A neighboring trail changes heading.")

	var baseline := Ant.new(0, cell, Vector2i.UP, TEST_BOUNDS)
	var with_distant_trail := Ant.new(0, cell, Vector2i.UP, TEST_BOUNDS)
	baseline.move(Vector2i.ZERO, _random(11))
	with_distant_trail.move(distant_field.stronger_direction_from(cell), _random(11))
	_expect(baseline.read_state() == with_distant_trail.read_state(), "A distant trail is ignored.")


func _test_individual_state_and_boundaries() -> void:
	var first := Ant.new(0, Vector2i(7, 1), Vector2i.RIGHT, TEST_BOUNDS)
	var second := Ant.new(1, Vector2i(1, 5), Vector2i.DOWN, TEST_BOUNDS)
	var second_before := second.read_state()
	first.move(Vector2i.RIGHT, _random(13))
	_expect(first.cell() == Vector2i(6, 1), "An ant turns back at the boundary.")
	_expect(second.read_state() == second_before, "Moving an ant leaves other ant states unchanged.")
	second.move(Vector2i.DOWN, _random(13))
	_expect(second.cell() == Vector2i(1, 6), "A second ant follows its own heading.")
	_expect(first.read_state() == PackedInt32Array([0, 6, 1, -1, 0]), "The ant retains its ID.")


func _test_deposit_and_decay() -> void:
	var field := PheromoneField.new(TEST_BOUNDS)
	field.receive_trail(Vector2i(1, 1))
	var deposited: float = field.read_concentrations()[9]
	field.decay()
	var decayed: float = field.read_concentrations()[9]
	_expect(deposited > 0.0 and decayed > 0.0 and decayed < deposited, "An unattended trail decays.")

	var session := SimulationSession.new(1, 17)
	session.step()
	var cell := Vector2i(session.read_positions()[0])
	var concentration: float = session.read_pheromones()[cell.y * SimulationSession.GRID_SIZE + cell.x]
	_expect(is_equal_approx(concentration, PheromoneField.DEPOSIT), "A step leaves a trail at the destination.")


func _test_reproducibility() -> void:
	var first := SimulationWorld.new(100, 23)
	var second := SimulationWorld.new(100, 23)
	for iteration: int in 200:
		first.step()
		second.step()
	_expect(first.read_ant_states() == second.read_ant_states(), "Ant states match after 200 ticks.")
	_expect(first.read_pheromones() == second.read_pheromones(), "Field states match after 200 ticks.")


func _test_snapshot_isolation() -> void:
	var session := SimulationSession.new(2, 29)
	session.step()
	var positions := session.read_positions()
	var field := session.read_pheromones()
	var cell := Vector2i(positions[0])
	var index := cell.y * SimulationSession.GRID_SIZE + cell.x
	var original_position: Vector2 = positions[0]
	var original_concentration: float = field[index]
	positions[0] = Vector2(-100, -100)
	field[index] = -1.0
	_expect(session.read_positions()[0] == original_position, "Position reads are detached.")
	_expect(session.read_pheromones()[index] == original_concentration, "Field reads are detached.")


func _test_fixed_step_clock() -> void:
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


func _random(seed: int) -> RandomNumberGenerator:
	var random := RandomNumberGenerator.new()
	random.seed = seed
	return random


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_failures += 1
		push_error(message)
