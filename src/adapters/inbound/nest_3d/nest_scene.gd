extends SubViewportContainer

signal slice_changed(slice: int)

const Mesher = preload("res://src/adapters/inbound/nest_3d/terrain_mesh.gd")
const Landscape = preload("res://src/adapters/inbound/nest_3d/landscape_art.gd")
const Ants = preload("res://src/adapters/inbound/nest_3d/ant_instances.gd")
const Annotations = preload("res://src/adapters/inbound/nest_3d/ant_annotations.gd")
const Soil = preload("res://src/adapters/inbound/nest_3d/soil.gdshader")
const PheromoneOverlay = preload("res://src/adapters/inbound/nest_3d/pheromone_overlay.gd")
const TRAIL_COLOUR := PheromoneOverlay.COLOUR
const TICK_SECONDS := 0.05

var revision := -1
var _extent := Vector3i.ONE
var _cell_size := 1.0
var _surface_exit := Vector3i(-1, -1, -1)
var _slice := 3
var _front_offset := 0.49
var _overview := true
var _zoom := 12.0
var _pan := Vector3.ZERO
var _blend := 1.0
var _tick := -1
var _last_draw_blend := -1.0
var _dragging := false
var _touches: Dictionary[int, Vector2] = {}
var _root: Node3D
var _terrain: Node3D
var _camera: Camera3D
var _ants: Ants
var _annotations: Annotations
var _faces := ShaderMaterial.new()
var _cross_section := ShaderMaterial.new()
var _builder := Mesher.new()
var _blocks: Dictionary[Vector3i, Dictionary] = {}
var _surfaces: Dictionary[Vector3i, MeshInstance3D] = {}
var _caps: Dictionary[Vector3i, MeshInstance3D] = {}
var _landscape: Landscape
var _brood: Array[MeshInstance3D] = []
var _pile: MeshInstance3D
var _mark: MeshInstance3D
var _trail: PheromoneOverlay
var _trails := {}
var _last_view := {}


func _ready() -> void:
	stretch = true
	clip_contents = true
	mouse_filter = Control.MOUSE_FILTER_STOP
	var viewport := SubViewport.new()
	viewport.gui_disable_input = true
	viewport.own_world_3d = true
	viewport.render_target_update_mode = SubViewport.UPDATE_WHEN_VISIBLE
	add_child(viewport)
	_annotations = Annotations.new()
	add_child(_annotations)
	_root = Node3D.new()
	viewport.add_child(_root)
	_terrain = Node3D.new()
	_root.add_child(_terrain)
	_faces.shader = Soil
	_cross_section.shader = Soil
	_cross_section.set_shader_parameter("cut_face", true)
	_camera = Camera3D.new()
	_camera.projection = Camera3D.PROJECTION_ORTHOGONAL
	_root.add_child(_camera)
	_camera.make_current()
	_make_environment()
	_ants = Ants.new()
	_root.add_child(_ants)
	_landscape = Landscape.new()
	_root.add_child(_landscape)
	_trail = PheromoneOverlay.new()
	_root.add_child(_trail)
	_make_props()
	resized.connect(_update_camera)


func reset() -> void:
	revision = -1
	_tick = -1
	_last_draw_blend = -1.0
	for node: MeshInstance3D in _surfaces.values() + _caps.values():
		node.hide()
		node.queue_free()
	_surfaces.clear()
	_caps.clear()
	_blocks.clear()


func present_geometry(update: Dictionary) -> void:
	revision = update.revision
	if _extent != update.size or _surface_exit != update.surface_exit or _cell_size != update.cell_size:
		_extent = update.size
		_cell_size = update.cell_size
		_surface_exit = update.surface_exit
		var mouth_x := _world_point(Vector3(_surface_exit)).x + (_cell_size - 1.0) * 0.5
		_landscape.present_surface(_extent.x * _cell_size, _ground_y(), mouth_x if _surface_exit.x >= 0 else -1000.0)
		_ants.ground_y = _ground_y()
		_ants.support_distance = _cell_size * 0.5
		_front_offset = 0.49 if is_shallow() else 0.0
		overview()
	for block: Dictionary in update.blocks:
		var key: Vector3i = block.block
		_blocks[key] = block
		var instance: MeshInstance3D = _surfaces.get(key)
		if instance == null:
			instance = _surface_node(_faces)
			_surfaces[key] = instance
		instance.mesh = _builder.build(block, -1, 0.0, _cell_size)
		_update_cap(key)
	_update_camera()


