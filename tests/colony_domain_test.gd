extends SceneTree

const Colony = preload("res://src/domain/colony/colony_world.gd")
const Terrain = preload("res://src/domain/colony/terrain.gd")

var _failed := 0


func _initialize() -> void:
	_test_food_and_local_sensing()
	_test_energy_and_feeding()
	_test_morphology_and_behavior()
	_test_individual_development()
	_test_growth_and_goal()
	_test_empty_returns_and_supply_balance()
	_test_supply_recovery()
	_test_snapshot()
	_test_legacy_snapshot()
	if _failed == 0:
		print("Colony domain tests passed.")
	quit(1 if _failed > 0 else 0)


func _test_food_and_local_sensing() -> void:
	var nearby := _single_worker_at(Vector2i(10, 6))
	var distant := _single_worker_at(Vector2i(9, 6))
	nearby.workers[0].heading = Vector2i.LEFT
	distant.workers[0].heading = Vector2i.LEFT
	var forager := Colony.restore(nearby)
	var observer := Colony.restore(distant)
	forager.step()
	observer.step()
	_check(forager.read_view().workers[0].cell == Vector2i(11, 6), "Neighboring food turns a worker toward its source.")
	_check(observer.read_view().workers[0].cell == Vector2i(8, 6), "Food outside the local neighborhood cannot turn a worker.")
	forager.step()
	var result := forager.read_view()
	_check(result.workers[0].cargo == 1, "A light worker picks up one unit.")
	_check(result.sources[0].stock == 29 and result.reserve == 8, "Picking up moves one unit from the patch to the worker.")
	_check(result.field[12 + 6 * 48] > 0.0, "A worker returning with food leaves a trail.")

	var sensed := _single_worker_at(Vector2i(24, 6))
	sensed.workers[0].heading = Vector2i.UP
	sensed.field[23 + 6 * 48] = 1.0
	sensed.behavior = 2
	var follower := Colony.restore(sensed)
	follower.step()
	_check(follower.read_view().workers[0].cell == Vector2i(23, 6), "The trail policy turns toward a local pheromone signal.")
	_check(follower.read_view().field[23 + 6 * 48] < 1.0, "An unused pheromone trail decays.")


func _test_energy_and_feeding() -> void:
	var state := _single_worker_at(Vector2i(14, 6))
	var moving := Colony.restore(state)
	moving.step()
	_check(moving.read_view().workers[0].energy < 1.0, "Movement consumes individual energy.")

	state = _single_worker_at(Terrain.NEST)
	state.workers[0].energy = 0.2
	state.workers[0].cargo = 1
	var feeding := Colony.restore(state)
	feeding.step()
	var result := feeding.read_view()
	_check(result.deliveries == 1 and result.workers[0].cargo == 0, "Cargo enters the colony reserve at the nest.")
	_check(result.reserve == 8 and result.workers[0].energy > 0.99, "A hungry worker eats one unit from the reserve.")

	state.reserve = 0
	state.workers[0].cargo = 0
	state.workers[0].energy = 0.0005
	var starving := Colony.restore(state)
	starving.step()
	_check(starving.read_view().workers.is_empty(), "A starving worker cannot act after exhausting its energy.")


func _test_morphology_and_behavior() -> void:
	var state := _single_worker_at(Terrain.FOOD_CELLS[0])
	state.workers[0].body = 1
	var carrier := Colony.restore(state)
	carrier.step()
	var first := carrier.read_view()
	carrier.step()
	var second := carrier.read_view()
	_check(first.workers[0].cargo == 2 and first.sources[0].stock == 28, "A carrier transports two units.")
	_check(first.workers[0].cell == second.workers[0].cell, "A carrier takes a rest tick between moves.")
	_check(first.workers[0].energy < 0.9989, "A carrier spends more energy per tick than a light worker.")

	var design_state := _single_worker_at(Terrain.NEST)
	design_state.reserve = 30
	var colony := Colony.restore(design_state)
	colony.step()
	_check(colony.capture().reserve == 25, "Light brood consumes five reserve units.")
	colony.set_morphology(1)
	colony.set_behavior(2)
	colony.step()
	var developed := colony.capture()
	_check(developed.reserve == 18, "Carrier brood consumes seven reserve units.")
	_check(developed.brood[0].body == 0 and developed.brood[1].body == 1, "Body changes apply to the next brood.")
	_check(developed.workers[0].body == 0 and developed.behavior == 2, "The current worker keeps its body and uses the new policy.")

	var exploring := Colony.new()
	var following := Colony.new()
	exploring.set_behavior(1)
	following.set_behavior(2)
	for _tick in range(100):
		exploring.step()
		following.step()
	_check(exploring.capture().workers != following.capture().workers, "The behavior modes change individual outcomes with the same seed.")


