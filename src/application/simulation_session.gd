extends RefCounted

const SimulationWorld = preload("res://src/domain/simulation_world.gd")
const GRID_SIZE := SimulationWorld.GRID_SIZE

var _world: SimulationWorld


func _init(population: int, seed: int) -> void:
	_world = SimulationWorld.new(population, seed)


func step() -> void:
	_world.step()


func read_positions() -> PackedVector2Array:
	return _world.read_positions()


func read_pheromones() -> PackedFloat32Array:
	return _world.read_pheromones()