func present(view: Dictionary) -> void:
	var restored: bool = _tick < 0 or view.tick < _tick
	_tick = view.tick
	var poses: Array[Dictionary] = []
	for worker: Dictionary in view.workers:
		var pose := worker.duplicate()
		pose.position = _world_point(pose.position)
		poses.append(pose)
	poses.append({
		"id": -1, "position": _world_point(Vector3(view.nursery_cell)) + Vector3(0.47, 0, 0.15),
		"heading": Vector3.RIGHT, "up": Vector3.UP, "activity": "rest",
		"cargo": -1, "moving": false, "size": 1.55,
	})
	_ants.present(poses, restored)
	_blend = 1.0 if restored else 0.0
	_last_draw_blend = -1.0
	_last_view = view
	_update_props()


func _update_props() -> void:
	if _last_view.is_empty():
		return
	var view := _last_view
	var half_cell := _cell_size * 0.5
	var food: Array[Dictionary] = []
	for source: Dictionary in view.food:
		food.append({
			"position": _world_point(Vector3(source.cell)), "stock": source.stock, "fullness": source.fullness,
		})
	_landscape.present_food(food, _cut_z(), _ground_y(), half_cell)
	var nursery := _world_point(Vector3(view.nursery_cell))
	var depot := _world_point(Vector3(view.depot))
	for index: int in _brood.size():
		_brood[index].visible = nursery.z < _cut_z() and index < view.nursery.stages.size()
		_brood[index].position = nursery + Vector3((index % 3 - 1) * 0.21, 0.14 - half_cell, float(index) * 0.10)
		if index < view.nursery.stages.size():
			_brood[index].scale = Vector3.ONE * (0.55 if view.nursery.stages[index] == "egg" else 1.0)
	_pile.position = depot + Vector3(0.36, 0.08 - half_cell, 0.23)
	_pile.scale = Vector3.ONE * (0.45 + view.loose * 0.32) * _cell_size
	_pile.visible = depot.z < _cut_z() and view.loose > 0
	_mark.position = _world_point(Vector3(view.mark)) + Vector3(0, -half_cell - 0.02, -0.01)
	# The marker is attached to the exposed underside of the marked voxel.
	_mark.visible = view.mark.x >= 0 and _mark.position.z <= _cut_z()


func present_trails(values: Dictionary) -> void:
	_trails = values
	_draw_trail()


func animate(delta: float, running: bool) -> void:
	_blend = minf(1.0, _blend + delta / TICK_SECONDS) if running else 1.0
	if _last_draw_blend != _blend:
		var annotations: Annotations = null
		if _annotations.enabled():
			_annotations.clear()
			annotations = _annotations
		_ants.draw(_blend, running, _camera, size.y * 0.60 / _zoom, annotations)
		_last_draw_blend = _blend


func is_shallow() -> bool:
	return _extent.z * _cell_size <= 5.0


func _ground_y() -> float:
	return _extent.y * _cell_size - 0.5


func _cut_z() -> float:
	return _world_point(Vector3(0, 0, _slice + _front_offset)).z


func _world_point(point: Vector3) -> Vector3:
	return (point + Vector3.ONE * 0.5) * _cell_size - Vector3.ONE * 0.5


func set_slice(value: int) -> void:
	_slice = clampi(value, 0, _extent.z - 1)
	_faces.set_shader_parameter("cut_z", _cut_z() + 0.002)
	_cross_section.set_shader_parameter("cut_z", _cut_z() + 0.002)
	_ants.cut_z = _cut_z()
	_last_draw_blend = -1.0
	for key: Vector3i in _blocks:
		_update_cap(key)
	_update_props()
	_draw_trail()
	slice_changed.emit(_slice)


func focus_at(cell: Vector3i, height: float, vertical_offset: float = 0.0) -> void:
	_overview = false
	var point := _world_point(Vector3(cell))
	_pan = Vector3(point.x, point.y + vertical_offset, 0.0) - _center()
	_zoom = height
	if not is_shallow():
		set_slice(mini(cell.z + 1, _extent.z - 1))
	_update_camera()


func overview() -> void:
	_pan = Vector3.ZERO
	_overview = true
	var default_slice := _extent.z - roundi(1.0 / _cell_size) - 1 if is_shallow() else 13
	set_slice(default_slice)
	_update_camera()


func cancel_gestures() -> void:
	_touches.clear()
	_dragging = false


func _gui_input(event: InputEvent) -> void:
	if event is InputEventMouseButton:
		if event.button_index in [MOUSE_BUTTON_LEFT, MOUSE_BUTTON_RIGHT, MOUSE_BUTTON_MIDDLE]:
			_dragging = event.pressed
		elif event.pressed and event.button_index in [MOUSE_BUTTON_WHEEL_UP, MOUSE_BUTTON_WHEEL_DOWN]:
			_zoom_by(0.86 if event.button_index == MOUSE_BUTTON_WHEEL_UP else 1.16)
		else:
			return
	elif event is InputEventMouseMotion and _dragging and _touches.is_empty():
		_pan_by(event.relative)
	elif event is InputEventScreenTouch:
		if event.pressed:
			_touches[event.index] = event.position
		else:
			_touches.erase(event.index)
	elif event is InputEventScreenDrag and _touches.has(event.index):
		var old_position := _touches[event.index]
		_touches[event.index] = event.position
		if _touches.size() == 1:
			_pan_by(event.relative)
		elif _touches.size() == 2:
			for other: int in _touches:
				if other == event.index:
					continue
				var before := old_position.distance_to(_touches[other])
				var after: float = event.position.distance_to(_touches[other])
				if minf(before, after) > 8.0:
					_zoom_by(before / after)
				_pan_by(event.relative * 0.5)
	else:
		return
	accept_event()


