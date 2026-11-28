extends Control

signal run_requested(population: int, seed: int, render_only: bool)
signal framing_changed

const BACKGROUND := Color("#131512")
const PANEL := Color("#1c211b")
const BORDER := Color("#465144")
const TEXT := Color("#eee9da")
const MUTED := Color("#b9bdb0")
const ACCENT := Color("#efc986")
const PANEL_WIDTH := 252

var _board: WorldBoard
var _population_input: LineEdit
var _seed_input: LineEdit
var _render_only: CheckBox
var _run_button: Button
var _metrics: Label


func _ready() -> void:
	var background := ColorRect.new()
	background.color = BACKGROUND
	background.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(background)
	background.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

	var margin := MarginContainer.new()
	for side: String in ["left", "right", "top", "bottom"]:
		margin.add_theme_constant_override("margin_" + side, 16)
	add_child(margin)
	margin.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

	var layout := HBoxContainer.new()
	layout.add_theme_constant_override("separation", 16)
	margin.add_child(layout)

	_board = WorldBoard.new()
	_board.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_board.framing_changed.connect(framing_changed.emit)
	layout.add_child(_board)
	_build_panel(layout)


func present(positions: PackedVector2Array, pheromones: PackedFloat32Array, grid_size: int) -> void:
	_board.present(positions, pheromones, grid_size)


func show_metrics(summary: String) -> void:
	_metrics.text = summary


func cancel_gestures() -> void:
	_board.cancel_gestures()


func fit_world() -> void:
	_board.fit_world(false)


func visible_count() -> int:
	return _board.visible_count()


func _build_panel(layout: HBoxContainer) -> void:
	var panel := PanelContainer.new()
	panel.custom_minimum_size.x = PANEL_WIDTH
	panel.add_theme_stylebox_override("panel", _panel_style())
	layout.add_child(panel)

	var scroll := ScrollContainer.new()
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	scroll.vertical_scroll_mode = ScrollContainer.SCROLL_MODE_AUTO
	panel.add_child(scroll)

	var column := VBoxContainer.new()
	column.add_theme_constant_override("separation", 10)
	column.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	scroll.add_child(column)

	var title := _label("Superorganism", 25, TEXT)
	column.add_child(title)

	var form := GridContainer.new()
	form.columns = 2
	form.add_theme_constant_override("h_separation", 12)
	form.add_theme_constant_override("v_separation", 8)
	column.add_child(form)

	form.add_child(_label("Ameisen", 16, MUTED))
	_population_input = _number_field("100", 5, "1 bis 10.000")
	form.add_child(_population_input)

	form.add_child(_label("Seed", 16, MUTED))
	_seed_input = _number_field("42", 18, "Ganzzahliger Startwert")
	form.add_child(_seed_input)

	_render_only = CheckBox.new()
	_render_only.text = "Nur Darstellung"
	_render_only.add_theme_color_override("font_color", TEXT)
	_render_only.custom_minimum_size.y = 40
	column.add_child(_render_only)

	var actions := HBoxContainer.new()
	actions.add_theme_constant_override("separation", 8)
	column.add_child(actions)

	_run_button = Button.new()
	_run_button.text = "Start"
	_run_button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_run_button.add_theme_color_override("font_color", ACCENT)
	_run_button.custom_minimum_size.y = 40
	_run_button.pressed.connect(_request_run)
	actions.add_child(_run_button)

	var fit_button := Button.new()
	fit_button.text = "Gesamtansicht"
	fit_button.custom_minimum_size.y = 40
	fit_button.pressed.connect(_board.fit_world)
	actions.add_child(fit_button)

	column.add_child(HSeparator.new())
	_metrics = _label("", 16, TEXT)
	_metrics.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	column.add_child(_metrics)


