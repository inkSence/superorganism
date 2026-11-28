extends RefCounted

const DIRECTIONS: Array[Vector2i] = [Vector2i.UP, Vector2i.RIGHT, Vector2i.DOWN, Vector2i.LEFT]
const TURN_CHANCE := 0.125

var _id: int
var _position: Vector2i
var _heading: Vector2i
var _bounds: Rect2i


func _init(id: int, position: Vector2i, heading: Vector2i, bounds: Rect2i) -> void:
	assert(id >= 0)
	assert(bounds.size.x > 1 and bounds.size.y > 1)
	assert(bounds.has_point(position))
	assert(heading in DIRECTIONS)
	_id = id
	_position = position
	_heading = heading
	_bounds = bounds


func move(trail_direction: Vector2i, random: RandomNumberGenerator) -> void:
	var direction := _heading
	if trail_direction != Vector2i.ZERO:
		assert(trail_direction in DIRECTIONS)
		direction = trail_direction
	elif random.randf() < TURN_CHANCE:
		direction = DIRECTIONS[random.randi_range(0, DIRECTIONS.size() - 1)]

	if not _bounds.has_point(_position + direction):
		direction = -direction
	_position += direction
	_heading = direction


func cell() -> Vector2i:
	return _position


func read_state() -> PackedInt32Array:
	return PackedInt32Array([_id, _position.x, _position.y, _heading.x, _heading.y])
