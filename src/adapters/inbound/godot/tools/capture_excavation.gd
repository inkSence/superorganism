extends SceneTree

const PHASE_COUNT := 6


func _initialize() -> void:
	_capture.call_deferred()


func _capture() -> void:
	var args := OS.get_cmdline_user_args()
	if args.size() != 1 or DirAccess.make_dir_recursive_absolute(args[0]) != OK:
		printerr("Supply a writable absolute screenshot directory after --.")
		quit(1)
		return
	root.size = Vector2i(960, 540)
	change_scene_to_file("res://src/bootstrap/godot/main.tscn")
	await scene_changed
	var game = current_scene.get_node("Nest3D")
	game._open_demo()
	game._toggle_pause()
	var seen := {}
	for tick: int in 320:
		var view: Dictionary = game._session.read_view()
		for job: Dictionary in view.earthworks.jobs:
			if job.worker != game._demo_worker or job.phase in seen:
				continue
			seen[job.phase] = true
			await RenderingServer.frame_post_draw
			var path := args[0].path_join(String(job.phase) + ".png")
			if root.get_texture().get_image().save_png(path) != OK:
				printerr("Could not save " + path)
				quit(1)
				return
			break
		if seen.size() == PHASE_COUNT:
			break
		game._single_tick()
	print("Rendered phases: ", seen.keys())
	quit(0 if seen.size() == PHASE_COUNT else 1)
