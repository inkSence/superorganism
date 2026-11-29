extends RefCounted

const FoodSourceArt := preload("res://src/adapters/inbound/food_source_art.gd")

const BODY := Color("#211a19")
const SEGMENT := Color("#63463a")
const INSECT_FRAGMENT := Color("#bc8d5c")
const REFLECTION := Color("#ad8471")
const LEG := Color("#836859")
const FOOT := Color("#ab8a73")
const CROP := Color("#e3ad63")
const PALE := Color("#f3d6a5")
const EMPTY_RETURN := Color("#9ec9ed")
const CHARGING := Color("#75c9b1")
const OUTLINE := Color("#201916")
const MOUTH_OFFSET := 0.36
const UNIT_CIRCLE := [
	Vector2(1, 0), Vector2(0.866, 0.5), Vector2(0.5, 0.866), Vector2(0, 1),
	Vector2(-0.5, 0.866), Vector2(-0.866, 0.5), Vector2(-1, 0), Vector2(-0.866, -0.5),
	Vector2(-0.5, -0.866), Vector2(0, -1), Vector2(0.5, -0.866), Vector2(0.866, -0.5),
]
const SOIL_CONTOUR := [
	Vector2(-1.0, -0.15), Vector2(-0.65, -0.75), Vector2(0.30, -0.86), Vector2(0.95, -0.35),
	Vector2(0.85, 0.48), Vector2(0.20, 0.80), Vector2(-0.65, 0.58),
]
const INSECT_CONTOUR := [
	Vector2(-1.0, -0.25), Vector2(-0.45, -0.62), Vector2(0.35, -0.52), Vector2(1.35, -0.18),
	Vector2(1.10, 0.13), Vector2(0.45, 0.55), Vector2(-0.45, 0.48),
]

var worker_id: int
var previous := Vector2.ZERO
var position := Vector2.ZERO
var previous_angle := 0.0
var angle := 0.0
var previous_phase := 0.0
var phase := 0.0
var speed := 0.0
var activity := "rest"
var drink_progress := 0.0
var drink_source := Vector2i(-1, -1)
var previous_drink_progress := 0.0
var partner_id := -1
var crop := 0
var carrying := false
var protein := 0
var food_return_kind := ""
var liquid_color := CROP
var empty_return := false
var shape := 1.0
var _queen_scale := 1.0


func _init(id: int, record: Dictionary, queen: bool = false) -> void:
	worker_id = id
	position = record["position"]
	angle = record.get("orientation", 0.0)
	previous = position
	previous_angle = angle
	phase = float(posmod(id, 17)) * TAU / 17.0
	previous_phase = phase
	_queen_scale = 1.62 if queen else 1.0
	_read_activity(record)
	previous_drink_progress = drink_progress


func advance(record: Dictionary, new_tick: bool, terrain_resolution: int = 1) -> void:
	var next_position: Vector2 = record["position"]
	var next_angle: float = record.get("orientation", angle)
	if not new_tick and next_position == position and next_angle == angle:
		_read_activity(record)
		return
	previous = position
	previous_angle = angle
	previous_phase = phase
	previous_drink_progress = drink_progress
	position = next_position
	angle = next_angle
	_read_activity(record)
	if speed > 0.0 and _is_walking():
		var traveled_phase := previous.distance_to(position) * TAU / (0.50 * terrain_resolution)
		phase = fposmod(phase + traveled_phase, TAU)
		# Maintain continuous interpolation when the phase crosses a cycle boundary.
		previous_phase = phase - traveled_phase


func sample_position(blend: float) -> Vector2:
	return previous.lerp(position, blend)


func body_scale(cell_size: float) -> float:
	return clampf(cell_size, 3.0, 260.0) * shape


func facing_at(blend: float) -> float:
	return lerp_angle(previous_angle, angle, blend)


