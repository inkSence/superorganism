extends RefCounted

# The public coordinates are triples in X, Y, Z order. Domain vectors stay on the input side.
static func cell(value: Vector3i) -> Array[int]:
	return [value.x, value.y, value.z]


static func geometry(update: Dictionary) -> Dictionary:
	update.size = cell(update.size)
	update.surface_exit = cell(update.surface_exit)
	for block: Dictionary in update.blocks:
		block.block = cell(block.block)
		block.origin = cell(block.origin)
		block.extent = cell(block.extent)
	return update


static func trails(values: Dictionary[Vector3i, float]) -> Array[Array]:
	var samples: Array[Array] = []
	for position: Vector3i in values:
		samples.append([position.x, position.y, position.z, values[position]])
	return samples
