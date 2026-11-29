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
const NaturalBrood = preload("res://src/domain/colony/natural_brood.gd")
const Queen = preload("res://src/domain/colony/queen.gd")
const Excavation = preload("res://src/domain/colony/excavation.gd")
const SupplyLedger = preload("res://src/domain/colony/supply_ledger.gd")

enum Scenario { LEGACY, SUPPLY_CRISIS, NATURAL, FINE, MICRO }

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
const FINE_FOOD_X := [45, 67, 40, 59, 51]
const FINE_NECTAR_STOCK := 20
const NATURAL_TRAIL_RETENTION := 0.995
const NEST_LIFE_VERSION := 1
const DIG_TICKS := 9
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
var _protein_fed := 0
var _queen: Queen
var _excavation: Excavation
var _dig_targets: Dictionary[int, Vector2i] = {}


func _init(seed: int = 42, scenario: int = Scenario.SUPPLY_CRISIS) -> void:
	_terrain = Terrain.new(_has_diet(scenario), scenario == Scenario.MICRO)
	_random.seed = seed
	_scenario = scenario
	_policy = ForagingPolicy.new(ForagingPolicy.Mode.BALANCED)
	_future_body = BodyDesign.new(BodyDesign.Mode.LIGHT)
	_field.resize(_terrain.trail_size().x * _terrain.trail_size().y)
	if _has_diet(_scenario):
		_set_fine_food()
	elif _scenario != Scenario.LEGACY:
		_sources.append(FoodPatch.new(Terrain.FOOD_CELLS[0], NEAR_STOCK, 0))
		_sources.append(FoodPatch.new(FAR_SOURCE, FoodPatch.CAPACITY, FAR_RENEWAL_TICKS))
	else:
		for cell: Vector2i in Terrain.FOOD_CELLS:
			_sources.append(FoodPatch.new(cell))
	if _has_individual_behavior(_scenario):
		_habitat = LocalHabitat.new(_terrain, _sources, _field)
		_queen = Queen.new(_terrain.nest)
		_excavation = Excavation.new(_terrain)
	for _index in range(START_WORKERS):
		_workers.append(_make_worker(_claim_id(), _future_body))


func _set_fine_food() -> void:
	var y := _terrain.surface_y
	var scale := _terrain.resolution
	_sources.assign([
		FoodPatch.new(Vector2i(FINE_FOOD_X[0] * scale + scale / 4, y), FINE_NECTAR_STOCK, 0, FoodPatch.Kind.NECTAR),
		FoodPatch.new(Vector2i(FINE_FOOD_X[1] * scale + scale / 4, y), FoodPatch.CAPACITY, FAR_RENEWAL_TICKS, FoodPatch.Kind.HONEYDEW),
		FoodPatch.new(Vector2i(FINE_FOOD_X[2] * scale + scale / 4, y), FoodPatch.CAPACITY, 0, FoodPatch.Kind.INSECT),
		FoodPatch.new(Vector2i(FINE_FOOD_X[3] * scale + scale / 4, y), FoodPatch.CAPACITY, 0, FoodPatch.Kind.INSECT),
		FoodPatch.new(Vector2i(FINE_FOOD_X[4] * scale + scale / 4, y), FoodPatch.CAPACITY, FAR_RENEWAL_TICKS, FoodPatch.Kind.HONEYDEW),
	])


static func _has_individual_behavior(scenario: Variant) -> bool:
	return scenario == Scenario.NATURAL or _has_diet(scenario)


static func _has_diet(scenario: Variant) -> bool:
	return scenario in [Scenario.FINE, Scenario.MICRO]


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
	if _has_individual_behavior(_scenario):
		_queen.tick()
		_habitat.index_workers(_workers)
		for worker: NaturalWorker in _workers:
			if _process_natural_contact(worker):
				empty_returns += 1
		for worker: NaturalWorker in _workers:
			_move_natural_worker(worker)
		_finish_nest_work()
	else:
		for worker: Worker in _workers:
			if _process_worker(worker):
				empty_returns += 1
	_workers = _workers.filter(func(worker: Worker) -> bool: return worker.is_alive())
	_update_trails()
	_develop_brood()
	_begin_brood()
	var income := _deliveries - previous_deliveries if not _has_individual_behavior(_scenario) else _natural_income
	_supply.record(_tick, income, previous_reserve + income - _reserve, empty_returns)
	_natural_income = 0
	_update_goal()


