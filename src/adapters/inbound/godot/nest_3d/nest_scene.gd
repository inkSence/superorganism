extends SubViewportContainer

signal camera_moved
signal slice_changed(slice: int)
signal worker_tapped(id: int)

const FoundingView = preload("res://src/application/simulation/read_models/founding_observation.gd")
const Mesher = preload("res://src/adapters/inbound/godot/nest_3d/terrain_mesh.gd")
const Landscape = preload("res://src/adapters/inbound/godot/nest_3d/landscape_art.gd")
const Ants = preload("res://src/adapters/inbound/godot/nest_3d/ant_instances.gd")
const Annotations = preload("res://src/adapters/inbound/godot/nest_3d/ant_annotations.gd")
const Soil = preload("res://src/adapters/inbound/godot/nest_3d/soil.gdshader")
const Formicarium = preload("res://src/application/config/formicarium_settings.gd")
const PheromoneOverlay = preload("res://src/adapters/inbound/godot/nest_3d/pheromone_overlay.gd")
const TRAIL_COLOUR := PheromoneOverlay.COLOUR
const TICK_SECONDS := 0.05

var revision := -1
var _extent := Vector3i.ONE
var _cell_size := 1.0
var _surface_exit := Vector3i(-1, -1, -1)
var _slice := 3
var _fixed_section := -1
var _front_offset := 0.49
var _overview := true
var _zoom := 12.0
var _pan := Vector3.ZERO
var _blend := 1.0
var _tick := -1
var _last_draw_blend := -1.0
var _dragging := false
var _touches: Dictionary[int, Vector2] = {}
var _tap_start := Vector2.ZERO
var _tap_valid := false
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
var _surface_pile: MeshInstance3D
var _excavated_soil: Array[MeshInstance3D] = []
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
	for material: ShaderMaterial in [_faces, _cross_section]:
		material.set_shader_parameter("horizon_depths", Vector2(Formicarium.SOIL_HORIZON_DEPTHS[0], Formicarium.SOIL_HORIZON_DEPTHS[1]))
		material.set_shader_parameter("horizon_blend", Formicarium.SOIL_BLEND_WIDTH)
		material.set_shader_parameter("grain_scale", Formicarium.SOIL_GRAIN_SCALE)
		material.set_shader_parameter("contact_strength", Formicarium.CONTACT_STRENGTH)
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
	cancel_gestures()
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
	var section: int = update.get("section_depth", -1)
	var extent := _cell(update.size)
	var exit := _cell(update.surface_exit)
	var resized: bool = _extent != extent or _cell_size != update.cell_size
	var new_section := section != _fixed_section
	_fixed_section = section
	if resized or new_section or _surface_exit != exit:
		_extent = extent
		_cell_size = update.cell_size
		_surface_exit = exit
		var mouth_x := _world_point(Vector3(_surface_exit)).x + (_cell_size - 1.0) * 0.5
		_landscape.present_surface(_extent.x * _cell_size, _ground_y(), mouth_x if _surface_exit.x >= 0 else -1000.0, _cell_size)
		_ants.ground_y = _ground_y()
		_faces.set_shader_parameter("ground_height", _ground_y())
		_cross_section.set_shader_parameter("ground_height", _ground_y())
		_ants.support_distance = _cell_size * 0.5
		_front_offset = 0.49 if is_shallow() else 0.0
		if resized or new_section:
			overview()
	for sample: Dictionary in update.blocks:
		var key := _cell(sample.block)
		var block := sample.duplicate()
		block.block = key
		block.origin = _cell(sample.origin)
		block.extent = _cell(sample.extent)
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
		pose.position = _world_point(_vector(worker.position))
		pose.heading = _vector(worker.heading)
		pose.up = _vector(worker.up)
		if pose.has("soil_load"):
			pose["soil_face_point"] = _world_point(_vector(worker.soil_face))
			pose["soil_route_point"] = _world_point(_vector(worker.soil_route))
		poses.append(pose)
	var founding: FoundingView = view.get("founding")
	if founding == null:
		poses.append({
			"id": -1, "position": _world_point(_vector(view.nursery_cell)) + Vector3(0.47, 0, 0.15),
			"heading": Vector3.RIGHT, "up": Vector3.UP, "activity": "rest",
			"cargo": -1, "moving": false, "size": 1.55,
		})
	else:
		var queen := founding.queen
		var heading := Vector3(queen.heading_x, queen.heading_y, 0)
		var point := _world_point(_point(queen.position))
		for pose: Dictionary in poses:
			if pose.id == queen.food_donor and point.is_equal_approx(pose.position):
				point -= heading * 0.17
				pose.position += heading * 0.17
				break
		poses.append({
				"id": queen.id, "position": point, "heading": heading,
			"up": Vector3.RIGHT if queen.heading_y != 0 else Vector3.UP,
			"activity": queen.activity, "moving": queen.moving,
			"cargo": 3 if queen.carries_earth else -1, "size": 1.45,
			"action_progress": queen.progress,
			"travel": queen.position.x + 2 * queen.position.y + queen.progress,
		})
		for child: FoundingView.BroodPose in founding.brood:
			if child.stage == "callow":
				poses.append({
					"id": child.id, "position": _world_point(_point(child.position)) + Vector3(0.16, -0.05, 0.16), "heading": Vector3.RIGHT,
					"up": Vector3.UP, "activity": "rest", "moving": false, "cargo": -1,
					"size": child.size, "callow": true,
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
			"position": _world_point(_vector(source.cell)), "kind": source.kind, "stock": source.stock, "fullness": source.fullness,
		})
	_landscape.present_food(food, _cut_z(), _ground_y(), half_cell)
	var nursery := _world_point(_vector(view.nursery_cell))
	var depot := _world_point(_vector(view.depot))
	var founding: FoundingView = view.get("founding")
	if founding != null:
		_present_founding_brood(founding.brood, half_cell)
	else:
		for index: int in _brood.size():
			_brood[index].visible = nursery.z < _cut_z() and index < view.nursery.stages.size()
			_brood[index].position = nursery + Vector3((index % 3 - 1) * 0.21, 0.14 - half_cell, float(index) * 0.10)
			if index < view.nursery.stages.size():
				var material := _brood[index].material_override as StandardMaterial3D
				material.albedo_color = Color("#f6daba")
				_brood[index].scale = Vector3.ONE * (0.55 if view.nursery.stages[index] == "egg" else 1.0)
	_surface_pile.visible = founding != null and founding.surface_soil > 0
	if _surface_pile.visible:
		_surface_pile.position = _world_point(_point(founding.surface_pile)) + Vector3.DOWN * half_cell
		_surface_pile.scale = Vector3(1.3, 0.66, 1.1) * (0.34 + 0.20 * pow(founding.surface_soil, 1.0 / 3.0))
	_pile.position = depot + Vector3(0.36, 0.08 - half_cell, 0.23)
	_pile.scale = Vector3.ONE * (0.45 + view.loose * 0.32) * _cell_size
	_pile.visible = depot.z < _cut_z() and view.loose > 0
	_mark.position = _world_point(_vector(view.mark)) + Vector3(0, -half_cell - 0.02, -0.01)
	# The marker is attached to the exposed underside of the marked voxel.
	_mark.visible = view.mark[0] >= 0 and _mark.position.z <= _cut_z()
	_present_excavated_soil(view.earthworks, half_cell)