func _test_individual_development() -> void:
	var funded := _single_worker_at(Terrain.NEST)
	funded.reserve = 50
	var colony := Colony.restore(funded)
	colony.step()
	colony.set_morphology(1)
	colony.step()
	var first_child: int = colony.capture().brood[0].id
	var second_child: int = colony.capture().brood[1].id
	for _tick in range(75):
		colony.step()
	_check(_body_of(colony, first_child) == 0, "Light brood matures into its own worker at 76 ticks.")
	_check(_body_of(colony, second_child) == -1, "Carrier brood is still developing at 75 ticks.")
	for _tick in range(29):
		colony.step()
	_check(_body_of(colony, second_child) == 1, "Carrier brood matures with the same identity and selected morphology.")


func _test_growth_and_goal() -> void:
	var colony := Colony.new()
	var consecutive := 0
	var met := false
	for _tick in range(800):
		colony.step()
		var view := colony.read_view()
		if (
			view.sources[0].stock == 0 and view.supply.income > 0
			and view.supply.income >= view.supply.consumed
			and view.workers.size() >= view.goal_workers and view.reserve >= view.goal_reserve
		):
			consecutive += 1
		else:
			consecutive = 0
		if not met:
			_check(view.goal_progress == consecutive, "Goal progress counts only consecutive qualifying ticks.")
			met = view.goal_met
			if met:
				_check(consecutive == view.goal_duration, "The goal requires sustained resources and colony size.")
	var final_view := colony.read_view()
	_check(final_view.deliveries > 0 and final_view.workers.size() > Colony.START_WORKERS, "Default foraging grows the colony through delivered food.")
	_check(met and final_view.goal_met, "The default scenario can reach and retain the objective.")


func _test_empty_returns_and_supply_balance() -> void:
	var exhausted := Colony.new().capture()
	exhausted.stocks[0] = 0
	exhausted.workers.resize(1)
	exhausted.workers[0].cell = Terrain.FOOD_CELLS[0]
	var returning := Colony.restore(exhausted)
	returning.step()
	var first := returning.read_view()
	_check(first.workers[0].empty_return and first.workers[0].cargo == 0, "Only a failed harvest can mark an empty return.")
	_check(first.supply.empty_returns == 0 and first.field.count(0.0) == first.field.size(), "An en-route worker has yet to be counted and leaves no trail.")
	var resumed := Colony.restore(returning.capture())
	_check(resumed != null, "A worker on an empty return can be saved.")
	for _tick in 33:
		returning.step()
		if resumed != null:
			resumed.step()
	_check(resumed != null and resumed.capture() == returning.capture(), "Saving an empty return preserves when it counts toward the balance.")
	var arrived := returning.read_view()
	_check(arrived.sources[0].finite and arrived.sources[0].stock == 0, "An exhausted finite patch does not regrow.")
	_check(arrived.supply.empty_returns == 1 and arrived.deliveries == 0, "A completed empty trip is counted once and delivers no food.")
	var hungry := _single_worker_at(Vector2i(14, 6))
	hungry.workers[0].energy = 0.2
	var alone := Colony.restore(hungry)
	alone.step()
	_check(not alone.read_view().workers[0].empty_return, "Hunger on its own is not a failed harvest.")

	var colony := Colony.new()
	var history: Array[Vector2i] = []
	for _tick in 310:
		var before := colony.read_view()
		colony.step()
		var after := colony.read_view()
		history.append(Vector2i(before.reserve, before.deliveries))
		var supply: Dictionary = after.supply
		var measured_ticks: int = supply.window_ticks
		var start := history[history.size() - measured_ticks]
		_check(supply.income == after.deliveries - start.y, "Income equals actual deliveries in the retained window.")
		_check(supply.income - supply.consumed == after.reserve - start.x, "The rolling stock balance covers feeding and brood costs.")


