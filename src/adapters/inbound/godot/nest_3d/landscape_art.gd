extends Node3D

const Profile = preload("res://src/adapters/inbound/godot/soil_profile_art.gd")
const Food = preload("res://src/adapters/inbound/godot/food_source_art.gd")
const Formicarium = preload("res://src/application/config/formicarium_settings.gd")
const SURFACE_SCALE := 56.0
const FOOD_SCALE := 94.0
const SURFACE_HEIGHT := 192


class SurfaceDrawing extends Node2D:
	var width: int
	var mouth_x := -1000.0

	func _draw() -> void:
		var sky := Rect2(0, 0, width, SURFACE_HEIGHT - 6)
		Profile.draw_sky(self, sky)
		var ground := Color("#53603a")
		if mouth_x > 0.0:
			var half_opening := SURFACE_SCALE * 0.53
			var right_edge := mouth_x + half_opening
			draw_rect(Rect2(0, sky.end.y, mouth_x - half_opening, 6), ground)
			draw_rect(Rect2(right_edge, sky.end.y, width - right_edge, 6), ground)
		else:
			draw_rect(Rect2(0, sky.end.y, width, 6), ground)
		var random := RandomNumberGenerator.new()
		random.seed = Profile.SEED
		for patch: int in floori(width / 27.0):
			var root := Vector2(13.5 + patch * 27.0 + random.randf_range(-8.0, 8.0), sky.end.y + 3)
			if absf(root.x - mouth_x) < SURFACE_SCALE * 0.60:
				continue
			Profile.draw_grass(self, root, random.randf_range(12.0, 34.0), random)
		for plant: Vector3 in [
			Vector3(0.13, 2.8, 0), Vector3(0.19, 1.8, 1), Vector3(0.36, 2.2, 1),
			Vector3(0.60, 3.1, 0), Vector3(0.67, 2.1, 1), Vector3(0.83, 2.6, 0),
		]:
			if absf(width * plant.x - mouth_x) < SURFACE_SCALE * 0.9:
				continue
			var kind := "nectar" if plant.z > 0.0 else "honeydew"
			Food.draw(self, Vector2(width * plant.x, sky.end.y), plant.y, kind, plant.z)


class StockDrawing extends Node2D:
	var kind: int
	var fraction := -1.0
	var surface_plant := false

	func _draw() -> void:
		if surface_plant:
			Food.draw(self, Vector2(40, 36), 1.80, "honeydew", fraction)
			return
		if fraction <= 0.0:
			return
		if kind == 2:
			Food.draw(self, Vector2(40, 36), 2.8, "insect", fraction)
		else:
			var colour := Food.HONEYDEW_COLOR if kind == 0 else Food.NECTAR_COLOR
			var radius := lerpf(4.0, 11.5, sqrt(fraction))
			var center := Vector2(40, 37 - radius * 0.86)
			Food.ellipse(self, center, Vector2(radius, radius * 0.90), colour.darkened(0.48))
			Food.ellipse(self, center - Vector2(0.4, 1.4), Vector2(radius * 0.85, radius * 0.81), colour)
			Food.ellipse(self, center - Vector2(radius * 0.27, radius * 0.39),
				Vector2(radius * 0.28, radius * 0.20), colour.lightened(0.80), -0.4)


var _surface: Sprite3D
var _stocks: Array[Sprite3D] = []
var _stock_canvases: Array[StockDrawing] = []
var _grass: MultiMesh


func _ready() -> void:
	var blade := PrismMesh.new()
	blade.size = Vector3(0.07, 0.40, 0.016)
	var material := StandardMaterial3D.new()
	material.albedo_color = Color("#708043")
	material.vertex_color_use_as_albedo = true
	var plant := MultiMeshInstance3D.new()
	_grass = MultiMesh.new()
	_grass.transform_format = MultiMesh.TRANSFORM_3D
	_grass.use_colors = true
	_grass.mesh = blade
	plant.multimesh = _grass
	plant.material_override = material
	add_child(plant)


