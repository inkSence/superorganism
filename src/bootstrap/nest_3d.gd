extends Control

signal legacy_requested

const Session = preload("res://src/application/nest_3d_session.gd")
const SaveFile = preload("res://src/adapters/outbound/colony_save_file.gd")
const Clock = preload("res://src/application/simulation_clock.gd")
const ForegroundState = preload("res://src/adapters/inbound/foreground_state.gd")
const ColonyMetric = preload("res://src/adapters/inbound/colony_metric.gd")
const MapLegend = preload("res://src/adapters/inbound/map_legend.gd")
const NestScene = preload("res://src/adapters/inbound/nest_3d/nest_scene.gd")
const TRAIL_REFRESH_TICKS := 4

var _session: Session
var _clock := Clock.new()
var _foreground: ForegroundState
var _scene: NestScene
var _panel: VBoxContainer
var _workers_metric: ColonyMetric
var _sugar_metric: ColonyMetric
var _brood_metric: ColonyMetric
var _protein_metric: ColonyMetric
var _sharing_metric: ColonyMetric
var _hatched_metric: ColonyMetric
var _feedback: Label
var _legacy_cut: VBoxContainer
var _slice: HSlider
var _pause: Button
var _dig: Button
var _behavior: OptionButton
var _body: OptionButton
var _trails: CheckButton
var _paused := false
var _active := true
var _last_time := 0
var _last_trail_tick := -TRAIL_REFRESH_TICKS


func _ready() -> void:
	_session = Session.new(SaveFile.new("user://colony-3d.save"))
	_foreground = ForegroundState.new()
	add_child(_foreground)
	_foreground.changed.connect(_reset_time)
	_build_ui()
	_refresh(true)
	_reset_time(true)


func activate(enabled: bool) -> void:
	_active = enabled
	visible = enabled
	set_process(enabled)
	_reset_time(enabled)


func _reset_time(active: bool) -> void:
	_last_time = Time.get_ticks_usec()
	if not active:
		_scene.cancel_gestures()


func _process(delta: float) -> void:
	var now := Time.get_ticks_usec()
	var seconds := (now - _last_time) / 1000000.0
	_last_time = now
	var running := _foreground.active and _active and not _paused
	if running and _clock.advance(seconds, _session.step) > 0:
		_refresh()
	_scene.animate(delta, running)


func _refresh(reset: bool = false) -> void:
	if reset:
		_clock = Clock.new()
		_scene.reset()
	var geometry := _session.read_geometry(_scene.revision)
	if geometry.revision != _scene.revision:
		_slice.max_value = geometry.size.z - 1
		_scene.present_geometry(geometry)
		_legacy_cut.visible = not _scene.is_shallow()
	var view := _session.read_view()
	_scene.present(view)
	if reset or (_trails.button_pressed and view.tick - _last_trail_tick >= TRAIL_REFRESH_TICKS):
		_scene.present_trails(_session.read_trails())
		_last_trail_tick = view.tick
	_workers_metric.value.text = str(view.workers.size())
	_sugar_metric.value.text = str(view.nursery.sugar)
	_brood_metric.value.text = str(view.nursery.stages.size())
	_protein_metric.value.text = str(view.nursery.protein)
	_sharing_metric.value.text = str(view.shared)
	_hatched_metric.value.text = str(view.nursery.grown)
	_dig.disabled = view.opened == view.shaft
	if _dig.disabled:
		_dig.text = "Schacht offen · Erde %d" % view.loose
	elif view.mark.x >= 0:
		_dig.text = "Grabung stoppen (%d/%d)" % [view.opened, view.shaft]
	else:
		_dig.text = "Schacht graben (%d/%d)" % [view.opened, view.shaft]
	_dig.set_pressed_no_signal(view.mark.x >= 0)
	_behavior.select(view.behavior)
	_body.select(view.morphology)
	if reset:
		_reset_time(_foreground.active)


