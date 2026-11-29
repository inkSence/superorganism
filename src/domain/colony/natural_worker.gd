class_name NaturalColonyWorker
extends "res://src/domain/colony/worker.gd"

const Terrain = preload("res://src/domain/colony/terrain.gd")
const MAX_ROUTE := 72
const FINE_MAX_ROUTE := 144
const MICRO_MAX_ROUTE := 288
const MICRO_MAX_SPEED := 1.0
const WAYPOINT_REACH := 0.42
const WAYPOINT_RECENTER := 0.05
const ROUTE_LOOKAHEAD := 5.0
const FOOD_REACH := 1.15
const FOOD_CONTACT_TICKS := 8
const SHARE_TICKS := 7
const CONTACT_RANGE := 1.05
const ACCELERATION := 0.07
const TURN_RATE := 0.34
const FOOD_ENERGY := 0.32
const CROP_CAPACITY_FACTOR := 2
const NO_CELL := Vector2i(-1, -1)
const ACTIVITIES := [
	"search", "trail", "return", "rest", "drink", "share", "care", "dig",
	"carry", "carry_brood", "carry_soil", "gather_insect", "carry_insect",
]

var position: Vector2:
	get:
		return _position
var orientation: float:
	get:
		return _orientation
var speed: float:
	get:
		return _speed

var _position: Vector2
var _orientation := -PI * 0.5
var _speed := 0.0
var _target: Vector2i
var _crop := 0
var _protein := 0
var _brood_need_memory := 0
var _route_limit := MAX_ROUTE
var _fine: bool
var _resolution := 1
var _busy_ticks := 0
var _activity := "rest"
var _interaction_partner := -1
var _trip_path := PackedVector2Array()
var _learned_path := PackedVector2Array()
var _returning := false
var _trip_has_food := false
var _protein_trip := false
var _avoid_cell := NO_CELL
var _avoid_ticks := 0
var _departure_cooldown := 0
var _foraging_returns := 0
var _failed_trips := 0
var _learned_steps := 0
var _consumed_units := 0
var _decision := ""
var _terrain: Terrain
var _free_motion := false
var _learned_food := NO_CELL


func _init(individual_id: int, design: BodyDesign, nest: Vector2i, fine: bool = false, resolution: int = 1, terrain: Terrain = null) -> void:
	super(individual_id, design, nest)
	_terrain = terrain
	_free_motion = terrain != null and terrain.micro
	_fine = fine
	_resolution = resolution
	_route_limit = MICRO_MAX_ROUTE if resolution == 4 else (FINE_MAX_ROUTE if fine else MAX_ROUTE)
	_position = Vector2(nest)
	_target = nest
	_trip_path.append(_position)
	_energy = 1.0 - float(id % 5) * 0.025
	_departure_cooldown = id % 7


func at_center() -> bool:
	return _target == cell


func is_available() -> bool:
	return at_center() and _busy_ticks == 0


func crop_units() -> int:
	return _crop


func crop_capacity() -> int:
	return body.capacity * CROP_CAPACITY_FACTOR


func can_drink() -> bool:
	return is_available() and not _returning and _crop < crop_capacity()


func begin_drinking(source: FoodPatch) -> void:
	if source.kind == FoodPatch.Kind.INSECT or not reaches_food(source.cell) or not can_drink():
		return
	var amount := source.harvest(crop_capacity() - _crop)
	if amount > 0:
		_crop += amount
		_trip_has_food = true
		_protein_trip = false
		_returning = true
		_learned_path = _trip_path.duplicate()
		_learned_food = source.cell
		_trail_age = 0
		if _free_motion:
			face_contact(Vector2(source.cell))
		begin_service("drink", FOOD_CONTACT_TICKS)
	elif source.is_exhausted():
		_end_empty_trip(source.cell)


func protein_units() -> int:
	return _protein


func can_collect_protein() -> bool:
	return is_available() and not _returning and _protein < body.capacity


func observe_brood_need() -> void:
	_brood_need_memory = 600


func responds_to_protein(tick: int) -> bool:
	return (can_collect_protein() and not is_hungry()
		and (_crop > 0 or _energy >= _donation_threshold())
		and (_brood_need_memory > 0 or posmod(tick + id * 7, 3) == 0))


