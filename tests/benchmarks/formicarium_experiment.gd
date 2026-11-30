extends SceneTree

const Session = preload("res://src/application/simulation/simulation_session.gd")
const Construction = preload("res://src/application/config/construction_settings.gd")
const WINDOWS := [4500, 6750, 9000]
const INTERRUPTIONS := ["exhausted", "no_route", "face_changed", "no_loose", "interrupted"]
var _build := ""


func _initialize() -> void:
	for argument: String in OS.get_cmdline_user_args():
		if argument.begins_with("--build="):
			_build = argument.trim_prefix("--build=")
	for seed: int in [17, 42, 73]:
		for fidelity: int in [Construction.SITE_FIDELITY, 0]:
			print(JSON.stringify(_run(seed, fidelity)))
	quit()


func _run(seed: int, fidelity: int) -> Dictionary:
	var session := Session.new(null)
	session.start_founding(seed, fidelity)
	var windows: Array[Dictionary] = []
	var last_mass := 0
	var interruptions := 0
	for tick: int in range(1, WINDOWS[-1] + 1):
		session.step()
		var metrics := session.read_excavation_metrics()
		for reason: String in INTERRUPTIONS:
			interruptions += metrics.outcomes.get(reason, 0)
		if tick in WINDOWS:
			windows.append({"tick": tick, "removed": metrics.removed - last_mass, "deposited_total": metrics.deposited,
				"opened": metrics.opened, "reach_cells": metrics.reach, "interruptions": interruptions})
			last_mass = metrics.removed
			interruptions = 0
	return {"scenario": "founding_site_fidelity", "engine": Engine.get_version_info().string, "build": _build,
		"seed": seed, "site_fidelity": fidelity, "earthwork_speed": Construction.EARTHWORK_SPEED,
		"contact_sensitivity": Construction.CONTACT_SENSITIVITY, "social_reinforcement": Construction.SOCIAL_REINFORCEMENT,
		"excavation_depth_radius": Construction.EXCAVATION_DEPTH_RADIUS, "windows": windows}