func draw(canvas: Node2D, center: Vector2, cell_size: float, facing: float, blend: float, sim_time: float, overlay: int, brood_stage: String = "", has_soil: bool = false) -> void:
	var scale := body_scale(cell_size)
	var transform := Transform2D(facing, Vector2.ONE * scale, 0.0, center)
	var gait := lerpf(previous_phase, phase, blend)
	if empty_return:
		canvas.draw_arc(center, scale * 0.36, 0, TAU, 18, EMPTY_RETURN, 1.3, true)
	elif overlay == 2:
		canvas.draw_arc(center, scale * 0.36, 0, TAU, 18, _state_color(), 1.1, true)
	elif overlay == 3 and crop > 0:
		var glow := minf(0.14 + 0.1 * crop, 0.63)
		canvas.draw_circle(center, scale * 0.34, Color(0.91, 0.63, 0.28, glow), true, -1.0, true)

	if scale >= 6.5:
		_draw_legs(canvas, transform, scale, gait)
	# The petiole separates the gaster from the leg-bearing mesosoma.
	_ellipse(canvas, transform, Vector2(-0.145, 0), Vector2(0.061, 0.032), LEG)
	_ellipse(canvas, transform, Vector2(-0.248, 0), Vector2(0.154, 0.127), BODY)
	_ellipse(canvas, transform, Vector2(-0.251, -0.012), Vector2(0.137, 0.105), SEGMENT)
	_ellipse(canvas, transform, Vector2(-0.105, 0), Vector2(0.033, 0.038), SEGMENT)
	var thorax_width := 0.105 if _queen_scale > 1.0 else 0.085
	_ellipse(canvas, transform, Vector2(0.015, 0), Vector2(0.108, thorax_width), BODY)
	_ellipse(canvas, transform, Vector2(0.016, -0.012), Vector2(0.091, thorax_width * 0.72), SEGMENT)
	_ellipse(canvas, transform, Vector2(0.194, 0), Vector2(0.113, 0.102), BODY)
	_ellipse(canvas, transform, Vector2(0.18, -0.013), Vector2(0.088, 0.079), SEGMENT)
	if scale >= 9.0:
		_ellipse(canvas, transform, Vector2(-0.27, -0.052), Vector2(0.075, 0.014), REFLECTION)
		_ellipse(canvas, transform, Vector2(0.007, -0.042), Vector2(0.055, 0.009), REFLECTION)
		_ellipse(canvas, transform, Vector2(0.18, -0.048), Vector2(0.046, 0.009), REFLECTION)
		for side: float in [-1.0, 1.0]:
			canvas.draw_circle(transform * Vector2(0.23, 0.072 * side), scale * 0.021, OUTLINE)
		_draw_antennae(canvas, transform, scale, sim_time)
	var has_brood := brood_stage in ["egg", "larva", "pupa"]
	var has_load := has_brood or has_soil or protein > 0
	if has_load:
		_draw_load(canvas, center, cell_size, facing, brood_stage if has_brood else "", has_soil)
	elif carrying:
		_ellipse(canvas, transform, Vector2(0.355, 0), Vector2(0.06, 0.05), PALE)
	var has_liquid := food_return_kind == "sugar" and crop > 0 and not has_load
	if has_liquid:
		var radius := clampf(scale * 0.074, 1.65, 6.0)
		var tip := transform * Vector2(MOUTH_OFFSET, 0.0)
		var drop_transform := Transform2D(facing, Vector2.ONE * radius, 0.0,
			tip + Vector2.from_angle(facing) * radius * 0.62)
		_ellipse(canvas, drop_transform, Vector2.ZERO, Vector2(1.0, 0.78), liquid_color.darkened(0.24))
		_ellipse(canvas, drop_transform, Vector2(0.1, -0.1), Vector2(0.82, 0.63), liquid_color)
		_ellipse(canvas, drop_transform, Vector2(-0.16, -0.29), Vector2(0.3, 0.19), liquid_color.lightened(0.55))
	if scale >= 9.0 or has_load or has_liquid:
		_draw_mandibles(canvas, transform, sim_time)
	if activity == "drink":
		var pulse := 0.035 + 0.009 * sin(sim_time * 15.0)
		canvas.draw_circle(transform * Vector2(MOUTH_OFFSET, 0), maxf(0.6, scale * pulse),
			CROP if overlay < 2 else CHARGING)
	elif activity == "lay":
		_ellipse(canvas, transform, Vector2(-0.435, 0), Vector2(0.051, 0.035), PALE)
	elif activity in ["nurse", "care"]:
		_ellipse(canvas, transform, Vector2(0.355, 0), Vector2(0.047, 0.033), PALE)
	elif activity == "dig":
		var kick := 0.033 * cos(sim_time * 20.0)
		canvas.draw_circle(transform * Vector2(0.365 + kick, kick), maxf(0.7, scale * 0.027), REFLECTION)