func collect_protein(source: FoodPatch) -> int:
	if source.kind != FoodPatch.Kind.INSECT or not reaches_food(source.cell) or not can_collect_protein():
		return 0
	var amount := source.harvest(body.capacity - _protein)
	if amount > 0:
		_protein += amount
		_trip_has_food = true
		_protein_trip = true
		_returning = true
		_learned_path = _trip_path.duplicate()
		_learned_food = source.cell
		_trail_age = 0
		if _free_motion:
			face_contact(Vector2(source.cell))
		begin_service("gather_insect", FOOD_CONTACT_TICKS)
	return amount


func check_exhausted_insect(source: FoodPatch) -> void:
	if (
		source.kind == FoodPatch.Kind.INSECT and source.is_exhausted() and reaches_food(source.cell)
		and is_available() and not _returning and _learned_food == source.cell
	):
		_end_empty_trip(source.cell)


func _end_empty_trip(source_cell: Vector2i) -> void:
	_returning_empty = true
	_returning = true
	_avoid_cell = source_cell
	_avoid_ticks = 140 + id % 35
	if _learned_food == source_cell:
		_learned_path.clear()
		_learned_food = NO_CELL
	begin_service("search", 4)


func use_protein_for_brood(max_units: int) -> int:
	if not is_available():
		return 0
	var amount := clampi(max_units, 0, _protein)
	_protein -= amount
	return amount


func finish_food_trip_at_nest() -> int:
	if not at_center() or not _trip_has_food:
		return 0
	var sugar := 0 if _protein_trip else _crop
	_trip_has_food = false
	_protein_trip = false
	_returning = false
	_foraging_returns += 1
	_trail_age = 0
	_departure_cooldown = 5 + id % 9
	return sugar


func finish_empty_trip_at_nest() -> bool:
	if not at_center() or not _returning_empty:
		return false
	_returning_empty = false
	_returning = false
	_failed_trips += 1
	_departure_cooldown = 3 + id % 5
	return true


func can_donate() -> bool:
	return (
		is_available() and _crop > 0
		and (_crop > 1 or (_energy >= _donation_threshold() and (not _fine or not _returning)))
	)


func wants_food() -> bool:
	return is_available() and _crop == 0 and _energy < _reception_threshold()


func offer_food(recipient: RefCounted) -> int:
	var other := recipient as NaturalColonyWorker
	if other == null or other == self or not can_donate() or not other.wants_food():
		return 0
	if not can_reach(other.position, contact_range()):
		return 0
	if _crop == 1 and _energy - other._energy < 0.10:
		return 0
	_crop -= 1
	other._crop += 1
	var facing := _position.direction_to(other.position)
	if facing == Vector2.ZERO:
		facing = Vector2.from_angle(_orientation)
	_orientation = facing.angle()
	other._orientation = (-facing).angle()
	begin_service("share", SHARE_TICKS)
	other.begin_service("share", SHARE_TICKS)
	_interaction_partner = other.id
	other._interaction_partner = id
	return 1


func contact_range() -> float:
	return CONTACT_RANGE * (float(_resolution) if _resolution == 4 else 1.0)


func reaches_food(source: Vector2i) -> bool:
	return can_reach(Vector2(source), FOOD_REACH) if _free_motion else source == cell


func can_reach(point: Vector2, distance: float) -> bool:
	return _position.distance_squared_to(point) <= distance * distance and (
		not _free_motion or _terrain.segment_is_clear(_position, point, 0.0)
	)


func reaches_brood(location: Vector2i) -> bool:
	return cell == location and (
		can_reach(Vector2(location), WAYPOINT_REACH) if _free_motion else _position == Vector2(location)
	)


func use_for_care(max_units: int) -> int:
	if not can_donate():
		return 0
	var personal_reserve := 0 if _energy >= _donation_threshold() else 1
	var amount := clampi(max_units, 0, _crop - personal_reserve)
	_crop -= amount
	return amount


func setup_resident() -> void:
	# Individuals predisposed to rest start with slightly different departure times.
	_departure_cooldown = 55 + id % 11


func begin_service(activity: String, ticks: int) -> bool:
	if not is_available() or ticks <= 0 or activity not in ACTIVITIES:
		return false
	_activity = activity
	_busy_ticks = ticks
	_speed = 0.0
	return true


func face_contact(point: Vector2) -> void:
	if point != _position:
		_orientation = _position.direction_to(point).angle()


