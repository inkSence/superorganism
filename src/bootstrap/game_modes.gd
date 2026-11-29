extends Control

const SpatialNest = preload("res://src/bootstrap/nest_3d.tscn")
const LegacyColony = preload("res://src/bootstrap/game.tscn")

var _spatial: Control
var _legacy: Control


func _ready() -> void:
	_spatial = SpatialNest.instantiate()
	add_child(_spatial)
	_spatial.legacy_requested.connect(_show_legacy)


func _show_legacy() -> void:
	_spatial.activate(false)
	if _legacy == null:
		_legacy = LegacyColony.instantiate()
		_legacy.show_spatial_entry = true
		add_child(_legacy)
		_legacy.spatial_requested.connect(_show_spatial)
	_legacy.activate(true)


func _show_spatial() -> void:
	_legacy.activate(false)
	_spatial.activate(true)
