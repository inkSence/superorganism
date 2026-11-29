class_name SpatialNestWorker
extends RefCounted

const Terrain = preload("res://src/domain/nest/volume_terrain.gd")
const Ant = preload("res://src/domain/colony/ant.gd")
const BodyDesign = preload("res://src/domain/colony/body_design.gd")
const BehaviorProfile = preload("res://src/domain/colony/behavior_profile.gd")
const FoodStock = preload("res://src/domain/foraging/food_stock.gd")
const FoodSource = preload("res://src/domain/foraging/food_source.gd")
const CarriedFood = preload("res://src/domain/foraging/carried_food.gd")
const SoilPortion = preload("res://src/domain/nest/soil_portion.gd")
const EARTH := 3
const EMPTY := -1
const CONTACT_TICKS := 6
const DIG_TICKS := 12
const CURVE_WEIGHT := 4.0 / 9.0
const TURN_FRACTION := 0.65
const ACTIVITIES := ["rest", "search", "return", "drink", "gather", "dig", "carry", "share", "care"]

var slot: int:
	get: return _slot
var ant: Ant:
	get: return _ant

# The simulation slot still seeds individual variation, independently of lineage.
var _slot: int
var _ant: Ant
var seeks_protein := false
var cell: Vector3i
var position: Vector3:
	get:
		var remaining := 1.0 - _progress
		return Vector3(cell) + Vector3(_target - cell) * _progress + _bend * (3.0 * _progress * remaining * remaining)

var _cell_size: float
var _movement_energy_cost: float
var _stride_per_cell: float
var _growth_stride_factor: float
var _target: Vector3i
var _previous: Vector3i
var _progress := 0.0
var _travel := 0.0
var _direction := Vector3i.BACK
var _support := Vector3i.UP
var _bend := Vector3.ZERO
var _entry_rotation := Quaternion.IDENTITY
var _energy := 1.0
var _food: CarriedFood
var _shaft_earth := false
var _returning := false
var _activity := "rest"
var _wait: int
var _dig_target := Terrain.NO_CELL
var _path: Array[Vector3i] = []
var _memory: Array[Vector3i] = []
var _building := false
var _soil_load: SoilPortion


func _init(simulation_slot: int, individual: Ant, home: Vector3i, cell_size: float = 1.0) -> void:
	assert(individual.role == Ant.Role.WORKER and individual.stage == Ant.Stage.ADULT)
	_cell_size = cell_size
	_slot = simulation_slot
	_ant = individual
	var mature_body := individual.body
	_movement_energy_cost = mature_body.design.energy_cost
	_stride_per_cell = (0.23 if mature_body.design.mode == BodyDesign.Mode.LIGHT else 0.18) / _cell_size
	_growth_stride_factor = clampf(mature_body.scale(), 0.82, 1.10)
	cell = home
	_target = home
	_previous = home
	_path.append(home)
	_wait = _slot % 9
	_energy = 1.0 - (_slot % 7) * 0.025


func tick() -> bool:
	# Returns true once per completed movement, for individual trail deposition.
	_energy = maxf(0.0, _energy - _movement_energy_cost * (0.28 if cell == _target else 1.0))
	if _energy < 0.46 and not (_activity == "share" and _wait > 0 and _ant.body.was_raised()) and _food != null and _food.is_liquid():
		give_food_unit()
		_energy = minf(1.0, _energy + 0.42)
	if _wait > 0:
		_wait -= 1
	if cell == _target:
		return false
	var distance := Vector3(cell).distance_to(Vector3(_target))
	var stride := _stride_per_cell
	if _soil_load != null:
		stride /= 1.0 + float(_soil_load.mass) * 0.16
	stride *= _growth_stride_factor
	if _cell_size < 1.0:
		# Use equal strides over short links, so the last tick does not look like a stop.
		stride = distance / maxf(1.0, roundf(distance / stride))
	var before := position
	_progress = minf(1.0, _progress + stride / distance)
	_travel += before.distance_to(position) * _cell_size
	if _progress < 1.0 - 0.000001:
		return false
	_previous = cell
	cell = _target
	_progress = 0.0
	var known := _path.find(cell)
	if known == -1:
		_path.append(cell)
	else:
		_path.resize(known + 1)
	return true


