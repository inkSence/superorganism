extends SceneTree

const Terrain = preload("res://src/domain/colony/terrain.gd")


func _initialize() -> void:
	var legacy := Terrain.new()
	assert(legacy.size == Terrain.SIZE and legacy.surface_y == Terrain.SURFACE_Y)
	assert(legacy.nest == Terrain.NEST and not legacy.fine)
	assert(legacy.contains(Terrain.NEST) and not legacy.contains(Terrain.NEST + Vector2i.DOWN))
	var terrain := Terrain.new(true)
	assert(terrain.fine and terrain.size == Vector2i(96, 48))
	assert(terrain.surface_y == 12 and terrain.nest == Vector2i(48, 32))
	for x in range(terrain.size.x):
		assert(terrain.contains(Vector2i(x, terrain.surface_y)))
	for x in range(40, 57):
		for y in range(33, 39):
			assert(not terrain.contains(Vector2i(x, y)))
	for x in range(47, 50):
		assert(terrain.contains(Vector2i(x, 32)))
	var seen := {terrain.nest: true}
	var pending: Array[Vector2i] = [terrain.nest]
	while not pending.is_empty():
		var cell: Vector2i = pending.pop_back()
		for direction: Vector2i in terrain.neighbors_from(cell):
			var next := cell + direction
			if not seen.has(next):
				seen[next] = true
				pending.append(next)
	assert(seen.has(Vector2i(0, terrain.surface_y)))
	assert(seen.has(Vector2i(48, 13)) and seen.has(Vector2i(64, 13)))
	assert(terrain.contains(Vector2i(58, 20)) and not terrain.contains(Vector2i(52, 20)))
	for y in range(terrain.size.y):
		for x in range(terrain.size.x):
			var cell := Vector2i(x, y)
			assert(terrain.contains(cell) == seen.has(cell))
	assert(terrain.index_of(Vector2i(1, 1)) == 97)
	assert(not terrain.contains(Vector2i(96, 12)))
	assert(terrain.open(Vector2i(48, 33)))
	assert(not terrain.originally_contains(Vector2i(48, 33)))
	var micro := Terrain.new(false, true)
	assert(micro.micro and micro.fine and micro.resolution == 4)
	assert(micro.size == Vector2i(384, 192) and micro.surface_y == 49)
	assert(micro.nest == Vector2i(193, 129) and micro.trail_size() == Vector2i(96, 48))
	assert(micro.trail_index_of(Vector2i(195, 130)) == terrain.index_of(Vector2i(48, 32)))
	assert(micro.contains(Vector2i(193, 130)))
	assert(not micro.contains(Vector2i(193, 132)))
	assert(micro.contains(Vector2i(184, 81)))
	# A three-by-three body can traverse both passages and the chamber.
	var clear_seen := {micro.nest: true}
	var clear_pending: Array[Vector2i] = [micro.nest]
	while not clear_pending.is_empty():
		var current: Vector2i = clear_pending.pop_back()
		for direction: Vector2i in Terrain.DIRECTIONS:
			var candidate := current + direction
			if clear_seen.has(candidate):
				continue
			var clear := true
			for dy in range(-1, 2):
				for dx in range(-1, 2):
					if not micro.contains(candidate + Vector2i(dx, dy)):
						clear = false
			if clear:
				clear_seen[candidate] = true
				clear_pending.append(candidate)
	assert(clear_seen.has(Vector2i(193, 49)))
	assert(clear_seen.has(Vector2i(257, 49)))
	var corner := Vector2i(10, 150)
	for y in range(-1, 3):
		for x in range(-1, 3):
			if Vector2i(x, y) != Vector2i(2, 2):
				assert(micro.open(corner + Vector2i(x, y)))
	assert(not micro.neighbors_from(corner).has(Vector2i.ONE))
	assert(micro.open(corner + Vector2i(2, 2)))
	assert(micro.neighbors_from(corner).has(Vector2i.ONE))
	# Both endpoints have space, but the worker's footprint clips the corner.
	var wall := Vector2i(30, 150)
	for y in range(-4, 5):
		for x in range(-4, 5):
			if x != 0 or y != 0:
				assert(micro.open(wall + Vector2i(x, y)))
	var from := Vector2(wall) + Vector2(-2.0, 0.0)
	var to := Vector2(wall) + Vector2(0.0, -2.0)
	assert(micro.segment_is_clear(from, from) and micro.segment_is_clear(to, to))
	assert(micro.segment_is_clear(from, to, 0.0))
	assert(not micro.segment_is_clear(from, to))
	print("Fine terrain tests passed")
	quit()