func _panel_style() -> StyleBoxFlat:
	var style := StyleBoxFlat.new()
	style.bg_color = PANEL
	style.border_color = BORDER
	style.set_border_width_all(1)
	style.set_corner_radius_all(8)
	style.content_margin_left = 14
	style.content_margin_right = 14
	style.content_margin_top = 12
	style.content_margin_bottom = 12
	return style


func _label(caption: String, font_size: int, color: Color) -> Label:
	var label := Label.new()
	label.text = caption
	label.add_theme_font_size_override("font_size", font_size)
	label.add_theme_color_override("font_color", color)
	return label


func _number_field(initial_value: String, max_length: int, hint: String) -> LineEdit:
	var field := LineEdit.new()
	field.text = initial_value
	field.max_length = max_length
	field.tooltip_text = hint
	field.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	field.custom_minimum_size.y = 38
	field.text_changed.connect(_validate_inputs)
	field.text_submitted.connect(_submit_input)
	return field


func _validate_inputs(_new_text: String) -> void:
	var population_text := _population_input.text.strip_edges()
	var population := population_text.to_int()
	_run_button.disabled = (
		not population_text.is_valid_int()
		or population < 1
		or population > 10000
		or not _seed_input.text.strip_edges().is_valid_int()
	)


func _submit_input(_text: String) -> void:
	_request_run()


func _request_run() -> void:
	if not _run_button.disabled:
		run_requested.emit(
			_population_input.text.to_int(), _seed_input.text.to_int(), _render_only.button_pressed
		)