func _build_ui() -> void:
	var layout := HBoxContainer.new()
	layout.add_theme_constant_override("separation", 0)
	add_child(layout)
	layout.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	var observation := VBoxContainer.new()
	observation.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	observation.add_theme_constant_override("separation", 0)
	layout.add_child(observation)
	_build_metrics(observation)
	_scene = NestScene.new()
	_scene.size_flags_vertical = Control.SIZE_EXPAND_FILL
	observation.add_child(_scene)
	_build_map_legend(observation)

	var frame := PanelContainer.new()
	frame.custom_minimum_size.x = 222.0
	var background := StyleBoxFlat.new()
	background.bg_color = Color("#222b28")
	frame.add_theme_stylebox_override("panel", background)
	layout.add_child(frame)
	var scroll := ScrollContainer.new()
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	frame.add_child(scroll)
	var margins := MarginContainer.new()
	margins.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	for side: String in ["top", "right", "bottom", "left"]:
		margins.add_theme_constant_override("margin_" + side, 10)
	scroll.add_child(margins)
	_panel = VBoxContainer.new()
	_panel.add_theme_constant_override("separation", 4)
	margins.add_child(_panel)

	var title := _label("Superorganism")
	title.add_theme_font_size_override("font_size", 23)
	_dig = _button("Schacht graben", Callable())
	_dig.toggle_mode = true
	_dig.toggled.connect(_mark_shaft)
	var presets := HBoxContainer.new()
	_panel.add_child(presets)
	_button("Bau", _scene.overview, presets)
	_button("Schacht", _focus_shaft, presets)
	_button("Brut", _focus_nursery, presets)
	_legacy_cut = VBoxContainer.new()
	_panel.add_child(_legacy_cut)
	var cut_label := Label.new()
	cut_label.text = "Schnitttiefe · alter Bau"
	_legacy_cut.add_child(cut_label)
	_slice = HSlider.new()
	_slice.custom_minimum_size.y = 27.0
	_slice.min_value = 0
	_slice.max_value = 17
	_slice.step = 1
	_legacy_cut.add_child(_slice)
	_slice.value_changed.connect(func(value: float) -> void: _scene.set_slice(roundi(value)))
	_scene.slice_changed.connect(func(value: int) -> void: _slice.set_value_no_signal(value))
	_behavior = _option(["Verhalten · Ausgewogen", "Verhalten · Erkundung", "Verhalten · Spurtreue"], _session.set_behavior)
	_body = _option(["Nachwuchs · Leichtbau", "Nachwuchs · Trägerinnen"], _session.set_morphology)

	var save := HBoxContainer.new()
	_panel.add_child(save)
	_button("Speichern", _save, save)
	_button("Laden", _load, save)
	var time_controls := HBoxContainer.new()
	_panel.add_child(time_controls)
	_pause = _button("Pause", _toggle_pause, time_controls)
	_button("Neustart", _restart, time_controls)
	_button("Zur 2D-Kolonie", legacy_requested.emit)
	_feedback = _label("Ziehen verschiebt den Schnitt.\nMausrad oder Pinch zoomt.")
	_feedback.add_theme_color_override("font_color", Color("#adbfaf"))


func _focus_shaft() -> void:
	_scene.focus_at(_session.read_view().shaft_base, 7.4, 0.9)


func _focus_nursery() -> void:
	_scene.focus_at(_session.read_view().nursery_cell, 4.3, 0.7)


func _mark_shaft(marked: bool) -> void:
	_session.set_marked(marked)
	if marked:
		_focus_shaft()
	_refresh()


func _toggle_trails(enabled: bool) -> void:
	_scene.show_trails(enabled)
	if enabled:
		_scene.present_trails(_session.read_trails())


func _toggle_pause() -> void:
	_paused = not _paused
	_pause.text = "Weiter" if _paused else "Pause"


func _restart() -> void:
	_session.start()
	if _paused:
		_toggle_pause()
	_refresh(true)
	_scene.overview()
	_feedback.text = "Neuer 3D-Bau gestartet."


