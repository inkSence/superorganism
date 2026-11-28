extends RefCounted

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
var previous_drink_progress := 0.0
var partner_id := -1
var crop := 0
var carrying := false
var protein := 0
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


func advance(record: Dictionary, new_tick: bool) -> void:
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
		var traveled_phase := previous.distance_to(position) * TAU / 0.50
		phase = fposmod(phase + traveled_phase, TAU)
		# Maintain continuous interpolation when the phase crosses a cycle boundary.
		previous_phase = phase - traveled_phase


func sample_position(blend: float) -> Vector2:
	return previous.lerp(position, blend)


func body_scale(cell_size: float) -> float:
	return clampf(cell_size, 3.0, 260.0) * shape


func facing_at(blend: float) -> float:
	return lerp_angle(previous_angle, angle, blend)


func draw(canvas: Node2D, center: Vector2, cell_size: float, facing: float, blend: float, sim_time: float, overlay: int) -> void:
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
		_draw_head_parts(canvas, transform, scale, sim_time)
	if activity == "carry_soil":
		canvas.draw_colored_polygon(PackedVector2Array([
			transform * Vector2(0.338, -0.05), transform * Vector2(0.416, -0.034),
			transform * Vector2(0.392, 0.051), transform * Vector2(0.329, 0.03),
		]), REFLECTION)
	elif protein > 0:
		canvas.draw_colored_polygon(PackedVector2Array([
			transform * Vector2(0.32, -0.035), transform * Vector2(0.415, -0.044),
			transform * Vector2(0.439, 0.007), transform * Vector2(0.37, 0.066),
			transform * Vector2(0.328, 0.037),
		]), INSECT_FRAGMENT)
	elif carrying:
		_ellipse(canvas, transform, Vector2(0.355, 0), Vector2(0.06, 0.05), PALE)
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


func _draw_head_parts(canvas: Node2D, transform: Transform2D, scale: float, sim_time: float) -> void:
	var feeding := activity in ["drink", "share", "nurse", "care"]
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
		var gape := 0.021 if feeding else 0.046
		if activity == "dig":
			gape += sin(sim_time * 25.0) * 0.032
		var outside := Vector2(0.326, 0.072 * side)
		canvas.draw_colored_polygon(PackedVector2Array([
			transform * Vector2(0.267, 0.057 * side), transform * outside,
			transform * Vector2(0.351, gape * side), transform * Vector2(0.307, 0.034 * side),
		]), LEG)


func _ellipse(canvas: Node2D, transform: Transform2D, center: Vector2, radii: Vector2, color: Color) -> void:
	var points := PackedVector2Array()
	points.resize(UNIT_CIRCLE.size())
	for index in range(UNIT_CIRCLE.size()):
		points[index] = transform * (center + UNIT_CIRCLE[index] * radii)
	canvas.draw_colored_polygon(points, color)


func _read_activity(record: Dictionary) -> void:
	activity = str(record.get("activity", "rest"))
	drink_progress = float(record.get("drink_progress", 0.0))
	partner_id = int(record.get("interaction_partner", -1))
	speed = maxf(0.0, float(record.get("speed", 0.0)))
	crop = int(record.get("crop", 0))
	protein = int(record.get("protein", 0))
	carrying = activity in ["carry_brood", "carry_soil"] or (
		not record.has("crop") and int(record.get("cargo", 0)) > 0
	)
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
