extends RefCounted

const BodyDesign = preload("res://src/domain/colony/body_design.gd")
const FoodPatch = preload("res://src/domain/colony/food_patch.gd")
const ForagingPolicy = preload("res://src/domain/colony/foraging_policy.gd")
const HUNGER_THRESHOLD := 0.27
const STARVATION_COST := 0.001

var id: int
var body: BodyDesign
var cell: Vector2i
var _nest: Vector2i
var _heading := Vector2i.UP
var _energy := 1.0
var _cargo := 0
var _trail_age := 0
var _movement_wait := 0
var _returning_empty := false


func _init(individual_id: int, design: BodyDesign, nest: Vector2i) -> void:
	id = individual_id
	body = design
	_nest = nest
	cell = nest


func can_forage() -> bool:
	return _cargo == 0 and not _returning_empty and not is_hungry()


func is_hungry() -> bool:
	return _energy <= HUNGER_THRESHOLD


func is_alive() -> bool:
	return _energy > 0.0


func harvest_at(patch: FoodPatch) -> void:
	if patch.cell != cell or not can_forage():
		return
	var picked_up: int = patch.harvest(body.capacity)
	if picked_up > 0:
		_cargo = picked_up
		_trail_age = 0
	elif patch.is_exhausted():
		_returning_empty = true


func finish_empty_trip_at_nest() -> bool:
	assert(cell == _nest)
	if not _returning_empty:
		return false
	_returning_empty = false
	_heading = Vector2i.UP
	return true


func unload_at_nest() -> int:
	assert(cell == _nest)
	var delivered := _cargo
	_cargo = 0
	if delivered > 0:
		_heading = Vector2i.UP
		_trail_age = 0
	return delivered


func feed_at_nest() -> void:
	assert(cell == _nest)
	_energy = 1.0
	_heading = Vector2i.UP


func wait_for_food() -> void:
	_energy = maxf(0.0, _energy - STARVATION_COST)


func move(
	options: Array[Vector2i],
	scent: PackedFloat32Array,
	food_direction: Vector2i,
	policy: ForagingPolicy,
	random: RandomNumberGenerator
) -> void:
	_energy = maxf(0.0, _energy - body.energy_cost)
	if _movement_wait > 0:
		_movement_wait -= 1
		return
	_movement_wait = body.movement_interval - 1
	var next_direction := food_direction
	if not can_forage():
		next_direction = _direction_home(options)
	elif next_direction == Vector2i.ZERO:
		next_direction = policy.choose_outbound(options, scent, _heading, random)
	cell += next_direction
	_heading = next_direction
	if _cargo > 0:
		_trail_age += 1


func trail_strength() -> float:
	if _cargo == 0:
		return 0.0
	return 0.32 / (1.0 + float(_trail_age) * 0.22)


func read_view() -> Dictionary:
	return {
		"cell": cell, "cargo": _cargo, "energy": _energy, "morphology": body.mode,
		"empty_return": _returning_empty,
	}


func capture() -> Dictionary:
	return {
		"id": id, "body": body.mode, "cell": cell, "heading": _heading, "energy": _energy,
		"cargo": _cargo, "trail_age": _trail_age, "movement_wait": _movement_wait,
		"empty_return": _returning_empty,
	}


func restore_motion(snapshot: Dictionary) -> void:
	cell = snapshot.cell
	_heading = snapshot.heading
	_energy = snapshot.energy
	_cargo = snapshot.cargo
	_trail_age = snapshot.trail_age
	_movement_wait = snapshot.movement_wait
	_returning_empty = snapshot.get("empty_return", false)


func _direction_home(options: Array[Vector2i]) -> Vector2i:
	var best := options[0]
	var best_distance := _distance_home(cell + best)
	for direction: Vector2i in options:
		var distance := _distance_home(cell + direction)
		if distance < best_distance or (distance == best_distance and direction == _heading):
			best = direction
			best_distance = distance
	return best


func _distance_home(point: Vector2i) -> int:
	return (point - _nest).abs().x + (point - _nest).abs().y
