extends SceneTree

const ColonySession = preload("res://src/application/colony_session.gd")
const ColonySaveFile = preload("res://src/adapters/outbound/colony_save_file.gd")

var _failed := 0
var _path := ""


func _initialize() -> void:
	_path = "user://colony-test-%d-%d.save" % [OS.get_process_id(), Time.get_ticks_usec()]
	var saves := ColonySaveFile.new(_path)
	var original := ColonySession.new(saves, 77)
	_expect(original.load_saved() == ERR_FILE_NOT_FOUND, "Missing slot returns an error")
	original.set_behavior(1)
	original.set_morphology(1)
	for _tick in 180:
		original.step()
	_expect(original.save() == OK, "A complete colony can be saved")
	for _tick in 5:
		original.step()
	_expect(original.save() == OK, "A second save replaces the slot")
	var oversized := PackedByteArray()
	oversized.resize(ColonySaveFile.MAX_FILE_BYTES)
	_expect(saves.write({"oversized": oversized}) == ERR_INVALID_DATA, "Oversize is rejected before replacement")

	var resumed := ColonySession.new(ColonySaveFile.new(_path), 9)
	_expect(resumed.load_saved() == OK, "A new session can load the slot")
	_expect(original.read_view() == resumed.read_view(), "Load restores the complete read model")
	for _tick in 100:
		original.step()
		resumed.step()
	_expect(original.read_view() == resumed.read_view(), "Resumed random steps match the original")

	var prior := resumed.read_view()
	_write_record({"version": 2, "colony": {}})
	_expect(resumed.load_saved() == ERR_UNAVAILABLE, "Unknown format is rejected")
	_expect(prior == resumed.read_view(), "An unsupported version preserves the running colony")
	_write_record({"version": 1, "colony": {"tick": -1}})
	_expect(resumed.load_saved() == ERR_FILE_CORRUPT, "Invalid domain data is rejected")
	_expect(prior == resumed.read_view(), "Invalid domain data preserves the running colony")
	var malformed := FileAccess.open(_path, FileAccess.WRITE)
	malformed.store_32(100)
	malformed.store_32(1)
	malformed.close()
	_expect(resumed.load_saved() == ERR_FILE_CORRUPT, "Truncated data is rejected")
	DirAccess.remove_absolute(_path)
	if _failed == 0:
		print("Colony save tests passed.")
	quit(0 if _failed == 0 else 1)


func _write_record(record: Dictionary) -> void:
	var file := FileAccess.open(_path, FileAccess.WRITE)
	file.store_var(record, false)
	file.close()


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_failed += 1
		push_error(message)
