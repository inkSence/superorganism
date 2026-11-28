extends SceneTree
## Reproducible scenario probes. Run with -- --strict to require every observed effect
## listed in STRICT_EFFECTS in each seed, as well as the state invariants.

const Colony = preload("res://src/domain/colony/colony_world.gd")
const Terrain = preload("res://src/domain/colony/terrain.gd")
const Body = preload("res://src/domain/colony/body_design.gd")
const Policy = preload("res://src/domain/colony/foraging_policy.gd")
const Worker = preload("res://src/domain/colony/worker.gd")
const Natural = preload("res://src/domain/colony/natural_worker.gd")
const Habitat = preload("res://src/domain/colony/local_habitat.gd")
const Food = preload("res://src/domain/colony/food_patch.gd")
const DEFAULT_SEEDS := [17, 42, 73]
const DEFAULT_TICKS := 3200
const DECAY_TICKS := 120
const BIOLOGY_KEYS: Array[String] = [
	"first_food_tick", "harvested", "transfer_units", "transfer_events", "crowded_contacts",
	"trail_deposited", "trail_suppressed", "memory_choices", "exploration_choices",
]
const STRICT_EFFECTS: Array[String] = [
	"discovery", "trail_build_and_decay", "depletion_and_far_foraging", "crowding_exposure",
	"trail_deposition_limited", "trophallaxis", "task_switching", "different_individual_paths",
	"memory_choices", "continuous_movement",
]

var _failures := 0


func _initialize() -> void:
	var seeds: Array[int] = []
	seeds.assign(DEFAULT_SEEDS)
	var ticks := DEFAULT_TICKS
	var strict := false
	for argument: String in OS.get_cmdline_user_args():
		if argument == "--strict":
			strict = true
		elif argument.begins_with("--seeds="):
			seeds.clear()
			for seed_text: String in argument.trim_prefix("--seeds=").split(","):
				if seed_text.is_valid_int():
					seeds.append(seed_text.to_int())
				else:
					_fail("Invalid seed: %s" % seed_text)
		elif argument.begins_with("--ticks="):
			var tick_text := argument.trim_prefix("--ticks=")
			if tick_text.is_valid_int():
				ticks = tick_text.to_int()
			else:
				_fail("Invalid tick count: %s" % tick_text)
		else:
			_fail("Unknown experiment option: %s" % argument)
	if seeds.is_empty() or ticks <= 0:
		_fail("Experiments need at least one seed and a positive tick count.")
	if _failures > 0:
		quit(1)
		return

	var first_world := Colony.new(seeds[0], Colony.Scenario.NATURAL)
	var first_view := first_world.read_view()
	if not _check_projection(first_view):
		quit(1)
		return

	print(JSON.stringify({"experiment": "colony_observation", "seeds": seeds, "ticks": ticks, "strict": strict}))
	_probe_local_sensing()
	_probe_trophallaxis_and_satiety(seeds)
	_probe_route_memory(seeds)
	for seed: int in seeds:
		var outcome := _simulate(seed, ticks)
		print(JSON.stringify(outcome))
		if strict:
			var effects: Dictionary = outcome["observed_effects"]
			for effect: String in STRICT_EFFECTS:
				_check(effects[effect], "Seed %d: %s was not observed in %d ticks." % [seed, effect, ticks])
	_check_continuation(seeds[0], mini(ticks, 720))
	quit(0 if _failures == 0 else 1)


func _check_projection(view: Dictionary) -> bool:
	var before := _failures
	for key: String in ["biology", "field", "sources", "workers", "walkable", "world_size"]:
		_check(view.has(key), "Missing read projection %s." % key)
	if _failures > before:
		return false
	var biology: Dictionary = view["biology"]
	for key: String in BIOLOGY_KEYS:
		_check(biology.has(key), "Missing experimental counter %s." % key)
	var workers: Array = view["workers"]
	if workers.is_empty():
		_fail("The experiment started with no individual workers.")
		return false
	var worker: Dictionary = workers[0]
	for key: String in ["id", "position", "orientation", "speed", "activity", "crop", "energy"]:
		_check(worker.has(key), "Missing individual observation %s." % key)
	var sources: Array = view["sources"]
	_check(_source_index(sources, true) >= 0, "The experiment needs a finite supply.")
	_check(_source_index(sources, false) >= 0, "The experiment needs a renewable supply.")
	return before == _failures