func travel_for_service(destination: Vector2i, activity: String) -> bool:
	if not is_available() or activity not in ["carry_brood", "carry_soil"]:
		return false
	var displacement := (destination - cell).abs()
	if displacement.x + displacement.y != 1:
		return false
	if _free_motion and not _can_link(cell, destination):
		return false
	_target = destination
	_activity = activity
	return true


func responds_to_soil(local_density: int, tick: int) -> bool:
	return (
		is_available() and not _returning and _crop == 0
		and _energy > _donation_threshold()
		and local_density >= 1 + id % 3
		and posmod(tick + id * 7, 37) == 0
	)


func advance(perception: Dictionary, policy: RefCounted, random: RandomNumberGenerator) -> void:
	_decision = ""
	var energy_cost := body.energy_cost * (0.35 if _speed == 0.0 else 0.80)
	if _fine:
		# Microcell traversal can take more ticks for the same world distance.
		energy_cost *= 0.58 if _resolution == 4 else 0.72
	_energy = maxf(0.0, _energy - energy_cost)
	if _crop > 0 and _energy <= _consumption_threshold():
		_crop -= 1
		_consumed_units += 1
		_energy = minf(1.0, _energy + FOOD_ENERGY)
	_brood_need_memory = maxi(0, _brood_need_memory - 1)
	_avoid_ticks = maxi(0, _avoid_ticks - 1)
	_departure_cooldown = maxi(0, _departure_cooldown - 1)
	if _busy_ticks > 0:
		_busy_ticks -= 1
		return
	_interaction_partner = -1
	if not at_center():
		_follow_segment()
		return
	if _terrain != null and _terrain.micro:
		# An old save may still have one discrete segment in flight.
		_free_motion = true

	var directions: Array[Vector2i] = perception.directions
	var at_nest: bool = perception.at_nest
	if at_nest:
		if _trip_path.size() > 1:
			_trip_path = PackedVector2Array([Vector2(cell)])
		_returning = false
	if directions.is_empty() or (at_nest and _rests_here()):
		_activity = "rest"
		_speed = 0.0
		return

	if _free_motion:
		var waypoint := _remembered_target(perception, policy.mode)
		if waypoint != NO_CELL:
			if waypoint == cell:
				_steer_to_waypoint(WAYPOINT_RECENTER)
				return
			_target = waypoint
			_follow_segment()
			return
	var direction := _choose_direction(perception, policy.mode, random)
	if direction == Vector2i.ZERO:
		_activity = "rest"
		_speed = 0.0
		return
	_target = cell + direction
	if _free_motion and not _can_link(cell, _target):
		_target = cell
		_steer_to_waypoint(WAYPOINT_RECENTER)
		return
	if _free_motion and not _returning and perception.food_direction == Vector2i.ZERO:
		_target = _cruise_target(_target, direction)
	_follow_segment()


func trail_strength() -> float:
	var load := _protein if _protein_trip else _crop
	if not _trip_has_food or not _returning or load == 0:
		return 0.0
	var age := float(_trail_age) / float(_resolution) if _resolution == 4 else float(_trail_age)
	return (0.048 if _protein_trip else 0.096) / (1.0 + age * 0.13)


func liquid_return_source_cell() -> Variant:
	if not _returning or not _trip_has_food or _protein_trip or _crop <= 0 or _learned_path.is_empty():
		return null
	return _learned_food


func read_view() -> Dictionary:
	var projection := super.read_view()
	projection.merge({
		"id": id, "position": _position, "orientation": _orientation, "speed": _speed,
		"activity": _activity, "crop": _crop, "cargo": _crop, "protein": _protein, "interaction_partner": _interaction_partner,
		"food_return_kind": ("insect" if _protein_trip else "sugar") if (
			_returning and _trip_has_food and (_protein > 0 if _protein_trip else _crop > 0)
			and _activity not in ["drink", "gather_insect"]
		) else "",
		"known_route_length": _learned_path.size(), "learned_steps": _learned_steps,
		"foraging_returns": _foraging_returns, "failed_trips": _failed_trips,
		"consumed_units": _consumed_units, "decision": _decision,
	}, true)
	if _activity == "drink":
		projection["drink_progress"] = 1.0 - float(_busy_ticks) / FOOD_CONTACT_TICKS
		projection["drink_source"] = _learned_food
	return projection


