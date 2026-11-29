extends RefCounted

const Soil = preload("res://src/domain/nest_3d/soil.gd")
const SIZE := Vector3i(20, 10, 5)
const LEGACY_SIZE := Vector3i(20, 10, 18)
const FINE_SIZE := SIZE * 2
const DEEP_LAYOUT := 1
const GALLERIES_LAYOUT := 2
const CHAMBERS_LAYOUT := 3
const SURFACE_LAYOUT := 4
const CONNECTED_LAYOUT := 5
const FINE_LAYOUT := 6
const FOUNDING_LAYOUT := 7
const SURFACE_EXIT := Vector3i(11, 9, 3)
const EXTENSION_SHAFT: Array[Vector3i] = [Vector3i(8, 4, 3), Vector3i(8, 5, 3)]
const FINE_EXIT := Vector3i(23, 19, 7)
const FINE_SHAFT: Array[Vector3i] = [
	Vector3i(16, 8, 7), Vector3i(16, 9, 7), Vector3i(16, 10, 7), Vector3i(16, 11, 7),
]
const BLOCK_SIZE := 6
const BODY_RADIUS := 0.32
const NO_CELL := Vector3i(-1, -1, -1)
const FACES: Array[Vector3i] = [
	Vector3i.RIGHT, Vector3i.LEFT, Vector3i.FORWARD, Vector3i.BACK, Vector3i.UP, Vector3i.DOWN,
]
const SUPPORT_NORMALS: Array[Vector3i] = [
	Vector3i.UP, Vector3i.RIGHT, Vector3i.LEFT, Vector3i.FORWARD, Vector3i.BACK,
]
const DIAGONALS: Array[Vector3i] = [
	Vector3i(1, 0, 1), Vector3i(-1, 0, 1), Vector3i(1, 0, -1), Vector3i(-1, 0, -1),
]

# Each excavation or closure invalidates the affected blocks.
var _layout: int
var _size: Vector3i
var _opened: Array[Vector3i] = []
var _changes: Array[Vector3i] = []
var _erosion: Dictionary[Vector3i, int] = {}
var _topology_revision := 0
var _founding_exit := NO_CELL
var _openings: Dictionary[Vector3i, bool] = {}
var _link_support: Dictionary[Vector3i, Dictionary] = {}


func _init(layout: int = FINE_LAYOUT) -> void:
	_layout = layout
	match layout:
		DEEP_LAYOUT:
			_size = LEGACY_SIZE
		FINE_LAYOUT, FOUNDING_LAYOUT:
			_size = FINE_SIZE
		_:
			_size = SIZE


func cell_size() -> float:
	return 0.5 if _layout in [FINE_LAYOUT, FOUNDING_LAYOUT] else 1.0


func dimensions() -> Vector3i:
	return _size


func surface_exit() -> Vector3i:
	if _layout == FOUNDING_LAYOUT:
		return _founding_exit
	if _layout == FINE_LAYOUT:
		return FINE_EXIT
	return SURFACE_EXIT if _layout in [SURFACE_LAYOUT, CONNECTED_LAYOUT] else NO_CELL


func inside(cell: Vector3i) -> bool:
	return cell.x >= 0 and cell.y >= 0 and cell.z >= 0 and cell.x < _size.x and cell.y < _size.y and cell.z < _size.z


func is_air(cell: Vector3i) -> bool:
	return _initial_air(cell) or _openings.has(cell)


func is_earth(cell: Vector3i) -> bool:
	return inside(cell) and not is_air(cell)


func can_excavate(stand: Vector3i, target: Vector3i) -> bool:
	return (
		target.y < (_size.y if _layout == FOUNDING_LAYOUT else _size.y - 1) and target.y > 0
		and target.x > 0 and target.x < _size.x - 1 and target.z > 0 and target.z < _size.z - 1
		and is_earth(target) and (target - stand).length_squared() == 1
		and is_air(stand) and support_at(stand) != Vector3i.ZERO
	)


func excavate(stand: Vector3i, target: Vector3i) -> bool:
	if not can_excavate(stand, target):
		return false
	_erosion.erase(target)
	_topology_revision += 1
	_openings[target] = true
	_opened.append(target)
	_changes.append(target)
	if _layout == FOUNDING_LAYOUT and target.y == _size.y - 1:
		_founding_exit = target
	_link_support.clear()
	return true


func close_foundation_exit(stand: Vector3i) -> bool:
	if _layout != FOUNDING_LAYOUT or _founding_exit != stand + Vector3i.UP or not is_air(stand):
		return false
	_topology_revision += 1
	_openings.erase(_founding_exit)
	_changes.append(_founding_exit)
	_founding_exit = NO_CELL
	_link_support.clear()
	return true


