extends SceneTree

const Terrain = preload("res://src/domain/colony/terrain.gd")
const Excavation = preload("res://src/domain/colony/excavation.gd")


func _initialize() -> void:
	var terrain = Terrain.new()
	var excavation = Excavation.new(terrain)
	var origin := Terrain.NEST
	var first: Vector2i = excavation.target_from(origin)
	assert(first != Excavation.NO_CELL)
	assert(not terrain.contains(first))
	assert(excavation.dig(origin, first, 7))
	origin = first
	assert(terrain.contains(first))
	assert(excavation.has_load(7))
	assert(excavation.read_view().carried_by == [7])
	assert(not excavation.dig(origin, first, 7))
	assert(excavation.deposit(origin, 7))
	assert(not excavation.has_load(7))
	assert(not excavation.deposit(origin, 7))
	var view: Dictionary = excavation.read_view()
	assert(view.opened == 1 and view.carried == 0 and view.deposited == 1)
	assert(view.carried_by.is_empty() and view.piles == [{"cell": first, "units": 1}])
	var restored_terrain = Terrain.new()
	var restored = Excavation.restore(excavation.capture(), restored_terrain)
	assert(restored != null)
	assert(restored_terrain.contains(first))
	assert(restored.read_view() == view)
	for worker_id in range(20, 40):
		var target: Vector2i = excavation.target_from(origin)
		if target == Excavation.NO_CELL:
			break
		assert(excavation.dig(origin, target, worker_id))
		origin = target
	assert(excavation.read_view().opened == Excavation.MAX_OPENED)
	assert(excavation.target_from(origin) == Excavation.NO_CELL)
	_test_restore_rejects_invalid_snapshots()
	_test_planned_target_remains_valid()
	_test_micro_excavation()
	print("Excavation domain tests passed.")
	quit(0)


func _test_restore_rejects_invalid_snapshots() -> void:
	var first := Vector2i(24, 17)
	var valid := {"opened_cells": [first], "carried_by": [7], "deposited": 0, "piles": []}
	var invalid: Array[Dictionary] = []
	var missing: Dictionary = valid.duplicate(true)
	missing.erase("deposited")
	invalid.append(missing)
	for change: Dictionary in [
		{"opened_cells": [first, first]},
		{"carried_by": [7, 7]},
		{"carried_by": [-1]},
		{"carried_by": []},
		{"deposited": 0.0},
		{"carried_by": [], "deposited": 2, "piles": [{"cell": first, "units": 1}, {"cell": first, "units": 1}]},
		{"carried_by": [], "deposited": 1, "piles": [{"cell": first, "units": 1.0}]},
		{"carried_by": [], "deposited": 1, "piles": [{"cell": Vector2i(0, 0), "units": 1}]},
	]:
		var snapshot: Dictionary = valid.duplicate(true)
		snapshot.merge(change, true)
		invalid.append(snapshot)
	for snapshot: Dictionary in invalid:
		var terrain = Terrain.new()
		var before: PackedByteArray = terrain.read_walkable()
		assert(Excavation.restore(snapshot, terrain) == null)
		assert(terrain.read_walkable() == before)


func _test_planned_target_remains_valid() -> void:
	var terrain = Terrain.new()
	var excavation = Excavation.new(terrain)
	var first: Vector2i = excavation.target_from(Terrain.NEST)
	assert(excavation.dig(Terrain.NEST, first, 1))
	var planned: Vector2i = excavation.target_from(first)
	assert(terrain.open(Vector2i(25, 18)))
	assert(excavation.target_from(first) != planned)
	assert(excavation.dig(first, planned, 2))


func _test_micro_excavation() -> void:
	var terrain := Terrain.new(false, true)
	var excavation := Excavation.new(terrain)
	var origin := terrain.nest
	var target := excavation.target_from(origin)
	assert(target == Vector2i(193, 132) and excavation.can_reach_target(origin, target))
	assert(excavation.dig(origin, target, 7))
	var snapshot: Dictionary = excavation.capture()
	assert(snapshot.opened_cells.size() == 16 and snapshot.carried_by == [7])
	for cell: Vector2i in snapshot.opened_cells:
		assert(cell.y == target.y and terrain.contains(cell))
	var restored_terrain := Terrain.new(false, true)
	var restored := Excavation.restore(snapshot, restored_terrain)
	assert(restored != null and restored.capture() == snapshot)
	assert(restored.deposit(origin, 7))
	assert(Excavation.restore(restored.capture(), Terrain.new(false, true)) != null)
	var invalid: Dictionary = snapshot.duplicate(true)
	invalid.opened_cells.pop_back()
	assert(Excavation.restore(invalid, Terrain.new(false, true)) == null)
