class_name ColonyQueen
extends RefCounted

const Terrain = preload("res://src/domain/colony/terrain.gd")
const NaturalWorker = preload("res://src/domain/colony/natural_worker.gd")
const CROP_CAPACITY := 4
const EGG_COST := 1
const EGG_INTERVAL := 64
const FEEDING_TICKS := 8

var cell: Vector2i
var _crop := 1
var _energy := 0.90
var _egg_delay := 20
var _contact_ticks := 0
var _orientation := -PI * 0.5
var _activity := "rest"


func _init(nest_cell: Vector2i = Terrain.NEST) -> void:
	cell = nest_cell


func tick() -> void:
	_egg_delay = maxi(0, _egg_delay - 1)
	_contact_ticks = maxi(0, _contact_ticks - 1)
	_energy = maxf(0.0, _energy - 0.0007)
	if _energy <= 0.55 and _crop > 0:
		_crop -= 1
		_energy = minf(1.0, _energy + 0.27)
	if _contact_ticks == 0:
		_activity = "rest"


func wants_food() -> bool:
	return _contact_ticks == 0 and _crop < CROP_CAPACITY


func feed_from(worker: NaturalWorker) -> int:
	if not wants_food() or worker.position.distance_to(Vector2(cell)) > NaturalWorker.CONTACT_RANGE:
		return 0
	var intake := worker.use_for_care(1)
	if intake == 0:
		return 0
	_crop += intake
	var towards_worker := Vector2(cell).direction_to(worker.position)
	if towards_worker != Vector2.ZERO:
		_orientation = towards_worker.angle()
	_activity = "share"
	_contact_ticks = FEEDING_TICKS
	worker.begin_service("care", FEEDING_TICKS)
	worker.face_contact(Vector2(cell))
	return intake


func can_lay() -> bool:
	return _egg_delay == 0 and _contact_ticks == 0 and _crop >= EGG_COST and _energy > 0.49


func lay_egg() -> bool:
	if not can_lay():
		return false
	_crop -= EGG_COST
	_egg_delay = EGG_INTERVAL
	_contact_ticks = FEEDING_TICKS
	_activity = "lay"
	return true


func read_view() -> Dictionary:
	return {
		"cell": cell, "position": Vector2(cell), "orientation": _orientation, "speed": 0.0,
		"activity": _activity, "energy": _energy, "crop": _crop,
	}


func capture() -> Dictionary:
	return {
		"cell": cell, "crop": _crop, "energy": _energy, "egg_delay": _egg_delay,
		"contact_ticks": _contact_ticks, "orientation": _orientation, "activity": _activity,
	}


static func accepts(snapshot: Dictionary, terrain: RefCounted) -> bool:
	var location: Variant = snapshot.get("cell")
	var energy: Variant = snapshot.get("energy")
	var angle: Variant = snapshot.get("orientation")
	var activity: Variant = snapshot.get("activity")
	var contact: Variant = snapshot.get("contact_ticks")
	return (
		location is Vector2i and location.y == Terrain.NEST.y and terrain.contains(location)
		and energy is float and is_finite(energy) and energy >= 0.0 and energy <= 1.0
		and angle is float and is_finite(angle) and absf(angle) <= PI + 0.001
		and _bounded_int(snapshot.get("crop"), CROP_CAPACITY)
		and _bounded_int(snapshot.get("egg_delay"), EGG_INTERVAL)
		and _bounded_int(contact, FEEDING_TICKS)
		and (activity == "rest" if contact == 0 else activity in ["lay", "share"])
	)


static func restore(snapshot: Dictionary, terrain: RefCounted) -> ColonyQueen:
	if not accepts(snapshot, terrain):
		return null
	var queen := new(snapshot.cell)
	queen._crop = snapshot.crop
	queen._energy = snapshot.energy
	queen._egg_delay = snapshot.egg_delay
	queen._contact_ticks = snapshot.contact_ticks
	queen._orientation = snapshot.orientation
	queen._activity = snapshot.activity
	return queen


static func _bounded_int(value: Variant, ceiling: int) -> bool:
	return value is int and value >= 0 and value <= ceiling
