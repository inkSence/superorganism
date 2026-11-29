extends Control

signal spatial_requested

const ColonySession = preload("res://src/application/colony_session.gd")
const ColonySaveFile = preload("res://src/adapters/outbound/colony_save_file.gd")
const SimulationClock = preload("res://src/application/simulation_clock.gd")
const ForegroundState = preload("res://src/adapters/inbound/foreground_state.gd")
const ColonyView = preload("res://src/adapters/inbound/colony_view.gd")
const BenchmarkScene = preload("res://src/bootstrap/prototype.tscn")

@export var show_food_return_badges := false
var show_spatial_entry := false

var _session: ColonySession
var _clock: SimulationClock
var _view: ColonyView
var _benchmark: Control
var _paused := false
var _foreground: ForegroundState
var _last_update := 0


func _ready() -> void:
	_foreground = ForegroundState.new()
	add_child(_foreground)
	_session = ColonySession.new(ColonySaveFile.new())
	_clock = SimulationClock.new()
	_view = ColonyView.new()
	_view.show_food_return_badges = show_food_return_badges
	_view.show_spatial_entry = show_spatial_entry
	add_child(_view)
	_view.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_view.behavior_requested.connect(_set_behavior)
	_view.morphology_requested.connect(_set_morphology)
	_view.pause_requested.connect(_toggle_pause)
	_view.new_requested.connect(_new_colony)
	_view.save_requested.connect(_save)
	_view.load_requested.connect(_load)
	_view.benchmark_requested.connect(_open_benchmark)
	_view.spatial_requested.connect(spatial_requested.emit)
	_foreground.changed.connect(_reset_frame_time)
	_refresh()
	_last_update = Time.get_ticks_usec()


func activate(enabled: bool) -> void:
	visible = enabled
	set_process(enabled)
	_reset_frame_time(enabled)


func _reset_frame_time(active: bool) -> void:
	_last_update = Time.get_ticks_usec()
	if not active:
		_view.cancel_gestures()


func _process(_delta: float) -> void:
	var now := Time.get_ticks_usec()
	var elapsed := (now - _last_update) / 1000000.0
	_last_update = now
	if _foreground.active and not _paused and not is_instance_valid(_benchmark):
		if _clock.advance(elapsed, _session.step) > 0:
			_refresh()


func _refresh() -> void:
	_view.present(_session.read_view())
	_view.show_paused(_paused)


func _set_behavior(mode: int) -> void:
	_session.set_behavior(mode)
	_refresh()


func _set_morphology(mode: int) -> void:
	_session.set_morphology(mode)
	_refresh()


func _toggle_pause() -> void:
	_paused = not _paused
	_view.show_paused(_paused)


func _new_colony() -> void:
	_session.start()
	_clock = SimulationClock.new()
	_paused = false
	_view.reset_observation()
	_refresh()
	_view.show_message("Neue Kolonie gestartet.")


func _save() -> void:
	var result := _session.save()
	if result != OK:
		_view.show_message("Speichern fehlgeschlagen.")
	elif OS.has_feature("web") and not OS.is_userfs_persistent():
		_view.show_message("Kolonie für diese Sitzung gespeichert. Der Browser blockiert dauerhafte Spielstände.")
	else:
		_view.show_message("Kolonie lokal gespeichert.")


func _load() -> void:
	var result := _session.load_saved()
	match result:
		OK:
			_clock = SimulationClock.new()
			_view.reset_observation()
			_refresh()
			_view.show_message("Kolonie geladen.")
		ERR_FILE_NOT_FOUND:
			_view.show_message("Es gibt noch keinen lokalen Spielstand.")
		ERR_UNAVAILABLE:
			_view.show_message("Diese Spielstandversion wird nicht unterstützt.")
		_:
			_view.show_message("Der Spielstand konnte nicht geladen werden.")


func _open_benchmark() -> void:
	if is_instance_valid(_benchmark):
		return
	_view.hide()
	_benchmark = BenchmarkScene.instantiate()
	add_child(_benchmark)
	var back := Button.new()
	back.text = "Zur Kolonie"
	_benchmark.add_child(back)
	back.set_anchors_and_offsets_preset(Control.PRESET_BOTTOM_LEFT)
	back.position += Vector2(12, -45)
	back.custom_minimum_size = Vector2(116, 36)
	back.pressed.connect(_close_benchmark)


func _close_benchmark() -> void:
	_benchmark.queue_free()
	_view.show()
