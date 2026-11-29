extends RefCounted


static func draw(
	canvas: Node2D, location: Vector2, offset: float, body_gap: float, tint: Color, insect: bool
) -> void:
	var center := location - Vector2(0, offset)
	canvas.draw_line(center + Vector2(0, 5), location - Vector2(0, body_gap), tint, 1.3, true)
	canvas.draw_circle(center, 7.2, Color("#24221b"), true, -1.0, true)
	canvas.draw_circle(center, 6.4, tint, false, 1.25, true)
	if insect:
		canvas.draw_colored_polygon(PackedVector2Array([
			center + Vector2(-3.5, 1.0), center + Vector2(-1.0, -2.8), center + Vector2(3.7, -1.3),
			center + Vector2(2.2, 1.8), center + Vector2(-0.5, 3.2),
		]), tint)
		canvas.draw_line(center + Vector2(0, -1.8), center + Vector2(1.6, 1.4), Color("#59352c"), 1.2, true)
	else:
		canvas.draw_colored_polygon(PackedVector2Array([
			center + Vector2(0, -4), center + Vector2(-2.6, 0.3), center + Vector2(2.6, 0.3),
		]), tint)
		canvas.draw_circle(center + Vector2(0, 1), 2.7, tint, true, -1.0, true)
