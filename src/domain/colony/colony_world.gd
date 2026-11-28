class_name ColonyWorld
extends RefCounted

const Terrain = preload("res://src/domain/colony/terrain.gd")
const BodyDesign = preload("res://src/domain/colony/body_design.gd")
const ForagingPolicy = preload("res://src/domain/colony/foraging_policy.gd")
const FoodPatch = preload("res://src/domain/colony/food_patch.gd")
const Worker = preload("res://src/domain/colony/worker.gd")
const NaturalWorker = preload("res://src/domain/colony/natural_worker.gd")
const LocalHabitat = preload("res://src/domain/colony/local_habitat.gd")
const Brood = preload("res://src/domain/colony/brood.gd")
const SupplyLedger = preload("res://src/domain/colony/supply_ledger.gd")

enum Scenario { LEGACY, SUPPLY_CRISIS, NATURAL }

const START_WORKERS := 12
const START_RESERVE := 8
const MAX_POPULATION := 32
const MAX_BROOD := 3
const NEST_SAFETY_RESERVE := 6
const GOAL_WORKERS := 18
const GOAL_RESERVE := 22
const NATURAL_GOAL_WORKERS := START_WORKERS + 2
const GOAL_DURATION := 120
const TRAIL_RETENTION := 0.99
const NEAR_STOCK := 24
const FAR_SOURCE := Vector2i(45, Terrain.SURFACE_Y)
const FAR_RENEWAL_TICKS := 5
const NATURAL_TRAIL_RETENTION := 0.995
const NATURAL_METRICS := {
	"first_food_tick": 0, "harvested": 0, "transfer_units": 0, "transfer_events": 0,
	"crowded_contacts": 0, "trail_deposited": 0.0, "trail_suppressed": 0.0,
	"memory_choices": 0, "exploration_choices": 0, "outbound_departures": 0,
}

var _terrain: Terrain
var _random := RandomNumberGenerator.new()
var _policy: ForagingPolicy
var _future_body: BodyDesign
var _sources: Array[FoodPatch] = []
var _workers: Array[Worker] = []
var _brood: Array[Brood] = []
var _field := PackedFloat32Array()
var _supply := SupplyLedger.new()
var _scenario: int
var _tick := 0
var _reserve := START_RESERVE
var _deliveries := 0
var _goal_progress := 0
var _next_id := 0
var _habitat: LocalHabitat
var _biology := NATURAL_METRICS.duplicate()
var _natural_income := 0


func _init(seed: int = 42, scenario: int = Scenario.SUPPLY_CRISIS) -> void:
	_terrain = Terrain.new()
	_random.seed = seed
	_scenario = scenario
	_policy = ForagingPolicy.new(ForagingPolicy.Mode.BALANCED)
	_future_body = BodyDesign.new(BodyDesign.Mode.LIGHT)
	_field.resize(Terrain.SIZE.x * Terrain.SIZE.y)
	if _scenario != Scenario.LEGACY:
		_sources.append(FoodPatch.new(Terrain.FOOD_CELLS[0], NEAR_STOCK, 0))
		_sources.append(FoodPatch.new(FAR_SOURCE, FoodPatch.CAPACITY, FAR_RENEWAL_TICKS))
	else:
		for cell: Vector2i in Terrain.FOOD_CELLS:
			_sources.append(FoodPatch.new(cell))
	if _scenario == Scenario.NATURAL:
		_habitat = LocalHabitat.new(_terrain, _sources, _field)
	for _index in range(START_WORKERS):
		_workers.append(_make_worker(_claim_id(), _future_body))


func set_behavior(mode: int) -> void:
	if ForagingPolicy.accepts(mode):
		_policy = ForagingPolicy.new(mode)


func set_morphology(mode: int) -> void:
	if BodyDesign.accepts(mode):
		_future_body = BodyDesign.new(mode)


func step() -> void:
	_tick += 1
	var previous_reserve := _reserve
	var previous_deliveries := _deliveries
	var empty_returns := 0
	for source: FoodPatch in _sources:
		source.regrow(_tick)
	if _scenario == Scenario.NATURAL:
		_habitat.index_workers(_workers)
		for worker: NaturalWorker in _workers:
			if _process_natural_contact(worker):
				empty_returns += 1
		for worker: NaturalWorker in _workers:
			_move_natural_worker(worker)
	else:
		for worker: Worker in _workers:
			if _process_worker(worker):
				empty_returns += 1
	_workers = _workers.filter(func(worker: Worker) -> bool: return worker.is_alive())
	_update_trails()
	_develop_brood()
	_begin_brood()
	var income := _deliveries - previous_deliveries if _scenario != Scenario.NATURAL else _natural_income
	_supply.record(_tick, income, previous_reserve + income - _reserve, empty_returns)
	_natural_income = 0
	_update_goal()


