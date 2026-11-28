extends SceneTree

const Colony = preload("res://src/domain/colony/colony_world.gd")

var _failures := 0


func _initialize() -> void:
	for seed: int in [17, 42, 73]:
		_observe(seed)
	if _failures == 0:
		print("Fine colony integration tests passed.")
	quit(0 if _failures == 0 else 1)


func _observe(seed: int) -> void:
	var colony := Colony.new(seed, Colony.Scenario.FINE)
	var initial := colony.read_view()
	var size: Vector2i = initial.world_size
	_check(size == Vector2i(96, 48) and initial.fine_terrain, "New colonies use the fine geometry.")
	_check(initial.sources.map(func(source: Dictionary) -> String: return source.kind)
		== ["nectar", "honeydew", "insect", "insect", "honeydew"], "Distinct food sources reach the view in map order.")
	var previous_stocks: Array = initial.sources.map(func(source: Dictionary) -> int: return source.stock)
	var nectar_depleted_at := 0
	var post_depletion_honeydew := 0
	var saved: Colony
	var save_tick := 0
	var reached_goal_at := 0
	var saw_protein := false
	var saw_growth := false
	var previous_workers := {}
	for worker: Dictionary in initial.workers:
		previous_workers[worker.id] = worker
	var nectar_cell: Vector2i = initial.sources[0].cell
	var honeydew_cells := [initial.sources[1].cell, initial.sources[4].cell]
	var honeydew_trips := {}
	var liquid_trip_sources := {}
	var observed_liquid_returns := {}
	var first_nectar_drink := 0
	var first_honeydew_drink := 0
	var first_honeydew_return := 0
	var previous_deliveries: int = initial.deliveries
	for tick in range(1, 4201):
		colony.step()
		var view := colony.read_view()
		var stocks: Array = view.sources.map(func(source: Dictionary) -> int: return source.stock)
		for index: int in [0, 2, 3]:
			_check(stocks[index] <= previous_stocks[index], "Finite plant and insect sources never regrow.")
		if nectar_depleted_at == 0 and stocks[0] == 0:
			nectar_depleted_at = tick
		if nectar_depleted_at > 0 and (stocks[1] < previous_stocks[1] or stocks[4] < previous_stocks[4]):
			post_depletion_honeydew += 1
		previous_stocks = stocks
		var walkable: PackedByteArray = view.walkable
		for worker: Dictionary in view.workers:
			var cell := Vector2i(Vector2(worker.position).round())
			_check(walkable[cell.x + size.x * cell.y] == 1, "Workers stay inside the fine passages.")
			var previous: Dictionary = previous_workers.get(worker.id, {})
			if not previous.is_empty() and worker.activity == "drink" and worker.crop > previous.crop:
				liquid_trip_sources[worker.id] = "nectar" if cell == nectar_cell else "honeydew"
				if cell == nectar_cell and first_nectar_drink == 0:
					first_nectar_drink = tick
				if cell in honeydew_cells:
					honeydew_trips[worker.id] = worker.foraging_returns
					if first_honeydew_drink == 0:
						first_honeydew_drink = tick
				else:
					honeydew_trips.erase(worker.id)
			if worker.food_return_kind == "sugar":
				var expected: String = liquid_trip_sources.get(worker.id, "")
				_check(not expected.is_empty() and worker.food_return_source_kind == expected,
					"Liquid return identifies the actual collection site throughout the trip.")
				if not observed_liquid_returns.has(expected):
					observed_liquid_returns[expected] = true
					var liquid_snapshot := colony.capture()
					var restored := Colony.restore(bytes_to_var(var_to_bytes(liquid_snapshot)))
					_check(restored != null and restored.read_view() == view,
						"Liquid source identification survives a save and reload.")
					for worker_state: Dictionary in liquid_snapshot.workers:
						if worker_state.id == worker.id:
							worker_state.learned_path = PackedVector2Array()
					var unknown := Colony.restore(liquid_snapshot)
					if unknown != null:
						for unknown_worker: Dictionary in unknown.read_view().workers:
							if unknown_worker.id == worker.id:
								_check(unknown_worker.food_return_source_kind == "", "Unknown liquid sources have no assigned kind.")
					else:
						_check(false, "A saved worker can have an unknown learned route.")
			else:
				_check(worker.food_return_source_kind == "", "Only liquid returns expose a source kind.")
			if honeydew_trips.has(worker.id) and worker.foraging_returns > honeydew_trips[worker.id]:
				if first_honeydew_return == 0 and previous.crop > 0 and view.deliveries > previous_deliveries:
					first_honeydew_return = tick
				honeydew_trips.erase(worker.id)
			previous_workers[worker.id] = worker
			if worker.protein > 0:
				saw_protein = true
				if save_tick == 0:
					var snapshot := colony.capture()
					saved = Colony.restore(bytes_to_var(var_to_bytes(snapshot)))
					_check(saved != null and saved.read_view() == view, "The fine world restores with protein in transit.")
					var wrong_stock := snapshot.duplicate(true)
					wrong_stock.stocks[0] = 30
					_check(Colony.restore(wrong_stock) == null, "Nectar stock cannot exceed its starting limit.")
					var missing_protein := snapshot.duplicate(true)
					missing_protein.workers[0].erase("protein")
					_check(Colony.restore(missing_protein) == null, "A fine-world save requires individual protein state.")
					save_tick = tick
		for individual: Dictionary in view.brood_items:
			saw_growth = saw_growth or individual.stage == "pupa"
		if saved != null and tick > save_tick:
			saved.step()
			if tick == save_tick + 80:
				_check(saved.capture() == colony.capture(), "The fine saved world resumes deterministically.")
				saved = null
		if reached_goal_at == 0 and view.goal_met:
			reached_goal_at = tick
		previous_deliveries = view.deliveries
	var final := colony.read_view()
	_check(observed_liquid_returns.has("nectar") and observed_liquid_returns.has("honeydew"),
		"Both nectar and honeydew returns expose their source.")
	_check(saw_protein and saw_growth and final.protein_fed > 0, "Larvae grow after locally delivered insect protein.")
	_check(nectar_depleted_at > 0 and post_depletion_honeydew > 0 and reached_goal_at > 0,
		"After nectar runs out, honeydew can sustain the new colony.")
	_check(first_nectar_drink > 0 and first_honeydew_drink > 0 and first_honeydew_return > first_honeydew_drink,
		"A worker drinks honeydew and returns its crop to the nest chamber.")
	print(JSON.stringify({"seed": seed, "nectar_depleted": nectar_depleted_at, "honeydew_drop_ticks":
		post_depletion_honeydew, "protein_fed": final.protein_fed, "goal_tick": reached_goal_at,
		"first_nectar_drink": first_nectar_drink, "first_honeydew_drink": first_honeydew_drink,
		"first_honeydew_return": first_honeydew_return}))


func _check(condition: bool, description: String) -> void:
	if not condition:
		_failures += 1
		push_error(description)
