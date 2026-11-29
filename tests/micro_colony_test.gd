extends SceneTree

const Colony = preload("res://src/domain/colony/colony_world.gd")
const Terrain = preload("res://src/domain/colony/terrain.gd")
const Worker = preload("res://src/domain/colony/natural_worker.gd")
const Food = preload("res://src/domain/colony/food_patch.gd")
const Body = preload("res://src/domain/colony/body_design.gd")

var _failed := false


func _initialize() -> void:
	_check_legacy_micro_save()
	_check_food_contact()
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
	var previous := {}
	var off_grid := 0
	for tick in range(1, 4201):
		world.step()
		if restored != null:
			restored.step()
			_check(restored.capture() == world.capture(), "A reloaded step matches the original simulation.")
			restored = null
		if tick <= 600:
			for worker: Dictionary in world.read_view().workers:
				var point: Vector2 = worker.position
				if previous.has(worker.id):
					var start: Vector2 = previous[worker.id]
					var displacement := point - start
					_check(world._terrain.segment_is_clear(start, point), "The whole movement fits between soil walls.")
					if displacement.length_squared() > 0.000001:
						_check(absf(angle_difference(displacement.angle(), worker.orientation)) < 0.01, "A moving worker walks in its facing direction.")
						var angle := rad_to_deg(displacement.angle())
						if absf(angle - roundf(angle / 45.0) * 45.0) > 0.1:
							off_grid += 1
				previous[worker.id] = point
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
	_check(off_grid > 500, "Workers frequently use headings between the eight grid directions.")
	print("Micro seed %d, food tick %d, sugar %d, protein %d, opened %d" %
		[seed, view.biology.first_food_tick, view.deliveries, view.protein_fed, view.excavation.opened])
	print("Off-grid movements in the first 600 ticks: %d" % off_grid)


func _check_legacy_micro_save() -> void:
	var snapshot := Colony.new(42, Colony.Scenario.MICRO).capture()
	for entry: Dictionary in snapshot.workers:
		entry.erase("free_motion")
		entry.erase("learned_food")
	var moving: Dictionary = snapshot.workers[0]
	moving.target = moving.cell + Vector2i.UP
	moving.position = Vector2(moving.cell) + Vector2.UP * 0.25
	moving.speed = 0.25
	moving.activity = "search"
	var restored := Colony.restore(snapshot)
	_check(restored != null, "A micro save from before free motion still loads.")
	if restored == null:
		return
	_check(restored.capture() == snapshot, "Loading keeps the legacy worker's in-flight pose.")
	for tick in range(20):
		restored.step()
	var migrated := restored.capture()
	_check(migrated.workers[0].get("free_motion", false), "The worker switches to free motion after reaching the next waypoint.")
	_check(Colony.restore(migrated) != null, "The migrated colony can be saved and loaded again.")
	migrated.workers[0].position = Vector2(100.0, 150.0)
	_check(Colony.restore(migrated) == null, "A free-motion save with a worker in solid earth is rejected.")


func _check_food_contact() -> void:
	var terrain := Terrain.new(true, true)
	var location := Vector2i(140, terrain.surface_y)
	var worker := Worker.new(0, Body.new(Body.Mode.LIGHT), location, true, 4, terrain)
	var source := Food.new(location + Vector2i.RIGHT)
	worker.begin_drinking(source)
	var pose := worker.read_view()
	_check(worker.crop_units() > 0 and pose.drink_source == source.cell and worker.cell != source.cell,
		"Workers can drink from a reachable source in the next cell and identify it to the view.")


func _check(condition: bool, description: String) -> void:
	if not condition:
		_failed = true
		push_error(description)
