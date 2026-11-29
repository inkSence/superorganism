extends MeshInstance3D

const TrailShader = preload("res://src/adapters/inbound/godot/nest_3d/pheromone_overlay.gdshader")
const COLOUR := Color("#79f1d3")
const THRESHOLD := 0.025
const FULL_INTENSITY := 0.32
const SECTION_AXES: Array[Vector3i] = [Vector3i.RIGHT, Vector3i.UP, Vector3i.LEFT, Vector3i.DOWN]


func _ready() -> void:
	var material := ShaderMaterial.new()
	material.shader = TrailShader
	material.set_shader_parameter("trail_colour", COLOUR)
	material_override = material
	cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF


func highlight(enabled: bool) -> void:
	var material := material_override as ShaderMaterial
	material.set_shader_parameter("opacity", 0.88 if enabled else 0.57)


func present(values: Dictionary, cut_z: float, ground_y: float, cell_size: float = 1.0) -> void:
	if not visible:
		return
	var shown: Dictionary[Vector3i, float] = {}
	for cell: Vector3i in values:
		var strength: float = values[cell]
		if strength > THRESHOLD and (cell.z <= cut_z or cell.y > ground_y):
			shown[cell] = sqrt(inverse_lerp(THRESHOLD, FULL_INTENSITY, minf(strength, FULL_INTENSITY)))
	if shown.is_empty():
		mesh = null
		return

	var half_cell := cell_size * 0.5
	var surface := SurfaceTool.new()
	surface.begin(Mesh.PRIMITIVE_TRIANGLES)
	for cell: Vector3i in shown:
		var intensity := shown[cell]
		var center := (Vector3(cell) + Vector3.ONE * 0.5) * cell_size - Vector3.ONE * 0.5
		for index: int in SECTION_AXES.size():
			var side := SECTION_AXES[index]
			var next := SECTION_AXES[(index + 1) % SECTION_AXES.size()]
			var edge := minf(intensity, shown.get(cell + side, 0.0))
			var next_edge := minf(intensity, shown.get(cell + next, 0.0))
			# Both tiles use the same boundary intensity. Scent fades toward
			# empty neighbors, with no overlay geometry crossing into rock.
			var corner := minf(minf(edge, next_edge), shown.get(cell + side + next, 0.0))
			_add_vertex(surface, center, intensity)
			_add_vertex(surface, center + Vector3(side) * half_cell, edge)
			_add_vertex(surface, center + Vector3(side + next) * half_cell, corner)
			_add_vertex(surface, center, intensity)
			_add_vertex(surface, center + Vector3(side + next) * half_cell, corner)
			_add_vertex(surface, center + Vector3(next) * half_cell, next_edge)
	mesh = surface.commit()


static func _add_vertex(surface: SurfaceTool, point: Vector3, intensity: float) -> void:
	surface.set_color(Color(1, 1, 1, intensity))
	surface.add_vertex(point)
