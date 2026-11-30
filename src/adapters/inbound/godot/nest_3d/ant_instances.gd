extends Node3D

const BODY_COLOURS := [Color("#291813"), Color("#40241a"), Color("#35201b")]
const SOIL_COLOURS := [Color("#875839"), Color("#a46140"), Color("#aa8a66")]
const SOIL_ACTIONS := ["inspect", "brace", "cut", "load", "unload"]
const CALLOW_COLOURS := [Color("#ecd4a0"), Color("#d5b688"), Color("#ead5a8")]
const Annotations := preload("res://src/adapters/inbound/godot/nest_3d/ant_annotations.gd")
const Formicarium := preload("res://src/application/config/formicarium_settings.gd")

var cut_z := 3.49
var ground_y := INF
var support_distance := 0.5
var _previous: Dictionary[int, Dictionary] = {}
var _current: Dictionary[int, Dictionary] = {}
var _body: Array[MultiMesh] = []
var _limbs: MultiMesh
var _overview: MultiMesh
var _cargo: Array[MultiMesh] = []
var selected_id := -1
var _close_view := false
var _pick_points: Dictionary[int, Vector3] = {}
var _pick_radius := 0.0


func _ready() -> void:
	for part: int in BODY_COLOURS.size():
		_body.append(_batch(_sphere(), Color.WHITE, true))
	var rod := CylinderMesh.new()
	rod.radial_segments = 4
	rod.rings = 0
	rod.top_radius = 0.5
	rod.bottom_radius = 0.5
	rod.height = 1.0
	_limbs = _batch(rod, Color.WHITE, true)
	_overview = _batch(_overview_mesh(rod), Color.WHITE, true)
	for colour: Color in [Color("#b4dc9c"), Color("#e3ac6f"), Color("#636b46"), Color("#78533b")]:
		_cargo.append(_batch(_clod() if _cargo.size() == 3 else _sphere(), Color.WHITE if _cargo.size() == 3 else colour, _cargo.size() == 3))


func present(items: Array, reset: bool = false) -> void:
	var frames: Dictionary[int, Dictionary] = {}
	for item: Dictionary in items:
		frames[item.id] = item
	_previous = _current
	_current = frames
	if reset:
		_previous.clear()
		_pick_points.clear()
		_close_view = false


func draw(blend: float, animate: bool, camera: Camera3D, ant_pixels: float, annotations: Annotations = null) -> void:
	var visible: Array[Dictionary] = []
	_pick_points.clear()
	_pick_radius = clampf(ant_pixels * 0.45, 8.0, 22.0)
	var cargo_counts := PackedInt32Array([0, 0, 0, 0])
	for item: Dictionary in _current.values():
		var before: Dictionary = _previous.get(item.id, item)
		var point: Vector3 = before.position.lerp(item.position, blend)
		if point.z > cut_z + 0.04 and point.y < ground_y:
			continue
		if _current.size() > 120 and not camera.is_position_in_frustum(point):
			continue
		visible.append(item)
		if _shows_cargo(item):
			cargo_counts[item.cargo] += 1
	# Small figures use a single rigid silhouette with legs and antennae.
	# A close camera restores articulated animation for the visible group.
	_close_view = ant_pixels >= (Formicarium.DETAIL_EXIT_PIXELS if _close_view else Formicarium.DETAIL_ENTER_PIXELS)
	var detailed: Dictionary[int, bool] = {}
	for item: Dictionary in visible:
		if selected_id >= 0 and item.id == selected_id:
			detailed[item.id] = true
			break
	if _close_view:
		for item: Dictionary in visible:
			if detailed.size() >= Formicarium.DETAIL_LIMIT:
				break
			detailed[item.id] = true
	for batch: MultiMesh in _body:
		_size(batch, detailed.size())
	_size(_limbs, detailed.size() * 18)
	_size(_overview, visible.size() - detailed.size())
	for index: int in _cargo.size():
		_size(_cargo[index], cargo_counts[index])
		cargo_counts[index] = 0
	var detail_slot := 0
	var overview_slot := 0
	for index: int in visible.size():
		var item := visible[index]
		var before: Dictionary = _previous.get(item.id, item)
		var first := _pose_basis(before)
		var second := _pose_basis(item)
		var basis := first.slerp(second, blend)
		var point: Vector3 = before.position.lerp(item.position, blend)
		var size_factor := float(item.get("size", 1.23 if item.get("body", 0) == 1 else 1.12))
		var pose := Transform3D(basis, point - basis.y * (support_distance - 0.04 - size_factor * 0.19))
		if item.activity == "unload":
			pose.origin -= basis.y * 0.035 * float(item.action_progress)
		pose.basis = pose.basis.scaled(Vector3.ONE * size_factor)
		if item.id >= 0 and not item.get("callow", false):
			_pick_points[item.id] = pose.origin
		if detailed.has(item.id):
			_draw_detail(detail_slot, pose, item, before, blend, animate)
			detail_slot += 1
		else:
			_overview.set_instance_transform(overview_slot, pose)
			_overview.set_instance_color(overview_slot, CALLOW_COLOURS[1] if item.get("callow", false) else BODY_COLOURS[1])
			overview_slot += 1
		if annotations != null:
			annotations.mark(item, pose.origin, camera, maxf(6, ant_pixels * size_factor * 0.56))
		if _shows_cargo(item):
			var slot := cargo_counts[item.cargo]
			var scale_factor := 0.050 if item.cargo < 2 else 0.075
			if item.cargo == 3:
				var mass := float(item.get("soil_load", 0))
				scale_factor = (0.033 + pow(mass, 1.0 / 3.0) * 0.028) if mass > 0.0 else 0.075 * support_distance * 2.0
				_cargo[3].set_instance_color(slot, SOIL_COLOURS[item.get("soil_kind", 0)])
			_cargo[item.cargo].set_instance_transform(slot, _ellipsoid(pose, _mandible_tip(0.0) + _head_motion(item, before, blend), Vector3.ONE * scale_factor))
			cargo_counts[item.cargo] += 1