class WorldBoard extends Control:
	signal framing_changed

	const FRAME_BACKGROUND := Color("#101610")
	const WORLD_BACKGROUND := Color("#211d17")
	const WORLD_BORDER := Color("#82937a")
	const MARKER := Color("#fbe0a3")
	const MARKER_RADIUS := 1.5
	const DARK_SOIL := Vector3(33, 29, 23)
	const PHEROMONE_TINT := Vector3(24, 128, 106)
	const MAX_ZOOM := 8.0

	var _positions := PackedVector2Array()
	var _canvas: Node2D
	var _field_texture: ImageTexture
	var _grid_size := 1
	var _pan := Vector2.ZERO
	var _zoom := 1.0
	var _touches: Dictionary = {}
	var _mouse_dragging := false
	var _has_drawn := false

	func _ready() -> void:
		clip_contents = true
		mouse_filter = Control.MOUSE_FILTER_STOP
		texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
		_canvas = Node2D.new()
		_canvas.draw.connect(_draw_world)
		add_child(_canvas)
		resized.connect(_on_resized)

	func present(
		positions: PackedVector2Array, pheromones: PackedFloat32Array, grid_size: int
	) -> void:
		_positions = positions
		_grid_size = grid_size
		var pixels := PackedByteArray()
		pixels.resize(pheromones.size() * 3)
		for index in pheromones.size():
			var strength := pheromones[index] / (1.0 + pheromones[index])
			var color := DARK_SOIL + PHEROMONE_TINT * strength
			var offset := index * 3
			pixels[offset] = int(color.x)
			pixels[offset + 1] = int(color.y)
			pixels[offset + 2] = int(color.z)

		var field_image := Image.create_from_data(grid_size, grid_size, false, Image.FORMAT_RGB8, pixels)
		if _field_texture == null or _field_texture.get_width() != grid_size:
			_field_texture = ImageTexture.create_from_image(field_image)
		else:
			_field_texture.update(field_image)
		_canvas.queue_redraw()

	func fit_world(report_change: bool = true) -> void:
		_apply_camera(Vector2.ZERO, 1.0, report_change)

	func visible_count() -> int:
		var count := 0
		var cell_to_canvas := _cell_transform(_world_rect())
		var visible_bounds := _visible_bounds()
		for cell: Vector2 in _positions:
			if visible_bounds.has_point(cell_to_canvas * cell):
				count += 1
		return count

	func _world_rect() -> Rect2:
		var extent := maxf(1.0, minf(size.x, size.y) - 34.0) * _zoom
		var bounds := Vector2(extent, extent)
		return Rect2((size - bounds) * 0.5 + _pan, bounds)

	func _cell_transform(world_rect: Rect2) -> Transform2D:
		var scale_factor := world_rect.size.x / float(_grid_size)
		var cell_origin := world_rect.position + Vector2.ONE * (0.5 * scale_factor)
		return Transform2D(Vector2(scale_factor, 0), Vector2(0, scale_factor), cell_origin)

	func _visible_bounds() -> Rect2:
		return Rect2(Vector2.ZERO, size).grow(MARKER_RADIUS)

	func _draw_world() -> void:
		_has_drawn = size.x > 0.0 and size.y > 0.0
		_canvas.draw_rect(Rect2(Vector2.ZERO, size), FRAME_BACKGROUND)
		var world_rect := _world_rect()
		if _field_texture:
			_canvas.draw_texture_rect(_field_texture, world_rect, false)
		else:
			_canvas.draw_rect(world_rect, WORLD_BACKGROUND)
		_canvas.draw_rect(world_rect, WORLD_BORDER, false, 1.5)

		var markers := PackedVector2Array()
		var cell_to_canvas := _cell_transform(world_rect)
		var visible_bounds := _visible_bounds()
		var marker_offset := Vector2(MARKER_RADIUS, 0.0)
		for cell: Vector2 in _positions:
			var center := cell_to_canvas * cell
			if visible_bounds.has_point(center):
				markers.append(center - marker_offset)
				markers.append(center + marker_offset)
		if not markers.is_empty():
			_canvas.draw_multiline(markers, MARKER, MARKER_RADIUS * 2.0)

	func _on_resized() -> void:
		_canvas.queue_redraw()
		if _has_drawn:
			framing_changed.emit()

	func _gui_input(event: InputEvent) -> void:
		if event is InputEventScreenTouch:
			_update_touch(event)
			accept_event()
		elif event is InputEventScreenDrag:
			_drag_touch(event)
			accept_event()
		elif event.device != InputEvent.DEVICE_ID_EMULATION and event is InputEventMouseButton:
			_update_mouse(event)
		elif event.device != InputEvent.DEVICE_ID_EMULATION and event is InputEventMouseMotion:
			if _mouse_dragging:
				_apply_camera(_pan + event.relative, _zoom)
				accept_event()

	func _update_touch(event: InputEventScreenTouch) -> void:
		if event.pressed and not event.canceled:
			if _touches.size() < 2:
				_touches[event.index] = event.position
		else:
			_touches.erase(event.index)

	func _drag_touch(event: InputEventScreenDrag) -> void:
		if not _touches.has(event.index):
			return
		var previous: Vector2 = _touches[event.index]
		_touches[event.index] = event.position
		if _touches.size() == 1:
			_apply_camera(_pan + event.position - previous, _zoom)
			return

		for index: int in _touches:
			if index != event.index:
				var other: Vector2 = _touches[index]
				var previous_distance := previous.distance_to(other)
				if previous_distance > 0.0:
					var ratio := event.position.distance_to(other) / previous_distance
					_zoom_between((previous + other) * 0.5, (event.position + other) * 0.5, ratio)
				return

	func _update_mouse(event: InputEventMouseButton) -> void:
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
		var new_zoom := clampf(_zoom * factor, 1.0, MAX_ZOOM)
		var relative := origin - size * 0.5 - _pan
		var new_pan := _pan + destination - origin + relative * (1.0 - new_zoom / _zoom)
		_apply_camera(new_pan, new_zoom)

	func _apply_camera(pan: Vector2, zoom: float, report_change: bool = true) -> void:
		if _pan.is_equal_approx(pan) and is_equal_approx(_zoom, zoom):
			return
		_pan = pan
		_zoom = zoom
		_canvas.queue_redraw()
		if report_change:
			framing_changed.emit()

	func cancel_gestures() -> void:
		_touches.clear()
		_mouse_dragging = false