func capture() -> Dictionary:
	var snapshot := super.capture()
	snapshot.merge({
		"position": _position, "orientation": _orientation, "speed": _speed, "target": _target,
		"crop": _crop, "protein": _protein, "brood_need_memory": _brood_need_memory, "busy_ticks": _busy_ticks, "activity": _activity,
		"interaction_partner": _interaction_partner, "trip_path": _trip_path.duplicate(),
		"learned_path": _learned_path.duplicate(), "returning": _returning, "trip_has_food": _trip_has_food,
		"protein_trip": _protein_trip,
		"avoid_cell": _avoid_cell, "avoid_ticks": _avoid_ticks, "departure_cooldown": _departure_cooldown,
		"foraging_returns": _foraging_returns, "failed_trips": _failed_trips, "learned_steps": _learned_steps,
		"consumed_units": _consumed_units, "decision": _decision,
	}, true)
	if _free_motion:
		snapshot["free_motion"] = true
		snapshot["learned_food"] = _learned_food
	return snapshot


func restore_motion(snapshot: Dictionary) -> void:
	super.restore_motion(snapshot)
	_position = snapshot.position
	_orientation = snapshot.orientation
	_speed = snapshot.speed
	_target = snapshot.target
	_crop = snapshot.crop
	_protein = snapshot.get("protein", 0)
	_protein_trip = snapshot.get("protein_trip", false)
	_brood_need_memory = snapshot.get("brood_need_memory", 0)
	_busy_ticks = snapshot.busy_ticks
	_activity = snapshot.activity
	_interaction_partner = snapshot.interaction_partner
	_trip_path = snapshot.trip_path.duplicate()
	_learned_path = snapshot.learned_path.duplicate()
	_returning = snapshot.returning
	_trip_has_food = snapshot.trip_has_food
	_avoid_cell = snapshot.avoid_cell
	_avoid_ticks = snapshot.avoid_ticks
	_departure_cooldown = snapshot.departure_cooldown
	_foraging_returns = snapshot.foraging_returns
	_failed_trips = snapshot.failed_trips
	_learned_steps = snapshot.learned_steps
	_consumed_units = snapshot.consumed_units
	_decision = snapshot.get("decision", "")
	_free_motion = snapshot.get("free_motion", false)
	_learned_food = snapshot.get("learned_food", NO_CELL if _learned_path.is_empty() else Vector2i(_learned_path[-1]))


static func valid_motion(data: Dictionary, terrain: RefCounted) -> bool:
	var start: Variant = data.get("cell")
	var target: Variant = data.get("target")
	var point: Variant = data.get("position")
	if not start is Vector2i or not target is Vector2i or not point is Vector2:
		return false
	if not point.is_finite() or not terrain.contains(start) or not terrain.contains(target):
		return false
	var free: Variant = data.get("free_motion", false)
	if not free is bool:
		return false
	if free:
		if (not terrain.micro or not _valid_link(start, target, terrain)
			or not terrain.segment_is_clear(point, Vector2(target))
			or point.distance_to(Vector2(start)) > ROUTE_LOOKAHEAD + 1.0):
			return false
		if start == target and point.distance_to(Vector2(start)) > WAYPOINT_REACH + 0.001:
			return false
		var learned_food: Variant = data.get("learned_food")
		if not learned_food is Vector2i or (learned_food != NO_CELL and not terrain.contains(learned_food)):
			return false
	else:
		if start != target:
			if (target - start) not in terrain.neighbors_from(start) if terrain.micro else (target - start).abs().x + (target - start).abs().y != 1:
				return false
		var expected := Geometry2D.get_closest_point_to_segment(point, Vector2(start), Vector2(target))
		if point.distance_squared_to(expected) > 0.000001:
			return false
	if (
		not _valid_measure(data.get("speed"), 0.0, MICRO_MAX_SPEED if terrain.micro else 0.5)
		or not _valid_measure(data.get("orientation"), -PI - 0.001, PI + 0.001)
		or not _valid_route(data.get("trip_path"), terrain, free)
		or not _valid_route(data.get("learned_path"), terrain, free)
		or data.trip_path.is_empty() or data.trip_path[-1] != Vector2(start)
		or not data.get("activity") is String or data.activity not in ACTIVITIES
		or data.get("decision", "") not in ["", "memory", "explore", "trail"]
		or not data.get("returning") is bool or not data.get("trip_has_food") is bool
		or not data.get("avoid_cell") is Vector2i
	):
		return false
	if free and ((data.learned_food == NO_CELL) != data.learned_path.is_empty()
		or (data.learned_food != NO_CELL and Vector2(data.learned_food).distance_to(data.learned_path[-1]) > FOOD_REACH + WAYPOINT_REACH)):
		return false
	if data.avoid_cell != NO_CELL and not terrain.contains(data.avoid_cell):
		return false
	var design := BodyDesign.new(data.body)
	if (not _valid_count(data.get("crop"), 0, design.capacity * CROP_CAPACITY_FACTOR)
		or not _valid_count(data.get("protein", 0), 0, design.capacity)
		or not _valid_count(data.get("brood_need_memory", 0), 0, 600)):
		return false
	var protein_trip: Variant = data.get("protein_trip", false)
	if not protein_trip is bool or (protein_trip and (not data.trip_has_food or data.get("protein", 0) == 0)):
		return false
	for name in ["busy_ticks", "avoid_ticks", "departure_cooldown"]:
		if not _valid_count(data.get(name), 0, 500):
			return false
	for name in ["foraging_returns", "failed_trips", "learned_steps", "consumed_units"]:
		if not _valid_count(data.get(name), 0, 1_000_000_000):
			return false
	return _valid_count(data.get("interaction_partner"), -1, 1_000_000_000)


