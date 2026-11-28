extends RefCounted

# All marks are generated from a fixed seed in world coordinates, so panning and
# zooming reveal the same material instead of reshuffling the soil.
const SEED := 87241
const SKY := Color("#a7b8ab")


static func draw_sky(canvas: CanvasItem, sky: Rect2) -> void:
	if sky.size.y > 0.0:
		canvas.draw_rect(sky, SKY)
		_draw_hills(canvas, sky.position.x, sky.end.y, sky.size.x, sky.size.y)


static func draw_details(canvas: CanvasItem, soil: Rect2, cell_size: float, visible: Rect2) -> void:
	if soil.size.y > 0.0:
		_draw_stones(canvas, soil, cell_size, visible.grow(cell_size))
		_draw_roots(canvas, soil, cell_size)


static func _draw_hills(canvas: CanvasItem, left: float, surface_y: float, width: float, height: float) -> void:
	for layer in 2:
		var points := PackedVector2Array([Vector2(left, surface_y)])
		for i in 33:
			var t := float(i) / 32.0
			var rise := height * (0.32 if layer == 0 else 0.17)
			rise *= 0.8 + 0.25 * sin(t * TAU * 1.6 + float(layer)) + 0.1 * sin(t * TAU * 3.7)
			points.append(Vector2(left + t * width, surface_y - rise))
		points.append(Vector2(left + width, surface_y))
		canvas.draw_colored_polygon(points, Color("#778d7e") if layer == 0 else Color("#536e58"))


static func _draw_stones(canvas: CanvasItem, soil: Rect2, cell_size: float, visible: Rect2) -> void:
	var random := RandomNumberGenerator.new()
	random.seed = SEED
	# More and larger stones in the parent material, with varied broken outlines.
	for i in 170:
		var y := pow(random.randf(), 0.40)
		var center := soil.position + soil.size * Vector2(random.randf_range(0.012, 0.988), y)
		var radius := cell_size * random.randf_range(0.08, 0.46) * (0.37 + y)
		radius = minf(radius, minf(center.x - soil.position.x, soil.end.x - center.x))
		radius = minf(radius, minf(center.y - soil.position.y, soil.end.y - center.y))
		var points := PackedVector2Array()
		var rotation := random.randf_range(-0.85, 0.85)
		var thickness := random.randf_range(0.49, 0.81)
		for j in 7:
			var angle := TAU * float(j) / 7.0
			var scale := random.randf_range(0.72, 1.0)
			points.append(center + Vector2(cos(angle), sin(angle) * thickness).rotated(rotation) * radius * scale)
		if not visible.has_point(center):
			continue
		var shell := Color("#777269") if i % 3 else Color("#99876c")
		canvas.draw_colored_polygon(points, shell.darkened(0.24))
		var facet := center + Vector2(-0.03, -0.19).rotated(rotation) * radius
		canvas.draw_colored_polygon(PackedVector2Array([points[3], points[4], points[5], points[6], facet]),
			shell)
		if radius >= 2.7:
			canvas.draw_line(points[4], facet, shell.lightened(0.20), maxf(0.45, radius * 0.09), true)


static func _draw_roots(canvas: CanvasItem, soil: Rect2, cell_size: float) -> void:
	var random := RandomNumberGenerator.new()
	random.seed = SEED + 1
	for cluster in 17:
		var x := soil.position.x + soil.size.x * random.randf_range(0.034, 0.966)
		var crown := Vector2(x, soil.position.y)
		var extent := cell_size * random.randf_range(0.32, 1.38)
		_draw_grass(canvas, crown, extent, random)
		for branch in random.randi_range(2, 5):
			var start := crown + Vector2(random.randf_range(-0.38, 0.38) * extent, 0)
			var reach := minf(soil.size.y * 0.29, extent * random.randf_range(0.85, 3.6))
			var drift := random.randf_range(-0.75, 0.75) * reach
			var joint := start + Vector2(clampf(drift * 0.28, soil.position.x - start.x,
				soil.end.x - start.x), reach * 0.39)
			var tip := start + Vector2(clampf(drift, soil.position.x - start.x, soil.end.x - start.x), reach)
			var side := joint + Vector2(clampf(random.randf_range(-0.64, 0.64) * reach,
				soil.position.x - joint.x, soil.end.x - joint.x), reach * 0.28)
			var mid := joint.lerp(tip, 0.5).lerp(Vector2(joint.x, tip.y), 0.20)
			var root_color := Color("#a48358").darkened(random.randf_range(0.05, 0.32))
			canvas.draw_polyline(PackedVector2Array([start, joint, mid, tip]), root_color,
				maxf(0.5, extent * 0.045), true)
			canvas.draw_polyline(PackedVector2Array([joint, joint.lerp(side, 0.56), side]),
				root_color.darkened(0.13), maxf(0.4, extent * 0.024), true)


static func _draw_grass(canvas: CanvasItem, crown: Vector2, extent: float, random: RandomNumberGenerator) -> void:
	for blade in random.randi_range(3, 6):
		var base := crown + Vector2(random.randf_range(-0.26, 0.26) * extent, 0)
		var tip := base + Vector2(random.randf_range(-0.58, 0.58), random.randf_range(-0.86, -0.23)) * extent
		var stem := base.lerp(tip, 0.45)
		var width := maxf(0.25, extent * 0.08)
		var leaf := PackedVector2Array([base + Vector2(-width, 0), stem + Vector2(-width, 0),
			tip, stem + Vector2(width * 0.54, 0), base + Vector2(width, 0)])
		var tint := Color("#5d7347").lerp(Color("#9a8c52"), random.randf_range(0.0, 0.76))
		canvas.draw_colored_polygon(leaf, tint)
