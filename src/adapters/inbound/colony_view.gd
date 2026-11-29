extends Control

signal behavior_requested(mode: int)
signal morphology_requested(mode: int)
signal pause_requested
signal new_requested
signal save_requested
signal load_requested
signal benchmark_requested
signal spatial_requested

var show_spatial_entry := false

const INK := Color("#eeeadc")
const MUTED := Color("#bdbfae")
const ACCENT := Color("#edc483")
const FoodSourceArt := preload("res://src/adapters/inbound/food_source_art.gd")
const NECTAR := FoodSourceArt.NECTAR_COLOR
const HONEYDEW := FoodSourceArt.HONEYDEW_COLOR
const INSECT := Color("#d98c77")
const MINT := Color("#8ccea4")
const EMPTY_RETURN := Color("#9ec9ed")
const SUPPLY_DEFICIT := Color("#efaa92")
const SURFACE := Color("#202820")
const OUTLINE := Color("#465245")
const TICKS_PER_SECOND := 20.0

const BEHAVIOR_DETAILS := [
	"Erkundung und Pheromonspuren im Gleichgewicht.",
	"Mehr Richtungswechsel, weniger Bindung an Spuren.",
	"Stärkere Vorliebe für Pheromonspuren.",
]
const NATURAL_EXPLORATION_DETAIL := "Mehr Richtungswechsel. Spuren und gelernte Wege zählen weniger."
const MORPHOLOGY_DETAILS := [
	"Neue Brut: 1 Futter pro Gang, schneller und sparsamer.",
	"Neue Brut: 2 Futter pro Gang, langsamer und teurer.",
]
const SOCIAL_MORPHOLOGY_DETAILS := [
	"Neue Brut: 2 Einheiten im Sozialmagen, schneller und sparsamer.",
	"Neue Brut: 4 Einheiten im Sozialmagen, langsamer und teurer.",
]

var _board: ColonyBoard
var _statistics: Dictionary[String, Label] = {}
var _deliveries_caption: Label
var _reserve_caption: Label
var _nutrition: Label
var _food_legend: Control
var _diet_legend: Array[Control] = []
var _supply_row: HBoxContainer
var _supply_window: Label
var _supply_income: Label
var _supply_consumed: Label
var _supply_net: Label
var _supply_empty_returns: Label
var _behavior: OptionButton
var _morphology: OptionButton
var _behavior_detail: Label
var _morphology_detail: Label
var _goal: Label
var _goal_progress: ProgressBar
var _pause: Button
var _message: Label
var _map_legend: HBoxContainer
var _analysis_legend: Label


var show_food_return_badges := false


func _ready() -> void:
	var background := ColorRect.new()
	background.color = Color("#131913")
	background.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(background)
	background.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

	var margin := MarginContainer.new()
	for side: String in ["left", "right", "top", "bottom"]:
		margin.add_theme_constant_override("margin_" + side, 14)
	add_child(margin)
	margin.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

	var layout := HBoxContainer.new()
	layout.add_theme_constant_override("separation", 14)
	margin.add_child(layout)
	_build_observation(layout)
	_build_controls(layout)


func present(snapshot: Dictionary) -> void:
	_board.present(snapshot)
	var workers: Array = snapshot.get("workers", [])
	var sugar_returns := 0
	var insect_returns := 0
	for worker: Dictionary in workers:
		match worker.get("food_return_kind", ""):
			"sugar":
				sugar_returns += 1
			"insect":
				insect_returns += 1
	_statistics["workers"].text = str(workers.size())
	for statistic: String in ["reserve", "brood", "deliveries"]:
		_statistics[statistic].text = str(snapshot.get(statistic, 0))
	_present_supply(snapshot.get("supply", {}))
	var fine: bool = snapshot.get("fine_terrain", false)
	_food_legend.visible = not fine
	for item: Control in _diet_legend:
		item.visible = fine
	var has_social_crop: bool = not snapshot.get("biology", {}).is_empty()
	_nutrition.visible = fine or has_social_crop
	if _nutrition.visible:
		var returns := "Rückweg · %d mit Zucker · %d mit Insekt" % [sugar_returns, insect_returns]
		_nutrition.text = "Eiweiß an Larven: %d   |   %s" % [snapshot.get("protein_fed", 0), returns] if fine else returns

	var behavior := clampi(int(snapshot.get("behavior", 0)), 0, BEHAVIOR_DETAILS.size() - 1)
	var morphology := clampi(int(snapshot.get("morphology", 0)), 0, MORPHOLOGY_DETAILS.size() - 1)
	_behavior.select(behavior)
	_morphology.select(morphology)
	_behavior_detail.text = NATURAL_EXPLORATION_DETAIL if has_social_crop and behavior == 1 else BEHAVIOR_DETAILS[behavior]
	_morphology_detail.text = SOCIAL_MORPHOLOGY_DETAILS[morphology] if has_social_crop else MORPHOLOGY_DETAILS[morphology]
	_deliveries_caption.text = "Zucker heim" if fine else ("Heimgebracht" if has_social_crop else "Geliefert")
	_reserve_caption.text = "Zuckervorrat" if fine else "Futtervorrat"

	var duration := maxi(1, int(snapshot.get("goal_duration", snapshot.get("goal_ticks", 120))))
	var seconds := ceili(float(duration) / TICKS_PER_SECOND)
	var reached: bool = snapshot.get("goal_met", false)
	var goal_text := "Halte %d Arbeiterinnen und %d Futtervorrat für %d s."
	if snapshot.get("supply_crisis", false):
		goal_text = "Halte nach dem Versiegen %d Arbeiterinnen und %d Vorrat für %d s bei gedecktem Verbrauch."
	_goal.text = "Kolonieziel erreicht" if reached else goal_text % [
		snapshot.get("goal_workers", 18), snapshot.get("goal_reserve", 22), seconds,
	]
	_goal.add_theme_color_override("font_color", MINT if reached else INK)
	_goal_progress.max_value = duration
	_goal_progress.value = duration if reached else int(snapshot.get("goal_progress", 0))


