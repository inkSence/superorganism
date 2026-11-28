extends RefCounted

const Ant = preload("res://src/domain/ant.gd")
const PheromoneField = preload("res://src/domain/pheromone_field.gd")
const GRID_SIZE := 128

var _ants: Array[Ant] = []
var _field: PheromoneField
var _random := RandomNumberGenerator.new()


func _init(population: int, seed: int) -> void:
	assert(population >= 0)
	_random.seed = seed
	var bounds := Rect2i(0, 0, GRID_SIZE, GRID_SIZE)
	_field = PheromoneField.new(bounds)
	for id: int in population:
		var position := Vector2i(
			_random.randi_range(0, GRID_SIZE - 1), _random.randi_range(0, GRID_SIZE - 1)
		)
		var heading: Vector2i = Ant.DIRECTIONS[_random.randi_range(0, Ant.DIRECTIONS.size() - 1)]
		_ants.append(Ant.new(id, position, heading, bounds))


func step() -> void:
	# Perception uses the same field for every ant throughout the movement phase.
	for ant: Ant in _ants:
		ant.move(_field.stronger_direction_from(ant.cell()), _random)
	_field.decay()
	for ant: Ant in _ants:
		_field.receive_trail(ant.cell())


func read_positions() -> PackedVector2Array:
	var positions := PackedVector2Array()
	positions.resize(_ants.size())
	for index: int in _ants.size():
		positions[index] = Vector2(_ants[index].cell())
	return positions


func read_pheromones() -> PackedFloat32Array:
	return _field.read_concentrations()


func read_ant_states() -> PackedInt32Array:
	var states := PackedInt32Array()
	for ant: Ant in _ants:
		states.append_array(ant.read_state())
	return states