func _save() -> void:
	var error := _session.save()
	if error != OK:
		_feedback.text = "Speichern fehlgeschlagen."
	elif OS.has_feature("web") and not OS.is_userfs_persistent():
		_feedback.text = "Für diese Browsersitzung gespeichert."
	else:
		_feedback.text = "3D-Bau lokal gespeichert."


func _load() -> void:
	match _session.load_saved():
		OK:
			_refresh(true)
			_feedback.text = "3D-Bau geladen."
		ERR_FILE_NOT_FOUND:
			_feedback.text = "Kein 3D-Spielstand vorhanden."
		_:
			_feedback.text = "Der 3D-Spielstand konnte nicht geladen werden."


func _label(value: String) -> Label:
	var label := Label.new()
	label.text = value
	_panel.add_child(label)
	return label


func _button(title: String, action: Callable, parent: Container = null) -> Button:
	var button := Button.new()
	button.text = title
	button.custom_minimum_size.y = 30
	button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	(_panel if parent == null else parent).add_child(button)
	if action.is_valid():
		button.pressed.connect(action)
	return button


func _option(items: Array[String], selected: Callable) -> OptionButton:
	var option := OptionButton.new()
	option.custom_minimum_size.y = 30
	for title: String in items:
		option.add_item(title)
	option.item_selected.connect(selected)
	_panel.add_child(option)
	return option


func _build_metrics(parent: VBoxContainer) -> void:
	var header := PanelContainer.new()
	var background := StyleBoxFlat.new()
	background.bg_color = Color("#1b231e")
	background.content_margin_left = 12
	background.content_margin_right = 12
	background.content_margin_top = 8
	background.content_margin_bottom = 8
	header.add_theme_stylebox_override("panel", background)
	parent.add_child(header)

	var row := HBoxContainer.new()
	row.add_theme_constant_override("separation", 6)
	header.add_child(row)
	_workers_metric = ColonyMetric.new("Arbeiterinnen", "workers")
	_sugar_metric = ColonyMetric.new("Zuckervorrat", "reserve", ColonyMetric.ACCENT)
	_brood_metric = ColonyMetric.new("Brut", "brood")
	_protein_metric = ColonyMetric.new("Eiweißvorrat", "protein", ColonyMetric.ACCENT)
	_sharing_metric = ColonyMetric.new("Futterweitergaben", "sharing")
	_hatched_metric = ColonyMetric.new("Geschlüpft", "hatched")
	for tile: ColonyMetric in [_workers_metric, _sugar_metric, _brood_metric, _protein_metric, _sharing_metric, _hatched_metric]:
		row.add_child(tile)


func _build_map_legend(parent: VBoxContainer) -> void:
	var footer := PanelContainer.new()
	var background := StyleBoxFlat.new()
	background.bg_color = Color("#1b231e")
	for side: Side in [SIDE_LEFT, SIDE_RIGHT]:
		background.set_content_margin(side, 12)
	for side: Side in [SIDE_TOP, SIDE_BOTTOM]:
		background.set_content_margin(side, 3)
	footer.add_theme_stylebox_override("panel", background)
	parent.add_child(footer)
	var row := HBoxContainer.new()
	row.name = "MapLegend"
	row.add_theme_constant_override("separation", 14)
	footer.add_child(row)
	MapLegend.add_item(row, "Nektar", MapLegend.NECTAR)
	MapLegend.add_item(row, "Honigtau", MapLegend.HONEYDEW)
	MapLegend.add_item(row, "Insekt", MapLegend.INSECT)
	var trail_entry := MapLegend.add_item(row, "Pheromonspur", NestScene.TRAIL_COLOUR)
	_trails = CheckButton.new()
	_trails.accessibility_name = "Pheromonspur"
	_trails.tooltip_text = "Pheromonspur ein- oder ausblenden"
	_trails.custom_minimum_size.y = 30
	_trails.button_pressed = true
	trail_entry.add_child(_trails)
	_trails.toggled.connect(_toggle_trails)