func _pan_by(screen_delta: Vector2) -> void:
	if size.y == 0.0:
		return
	var scale_factor := _zoom / size.y
	_overview = false
	_pan += Vector3(-screen_delta.x, screen_delta.y, 0.0) * scale_factor
	var limits := _center()
	_pan = _pan.clamp(-limits, limits)
	_update_camera()


func _zoom_by(factor: float) -> void:
	_overview = false
	_zoom = clampf(_zoom * factor, 2.2, 25.0)
	_update_camera()


func _center() -> Vector3:
	return Vector3((_extent.x * _cell_size - 1.0) * 0.5, (_extent.y * _cell_size - 1.0) * 0.5 + 0.8, 0.0)


func _update_camera() -> void:
	if _overview:
		var aspect := size.x / maxf(1.0, size.y)
		_zoom = maxf(_extent.y * _cell_size + 2.3, 17.1 / maxf(0.5, aspect))
	_camera.position = _center() + _pan + Vector3.BACK * 35.0
	_camera.size = _zoom
	_last_draw_blend = -1.0


func _surface_node(material: Material) -> MeshInstance3D:
	var instance := MeshInstance3D.new()
	instance.material_override = material
	instance.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	_terrain.add_child(instance)
	return instance


func _update_cap(key: Vector3i) -> void:
	var block := _blocks[key]
	var cap: MeshInstance3D = _caps.get(key)
	if _slice < block.origin.z or _slice >= block.origin.z + block.extent.z:
		if cap != null:
			cap.hide()
		return
	if cap == null:
		cap = _surface_node(_cross_section)
		_caps[key] = cap
	cap.mesh = _builder.build(block, _slice, _front_offset, _cell_size)
	cap.show()


func _draw_trail() -> void:
	var cut_cell := _slice + _front_offset
	_trail.present(_trails, cut_cell, _extent.y - 0.5, _cell_size)


func show_trails(visible_trails: bool) -> void:
	_trail.visible = visible_trails


func set_analysis(mode: Annotations.Mode) -> void:
	_annotations.mode = mode
	_trail.highlight(mode == Annotations.Mode.PHEROMONES)
	_annotations.clear()
	_last_draw_blend = -1.0


func show_food_badges(enabled: bool) -> void:
	_annotations.food_badges = enabled
	_annotations.clear()
	_last_draw_blend = -1.0


func _make_props() -> void:
	for index: int in 5:
		_brood.append(_prop(Vector3(0.065, 0.060, 0.109), Color("#f6daba")))
	_pile = _prop(Vector3(0.24, 0.11, 0.21), Color("#966647"))
	_mark = _prop(Vector3(0.075, 0.035, 0.15), Color("#f9bc69"), true)


func _prop(radii: Vector3, colour: Color, bright: bool = false) -> MeshInstance3D:
	var instance := MeshInstance3D.new()
	var shape := _sphere()
	shape.radius = 1.0
	shape.height = 2.0
	var arrays := shape.get_mesh_arrays()
	var points: PackedVector3Array = arrays[Mesh.ARRAY_VERTEX]
	for index: int in points.size():
		points[index] *= radii
	arrays[Mesh.ARRAY_VERTEX] = points
	var mesh := ArrayMesh.new()
	mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, arrays)
	instance.mesh = mesh
	instance.material_override = _material(colour, bright)
	instance.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	_root.add_child(instance)
	return instance


func _sphere() -> SphereMesh:
	var shape := SphereMesh.new()
	shape.radial_segments = 10
	shape.rings = 6
	shape.radius = 1.0
	shape.height = 2.0
	return shape


func _material(colour: Color, bright: bool) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = colour
	if bright:
		material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	return material


func _make_environment() -> void:
	var environment := Environment.new()
	environment.background_mode = Environment.BG_COLOR
	environment.background_color = Color("#302116")
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color("#e7d7bc")
	environment.ambient_light_energy = 0.75
	var world := WorldEnvironment.new()
	world.environment = environment
	_root.add_child(world)
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-47, -28, 0)
	sun.light_color = Color("#ffeed8")
	sun.light_energy = 0.9
	_root.add_child(sun)