func available() -> bool:
	return not _building and _wait == 0 and on_waypoint() and _dig_target == Terrain.NO_CELL


func can_begin_earthwork() -> bool:
	return available() and not _returning and _energy > 0.37


func can_restore_earthwork() -> bool:
	return not _building and _wait == 0 and _dig_target == Terrain.NO_CELL and not _returning and _empty_mandibles_and_crop()


func earth_response_threshold() -> int:
	return 1 + _slot % 5 + (2 if seeks_protein else 0)


func earth_capacity() -> int:
	return _ant.body.soil_carry_capacity()


func can_cut_soil(resistance: int) -> bool:
	return earth_cut_capacity(resistance) > 0


func earth_cut_capacity(resistance: int) -> int:
	return _ant.body.soil_cut_capacity(resistance)


func earth_cut_duration(resistance: int) -> int:
	return _ant.body.soil_cut_duration(resistance)


func earth_exhausted() -> bool:
	return _energy < 0.24


func pay_earth_cost(amount: int, resistance: int) -> bool:
	var cost := _ant.body.soil_cut_energy_cost(amount, resistance)
	if _energy < 0.20 + cost:
		return false
	_energy -= cost
	return true


func on_waypoint() -> bool:
	return _target == cell


func start_earthwork(face: Vector3i) -> void:
	_building = true
	if face != cell:
		_direction = face - cell
		_support = Vector3i.UP
	_activity = "rest"


func restore_earthwork(portion: SoilPortion) -> void:
	_building = true
	if portion != null:
		pick_up_soil(portion)


func pick_up_soil(portion: SoilPortion) -> void:
	assert(_building and _empty_mandibles_and_crop() and portion.mass <= earth_capacity())
	_soil_load = portion


func haul_earth(destination: Vector3i, terrain: Terrain) -> void:
	_depart(destination, terrain, "carry")


func face_deposit() -> void:
	# The worker has stepped onto the surface and braces on the ground.
	_support = Vector3i.UP


func stop_earthwork() -> void:
	_building = false
	_soil_load = null
	_activity = "rest"


func wants_to_mine() -> bool:
	return available() and not _returning and _energy > 0.25 and _slot % 3 != 2


func dig(target: Vector3i) -> void:
	if not wants_to_mine():
		return
	_dig_target = target
	_wait = DIG_TICKS
	_activity = "dig"
	# Keep the tangent facing while standing below an overhead dig face.
	if Vector3(target - cell).dot(Vector3(_support)) == 0:
		_direction = target - cell


func take_finished_dig() -> Vector3i:
	if _wait != 0:
		return Terrain.NO_CELL
	var target := _dig_target
	_dig_target = Terrain.NO_CELL
	if target != Terrain.NO_CELL:
		_activity = "rest"
	return target


func lift_earth() -> void:
	assert(_empty_mandibles_and_crop())
	_shaft_earth = true
	_returning = true
	_activity = "carry"


func can_collect(crowd: int) -> bool:
	return available() and not _returning and crowd < 5


func is_scouting() -> bool:
	return _slot % 4 < 2 and _energy > 0.38 and _memory.is_empty()


func responds_to_food(kind: int) -> bool:
	if seeks_protein:
		return kind == FoodStock.Kind.INSECT
	if kind == FoodStock.Kind.INSECT:
		return _energy > 0.25 and _slot % 2 == 0
	if not is_scouting():
		return true
	# Explorers with ample energy vary in how readily they settle on sugar.
	return kind == FoodStock.Kind.HONEYDEW and _slot % 8 != 0


