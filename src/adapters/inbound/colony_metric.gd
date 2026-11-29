extends PanelContainer

const INK := Color("#eeeadc")
const ACCENT := Color("#edc483")

var caption := Label.new()
var value := Label.new()


func _init(title: String, key: String, colour: Color = INK) -> void:
	size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var style := StyleBoxFlat.new()
	style.bg_color = Color("#202820")
	style.border_color = Color("#465245")
	style.set_border_width_all(1)
	style.set_corner_radius_all(6)
	style.content_margin_left = 9
	style.content_margin_right = 9
	style.content_margin_top = 4
	style.content_margin_bottom = 4
	add_theme_stylebox_override("panel", style)

	var column := VBoxContainer.new()
	column.add_theme_constant_override("separation", 1)
	add_child(column)
	caption.text = title
	caption.add_theme_font_size_override("font_size", 13)
	caption.add_theme_color_override("font_color", Color("#bdbfae"))
	column.add_child(caption)

	value.name = key.capitalize()
	value.text = "0"
	value.add_theme_font_size_override("font_size", 22)
	value.add_theme_color_override("font_color", colour)
	column.add_child(value)