func _present_excavated_soil(earth: Dictionary, half_cell: float) -> void:
	var slot := 0
	for pile: Dictionary in earth.piles:
		var point := _world_point(_vector(pile.cell))
		if point.y < _ground_y() and point.z > _cut_z():
			continue
		slot = _show_soil(slot, point - Vector3.UP * half_cell, pile.amount, pile.kind, not pile.deposited)
	var visible_faces: Dictionary[Vector3i, Vector3] = {}
	for job: Dictionary in earth.jobs:
		if job.phase == "load":
			visible_faces[_cell(job.face)] = _vector(job.stand)
	for face: Dictionary in earth.faces:
		var cell := _cell(face.cell)
		if not visible_faces.has(cell):
			continue
		var point := _world_point(visible_faces[cell].lerp(Vector3(cell), 0.35))
		if point.z <= _cut_z():
			slot = _show_soil(slot, point - Vector3.UP * half_cell, face.amount, face.kind, true)
	for index: int in range(slot, _excavated_soil.size()):
		_excavated_soil[index].hide()


func _show_soil(slot: int, point: Vector3, amount: int, kind: int, portion: bool) -> int:
	var pieces := 1 if portion else mini(Formicarium.PILE_CLUMP_LIMIT + 1, 1 + int(amount / 3.0))
	for index: int in pieces:
		if slot == _excavated_soil.size():
			var node := MeshInstance3D.new()
			node.mesh = Ants._clod()
			node.material_override = _material(Color.WHITE, false)
			node.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
			_root.add_child(node)
			_excavated_soil.append(node)
		var soil := _excavated_soil[slot]
		var colour: Color = Ants.SOIL_COLOURS[kind]
		var material := soil.material_override as StandardMaterial3D
		material.albedo_color = colour.darkened(0.10 * index)
		var mass := float(amount) if index == 0 else float(amount) / pieces
		var size := (0.028 if portion else 0.031) + pow(mass, 1.0 / 3.0) * Formicarium.PILE_SIZE_PER_MASS
		if index > 0:
			size *= 0.48
		var angle := index * 2.4 + kind
		var spread := 0.0 if index == 0 else size * (1.2 + index * 0.52)
		soil.position = point + Vector3(cos(angle) * spread, size * 0.40, sin(angle) * spread)
		soil.rotation.y = angle
		soil.scale = Vector3(size * 1.18, size * 0.62, size)
		soil.show()
		slot += 1
	return slot