func read_view() -> Dictionary:
	var sources: Array[Dictionary] = []
	for source: FoodPatch in _sources:
		sources.append(source.read_view())
	var workers: Array[Dictionary] = []
	for worker: Worker in _workers:
		workers.append(worker.read_view())
	return {
		"world_size": Terrain.SIZE, "surface_y": Terrain.SURFACE_Y,
		"nest": Terrain.NEST, "walkable": _terrain.read_walkable(),
		"sources": sources, "workers": workers, "field": _field.duplicate(),
		"supply": _supply.read_view(), "supply_crisis": _scenario != Scenario.LEGACY,
		"biology": _biology.duplicate() if _scenario == Scenario.NATURAL else {},
		"tick": _tick, "reserve": _reserve, "brood": _brood.size(), "deliveries": _deliveries,
		"behavior": _policy.mode, "morphology": _future_body.mode, "goal_met": _goal_progress == GOAL_DURATION,
		"goal_workers": NATURAL_GOAL_WORKERS if _scenario == Scenario.NATURAL else GOAL_WORKERS,
		"goal_reserve": NEST_SAFETY_RESERVE if _scenario == Scenario.NATURAL else GOAL_RESERVE,
		"goal_progress": _goal_progress, "goal_duration": GOAL_DURATION,
	}


func capture() -> Dictionary:
	var stocks: Array[int] = []
	for source: FoodPatch in _sources:
		stocks.append(source.stock())
	var workers: Array[Dictionary] = []
	for worker: Worker in _workers:
		workers.append(worker.capture())
	var brood: Array[Dictionary] = []
	for individual: Brood in _brood:
		brood.append(individual.capture())
	var state := {
		"rng": _random.state, "behavior": _policy.mode, "morphology": _future_body.mode,
		"scenario": _scenario, "supply": _supply.capture(),
		"tick": _tick, "reserve": _reserve, "deliveries": _deliveries,
		"goal_progress": _goal_progress, "next_id": _next_id,
		"stocks": stocks, "workers": workers, "brood": brood, "field": _field.duplicate(),
	}
	if _scenario == Scenario.NATURAL:
		state["biology"] = _biology.duplicate()
	return state


static func restore(snapshot: Dictionary) -> ColonyWorld:
	var terrain := Terrain.new()
	if not _valid_snapshot(snapshot, terrain):
		return null

	var world := new(42, snapshot.get("scenario", Scenario.LEGACY))
	world._random.state = snapshot.rng
	world.set_behavior(snapshot.behavior)
	world.set_morphology(snapshot.morphology)
	world._tick = snapshot.tick
	world._reserve = snapshot.reserve
	world._deliveries = snapshot.deliveries
	world._goal_progress = snapshot.goal_progress
	world._next_id = snapshot.next_id
	for index in range(world._sources.size()):
		world._sources[index].restore_stock(snapshot.stocks[index])
	if snapshot.has("supply"):
		world._supply.restore(snapshot.supply)
	world._workers.clear()
	for data: Dictionary in snapshot.workers:
		var worker := world._make_worker(data.id, BodyDesign.new(data.body))
		worker.restore_motion(data)
		world._workers.append(worker)
	for data: Dictionary in snapshot.brood:
		world._brood.append(Brood.new(data.id, BodyDesign.new(data.body), data.age))
	world._field = snapshot.field.duplicate()
	if world._scenario == Scenario.NATURAL:
		world._biology = snapshot.biology.duplicate()
		world._habitat = LocalHabitat.new(world._terrain, world._sources, world._field)
	return world


func _process_worker(worker: Worker) -> bool:
	var returned_empty := false
	if worker.cell == Terrain.NEST:
		returned_empty = worker.finish_empty_trip_at_nest()
		var delivered := worker.unload_at_nest()
		_reserve += delivered
		_deliveries += delivered
		if worker.is_hungry() and _reserve > 0:
			_reserve -= 1
			worker.feed_at_nest()
		if worker.is_hungry():
			worker.wait_for_food()
			return returned_empty
	elif worker.can_forage():
		for source: FoodPatch in _sources:
			if worker.cell == source.cell:
				worker.harvest_at(source)
				break

	var directions := _terrain.neighbors_from(worker.cell)
	var scent := PackedFloat32Array()
	var food_direction := Vector2i.ZERO
	for direction: Vector2i in directions:
		var neighbor := worker.cell + direction
		scent.append(_field[_terrain.index_of(neighbor)])
		for source: FoodPatch in _sources:
			if source.cell == neighbor and source.stock() > 0:
				food_direction = direction
	worker.move(directions, scent, food_direction, _policy, _random)
	return returned_empty