func read_view() -> Dictionary:
	var sources: Array[Dictionary] = []
	var liquid_sources := {}
	for source: FoodPatch in _sources:
		var source_view := source.read_view()
		sources.append(source_view)
		if source.kind != FoodPatch.Kind.INSECT:
			liquid_sources[source.cell] = source_view.kind
	var workers: Array[Dictionary] = []
	for worker: Worker in _workers:
		var worker_view := worker.read_view()
		var source_kind := ""
		if worker is NaturalWorker and worker_view.get("food_return_kind", "") == "sugar":
			var source_cell: Variant = (worker as NaturalWorker).liquid_return_source_cell()
			source_kind = liquid_sources.get(source_cell, "")
		worker_view["food_return_source_kind"] = source_kind
		workers.append(worker_view)
	var view := {
		"world_size": _terrain.size, "surface_y": _terrain.surface_y,
		"nest": _terrain.nest, "walkable": _terrain.read_walkable(),
		"sources": sources, "workers": workers, "field": _field.duplicate(),
		"supply": _supply.read_view(), "supply_crisis": _scenario != Scenario.LEGACY,
		"biology": _biology.duplicate() if _has_individual_behavior(_scenario) else {},
		"tick": _tick, "reserve": _reserve, "brood": _brood.size(), "deliveries": _deliveries,
		"behavior": _policy.mode, "morphology": _future_body.mode, "goal_met": _goal_progress == GOAL_DURATION,
		"goal_workers": NATURAL_GOAL_WORKERS if _has_individual_behavior(_scenario) else GOAL_WORKERS,
		"goal_reserve": NEST_SAFETY_RESERVE if _has_individual_behavior(_scenario) else GOAL_RESERVE,
		"goal_progress": _goal_progress, "goal_duration": GOAL_DURATION,
	}
	if _has_individual_behavior(_scenario):
		var brood_items: Array[Dictionary] = []
		for individual: NaturalBrood in _brood:
			brood_items.append(individual.read_view())
		view.merge({
			"queen": _queen.read_view(), "brood_items": brood_items,
			"excavation": _excavation.read_view(),
		})
	if _has_diet(_scenario):
		view["fine_terrain"] = true
		view["protein_fed"] = _protein_fed
	if _terrain.micro:
		view["terrain_resolution"] = _terrain.resolution
		view["field_size"] = _terrain.trail_size()
	return view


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
	if _has_individual_behavior(_scenario):
		state["biology"] = _biology.duplicate()
		state["nest_life_version"] = NEST_LIFE_VERSION
		state["nest_life"] = {
			"queen": _queen.capture(), "excavation": _excavation.capture(),
			"dig_targets": _dig_targets.duplicate(),
		}
	if _has_diet(_scenario):
		state["protein_fed"] = _protein_fed
	return state


