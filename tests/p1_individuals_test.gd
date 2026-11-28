extends SceneTree

const Queen = preload("res://src/domain/colony/queen.gd")
const Brood = preload("res://src/domain/colony/natural_brood.gd")
const Worker = preload("res://src/domain/colony/natural_worker.gd")
const Body = preload("res://src/domain/colony/body_design.gd")
const Policy = preload("res://src/domain/colony/foraging_policy.gd")
const Terrain = preload("res://src/domain/colony/terrain.gd")

var _failed := 0
var _terrain := Terrain.new()
var _random := RandomNumberGenerator.new()


func _initialize() -> void:
	_test_queen_intake_and_egg_cost()
	_test_brood_feeding_and_stages()
	_test_local_conservative_transport()
	_test_snapshots()
	if _failed == 0:
		print("P1 individual tests passed.")
	quit(1 if _failed > 0 else 0)


func _test_queen_intake_and_egg_cost() -> void:
	var queen := Queen.new()
	var worker := _worker_with_crop(0, Terrain.NEST + Vector2i.RIGHT, 2)
	_check(queen.feed_from(worker) == 1, "Queen receives one crop unit through local worker contact.")
	_check(queen.capture().crop == 2 and worker.crop_units() == 1, "Queen intake conserves the crop total.")
	_check(queen.feed_from(worker) == 0, "Queen feeding has a timed cooldown.")
	for _index in Queen.FEEDING_TICKS:
		queen.tick()
	for individual_id in [3, 4]:
		var donor := _worker_with_crop(individual_id, Terrain.NEST + Vector2i.LEFT, 1)
		_check(queen.feed_from(donor) == 1, "Queen accepts local crop while below capacity.")
		_check(Queen.accepts(queen.capture(), _terrain), "A queen facing exactly left can be saved during feeding.")
		for _index in Queen.FEEDING_TICKS:
			queen.tick()
	_check(queen.capture().crop == Queen.CROP_CAPACITY, "Queen nutrition reaches but does not exceed its capacity.")
	_check(queen.feed_from(_worker_with_crop(5, Terrain.NEST + Vector2i.RIGHT, 1)) == 0, "Queen refuses crop beyond capacity.")
	var before: int = queen.capture().crop
	for _index in Queen.EGG_INTERVAL:
		queen.tick()
	_check(queen.can_lay(), "Egg cooldown expires deterministically.")
	_check(queen.lay_egg(), "Queen lays when nutrition and cooldown permit.")
	_check(queen.capture().crop == before - Queen.EGG_COST, "Egg laying pays its crop cost.")
	_check(not queen.can_lay(), "Laying starts a new cooldown and contact period.")
	var raw := queen.capture()
	_check(Queen.accepts(raw, _terrain), "Queen snapshot is valid.")
	_check(Queen.restore(raw, _terrain).capture() == raw, "Queen snapshot round-trips.")
	raw.crop = Queen.CROP_CAPACITY + 1
	_check(not Queen.accepts(raw, _terrain), "Queen snapshot rejects over-capacity nutrition.")