func _present_supply(supply: Dictionary) -> void:
	_supply_row.visible = not supply.is_empty()
	if supply.is_empty():
		return
	var seconds := ceili(float(supply.get("window_ticks", 0)) / TICKS_PER_SECOND)
	var income: int = supply.get("income", 0)
	var consumed: int = supply.get("consumed", 0)
	var net := income - consumed
	_supply_window.text = "Letzte %d s" % seconds
	_supply_income.text = "Zufluss +%d" % income
	_supply_consumed.text = "Verbrauch %d" % consumed
	_supply_net.text = "Saldo %s%d" % ["+" if net > 0 else "", net]
	_supply_net.add_theme_color_override("font_color", SUPPLY_DEFICIT if net < 0 else MINT)
	_supply_empty_returns.text = "Leer zurück %d" % int(supply.get("empty_returns", 0))


func cancel_gestures() -> void:
	_board.cancel_gestures()


func reset_observation() -> void:
	_board.reset_observation()


func show_message(message: String) -> void:
	_message.text = message
	_message.visible = not message.is_empty()


func show_paused(paused: bool) -> void:
	_pause.text = "Fortsetzen" if paused else "Pause"
	_board.set_paused(paused)


func _build_observation(layout: HBoxContainer) -> void:
	var observation := VBoxContainer.new()
	observation.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	observation.add_theme_constant_override("separation", 8)
	layout.add_child(observation)

	var header := HBoxContainer.new()
	observation.add_child(header)
	var title := _label("Superorganism", 27, INK)
	title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	header.add_child(title)
	var overlay := _option(header, "AnalysisOverlay", ["Ansicht: Natur", "Pheromonspuren", "Aktivitäten", "Sozialmagen"])
	overlay.size_flags_horizontal = Control.SIZE_SHRINK_END
	overlay.item_selected.connect(_set_analysis)
	var fit := _button(header, "Gesamtansicht", func() -> void: _board.fit_world())
	fit.size_flags_horizontal = Control.SIZE_SHRINK_END

	var metrics := HBoxContainer.new()
	metrics.add_theme_constant_override("separation", 6)
	observation.add_child(metrics)
	_add_metric(metrics, "Arbeiterinnen", "workers", INK)
	_reserve_caption = _add_metric(metrics, "Futtervorrat", "reserve", ACCENT)
	_add_metric(metrics, "Brut", "brood", INK)
	_deliveries_caption = _add_metric(metrics, "Geliefert", "deliveries", MINT)
	_nutrition = _label("", 13, MUTED)
	observation.add_child(_nutrition)
	_nutrition.hide()
	_build_supply_row(observation)

	_board = ColonyBoard.new()
	_board.show_food_return_badges = show_food_return_badges
	_board.name = "ColonyBoard"
	_board.size_flags_vertical = Control.SIZE_EXPAND_FILL
	observation.add_child(_board)

	_map_legend = HBoxContainer.new()
	_map_legend.add_theme_constant_override("separation", 14)
	observation.add_child(_map_legend)
	_add_legend_item(_map_legend, "Bau", ACCENT)
	_food_legend = _add_legend_item(_map_legend, "Futter", NECTAR)
	_diet_legend = [
		_add_legend_item(_map_legend, "Nektar", NECTAR),
		_add_legend_item(_map_legend, "Honigtau", HONEYDEW),
		_add_legend_item(_map_legend, "Insekt", INSECT),
	]
	for item: Control in _diet_legend:
		item.hide()
	_add_legend_item(_map_legend, "Leere Rückkehr", EMPTY_RETURN)
	_add_legend_item(_map_legend, "Pheromonspur", MINT)
	_analysis_legend = _label("", 13, MUTED)
	observation.add_child(_analysis_legend)
	_analysis_legend.hide()


func _set_analysis(mode: int) -> void:
	_board.set_overlay(mode)
	_map_legend.visible = mode < 2
	_analysis_legend.visible = mode >= 2
	_analysis_legend.text = "Hell: Suche   Ocker: Rückweg   Türkis: Fressen oder Austausch   Grau: Ruhe" if mode == 2 else (
		"Ockerfarbene Höfe zeigen gefüllte Sozialmägen."
	)


func _build_supply_row(parent: Control) -> void:
	_supply_row = HBoxContainer.new()
	_supply_row.add_theme_constant_override("separation", 14)
	parent.add_child(_supply_row)
	_supply_window = _label("", 13, MUTED)
	_supply_income = _label("", 13, INK)
	_supply_consumed = _label("", 13, INK)
	_supply_net = _label("", 13, MINT)
	_supply_empty_returns = _label("", 13, EMPTY_RETURN)
	for label: Label in [_supply_window, _supply_income, _supply_consumed, _supply_net, _supply_empty_returns]:
		_supply_row.add_child(label)
	_supply_row.hide()


func _add_legend_item(row: HBoxContainer, title: String, color: Color) -> Control:
	var item := HBoxContainer.new()
	row.add_child(item)
	var swatch := ColorRect.new()
	swatch.color = color
	swatch.custom_minimum_size = Vector2(7, 7)
	swatch.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	swatch.mouse_filter = Control.MOUSE_FILTER_IGNORE
	item.add_child(swatch)
	item.add_child(_label(title, 13, color))
	return item


func _add_metric(row: HBoxContainer, title: String, key: String, color: Color) -> Label:
	var tile := PanelContainer.new()
	tile.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	tile.add_theme_stylebox_override("panel", _style(SURFACE, OUTLINE, 6, 9, 4))
	row.add_child(tile)
	var column := VBoxContainer.new()
	column.add_theme_constant_override("separation", 1)
	tile.add_child(column)
	var caption := _label(title, 13, MUTED)
	column.add_child(caption)

	var value := _label("0", 22, color)
	value.name = key.capitalize()
	_statistics[key] = value
	column.add_child(value)
	return caption