func collect(source: FoodSource) -> void:
	if not can_collect(0) or not source.is_at(cell.x, cell.y, cell.z):
		return
	var capacity := _ant.body.design.capacity
	var picked := source.harvest(CarriedFood.capacity_for(capacity, source.kind))
	if picked == 0:
		if not _memory.is_empty() and _memory.back() == cell:
			_memory.clear()
		return
	_food = CarriedFood.new(source.kind, picked, capacity)
	_memory = _path.duplicate()
	_returning = true
	service("drink" if _food.is_liquid() else "gather")


func share_with(other: SpatialNestWorker) -> bool:
	if (
		not can_offer_sugar() or not other.available() or other._energy >= 0.84
		or other._energy > _energy - 0.02
	):
		return false
	other._energy = minf(1.0, other._energy + 0.32)
	give_food_unit()
	service("share")
	other.service("share")
	return true


func feed_from_nursery() -> void:
	_energy = minf(1.0, _energy + 0.32)
	service("share")


func needs_nursery_food() -> bool:
	return _empty_mandibles_and_crop() and _energy < 0.43 and available()


func face_queen(horizontal: int) -> void:
	if available():
		_direction = Vector3i(horizontal, 0, 0)
		_support = Vector3i.UP


func current_activity() -> String:
	return _activity


func food_kind() -> int:
	return _food.kind if _food != null else EMPTY


func give_food_unit() -> void:
	if _food == null:
		return
	_food.give_unit()
	if _food.units == 0:
		_food = null


func can_offer_sugar() -> bool:
	return available() and _food != null and _food.is_liquid()


func deliver_shaft_earth() -> bool:
	if not _shaft_earth:
		return false
	_shaft_earth = false
	_finish_return()
	return true


func deliver_food() -> CarriedFood:
	var delivery := _food
	_food = null
	_finish_return()
	return delivery


func _finish_return() -> void:
	assert(_path.size() == 1 and _returning)
	_returning = false
	_wait = 5 + _slot % 8
	_activity = "rest"


func leaves_trail() -> bool:
	return _returning and _food != null


func is_returning() -> bool:
	return _returning


func carries_earth() -> bool:
	return _shaft_earth or _soil_load != null


func service(activity: String) -> void:
	_activity = activity
	_wait = CONTACT_TICKS


func move(
	options: Array[Vector3i], scents: PackedFloat32Array, crowd: PackedFloat32Array,
	stimulus: Vector3i, behavior: BehaviorProfile, random: RandomNumberGenerator, terrain: Terrain
) -> void:
	if not available() or options.is_empty():
		return
	if _path.size() > 1 and _energy < 0.20:
		_returning = true
	if _returning and _path.size() > 1:
		_depart(_path[-2], terrain, "carry" if _shaft_earth else "return")
		return
	if stimulus in options:
		_depart(stimulus, terrain, "search")
		return
	var remembered := _memory.find(cell)
	var scouting := is_scouting()
	var trail_weight := behavior.trail_response(scouting)
	var previous_heading := Vector3(_direction).normalized()
	var best := -INF
	var destination := options[0]
	for index: int in options.size():
		var candidate := options[index]
		var heading := Vector3(candidate - cell).normalized()
		var score := random.randf() * 1.3 + heading.dot(previous_heading) * 0.33
		score += scents[index] * trail_weight
		score -= crowd[index] * 0.08
		if scouting:
			score += 0.38 if candidate.y != cell.y else 0.0
			score -= 0.36 if candidate in _path else 0.0
		if candidate == _previous:
			score -= 0.45
		if remembered >= 0 and remembered + 1 < _memory.size() and candidate == _memory[remembered + 1]:
			score += behavior.learned_route_bonus
		if score > best:
			best = score
			destination = candidate
	_depart(destination, terrain, "search")


