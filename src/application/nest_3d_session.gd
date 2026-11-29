extends RefCounted

const World = preload("res://src/domain/nest_3d/nest_world.gd")
const SavePort = preload("res://src/application/colony_save_port.gd")
const ConstructionSettings = preload("res://src/application/config/construction_settings.gd")
const Earthworks = preload("res://src/domain/nest_3d/earthworks.gd")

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
	return Earthworks.new(ConstructionSettings.EARTHWORK_SPEED, ConstructionSettings.EXCAVATION_DEPTH_RADIUS)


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
	return _world.read_view()


func read_geometry(after: int) -> Dictionary:
	return _world.read_geometry(after)


func read_trails() -> Dictionary:
	return _world.read_trails()


func save() -> Error:
	return _saves.write(_world.capture_snapshot())


func load_saved() -> Error:
	var record := _saves.read()
	if record.error != OK:
		return record.error
	if record.snapshot == null:
		return ERR_FILE_CORRUPT
	var restored: World = World.restore_snapshot(_new_earthworks(), record.snapshot)
	if restored == null:
		return ERR_FILE_CORRUPT
	_world = restored
	return OK
