extends Control

const FoundingView = preload("res://src/application/simulation/read_models/founding_observation.gd")
const Session = preload("res://src/application/simulation/simulation_session.gd")
const Clock = preload("res://src/application/simulation/simulation_clock.gd")
const ForegroundState = preload("res://src/adapters/inbound/godot/foreground_state.gd")
const ColonyMetric = preload("res://src/adapters/inbound/godot/colony_metric.gd")
const UIStyle = preload("res://src/adapters/inbound/godot/colony_ui_style.gd")
const MapLegend = preload("res://src/adapters/inbound/godot/map_legend.gd")
const NestScene = preload("res://src/adapters/inbound/godot/nest_3d/nest_scene.gd")
const Annotations = preload("res://src/adapters/inbound/godot/nest_3d/ant_annotations.gd")
const Formicarium = preload("res://src/application/config/formicarium_settings.gd")
const FOUNDING_STEPS := [
	"Die Königin sucht einen geschützten Nistplatz.",
	"Die Königin gräbt ihre Kammer.",
	"Die Kammer ist geschlossen. Die Königin zieht die erste Brut auf.",
	"Die erste Arbeiterin ist geschlüpft und härtet aus.",
	"Die ersten Arbeiterinnen übernehmen Aufgaben.",
	"Der Eingang ist offen. Arbeiterinnen erkunden die Oberfläche.",
	"Die Königin hat ihre erste Futterlieferung erhalten.",
]
const QUEEN_ACTIVITIES := {
	"search": "Erkundet die Umgebung",
	"dig": "Löst Erde",
	"carry": "Trägt Erde",
	"deposit": "Legt Erde ab",
	"seal": "Verschließt den Eingang",
	"lay": "Legt ein Ei",
	"inspect": "Untersucht die Brut",
	"groom": "Reinigt die Brut",
	"feed": "Füttert eine Larve",
	"move_brood": "Trägt Brut",
	"self_groom": "Putzt sich",
	"water": "Nimmt Wasser auf",
	"receive": "Erhält Futter",
	"rest": "Ruht",
}
const EARTH_ACTIONS := {
	"inspect": "Untersucht die Erdfläche", "brace": "Stützt sich ab",
	"cut": "Löst Erde", "load": "Nimmt Erde auf", "haul": "Trägt Erde", "unload": "Legt Erde ab",
}
const EARTH_RESTRAINTS := {
	"needs": "Ladung oder knappe Reserven",
	"room": "Platzreiz unter der individuellen Schwelle",
	"hard": "Boden für die erreichenden Arbeiterinnen zu hart",
	"reach": "Keine bearbeitbare Erdfläche in Reichweite",
	"busy": "Arbeitsplatz besetzt",
	"exhausted": "Arbeit wegen Erschöpfung unterbrochen",
	"face_changed": "Arbeitsfläche verändert",
	"no_loose": "Keine lose Erde erreichbar",
	"no_route": "Kein begehbarer Ablageweg",
	"deposited": "Erde abgelegt",
	"accepted": "Grabstelle gewählt",
	"loose": "Lose Erde gewählt",
}
const SPEEDS := [1, 8, 24]
const TRAIL_REFRESH_TICKS := 4
const BEHAVIOR_DETAILS := [
	"Erkundung und Duftspuren im Gleichgewicht.",
	"Sucht eher abseits von Duftspuren.",
	"Folgt vorhandenen Duftspuren stärker.",
]
const BODY_DETAILS := [
	"Nachwuchs läuft schneller und braucht weniger Energie.",
	"Nachwuchs trägt mehr, braucht aber mehr Energie.",
]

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
var _speed: OptionButton
var _reserves_metric: ColonyMetric
var _follow_queen := false
var _test_nest := false
var _earth_demo := false
var _follow_earth := false
var _earth_worker := -1
var _demo_worker := -1
var _demo_button: Button
var _view_before_demo := {}
var _selected_worker := -1
var _inspector: Label
var _earth_details: Label
var _previous_milestone := -1
var _queen_point: FoundingView.Point
var _queen_button: Button
var _shaft_button: Button
var _dig: Button
var _goal: Label
var _goal_progress: ProgressBar
var _queen_activity: Label
var _behavior: OptionButton
var _behavior_detail: Label
var _body: OptionButton
var _body_detail: Label
var _trails: CheckButton
var _analysis: OptionButton
var _food_badges: CheckButton
var _activity_legend: HBoxContainer
var _crop_legend: Label
var _paused := false
var _last_time := 0
var _last_trail_tick := -TRAIL_REFRESH_TICKS