func _depart(destination: Vector3i, terrain: Terrain, activity: String) -> void:
	_support = terrain.movement_support(cell, destination)
	assert(_support != Vector3i.ZERO)
	_direction = destination - cell
	_target = destination
	_plan_curve(terrain)
	_activity = activity


func _plan_curve(terrain: Terrain) -> void:
	var forward := Vector3(_direction).normalized()
	var up := Vector3(_support)
	var incoming := forward
	var previous_up := up
	if _previous != cell:
		incoming = Vector3(cell - _previous).normalized()
		var support := terrain.movement_support(_previous, cell)
		if support != Vector3i.ZERO:
			previous_up = Vector3(support)
		else:
			incoming = forward
	_entry_rotation = _frame(incoming, previous_up).get_rotation_quaternion()
	# Continue some incoming momentum at a corner. On a straight route the
	# lateral deviation varies by worker and position, without drawing extra RNG.
	var carry := incoming.slide(forward)
	var lateral := up.cross(forward)
	var variation := sin(Vector3(cell).dot(Vector3(0.73, 0.57, 0.91)) + _slot * 2.4)
	var bulge := carry * 0.15 + lateral * variation * 0.055
	# The cubic's offset peaks at 4/9 of its control offset. Keeping that
	# displacement inside the existing swept box protects even narrow shafts.
	var margin := 0.5 - Terrain.BODY_RADIUS - 0.01
	_bend = bulge.limit_length(margin) / CURVE_WEIGHT


static func _frame(forward: Vector3, up: Vector3) -> Basis:
	var right := up.cross(forward).normalized()
	return Basis(right, forward.cross(right), forward)


func _empty_mandibles_and_crop() -> bool:
	return _food == null and not _shaft_earth and _soil_load == null


func _cargo_code() -> int:
	return EARTH if _shaft_earth else food_kind()


func next_waypoint() -> Vector3i:
	return _target


func read_pose() -> Dictionary:
	var moving := _target != cell
	var heading := Vector3(_direction).normalized()
	var up := Vector3(_support)
	if moving:
		var tangent := (Vector3(_direction) + _bend * (3.0 * (1.0 - _progress) * (1.0 - 3.0 * _progress))).normalized()
		var frame := _frame(tangent, up)
		if _progress < TURN_FRACTION:
			var turn := smoothstep(0.0, TURN_FRACTION, _progress)
			frame = Basis(_entry_rotation.slerp(frame.get_rotation_quaternion(), turn))
		heading = frame.z
		up = frame.y
	var location := position
	return {
		"id": _ant.id, "position": [location.x, location.y, location.z],
		"heading": [heading.x, heading.y, heading.z], "up": [up.x, up.y, up.z],
		"activity": _activity, "cargo": _cargo_code(), "returning": _returning,
		"crop": _food.units if _food != null and _food.is_liquid() else 0,
		"moving": moving, "energy": _energy, "body": _ant.body.design.mode, "travel": _travel,
		"action_progress": 1.0 - float(_wait) / (DIG_TICKS if _activity == "dig" else CONTACT_TICKS),
		"dig_progress": 1.0 - float(_wait) / DIG_TICKS if _activity == "dig" else 0.0,
	}


func capture() -> Dictionary:
	return {
		"id": _slot, "ant_id": _ant.id, "size": _ant.body.size_per_mille,
		"seeks_protein": seeks_protein, "body": _ant.body.design.mode, "cell": cell, "target": _target, "previous": _previous,
		"progress": _progress, "travel": _travel, "direction": _direction, "support": _support, "energy": _energy,
		"cargo": _cargo_code(), "units": _food.units if _food != null else int(_shaft_earth), "returning": _returning, "activity": _activity,
		"wait": _wait, "dig": _dig_target, "path": _path.duplicate(), "memory": _memory.duplicate(),
	}