static func restore(snapshot: Dictionary) -> ColonyWorld:
	var terrain := Terrain.new(_has_diet(snapshot.get("scenario")), snapshot.get("scenario") == Scenario.MICRO)
	var nest: Variant = snapshot.get("nest_life")
	var excavation: Excavation
	if snapshot.has("nest_life_version") and (
		not _integer_in(snapshot.nest_life_version, NEST_LIFE_VERSION, NEST_LIFE_VERSION)
		or not snapshot.has("nest_life")
	):
		return null
	if snapshot.has("nest_life"):
		if (
			not _has_individual_behavior(snapshot.get("scenario", Scenario.LEGACY))
			or not nest is Dictionary
			or not nest.get("queen") is Dictionary
			or not nest.get("dig_targets") is Dictionary
			or not nest.get("excavation") is Dictionary
		):
			return null
		excavation = Excavation.restore(nest.get("excavation"), terrain)
		if excavation == null or not Queen.accepts(nest.queen, terrain):
			return null
	if not _valid_snapshot(snapshot, terrain):
		return null

	var world := new(42, snapshot.get("scenario", Scenario.LEGACY))
	world._terrain = terrain
	world._random.state = snapshot.rng
	world.set_behavior(snapshot.behavior)
	world.set_morphology(snapshot.morphology)
	world._tick = snapshot.tick
	world._reserve = snapshot.reserve
	world._deliveries = snapshot.deliveries
	world._goal_progress = snapshot.goal_progress
	world._next_id = snapshot.next_id
	if _has_diet(world._scenario):
		world._protein_fed = snapshot.protein_fed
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
		var design := BodyDesign.new(data.body)
		if nest != null:
			world._brood.append(NaturalBrood.restore(data, terrain))
		elif _has_individual_behavior(world._scenario):
			world._brood.append(NaturalBrood.new(data.id, design, Terrain.NEST, data.age))
		else:
			world._brood.append(Brood.new(data.id, design, data.age))
	world._field = snapshot.field.duplicate()
	if _has_individual_behavior(world._scenario):
		world._biology = snapshot.biology.duplicate()
		world._habitat = LocalHabitat.new(world._terrain, world._sources, world._field)
		world._excavation = excavation if excavation != null else Excavation.new(terrain)
		if nest != null:
			world._queen = Queen.restore(nest.queen, terrain)
			for id: int in nest.dig_targets:
				world._dig_targets[id] = nest.dig_targets[id]
		world._sync_brood_carriers()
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
	var in_chamber := _habitat.in_chamber(start)
	var returned_empty := false
	if worker.is_available():
		if in_chamber:
			returned_empty = worker.finish_empty_trip_at_nest()
			_deliveries += worker.finish_food_trip_at_nest()
		if _handle_soil_load(worker) or (in_chamber and _tend_nest(worker)):
			return returned_empty
		var source := _habitat.reachable_food(worker)
		if source != null and (source.is_exhausted() or _habitat.can_approach_food(source.cell)):
			_harvest_local_food(worker, source)
		if worker.is_available() and worker.can_donate():
			var given := _share_with_neighbor(worker)
			if given == 0 and in_chamber and _reserve < GOAL_RESERVE + START_RESERVE:
				var stored := worker.use_for_care(1)
				_reserve += stored
				_natural_income += stored
	return returned_empty


func _harvest_local_food(worker: NaturalWorker, source: FoodPatch) -> void:
	var before := source.stock()
	if source.kind == FoodPatch.Kind.INSECT:
		if source.is_exhausted():
			worker.check_exhausted_insect(source)
		elif worker.responds_to_protein(_tick):
			worker.collect_protein(source)
	elif worker.can_drink():
		worker.begin_drinking(source)
	var amount := before - source.stock()
	if amount > 0:
		_biology.harvested += amount
		if _biology.first_food_tick == 0:
			_biology.first_food_tick = _tick


func _tend_nest(worker: NaturalWorker) -> bool:
	for individual: NaturalBrood in _brood:
		if _has_diet(_scenario):
			if individual.wants_food() and worker.can_reach(Vector2(individual.cell), worker.contact_range()):
				worker.observe_brood_need()
			var protein := individual.feed_protein_from(worker)
			if protein > 0:
				_protein_fed += protein
				return true
			continue
		var distributed := individual.feed_from(worker)
		if distributed > 0:
			_natural_income += distributed
			return true
	var distributed := _queen.feed_from(worker)
	if distributed > 0:
		_natural_income += distributed
		return true
	for individual: NaturalBrood in _brood:
		if individual.cell != _queen.cell or individual.stage() != "egg":
			continue
		var offset := Vector2i.LEFT if individual.id % 2 == 0 else Vector2i.RIGHT
		if _terrain.micro and offset not in _terrain.neighbors_from(individual.cell):
			continue
		if individual.carry_toward(individual.cell + offset, worker, _terrain):
			return true
	if worker.responds_to_soil(_habitat.density(worker.cell) - 1, _tick):
		var target := _excavation.target_from(worker.cell)
		if target != NaturalWorker.NO_CELL and worker.begin_service("dig", DIG_TICKS):
			_dig_targets[worker.id] = target
			worker.face_contact(Vector2(target))
			return true
	return false


func _handle_soil_load(worker: NaturalWorker) -> bool:
	if _dig_targets.has(worker.id):
		var target: Vector2i = _dig_targets[worker.id]
		_dig_targets.erase(worker.id)
		if _excavation.dig(worker.cell, target, worker.id):
			var neighbors := _terrain.neighbors_from(worker.cell) if _terrain.micro else Terrain.DIRECTIONS
			for direction: Vector2i in [Vector2i.LEFT, Vector2i.RIGHT, Vector2i.UP, Vector2i.DOWN]:
				var destination := worker.cell + direction
				if (destination != target and direction in neighbors and _terrain.contains(destination)
					and worker.travel_for_service(destination, "carry_soil")):
					return true
			_excavation.deposit(worker.cell, worker.id)
			worker.begin_service("rest", 2)
			return true
	if _excavation.has_load(worker.id) and _excavation.deposit(worker.cell, worker.id):
		return worker.begin_service("rest", 2)
	return false