func support_at(cell: Vector3i) -> Vector3i:
	for normal: Vector3i in SUPPORT_NORMALS:
		if is_earth(cell - normal):
			return normal
	return Vector3i.ZERO


func movement_support(from: Vector3i, to: Vector3i) -> Vector3i:
	if not _link_support.has(from):
		_link_support[from] = {}
	var links: Dictionary = _link_support[from]
	if not links.has(to):
		links[to] = _compute_movement_support(from, to)
	return links[to]


func _compute_movement_support(from: Vector3i, to: Vector3i) -> Vector3i:
	var offset := to - from
	if not is_air(from) or not is_air(to):
		return Vector3i.ZERO
	if offset.length_squared() == 2 and offset.y == 0:
		var first := from + Vector3i(offset.x, 0, 0)
		var second := from + Vector3i(0, 0, offset.z)
		# The swept body overlaps both side cells at a diagonal corner.
		if is_air(first) and is_air(second):
			for cell: Vector3i in [from, first, second, to]:
				if not _is_movement_support(cell + Vector3i.DOWN):
					return Vector3i.ZERO
			return Vector3i.UP
	if offset.length_squared() != 1:
		return Vector3i.ZERO
	var lip := _surface_support(from, to)
	if lip != Vector3i.ZERO:
		return lip
	# The two air cells contain the full swept body. Both need a common support.
	for normal: Vector3i in SUPPORT_NORMALS:
		if Vector3(normal).dot(Vector3(offset)) == 0 and _is_movement_support(from - normal) and _is_movement_support(to - normal):
			return normal
	return Vector3i.ZERO


func _surface_support(from: Vector3i, to: Vector3i) -> Vector3i:
	if from.y != _size.y and to.y != _size.y:
		return Vector3i.ZERO
	var mouth := from if from.y == _size.y else to
	if not is_air(mouth + Vector3i.DOWN):
		mouth = to
	if mouth.y != _size.y or not is_air(mouth + Vector3i.DOWN):
		return Vector3i.ZERO
	var other := to if from == mouth else from
	# Traverse the lip from a supported shaft wall onto solid ground.
	if other == mouth + Vector3i.DOWN:
		return support_at(other)
	if other.y == mouth.y and is_earth(other + Vector3i.DOWN):
		return Vector3i.UP
	return Vector3i.ZERO


func _is_movement_support(cell: Vector3i) -> bool:
	if _layout == FINE_LAYOUT and cell in FINE_SHAFT:
		return false
	return is_earth(cell) and not (_layout == CONNECTED_LAYOUT and cell in EXTENSION_SHAFT)


func neighbors(cell: Vector3i) -> Array[Vector3i]:
	var result: Array[Vector3i] = []
	for offset: Vector3i in FACES:
		if movement_support(cell, cell + offset) != Vector3i.ZERO:
			result.append(cell + offset)
	for offset: Vector3i in DIAGONALS:
		if movement_support(cell, cell + offset) != Vector3i.ZERO:
			result.append(cell + offset)
	return result


func clear_contact(from: Vector3i, to: Vector3i) -> bool:
	# Exact voxel supercover for the local ray, including edge and corner contacts.
	if not is_air(from) or not is_air(to):
		return false
	var delta := to - from
	var cell := from
	var increment := delta.sign()
	var stride := Vector3(INF, INF, INF)
	for axis: int in 3:
		if delta[axis] != 0:
			stride[axis] = 1.0 / absf(delta[axis])
	var boundary := stride * 0.5
	while cell != to:
		var next := minf(boundary.x, minf(boundary.y, boundary.z))
		var entered: Array[Vector3i] = [cell]
		for axis: int in 3:
			if absf(boundary[axis] - next) > 0.00001 or increment[axis] == 0:
				continue
			var step := Vector3i.ZERO
			step[axis] = increment[axis]
			for index: int in entered.size():
				var touched := entered[index] + step
				if not is_air(touched):
					return false
				entered.append(touched)
			boundary[axis] += stride[axis]
		cell = entered.back()
	return true


func note_erosion(cell: Vector3i, removed: int) -> void:
	_erosion[cell] = removed
	_changes.append(cell)


func topology_revision() -> int:
	return _topology_revision


func revision() -> int:
	return _changes.size()


func openings() -> Array[Vector3i]:
	return _opened.duplicate()