func _build_controls(layout: HBoxContainer) -> void:
	var panel := PanelContainer.new()
	panel.custom_minimum_size.x = 266
	panel.add_theme_stylebox_override("panel", _style(SURFACE, OUTLINE, 10, 12, 10))
	layout.add_child(panel)
	var scroll := ScrollContainer.new()
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	panel.add_child(scroll)
	var column := VBoxContainer.new()
	column.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	column.add_theme_constant_override("separation", 6)
	scroll.add_child(column)

	column.add_child(_label("Kolonieziel", 16, ACCENT))
	_goal = _label("", 15, INK, true)
	column.add_child(_goal)
	_goal_progress = ProgressBar.new()
	_goal_progress.show_percentage = false
	_goal_progress.custom_minimum_size.y = 5
	_goal_progress.add_theme_stylebox_override("background", _style(Color("#111a13"), OUTLINE, 3))
	_goal_progress.add_theme_stylebox_override("fill", _style(MINT, MINT, 3))
	column.add_child(_goal_progress)
	_message = _label("", 13, MINT, true)
	_message.hide()
	column.add_child(_message)

	column.add_child(HSeparator.new())
	column.add_child(_label("Verhalten", 15, ACCENT))
	_behavior = _option(column, "Behavior", ["Ausgewogen", "Erkunden", "Spur folgen"])
	_behavior.item_selected.connect(behavior_requested.emit)
	_behavior_detail = _label(BEHAVIOR_DETAILS[0], 13, MUTED, true)
	column.add_child(_behavior_detail)

	column.add_child(_label("Körperbau", 15, ACCENT))
	_morphology = _option(column, "Morphology", ["Leicht", "Trägerin"])
	_morphology.item_selected.connect(morphology_requested.emit)
	_morphology_detail = _label(MORPHOLOGY_DETAILS[0], 13, MUTED, true)
	column.add_child(_morphology_detail)

	column.add_child(HSeparator.new())
	var actions := GridContainer.new()
	actions.columns = 2
	actions.add_theme_constant_override("h_separation", 5)
	actions.add_theme_constant_override("v_separation", 4)
	column.add_child(actions)
	_pause = _button(actions, "Pause", pause_requested.emit)
	_button(actions, "Neu starten", new_requested.emit)
	_button(actions, "Speichern", save_requested.emit)
	_button(actions, "Laden", load_requested.emit)
	_button(column, "Techniktest", benchmark_requested.emit)
	if show_spatial_entry:
		_button(column, "Zum 3D-Bau", spatial_requested.emit)


func _option(parent: Control, node_name: String, items: Array[String]) -> OptionButton:
	var option := OptionButton.new()
	option.name = node_name
	for item: String in items:
		option.add_item(item)
	_style_button(option)
	parent.add_child(option)
	return option


func _button(parent: Control, caption: String, on_press: Callable) -> Button:
	var button := Button.new()
	button.text = caption
	_style_button(button)
	button.pressed.connect(on_press)
	parent.add_child(button)
	return button


func _style_button(button: BaseButton) -> void:
	button.custom_minimum_size.y = 40
	button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	button.add_theme_font_size_override("font_size", 14)
	button.add_theme_color_override("font_color", INK)
	button.add_theme_color_override("font_hover_color", INK)
	button.add_theme_stylebox_override("normal", _style(Color("#2c382d"), OUTLINE, 6, 8, 3))
	button.add_theme_stylebox_override("hover", _style(Color("#39483a"), Color("#647762"), 6, 8, 3))
	button.add_theme_stylebox_override("pressed", _style(Color("#415543"), MINT, 6, 8, 3))


