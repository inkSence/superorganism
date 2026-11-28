extends RefCounted


func write(_snapshot: Dictionary) -> Error:
	return ERR_UNAVAILABLE


func read() -> Dictionary:
	return {"error": ERR_UNAVAILABLE}
