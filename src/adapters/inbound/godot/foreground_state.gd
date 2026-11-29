extends Node

signal changed(active: bool)

var active := true

var _application_focused := true
var _document: JavaScriptObject
var _visibility_callback: JavaScriptObject


func _ready() -> void:
	if OS.has_feature("web"):
		_document = JavaScriptBridge.get_interface("document")
		_visibility_callback = JavaScriptBridge.create_callback(_on_visibility_changed)
		_document.addEventListener("visibilitychange", _visibility_callback)
		_refresh()


func _exit_tree() -> void:
	if _document != null:
		_document.removeEventListener("visibilitychange", _visibility_callback)
		_visibility_callback = null
		_document = null


func _notification(what: int) -> void:
	match what:
		NOTIFICATION_APPLICATION_FOCUS_OUT:
			_application_focused = false
			_refresh()
		NOTIFICATION_APPLICATION_FOCUS_IN:
			_application_focused = true
			_refresh()


func _on_visibility_changed(_arguments: Array) -> void:
	_refresh()


func _refresh() -> void:
	var visible := _document == null or not bool(_document.hidden)
	var next := _application_focused and visible
	if next != active:
		active = next
		changed.emit(active)