func _choose_direction(perception: Dictionary, policy_mode: int, random: RandomNumberGenerator) -> Vector2i:
	var options: Array[Vector2i] = perception.directions
	var at_nest: bool = perception.at_nest
	if not at_nest and (_returning or is_hungry() or _trip_path.size() >= _route_limit):
		_returning = true
		_activity = "carry_insect" if _protein > 0 else "return"
		if _trip_path.size() > 1:
			var back := Vector2i(_trip_path[-2]) - cell
			if back in options:
				return back
		return _correlated_choice(perception, policy_mode, random)

	var food: Vector2i = perception.food_direction
	if food in options and (_avoid_ticks == 0 or cell + food != _avoid_cell):
		_activity = "search"
		return food

	if _may_use_memory(policy_mode) and cell != _avoid_cell:
		var known_index := _learned_path.find(_position)
		if known_index >= 0 and known_index + 1 < _learned_path.size():
			var learned := Vector2i(_learned_path[known_index + 1]) - cell
			var option_index := options.find(learned)
			var crowd: PackedInt32Array = perception.crowd
			if option_index >= 0 and crowd[option_index] <= _crowd_limit():
				_activity = "trail"
				_decision = "memory"
				_learned_steps += 1
				return learned
	return _correlated_choice(perception, policy_mode, random)


func _correlated_choice(perception: Dictionary, policy_mode: int, random: RandomNumberGenerator) -> Vector2i:
	var options: Array[Vector2i] = perception.directions
	var left: PackedFloat32Array = perception.left
	var right: PackedFloat32Array = perception.right
	var crowd: PackedInt32Array = perception.crowd
	var selected := Vector2i.ZERO
	var best := -INF
	var active_trail := false
	var preference := 1.15
	var heading := Vector2.from_angle(_orientation) if _free_motion else Vector2(_heading)
	match policy_mode:
		ForagingPolicy.Mode.EXPLORE:
			preference = 0.52
		ForagingPolicy.Mode.FOLLOW_TRAILS:
			preference = 2.20
	for index in options.size():
		var candidate := options[index]
		var scent := minf(left[index], right[index]) + 0.45 * absf(left[index] - right[index])
		var steering := heading.normalized().dot(Vector2(candidate).normalized()) if _resolution == 4 else heading.dot(Vector2(candidate))
		var bilateral := (right[index] - left[index]) * heading.cross(Vector2(candidate))
		var score := (0.36 if policy_mode == ForagingPolicy.Mode.EXPLORE else 0.53) * steering
		if _resolution == 4:
			score += 1.4 * steering
		score += 0.24 * bilateral + scent * preference
		score += random.randf() * (0.91 if policy_mode == ForagingPolicy.Mode.EXPLORE else 0.79)
		score -= crowd[index] * 0.16
		if _avoid_ticks > 0 and cell + candidate == _avoid_cell:
			score -= 2.50
		if score > best:
			best = score
			selected = candidate
			active_trail = scent > 0.07
	if not _returning:
		_activity = "trail" if active_trail else "search"
		_decision = "trail" if active_trail else "explore"
	return selected


