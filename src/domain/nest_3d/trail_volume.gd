extends RefCounted

const Terrain = preload("res://src/domain/nest_3d/volume_terrain.gd")
const MAX_STRENGTH := 1.0
const SPREAD := 0.07
const FADE := 0.96
const MIN_STRENGTH := 0.0001

var _strength: Dictionary[Vector3i, float] = {}
var _air_neighbors: Dictionary[Vector3i, Array] = {}
var _terrain: Terrain
var _terrain_revision := -1


func at(cell: Vector3i) -> float:
	return _strength.get(cell, 0.0)


func deposit(cell: Vector3i) -> void:
	var concentration := at(cell)
	_strength[cell] = concentration + (MAX_STRENGTH - concentration) * 0.19


func diffuse(terrain: Terrain) -> void:
	if terrain != _terrain or terrain.revision() != _terrain_revision:
		_air_neighbors.clear()
		_terrain = terrain
		_terrain_revision = terrain.revision()
	var next: Dictionary[Vector3i, float] = {}
	for cell: Vector3i in _strength:
		var portion := _strength[cell] * FADE
		var retained := portion
		for neighbor: Vector3i in _neighbors(cell, terrain):
			next[neighbor] = next.get(neighbor, 0.0) + portion * SPREAD
			retained -= portion * SPREAD
		next[cell] = next.get(cell, 0.0) + retained
	for cell: Vector3i in next.keys():
		if next[cell] < MIN_STRENGTH:
			next.erase(cell)
		else:
			next[cell] = minf(next[cell], MAX_STRENGTH)
	_strength = next


func _neighbors(cell: Vector3i, terrain: Terrain) -> Array[Vector3i]:
	if not _air_neighbors.has(cell):
		var adjacent: Array[Vector3i] = []
		for offset: Vector3i in Terrain.FACES:
			var neighbor := cell + offset
			if terrain.is_air(neighbor):
				adjacent.append(neighbor)
		_air_neighbors[cell] = adjacent
	return _air_neighbors[cell]


func read_values() -> Dictionary[Vector3i, float]:
	return _strength.duplicate()


func restore(values: Dictionary, terrain: Terrain) -> bool:
	var valid: Dictionary[Vector3i, float] = {}
	for cell: Variant in values:
		if not cell is Vector3i or not terrain.is_air(cell):
			return false
		var strength: Variant = values[cell]
		if not strength is float or not is_finite(strength) or strength < 0.0 or strength > MAX_STRENGTH:
			return false
		valid[cell] = strength
	_strength = valid
	return true
