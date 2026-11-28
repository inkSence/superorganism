extends SceneTree

const Colony = preload("res://src/domain/colony/colony_world.gd")

var _failed := false


func _initialize() -> void:
	for seed: int in [17, 42, 73]:
		_check_colony(seed)
	if not _failed:
		print("Micro colony integration tests passed.")
	quit(1 if _failed else 0)


func _check_colony(seed: int) -> void:
	var world := Colony.new(seed, Colony.Scenario.MICRO)
	var view := world.read_view()
	_check(view.world_size == Vector2i(384, 192) and view.terrain_resolution == 4, "The playable map uses microcells.")
	_check(view.field_size == Vector2i(96, 48) and view.field.size() == 4608, "Pheromones keep their original spatial resolution.")
	var reached_goal := false
	var dug_wall := false
	var saved_after_dig := false
	var restored: Colony
	for tick in range(1, 4201):
		world.step()
		if restored != null:
			restored.step()
			_check(restored.capture() == world.capture(), "A reloaded step matches the original simulation.")
			restored = null
		if tick % 20 != 0:
			continue
		view = world.read_view()
		var work: Dictionary = view.excavation
		_check(work.opened == 16 * (work.carried + work.deposited), "Micro excavation balances soil by volume.")
		dug_wall = dug_wall or work.opened > 0
		for worker: Dictionary in view.workers:
			var cell := Vector2i(Vector2(worker.position).round())
			_check(view.walkable[cell.x + cell.y * 384] == 1, "The worker stays on walkable ground.")
		if not saved_after_dig and dug_wall and view.deliveries > 0:
			restored = Colony.restore(bytes_to_var(var_to_bytes(world.capture())))
			_check(restored != null and restored.read_view() == view, "The fine terrain and active workers survive a reload.")
			saved_after_dig = true
		reached_goal = reached_goal or view.goal_met
	_check(saved_after_dig and dug_wall and view.deliveries > 0, "The colony digs, saves and brings food home.")
	_check(view.protein_fed > 0, "Workers carry insect protein back to larvae.")
	_check(reached_goal, "The colony can still achieve its supply goal.")
	print("Micro seed %d, food tick %d, sugar %d, protein %d, opened %d" %
		[seed, view.biology.first_food_tick, view.deliveries, view.protein_fed, view.excavation.opened])


func _check(condition: bool, description: String) -> void:
	if not condition:
		_failed = true
		push_error(description)