func _follow_segment() -> void:
	if _free_motion:
		_steer_to_waypoint()
		return
	var destination := Vector2(_target)
	var desired := (_target - cell)
	var target_angle := Vector2(desired).angle()
	_orientation = wrapf(rotate_toward(_orientation, target_angle, TURN_RATE), -PI, PI)
	var turn_left := absf(angle_difference(_orientation, target_angle))
	var pace := 0.35 if body.mode == BodyDesign.Mode.LIGHT else 0.265
	if _activity == "trail":
		pace += 0.04
	var scale := 4.0 if _resolution == 4 else (1.25 if _fine else 1.0)
	pace *= scale
	if _resolution == 4:
		pace = minf(pace, 0.88 if body.mode == BodyDesign.Mode.CARRIER else MICRO_MAX_SPEED)
	if turn_left > 0.33:
		pace *= maxf(0.0, cos(turn_left)) * 0.75
	var stride := 0.0 if turn_left >= PI * 0.5 else move_toward(_speed, pace, ACCELERATION * scale)
	var previous := _position
	_position = _position.move_toward(destination, stride)
	_speed = stride if _resolution == 4 else previous.distance_to(_position)
	if _position.is_equal_approx(destination):
		_position = destination
		cell = _target
		_heading = desired
		_remember_step()
		if _trip_has_food:
			_trail_age += 1


func _remember_step() -> void:
	var anchor := Vector2(cell)
	var earlier := _trip_path.find(anchor)
	if earlier >= 0:
		_trip_path.resize(earlier + 1)
	elif _trip_path.size() < _route_limit:
		_trip_path.append(anchor)


func _remembered_target(perception: Dictionary, policy_mode: int) -> Vector2i:
	if not perception.at_nest and (_returning or is_hungry() or _trip_path.size() >= _route_limit):
		_returning = true
		_activity = "carry_insect" if _protein > 0 else "return"
		return _visible_waypoint(_trip_path, _trip_path.size() - 2, -1)
	if perception.food_direction != Vector2i.ZERO or not _may_use_memory(policy_mode):
		return NO_CELL
	if _avoid_ticks > 0 and _learned_food == _avoid_cell:
		return NO_CELL
	var known_index := _learned_path.find(Vector2(cell))
	if known_index < 0 or known_index + 1 >= _learned_path.size():
		return NO_CELL
	var next_option: Vector2i = Vector2i(_learned_path[known_index + 1]) - cell
	var option_index: int = perception.directions.find(next_option)
	if option_index >= 0 and perception.crowd[option_index] > _crowd_limit():
		return NO_CELL
	var waypoint := _visible_waypoint(_learned_path, known_index + 1, 1)
	if waypoint != NO_CELL:
		_activity = "trail"
		_decision = "memory"
		_learned_steps += 1
	return waypoint


func _visible_waypoint(route: PackedVector2Array, first: int, direction: int) -> Vector2i:
	var selected := NO_CELL
	for offset in range(5):
		var index := first + direction * offset
		if index < 0 or index >= route.size():
			break
		var candidate := Vector2i(route[index])
		if candidate == cell or not _can_link(cell, candidate):
			if offset == 0 and _position.distance_squared_to(Vector2(cell)) > WAYPOINT_RECENTER * WAYPOINT_RECENTER:
				# A corner may block the shortcut from an off-center pose.
				# Try again from the middle of the current waypoint.
				return cell
			break
		selected = candidate
	return selected


func _cruise_target(first: Vector2i, direction: Vector2i) -> Vector2i:
	var forward := Vector2(direction).normalized()
	var aim := forward.lerp(Vector2.from_angle(_orientation), 0.45).normalized()
	var best := 0.0
	var selected := first
	# Look just past the next anchor. The anchor guides navigation while the
	# worker keeps its own heading and never snaps to the anchor's center.
	for offset: Vector2i in Terrain.DIRECTIONS:
		var candidate := first + offset
		if Vector2(offset).dot(forward) < 0.0 or candidate == cell:
			continue
		var course := _position.direction_to(Vector2(candidate))
		var score := course.dot(aim)
		if score > best and score >= 0.88 and _can_link(cell, candidate):
			best = score
			selected = candidate
	return selected