func _process_natural_contact(worker: NaturalWorker) -> bool:
	var start := worker.cell
	var in_chamber := LocalHabitat.in_chamber(start)
	var returned_empty := false
	if worker.is_available():
		if in_chamber:
			returned_empty = worker.finish_empty_trip_at_nest()
			_deliveries += worker.finish_food_trip_at_nest()
		var source := _habitat.food_at(start)
		if source != null and worker.can_drink() and (source.is_exhausted() or _habitat.can_approach_food(start)):
			var before := source.stock()
			worker.begin_drinking(source)
			var amount := before - source.stock()
			if amount > 0:
				_biology.harvested += amount
				if _biology.first_food_tick == 0:
					_biology.first_food_tick = _tick
		if worker.is_available() and worker.can_donate():
			var given := _share_with_neighbor(worker)
			if given == 0 and in_chamber and _reserve < GOAL_RESERVE + START_RESERVE:
				var stored := worker.use_for_care(1)
				_reserve += stored
				_natural_income += stored
	return returned_empty


func _move_natural_worker(worker: NaturalWorker) -> void:
	var sensing := _habitat.sense(worker) if worker.at_center() else {}
	var in_chamber := LocalHabitat.in_chamber(worker.cell)
	worker.advance(sensing, _policy, _random)
	var result := worker.read_view()
	match result.get("decision", ""):
		"memory": _biology.memory_choices += 1
		"explore": _biology.exploration_choices += 1
	if in_chamber and not LocalHabitat.in_chamber(worker.cell) and result.activity in ["search", "trail"]:
		_biology.outbound_departures += 1


func _share_with_neighbor(donor: NaturalWorker) -> int:
	for recipient: NaturalWorker in _habitat.contacts(donor):
		if recipient.wants_food():
			var amount := donor.offer_food(recipient)
			if amount > 0:
				_biology.transfer_units += amount
				_biology.transfer_events += 1
				return amount
	return 0


func _update_trails() -> void:
	var retention := NATURAL_TRAIL_RETENTION if _scenario == Scenario.NATURAL else TRAIL_RETENTION
	for index in range(_field.size()):
		_field[index] *= retention
	for worker: Worker in _workers:
		var strength := worker.trail_strength()
		if strength > 0.0:
			if _scenario == Scenario.NATURAL:
				_deposit_natural_trail(worker)
			else:
				var index := _terrain.index_of(worker.cell)
				_field[index] = minf(1.0, _field[index] + strength)


func _deposit_natural_trail(worker: NaturalWorker) -> void:
	if worker.speed <= 0.0:
		return
	var tile := Vector2i(worker.position.round())
	var index := _terrain.index_of(tile)
	var concentration := _field[index]
	var density := maxi(0, _habitat.density(tile) - 1)
	var potential := worker.trail_strength() * worker.speed
	var added := minf(1.0 - concentration, potential * (1.0 - concentration) / (1.0 + 0.5 * density))
	_field[index] += added
	_biology.trail_deposited += added
	_biology.trail_suppressed += potential - added
	if density > 0:
		_biology.crowded_contacts += 1


func _develop_brood() -> void:
	var developing: Array[Brood] = []
	for individual: Brood in _brood:
		if individual.develop():
			_workers.append(_make_worker(individual.id, individual.body))
		else:
			developing.append(individual)
	_brood = developing


func _begin_brood() -> void:
	if (
		_workers.is_empty()
		or _brood.size() >= MAX_BROOD
		or _workers.size() + _brood.size() >= MAX_POPULATION
		or _reserve < NEST_SAFETY_RESERVE + _future_body.brood_cost
	):
		return
	_reserve -= _future_body.brood_cost
	_brood.append(Brood.new(_claim_id(), _future_body))


func _claim_id() -> int:
	var id := _next_id
	_next_id += 1
	return id


func _make_worker(id: int, design: BodyDesign) -> Worker:
	if _scenario == Scenario.NATURAL:
		var worker := NaturalWorker.new(id, design, Terrain.NEST)
		if id % 4 == 0:
			worker.setup_resident()
		return worker
	return Worker.new(id, design, Terrain.NEST)


func _update_goal() -> void:
	if _goal_progress == GOAL_DURATION:
		return
	var supplied := _scenario == Scenario.LEGACY or (_sources[0].is_exhausted() and _supply.is_sustained())
	var workers_required := GOAL_WORKERS
	var reserve_required := GOAL_RESERVE
	if _scenario == Scenario.NATURAL:
		workers_required = NATURAL_GOAL_WORKERS
		reserve_required = NEST_SAFETY_RESERVE
	if supplied and _workers.size() >= workers_required and _reserve >= reserve_required:
		_goal_progress += 1
	else:
		_goal_progress = 0