func configure(session: Session) -> void:
	_session = session


func _ready() -> void:
	_test_nest = "--test-nest" in OS.get_cmdline_user_args()
	_earth_demo = "--earthworks-demo" in OS.get_cmdline_user_args()
	if _earth_demo:
		_start_demo()
	elif not _test_nest:
		_session.start_founding()
	_foreground = ForegroundState.new()
	add_child(_foreground)
	_foreground.changed.connect(_reset_time)
	_build_ui()
	_refresh(true)
	if _earth_demo:
		_trails.button_pressed = false
		_focus_shaft()
	_reset_time(true)


func _reset_time(active: bool) -> void:
	_last_time = Time.get_ticks_usec()
	if not active:
		_scene.cancel_gestures()


func _process(delta: float) -> void:
	var now := Time.get_ticks_usec()
	var seconds := (now - _last_time) / 1000000.0
	_last_time = now
	var running := _foreground.active and not _paused
	if running:
		var speed: int = SPEEDS[_speed.selected]
		var elapsed := seconds if speed == 1 else minf(seconds * speed, Clock.MAX_TICKS_PER_ADVANCE * Clock.TICK_SECONDS)
		var stop := Callable() if speed == 1 else _check_milestone
		if _clock.advance(elapsed, _session.step, stop) > 0:
			_refresh()
	_scene.animate(delta, running)


func _check_milestone() -> bool:
	var latest := _session.milestone()
	var changed := latest != _previous_milestone
	_previous_milestone = latest
	if changed and latest in [3, 5, 6]:
		_speed.select(0)
		return true
	return false


func _refresh(reset: bool = false) -> void:
	if reset:
		_follow_earth = false
		_select_worker(-1)
		_clock = Clock.new()
		_scene.reset()
	var geometry := _session.read_geometry(_scene.revision)
	if geometry.revision != _scene.revision:
		_slice.max_value = geometry.size[2] - 1
		_scene.present_geometry(geometry)

	var view := _session.read_view()
	_scene.present(view)
	var observation: FoundingView = view.get("founding")
	var founding := observation != null
	var milestone := observation.milestone if founding else -1
	var early := founding and milestone < 5
	if reset:
		_follow_queen = founding and milestone < 3
		_previous_milestone = milestone
	_queen_button.visible = founding
	_shaft_button.visible = not early
	_shaft_button.text = "Nestbau" if founding else "Schacht"
	_legacy_cut.visible = view.earthworks.has("pressure") or not _scene.is_shallow()
	_reserves_metric.visible = early
	_sugar_metric.visible = not early
	_protein_metric.visible = not early
	_sharing_metric.visible = not early
	_hatched_metric.visible = not early
	_dig.visible = not founding
	if founding:
		_queen_point = observation.queen.position
		_reserves_metric.value.text = "%d %%" % roundi(observation.reserves * 100.0)
		if _follow_queen:
			var height := 3.4 if milestone < 2 else (3.0 if milestone < 5 else 4.6)
			_scene.track_queen(_queen_point, height)
	if _speed.selected == 0:
		_previous_milestone = milestone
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
	_goal_progress.max_value = view.shaft
	_goal_progress.value = view.opened
	_goal.text = "Zweiter Schacht geöffnet" if _dig.disabled else "Öffne den zweiten Schacht zwischen den Ebenen."
	_goal_progress.visible = not founding
	_queen_activity.visible = founding
	if founding:
		var action: String = QUEEN_ACTIVITIES.get(observation.queen.activity, "")
		if observation.queen.activity == "search" and milestone >= 2:
			action = "Bewegt sich in der Kammer"
		_queen_activity.text = "Königin · " + action
		_queen_activity.tooltip_text = "Wasserhaushalt %d %% · Hilfe in der Nähe %d %%" % [
			roundi(observation.hydration * 100.0), observation.social_support,
		]
		_goal.text = FOUNDING_STEPS[milestone]
		if milestone == 6 and view.earthworks.removed > 0:
			_goal.text = "Freigelegt: %d Zellen · Aushub oben: %d" % [view.earthworks.opened, view.earthworks.deposited]
	_goal.add_theme_color_override("font_color", UIStyle.MINT if _dig.disabled else UIStyle.INK)
	if _dig.disabled:
		_dig.text = "Schacht offen · Erde %d" % view.loose
	elif view.mark[0] >= 0:
		_dig.text = "Grabung stoppen (%d/%d)" % [view.opened, view.shaft]
	else:
		_dig.text = "Schacht graben (%d/%d)" % [view.opened, view.shaft]
	_dig.set_pressed_no_signal(view.mark[0] >= 0)
	_refresh_earth(view, view.earthworks.has("pressure"))
	_refresh_inspector()
	_behavior.select(view.behavior)
	_behavior_detail.text = BEHAVIOR_DETAILS[view.behavior]
	_body.select(view.morphology)
	_body_detail.text = BODY_DETAILS[view.morphology]
	if reset:
		_reset_time(_foreground.active)


