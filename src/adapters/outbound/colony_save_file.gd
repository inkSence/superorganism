extends "res://src/application/colony_save_port.gd"

const FORMAT_VERSION := 1
const MAX_FILE_BYTES := 2 * 1024 * 1024

var _path: String


func _init(path: String = "user://colony.save") -> void:
	_path = path


func write(snapshot: Dictionary) -> Error:
	var payload := var_to_bytes({"version": FORMAT_VERSION, "colony": snapshot})
	if payload.is_empty() or payload.size() + 4 > MAX_FILE_BYTES:
		return ERR_INVALID_DATA
	var temporary := "%s.%d.%d.tmp" % [_path, OS.get_process_id(), Time.get_ticks_usec()]
	var file := FileAccess.open(temporary, FileAccess.WRITE)
	if file == null:
		return FileAccess.get_open_error()
	var stored := file.store_32(payload.size()) and file.store_buffer(payload)
	file.flush()
	var error := file.get_error()
	file.close()
	if error == OK and (not stored or not _matches_payload(temporary, payload)):
		error = ERR_FILE_CANT_WRITE
	if error == OK:
		error = DirAccess.rename_absolute(temporary, _path)
	if error != OK:
		DirAccess.remove_absolute(temporary)
	return error


func _matches_payload(temporary: String, payload: PackedByteArray) -> bool:
	var staged := FileAccess.get_file_as_bytes(temporary)
	return (
		staged.size() == payload.size() + 4
		and staged.decode_u32(0) == payload.size()
		and staged.slice(4) == payload
	)


func read() -> Dictionary:
	var file := FileAccess.open(_path, FileAccess.READ)
	if file == null:
		return {"error": FileAccess.get_open_error()}
	if file.get_length() < 4 or file.get_length() > MAX_FILE_BYTES:
		return {"error": ERR_FILE_CORRUPT}

	# Validate the length prefix before decoding Godot's data-only Variant envelope.
	var payload_size := file.get_32()
	if payload_size == 0 or payload_size != file.get_length() - 4:
		return {"error": ERR_FILE_CORRUPT}
	var record: Variant = bytes_to_var(file.get_buffer(payload_size))
	if file.get_error() != OK or not record is Dictionary or not record.get("version") is int:
		return {"error": ERR_FILE_CORRUPT}
	if record["version"] != FORMAT_VERSION:
		return {"error": ERR_UNAVAILABLE}
	var snapshot: Variant = record.get("colony")
	if not snapshot is Dictionary:
		return {"error": ERR_FILE_CORRUPT}
	return {"error": OK, "snapshot": snapshot}
