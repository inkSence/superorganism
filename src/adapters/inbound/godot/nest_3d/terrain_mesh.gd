extends RefCounted

const SUBDIVISIONS := 2
const Formicarium := preload("res://src/application/config/formicarium_settings.gd")
const FACES: Array[Vector3i] = [
	Vector3i.RIGHT, Vector3i.LEFT, Vector3i.UP, Vector3i.DOWN, Vector3i.BACK, Vector3i.FORWARD,
]


func build(block: Dictionary, slice: int = -1, front_offset: float = 0.0, cell_size: float = 1.0) -> ArrayMesh:
	var origin: Vector3i = block.origin
	var extent: Vector3i = block.extent
	var samples := extent + Vector3i.ONE * 2
	var filled: PackedByteArray = block.earth
	var erosion: PackedByteArray = block.erosion
	var vertices := PackedVector3Array()
	var normals := PackedVector3Array()
	var colours := PackedColorArray()
	var indices := PackedInt32Array()
	var displacements: Dictionary[Vector3, Vector3] = {}
	var slice_enabled := slice >= 0
	var z_start := slice - origin.z if slice_enabled else 0
	var z_end := z_start + 1 if slice_enabled else extent.z
	if z_start < 0 or z_end > extent.z:
		return ArrayMesh.new()
	for z: int in range(z_start, z_end):
		for y: int in extent.y:
			for x: int in extent.x:
				var cell := Vector3i(x, y, z)
				if not _solid(cell, samples, filled):
					continue
				for side: Vector3i in FACES:
					if slice_enabled:
						if side != Vector3i.BACK:
							continue
					elif _solid(cell + side, samples, filled):
						continue
					var normal := Vector3(side)
					var sample := cell + Vector3i.ONE
					var removed := erosion[sample.x + samples.x * (sample.y + samples.y * sample.z)]
					var recess := float(removed) / 255.0
					var center := Vector3(origin + cell) + (Vector3.BACK * front_offset if slice_enabled else normal * 0.5)
					var u := Vector3.UP.cross(normal) if not is_equal_approx(absf(normal.y), 1.0) else Vector3.RIGHT
					var v := normal.cross(u)
					var first := vertices.size()
					# Back walls of actual openings get contact shadows near the cutout edges.
					var gallery := not slice_enabled and side == Vector3i.BACK
					for row: int in SUBDIVISIONS + 1:
						for column: int in SUBDIVISIONS + 1:
							var point := center + u * (float(column) / SUBDIVISIONS - 0.5) + v * (float(row) / SUBDIVISIONS - 0.5)
							if not displacements.has(point):
								displacements[point] = _displacement(point, origin, samples, filled)
							var offset: Vector3 = displacements[point]
							if slice_enabled and row != 1 and column != 1:
								offset += _section_corner(point, z, origin, samples, filled)
							var displaced := point + (Vector3(offset.x, offset.y, 0) if slice_enabled else offset)
							var center_weight := float(column == 1 and row == 1)
							if not slice_enabled:
								displaced -= normal * (Formicarium.SOIL_EXCAVATION_RECESS * recess * center_weight)
							vertices.append((displaced + Vector3.ONE * 0.5) * cell_size - Vector3.ONE * 0.5)
							normals.append(normal if slice_enabled else (normal - offset * 3.0).normalized())
							var contact := _gallery_contact(point, cell.z + 1, origin, samples, filled) if gallery else 0.0
							colours.append(Color(float(gallery), contact, recess * center_weight, 1.0))
					var width := SUBDIVISIONS + 1
					for row: int in SUBDIVISIONS:
						for column: int in SUBDIVISIONS:
							var a := first + column + row * width
							# Godot uses clockwise front faces.
							indices.append(a)
							indices.append(a + width)
							indices.append(a + 1)
							indices.append(a + 1)
							indices.append(a + width)
							indices.append(a + width + 1)
	var mesh := ArrayMesh.new()
	if not indices.is_empty():
		var arrays := []
		arrays.resize(Mesh.ARRAY_MAX)
		arrays[Mesh.ARRAY_VERTEX] = vertices
		arrays[Mesh.ARRAY_NORMAL] = normals
		arrays[Mesh.ARRAY_INDEX] = indices
		arrays[Mesh.ARRAY_COLOR] = colours
		mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, arrays)
	return mesh


func _displacement(point: Vector3, origin: Vector3i, size: Vector3i, filled: PackedByteArray) -> Vector3:
	var direction := Vector3.ZERO
	for dz: int in [-1, 1]:
		for dy: int in [-1, 1]:
			for dx: int in [-1, 1]:
				var sign_vector := Vector3(dx, dy, dz)
				var sample := Vector3i((point + sign_vector * 0.1 + Vector3.ONE * 0.5).floor()) - origin
				if _solid(sample, size, filled):
					direction += sign_vector
	# Generate the same vertices on both sides of a block boundary. Keep the
	# envelope inside the visual clearance budget and away from tunnel centres.
	var variation := sin(point.dot(Vector3(2.1, 3.8, 1.7))) * cos(point.dot(Vector3(4.9, 2.7, -2.4)))
	var relief := Formicarium.SOIL_RELIEF_LIMIT * (0.70 + 0.28 * variation)
	return direction.normalized() * relief


func _section_corner(point: Vector3, z: int, origin: Vector3i, size: Vector3i, filled: PackedByteArray) -> Vector3:
	var solid := 0
	var open_side := Vector3.ZERO
	for dy: int in [-1, 1]:
		for dx: int in [-1, 1]:
			var x := floori(point.x - origin.x + dx * 0.09 + 0.5)
			var y := floori(point.y - origin.y + dy * 0.09 + 0.5)
			if _solid(Vector3i(x, y, z), size, filled):
				solid += 1
			else:
				open_side += Vector3(dx, dy, 0)
	# Round exposed corners while keeping the center of the passage clear.
	return open_side.normalized() * 0.17 if solid in [1, 3] else Vector3.ZERO


func _gallery_contact(point: Vector3, level: int, origin: Vector3i, size: Vector3i, filled: PackedByteArray) -> float:
	var blocked := 0.0
	for y: float in [-0.12, 0.12]:
		for x: float in [-0.12, 0.12]:
			var corner := Vector3i(floori(point.x - origin.x + x + 0.5), floori(point.y - origin.y + y + 0.5), level)
			blocked += float(_solid(corner, size, filled))
	return blocked * 0.25


func _solid(point: Vector3i, size: Vector3i, filled: PackedByteArray) -> bool:
	var sample := point + Vector3i.ONE
	return filled[sample.x + size.x * (sample.y + size.y * sample.z)] != 0