func _draw_legs(canvas: Node2D, transform: Transform2D, scale: float, gait: float) -> void:
	var stride := clampf(speed * 4.0, 0.0, 1.0) if _is_walking() else 0.0
	var posture := 0.83 if activity == "rest" else 1.0
	for side: float in [-1.0, 1.0]:
		for index in range(3):
			var step := gait + PI * float((index + (1 if side > 0.0 else 0)) % 2)
			var swing := sin(step) * stride * 0.10
			var lift := maxf(0.0, cos(step)) * stride * 0.043
			var base := Vector2(0.077 - index * 0.055, 0.050 * side)
			var reach := (1.0 - float(index)) * 0.14
			var knee := Vector2(base.x + reach * 0.55 + swing * 0.38, (0.145 - lift) * side * posture)
			var ankle := Vector2(base.x + reach + swing, (0.225 - lift) * side * posture)
			var foot := ankle + Vector2(reach * 0.20, 0.025 * side)
			var width := maxf(0.7, scale * 0.018)
			canvas.draw_polyline(PackedVector2Array([
				transform * base, transform * (base.lerp(knee, 0.55) + Vector2(0.012, 0.0)), transform * knee,
				transform * (knee.lerp(ankle, 0.55) + Vector2(0.009, 0.0)), transform * ankle,
			]), LEG, width, true)
			canvas.draw_line(transform * ankle, transform * foot, FOOT, width * 0.7, true)


func _draw_antennae(canvas: Node2D, transform: Transform2D, scale: float, sim_time: float) -> void:
	var feeler_motion := 1.0
	match activity:
		"trail", "drink", "share", "nurse", "care":
			feeler_motion = 0.47
		"rest":
			feeler_motion = 0.33
	for side: float in [-1.0, 1.0]:
		var wave := sin(sim_time * 10.0 + side * 1.5 + float(worker_id) * 1.3) * 0.045 * feeler_motion
		var joint := Vector2(0.34, (0.143 + wave) * side)
		var tip := Vector2(0.49 + wave * 0.75, (0.218 - wave * 0.5) * side)
		var root := Vector2(0.236, 0.073 * side)
		var width := maxf(0.6, scale * 0.017)
		canvas.draw_line(transform * root, transform * joint, LEG, width, true)
		canvas.draw_line(transform * joint, transform * tip, FOOT, width * 0.83, true)


func _draw_mandibles(canvas: Node2D, transform: Transform2D, sim_time: float) -> void:
	var gape := 0.021 if activity in ["drink", "share", "nurse", "care"] else 0.046
	if activity == "dig":
		gape += sin(sim_time * 25.0) * 0.032
	for side: float in [-1.0, 1.0]:
		var outside := Vector2(0.326, 0.072 * side)
		canvas.draw_colored_polygon(PackedVector2Array([
			transform * Vector2(0.267, 0.057 * side), transform * outside,
			transform * Vector2(0.351, gape * side), transform * Vector2(0.307, 0.034 * side),
		]), LEG)


func _draw_load(canvas: Node2D, center: Vector2, cell_size: float, facing: float, brood_stage: String, has_soil: bool) -> void:
	var radius := brood_radius(maxf(cell_size, 8.0), brood_stage)
	var reach := body_scale(cell_size) * 0.34 + radius * 0.75
	var cargo_center := center + Vector2(reach, 0.0).rotated(facing)
	if brood_stage != "":
		draw_brood_item(canvas, cargo_center, radius, brood_stage, facing)
	elif has_soil:
		_draw_solid_cargo(canvas, cargo_center, radius, facing, true)
	if protein > 0:
		var alongside := brood_stage != "" or has_soil
		var offset := Vector2(-0.38, 0.81).rotated(facing) * radius if alongside else Vector2.ZERO
		_draw_solid_cargo(canvas, cargo_center + offset, radius * (0.65 if alongside else 1.0), facing, false)


static func brood_radius(cell_size: float, stage: String) -> float:
	return clampf(cell_size * (0.13 if stage == "egg" else 0.16), 3.0, 26.0)