func _refresh_earth(view: Dictionary, available: bool) -> void:
	_earth_details.visible = available and (_earth_demo or _analysis.selected == Annotations.Mode.EARTHWORKS)
	if not available or not (_earth_details.visible or _follow_earth):
		return
	var earth: Dictionary = view.earthworks
	var job: Dictionary = {}
	for candidate: Dictionary in earth.jobs:
		if candidate.worker == _earth_worker:
			job = candidate
			break
		if not _earth_demo and (job.is_empty() or (job.stand[2] != job.face[2] and candidate.stand[2] == candidate.face[2])):
			job = candidate
	if job.is_empty():
		var decision: Dictionary = {}
		for candidate: Dictionary in earth.decisions:
			if candidate.worker == _earth_worker or decision.is_empty():
				decision = candidate
			if candidate.worker == _earth_worker:
				break
		_earth_details.text = "Kammer · %d Arbeiterinnen in der Nähe · %d freie Zellen" % [earth.occupancy, earth.space]
		if not decision.is_empty():
			_earth_details.text += "\nAmeise %d · %s\nAktivierung %d · Grabantrieb %d/%d · Energie %d %%" % [
				decision.worker, EARTH_RESTRAINTS[decision.reason], decision.activation, decision.drive,
				decision.threshold, roundi(decision.energy * 100),
			]
			if decision.confidence > 0:
				_earth_details.text += "\nErinnerte Grabstelle (%d, %d, %d)" % decision.memory
		for reason: String in ["exhausted", "no_route", "face_changed", "no_loose", "deposited", "needs"]:
			if earth.restraints.has(reason):
				_earth_details.text += "\n" + EARTH_RESTRAINTS[reason]
				break
	else:
		_earth_worker = job.worker
		_earth_details.text = "%s · %d %%\nGrabantrieb %d · Aktivierung %d · Grabende in der Nähe %d\nLadung %d · Lose Erde %d" % [
			EARTH_ACTIONS[job.phase], roundi(job.progress * 100), job.pressure, job.activation, job.cutters, job.load, earth.loose,
		]
		if _follow_earth:
			_scene.focus_earthwork(job.position, Formicarium.DEMO_FOCUS_HEIGHT)
	_earth_details.text += "\nAbgetragen %d · zuletzt %d je 120 Ticks" % [earth.removed, earth.recent_mass]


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
	_scene.worker_tapped.connect(_select_worker)
	_scene.camera_moved.connect(func() -> void:
		_follow_queen = false
		_follow_earth = false
	)
	_scene.size_flags_vertical = Control.SIZE_EXPAND_FILL
	observation.add_child(_scene)
	_build_map_legend(observation)

	var frame := PanelContainer.new()
	frame.custom_minimum_size.x = 256
	frame.add_theme_stylebox_override("panel", UIStyle.panel_style(UIStyle.SURFACE, UIStyle.OUTLINE, 10, 12, 10))
	layout.add_child(frame)
	var scroll := ScrollContainer.new()
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	frame.add_child(scroll)
	_panel = VBoxContainer.new()
	_panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_panel.add_theme_constant_override("separation", 5)
	scroll.add_child(_panel)

	_panel.add_child(UIStyle.label("Superorganism", 23, UIStyle.INK))
	_build_time_controls()
	_inspector = UIStyle.label("", 13, UIStyle.INK, true)
	_inspector.hide()
	_panel.add_child(_inspector)
	_build_colony_settings()
	_dig = _button("Schacht graben", Callable())
	_dig.toggle_mode = true
	_dig.toggled.connect(_mark_shaft)
	var presets := HBoxContainer.new()
	_panel.add_child(presets)
	_button("Bau", _overview, presets)
	_queen_button = _button("Königin", _focus_queen, presets)
	_shaft_button = _button("Schacht", _focus_shaft, presets)
	_earth_details = UIStyle.label("", 13, UIStyle.MUTED, true)
	_panel.add_child(_earth_details)
	_button("Brut", _focus_nursery, presets)
	_legacy_cut = VBoxContainer.new()
	_panel.add_child(_legacy_cut)
	var cut_label := Label.new()
	cut_label.text = "Schnitttiefe"
	_legacy_cut.add_child(cut_label)
	_slice = HSlider.new()
	_slice.custom_minimum_size.y = 27.0
	_slice.min_value = 0
	_slice.max_value = 17
	_slice.step = 1
	_legacy_cut.add_child(_slice)
	_slice.value_changed.connect(func(value: float) -> void:
		_follow_earth = false
		_scene.set_slice(roundi(value))
	)
	_scene.slice_changed.connect(func(value: int) -> void: _slice.set_value_no_signal(value))
	var save := HBoxContainer.new()
	_panel.add_child(save)
	_button("Speichern", _save, save)
	_button("Laden", _load, save)
	_feedback = UIStyle.label("Ziehen verschiebt den Schnitt.\nMausrad oder Pinch zoomt.", 13, UIStyle.MUTED, true)
	_panel.add_child(_feedback)