func _test_supply_recovery() -> void:
	var baseline := Colony.new(42)
	var adapting := Colony.new(42)
	var depleted_at := 0
	var baseline_goal := 0
	var adapting_goal := 0
	for tick in range(1, 801):
		baseline.step()
		adapting.step()
		var control := baseline.read_view()
		var intervention := adapting.read_view()
		if depleted_at == 0 and intervention.sources[0].stock == 0:
			depleted_at = tick
			adapting.set_behavior(1)
		if depleted_at > 0 and tick == depleted_at + 80:
			adapting.set_behavior(0)
		if baseline_goal == 0 and control.goal_met:
			baseline_goal = tick
		if adapting_goal == 0 and intervention.goal_met:
			adapting_goal = tick
		if baseline_goal > 0 and adapting_goal > 0:
			break
	_check(depleted_at > 0 and adapting_goal > depleted_at, "The near source runs out before the recovery objective.")
	_check(adapting_goal < baseline_goal, "Four seconds of exploration can accelerate recovery at seed 42.")


func _test_snapshot() -> void:
	var colony := Colony.new(17)
	colony.set_behavior(2)
	colony.set_morphology(1)
	for _tick in range(182):
		colony.step()
	var snapshot := colony.capture()
	var restored := Colony.restore(snapshot)
	_check(restored != null and restored.capture() == snapshot, "The snapshot restores all gameplay state.")
	if restored == null:
		return
	for _tick in range(180):
		colony.step()
		restored.step()
	_check(restored.capture() == colony.capture(), "Restored RNG and development produce the same future state.")
	var read_model := colony.read_view()
	read_model.workers[0].energy = -1.0
	read_model.field.fill(1.0)
	read_model.walkable.fill(0)
	_check(colony.read_view().workers[0].energy > 0.0 and colony.read_view().field != read_model.field, "Presentation snapshots cannot mutate the world.")
	_check(colony.read_view().walkable != read_model.walkable, "Terrain projections are detached.")

	var bad := colony.capture()
	bad.workers[0].cell = Vector2i(0, 0)
	_check(Colony.restore(bad) == null, "A worker cannot be restored into solid terrain.")
	bad = colony.capture()
	bad.workers[0].energy = NAN
	_check(Colony.restore(bad) == null, "Malformed individual energy is rejected.")
	bad = colony.capture()
	bad.workers[1].id = bad.workers[0].id
	_check(Colony.restore(bad) == null, "Duplicate identities are rejected.")
	bad = colony.capture()
	bad.field = PackedFloat32Array([0.0])
	_check(Colony.restore(bad) == null, "Malformed field dimensions are rejected.")
	bad = colony.capture()
	bad.supply.samples[0] = Vector3i(-1, 0, 0)
	_check(Colony.restore(bad) == null, "Negative supply history is rejected.")
	_check(Colony.restore({"workers": 13}) == null, "Incomplete and incorrectly typed saves are rejected.")


func _test_legacy_snapshot() -> void:
	var original := Colony.new(17, Colony.Scenario.LEGACY)
	for _tick in 178:
		original.step()
	var saved := original.capture()
	saved.erase("scenario")
	saved.erase("supply")
	for worker: Dictionary in saved.workers:
		worker.erase("empty_return")
	var restored := Colony.restore(saved)
	_check(restored != null, "A pre-crisis snapshot is still accepted.")
	if restored == null:
		return
	var view := restored.read_view()
	_check(not view.supply_crisis and not view.sources[0].finite and not view.sources[1].finite, "Prior saves keep their original renewable scenario.")
	for _tick in 150:
		original.step()
		restored.step()
	_check(restored.capture() == original.capture(), "After a fresh balance window, a legacy save resumes the same complete state.")


func _single_worker_at(cell: Vector2i) -> Dictionary:
	var state := Colony.new(42, Colony.Scenario.LEGACY).capture()
	state.workers.resize(1)
	state.workers[0].cell = cell
	return state


func _body_of(colony: Colony, id: int) -> int:
	for worker: Dictionary in colony.capture().workers:
		if worker.id == id:
			return worker.body
	return -1


func _check(condition: bool, description: String) -> void:
	if not condition:
		_failed += 1
		push_error(description)
