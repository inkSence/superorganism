extends RefCounted

const World = preload("res://src/domain/simulation/nest_world.gd")
const SavePort = preload("res://src/application/simulation/ports/outbound/colony_save_port.gd")
const ConstructionSettings = preload("res://src/application/config/construction_settings.gd")
const Formicarium = preload("res://src/application/config/formicarium_settings.gd")
const Earthworks = preload("res://src/domain/nest/earthworks.gd")
const ColonyView = preload("res://src/application/simulation/read_models/colony_view.gd")
const SpatialView = preload("res://src/application/simulation/read_models/spatial_view.gd")

const SaveStatus = SavePort.Status

var _world: World
var _world_before_demo: World
var _saves: SavePort
var _observed_ant := -1
var _observations: Array[Dictionary] = []
var _last_observation := {}


func _init(saves: SavePort) -> void:
	_saves = saves
	start()


func start() -> void:
	observe_ant(-1)
	_world = World.new(_new_earthworks())


func start_founding(seed: int = 42, site_fidelity: int = ConstructionSettings.SITE_FIDELITY) -> void:
	observe_ant(-1)
	_world = World.founding(_new_earthworks(site_fidelity), seed)


static func _new_earthworks(site_fidelity: int = ConstructionSettings.SITE_FIDELITY) -> Earthworks:
	return Earthworks.new(ConstructionSettings.EARTHWORK_SPEED, ConstructionSettings.EXCAVATION_DEPTH_RADIUS,
		ConstructionSettings.CONTACT_SENSITIVITY, ConstructionSettings.SOCIAL_REINFORCEMENT,
		site_fidelity)


func start_earthworks_demo(seed: int = Formicarium.DEMO_SEED) -> Dictionary:
	start_founding(seed)
	for tick: int in Formicarium.DEMO_TICK_LIMIT:
		_world.step()
		var id := _world.observe_side_on_inspection()
		if id >= 0:
			return {"found": true, "tick": tick + 1, "ant_id": id}
	return {"found": false, "tick": Formicarium.DEMO_TICK_LIMIT, "ant_id": -1}


func preserve_before_demo() -> void:
	_world_before_demo = _world


func resume_before_demo() -> bool:
	if _world_before_demo == null:
		return false
	_world = _world_before_demo
	_world_before_demo = null
	observe_ant(-1)
	return true


func milestone() -> int:
	return _world.founding_milestone()


func step() -> void:
	_world.step()
	_sample_observation()


func observe_ant(id: int) -> void:
	_observed_ant = id
	_observations.clear()
	_last_observation.clear()
	_sample_observation()


func read_ant_observation(id: int) -> Dictionary:
	var current := ColonyView.ant_observation(_world.observe_worker(id)) if id >= 0 else {}
	return {"current": current, "history": _observations.duplicate(true) if id == _observed_ant else []}


func _sample_observation() -> void:
	if _observed_ant < 0:
		return
	var sample := ColonyView.ant_observation(_world.observe_worker(_observed_ant))
	if sample.is_empty():
		return
	var changed: bool = sample.activity != _last_observation.get("activity")
	var reason_changed: bool = not String(sample.reason).is_empty() and sample.reason != _last_observation.get("reason")
	if changed or reason_changed or sample.soil_load != _last_observation.get("soil_load"):
		_observations.append(sample)
		if _observations.size() > Formicarium.HISTORY_LIMIT:
			_observations.pop_front()
	_last_observation = sample


func set_marked(marked: bool) -> void:
	_world.set_marked(marked)


func set_behavior(mode: int) -> void:
	_world.set_behavior(mode)


func set_morphology(mode: int) -> void:
	_world.set_morphology(mode)


func read_view() -> Dictionary:
	return ColonyView.from_domain(_world.read_view())


func read_geometry(after: int) -> Dictionary:
	return SpatialView.geometry(_world.read_geometry(after))


func read_trails() -> Array[Array]:
	return SpatialView.trails(_world.read_trails())


func read_excavation_metrics() -> Dictionary:
	var earth := _world.read_construction()
	return {"removed": earth.removed, "deposited": earth.deposited,
		"opened": earth.opened, "reach": _world.observe_excavation_reach(), "outcomes": earth.restraints}


func save() -> SavePort.Status:
	return _saves.write(_world.capture_snapshot())


func load_saved() -> SavePort.Status:
	var record := _saves.read()
	if record.status != SaveStatus.SUCCESS:
		return record.status
	if record.snapshot == null:
		return SaveStatus.INVALID
	var restored: World = World.restore_snapshot(_new_earthworks(), record.snapshot)
	if restored == null:
		return SaveStatus.INVALID
	_world = restored
	_world_before_demo = null
	observe_ant(-1)
	return SaveStatus.SUCCESS
