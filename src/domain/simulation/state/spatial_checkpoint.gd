extends RefCounted

const Snapshot = preload("res://src/domain/simulation/state/colony_snapshot.gd")


# Convert the existing simulation's coordinate types at its state boundary.
static func capture(state: Dictionary) -> Snapshot:
	state.layout = state.schema
	state.erase("schema")
	state.opened = _to_path(state.opened)
	var trails: Array[Dictionary] = []
	for cell: Vector3i in state.trails:
		trails.append({"cell": _to_cell(cell), "strength": state.trails[cell]})
	state.trails = trails
	for worker: Dictionary in state.workers:
		for key: String in Snapshot.WORKER_CELLS:
			worker[key] = _to_cell(worker[key])
		for key: String in Snapshot.WORKER_PATHS:
			worker[key] = _to_path(worker[key])
	return Snapshot.from_record(state)


static func reconstruct(snapshot: Snapshot) -> Dictionary:
	var state := snapshot.to_record()
	state.schema = snapshot.layout
	state.erase("layout")
	state.opened = _from_path(snapshot.opened)
	var trails: Dictionary[Vector3i, float] = {}
	# Preserve insertion order because diffusion accumulates in this order.
	for sample: Snapshot.TrailSample in snapshot.trails:
		var cell := _from_cell(sample.cell)
		if trails.has(cell):
			return {}
		trails[cell] = sample.strength
	state.trails = trails
	for index: int in snapshot.workers.size():
		var worker := snapshot.workers[index]
		var record: Dictionary = state.workers[index]
		for key: String in Snapshot.WORKER_CELLS:
			record[key] = _from_cell(worker.get(key))
		for key: String in Snapshot.WORKER_PATHS:
			record[key] = _from_path(worker.get(key))
	return state


static func _to_cell(cell: Vector3i) -> Array[int]:
	return [cell.x, cell.y, cell.z]


static func _to_path(cells: Array) -> Array[Array]:
	var path: Array[Array] = []
	for cell: Vector3i in cells:
		path.append(_to_cell(cell))
	return path


static func _from_cell(cell: Snapshot.Cell) -> Vector3i:
	return Vector3i(cell.x, cell.y, cell.z)


static func _from_path(cells: Array[Snapshot.Cell]) -> Array[Vector3i]:
	var path: Array[Vector3i] = []
	for cell: Snapshot.Cell in cells:
		path.append(_from_cell(cell))
	return path