static func _shows_cargo(item: Dictionary) -> bool:
	return item.cargo >= 0 and (item.cargo >= 2 or item.get("crop", 0) == 0)


func pick(screen: Vector2, camera: Camera3D, blocks: Array, cell_size: float) -> int:
	var best := -1
	var distance := _pick_radius
	var depth := -INF
	for id: int in _pick_points:
		var point := _pick_points[id] as Vector3
		var offset := camera.unproject_position(point).distance_to(screen)
		if offset > distance + 0.01 or (absf(offset - distance) <= 0.01 and point.z <= depth):
			continue
		if point.y < ground_y and _occluded(point, blocks, cell_size):
			continue
		best = id
		distance = offset
		depth = point.z
	return best


func _occluded(point: Vector3, blocks: Array, cell_size: float) -> bool:
	var cell := Vector3i(((point + Vector3.ONE * 0.5) / cell_size).floor())
	var last_z := floori((cut_z + 0.5) / cell_size)
	for block: Dictionary in blocks:
		var origin: Vector3i = block.origin
		var end: Vector3i = origin + block.extent
		if cell.x < origin.x or cell.x >= end.x or cell.y < origin.y or cell.y >= end.y:
			continue
		var stride: Vector3i = block.extent + Vector3i.ONE * 2
		for z: int in range(maxi(cell.z + 1, origin.z), mini(last_z + 1, end.z)):
			var sample := Vector3i(cell.x, cell.y, z) - origin + Vector3i.ONE
			if block.earth[sample.x + stride.x * (sample.y + stride.y * sample.z)] > 0:
				return true
	return false


