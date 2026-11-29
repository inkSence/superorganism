extends RefCounted

const ColonyMetric := preload("res://src/adapters/inbound/godot/colony_metric.gd")
const INK := ColonyMetric.INK
const ACCENT := ColonyMetric.ACCENT
const MUTED := Color("#bdbfae")
const MINT := Color("#8ccea4")
const SURFACE := Color("#202820")
const OUTLINE := Color("#465245")


static func panel_style(
	fill: Color, border: Color, radius: int, margin_x: float = 0.0, margin_y: float = 0.0
) -> StyleBoxFlat:
	var style := StyleBoxFlat.new()
	style.bg_color = fill
	style.border_color = border
	style.set_border_width_all(1)
	style.set_corner_radius_all(radius)
	style.content_margin_left = margin_x
	style.content_margin_right = margin_x
	style.content_margin_top = margin_y
	style.content_margin_bottom = margin_y
	return style


static func label(caption: String, font_size: int, colour: Color, wrap: bool = false) -> Label:
	var result := Label.new()
	result.text = caption
	result.add_theme_font_size_override("font_size", font_size)
	result.add_theme_color_override("font_color", colour)
	if wrap:
		result.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	return result


static func style_button(button: BaseButton) -> void:
	button.custom_minimum_size.y = 40
	button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	button.add_theme_font_size_override("font_size", 14)
	button.add_theme_color_override("font_color", INK)
	button.add_theme_color_override("font_hover_color", INK)
	button.add_theme_stylebox_override("normal", panel_style(Color("#2c382d"), OUTLINE, 6, 8, 3))
	button.add_theme_stylebox_override("hover", panel_style(Color("#39483a"), Color("#647762"), 6, 8, 3))
	button.add_theme_stylebox_override("pressed", panel_style(Color("#415543"), MINT, 6, 8, 3))


static func progress_bar() -> ProgressBar:
	var bar := ProgressBar.new()
	bar.show_percentage = false
	bar.custom_minimum_size.y = 5
	bar.add_theme_stylebox_override("background", panel_style(Color("#111a13"), OUTLINE, 3))
	bar.add_theme_stylebox_override("fill", panel_style(MINT, MINT, 3))
	return bar
