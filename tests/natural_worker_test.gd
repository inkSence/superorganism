extends SceneTree

const NaturalWorker = preload("res://src/domain/colony/natural_worker.gd")
const Body = preload("res://src/domain/colony/body_design.gd")
const Food = preload("res://src/domain/colony/food_patch.gd")
const Policy = preload("res://src/domain/colony/foraging_policy.gd")
const Terrain = preload("res://src/domain/colony/terrain.gd")
const Habitat = preload("res://src/domain/colony/local_habitat.gd")

var _failed := 0
var _terrain := Terrain.new()
var _random := RandomNumberGenerator.new()


func _initialize() -> void:
	_random.seed = 491
	_test_continuous_position_and_rest()
	_test_remembered_source_and_timed_interaction()
	_test_protein_return_projection()
	_test_local_crop_transfer()
	_test_micro_motion_and_food()
	if _failed == 0:
		print("Natural worker tests passed.")
	quit(1 if _failed > 0 else 0)


func _test_continuous_position_and_rest() -> void:
	var worker := NaturalWorker.new(0, Body.new(Body.Mode.LIGHT), Terrain.NEST)
	var north: Array[Vector2i] = [Vector2i.UP]
	var policy := Policy.new(Policy.Mode.BALANCED)
	worker.advance(_sense(north, true), policy, _random)
	_check(worker.cell == Terrain.NEST and not worker.at_center(), "The first stride is inside the next segment.")
	_check(worker.position.y < Terrain.NEST.y and worker.speed < 0.1, "An individual accelerates without an instantaneous jump.")
	var raw := worker.capture()
	_check(NaturalWorker.valid_motion(raw, _terrain), "An individual can be saved mid-stride.")
	raw.position += Vector2(0.3, 0.0)
	_check(not NaturalWorker.valid_motion(raw, _terrain), "A point outside the segment cannot be restored.")
	var before := worker.position
	var prior_orientation := worker.orientation
	for _index in 6:
		worker.advance(_sense(north, false), policy, _random)
		_check(absf(angle_difference(prior_orientation, worker.orientation)) <= NaturalWorker.TURN_RATE + 0.001, "Orientation changes are bounded per tick.")
		prior_orientation = worker.orientation
	_check(worker.position.y < before.y and worker.speed <= 0.39, "Locomotion follows the open surface at bounded speed.")

	var turning := NaturalWorker.new(0, Body.new(Body.Mode.LIGHT), Terrain.NEST)
	for _index in 10:
		turning.advance(_sense(north, true), policy, _random)
		if turning.at_center():
			break
	var pivot := turning.position
	var south: Array[Vector2i] = [Vector2i.DOWN]
	turning.advance(_sense(south, false), policy, _random)
	_check(turning.position == pivot and turning.speed == 0.0, "An individual turns on the spot before walking back.")

	var resident := NaturalWorker.new(5, Body.new(Body.Mode.LIGHT), Terrain.NEST)
	resident.setup_resident()
	for _index in 15:
		resident.advance(_sense(north, true), policy, _random)
	_check(resident.position == Vector2(Terrain.NEST) and resident.speed == 0.0, "A local rest phase has no locomotion.")


func _test_remembered_source_and_timed_interaction() -> void:
	var worker := NaturalWorker.new(0, Body.new(Body.Mode.LIGHT), Terrain.NEST)
	var policy := Policy.new(Policy.Mode.BALANCED)
	var north: Array[Vector2i] = [Vector2i.UP]
	var destination := Vector2i(24, 14)
	for _index in 30:
		if worker.cell == destination and worker.at_center():
			break
		worker.advance(_sense(north, worker.cell == Terrain.NEST), policy, _random)
	_check(worker.position == Vector2(destination), "An individual can explore two adjacent local segments.")
	var patch := Food.new(destination)
	_check(worker.read_view().food_return_kind == "", "An outbound worker does not appear to return with food.")
	worker.begin_drinking(patch)
	var intake := worker.crop_capacity()
	_check(worker.crop_units() == intake and patch.stock() == Food.CAPACITY - intake, "The withdrawn units move from the source into the crop.")
	for _index in NaturalWorker.FOOD_CONTACT_TICKS:
		worker.advance(_sense(north, false), policy, _random)
		_check(worker.position == Vector2(destination) and worker.read_view().activity == "drink", "The individual stays at the source while it drinks.")
		_check(worker.read_view().food_return_kind == "", "Drinking is not displayed as a return journey.")
	worker.advance(_sense(_terrain.neighbors_from(worker.cell), false), policy, _random)
	var empty := NaturalWorker.new(0, Body.new(Body.Mode.LIGHT), Terrain.NEST)
	var empty_snapshot := worker.capture()
	empty_snapshot.activity = "share"
	empty_snapshot.busy_ticks = 1
	empty.restore_motion(empty_snapshot)
	_check(empty.read_view().food_return_kind == "sugar", "An interruption does not hide remaining cargo.")
	empty_snapshot.crop = 0
	empty.restore_motion(empty_snapshot)
	_check(empty.read_view().food_return_kind == "", "An empty return is not displayed as carrying food.")
	for _index in 40:
		if worker.cell == Terrain.NEST and worker.at_center():
			break
		worker.advance(_sense(_terrain.neighbors_from(worker.cell), false), policy, _random)
		_check(worker.read_view().food_return_kind == "sugar", "A worker carries collected liquid on its way home.")
	_check(worker.position == Vector2(Terrain.NEST), "The successful individual inverts its own waypoints to reach the nest.")
	_check(worker.finish_food_trip_at_nest() == intake and worker.finish_food_trip_at_nest() == 0, "Arrival is counted once without removing food.")
	_check(worker.read_view().food_return_kind == "", "Liquid retained at the nest is not shown as a return journey.")
	_check(worker.crop_units() == intake and worker.use_for_care(1) == 1, "Only a separate local care action removes the crop.")
	var choices: Array[Vector2i] = [Vector2i.UP, Vector2i.RIGHT]
	var scent := _sense(choices, true)
	scent.left[1] = 1.0
	scent.right[1] = 1.0
	for _index in 15:
		worker.advance(scent, Policy.new(Policy.Mode.FOLLOW_TRAILS), _random)
		if worker.read_view().decision == "memory":
			break
	_check(worker.read_view().decision == "memory" and worker.capture().target == Terrain.NEST + Vector2i.UP, "Known routes can override a competing trail.")