func _draw_detail(index: int, pose: Transform3D, item: Dictionary, before: Dictionary, blend: float, animate: bool) -> void:
	var queen := int(item.id) == -1
	var callow: bool = item.get("callow", false)
	for part: int in _body.size():
		var colour: Color = CALLOW_COLOURS[part] if callow else BODY_COLOURS[part]
		_body[part].set_instance_color(index, colour.lightened(0.25) if item.id == selected_id and selected_id >= 0 else colour)
	for limb: int in 18:
		_limbs.set_instance_color(index * 18 + limb, CALLOW_COLOURS[1] if callow else Color("#472b1b"))
	var head_motion := _head_motion(item, before, blend)
	var gaster := Vector3(0.109, 0.088, 0.162) if queen else Vector3(0.093, 0.073, 0.145)
	var thorax := Vector3(0.083, 0.073, 0.113) if queen else Vector3(0.068, 0.057, 0.105)
	_body[0].set_instance_transform(index, _ellipsoid(pose, Vector3(0, 0, -0.175), gaster))
	_body[1].set_instance_transform(index, _ellipsoid(pose, Vector3.ZERO, thorax))
	_body[2].set_instance_transform(index, _ellipsoid(pose, Vector3(0, 0.008, 0.117) + head_motion, Vector3(0.086, 0.057, 0.085)))
	var stride := 0.46 * pose.basis.z.length() * Formicarium.STRIDE_BODY_RATIO
	var phase := float(item.id % 7) + float(item.get("travel", 0.0)) * TAU / stride
	if item.moving and animate:
		phase = float(item.id % 7) + lerpf(before.get("travel", 0.0), item.get("travel", 0.0), blend) * TAU / stride
	if item.activity in SOIL_ACTIONS or item.activity in ["dig", "seal", "groom", "feed", "receive", "share", "care", "lay", "self_groom"]:
		var progress := float(item.get("action_progress", item.get("dig_progress", 0.0)))
		if before.activity == item.activity:
			progress = lerpf(before.get("action_progress", progress), progress, blend)
		phase = progress * TAU * 2.0
	_draw_limbs(index, pose, phase, item.moving, item.activity, head_motion)


func _head_motion(item: Dictionary, before: Dictionary, blend: float) -> Vector3:
	var action: String = item.activity
	if not action in SOIL_ACTIONS:
		return Vector3.ZERO
	var progress := float(item.get("action_progress", 0.0))
	if before.activity == action:
		progress = lerpf(before.get("action_progress", progress), progress, blend)
	match action:
		"inspect":
			return Vector3(0.014 * sin(progress * TAU), 0.003, 0.016 * sin(progress * PI))
		"brace":
			return Vector3(0, -0.008, 0.025 * progress)
		"cut":
			return Vector3(0, -0.016 * absf(sin(progress * TAU * 2.0)), 0.03 * absf(cos(progress * TAU * 2.0)))
		"load":
			return Vector3(0, -0.05 * sin(progress * PI), 0.015)
		"unload":
			return Vector3(0, -0.069 * smoothstep(0.0, 0.82, progress), 0.012)
	return Vector3.ZERO


func _draw_limbs(index: int, pose: Transform3D, phase: float, moving: bool, activity: String, head_motion: Vector3 = Vector3.ZERO) -> void:
	var slot := index * 18
	for side: int in [-1, 1]:
		for leg: int in 3:
			var cycle := fposmod(phase / TAU + 0.5 * (leg + (side + 1) * 0.5), 1.0)
			var step := (1.0 - 4.0 * cycle if cycle < 0.5 else -cos((cycle - 0.5) * TAU)) if moving else 0.0
			var lift := sin((cycle - 0.5) * TAU) if moving and cycle >= 0.5 else 0.0
			var joint := Vector3(side * 0.042, 0.015, (1 - leg) * 0.07)
			var knee := Vector3(side * 0.117, 0.040, (1 - leg) * 0.123 + step * 0.034)
			var foot := Vector3(side * 0.173, -0.19 + lift * 0.46 * Formicarium.FOOT_LIFT_BODY_RATIO,
				(1 - leg) * 0.16 + step * 0.46 * Formicarium.STRIDE_BODY_RATIO * 0.25)
			if leg == 0 and activity in ["brace", "cut", "load"]:
				knee.z += 0.035
				foot.z += 0.055 + 0.018 * sin(phase)
			_rod(slot, pose * joint, pose * knee, 0.025)
			_rod(slot + 1, pose * knee, pose * foot, 0.020)
			slot += 2
		var angle := sin(phase * 0.6 + side) * 0.035 if moving or activity in SOIL_ACTIONS or activity in ["dig", "seal", "groom", "feed", "receive", "share", "care", "self_groom"] else 0.0
		var antenna := Vector3(side * 0.083, 0.048, 0.206)
		var tip := Vector3(side * (0.158 + angle), 0.026, 0.265)
		_rod(slot, pose * (Vector3(side * 0.045, 0.039, 0.161) + head_motion), pose * (antenna + head_motion), 0.018)
		_rod(slot + 1, pose * (antenna + head_motion), pose * (tip + head_motion), 0.015)
		var jaw := 0.027 + sin(phase) * 0.018 if activity in SOIL_ACTIONS or activity in ["dig", "seal", "groom", "feed", "receive", "share", "care", "self_groom"] else 0.027
		if activity == "unload":
			jaw += 0.023
		_rod(slot + 2, pose * (Vector3(side * 0.057, -0.01, 0.153) + head_motion), pose * (_mandible_tip(side * jaw) + head_motion), 0.027)
		slot += 3