func _finish_nest_work() -> void:
	_sync_brood_carriers()
	for worker: NaturalWorker in _workers:
		if not worker.is_alive():
			_dig_targets.erase(worker.id)
			if _excavation.has_load(worker.id):
				_excavation.deposit(worker.cell, worker.id)


func _sync_brood_carriers() -> void:
	var carriers: Dictionary[int, NaturalWorker] = {}
	for worker: NaturalWorker in _workers:
		if worker.is_alive():
			carriers[worker.id] = worker
	for individual: NaturalBrood in _brood:
		if individual.carrier_id() != -1:
			individual.update_carrier(carriers.get(individual.carrier_id()))


func _move_natural_worker(worker: NaturalWorker) -> void:
	var sensing := _habitat.sense(worker, _tick) if worker.at_center() else {}
	var in_chamber := _habitat.in_chamber(worker.cell)
	worker.advance(sensing, _policy, _random)
	var result := worker.read_view()
	match result.get("decision", ""):
		"memory": _biology.memory_choices += 1
		"explore": _biology.exploration_choices += 1
	if in_chamber and not _habitat.in_chamber(worker.cell) and result.activity in ["search", "trail"]:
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
	var retention := NATURAL_TRAIL_RETENTION if _has_individual_behavior(_scenario) else TRAIL_RETENTION
	for index in range(_field.size()):
		_field[index] *= retention
	for worker: Worker in _workers:
		var strength := worker.trail_strength()
		if strength > 0.0:
			if _has_individual_behavior(_scenario):
				_deposit_natural_trail(worker)
			else:
				var index := _terrain.index_of(worker.cell)
				_field[index] = minf(1.0, _field[index] + strength)


func _deposit_natural_trail(worker: NaturalWorker) -> void:
	if worker.speed <= 0.0:
		return
	var tile := Vector2i(worker.position.round())
	var index := _terrain.trail_index_of(tile)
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
			var cell := (individual as NaturalBrood).cell if _has_individual_behavior(_scenario) else _terrain.nest
			_workers.append(_make_worker(individual.id, individual.body, cell))
		else:
			developing.append(individual)
	_brood = developing


func _begin_brood() -> void:
	if (
		_workers.is_empty()
		or _brood.size() >= MAX_BROOD
		or _workers.size() + _brood.size() >= MAX_POPULATION
	):
		return
	if _has_individual_behavior(_scenario):
		if _queen.lay_egg():
			_brood.append(NaturalBrood.new(_claim_id(), _future_body, _queen.cell))
		return
	if _reserve < NEST_SAFETY_RESERVE + _future_body.brood_cost:
		return
	_reserve -= _future_body.brood_cost
	_brood.append(Brood.new(_claim_id(), _future_body))


func _claim_id() -> int:
	var id := _next_id
	_next_id += 1
	return id


func _make_worker(id: int, design: BodyDesign, cell: Vector2i = Vector2i(-1, -1)) -> Worker:
	if _has_individual_behavior(_scenario):
		var worker := NaturalWorker.new(id, design, _terrain.nest if cell.x < 0 else cell, _terrain.fine, _terrain.resolution, _terrain)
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
	if _has_individual_behavior(_scenario):
		workers_required = NATURAL_GOAL_WORKERS
		reserve_required = NEST_SAFETY_RESERVE
	if supplied and _workers.size() >= workers_required and _reserve >= reserve_required:
		_goal_progress += 1
	else:
		_goal_progress = 0