func _simulate(seed: int, ticks: int) -> Dictionary:
	var colony := Colony.new(seed, Colony.Scenario.NATURAL)
	var initial := colony.read_view()
	var sources: Array = initial["sources"]
	var near := _source_index(sources, true)
	var far := _source_index(sources, false)
	var near_stock: int = sources[near]["stock"]
	var far_stock: int = sources[far]["stock"]
	var near_depletion_tick := 0
	var first_far_drop_tick := 0
	var far_drops_before_depletion := 0
	var far_drops_after_depletion := 0
	var first_trail_tick := 0
	var peak_mass := 0.0
	var trail_decay: Dictionary = {}
	var individuals := {}
	var task_transitions := 0
	var care_or_rest_transitions := 0
	var continuous_motion_samples := 0
	var failures_before := _failures
	var view := initial
	var size: Vector2i = view["world_size"]

	for tick in range(1, ticks + 1):
		colony.step()
		view = colony.read_view()
		var walkable: PackedByteArray = view["walkable"]
		sources = view["sources"]
		_check(int(sources[near]["stock"]) <= near_stock, "A finite source regrew in seed %d, tick %d." % [seed, tick])
		near_stock = sources[near]["stock"]
		if near_depletion_tick == 0 and near_stock == 0:
			near_depletion_tick = tick
		var current_far: int = sources[far]["stock"]
		if current_far < far_stock:
			if first_far_drop_tick == 0:
				first_far_drop_tick = tick
			if near_depletion_tick > 0 and tick > near_depletion_tick:
				far_drops_after_depletion += 1
			elif near_depletion_tick == 0:
				far_drops_before_depletion += 1
		far_stock = current_far

		var mass := _trail_mass(view["field"])
		peak_mass = maxf(peak_mass, mass)
		if mass > 0.001 and first_trail_tick == 0:
			first_trail_tick = tick
			trail_decay = _measure_unreinforced_decay(colony.capture(), mass)

		for worker: Dictionary in view["workers"]:
			var result := _record_worker(individuals, worker, seed, tick)
			var location := Vector2i(Vector2(worker["position"]).round())
			var index := location.x + location.y * size.x
			_check(location.x >= 0 and location.x < size.x and location.y >= 0 and location.y < size.y
				and walkable[index] != 0, "A worker left its passage in seed %d, tick %d." % [seed, tick])
			task_transitions += result.x
			care_or_rest_transitions += result.y
			continuous_motion_samples += result.z
		_check_sharing_pairs(view["workers"], seed, tick)

	var lengths: Array[int] = []
	var switching_workers := 0
	for record: Dictionary in individuals.values():
		lengths.append(record["positions"].size())
		if record["roles"].has("foraging") and record["roles"].size() > 1:
			switching_workers += 1
	lengths.sort()
	var path_range := Vector2i(lengths[0], lengths[-1]) if not lengths.is_empty() else Vector2i.ZERO
	var biology: Dictionary = view["biology"]
	var effects := {
		"discovery": biology["first_food_tick"] > 0 and biology["harvested"] > 0,
		"trail_build_and_decay": first_trail_tick > 0 and not trail_decay.is_empty() and trail_decay["final_mass"] < trail_decay["start_mass"],
		"depletion_and_far_foraging": near_depletion_tick > 0 and far_drops_after_depletion > 0,
		"crowding_exposure": biology["crowded_contacts"] > 0,
		"trail_deposition_limited": biology["trail_suppressed"] > 0,
		"trophallaxis": biology["transfer_events"] > 0 and biology["transfer_units"] > 0,
		"task_switching": switching_workers > 0 and care_or_rest_transitions > 0,
		"different_individual_paths": lengths.size() > 1 and path_range.x < path_range.y,
		"memory_choices": biology["memory_choices"] > 0,
		"continuous_movement": continuous_motion_samples > 0,
	}
	_check(biology["transfer_units"] >= biology["transfer_events"], "Positive transfers must move at least one quantum per event.")
	return {
		"seed": seed, "ticks": ticks, "invariants_passed": _failures == failures_before,
		"near_depletion_tick": near_depletion_tick, "first_far_stock_drop_tick": first_far_drop_tick,
		"far_stock_drop_ticks_before_depletion": far_drops_before_depletion,
		"far_stock_drop_ticks_after_depletion": far_drops_after_depletion,
		"ticks_after_near_depletion": ticks - near_depletion_tick if near_depletion_tick > 0 else 0,
		"first_trail_tick": first_trail_tick, "peak_trail_mass": snappedf(peak_mass, 0.001),
		"unreinforced_trail": trail_decay, "biology": biology, "unique_workers": individuals.size(),
		"workers_switching_task": switching_workers, "task_transitions": task_transitions,
		"transitions_involving_rest_or_sharing": care_or_rest_transitions,
		"continuous_motion_samples": continuous_motion_samples,
		"visited_cells_range": [path_range.x, path_range.y],
		"last_workers": view["workers"].size(), "goal_met": view["goal_met"],
		"observed_effects": effects,
	}