static func _mandible_tip(sideways: float) -> Vector3:
	return Vector3(sideways, -0.022, 0.228)


func _rod(slot: int, first: Vector3, second: Vector3, width: float) -> void:
	_limbs.set_instance_transform(slot, _rod_pose(first, second, width))


func _rod_pose(first: Vector3, second: Vector3, width: float) -> Transform3D:
	var delta := second - first
	var axis := delta.normalized()
	var right := axis.cross(Vector3.FORWARD).normalized() if absf(axis.z) < 0.95 else axis.cross(Vector3.RIGHT).normalized()
	var basis := Basis(right * width, delta, right.cross(axis) * width)
	return Transform3D(basis, first.lerp(second, 0.5))


func _pose_basis(item: Dictionary) -> Basis:
	var up: Vector3 = item.up
	var heading: Vector3 = item.heading
	return Basis(up.cross(heading).normalized(), up, heading)


func _ellipsoid(parent_pose: Transform3D, offset: Vector3, radii: Vector3) -> Transform3D:
	return parent_pose * Transform3D(Basis.from_scale(radii), offset)


func _overview_mesh(rod: Mesh) -> ArrayMesh:
	var surface := SurfaceTool.new()
	surface.begin(Mesh.PRIMITIVE_TRIANGLES)
	var part := _sphere()
	part.radial_segments = 6
	part.rings = 3
	var base := Transform3D.IDENTITY
	surface.append_from(part, 0, _ellipsoid(base, Vector3(0, 0, -0.175), Vector3(0.093, 0.073, 0.145)))
	surface.append_from(part, 0, _ellipsoid(base, Vector3.ZERO, Vector3(0.068, 0.057, 0.105)))
	surface.append_from(part, 0, _ellipsoid(base, Vector3(0, 0.008, 0.117), Vector3(0.086, 0.057, 0.085)))
	for side: int in [-1, 1]:
		for leg: int in 3:
			var joint := Vector3(side * 0.036, 0.014, (1 - leg) * 0.07)
			var foot := Vector3(side * 0.17, -0.17, (1 - leg) * 0.15)
			surface.append_from(rod, 0, _rod_pose(joint, foot, 0.023))
		var base_antenna := Vector3(side * 0.040, 0.036, 0.154)
		var tip := Vector3(side * 0.15, 0.035, 0.25)
		surface.append_from(rod, 0, _rod_pose(base_antenna, tip, 0.018))
	return surface.commit()


func _batch(mesh: Mesh, colour: Color, tint: bool = false) -> MultiMesh:
	var material := StandardMaterial3D.new()
	material.albedo_color = colour
	material.vertex_color_use_as_albedo = tint
	material.roughness = 0.63
	var batch := MultiMesh.new()
	batch.transform_format = MultiMesh.TRANSFORM_3D
	batch.use_colors = tint
	batch.mesh = mesh
	var node := MultiMeshInstance3D.new()
	node.multimesh = batch
	node.material_override = material
	node.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	add_child(node)
	return batch


func _size(batch: MultiMesh, count: int) -> void:
	if count > batch.instance_count:
		batch.instance_count = maxi(8, count * 2)
	batch.visible_instance_count = count


static func _clod() -> SphereMesh:
	var mesh := SphereMesh.new()
	mesh.radial_segments = 6
	mesh.rings = 3
	mesh.radius = 1.0
	mesh.height = 1.65
	return mesh


func _sphere() -> SphereMesh:
	var mesh := SphereMesh.new()
	mesh.radial_segments = 8
	mesh.rings = 5
	mesh.radius = 1.0
	mesh.height = 2.0
	return mesh
