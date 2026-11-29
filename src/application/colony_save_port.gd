extends RefCounted

const Snapshot = preload("res://src/domain/nest_3d/colony_snapshot.gd")


class LoadResult:
	var error: Error
	var snapshot: Snapshot

	func _init(status: Error, state: Snapshot = null) -> void:
		error = status
		snapshot = state


func write(_snapshot: Snapshot) -> Error:
	return ERR_UNAVAILABLE


func read() -> LoadResult:
	return LoadResult.new(ERR_UNAVAILABLE)