func _style(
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


func _label(caption: String, font_size: int, color: Color, wrap: bool = false) -> Label:
	var label := Label.new()
	label.text = caption
	label.add_theme_font_size_override("font_size", font_size)
	label.add_theme_color_override("font_color", color)
	if wrap:
		label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	return label


class ColonyBoard extends Control:
	const AntPose := preload("res://src/adapters/inbound/ant_presentation.gd")
	const SoilProfileArt := preload("res://src/adapters/inbound/soil_profile_art.gd")
	const SOIL_PROFILE := preload("res://src/adapters/inbound/soil_profile.gdshader")
	const TUNNEL_RELIEF := preload("res://src/adapters/inbound/tunnel_relief.gdshader")
	const STEP_SECONDS := 0.05
	const TUNNEL := Color("#261e18")
	const FOOD := Color("#f1bd76")
	const HONEYDEW_FEEDBACK_TICKS := 22
	const EXHAUSTED := Color("#efaa92")
	const NEST := Color("#dbb477")
	const TIRED := Color("#d6906c")

	var _canvas: Node2D
	var _landscape: Node2D
	var _soil_base: ColorRect
	var _soil_details: Node2D
	var _tunnel_canvas: Node2D
	var _food_canvas: Node2D
	var _world_size := Vector2i.ONE
	var _surface := 0
	var _nest := Vector2i.ZERO
	var _sources: Array = []
	var _honeydew_cells: Dictionary[Vector2i, bool] = {}
	var _last_honeydew_drink: Dictionary[Vector2i, int] = {}
	var _workers: Array = []
	var _poses: Dictionary[int, AntPose] = {}
	var _queen: AntPose
	var _brood_items: Array = []
	var _carried_brood: Dictionary[int, String] = {}
	var _shown_tick := -1
	var _snapshot_age := STEP_SECONDS
	var _paused := false
	var _analysis := 0
	var _walkable := PackedByteArray()
	var show_food_return_badges := false
	var _soil_piles: Array = []
	var _soil_carriers: Array = []
	var _passages: Array[Rect2] = []
	var _fine_terrain := false
	var _terrain_resolution := 1
	var _field_size := Vector2i.ONE
	var _fine_passages: ImageTexture
	var _trail_texture: ImageTexture
	var _pan := Vector2.ZERO
	var _zoom := 1.0
	var _touches: Dictionary[int, Vector2] = {}
	var _mouse_dragging := false

	func _ready() -> void:
		clip_contents = true
		mouse_filter = Control.MOUSE_FILTER_STOP
		_landscape = Node2D.new()
		add_child(_landscape)
		_landscape.draw.connect(_draw_landscape)
		_soil_base = ColorRect.new()
		_soil_base.mouse_filter = Control.MOUSE_FILTER_IGNORE
		var profile := ShaderMaterial.new()
		profile.shader = SOIL_PROFILE
		_soil_base.material = profile
		add_child(_soil_base)
		_soil_details = Node2D.new()
		add_child(_soil_details)
		_soil_details.draw.connect(_draw_soil_details)
		_tunnel_canvas = Node2D.new()
		var relief := ShaderMaterial.new()
		relief.shader = TUNNEL_RELIEF
		_tunnel_canvas.material = relief
		add_child(_tunnel_canvas)
		_tunnel_canvas.draw.connect(_draw_fine_passages)
		_food_canvas = Node2D.new()
		add_child(_food_canvas)
		_food_canvas.draw.connect(_draw_sources)
		_canvas = Node2D.new()
		_canvas.texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
		add_child(_canvas)
		_canvas.draw.connect(_draw_board)
		resized.connect(_redraw_world)

	func _process(delta: float) -> void:
		if _paused or _snapshot_age >= STEP_SECONDS or (_poses.is_empty() and not _queen):
			return
		_snapshot_age = minf(STEP_SECONDS, _snapshot_age + delta)
		_canvas.queue_redraw()

	func set_paused(paused: bool) -> void:
		if paused == _paused:
			return
		_paused = paused
		if paused:
			_snapshot_age = STEP_SECONDS
			_canvas.queue_redraw()

	func set_overlay(overlay: int) -> void:
		_analysis = overlay
		_food_canvas.queue_redraw()
		_canvas.queue_redraw()

	func _redraw_world() -> void:
		var ground := _ground_rect(_world_rect())
		_soil_base.position = ground.position
		_soil_base.size = ground.size
		_landscape.queue_redraw()
		_soil_details.queue_redraw()
		_tunnel_canvas.queue_redraw()
		_food_canvas.queue_redraw()
		_canvas.queue_redraw()

	func present(snapshot: Dictionary) -> void:
		var snapshot_size: Vector2i = snapshot.get("world_size", Vector2i.ONE)
		var world_size := snapshot_size.max(Vector2i.ONE)
		var surface := clampi(int(snapshot.get("surface_y", 0)), 0, world_size.y - 1)
		_nest = snapshot.get("nest", Vector2i.ZERO)
		var sources: Array = snapshot.get("sources", [])
		if _sources != sources:
			_sources = sources.duplicate(true)
			_honeydew_cells.clear()
			for source: Dictionary in _sources:
				if source.get("kind") == "honeydew":
					_honeydew_cells[source.cell] = true
			_food_canvas.queue_redraw()
		_workers = snapshot.get("workers", [])
		_brood_items = snapshot.get("brood_items", [])
		_carried_brood.clear()
		for brood: Dictionary in _brood_items:
			var carrier_id: int = brood.get("carrier_id", -1)
			if carrier_id >= 0:
				_carried_brood[carrier_id] = brood.get("stage", "egg")
		var excavation: Dictionary = snapshot.get("excavation", {})
		_soil_piles = excavation.get("piles", [])
		_soil_carriers = excavation.get("carried_by", [])
		var walkable: PackedByteArray = snapshot.get("walkable", PackedByteArray())
		var fine: bool = snapshot.get("fine_terrain", false)
		var resolution := maxi(1, int(snapshot.get("terrain_resolution", 1)))
		var geometry_changed := _world_size != world_size or walkable != _walkable or fine != _fine_terrain or surface != _surface or resolution != _terrain_resolution
		_terrain_resolution = resolution
		_field_size = snapshot.get("field_size", world_size)
		_surface = surface
		_fine_terrain = fine
		if geometry_changed:
			_world_size = world_size
			_walkable = walkable.duplicate()
			_canvas.texture_filter = CanvasItem.TEXTURE_FILTER_LINEAR if resolution > 1 else CanvasItem.TEXTURE_FILTER_NEAREST
			_cache_passages()
			_redraw_world()
		_update_poses(snapshot, geometry_changed)
		_update_trails(snapshot.get("field", PackedFloat32Array()))
		_canvas.queue_redraw()

	func _update_poses(snapshot: Dictionary, geometry_changed: bool) -> void:
		var tick: int = snapshot.get("tick", 0)
		if tick < _shown_tick:
			reset_observation()
		if geometry_changed:
			_poses.clear()
			_queen = null
		var new_tick := tick > _shown_tick
		if new_tick and not _paused:
			_snapshot_age = 0.0
		_shown_tick = tick
		var current: Dictionary[int, AntPose] = {}
		for worker: Dictionary in _workers:
			if not worker.has("id") or not worker.has("position"):
				continue
			var id: int = worker["id"]
			var pose: AntPose = _poses.get(id)
			if pose == null or pose.position.distance_squared_to(worker["position"]) > 1.1 * _terrain_resolution * _terrain_resolution:
				pose = AntPose.new(id, worker)
			else:
				pose.advance(worker, new_tick, _terrain_resolution)
			current[id] = pose
			if pose.activity == "drink" and _honeydew_cells.has(pose.drink_source):
				_last_honeydew_drink[pose.drink_source] = tick
		_poses = current
		var queen: Variant = snapshot.get("queen")
		if queen is Dictionary and (queen.has("position") or queen.has("cell")):
			var visual: Dictionary = queen.duplicate()
			visual["position"] = Vector2(queen.get("position", queen.get("cell", _nest)))
			if _queen == null or _queen.position.distance_squared_to(visual["position"]) > 1.1 * _terrain_resolution * _terrain_resolution:
				_queen = AntPose.new(-1, visual, true)
			else:
				_queen.advance(visual, new_tick, _terrain_resolution)
		else:
			_queen = null

	func reset_observation() -> void:
		_last_honeydew_drink.clear()
		_poses.clear()
		_queen = null
		_shown_tick = -1

	func _cache_passages() -> void:
		_passages.clear()
		_fine_passages = null
		if _walkable.size() != _world_size.x * _world_size.y:
			return
		if _fine_terrain:
			_fine_passages = _micro_passage_texture() if _terrain_resolution > 1 else _smooth_passage_texture()
			return
		for y in range(_world_size.y):
			var x := 0
			while x < _world_size.x:
				if not _walkable[y * _world_size.x + x]:
					x += 1
					continue
				var start := x
				while x < _world_size.x and _walkable[y * _world_size.x + x]:
					x += 1
				_passages.append(Rect2(start, y, x - start, 1))

	func _micro_passage_texture() -> ImageTexture:
		# One pixel per simulation cell preserves excavated geometry without a 16x texture.
		var rgba := PackedByteArray()
		rgba.resize(_world_size.x * _world_size.y * 4)
		var color := TUNNEL.to_rgba32()
		for index in _walkable.size():
			if index / _world_size.x < _surface or not _walkable[index]:
				continue
			var offset := index * 4
			rgba[offset] = (color >> 24) & 255
			rgba[offset + 1] = (color >> 16) & 255
			rgba[offset + 2] = (color >> 8) & 255
			rgba[offset + 3] = 255
		return ImageTexture.create_from_image(Image.create_from_data(_world_size.x, _world_size.y, false, Image.FORMAT_RGBA8, rgba))

	func _smooth_passage_texture() -> ImageTexture:
		const SUBDIVISIONS := 4
		const OFFSETS := [-2, -1, 0, 1, 2]
		var weights: Array[PackedFloat32Array] = []
		var distance_to_center := PackedFloat32Array()
		for substep in SUBDIVISIONS:
			var fraction := (substep + 0.5) / SUBDIVISIONS - 0.5
			distance_to_center.append(absf(fraction))
			var kernel := PackedFloat32Array()
			var total := 0.0
			for offset: int in OFFSETS:
				var weight := exp(-pow((offset - fraction) / 0.76, 2.0) * 0.5)
				kernel.append(weight)
				total += weight
			for index in kernel.size():
				kernel[index] /= total
			weights.append(kernel)

		var width := _world_size.x * SUBDIVISIONS
		var height := _world_size.y * SUBDIVISIONS
		var horizontal := PackedFloat32Array()
		horizontal.resize(width * _world_size.y)
		var bounds: Array[Vector2i] = []
		bounds.resize(_world_size.y)
		for y in range(_surface, _world_size.y):
			var first := _world_size.x
			var last := -1
			for column in _world_size.x:
				if _walkable[y * _world_size.x + column]:
					first = mini(first, column)
					last = column
			if last < first:
				continue
			var left := maxi(0, (first - 2) * SUBDIVISIONS)
			var right := mini(width, (last + 3) * SUBDIVISIONS)
			bounds[y] = Vector2i(left, right)
			for x in range(left, right):
				var center := x / SUBDIVISIONS
				var kernel := weights[x % SUBDIVISIONS]
				var openness := 0.0
				for index in OFFSETS.size():
					var column: int = center + OFFSETS[index]
					if column >= 0 and column < _world_size.x:
						openness += kernel[index] * _walkable[y * _world_size.x + column]
				horizontal[y * width + x] = openness

		var pixels := TUNNEL.to_rgba32()
		var rgba := PackedByteArray()
		rgba.resize(width * height * 4)
		for y in range(maxi(0, _surface - 2) * SUBDIVISIONS, height):
			var center := y / SUBDIVISIONS
			var kernel := weights[y % SUBDIVISIONS]
			var left := width
			var right := 0
			for offset: int in OFFSETS:
				var row := center + offset
				if row >= _surface and row < _world_size.y and bounds[row].y > bounds[row].x:
					left = mini(left, bounds[row].x)
					right = maxi(right, bounds[row].y)
			for x in range(left, right):
				var openness := 0.0
				for index in OFFSETS.size():
					var row: int = center + OFFSETS[index]
					if row >= _surface and row < _world_size.y:
						openness += kernel[index] * horizontal[row * width + x]
				if openness <= 0.29:
					continue
				var alpha := smoothstep(0.29, 0.48, openness)
				if not _walkable[center * _world_size.x + x / SUBDIVISIONS]:
					# Feather the edges while keeping each solid cell's center visibly closed.
					var edge := maxf(distance_to_center[x % SUBDIVISIONS], distance_to_center[y % SUBDIVISIONS])
					alpha *= smoothstep(0.20, 0.45, edge)
				var offset := (y * width + x) * 4
				rgba[offset] = (pixels >> 24) & 255
				rgba[offset + 1] = (pixels >> 16) & 255
				rgba[offset + 2] = (pixels >> 8) & 255
				rgba[offset + 3] = roundi(alpha * 255.0)
		return ImageTexture.create_from_image(Image.create_from_data(width, height, false, Image.FORMAT_RGBA8, rgba))

	func _update_trails(field: PackedFloat32Array) -> void:
		if _field_size.x <= 0 or _field_size.y <= 0 or field.size() != _field_size.x * _field_size.y:
			_trail_texture = null
			return
		var pixels := PackedByteArray()
		pixels.resize(field.size() * 4)
		for index in range(field.size()):
			var tint := clampf(field[index], 0.0, 1.0)
			var offset := index * 4
			pixels[offset] = 98
			pixels[offset + 1] = 216
			pixels[offset + 2] = 164
			# Lift faint real deposits so they remain visible after texture filtering.
			pixels[offset + 3] = roundi(sqrt(tint) * 205.0)
		var trail := Image.create_from_data(_field_size.x, _field_size.y, false, Image.FORMAT_RGBA8, pixels)
		if _trail_texture == null or _trail_texture.get_size() != Vector2(_field_size):
			_trail_texture = ImageTexture.create_from_image(trail)
		else:
			_trail_texture.update(trail)

	func fit_world() -> void:
		_pan = Vector2.ZERO
		_zoom = 1.0
		_redraw_world()

	func _world_rect() -> Rect2:
		var usable := (size - Vector2(16, 16)).max(Vector2.ONE)
		var scale_factor := minf(usable.x / _world_size.x, usable.y / _world_size.y) * _zoom
		var extent := Vector2(_world_size) * scale_factor
		return Rect2((size - extent) * 0.5 + _pan, extent)

	func _ground_rect(rect: Rect2) -> Rect2:
		var surface_height := rect.size.y * float(_surface) / _world_size.y
		return Rect2(rect.position + Vector2(0, surface_height),
			Vector2(rect.size.x, rect.size.y - surface_height))

	func _draw_landscape() -> void:
		var rect := _world_rect()
		_landscape.draw_rect(Rect2(Vector2.ZERO, size), Color("#1a231b"))
		var sky_height := _ground_rect(rect).position.y - rect.position.y
		SoilProfileArt.draw_sky(_landscape, Rect2(rect.position, Vector2(rect.size.x, sky_height)))

	func _draw_soil_details() -> void:
		var rect := _world_rect()
		var cell_size := rect.size.x / _world_size.x
		SoilProfileArt.draw_details(_soil_details, _ground_rect(rect), cell_size * _terrain_resolution, Rect2(Vector2.ZERO, size))
		for passage: Rect2 in _passages:
			var bounds := Rect2(rect.position + passage.position * cell_size, passage.size * cell_size)
			_soil_details.draw_rect(bounds, Color("#3f2a21"))
			_soil_details.draw_rect(bounds.grow(-cell_size * 0.07), TUNNEL)
		_soil_details.draw_rect(rect, Color("#98ab93"), false, 1.0)

	func _draw_fine_passages() -> void:
		if _fine_passages:
			_tunnel_canvas.draw_texture_rect(_fine_passages, _world_rect(), false)

	func _draw_board() -> void:
		var rect := _world_rect()
		var cell_size := rect.size.x / _world_size.x
		if _trail_texture and _analysis in [0, 1]:
			var tint := Color(1.0, 1.0, 1.0, 0.62 if _analysis == 0 else 1.0)
			_canvas.draw_texture_rect(_trail_texture, rect, false, tint)
		_draw_resources(rect, cell_size)
		_draw_brood(rect, cell_size)
		_draw_honeydew_feedback(rect, cell_size)
		_draw_workers(rect, cell_size)

	func _draw_resources(rect: Rect2, cell_size: float) -> void:
		var nest_center := _cell_center(_nest, rect, cell_size)
		var nest_radius := clampf(cell_size * _terrain_resolution * 0.58, 6.0, 18.0)
		_canvas.draw_circle(nest_center, nest_radius, Color("#574533"), true, -1.0, true)
		_canvas.draw_arc(nest_center, nest_radius, 0, TAU, 20, NEST, 1.5, true)
		_canvas.draw_circle(nest_center, nest_radius * 0.29, NEST, true, -1.0, true)
		for pile: Dictionary in _soil_piles:
			_draw_loose_soil(_cell_center(pile.cell, rect, cell_size), cell_size * _terrain_resolution, pile.units)

	func _draw_loose_soil(center: Vector2, cell_size: float, units: int) -> void:
		var grain := maxf(1.0, cell_size * 0.075)
		var base := center + Vector2(0, cell_size * 0.30)
		for index in mini(units, 6):
			var row := index / 3
			var offset := Vector2((float(index % 3) - 1.0 + float(row) * 0.37) * 1.58, -float(row) * 0.87)
			var point := base + offset * grain
			var height := grain * (0.70 + float(index % 4) * 0.17)
			var ridge := point + Vector2(-grain * 0.22, -height)
			var left := point + Vector2(-grain, grain * 0.18)
			var right := point + Vector2(grain * 0.90, grain * 0.32)
			var shoulder := point + Vector2(grain * 0.62, -height * 0.58)
			_canvas.draw_colored_polygon(PackedVector2Array([left, ridge, shoulder, right]), Color("#836047"))
			_canvas.draw_colored_polygon(PackedVector2Array([left, ridge, shoulder, point]), Color("#aa825d"))

	func _draw_sources() -> void:
		var rect := _world_rect()
		var cell_size := rect.size.x / _world_size.x
		for source: Dictionary in _sources:
			_draw_source(source, rect, cell_size)

	func _source_scale(cell_size: float) -> float:
		return clampf(cell_size * _terrain_resolution * (0.096 if _fine_terrain else 0.078), 0.80, 4.2)

	func _source_ground(cell: Vector2i, rect: Rect2, cell_size: float) -> Vector2:
		return _cell_center(cell, rect, cell_size) - Vector2(0, cell_size * _terrain_resolution * 0.45)

	func _honeydew_droplet(cell: Vector2i, rect: Rect2, cell_size: float) -> Vector2:
		return _source_ground(cell, rect, cell_size) + FoodSourceArt.HONEYDEW_DROPLET * _source_scale(cell_size)

	func _draw_honeydew_feedback(rect: Rect2, cell_size: float) -> void:
		for cell: Vector2i in _honeydew_cells:
			var age: int = _shown_tick - _last_honeydew_drink.get(cell, -HONEYDEW_FEEDBACK_TICKS)
			if age >= HONEYDEW_FEEDBACK_TICKS:
				continue
			var fade := 1.0 - float(age) / HONEYDEW_FEEDBACK_TICKS
			var highlight := HONEYDEW
			highlight.a = fade * 0.78
			var radius := maxf(3.7, _source_scale(cell_size) * 2.9) + (1.0 - fade) * 2.4
			var target := _honeydew_droplet(cell, rect, cell_size)
			_canvas.draw_arc(target, radius, 0.0, TAU, 20, highlight, 1.3, true)

	func _draw_source(source: Dictionary, rect: Rect2, cell_size: float) -> void:
		var kind := str(source.get("kind", ""))
		var stock: int = source.get("stock", 0)
		var finite: bool = source.get("finite", false)
		var initial_stock: int = source.get("initial_stock", stock)
		var exhausted := finite and stock == 0
		var fullness := clampf(float(stock) / maxi(1, initial_stock), 0.0, 1.0)
		var art_scale := _source_scale(cell_size)
		var ground := _source_ground(source.get("cell", Vector2i.ZERO), rect, cell_size)
		if not Rect2(Vector2.ZERO, size).grow(art_scale * 24.0).has_point(ground):
			return
		FoodSourceArt.draw(_food_canvas, ground, art_scale, kind, fullness)

		# Detailed values are available in analysis views and on close inspection.
		if _fine_terrain and _analysis == 0 and cell_size * _terrain_resolution < 27.0 and not exhausted:
			return
		var caption := "Leer" if exhausted else str(stock)
		if cell_size * _terrain_resolution >= 27.0 and _fine_terrain:
			var names := {"nectar": "Nektar", "honeydew": "Honigtau", "insect": "Insekt"}
			caption = "%d/%d" % [stock, initial_stock] if finite else str(stock)
			if exhausted:
				caption = "Erschöpft"
			if names.has(kind):
				caption = "%s · %s" % [names[kind], caption]
		var font := ThemeDB.fallback_font
		var text_width := font.get_string_size(caption, HORIZONTAL_ALIGNMENT_LEFT, -1.0, 13).x
		var art_height := 9.0 if kind == "insect" else 23.0
		var label_top := ground - Vector2(text_width * 0.5, art_scale * art_height + 19.0)
		label_top.x = clampf(label_top.x, 5.0, maxf(5.0, size.x - text_width - 5.0))
		if label_top.y < 3.0:
			label_top.y = minf(ground.y + maxf(9.0, cell_size * 0.43), size.y - 18.0)
		if Rect2(Vector2.ZERO, size).has_point(ground):
			_food_canvas.draw_rect(Rect2(label_top - Vector2(3, 1), Vector2(text_width + 6, 18)), TUNNEL)
			_food_canvas.draw_string(font, label_top + Vector2(0, 12), caption, HORIZONTAL_ALIGNMENT_LEFT,
				-1.0, 13, EXHAUSTED if exhausted else Color("#fff0ce"))

	func _draw_workers(rect: Rect2, cell_size: float) -> void:
		var radius := clampf(cell_size * _terrain_resolution * 0.18, 2.1, 6.5)
		var ant_cell_size := maxf(cell_size * _terrain_resolution, 8.0) if _fine_terrain else cell_size * _terrain_resolution
		var empty_returns := PackedVector2Array()
		var sugar_returns := PackedVector2Array()
		var insect_returns := PackedVector2Array()
		var blend := clampf(_snapshot_age / STEP_SECONDS, 0.0, 1.0)
		var visual_time := (float(_shown_tick - 1) + blend) * STEP_SECONDS
		var visible_bounds := Rect2(Vector2.ZERO, size).grow(maxf(ant_cell_size, 12.0))
		_draw_food_transfers(rect, cell_size, blend)
		if _queen != null:
			var location := _cell_center(_queen.sample_position(blend), rect, cell_size)
			if visible_bounds.has_point(location):
				_queen.draw(_canvas, location, ant_cell_size, _queen.facing_at(blend), blend, visual_time, _analysis)
		for worker: Dictionary in _workers:
			var pose: AntPose = _poses.get(int(worker.get("id", -1)))
			if pose != null:
				var location := _display_center(pose, rect, cell_size, blend)
				var facing := pose.facing_at(blend)
				if pose.activity == "drink":
					var cell := pose.drink_source
					if _honeydew_cells.has(cell):
						var droplet := _honeydew_droplet(cell, rect, cell_size)
						var towards := location.direction_to(droplet)
						var contact := droplet - towards * pose.body_scale(ant_cell_size) * AntPose.MOUTH_OFFSET
						var progress := lerpf(pose.previous_drink_progress, pose.drink_progress, blend)
						var reach := smoothstep(0.0, 0.24, progress) * (1.0 - smoothstep(0.76, 1.0, progress))
						location = location.lerp(contact, reach)
						facing = lerp_angle(facing, towards.angle(), reach)
				if visible_bounds.has_point(location):
					pose.draw(_canvas, location, ant_cell_size, facing, blend, visual_time, _analysis,
						_carried_brood.get(pose.worker_id, ""), _soil_carriers.has(pose.worker_id))
					if show_food_return_badges:
						match pose.food_return_kind:
							"sugar":
								sugar_returns.append(location)
							"insect":
								insect_returns.append(location)
				continue
			var center := _cell_center(worker.get("cell", Vector2i.ZERO), rect, cell_size)
			if not visible_bounds.has_point(center):
				continue
			if worker.get("empty_return", false):
				empty_returns.append(center)
				continue
			var carrying: bool = worker.get("cargo", 0) > 0
			var tired: bool = worker.get("energy", 1.0) < 0.25
			var color := FOOD if carrying else (TIRED if tired else Color("#eedac0"))
			var body_radius := radius * (1.25 if worker.get("morphology", 0) == 1 else 1.0)
			_canvas.draw_circle(center, body_radius + 1.0, TUNNEL, true, -1.0, true)
			_canvas.draw_circle(center, body_radius, color, true, -1.0, true)
		var empty_radius := maxf(3.4, radius + 0.8)
		for center: Vector2 in empty_returns:
			_canvas.draw_circle(center, empty_radius + 1.0, TUNNEL, true, -1.0, true)
			_canvas.draw_arc(center, empty_radius, 0, TAU, 16, EMPTY_RETURN, 1.7, true)
		for center: Vector2 in sugar_returns:
			_draw_food_return_badge(center, ant_cell_size, false)
		for center: Vector2 in insect_returns:
			_draw_food_return_badge(center, ant_cell_size, true)

	func _draw_food_return_badge(location: Vector2, cell_size: float, insect: bool) -> void:
		var tint := Color("#ffaf96") if insect else Color("#ffdb83")
		var center := location - Vector2(0, maxf(12.0, cell_size * 0.37 + 7.0))
		_canvas.draw_line(center + Vector2(0, 5.0),
			location - Vector2(0, maxf(2.8, cell_size * 0.25)), tint, 1.3, true)
		_canvas.draw_circle(center, 7.2, Color("#24221b"), true, -1.0, true)
		_canvas.draw_circle(center, 6.4, tint, false, 1.25, true)
		if insect:
			_canvas.draw_colored_polygon(PackedVector2Array([
				center + Vector2(-3.5, 1.0), center + Vector2(-1.0, -2.8), center + Vector2(3.7, -1.3),
				center + Vector2(2.2, 1.8), center + Vector2(-0.5, 3.2),
			]), tint)
			_canvas.draw_line(center + Vector2(0.0, -1.8), center + Vector2(1.6, 1.4),
				Color("#59352c"), 1.2, true)
		else:
			_canvas.draw_colored_polygon(PackedVector2Array([
				center + Vector2(0.0, -4.0), center + Vector2(-2.6, 0.3), center + Vector2(2.6, 0.3),
			]), tint)
			_canvas.draw_circle(center + Vector2(0, 1.0), 2.7, tint, true, -1.0, true)

	func _sharing_partner(pose: AntPose) -> AntPose:
		if pose.activity != "share" or pose.partner_id < 0:
			return null
		var other: AntPose = _poses.get(pose.partner_id)
		return other if other != null and other.activity == "share" and other.partner_id == pose.worker_id else null

	func _display_center(pose: AntPose, rect: Rect2, cell_size: float, blend: float) -> Vector2:
		var position := pose.sample_position(blend)
		var other := _sharing_partner(pose)
		if other != null:
			var distance := position.distance_to(other.sample_position(blend))
			var separation := maxf(0.0, (0.67 * _terrain_resolution - distance) * 0.5)
			position -= Vector2.from_angle(pose.angle) * separation
		return _cell_center(position, rect, cell_size)

	func _draw_food_transfers(rect: Rect2, cell_size: float, blend: float) -> void:
		var bounds := Rect2(Vector2.ZERO, size).grow(cell_size)
		for id: int in _poses:
			var pose := _poses[id]
			if pose.partner_id <= id:
				continue
			var other := _sharing_partner(pose)
			if other == null:
				continue
			var start := _display_center(pose, rect, cell_size, blend)
			var end := _display_center(other, rect, cell_size, blend)
			if not bounds.has_point(start) and not bounds.has_point(end):
				continue
			start += Vector2.from_angle(pose.angle) * cell_size * _terrain_resolution * 0.28 * pose.shape
			end += Vector2.from_angle(other.angle) * cell_size * _terrain_resolution * 0.28 * other.shape
			if _analysis >= 2:
				_canvas.draw_line(start, end, MINT, maxf(1.2, cell_size * 0.035), true)
				_canvas.draw_circle(start.lerp(end, 0.5), maxf(1.1, cell_size * 0.044), MINT)
			else:
				_canvas.draw_circle(start.lerp(end, 0.5), maxf(0.8, cell_size * 0.028), FOOD, true, -1.0, true)

	func _draw_brood(rect: Rect2, cell_size: float) -> void:
		for brood: Dictionary in _brood_items:
			if brood.get("carrier_id", -1) >= 0:
				continue
			var position := Vector2(brood.get("position", brood.get("cell", _nest)))
			var center := _cell_center(position, rect, cell_size)
			var stage := str(brood.get("stage", "egg"))
			var display_size := maxf(cell_size * _terrain_resolution, 8.0) if _fine_terrain else cell_size * _terrain_resolution
			var radius := AntPose.brood_radius(display_size, stage)
			AntPose.draw_brood_item(_canvas, center, radius, stage)
			if brood.get("status") == "feeding":
				_canvas.draw_arc(center, radius * 1.45, 0, TAU, 14, MINT, 1.0, true)
			elif _fine_terrain and _analysis == 2 and brood.get("status") == "hungry":
				_canvas.draw_arc(center, radius * 1.45, 0, TAU, 14, INSECT, 1.0, true)

	func _cell_center(cell: Vector2, rect: Rect2, cell_size: float) -> Vector2:
		return rect.position + (Vector2(cell) + Vector2.ONE * 0.5) * cell_size

	func _gui_input(event: InputEvent) -> void:
		if event is InputEventScreenTouch:
			if event.pressed and not event.canceled:
				if _touches.size() < 2:
					_touches[event.index] = event.position
			else:
				_touches.erase(event.index)
			accept_event()
		elif event is InputEventScreenDrag:
			_drag_touch(event)
			accept_event()
		elif event.device != InputEvent.DEVICE_ID_EMULATION and event is InputEventMouseButton:
			_mouse_button(event)
		elif event.device != InputEvent.DEVICE_ID_EMULATION and event is InputEventMouseMotion:
			if _mouse_dragging:
				_pan += event.relative
				_redraw_world()
				accept_event()

	func _drag_touch(event: InputEventScreenDrag) -> void:
		if not _touches.has(event.index):
			return
		var previous := _touches[event.index]
		_touches[event.index] = event.position
		if _touches.size() == 1:
			_pan += event.position - previous
			_redraw_world()
			return
		for index: int in _touches:
			if index == event.index:
				continue
			var other := _touches[index]
			var distance := previous.distance_to(other)
			if distance > 0.0:
				_zoom_between(
					(previous + other) * 0.5, (event.position + other) * 0.5,
					event.position.distance_to(other) / distance
				)

	func _mouse_button(event: InputEventMouseButton) -> void:
		match event.button_index:
			MOUSE_BUTTON_LEFT:
				_mouse_dragging = event.pressed
				accept_event()
			MOUSE_BUTTON_WHEEL_UP, MOUSE_BUTTON_WHEEL_DOWN:
				if event.pressed:
					var factor := 1.2 if event.button_index == MOUSE_BUTTON_WHEEL_UP else 1.0 / 1.2
					_zoom_between(event.position, event.position, factor)
					accept_event()

	func _zoom_between(origin: Vector2, destination: Vector2, factor: float) -> void:
		var next_zoom := clampf(_zoom * factor, 1.0, 12.0)
		var relative := origin - size * 0.5 - _pan
		_pan += destination - origin + relative * (1.0 - next_zoom / _zoom)
		_zoom = next_zoom
		_redraw_world()

	func cancel_gestures() -> void:
		_touches.clear()
		_mouse_dragging = false