func _steer_to_waypoint(reach: float = WAYPOINT_REACH) -> void:
	var destination := Vector2(_target)
	var distance := _position.distance_to(destination)
	if _target == cell and distance <= reach:
		_speed = 0.0
		return
	if distance > reach:
		var desired_angle := _position.angle_to_point(destination)
		var previous_angle := _orientation
		var heading := rotate_toward(previous_angle, desired_angle, TURN_RATE)
		var error := absf(angle_difference(heading, desired_angle))
		var pace := 0.88 if body.mode == BodyDesign.Mode.CARRIER else MICRO_MAX_SPEED
		var stride := minf(distance, move_toward(_speed, pace, ACCELERATION * 4.0))
		stride *= maxf(0.0, cos(error * 1.65))
		var end := _position + Vector2.from_angle(heading) * stride
		_speed = 0.0
		_orientation = wrapf(heading, -PI, PI)
		if stride > 0.0:
			if _terrain.segment_is_clear(_position, end) and _terrain.segment_is_clear(end, destination):
				_position = end
				_speed = stride
			else:
				_try_wall_step(destination, previous_angle, stride)
	if _target != cell and _position.distance_squared_to(destination) <= reach * reach:
		var change := _target - cell
		cell = _target
		_heading = Vector2i(signi(change.x), signi(change.y))
		_remember_step()
		if _trip_has_food:
			_trail_age += maxi(1, roundi(Vector2(change).length()))


func _try_wall_step(destination: Vector2, previous_angle: float, stride: float) -> void:
	var closest := _position.distance_squared_to(destination)
	var selected := _position
	var selected_angle := _orientation
	for turn in [-TURN_RATE, 0.0, TURN_RATE]:
		var heading := previous_angle + float(turn)
		var candidate := _position + Vector2.from_angle(heading) * stride * 0.5
		var distance := candidate.distance_squared_to(destination)
		if (distance < closest and _terrain.segment_is_clear(_position, candidate)
			and _terrain.segment_is_clear(candidate, destination)):
			closest = distance
			selected = candidate
			selected_angle = heading
	_speed = _position.distance_to(selected)
	_position = selected
	_orientation = wrapf(selected_angle, -PI, PI)


func _can_link(start: Vector2i, target: Vector2i) -> bool:
	return _valid_link(start, target, _terrain) and _terrain.segment_is_clear(_position, Vector2(target))


static func _valid_link(start: Vector2i, target: Vector2i, terrain: RefCounted) -> bool:
	return (
		start.distance_squared_to(target) <= ROUTE_LOOKAHEAD * ROUTE_LOOKAHEAD
		and terrain.segment_is_clear(Vector2(start), Vector2(target))
	)


func _rests_here() -> bool:
	return (
		_departure_cooldown > 0
		or (_crop == crop_capacity() and _energy >= _consumption_threshold())
		or (_crop == 0 and is_hungry())
	)


func _donation_threshold() -> float:
	return 0.74 + float(id % 7) * 0.012


func _reception_threshold() -> float:
	return 0.88 + float((id * 3) % 7) * 0.014


func _consumption_threshold() -> float:
	return 0.60 + float((id * 5) % 7) * 0.014


func _crowd_limit() -> int:
	return 2 + id % 3


func _may_use_memory(policy_mode: int) -> bool:
	return policy_mode != ForagingPolicy.Mode.EXPLORE or id % 4 == 0


static func _valid_route(route: Variant, terrain: RefCounted, free: bool) -> bool:
	if not route is PackedVector2Array or route.size() > (MICRO_MAX_ROUTE if terrain.micro else (FINE_MAX_ROUTE if terrain.fine else MAX_ROUTE)):
		return false
	var previous := NO_CELL
	var visited := {}
	for point: Vector2 in route:
		if not point.is_finite():
			return false
		var waypoint := Vector2i(point)
		if Vector2(waypoint) != point or not terrain.contains(waypoint) or visited.has(waypoint):
			return false
		if previous != NO_CELL:
			if free and not _valid_link(previous, waypoint, terrain):
				return false
			if not free and (waypoint - previous not in terrain.neighbors_from(previous) if terrain.micro else (waypoint - previous).abs().x + (waypoint - previous).abs().y != 1):
				return false
		visited[waypoint] = true
		previous = waypoint
	return true


static func _valid_measure(value: Variant, lower: float, upper: float) -> bool:
	return value is float and is_finite(value) and value >= lower and value <= upper


static func _valid_count(value: Variant, lower: int, upper: int) -> bool:
	return value is int and value >= lower and value <= upper
