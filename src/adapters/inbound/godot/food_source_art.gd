extends RefCounted

const NECTAR_COLOR := Color("#e3ac6f")
const HONEYDEW_COLOR := Color("#b4dc9c")

const SHADOW := Color(0.13, 0.09, 0.06, 0.44)
const STEM := Color("#3a5232")
const LEAF := Color("#597749")
const VEIN := Color("#93a671")
const BLOOM := Color("#f2dcab")
const BLOOM_SHADE := Color("#cda675")
const POLLEN := Color("#af782b")
const SAP := Color("#d8e4a8")
const INSECT_SHELL := Color("#54372b")
const HONEYDEW_DROPLET := Vector2(5.8, -7.3)


static func draw(canvas: Node2D, ground: Vector2, scale_factor: float, kind: String, fraction: float) -> void:
	canvas.draw_set_transform(ground, 0.0, Vector2.ONE * scale_factor)
	ellipse(canvas, Vector2(0, 0.5), Vector2(8, 1.8), SHADOW)
	match kind:
		"honeydew":
			_draw_honeydew(canvas, fraction)
		"insect":
			_draw_insect(canvas, fraction)
		_:
			_draw_flower(canvas, fraction)
	canvas.draw_set_transform(Vector2.ZERO)


static func _draw_flower(canvas: Node2D, fraction: float) -> void:
	var flower := Vector2(-2, -15)
	_stem(canvas, PackedVector2Array([Vector2.ZERO, Vector2(0.6, -6), flower]))
	_leaf(canvas, Vector2(0.3, -5), Vector2(6.4, -9), 2.2)
	_leaf(canvas, Vector2.ZERO, Vector2(-6.3, -7.0), 2.1)
	var petal_tint := BLOOM.lerp(Color("#aa9062"), (1.0 - fraction) * 0.64)
	var petal_length := lerpf(2.15, 3.1, fraction)
	for index in 7:
		var angle := TAU * float(index) / 7.0
		var axis := Vector2.from_angle(angle)
		var center := flower + axis * (petal_length + 0.2)
		ellipse(canvas, center + Vector2(0, 0.65), Vector2(petal_length, 1.95), BLOOM_SHADE, angle)
		ellipse(canvas, center, Vector2(petal_length, 1.65), petal_tint, angle)
	ellipse(canvas, flower, Vector2(2.2, 2.0), POLLEN)
	ellipse(canvas, flower + Vector2(-0.5, -0.7), Vector2(1.2, 0.85),
		Color("#67462c").lerp(Color("#ffc65e"), fraction))


static func _draw_honeydew(canvas: Node2D, fraction: float) -> void:
	_stem(canvas, PackedVector2Array([Vector2.ZERO, Vector2(-1, -6), Vector2(2, -13), Vector2(4, -17)]))
	_leaf(canvas, Vector2(-0.6, -4.5), Vector2(-7.7, -9), 2.7)
	_leaf(canvas, Vector2(0, -8), Vector2(9, -10.5), 3.4)
	_leaf(canvas, Vector2(1.5, -12), Vector2(-6.7, -16.5), 3.2)
	_leaf(canvas, Vector2(3.2, -15.5), Vector2(8.2, -19), 2.4)
	for index in 3:
		var aphid := Vector2(1.6 + float(index) * 1.85, -10.7 - float(index) * 0.28)
		ellipse(canvas, aphid, Vector2(1.35, 0.84), Color("#403c22"), -0.35)
		ellipse(canvas, aphid - Vector2(0.22, 0.35), Vector2(0.94, 0.64), Color("#b7b363"), -0.35)
	if fraction > 0.0:
		var droplet := HONEYDEW_DROPLET
		var radius := lerpf(0.55, 1.45, fraction)
		ellipse(canvas, droplet, Vector2(radius, radius * 1.25), SAP)
		ellipse(canvas, droplet - Vector2(radius * 0.22, radius * 0.45),
			Vector2.ONE * radius * 0.39, Color("#fff1c3"))