func _build_time_controls() -> void:
	var time_controls := HBoxContainer.new()
	_panel.add_child(time_controls)
	_pause = _button("Pause", _toggle_pause, time_controls)
	_speed = _option(["1×", "8×", "24×"], _change_speed, time_controls)
	_speed.tooltip_text = "Zeitraffer hält bei Schlupf, Nestöffnung und erster Fütterung an."
	_button("Neustart", _restart, time_controls)
	var observation_controls := HBoxContainer.new()
	_panel.add_child(observation_controls)
	_demo_button = _button("Zur Gründung" if _earth_demo else "Grabdemo", _open_demo, observation_controls)
	_button("Einzeltick", _single_tick, observation_controls)


func _start_demo() -> void:
	var result := _session.start_earthworks_demo()
	_demo_worker = result.ant_id


func _open_demo() -> void:
	if not _earth_demo:
		_view_before_demo = {"paused": _paused, "speed": _speed.selected, "trails": _trails.button_pressed,
			"analysis": _analysis.selected}
		_session.preserve_before_demo()
		_earth_demo = true
		_demo_button.text = "Zur Kolonie"
		_restart()
		return
	_earth_demo = false
	_demo_button.text = "Grabdemo"
	if not _session.resume_before_demo():
		_test_nest = false
		_restart()
		return
	_speed.select(_view_before_demo.speed)
	if _paused != _view_before_demo.paused:
		_toggle_pause()
	_trails.button_pressed = _view_before_demo.trails
	_analysis.select(_view_before_demo.analysis)
	_set_analysis(_view_before_demo.analysis)
	_refresh(true)
	_view_before_demo.clear()
	_scene.overview()
	_feedback.text = "Du beobachtest wieder deine Kolonie."


func _single_tick() -> void:
	if not _paused:
		_toggle_pause()
	_clock = Clock.new()
	_session.step()
	_refresh()


func _select_worker(id: int) -> void:
	if _selected_worker != id:
		_selected_worker = id
		_session.observe_ant(id)
	_scene.highlight_worker(id)
	_refresh_inspector()


func _refresh_inspector() -> void:
	if _selected_worker < 0:
		_inspector.hide()
		return
	var observation := _session.read_ant_observation(_selected_worker)
	var current: Dictionary = observation.current
	_inspector.show()
	if current.is_empty():
		_inspector.text = "Ameise %d · nicht mehr im Bau" % _selected_worker
		return
	var action := _activity_label(current.activity)
	_inspector.text = "Ameise %d · %s\nEnergie %d %% · Erde %d · Sozialmagen %d\nKontakte %d · Freiraum %d" % [
		_selected_worker, action, roundi(current.energy * 100), current.soil_load,
		current.crop, current.contacts, current.space,
	]
	if current.drive >= 0:
		_inspector.text += "\nGrabantrieb %d/%d" % [current.drive, current.threshold]
	if current.confidence > 0:
		_inspector.text += "\nErinnerte Grabstelle (%d, %d, %d)" % current.memory
	var history: Array = observation.history
	for index: int in range(maxi(0, history.size() - 3), history.size()):
		var entry: Dictionary = history[index]
		var reason: String = EARTH_RESTRAINTS.get(entry.reason, _activity_label(entry.activity))
		_inspector.text += "\nTick %d · %s" % [entry.tick, reason]