func changed_blocks(after: int) -> Array[Vector3i]:
	var result: Array[Vector3i] = []
	if after < 0:
		var counts := _block_of(_size - Vector3i.ONE) + Vector3i.ONE
		for z: int in counts.z:
			for y: int in counts.y:
				for x: int in counts.x:
					result.append(Vector3i(x, y, z))
		return result
	for index: int in range(after, _changes.size()):
		var cell := _changes[index]
		# Meshing reads a one-cell halo, including diagonal blocks at corners.
		for z: int in range(cell.z - 1, cell.z + 2):
			for y: int in range(cell.y - 1, cell.y + 2):
				for x: int in range(cell.x - 1, cell.x + 2):
					var sample := Vector3i(x, y, z)
					if not inside(sample):
						continue
					var block := _block_of(sample)
					if block not in result:
						result.append(block)
	return result


func read_block(block: Vector3i) -> Dictionary:
	var origin := block * BLOCK_SIZE
	var extent := (_size - origin).min(Vector3i.ONE * BLOCK_SIZE)
	var samples := extent + Vector3i.ONE * 2
	var earth := PackedByteArray()
	var erosion := PackedByteArray()
	earth.resize(samples.x * samples.y * samples.z)
	erosion.resize(earth.size())
	for z: int in samples.z:
		for y: int in samples.y:
			for x: int in samples.x:
				var cell := origin + Vector3i(x, y, z) - Vector3i.ONE
				if is_earth(cell):
					var index := x + samples.x * (y + samples.y * z)
					earth[index] = 1
					erosion[index] = roundi(255.0 * _erosion.get(cell, 0) / Soil.CELL_MASS)
	return {"block": block, "origin": origin, "extent": extent, "earth": earth, "erosion": erosion}


static func _block_of(cell: Vector3i) -> Vector3i:
	@warning_ignore("integer_division")
	return cell / BLOCK_SIZE


func _initial_air(cell: Vector3i) -> bool:
	if _layout == DEEP_LAYOUT:
		return _legacy_air(cell)
	if _layout == FINE_LAYOUT:
		return _fine_air(cell)
	if _layout == FOUNDING_LAYOUT:
		return cell.y == _size.y and inside(cell + Vector3i.DOWN)
	return _shallow_air(cell, _layout)


func _fine_air(cell: Vector3i) -> bool:
	if cell.y == _size.y:
		return inside(cell + Vector3i.DOWN)
	if not inside(cell):
		return false
	# Half-cell shoulders where the narrow passage opens into each chamber.
	if cell.z >= 3 and cell.z <= 6:
		if cell.y == 6 and cell.x in [5, 12, 19, 30]:
			return true
		if cell.y == 14 and cell.x in [7, 14, 19, 28]:
			return true
	@warning_ignore("integer_division")
	return _shallow_air(cell / 2, CONNECTED_LAYOUT)


static func _shallow_air(cell: Vector3i, layout: int) -> bool:
	if layout in [SURFACE_LAYOUT, CONNECTED_LAYOUT]:
		if cell.y == SIZE.y:
			return cell.x >= 0 and cell.x < SIZE.x and cell.z >= 0 and cell.z < SIZE.z
		var lowest := 3 if layout == CONNECTED_LAYOUT else 7
		if cell.x == SURFACE_EXIT.x and cell.z == SURFACE_EXIT.z and cell.y >= lowest and cell.y <= SURFACE_EXIT.y:
			return true
	if cell.z < 1 or cell.z > 3:
		return false
	if cell.x < 2 or cell.x > 17:
		return false
	if cell.y in [2, 6]:
		return true
	if layout == GALLERIES_LAYOUT:
		return cell.y in [3, 7] or (cell.y == 4 and cell.x >= 11 and cell.x <= 14)
	var nursery := cell.x >= 10 and cell.x <= 14 and cell.y == 3
	var nursery_crown := cell.x >= 11 and cell.x <= 13 and cell.y == 4
	var upper_pockets := cell.y == 7 and (cell.x in [4, 5, 6] or cell.x in [10, 11, 12, 13])
	var shaft_approach := cell.y == 3 and cell.x == 8
	var lower_pocket := cell.y == 3 and cell.x in [3, 4, 5]
	return nursery or nursery_crown or upper_pockets or shaft_approach or lower_pocket


static func _legacy_air(cell: Vector3i) -> bool:
	var upper := cell.y in [6, 7] and cell.x >= 2 and cell.x <= 17 and cell.z >= 7 and cell.z <= 9
	var shaft_approach := cell.y in [2, 3] and cell.x >= 8 and cell.x <= 10 and cell.z >= 2 and cell.z <= 16
	var chamber := cell.y in [2, 3] and cell.x >= 8 and cell.x <= 14 and cell.z >= 9 and cell.z <= 14
	return upper or shaft_approach or chamber
