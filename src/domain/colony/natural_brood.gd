class_name NaturalColonyBrood
extends "res://src/domain/colony/brood.gd"

const Terrain = preload("res://src/domain/colony/terrain.gd")
const NaturalWorker = preload("res://src/domain/colony/natural_worker.gd")
const EGG_TICKS := 17
const GROWTH_PER_FEED := 28
const CARE_TICKS := 6

var cell: Vector2i
var _growth_ticks := 0
var _care_ticks := 0
var _status := "still"
var _carrier_id := -1
var _target_cell := Vector2i(-1, -1)
var _carrier_position := Vector2(cell)


func _init(
	individual_id: int, design: BodyDesign, location: Vector2i, initial_age: int = 0
) -> void:
	super(individual_id, design, initial_age)
	cell = location


func stage() -> String:
	if age < EGG_TICKS:
		return "egg"
	if age < _pupation_age(body):
		return "larva"
	return "pupa"


func develop() -> bool:
	if _carrier_id >= 0:
		return false
	if _care_ticks > 0:
		_care_ticks -= 1
		if _care_ticks == 0:
			_status = "still"
		return false
	if stage() == "larva":
		if _growth_ticks == 0:
			return false
		_growth_ticks -= 1
	return super.develop()


func wants_food() -> bool:
	return stage() == "larva" and _carrier_id == -1 and _growth_ticks == 0 and _care_ticks == 0


func feed_from(worker: NaturalWorker) -> int:
	if not wants_food() or not _is_near(worker):
		return 0
	var intake := worker.use_for_care(1)
	if intake == 0:
		return 0
	_growth_ticks = GROWTH_PER_FEED
	_care_ticks = CARE_TICKS
	_status = "feeding"
	worker.begin_service("care", CARE_TICKS)
	worker.face_contact(Vector2(cell))
	return intake


func feed_protein_from(worker: NaturalWorker) -> int:
	if not wants_food() or not _is_near(worker):
		return 0
	var intake := worker.use_protein_for_brood(1)
	if intake == 0:
		return 0
	_growth_ticks = GROWTH_PER_FEED
	_care_ticks = CARE_TICKS
	_status = "feeding"
	worker.begin_service("care", CARE_TICKS)
	worker.face_contact(Vector2(cell))
	return intake


func carry_toward(destination: Vector2i, worker: NaturalWorker, terrain: RefCounted) -> bool:
	if (
		_carrier_id >= 0 or _care_ticks > 0 or not worker.is_available()
		or worker.cell != cell or worker.position != Vector2(cell)
		or destination.y != terrain.nest.y
		or absi(destination.x - cell.x) != 1 or not terrain.contains(destination)
	):
		return false
	if not worker.travel_for_service(destination, "carry_brood"):
		return false
	_carrier_id = worker.id
	_target_cell = destination
	_carrier_position = worker.position
	_status = "carried"
	return true


func update_carrier(worker: NaturalWorker) -> void:
	if _carrier_id < 0:
		return
	if worker == null or worker.id != _carrier_id:
		_release_carrier()
		return
	_carrier_position = worker.position
	if worker.at_center() and worker.cell == _target_cell:
		cell = _target_cell
		worker.begin_service("rest", 1)
		_release_carrier()


func carrier_id() -> int:
	return _carrier_id


func read_view() -> Dictionary:
	return {
		"id": id, "position": _carrier_position if _carrier_id >= 0 else Vector2(cell), "cell": cell,
		"carrier_id": _carrier_id, "stage": stage(),
		"status": "hungry" if wants_food() else _status,
	}


func capture() -> Dictionary:
	var snapshot := super.capture()
	snapshot.merge({
		"cell": cell, "growth_ticks": _growth_ticks, "care_ticks": _care_ticks, "status": _status,
		"carrier_id": _carrier_id, "target_cell": _target_cell,
	})
	return snapshot


static func accepts(snapshot: Dictionary, terrain: RefCounted) -> bool:
	var location: Variant = snapshot.get("cell")
	var individual_id: Variant = snapshot.get("id")
	var design: Variant = snapshot.get("body")
	var developmental_age: Variant = snapshot.get("age")
	var growth: Variant = snapshot.get("growth_ticks")
	var care: Variant = snapshot.get("care_ticks")
	var status: Variant = snapshot.get("status")
	var carrier_id: Variant = snapshot.get("carrier_id", -1)
	var target: Variant = snapshot.get("target_cell", Vector2i(-1, -1))
	if (
		not location is Vector2i or location.y != terrain.nest.y or not terrain.contains(location)
		or not individual_id is int or individual_id < 0 or not BodyDesign.accepts(design)
		or not developmental_age is int or developmental_age < 0
		or not growth is int or growth < 0 or growth > GROWTH_PER_FEED
		or not care is int or care < 0 or care > CARE_TICKS
		or not carrier_id is int or carrier_id < -1
		or not target is Vector2i
		or (carrier_id == -1 and target != Vector2i(-1, -1))
		or (carrier_id >= 0 and (target.y != terrain.nest.y or not terrain.contains(target)
			or absi(target.x - location.x) != 1))
		or (status != "carried" if carrier_id >= 0 else
			(status != "still" if care == 0 else status != "feeding"))
	):
		return false
	var body_design := BodyDesign.new(design)
	if developmental_age >= body_design.development_ticks:
		return false
	if status == "feeding" and (growth != GROWTH_PER_FEED or developmental_age >= _pupation_age(body_design)):
		return false
	return developmental_age >= EGG_TICKS or (growth == 0 and status != "feeding")


static func restore(snapshot: Dictionary, terrain: RefCounted) -> NaturalColonyBrood:
	if not accepts(snapshot, terrain):
		return null
	var brood := new(
		snapshot.id, BodyDesign.new(snapshot.body), snapshot.cell, snapshot.age
	)
	brood._growth_ticks = snapshot.growth_ticks
	brood._care_ticks = snapshot.care_ticks
	brood._status = snapshot.status
	brood._carrier_id = snapshot.get("carrier_id", -1)
	brood._target_cell = snapshot.get("target_cell", Vector2i(-1, -1))
	return brood


func _release_carrier() -> void:
	_carrier_id = -1
	_target_cell = Vector2i(-1, -1)
	_carrier_position = Vector2(cell)
	_status = "still"


func _is_near(worker: NaturalWorker) -> bool:
	return worker.is_available() and worker.position.distance_to(Vector2(cell)) <= NaturalWorker.CONTACT_RANGE


static func _pupation_age(design: BodyDesign) -> int:
	return floori(float(design.development_ticks) * 0.73)