func _test_protein_return_projection() -> void:
	var worker := NaturalWorker.new(0, Body.new(Body.Mode.LIGHT), Terrain.NEST)
	var policy := Policy.new(Policy.Mode.BALANCED)
	var north: Array[Vector2i] = [Vector2i.UP]
	for _index in 30:
		if worker.cell != Terrain.NEST and worker.at_center():
			break
		worker.advance(_sense(north, true), policy, _random)
	var patch := Food.new(worker.cell, Food.CAPACITY, 0, Food.Kind.INSECT)
	_check(worker.collect_protein(patch) > 0, "The worker picks up an insect fragment.")
	for _index in NaturalWorker.FOOD_CONTACT_TICKS:
		worker.advance(_sense(north, false), policy, _random)
		_check(worker.read_view().food_return_kind == "", "Gathering is not displayed as a return journey.")
	for _index in 40:
		if worker.cell == Terrain.NEST and worker.at_center():
			break
		worker.advance(_sense(_terrain.neighbors_from(worker.cell), false), policy, _random)
		_check(worker.read_view().food_return_kind == "insect", "An insect fragment is shown throughout the return journey.")
	_check(worker.cell == Terrain.NEST and worker.at_center(), "The insect carrier returns to the nest.")
	worker.finish_food_trip_at_nest()
	_check(worker.read_view().food_return_kind == "", "A completed protein trip is no longer displayed as returning.")


func _test_local_crop_transfer() -> void:
	var donor := NaturalWorker.new(0, Body.new(Body.Mode.CARRIER), Terrain.NEST)
	var prepared := donor.capture()
	prepared.crop = donor.crop_capacity()
	donor.restore_motion(prepared)
	var receiver := NaturalWorker.new(1, Body.new(Body.Mode.LIGHT), Terrain.NEST + Vector2i.RIGHT)
	var hungry := receiver.capture()
	hungry.energy = 0.65
	receiver.restore_motion(hungry)
	var distant := NaturalWorker.new(2, Body.new(Body.Mode.LIGHT), Vector2i(30, 6))
	hungry = distant.capture()
	hungry.energy = 0.65
	distant.restore_motion(hungry)
	_check(donor.offer_food(distant) == 0, "Trophallaxis cannot bridge a distant route.")
	var energy: float = receiver.read_view().energy
	_check(donor.offer_food(receiver) == 1, "A nearby receptive individual receives a local transfer.")
	_check(donor.crop_units() == donor.crop_capacity() - 1 and receiver.crop_units() == 1, "Transfer conserves the total crop load.")
	_check(receiver.read_view().energy == energy, "Stored liquid and personal energy remain separate after transfer.")
	_check(donor.read_view().activity == "share" and receiver.read_view().activity == "share", "Both participants show the physical interaction and do not travel.")
	_check(donor.offer_food(receiver) == 0, "An active pair cannot begin a second transfer.")


func _sense(directions: Array[Vector2i], in_nest: bool) -> Dictionary:
	var left := PackedFloat32Array()
	var right := PackedFloat32Array()
	var crowd := PackedInt32Array()
	left.resize(directions.size())
	right.resize(directions.size())
	crowd.resize(directions.size())
	return {"directions": directions, "left": left, "right": right, "crowd": crowd,
		"food_direction": Vector2i.ZERO, "at_nest": in_nest}


func _check(condition: bool, description: String) -> void:
	if not condition:
		_failed += 1
		push_error(description)


func _test_micro_motion_and_food() -> void:
	var terrain := Terrain.new(false, true)
	var start := Vector2i(120, 50)
	var worker := NaturalWorker.new(0, Body.new(Body.Mode.LIGHT), start, true, 4)
	var diagonal := Vector2i(1, -1)
	var options: Array[Vector2i] = [diagonal]
	var policy := Policy.new(Policy.Mode.BALANCED)
	for i in 20:
		worker.advance(_sense(options, false), policy, _random)
		_check(NaturalWorker.valid_motion(worker.capture(), terrain), "Micro movement remains restorable through diagonal strides.")
		if worker.cell == start + diagonal:
			break
	_check(worker.cell == start + diagonal, "An ant moves diagonally across open micro terrain.")
	var bad := worker.capture()
	bad.target = bad.cell + Vector2i(2, 1)
	_check(not NaturalWorker.valid_motion(bad, terrain), "A saved stride cannot skip cells.")
	var source := Food.new(worker.cell + Vector2i(3, 0))
	var sources: Array[Food] = [source]
	var field := PackedFloat32Array()
	field.resize(terrain.trail_size().x * terrain.trail_size().y)
	var habitat := Habitat.new(terrain, sources, field)
	var perception := habitat.sense(worker)
	_check(perception.food_direction == Vector2i.RIGHT, "Nearby food attracts an ant along a walkable route.")
	worker.begin_drinking(source)
	_check(source.stock() == Food.CAPACITY, "Food sensing does not allow harvesting at a distance.")