func _activity_label(activity: String) -> String:
	var other := {"rest": "Ruht", "wander": "Erkundet", "search": "Sucht Nahrung",
		"drink": "Trinkt", "gather": "Sammelt", "return": "Kehrt zurück",
		"share": "Teilt Nahrung", "care": "Pflegt Brut", "carry": "Trägt Ladung"}
	return EARTH_ACTIONS.get(activity, other.get(activity, activity))


func _change_speed(_index: int) -> void:
	_clock = Clock.new()
	_previous_milestone = _session.milestone()


func _build_colony_settings() -> void:
	_panel.add_child(UIStyle.label("Kolonieziel", 16, UIStyle.ACCENT))
	_goal = UIStyle.label("", 15, UIStyle.INK, true)
	_panel.add_child(_goal)
	_goal_progress = UIStyle.progress_bar()
	_panel.add_child(_goal_progress)
	_queen_activity = UIStyle.label("", 13, UIStyle.MUTED, true)
	_queen_activity.mouse_filter = Control.MOUSE_FILTER_STOP
	_panel.add_child(_queen_activity)
	_panel.add_child(HSeparator.new())

	_panel.add_child(UIStyle.label("Verhalten", 15, UIStyle.ACCENT))
	_behavior = _option(["Ausgewogen", "Erkunden", "Spur folgen"], func(mode: int) -> void:
		_session.set_behavior(mode)
		_behavior_detail.text = BEHAVIOR_DETAILS[mode]
	)
	_behavior_detail = UIStyle.label("", 13, UIStyle.MUTED, true)
	_panel.add_child(_behavior_detail)

	_panel.add_child(UIStyle.label("Körperbau", 15, UIStyle.ACCENT))
	_body = _option(["Leicht", "Trägerin"], func(mode: int) -> void:
		_session.set_morphology(mode)
		_body_detail.text = BODY_DETAILS[mode]
	)
	_body_detail = UIStyle.label("", 13, UIStyle.MUTED, true)
	_panel.add_child(_body_detail)
	_panel.add_child(HSeparator.new())


func _overview() -> void:
	_follow_earth = false
	_follow_queen = false
	_scene.overview()


func _focus_queen() -> void:
	if _queen_point == null:
		return
	_follow_earth = false
	_follow_queen = true
	_scene.track_queen(_queen_point, 3.0)


func _focus_shaft() -> void:
	_follow_queen = false
	var view := _session.read_view()
	if view.has("founding"):
		_follow_earth = true
		_earth_worker = _demo_worker if _earth_demo else -1
		var mode := Annotations.Mode.NATURAL if _earth_demo else Annotations.Mode.EARTHWORKS
		_analysis.select(mode)
		_set_analysis(mode)
		_scene.focus_earthwork(view.depot, Formicarium.DEMO_FOCUS_HEIGHT)
		_refresh_earth(view, true)
	else:
		_scene.focus_at(view.shaft_base, 7.4, 0.9)


func _focus_nursery() -> void:
	_follow_earth = false
	_follow_queen = false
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


func _set_analysis(index: int) -> void:
	_scene.set_analysis(index as Annotations.Mode)
	_activity_legend.visible = index == Annotations.Mode.ACTIVITIES
	_crop_legend.visible = index == Annotations.Mode.CROP
	if _earth_details != null:
		var view := _session.read_view()
		_refresh_earth(view, view.earthworks.has("pressure"))


func _toggle_pause() -> void:
	_paused = not _paused
	_pause.text = "Weiter" if _paused else "Pause"


func _restart() -> void:
	_follow_earth = false
	if _earth_demo:
		_start_demo()
	elif _test_nest:
		_session.start()
	else:
		_session.start_founding()
	if _paused:
		_toggle_pause()
	_speed.select(0)
	_refresh(true)
	if _earth_demo:
		_trails.button_pressed = false
		_focus_shaft()
	elif _test_nest:
		_scene.overview()
	_feedback.text = "Eine neue Königin sucht einen Nistplatz."
	if _earth_demo:
		_feedback.text = "Nestbau beginnt an einer erreichbaren Erdfläche." if _demo_worker >= 0 else "Im Demofenster wurde keine geeignete Grabung gefunden."
	elif _test_nest:
		_feedback.text = "Neuer 3D-Bau gestartet."