static func _valid_snapshot(snapshot: Dictionary, terrain: Terrain) -> bool:
	var scenario: Variant = snapshot.get("scenario", Scenario.LEGACY)
	if (
		not _integer_in(scenario, Scenario.LEGACY, Scenario.NATURAL)
		or typeof(snapshot.get("rng")) != TYPE_INT
		or not ForagingPolicy.accepts(snapshot.get("behavior"))
		or not BodyDesign.accepts(snapshot.get("morphology"))
		or not _integer_in(snapshot.get("tick"), 0, 1_000_000_000)
		or not _integer_in(snapshot.get("reserve"), 0, 1_000_000_000)
		or not _integer_in(snapshot.get("deliveries"), 0, 1_000_000_000)
		or not _integer_in(snapshot.get("goal_progress"), 0, GOAL_DURATION)
		or not _integer_in(snapshot.get("next_id"), START_WORKERS, 1_000_000_000)
		or typeof(snapshot.get("stocks")) != TYPE_ARRAY
		or typeof(snapshot.get("workers")) != TYPE_ARRAY
		or typeof(snapshot.get("brood")) != TYPE_ARRAY
		or typeof(snapshot.get("field")) != TYPE_PACKED_FLOAT32_ARRAY
	):
		return false
	if snapshot.has("scenario") or snapshot.has("supply"):
		if not SupplyLedger.accepts(snapshot.get("supply"), snapshot.tick, MAX_POPULATION):
			return false
	if scenario == Scenario.NATURAL and not _valid_biology(snapshot.get("biology")):
		return false
	if (
		snapshot.stocks.size() != Terrain.FOOD_CELLS.size()
		or snapshot.workers.size() + snapshot.brood.size() > MAX_POPULATION
		or snapshot.brood.size() > MAX_BROOD
		or snapshot.field.size() != Terrain.SIZE.x * Terrain.SIZE.y
	):
		return false
	for index in range(snapshot.stocks.size()):
		var capacity := NEAR_STOCK if index == 0 and scenario != Scenario.LEGACY else FoodPatch.CAPACITY
		if not _integer_in(snapshot.stocks[index], 0, capacity):
			return false
	for strength: float in snapshot.field:
		if not is_finite(strength) or strength < 0.0 or strength > 1.0:
			return false
	var ids := {}
	for data: Variant in snapshot.workers:
		if not _valid_individual(data, ids, snapshot.next_id) or not _valid_worker(data, terrain):
			return false
		if scenario == Scenario.NATURAL and not NaturalWorker.valid_motion(data, terrain):
			return false
	for data: Variant in snapshot.brood:
		if not _valid_individual(data, ids, snapshot.next_id):
			return false
		var design := BodyDesign.new(data.body)
		if not _integer_in(data.get("age"), 0, design.development_ticks - 1):
			return false
	return true


static func _valid_biology(value: Variant) -> bool:
	if not value is Dictionary or value.size() != NATURAL_METRICS.size():
		return false
	for key: String in NATURAL_METRICS:
		var count: Variant = value.get(key)
		if typeof(count) != typeof(NATURAL_METRICS[key]) or not is_finite(float(count)) or count < 0:
			return false
	return true


static func _valid_individual(data: Variant, used_ids: Dictionary, next_id: int) -> bool:
	if (
		typeof(data) != TYPE_DICTIONARY
		or not _integer_in(data.get("id"), 0, next_id - 1)
		or not BodyDesign.accepts(data.get("body"))
		or used_ids.has(data.id)
	):
		return false
	used_ids[data.id] = true
	return true


static func _valid_worker(data: Dictionary, terrain: Terrain) -> bool:
	var design := BodyDesign.new(data.body)
	var energy: Variant = data.get("energy")
	var empty_return: Variant = data.get("empty_return", false)
	return (
		typeof(data.get("cell")) == TYPE_VECTOR2I
		and terrain.contains(data.cell)
		and typeof(data.get("heading")) == TYPE_VECTOR2I
		and data.heading in Terrain.DIRECTIONS
		and typeof(energy) == TYPE_FLOAT and energy > 0.0 and energy <= 1.0
		and _integer_in(data.get("cargo"), 0, design.capacity)
		and typeof(empty_return) == TYPE_BOOL and (not empty_return or data.cargo == 0)
		and _integer_in(data.get("trail_age"), 0, 1_000_000_000)
		and _integer_in(data.get("movement_wait"), 0, design.movement_interval - 1)
	)


static func _integer_in(value: Variant, minimum: int, maximum: int) -> bool:
	return typeof(value) == TYPE_INT and value >= minimum and value <= maximum
