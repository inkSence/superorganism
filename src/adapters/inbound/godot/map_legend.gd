extends RefCounted

const FoodSourceArt := preload("res://src/adapters/inbound/godot/food_source_art.gd")
const NECTAR := FoodSourceArt.NECTAR_COLOR
const HONEYDEW := FoodSourceArt.HONEYDEW_COLOR
const INSECT := Color("#d98c77")


static func add_item(row: HBoxContainer, title: String, colour: Color) -> Control:
	var item := HBoxContainer.new()
	row.add_child(item)
	var swatch := ColorRect.new()
	swatch.color = colour
	swatch.custom_minimum_size = Vector2(7, 7)
	swatch.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	swatch.mouse_filter = Control.MOUSE_FILTER_IGNORE
	item.add_child(swatch)
	var label := Label.new()
	label.text = title
	label.add_theme_font_size_override("font_size", 13)
	label.add_theme_color_override("font_color", colour)
	item.add_child(label)
	return item
