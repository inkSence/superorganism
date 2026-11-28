class_name Excavation
extends RefCounted

const Terrain = preload("res://src/domain/colony/terrain.gd")
const NO_CELL := Vector2i(-1, -1)
const FIRST_CELL := Vector2i(20, 17)
const LAST_CELL := Vector2i(28, 19)
const MAX_OPENED := 14

var _terrain: Terrain
var _opened: Array[Vector2i] = []
var _loads: Dictionary = {}
var _piles: Dictionary = {}
var _deposited := 0


func _init(terrain: Terrain) -> void:
	_terrain = terrain


func target_from(origin: Vector2i) -> Vector2i:
	if not _terrain.contains(origin) or _opened.size() >= MAX_OPENED * _terrain.resolution * _terrain.resolution:
		return NO_CELL
	var best := NO_CELL
	var best_score := -1
	for direction: Vector2i in Terrain.DIRECTIONS:
		for distance in range(1, 5 if _terrain.micro else 2):
			var cell: Vector2i = origin + direction * distance
			if _terrain.contains(cell):
				continue
			if not is_earth_cell(cell, _terrain.fine, _terrain.micro):
				break
			if _terrain.micro and _micro_dig_cells(origin, cell).is_empty():
				break
			var score := 0
			for neighbor_direction: Vector2i in Terrain.DIRECTIONS:
				if _terrain.contains(cell + neighbor_direction):
					score += 1
			if score > best_score or (score == best_score and (cell.y < best.y or (cell.y == best.y and cell.x < best.x))):
				best = cell
				best_score = score
			break
	return best


func dig(origin: Vector2i, target: Vector2i, worker_id: int) -> bool:
	if worker_id < 0 or _loads.has(worker_id) or _opened.size() >= MAX_OPENED * _terrain.resolution * _terrain.resolution:
		return false
	if not _terrain.contains(origin) or not is_earth_cell(target, _terrain.fine, _terrain.micro) or not can_reach_target(origin, target):
		return false
	if _terrain.micro:
		var cells := _micro_dig_cells(origin, target)
		if cells.is_empty():
			return false
		for cell: Vector2i in cells:
			_terrain.open(cell)
			_opened.append(cell)
	else:
		if not _terrain.open(target):
			return false
		_opened.append(target)
	_loads[worker_id] = true
	return true


func deposit(origin: Vector2i, worker_id: int) -> bool:
	if not _terrain.contains(origin) or not _loads.has(worker_id):
		return false
	_loads.erase(worker_id)
	_piles[origin] = int(_piles.get(origin, 0)) + 1
	_deposited += 1
	return true


func has_load(worker_id: int) -> bool:
	return _loads.has(worker_id)


func carriers() -> Array[int]:
	var result: Array[int] = []
	for id: Variant in _loads.keys():
		result.append(int(id))
	result.sort()
	return result


func read_view() -> Dictionary:
	var piles: Array[Dictionary] = []
	var cells: Array = _piles.keys()
	cells.sort_custom(func(a: Vector2i, b: Vector2i) -> bool: return a.y < b.y or (a.y == b.y and a.x < b.x))
	for cell: Vector2i in cells:
		piles.append({"cell": cell, "units": _piles[cell]})
	return {"opened": _opened.size(), "carried": _loads.size(), "carried_by": carriers(),
		"deposited": _deposited, "piles": piles}


func capture() -> Dictionary:
	var ids: Array = _loads.keys()
	ids.sort()
	var piles: Array[Dictionary] = read_view().piles
	return {"opened_cells": _opened.duplicate(), "carried_by": ids, "deposited": _deposited, "piles": piles}


static func restore(snapshot: Dictionary, terrain: Terrain) -> Excavation:
	if not snapshot.has_all(["opened_cells", "carried_by", "deposited", "piles"]):
		return null
	var cells: Variant = snapshot.opened_cells
	var carried: Variant = snapshot.carried_by
	var piles: Variant = snapshot.piles
	var deposited: Variant = snapshot.deposited
	var cells_per_load: int = terrain.resolution * terrain.resolution
	if (
		not cells is Array or cells.size() > MAX_OPENED * cells_per_load
		or not carried is Array or carried.size() > cells.size() / cells_per_load
		or not piles is Array or piles.size() > cells.size() / cells_per_load
	):
		return null
	if typeof(deposited) != TYPE_INT or deposited < 0 or deposited > cells.size() / cells_per_load:
		return null
	var staged: Dictionary = {}
	for cell_value: Variant in cells:
		if not cell_value is Vector2i:
			return null
		var cell: Vector2i = cell_value
		if not is_earth_cell(cell, terrain.fine, terrain.micro) or terrain.contains(cell) or staged.has(cell):
			return null
		var adjacent := false
		for direction: Vector2i in Terrain.DIRECTIONS:
			var neighbor: Vector2i = cell + direction
			if terrain.contains(neighbor) or staged.has(neighbor):
				adjacent = true
				break
		if not adjacent:
			return null
		staged[cell] = true
	var loads: Dictionary = {}
	for id: Variant in carried:
		if typeof(id) != TYPE_INT or id < 0 or loads.has(id):
			return null
		loads[id] = true
	var restored_piles: Dictionary = {}
	var total := 0
	for pile: Variant in piles:
		if not pile is Dictionary or not pile.has_all(["cell", "units"]) or not pile.cell is Vector2i or typeof(pile.units) != TYPE_INT:
			return null
		var cell: Vector2i = pile.cell
		var units: int = pile.units
		if (
			(not terrain.contains(cell) and not staged.has(cell))
			or units <= 0 or units > deposited or restored_piles.has(cell)
		):
			return null
		restored_piles[cell] = units
		total += units
	if deposited != total or (deposited + loads.size()) * cells_per_load != cells.size():
		return null
	var result := new(terrain)
	for cell: Vector2i in cells:
		terrain.open(cell)
		result._opened.append(cell)
	result._loads = loads
	result._piles = restored_piles
	result._deposited = deposited
	return result


static func is_earth_cell(cell: Vector2i, fine: bool = false, micro: bool = false) -> bool:
	if micro:
		cell /= 4
	var first := Vector2i(40, 33) if fine else FIRST_CELL
	var last := Vector2i(56, 38) if fine else LAST_CELL
	return cell.x >= first.x and cell.x <= last.x and cell.y >= first.y and cell.y <= last.y


func _micro_dig_cells(origin: Vector2i, target: Vector2i) -> Array[Vector2i]:
	var result: Array[Vector2i] = []
	if not can_reach_target(origin, target) or _terrain.contains(target) or not is_earth_cell(target, true, true):
		return result
	result.append(target)
	var delta := target - origin
	var normal := Vector2i(signi(delta.x), signi(delta.y))
	var tangent := Vector2i(-normal.y, normal.x)
	for direction: Vector2i in [tangent, -tangent]:
		for distance in range(1, 16):
			var cell := target + direction * distance
			if _terrain.contains(cell) or not is_earth_cell(cell, true, true):
				break
			result.append(cell)
			if result.size() == 16:
				return result
	result.clear()
	return result


func can_reach_target(origin: Vector2i, target: Vector2i) -> bool:
	if not _terrain.contains(origin):
		return false
	var delta := target - origin
	var distance := absi(delta.x) + absi(delta.y)
	if distance < 1 or distance > (4 if _terrain.micro else 1) or (delta.x != 0 and delta.y != 0):
		return false
	var direction := Vector2i(signi(delta.x), signi(delta.y))
	for step in range(1, distance):
		if not _terrain.contains(origin + direction * step):
			return false
	return true