func _check_sharing_pairs(workers: Array, seed: int, tick: int) -> void:
	var sharing := {}
	for worker: Dictionary in workers:
		if worker["activity"] == "share":
			sharing[worker["id"]] = worker["interaction_partner"]
	for id: int in sharing:
		_check(sharing.get(sharing[id], -1) == id,
			"Sharing participants should start and finish together for seed %d, tick %d." % [seed, tick])


func _record_worker(individuals: Dictionary, worker: Dictionary, seed: int, tick: int) -> Vector3i:
	var worker_id: int = worker["id"]
	var position: Vector2 = worker["position"]
	var angle: float = worker["orientation"]
	var speed: float = worker["speed"]
	_check(position.is_finite() and is_finite(angle) and is_finite(speed) and speed >= 0.0,
		"Non-finite movement in seed %d, tick %d, worker %d." % [seed, tick, worker_id])
	_check(int(worker["crop"]) >= 0 and float(worker["energy"]) >= 0.0,
		"Negative physiological stock in seed %d, tick %d, worker %d." % [seed, tick, worker_id])
	var role := _role(worker["activity"])
	var record: Dictionary = individuals.get(worker_id, {
		"positions": {}, "roles": {}, "last_role": role, "last_position": position,
	})
	_check(position.distance_to(record["last_position"]) <= 0.5,
		"Movement skipped a passage in seed %d, tick %d, worker %d." % [seed, tick, worker_id])
	var previous: String = record["last_role"]
	record["positions"][Vector2i(position.round())] = true
	record["roles"][role] = true
	record["last_role"] = role
	record["last_position"] = position
	individuals[worker_id] = record
	var intermediate := int(speed > 0.0 and not position.is_equal_approx(position.round()))
	if role == previous:
		return Vector3i(0, 0, intermediate)
	var social_change := role in ["rest", "share"] or previous in ["rest", "share"]
	return Vector3i(1, int(social_change), intermediate)


func _measure_unreinforced_decay(snapshot: Dictionary, start_mass: float) -> Dictionary:
	var empty := Colony.new(0, Colony.Scenario.NATURAL).capture()
	empty["workers"] = []
	empty["field"] = snapshot["field"]
	var control := Colony.restore(empty)
	if control == null:
		_fail("Could not restore an unoccupied copy of the measured trail.")
		return {}
	var previous := start_mass
	for _tick in range(DECAY_TICKS):
		control.step()
		var current := _trail_mass(control.read_view()["field"])
		_check(current <= previous + 0.0001, "A trail with no workers grew during the decay control.")
		previous = current
	return {"ticks": DECAY_TICKS, "start_mass": start_mass, "final_mass": previous}


func _check_continuation(seed: int, horizon: int) -> void:
	var first := Colony.new(seed, Colony.Scenario.NATURAL)
	var second := Colony.new(seed, Colony.Scenario.NATURAL)
	for _tick in range(horizon):
		first.step()
		second.step()
	_check(first.capture() == second.capture(), "Repeated seed did not produce identical state.")
	var resumed := Colony.restore(first.capture())
	if resumed == null:
		_fail("Could not restore a natural-colony snapshot.")
		return
	for _tick in range(80):
		first.step()
		resumed.step()
	_check(first.capture() == resumed.capture(), "Natural-colony save did not preserve the experimental trajectory.")
	print(JSON.stringify({"experiment": "continuation", "seed": seed, "replay_ticks": horizon, "resume_ticks": 80,
		"identical": first.capture() == resumed.capture()}))


