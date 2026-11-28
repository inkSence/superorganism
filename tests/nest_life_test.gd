extends SceneTree

const Colony = preload("res://src/domain/colony/colony_world.gd")

var _failures := 0


func _initialize() -> void:
	_test_p0_migration()
	for seed: int in [17, 42, 73]:
		_observe_nest(seed)
	if _failures == 0:
		print("Nest life integration tests passed.")
	quit(0 if _failures == 0 else 1)


func _test_p0_migration() -> void:
	var snapshot := Colony.new(42, Colony.Scenario.NATURAL).capture()
	var unversioned := snapshot.duplicate(true)
	unversioned.erase("nest_life_version")
	_check(Colony.restore(unversioned) != null, "Previously saved unversioned nests still load.")
	snapshot.erase("nest_life")
	_check(Colony.restore(snapshot) == null, "A versioned idle snapshot still requires its nest state.")
	snapshot.erase("nest_life_version")
	snapshot.next_id = 13
	snapshot.brood.append({"id": 12, "body": 0, "age": 30})
	var migrated := Colony.restore(snapshot)
	_check(migrated != null, "A P0-shaped natural snapshot still migrates.")
	if migrated != null:
		var brood: Dictionary = migrated.capture().brood[0]
		_check(brood.id == 12 and brood.age == 30, "A migrated larva keeps its identity and age.")
	var care := snapshot.duplicate(true)
	care.workers[0].activity = "care"
	_check(Colony.restore(care) == null, "Queen or brood care requires nest state even without P1 brood fields.")


func _observe_nest(seed: int) -> void:
	var colony := Colony.new(seed, Colony.Scenario.NATURAL)
	var original := colony.read_view()
	var initial_passages: int = original.walkable.count(1)
	var stages := {}
	var restored_phases := {}
	var pending: Array[Dictionary] = []
	var eggs := 0
	var larval_feedings := 0
	var worker_births := 0
	var previous_brood := {}
	var seen_workers := {}
	var transported := {}
	var newly_laid := {}
	for worker: Dictionary in original.workers:
		seen_workers[worker.id] = true

	for _tick in range(2000):
		colony.step()
		for check: Dictionary in pending:
			if check.remaining > 0:
				check.copy.step()
				check.remaining -= 1
				if check.remaining == 0:
					_check(check.copy.capture() == colony.capture(),
						"Restored colony matches uninterrupted play after " + check.phase)
		var view := colony.read_view()
		var workers := {}
		var diggers := false
		for worker: Dictionary in view.workers:
			workers[worker.id] = worker
			diggers = diggers or worker.activity == "dig"
			if not seen_workers.has(worker.id):
				_check(previous_brood.get(worker.id) == "pupa", "A new worker must emerge from its own pupa.")
				seen_workers[worker.id] = true
				worker_births += 1
		previous_brood.clear()
		for individual: Dictionary in view.brood_items:
			previous_brood[individual.id] = individual.stage
			stages[individual.stage] = true
			if not newly_laid.has(individual.id):
				_check(individual.stage == "egg" and view.queen.activity == "lay", "New brood originates at the queen.")
				newly_laid[individual.id] = true
				eggs += 1
			if individual.status == "feeding":
				larval_feedings += 1
			if individual.carrier_id >= 0:
				var worker: Dictionary = workers.get(individual.carrier_id, {})
				_check(worker.get("activity") == "carry_brood" and worker.get("position") == individual.position,
					"Brood travels with its individual carrier.")
				transported[individual.id] = true
				_probe_restore(colony, restored_phases, pending, "carried brood")
		var soil: Dictionary = view.excavation
		_check(soil.opened == soil.carried + soil.deposited and view.walkable.count(1) - initial_passages == soil.opened,
			"Each new passage consumes exactly one pellet of earth.")
		if soil.carried > 0:
			_probe_restore(colony, restored_phases, pending, "carried soil")
		if diggers:
			_probe_restore(colony, restored_phases, pending, "active dig")
	var view := colony.read_view()
	_check(stages.size() == 3 and eggs > 1 and larval_feedings > 0 and worker_births > 0,
		"The scenario produces eggs, local larval feeding, pupae and workers.")
	_check(not transported.is_empty() and view.excavation.deposited > 0 and restored_phases.size() == 3,
		"The scenario transports brood and deposits excavated pellets, including saved intermediate states.")
	print(JSON.stringify({"seed": seed, "ticks": view.tick, "eggs": eggs, "feeding_ticks": larval_feedings,
		"workers_emerged": worker_births, "brood_carried": transported.size(),
		"cells_opened": view.excavation.opened, "pellets_deposited": view.excavation.deposited,
		"goal_met": view.goal_met}))


func _probe_restore(colony: Colony, phases: Dictionary, pending: Array[Dictionary], phase: String) -> void:
	if phases.has(phase):
		return
	phases[phase] = true
	var snapshot := colony.capture()
	var missing_nest := snapshot.duplicate(true)
	missing_nest.erase("nest_life")
	missing_nest.erase("nest_life_version")
	_check(Colony.restore(missing_nest) == null, "Missing nest state must be rejected during " + phase)
	# Isolate the activity guard from the P1 brood fields guard.
	for individual: Dictionary in missing_nest.brood:
		for key: String in ["cell", "growth_ticks", "care_ticks", "status", "carrier_id", "target_cell"]:
			individual.erase(key)
	_check(Colony.restore(missing_nest) == null, "Nest work without nest state must be rejected during " + phase)
	var copy := Colony.restore(bytes_to_var(var_to_bytes(snapshot)))
	_check(copy != null, "A valid snapshot must load during " + phase)
	if copy == null:
		return
	_check(copy.read_view() == colony.read_view() and copy.capture() == snapshot,
		"Restored state must exactly match the original during " + phase)
	pending.append({"copy": copy, "remaining": 24, "phase": phase})
	var orphaned := snapshot.duplicate(true)
	match phase:
		"active dig":
			orphaned.nest_life.dig_targets.clear()
		"carried brood":
			orphaned.brood = orphaned.brood.filter(func(individual: Dictionary) -> bool:
				return individual.carrier_id == -1)
		"carried soil":
			var excavation: Dictionary = orphaned.nest_life.excavation
			var removed: int = excavation.carried_by.size()
			excavation.carried_by.clear()
			excavation.deposited += removed
			if excavation.piles.is_empty():
				excavation.piles.append({"cell": snapshot.nest_life.queen.cell, "units": removed})
			else:
				excavation.piles[0].units += removed
	_check(Colony.restore(orphaned) == null, "Restoring rejects an orphaned phase: " + phase)


func _check(condition: bool, message: String) -> void:
	if not condition:
		_failures += 1
		push_error(message)