func _present_founding_brood(children: Array[FoundingView.BroodPose], half_cell: float) -> void:
	for index: int in _brood.size():
		var model := _brood[index]
		model.visible = index < children.size()
		if not model.visible:
			continue
		var child := children[index]
		if child.stage == "callow":
			model.hide()
			continue
		var point := _world_point(_point(child.position))
		if not child.carried:
			point += Vector3((child.id % 3 - 1) * 0.11, 0.07 - half_cell, (child.id % 4) * 0.065)
		model.visible = point.z <= _cut_z()
		model.position = point
		var material := model.material_override as StandardMaterial3D
		match child.stage:
			"egg":
				model.scale = Vector3(0.51, 0.56, 0.48)
				material.albedo_color = Color("#f7e7c7")
			"larva":
				model.scale = Vector3(0.68, 0.67, 0.90) * child.size
				material.albedo_color = Color("#f2d299")
			"pupa":
				model.scale = Vector3(0.88, 0.74, 1.25)
				material.albedo_color = Color("#cda47e")


static func _point(value: FoundingView.Point) -> Vector3:
	return Vector3(value.x, value.y, value.z)


static func _vector(coordinates: Array) -> Vector3:
	return Vector3(coordinates[0], coordinates[1], coordinates[2])


static func _cell(coordinates: Array) -> Vector3i:
	return Vector3i(coordinates[0], coordinates[1], coordinates[2])


func track_queen(point: FoundingView.Point, height: float) -> void:
	_overview = false
	var focus := _world_point(_point(point))
	_pan = Vector3(focus.x, focus.y + 0.45, 0.0) - _center()
	_zoom = height
	_update_camera()


func present_trails(samples: Array) -> void:
	_trails.clear()
	for sample: Array in samples:
		_trails[_cell(sample)] = sample[3]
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


func focus_earthwork(cell: Array, height: float) -> void:
	if _slice != cell[2]:
		set_slice(cell[2])
	focus_at(cell, height, 0.05)


