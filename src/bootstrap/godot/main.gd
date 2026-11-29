extends Control

const Game = preload("res://src/adapters/inbound/godot/nest_game.gd")
const Session = preload("res://src/application/simulation/simulation_session.gd")
const SaveFile = preload("res://src/adapters/outbound/save_file/colony_save_file.gd")


func _enter_tree() -> void:
	var game: Game = $Nest3D
	game.configure(Session.new(SaveFile.new("user://colony-3d.json")))
