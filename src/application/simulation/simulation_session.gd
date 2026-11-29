extends RefCounted

const World = preload("res://src/domain/simulation/nest_world.gd")
const SavePort = preload("res://src/application/simulation/ports/outbound/colony_save_port.gd")
const ConstructionSettings = preload("res://src/application/config/construction_settings.gd")
const Earthworks = preload("res://src/domain/nest/earthworks.gd")
const ColonyView = preload("res://src/application/simulation/read_models/colony_view.gd")
const SpatialView = preload("res://src/application/simulation/read_models/spatial_view.gd")

const SaveStatus = SavePort.Status

var _world: World
var _saves: SavePort


func _init(saves: SavePort) -> void:
	_saves = saves
	start()


func start() -> void:
	_world = World.new(_new_earthworks())


func start_founding(seed: int = 42) -> void:
	_world = World.founding(_new_earthworks(), seed)


static func _new_earthworks() -> Earthworks:
	return Earthworks.new(ConstructionSettings.EARTHWORK_SPEED, ConstructionSettings.EXCAVATION_DEPTH_RADIUS,
		ConstructionSettings.CONTACT_SENSITIVITY, ConstructionSettings.SOCIAL_REINFORCEMENT,
		ConstructionSettings.SITE_FIDELITY)


func start_earthworks_demo() -> void:
	start_founding(42)
	for tick: int in 7000:
		_world.step()
		for job: Dictionary in _world.read_construction().jobs:
			if job.phase == "inspect" and job.stand.z == job.face.z:
				return


func milestone() -> int:
	return _world.founding_milestone()


func step() -> void:
	_world.step()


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
	return SaveStatus.SUCCESS
