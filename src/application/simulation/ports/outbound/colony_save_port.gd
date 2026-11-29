extends RefCounted

const Snapshot = preload("res://src/domain/simulation/state/colony_snapshot.gd")

enum Status { SUCCESS, NOT_FOUND, INVALID, UNSUPPORTED, IO_FAILURE, UNAVAILABLE }


class LoadResult:
	var status: Status
	var snapshot: Snapshot

	func _init(result: Status, state: Snapshot = null) -> void:
		status = result
		snapshot = state


func write(_snapshot: Snapshot) -> Status:
	return Status.UNAVAILABLE


func read() -> LoadResult:
	return LoadResult.new(Status.UNAVAILABLE)