static func _draw_insect(canvas: Node2D, fraction: float) -> void:
	var thorax := Vector2(-0.8, -3.5)
	var abdomen := Vector2(3.5, -2.6)
	for index in 3:
		var joint := thorax + Vector2(float(index) * 1.3 - 1.0, 0.9)
		var knee := joint + Vector2(float(index - 1) * 1.75, 1.95)
		var tip := knee + Vector2(float(index - 1) * 1.3, 0.9)
		canvas.draw_polyline(PackedVector2Array([joint, knee, tip]), INSECT_SHELL, 0.62, true)
	if fraction > 0.0:
		ellipse(canvas, abdomen, Vector2(lerpf(2.5, 4.1, fraction), 2.15), INSECT_SHELL, 0.24)
		ellipse(canvas, abdomen, Vector2(lerpf(1.8, 3.4, fraction), 1.28), Color("#ae7952"), 0.24)
		for index in 3:
			var band := abdomen + Vector2(float(index - 1) * 1.32, 0.0)
			canvas.draw_line(band - Vector2(-0.16, 0.98), band + Vector2(-0.16, 1.0),
				Color("#76513b"), 0.47, true)
	ellipse(canvas, thorax, Vector2(2.6, 2.3), INSECT_SHELL)
	ellipse(canvas, Vector2(-4.2, -3.15), Vector2(1.84, 1.64), Color("#64473b"))
	ellipse(canvas, Vector2(-4.95, -3.25), Vector2(0.7, 0.92), Color("#291f1c"))
	canvas.draw_polyline(PackedVector2Array([Vector2(-4.9, -3.7), Vector2(-6.3, -4.55), Vector2(-7.6, -4.25)]),
		INSECT_SHELL, 0.54, true)
	_draw_wing(canvas, thorax + Vector2(0.0, -1.0), Vector2(5.8, -7.4), 1.65)
	if fraction > 0.45:
		_draw_wing(canvas, thorax + Vector2(0.9, -0.3), Vector2(7.8, -4.5), 1.45)


static func _stem(canvas: Node2D, points: PackedVector2Array) -> void:
	canvas.draw_polyline(points, STEM, 1.65, true)
	canvas.draw_polyline(points, LEAF, 0.84, true)


static func _leaf(canvas: Node2D, root: Vector2, tip: Vector2, width: float) -> void:
	var normal := (tip - root).normalized().orthogonal() * width
	var middle := root.lerp(tip, 0.48)
	var upper := middle - normal
	var lower := middle + normal * 0.76
	canvas.draw_colored_polygon(PackedVector2Array([
		root, root.lerp(upper, 0.64), upper, upper.lerp(tip, 0.64), tip,
		tip.lerp(lower, 0.62), lower, lower.lerp(root, 0.56),
	]), LEAF)
	canvas.draw_colored_polygon(PackedVector2Array([root, lower, tip]), STEM)
	canvas.draw_line(root, tip, VEIN, 0.53, true)


static func _draw_wing(canvas: Node2D, root: Vector2, tip: Vector2, width: float) -> void:
	var axis := tip - root
	var middle := root.lerp(tip, 0.67)
	ellipse(canvas, middle, Vector2(axis.length() * 0.48, width), Color("#6d6358"), axis.angle())
	ellipse(canvas, middle - Vector2(0, 0.22), Vector2(axis.length() * 0.43, width * 0.76),
		Color("#c1bca1"), axis.angle())
	canvas.draw_line(root, tip, Color("#827a67"), 0.44, true)


static func ellipse(canvas: Node2D, center: Vector2, radii: Vector2, tint: Color, angle: float = 0.0) -> void:
	var points := PackedVector2Array()
	for index in 16:
		var direction := Vector2.from_angle(TAU * float(index) / 16.0)
		points.append(center + (direction * radii).rotated(angle))
	canvas.draw_colored_polygon(points, tint)