static func _valid_snapshot(snapshot: Dictionary, terrain: Terrain) -> bool:
	var scenario: Variant = snapshot.get("scenario", Scenario.LEGACY)
	if (
		not _integer_in(scenario, Scenario.LEGACY, Scenario.MICRO)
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
	if _has_individual_behavior(scenario) and not _valid_biology(snapshot.get("biology")):
		return false
	var expected_sources := FINE_FOOD_X.size() if _has_diet(scenario) else Terrain.FOOD_CELLS.size()
	if _has_diet(scenario) and (
		not snapshot.has_all(["nest_life", "nest_life_version"])
		or not _integer_in(snapshot.get("protein_fed"), 0, 1_000_000_000)
	):
		return false
	if (
		snapshot.stocks.size() != expected_sources
		or snapshot.workers.size() + snapshot.brood.size() > MAX_POPULATION
		or snapshot.brood.size() > MAX_BROOD
		or snapshot.field.size() != terrain.trail_size().x * terrain.trail_size().y
	):
		return false
	for index in range(snapshot.stocks.size()):
		var capacity := NEAR_STOCK if index == 0 and scenario != Scenario.LEGACY else FoodPatch.CAPACITY
		if index == 0 and _has_diet(scenario):
			capacity = FINE_NECTAR_STOCK
		if not _integer_in(snapshot.stocks[index], 0, capacity):
			return false
	for strength: float in snapshot.field:
		if not is_finite(strength) or strength < 0.0 or strength > 1.0:
			return false
	var ids := {}
	var workers_by_id := {}
	var has_nest := snapshot.has("nest_life")
	var migrating_natural: bool = scenario == Scenario.NATURAL and not has_nest
	for data: Variant in snapshot.workers:
		if not _valid_individual(data, ids, snapshot.next_id) or not _valid_worker(data, terrain):
			return false
		if _has_individual_behavior(scenario) and not NaturalWorker.valid_motion(data, terrain):
			return false
		if _has_diet(scenario) and not data.has_all(["protein", "protein_trip", "brood_need_memory"]):
			return false
		if migrating_natural:
			# P0 never assigned nest-work activities, even though some were reserved.
			if data.activity in ["care", "dig", "carry", "carry_brood", "carry_soil"]:
				return false
		workers_by_id[data.id] = data
	var brood_carriers := {}
	for data: Variant in snapshot.brood:
		if not _valid_individual(data, ids, snapshot.next_id):
			return false
		var design := BodyDesign.new(data.body)
		if not _integer_in(data.get("age"), 0, design.development_ticks - 1):
			return false
		if migrating_natural:
			for key: Variant in data:
				if key not in ["id", "body", "age"]:
					return false
		if has_nest:
			if not NaturalBrood.accepts(data, terrain):
				return false
			var carrier: int = data.get("carrier_id", -1)
			if carrier != -1:
				var worker: Dictionary = workers_by_id.get(carrier, {})
				if (
					worker.get("activity") != "carry_brood"
					or worker.cell != data.cell or worker.target != data.target_cell
					or brood_carriers.has(carrier)
				):
					return false
				brood_carriers[carrier] = true
	if has_nest:
		return _valid_nest_work(snapshot.nest_life, workers_by_id, brood_carriers, terrain)
	return true


static func _valid_nest_work(nest: Dictionary, workers: Dictionary, brood_carriers: Dictionary, terrain: Terrain) -> bool:
	var soil_carriers: Array = nest.excavation.carried_by
	var excavation := Excavation.new(terrain)
	for id: Variant in nest.dig_targets:
		var worker: Dictionary = workers.get(id, {})
		var target: Variant = nest.dig_targets[id]
		if (
			not id is int or not target is Vector2i or not Excavation.is_earth_cell(target, terrain.fine, terrain.micro)
			or worker.get("activity") != "dig"
		):
			return false
		if not excavation.can_reach_target(worker.cell, target) or worker.cell != worker.target:
			return false
	for id: int in soil_carriers:
		if not workers.has(id):
			return false
	for id: int in workers:
		var activity: String = workers[id].activity
		if (
			(activity == "dig") != nest.dig_targets.has(id)
			or (activity == "carry_soil") != soil_carriers.has(id)
			or (activity == "carry_brood") != brood_carriers.has(id)
		):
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
		and (data.heading in Terrain.DIRECTIONS or (terrain.micro and data.heading.abs() == Vector2i.ONE))
		and typeof(energy) == TYPE_FLOAT and energy > 0.0 and energy <= 1.0
		and _integer_in(data.get("cargo"), 0, design.capacity)
		and typeof(empty_return) == TYPE_BOOL and (not empty_return or data.cargo == 0)
		and _integer_in(data.get("trail_age"), 0, 1_000_000_000)
		and _integer_in(data.get("movement_wait"), 0, design.movement_interval - 1)
	)


static func _integer_in(value: Variant, minimum: int, maximum: int) -> bool:
	return typeof(value) == TYPE_INT and value >= minimum and value <= maximum