func _probe_local_sensing() -> void:
	var terrain := Terrain.new()
	var patch := Food.new(Terrain.FOOD_CELLS[0])
	var sources: Array[Food] = [patch]
	var field := PackedFloat32Array()
	field.resize(Terrain.SIZE.x * Terrain.SIZE.y)
	field[terrain.index_of(Vector2i(25, 10))] = 0.9
	var habitat := Habitat.new(terrain, sources, field)
	var focal := _worker_at(0, patch.cell + Vector2i.LEFT)
	var adjacent_population: Array[Worker] = [focal]
	var distal_population: Array[Worker] = [focal]
	for index in range(Habitat.CROWD_LIMIT):
		adjacent_population.append(_worker_at(index + 1, patch.cell))
		distal_population.append(_worker_at(index + 1, Vector2i(40, Terrain.SURFACE_Y)))
	habitat.index_workers(distal_population)
	var free := habitat.sense(focal)
	habitat.index_workers(adjacent_population)
	var crowded := habitat.sense(focal)
	_check(free.food_direction == Vector2i.RIGHT and crowded.food_direction == Vector2i.ZERO,
		"Matched local crowding should make the same food patch less attractive.")
	var junction := _worker_at(20, Vector2i(24, 10))
	var sensed := habitat.sense(junction)
	var up: int = sensed.directions.find(Vector2i.UP)
	var difference: float = absf(sensed.left[up] - sensed.right[up])
	_check(difference > 0.01, "An off-center pheromone signal must give different antennal samples.")
	print(JSON.stringify({"experiment": "local_sensing", "headcount_per_condition": adjacent_population.size(),
		"uncrowded_food_detected": free.food_direction != Vector2i.ZERO,
		"crowded_food_detected": crowded.food_direction != Vector2i.ZERO, "antenna_difference": difference}))


func _probe_trophallaxis_and_satiety(seeds: Array[int]) -> void:
	var donor := _worker_at(0, Terrain.NEST, 1.0, 1)
	var distant := _worker_at(1, Terrain.NEST + Vector2i(2, 0), 0.35)
	var recipient := _worker_at(1, Terrain.NEST, 0.35)
	var distance_result := donor.offer_food(distant)
	var before := donor.crop_units() + recipient.crop_units()
	var shared := donor.offer_food(recipient)
	var after := donor.crop_units() + recipient.crop_units()
	_check(distance_result == 0 and distant.crop_units() == 0, "Trophallaxis must require a local contact.")
	_check(shared == 1 and recipient.crop_units() == 1 and before == after,
		"A local transfer should redistribute one unit and conserve the pair's crop contents.")
	_check(donor.read_view().activity == "share" and recipient.read_view().activity == "share",
		"Both participants should enter the timed sharing interaction.")
	var second_donor := _worker_at(2, Terrain.NEST, 1.0, 1)
	_check(second_donor.offer_food(recipient) == 0, "A sharing worker cannot receive from a second donor simultaneously.")
	var full_recipient := _worker_at(1, Terrain.NEST, 0.35, recipient.crop_capacity())
	_check(second_donor.offer_food(full_recipient) == 0 and full_recipient.crop_units() == full_recipient.crop_capacity(),
		"A full recipient must not receive more food from a nearby donor.")
	var sharing_ticks: int = donor.capture()["busy_ticks"]
	_check(sharing_ticks > 1 and sharing_ticks == recipient.capture()["busy_ticks"],
		"Sharing synchronizes a time-bounded contact for both individuals.")
	var empty_departures := 0
	var full_departures := 0
	var policy := Policy.new(Policy.Mode.BALANCED)
	var route: Array[Vector2i] = [Vector2i.UP]
	var cues := _uniform_perception(route, true)
	for seed: int in seeds:
		var empty := _worker_at(0, Terrain.NEST)
		var full := _worker_at(0, Terrain.NEST, 1.0, empty.crop_capacity())
		empty.advance(cues, policy, _random(seed))
		full.advance(cues, policy, _random(seed))
		empty_departures += int(empty.speed > 0.0)
		full_departures += int(full.speed > 0.0)
	_check(empty_departures > full_departures, "Matched workers with full crops should initiate fewer trips.")
	var different_reception_thresholds := _probe_reception_thresholds()
	_check(different_reception_thresholds,
		"Individuals of the same morph and energy can respond differently to feeding opportunities.")
	print(JSON.stringify({"experiment": "social_metabolism", "seeds": seeds,
		"distant_transfer": distance_result, "local_transfer": shared, "pair_before": before, "pair_after": after,
		"empty_crop_departures": empty_departures, "full_crop_departures": full_departures,
		"sharing_ticks": sharing_ticks, "different_reception_thresholds": different_reception_thresholds}))