func present_surface(width: float, ground_y: float, mouth_x: float, cell_size: float = 1.0) -> void:
	if _surface != null:
		_surface.hide()
		_surface.queue_free()
	var drawing := SurfaceDrawing.new()
	drawing.width = roundi(width * SURFACE_SCALE)
	if mouth_x >= 0.0:
		drawing.mouth_x = (mouth_x + 0.5) * SURFACE_SCALE
	_surface = _make_sprite(Vector2i(drawing.width, SURFACE_HEIGHT), drawing, SURFACE_SCALE)
	_surface.position = Vector3((width - 1.0) * 0.5,
		ground_y + (SURFACE_HEIGHT * 0.5 - 6) / SURFACE_SCALE, -0.8)
	var blades := 5
	_grass.instance_count = Formicarium.SURFACE_PLANT_LIMIT * blades
	var slot := 0
	for tuft: int in Formicarium.SURFACE_PLANT_LIMIT:
		var x := (float(tuft) + 0.5) * width / Formicarium.SURFACE_PLANT_LIMIT - 0.5
		if absf(x - mouth_x) < Formicarium.ENTRANCE_CLEARANCE_CELLS * cell_size:
			continue
		for blade: int in blades:
			var offset := blade - blades / 2.0 + 0.5
			var height := 0.76 + 0.21 * sin(tuft * 12.9 + blade * 23.5)
			var basis := Basis(Vector3.BACK, -offset * 0.18).scaled_local(Vector3(1.0, height, 1.0))
			var root := Vector3(x + offset * 0.075, ground_y, 0.03 * sin(blade * 2.2))
			_grass.set_instance_transform(slot, Transform3D(basis, root + basis.y * 0.2))
			_grass.set_instance_color(slot, Color.WHITE.lerp(Color("#a39c65"), 0.55 + 0.4 * sin(blade * 7.0)))
			slot += 1
	_grass.visible_instance_count = slot


func present_food(food: Array, cut_z: float, ground_y: float, half_cell: float) -> void:
	while _stocks.size() < food.size():
		var drawing := StockDrawing.new()
		_stock_canvases.append(drawing)
		_stocks.append(_make_sprite(Vector2i(80, 48), drawing, FOOD_SCALE))
	for index: int in range(food.size(), _stocks.size()):
		_stocks[index].hide()
	for index: int in food.size():
		var source: Dictionary = food[index]
		var prop := _stocks[index]
		# Anchor the original drawing's baseline to the tunnel floor.
		prop.position = Vector3(source.position) + Vector3(0, 0.06 - half_cell + 12.0 / FOOD_SCALE, -0.18)
		var above := float(source.position.y) > ground_y
		var kind: int = source.kind
		var surface_plant := kind == 0 and above
		prop.visible = surface_plant or ((above or source.position.z < cut_z) and source.stock > 0)
		var fraction: float = source.fullness
		var drawing := _stock_canvases[index]
		if drawing.fraction != fraction or drawing.surface_plant != surface_plant or drawing.kind != kind:
			drawing.kind = kind
			drawing.surface_plant = surface_plant
			drawing.fraction = fraction
			drawing.queue_redraw()
			var viewport: SubViewport = drawing.get_parent()
			viewport.render_target_update_mode = SubViewport.UPDATE_ONCE


func _make_sprite(resolution: Vector2i, drawing: Node2D, pixels_per_unit: float) -> Sprite3D:
	var viewport := SubViewport.new()
	viewport.size = resolution
	viewport.transparent_bg = true
	viewport.disable_3d = true
	viewport.render_target_update_mode = SubViewport.UPDATE_ONCE
	var sprite := Sprite3D.new()
	sprite.shaded = false
	sprite.pixel_size = 1.0 / pixels_per_unit
	sprite.add_child(viewport)
	viewport.add_child(drawing)
	add_child(sprite)
	sprite.texture = viewport.get_texture()
	return sprite