func _test_brood_feeding_and_stages() -> void:
	var brood := Brood.new(4, Body.new(Body.Mode.LIGHT), Terrain.NEST)
	for _index in Brood.EGG_TICKS:
		brood.develop()
	_check(brood.stage() == "larva", "Egg develops into larva.")
	var worker := _worker_with_crop(1, Terrain.NEST + Vector2i.RIGHT, 3)
	_check(brood.wants_food(), "Hungry larva requests local feeding.")
	_check(brood.feed_from(worker) == 1, "Nearby worker feeds larva from crop.")
	_check(worker.crop_units() == 2 and not brood.wants_food(), "Larval feeding consumes worker crop and starts care.")
	var invalid := brood.capture()
	invalid.growth_ticks = 0
	_check(not Brood.accepts(invalid, _terrain), "An active feeding snapshot must retain its nutrition.")
	var age := brood.age
	for _index in Brood.CARE_TICKS:
		brood.develop()
	_check(brood.age == age, "Brood is stationary during care.")
	for _index in Brood.GROWTH_PER_FEED:
		brood.develop()
	_check(brood.age == age + Brood.GROWTH_PER_FEED, "Fed larva resumes development.")
	_check(brood.wants_food(), "Larva requests another meal after its growth reserve is spent.")
	var second_worker := _worker_with_crop(3, Terrain.NEST + Vector2i.RIGHT, 1)
	_check(brood.feed_from(second_worker) == 1, "Second meal replenishes larval growth.")
	for _index in Brood.CARE_TICKS + Brood.GROWTH_PER_FEED:
		brood.develop()
	_check(brood.stage() == "pupa", "Larva reaches pupa at the design threshold.")
	_check(not brood.wants_food(), "Pupa does not request larval feeding.")
	invalid = brood.capture()
	invalid.merge({"growth_ticks": Brood.GROWTH_PER_FEED, "care_ticks": Brood.CARE_TICKS, "status": "feeding"}, true)
	_check(not Brood.accepts(invalid, _terrain), "A pupa cannot load in a larval feeding phase.")


func _test_local_conservative_transport() -> void:
	var brood := Brood.new(5, Body.new(Body.Mode.LIGHT), Terrain.NEST)
	var worker := _worker_with_crop(2, Terrain.NEST, 1)
	_random.seed = 235
	var amount := worker.crop_units()
	_check(brood.carry_toward(Terrain.NEST + Vector2i.RIGHT, worker, _terrain), "Worker carries adjacent brood locally.")
	_check(brood.cell == Terrain.NEST and brood.carrier_id() == worker.id, "Brood remains at pickup until its carrier arrives.")
	_check(worker.crop_units() == amount, "Brood transport does not consume food.")
	_check(not brood.carry_toward(Terrain.NEST + Vector2i(2, 0), worker, _terrain), "Transport cannot skip cells.")
	_check(not brood.carry_toward(Vector2i(25, 15), worker, _terrain), "Transport cannot leave the nest level.")
	for _index in 40:
		if worker.at_center() and worker.cell == Terrain.NEST + Vector2i.RIGHT:
			break
		worker.advance(_empty_perception(), Policy.new(Policy.Mode.BALANCED), _random)
		brood.update_carrier(worker)
	_check(brood.cell == Terrain.NEST + Vector2i.RIGHT and brood.carrier_id() == -1, "Arrival moves brood one cell and releases the carrier.")


func _test_snapshots() -> void:
	var brood := Brood.new(7, Body.new(Body.Mode.CARRIER), Terrain.NEST)
	var raw := brood.capture()
	_check(Brood.accepts(raw, _terrain), "Brood snapshot is valid.")
	_check(Brood.restore(raw, _terrain).capture() == raw, "Brood snapshot round-trips.")
	raw.growth_ticks = Brood.GROWTH_PER_FEED + 1
	_check(not Brood.accepts(raw, _terrain), "Brood snapshot rejects excessive growth.")
	raw = brood.capture()
	raw.cell = Vector2i(1, 1)
	_check(not Brood.accepts(raw, _terrain), "Brood snapshot rejects an invalid location.")
	raw = brood.capture()
	raw.target_cell = raw.cell + Vector2i.RIGHT
	_check(not Brood.accepts(raw, _terrain), "A transport destination requires a carrier.")


func _worker_with_crop(individual_id: int, cell: Vector2i, crop: int) -> Worker:
	var worker := Worker.new(individual_id, Body.new(Body.Mode.CARRIER), cell)
	var raw := worker.capture()
	raw.crop = crop
	worker.restore_motion(raw)
	return worker


func _empty_perception() -> Dictionary:
	return {
		"directions": [], "left": PackedFloat32Array(), "right": PackedFloat32Array(),
		"crowd": PackedInt32Array(), "food_direction": Vector2i.ZERO, "at_nest": false,
	}


func _check(condition: bool, description: String) -> void:
	if not condition:
		_failed += 1
		push_error(description)
