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
	print("Fine terrain tests passed")
	quit()