func _probe_reception_thresholds() -> bool:
	for percentage in range(1, 101):
		var energy := float(percentage) / 100.0
		var first := _worker_at(0, Terrain.NEST, energy)
		var second := _worker_at(1, Terrain.NEST, energy)
		if first.wants_food() != second.wants_food():
			return true
	return false


func _probe_route_memory(seeds: Array[int]) -> void:
	var junction := Vector2i(24, 10)
	var target := junction + Vector2i.RIGHT
	var route := PackedVector2Array([Vector2(junction), Vector2(target)])
	var experienced_ticks: Array[int] = []
	var naive_ticks: Array[int] = []
	var memory_choices := 0
	for seed: int in seeds:
		var experienced := _worker_at(0, junction)
		var memory := experienced.capture()
		memory["learned_path"] = route
		experienced.restore_motion(memory)
		var naive := _worker_at(0, junction)
		experienced_ticks.append(_time_to_reach_neighbor(experienced, target, seed))
		naive_ticks.append(_time_to_reach_neighbor(naive, target, seed))
		memory_choices += int(experienced.read_view()["learned_steps"])
	_check(memory_choices >= seeds.size(), "An experienced worker should use its own stored segment.")
	_check(experienced_ticks.reduce(func(total: int, sample: int) -> int: return total + sample, 0)
		< naive_ticks.reduce(func(total: int, sample: int) -> int: return total + sample, 0),
		"Stored routes should shorten travel to a known adjacent segment in matched scent-free trials.")
	print(JSON.stringify({"experiment": "private_route_memory", "seeds": seeds, "cutoff_ticks": 80,
		"learned_ticks": experienced_ticks, "naive_ticks": naive_ticks, "memory_choices": memory_choices}))


func _time_to_reach_neighbor(worker: Natural, target: Vector2i, seed: int) -> int:
	var terrain := Terrain.new()
	var policy := Policy.new(Policy.Mode.BALANCED)
	var random := _random(seed)
	for tick in range(1, 81):
		worker.advance(_uniform_perception(terrain.neighbors_from(worker.cell), false), policy, random)
		if worker.cell == target:
			return tick
	return 80


func _worker_at(id: int, location: Vector2i, energy: float = 1.0, crop: int = 0) -> Natural:
	var worker := Natural.new(id, Body.new(Body.Mode.LIGHT), Terrain.NEST)
	var state := worker.capture()
	state["cell"] = location
	state["position"] = Vector2(location)
	state["target"] = location
	state["trip_path"] = PackedVector2Array([Vector2(location)])
	state["energy"] = energy
	state["crop"] = crop
	state["departure_cooldown"] = 0
	worker.restore_motion(state)
	return worker


func _uniform_perception(directions: Array[Vector2i], at_nest: bool) -> Dictionary:
	var antenna := PackedFloat32Array()
	var crowd := PackedInt32Array()
	antenna.resize(directions.size())
	crowd.resize(directions.size())
	return {"directions": directions, "left": antenna, "right": antenna.duplicate(), "crowd": crowd,
		"food_direction": Vector2i.ZERO, "at_nest": at_nest, "crowd_here": 0}


func _random(seed: int) -> RandomNumberGenerator:
	var random := RandomNumberGenerator.new()
	random.seed = seed
	return random


func _role(activity: String) -> String:
	if activity in ["search", "trail", "return"]:
		return "foraging"
	return activity


func _source_index(sources: Array, finite: bool) -> int:
	for index in range(sources.size()):
		if sources[index].has("finite") and sources[index]["finite"] == finite:
			return index
	return -1


func _trail_mass(field: PackedFloat32Array) -> float:
	var sum := 0.0
	for concentration: float in field:
		sum += concentration
	return sum


func _check(condition: bool, message: String) -> void:
	if not condition:
		_fail(message)


func _fail(message: String) -> void:
	_failures += 1
	push_error(message)
