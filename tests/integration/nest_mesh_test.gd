extends SceneTree

const Terrain = preload("res://src/domain/nest/volume_terrain.gd")
const Mesher = preload("res://src/adapters/inbound/godot/nest_3d/terrain_mesh.gd")

var _failed := 0


func _initialize() -> void:
	_check_mesh()
	if _failed == 0:
		print("Godot terrain mesh tests passed.")
	quit(0 if _failed == 0 else 1)


func _check_mesh() -> void:
	var terrain := Terrain.new(Terrain.SURFACE_LAYOUT)
	var mesher := Mesher.new()
	var lower := Vector3i(8, 3, 3)
	var opening := lower + Vector3i.UP
	var first := mesher.build(terrain.read_block(Vector3i(0, 1, 0)))
	var second := mesher.build(terrain.read_block(Vector3i(1, 1, 0)))
	var first_joint := _edge_vertices(first, 5.5)
	var second_joint := _edge_vertices(second, 5.5)
	_expect(not first_joint.is_empty() and first_joint == second_joint, "Neighboring chunks generate identical seam vertices")
	_expect(Mesher.SUBDIVISIONS > 1, "The surface subdivides each domain face")
	var cap := mesher.build(terrain.read_block(Vector3i(1, 0, 0)), 3, 0.49)
	var cap_before := _triangle_count(cap)
	var wall_before := mesher.build(terrain.read_block(Vector3i(1, 0, 0)))
	for vertex: Vector3 in cap.surface_get_arrays(0)[Mesh.ARRAY_VERTEX]:
		if not is_equal_approx(vertex.z, 3.49):
			_expect(false, "Cut vertices stay in front of the workers and behind the removed front wall")
			break
	terrain.note_erosion(opening, 3)
	var worn := mesher.build(terrain.read_block(Vector3i(1, 0, 0)))
	_expect(_triangle_count(worn) == _triangle_count(wall_before) and terrain.is_earth(opening),
		"Partial erosion keeps the solid face and the original topology")
	_expect(worn.surface_get_arrays(0)[Mesh.ARRAY_VERTEX] != wall_before.surface_get_arrays(0)[Mesh.ARRAY_VERTEX],
		"Partial erosion recesses the visible face")
	_expect(terrain.excavate(lower, opening), "The fixture can cut the first voxel")
	_expect(terrain.excavate(opening, opening + Vector3i.UP), "The fixture can cut the next voxel")
	var cap_after := _triangle_count(mesher.build(terrain.read_block(Vector3i(1, 0, 0)), 3, 0.49))
	_expect(cap_before - cap_after == 2 * Mesher.SUBDIVISIONS * Mesher.SUBDIVISIONS * 2, "The rendered cut removes exactly the excavated faces")


func _edge_vertices(mesh: ArrayMesh, boundary: float) -> Dictionary:
	var edge := {}
	for vertex: Vector3 in mesh.surface_get_arrays(0)[Mesh.ARRAY_VERTEX]:
		if is_equal_approx(vertex.x, boundary):
			edge[vertex] = true
	return edge


func _triangle_count(mesh: ArrayMesh) -> int:
	return int(mesh.surface_get_array_index_len(0) / 3.0)


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_failed += 1
		push_error(message)
