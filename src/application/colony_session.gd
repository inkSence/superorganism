extends RefCounted

const ColonyWorld = preload("res://src/domain/colony/colony_world.gd")
const ColonySavePort = preload("res://src/application/colony_save_port.gd")

const DEFAULT_SEED := 42

var _world: ColonyWorld
var _saves: ColonySavePort


func _init(saves: ColonySavePort, seed: int = DEFAULT_SEED) -> void:
	_saves = saves
	start(seed)


func start(seed: int = DEFAULT_SEED) -> void:
	_world = ColonyWorld.new(seed, ColonyWorld.Scenario.NATURAL)


func step() -> void:
	_world.step()


func set_behavior(mode: int) -> void:
	_world.set_behavior(mode)


func set_morphology(mode: int) -> void:
	_world.set_morphology(mode)


func read_view() -> Dictionary:
	return _world.read_view()


func save() -> Error:
	return _saves.write(_world.capture())


func load_saved() -> Error:
	var record := _saves.read()
	var error: int = record["error"]
	if error != OK:
		return error
	var restored: ColonyWorld = ColonyWorld.restore(record["snapshot"])
	if restored == null:
		return ERR_FILE_CORRUPT
	_world = restored
	return OK