static func draw_brood_item(canvas: Node2D, center: Vector2, radius: float, stage: String, angle: float = 0.0) -> void:
	var transform := Transform2D(angle, Vector2.ONE * radius, 0.0, center)
	match stage:
		"egg":
			_ellipse(canvas, transform, Vector2.ZERO, Vector2(1.0, 0.66), OUTLINE)
			_ellipse(canvas, transform, Vector2.ZERO, Vector2(0.83, 0.50), Color("#fff0d3"))
		"larva":
			_ellipse(canvas, transform, Vector2.ZERO, Vector2(1.0, 0.76), OUTLINE)
			_ellipse(canvas, transform, Vector2.ZERO, Vector2(0.83, 0.59), Color("#f1d3a0"))
			for x: float in [-0.35, 0.0, 0.35]:
				canvas.draw_line(transform * Vector2(x, -0.43), transform * Vector2(x + 0.12, 0.43), Color("#b88f67"), maxf(0.7, radius * 0.10), true)
		"pupa":
			_ellipse(canvas, transform, Vector2.ZERO, Vector2(1.0, 0.65), OUTLINE)
			_ellipse(canvas, transform, Vector2.ZERO, Vector2(0.84, 0.48), Color("#d9b788"))
			canvas.draw_line(transform * Vector2(-0.20, -0.45), transform * Vector2(-0.20, 0.45), Color("#8d694e"), maxf(0.8, radius * 0.14), true)


static func _draw_solid_cargo(canvas: Node2D, center: Vector2, radius: float, angle: float, soil: bool) -> void:
	var transform := Transform2D(angle, Vector2.ONE * radius, 0.0, center)
	var points := PackedVector2Array()
	var shape_points := SOIL_CONTOUR if soil else INSECT_CONTOUR
	for point: Vector2 in shape_points:
		points.append(transform * point)
	canvas.draw_colored_polygon(points, Color("#e8c698") if soil else Color("#f3d3a3"))
	canvas.draw_polyline(points + PackedVector2Array([points[0]]), OUTLINE, maxf(0.8, radius * 0.15), true)
	_ellipse(canvas, transform, Vector2(0.05, -0.05), Vector2(0.52, 0.37), Color("#9e6747") if soil else INSECT_FRAGMENT)
	if not soil:
		canvas.draw_line(transform * Vector2(-0.10, -0.53), transform * Vector2(0.22, 0.56), OUTLINE, maxf(0.7, radius * 0.12), true)


static func _ellipse(canvas: Node2D, transform: Transform2D, center: Vector2, radii: Vector2, color: Color) -> void:
	var points := PackedVector2Array()
	points.resize(UNIT_CIRCLE.size())
	for index in range(UNIT_CIRCLE.size()):
		points[index] = transform * (center + UNIT_CIRCLE[index] * radii)
	canvas.draw_colored_polygon(points, color)


func _read_activity(record: Dictionary) -> void:
	activity = str(record.get("activity", "rest"))
	drink_progress = float(record.get("drink_progress", 0.0))
	drink_source = record.get("drink_source", Vector2i(position.round()))
	partner_id = int(record.get("interaction_partner", -1))
	speed = maxf(0.0, float(record.get("speed", 0.0)))
	crop = int(record.get("crop", 0))
	protein = int(record.get("protein", 0))
	food_return_kind = str(record.get("food_return_kind", ""))
	match record.get("food_return_source_kind", ""):
		"nectar":
			liquid_color = FoodSourceArt.NECTAR_COLOR
		"honeydew":
			liquid_color = FoodSourceArt.HONEYDEW_COLOR
		_:
			liquid_color = CROP
	carrying = activity not in ["carry_brood", "carry_soil"] and not record.has("crop") and int(record.get("cargo", 0)) > 0
	empty_return = bool(record.get("empty_return", false))
	shape = _queen_scale * (1.20 if record.get("morphology", 0) == 1 else 1.0)


func _is_walking() -> bool:
	return activity in ["search", "trail", "return", "carry", "carry_brood", "carry_soil", "carry_insect"]


func _state_color() -> Color:
	match activity:
		"drink", "share", "nurse", "care", "gather_insect":
			return CHARGING
		"rest":
			return OUTLINE.lightened(0.45)
		"return", "carry", "carry_brood", "carry_soil", "carry_insect":
			return CROP
		_:
			return PALE
