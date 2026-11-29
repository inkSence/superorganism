extends Node2D

enum Mode { NATURAL, PHEROMONES, ACTIVITIES, CROP, EARTHWORKS }

const ColonyView = preload("res://src/application/simulation/read_models/colony_view.gd")
const FoodReturnBadge := preload("res://src/adapters/inbound/godot/food_return_badge.gd")
const MapLegend := preload("res://src/adapters/inbound/godot/map_legend.gd")
const FOOD_COLOURS := [MapLegend.HONEYDEW, MapLegend.NECTAR, MapLegend.INSECT]
const SEARCH := Color("#f3d6a5")
const TRANSPORT := Color("#e3ad63")
const CONTACT := Color("#75c9b1")
const REST := Color("#aba49a")

var mode := Mode.NATURAL
var food_badges := false
var _marks: Array[Dictionary] = []


func enabled() -> bool:
	return food_badges or mode == Mode.ACTIVITIES or mode == Mode.CROP or mode == Mode.EARTHWORKS


func clear() -> void:
	_marks.clear()
	queue_redraw()


func mark(item: Dictionary, position: Vector3, camera: Camera3D, radius: float) -> void:
	if item.id < 0:
		return
	var crop: int = item.get("crop", 0)
	var cargo: int = item.cargo
	var badge: bool = (
		food_badges and item.get("returning", false) and cargo >= 0 and cargo < FOOD_COLOURS.size()
		and item.activity != "drink" and item.activity != "gather"
	)
	var earth: bool = mode == Mode.EARTHWORKS and item.has("soil_load")
	if not badge and not earth and mode != Mode.ACTIVITIES and (mode != Mode.CROP or crop == 0):
		return
	var point := camera.unproject_position(position)
	if not camera.get_viewport().get_visible_rect().has_point(point):
		return
	var target := point
	if earth:
		var target_world: Vector3 = item.soil_route_point if item.activity == "haul" else item.soil_face_point
		if item.activity != "unload":
			target = camera.unproject_position(target_world)
	_marks.append({
		"point": point, "radius": radius, "activity": item.activity,
		"crop": crop, "badge": cargo if badge else -1,
		"earth": earth, "target": target, "pressure": item.get("soil_pressure", 0),
		"load": item.get("soil_load", 0), "progress": item.get("action_progress", 0.0),
	})


func _draw() -> void:
	for entry: Dictionary in _marks:
		var point: Vector2 = entry.point
		var radius: float = entry.radius
		if mode == Mode.ACTIVITIES:
			draw_arc(point, radius, 0, TAU, 24, Color("#26211b"), 3.2, true)
			draw_arc(point, radius, 0, TAU, 24, _activity_colour(entry.activity), 1.5, true)
		elif entry.earth:
			draw_arc(point, radius, -PI * 0.5, TAU * entry.progress - PI * 0.5, 24, TRANSPORT, 1.8, true)
			if point.distance_squared_to(entry.target) > 4:
				draw_line(point, entry.target, Color(TRANSPORT, 0.8), 1.1, true)
				draw_circle(entry.target, 2.1, TRANSPORT)
		elif mode == Mode.CROP and entry.crop > 0:
			var glow := Color(TRANSPORT, minf(0.26 + entry.crop * 0.22, 1.0))
			draw_arc(point, radius + 1.5, 0, TAU, 24, Color(glow, glow.a * 0.3), 6, true)
			draw_arc(point, radius, 0, TAU, 24, glow, 2, true)
	for entry: Dictionary in _marks:
		if entry.badge >= 0:
			FoodReturnBadge.draw(self, entry.point, entry.radius + 9, entry.radius * 0.7,
				FOOD_COLOURS[entry.badge], entry.badge == ColonyView.FoodKind.INSECT)


func _activity_colour(activity: String) -> Color:
	match activity:
		"drink", "gather", "share", "care":
			return CONTACT
		"return", "carry", "haul", "unload":
			return TRANSPORT
		"rest":
			return REST
		_:
			return SEARCH