func focus_at(cell: Array, height: float, vertical_offset: float = 0.0) -> void:
	_overview = false
	var point := _world_point(_vector(cell))
	_pan = Vector3(point.x, point.y + vertical_offset, 0.0) - _center()
	_zoom = height
	if not is_shallow():
		set_slice(mini(cell[2] + 1, _extent.z - 1))
	_update_camera()


func overview() -> void:
	_pan = Vector3.ZERO
	_overview = true
	var default_slice := _extent.z - roundi(1.0 / _cell_size) - 1 if is_shallow() else 13
	if _fixed_section >= 0:
		default_slice = _fixed_section
	set_slice(default_slice)
	_update_camera()


func cancel_gestures() -> void:
	_touches.clear()
	_dragging = false
	_tap_valid = false


func highlight_worker(id: int) -> void:
	_ants.selected_id = id
	_last_draw_blend = -1.0


func _pick_worker(screen: Vector2) -> void:
	worker_tapped.emit(_ants.pick(screen, _camera, _blocks.values(), _cell_size))


func _gui_input(event: InputEvent) -> void:
	if event is InputEventMouseButton:
		if event.button_index in [MOUSE_BUTTON_LEFT, MOUSE_BUTTON_RIGHT, MOUSE_BUTTON_MIDDLE]:
			_dragging = event.pressed
			if event.button_index == MOUSE_BUTTON_LEFT and _touches.is_empty():
				if event.pressed:
					_tap_start = event.position
					_tap_valid = true
				else:
					if _tap_valid and event.position.distance_to(_tap_start) <= Formicarium.TAP_SLOP_PIXELS:
						_pick_worker(event.position)
					_tap_valid = false
		elif event.pressed and event.button_index in [MOUSE_BUTTON_WHEEL_UP, MOUSE_BUTTON_WHEEL_DOWN]:
			_zoom_by(0.86 if event.button_index == MOUSE_BUTTON_WHEEL_UP else 1.16)
		else:
			return
	elif event is InputEventMouseMotion and _dragging and _touches.is_empty():
		if _tap_valid and event.position.distance_to(_tap_start) <= Formicarium.TAP_SLOP_PIXELS:
			return
		_tap_valid = false
		_pan_by(event.relative)
	elif event is InputEventScreenTouch:
		if event.pressed:
			_tap_valid = _touches.is_empty()
			_tap_start = event.position
			_touches[event.index] = event.position
		else:
			if _tap_valid and _touches.size() == 1 and event.position.distance_to(_tap_start) <= Formicarium.TAP_SLOP_PIXELS:
				_pick_worker(event.position)
			_tap_valid = false
			_touches.erase(event.index)
	elif event is InputEventScreenDrag and _touches.has(event.index):
		var old_position := _touches[event.index]
		_touches[event.index] = event.position
		if _touches.size() == 1:
			if _tap_valid and event.position.distance_to(_tap_start) <= Formicarium.TAP_SLOP_PIXELS:
				return
			_tap_valid = false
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
	camera_moved.emit()
	var scale_factor := _zoom / size.y
	_overview = false
	_pan += Vector3(-screen_delta.x, screen_delta.y, 0.0) * scale_factor
	var limits := _center()
	_pan = _pan.clamp(-limits, limits)
	_update_camera()


func _zoom_by(factor: float) -> void:
	camera_moved.emit()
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
	for index: int in 8:
		_brood.append(_prop(Vector3(0.065, 0.060, 0.109), Color("#f6daba")))
	_surface_pile = _prop(Vector3(0.27, 0.12, 0.20), Color("#6d492e"))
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
	environment.ambient_light_energy = Formicarium.AMBIENT_ENERGY
	var world := WorldEnvironment.new()
	world.environment = environment
	_root.add_child(world)
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-47, -28, 0)
	sun.light_color = Color("#ffeed8")
	sun.light_energy = Formicarium.KEY_LIGHT_ENERGY
	_root.add_child(sun)