static func restore(data: Dictionary, terrain: Terrain, home: Vector3i) -> SpatialNestWorker:
	if (
		not _bounded_int(data.get("id"), 1000000) or not BodyDesign.accepts(data.get("body"))
		or not _bounded_int(data.get("ant_id"), 100001000) or not data.get("size") is int
		or (data.size != 0 and not Ant.Body.accepts_raised_size(data.size))
		or not data.get("seeks_protein") is bool
	):
		return null
	for key: String in ["cell", "target", "previous", "direction", "support", "dig"]:
		if not data.get(key) is Vector3i:
			return null
	for key: String in ["cell", "target", "previous"]:
		if not terrain.is_air(data[key]):
			return null
	if (
		not _bounded_float(data.get("progress")) or data.progress >= 1.0
		or not data.get("travel") is float or not is_finite(data.travel) or data.travel < 0.0
		or not _bounded_float(data.get("energy")) or not _bounded_int(data.get("wait"), 24)
		or not data.get("returning") is bool or data.get("activity") not in ACTIVITIES
		or not data.get("cargo") is int or data.cargo < EMPTY or data.cargo > EARTH
		or not _bounded_int(data.get("units"), 3) or ((data.units == 0) != (data.cargo == EMPTY))
		or (data.cargo == EARTH and data.units != 1)
		or (data.units > 0 and not data.returning)
		or data.direction.length_squared() not in [1, 2]
		or data.support not in Terrain.SUPPORT_NORMALS
		or Vector3(data.direction).dot(Vector3(data.support)) != 0
	):
		return null
	if data.cell != data.target:
		if terrain.movement_support(data.cell, data.target) != data.support or data.direction != data.target - data.cell:
			return null
	elif data.progress != 0.0:
		return null
	if data.dig != Terrain.NO_CELL and (
		not terrain.inside(data.dig) or not (data.dig - data.cell).length_squared() == 1
		or data.cell != data.target or data.wait == 0 or data.activity != "dig" or data.units != 0
	):
		return null
	if (
		not _valid_path(data.get("path"), terrain, home) or data.path.is_empty() or data.path.back() != data.cell
		or not _valid_path(data.get("memory"), terrain, home)
	):
		return null
	var individual: Ant = Ant.adult_worker(data.ant_id, BodyDesign.new(data.body), data.size)
	var worker := new(data.id, individual, home, terrain.cell_size())
	worker.seeks_protein = data.seeks_protein
	worker.cell = data.cell
	worker._target = data.target
	worker._previous = data.previous
	worker._progress = data.progress
	worker._travel = data.travel
	worker._direction = data.direction
	worker._support = data.support
	worker._energy = data.energy
	worker._shaft_earth = data.cargo == EARTH
	if data.cargo >= 0 and data.cargo < EARTH:
		var capacity := individual.body.design.capacity
		if data.units > CarriedFood.capacity_for(capacity, data.cargo):
			return null
		worker._food = CarriedFood.new(data.cargo, data.units, capacity)
	worker._returning = data.returning
	worker._activity = data.activity
	worker._wait = data.wait
	worker._dig_target = data.dig
	worker._path.assign(data.path)
	worker._memory.assign(data.memory)
	if worker._target != worker.cell:
		worker._plan_curve(terrain)
	return worker


static func _valid_path(path: Variant, terrain: Terrain, home: Vector3i) -> bool:
	if not path is Array or path.size() > 512:
		return false
	var seen: Dictionary[Vector3i, bool] = {}
	var previous := home
	for cell: Variant in path:
		if not cell is Vector3i or not terrain.is_air(cell) or seen.has(cell):
			return false
		if previous != cell and (seen.is_empty() or terrain.movement_support(previous, cell) == Vector3i.ZERO):
			return false
		seen[cell] = true
		previous = cell
	return true


static func _bounded_int(value: Variant, upper: int) -> bool:
	return value is int and value >= 0 and value <= upper


static func _bounded_float(value: Variant) -> bool:
	return value is float and is_finite(value) and value >= 0.0 and value <= 1.0