func _save() -> void:
	var status := _session.save()
	if status != Session.SaveStatus.SUCCESS:
		_feedback.text = "Speichern fehlgeschlagen."
	elif OS.has_feature("web") and not OS.is_userfs_persistent():
		_feedback.text = "Für diese Browsersitzung gespeichert."
	else:
		_feedback.text = "3D-Bau lokal gespeichert."


func _load() -> void:
	match _session.load_saved():
		Session.SaveStatus.SUCCESS:
			_earth_demo = false
			_demo_button.text = "Grabdemo"
			_speed.select(0)
			_refresh(true)
			_feedback.text = "3D-Bau geladen."
		Session.SaveStatus.NOT_FOUND:
			_feedback.text = "Kein 3D-Spielstand vorhanden."
		_:
			_feedback.text = "Der 3D-Spielstand konnte nicht geladen werden."


func _button(title: String, action: Callable, parent: Container = null) -> Button:
	var button := Button.new()
	button.text = title
	button.custom_minimum_size.y = 30
	button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	(_panel if parent == null else parent).add_child(button)
	if action.is_valid():
		button.pressed.connect(action)
	return button


func _option(items: Array[String], selected: Callable, parent: Container = null) -> OptionButton:
	var option := OptionButton.new()
	UIStyle.style_button(option)
	for title: String in items:
		option.add_item(title)
	option.item_selected.connect(selected)
	(_panel if parent == null else parent).add_child(option)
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
	_reserves_metric = ColonyMetric.new("Reserven", "sugar")
	_workers_metric = ColonyMetric.new("Arbeiterinnen", "workers")
	_sugar_metric = ColonyMetric.new("Zuckervorrat", "reserve", ColonyMetric.ACCENT)
	_brood_metric = ColonyMetric.new("Brut", "brood")
	_protein_metric = ColonyMetric.new("Eiweißvorrat", "protein", ColonyMetric.ACCENT)
	_sharing_metric = ColonyMetric.new("Futterweitergaben", "sharing")
	_hatched_metric = ColonyMetric.new("Geschlüpft", "hatched")
	for tile: ColonyMetric in [_workers_metric, _sugar_metric, _brood_metric, _protein_metric, _sharing_metric, _hatched_metric, _reserves_metric]:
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
	var column := VBoxContainer.new()
	column.add_theme_constant_override("separation", 3)
	footer.add_child(column)
	var toolbar := HBoxContainer.new()
	toolbar.add_theme_constant_override("separation", 6)
	column.add_child(toolbar)
	var row := HBoxContainer.new()
	row.name = "MapLegend"
	row.add_theme_constant_override("separation", 12)
	row.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	toolbar.add_child(row)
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

	_analysis = OptionButton.new()
	_analysis.accessibility_name = "Analyseansicht"
	UIStyle.style_button(_analysis)
	_analysis.fit_to_longest_item = false
	_analysis.clip_text = true
	_analysis.custom_minimum_size = Vector2(148, 30)
	_analysis.size_flags_horizontal = Control.SIZE_FILL
	for title: String in ["Ansicht: Natur", "Pheromonspuren", "Aktivitäten", "Sozialmagen", "Nestbau"]:
		_analysis.add_item(title)
	toolbar.add_child(_analysis)
	_analysis.item_selected.connect(_set_analysis)

	_food_badges = CheckButton.new()
	_food_badges.text = "Futtersymbole"
	_food_badges.tooltip_text = "Markiert Arbeiterinnen auf dem Rückweg mit Nahrung"
	_food_badges.add_theme_font_size_override("font_size", 13)
	toolbar.add_child(_food_badges)
	_food_badges.toggled.connect(_scene.show_food_badges)

	_activity_legend = HBoxContainer.new()
	_activity_legend.add_theme_constant_override("separation", 14)
	column.add_child(_activity_legend)
	MapLegend.add_item(_activity_legend, "Suche und Graben", Annotations.SEARCH)
	MapLegend.add_item(_activity_legend, "Rückweg und Transport", Annotations.TRANSPORT)
	MapLegend.add_item(_activity_legend, "Nahrung und Pflege", Annotations.CONTACT)
	MapLegend.add_item(_activity_legend, "Ruhe", Annotations.REST)
	_activity_legend.hide()
	_crop_legend = UIStyle.label("Je heller der Ring, desto voller der Sozialmagen.", 13, Annotations.TRANSPORT)
	column.add_child(_crop_legend)
	_crop_legend.hide()
