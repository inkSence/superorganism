extends "res://src/application/simulation/ports/outbound/colony_save_port.gd"

const FORMAT_VERSION := 4
const MAX_FILE_BYTES := 2 * 1024 * 1024

var _path: String


func _init(path: String) -> void:
	_path = path


func write(snapshot: Snapshot) -> Status:
	if snapshot == null:
		return Status.INVALID
	var colony := snapshot.to_record()
	colony.random = str(snapshot.random)
	_encode_numbers(colony)
	var record := {"version": FORMAT_VERSION, "colony": colony}
	var payload := JSON.stringify(record, "", true, true).to_utf8_buffer()
	if payload.is_empty() or payload.size() > MAX_FILE_BYTES:
		return Status.INVALID
	var temporary := "%s.%d.%d.tmp" % [_path, OS.get_process_id(), Time.get_ticks_usec()]
	var file := FileAccess.open(temporary, FileAccess.WRITE)
	if file == null:
		return Status.IO_FAILURE
	var stored := file.store_buffer(payload)
	file.flush()
	var error := file.get_error()
	file.close()
	if error == OK and (not stored or FileAccess.get_file_as_bytes(temporary) != payload):
		error = ERR_FILE_CANT_WRITE
	if error == OK:
		error = DirAccess.rename_absolute(temporary, _path)
	if error != OK:
		DirAccess.remove_absolute(temporary)
	return Status.SUCCESS if error == OK else Status.IO_FAILURE


func read() -> LoadResult:
	var file := FileAccess.open(_path, FileAccess.READ)
	if file == null:
		var error := FileAccess.get_open_error()
		return LoadResult.new(Status.NOT_FOUND if error == ERR_FILE_NOT_FOUND else Status.IO_FAILURE)
	var length := file.get_length()
	if length == 0 or length > MAX_FILE_BYTES:
		return LoadResult.new(Status.INVALID)
	var bytes := file.get_buffer(length)
	if bytes.size() != length or file.get_error() != OK:
		return LoadResult.new(Status.INVALID)
	var document := JSON.new()
	if document.parse(bytes.get_string_from_utf8()) != OK:
		return LoadResult.new(Status.INVALID)
	var record: Variant = document.data
	if not record is Dictionary or not Snapshot.is_safe_integer(record.get("version")):
		return LoadResult.new(Status.INVALID)
	if int(record.version) < 1 or int(record.version) > FORMAT_VERSION:
		return LoadResult.new(Status.UNSUPPORTED)
	var colony: Variant = record.get("colony")
	if (
		not colony is Dictionary or (int(record.version) == 1 and colony.has("founding"))
		or (int(record.version) < 3 and colony.has("earthworks"))
	):
		return LoadResult.new(Status.INVALID)
	var random: Variant = colony.get("random")
	if not random is String or not random.is_valid_int() or str(random.to_int()) != random:
		return LoadResult.new(Status.INVALID)
	colony.random = random.to_int()
	if not _decode_numbers(colony) or (int(record.version) < 4 and not _migrate_individuals(colony)):
		return LoadResult.new(Status.INVALID)
	var snapshot: Snapshot = Snapshot.from_record(colony)
	if snapshot == null:
		return LoadResult.new(Status.INVALID)
	return LoadResult.new(Status.SUCCESS, snapshot)


static func _migrate_individuals(colony: Dictionary) -> bool:
	var workers: Array = colony.workers
	var founding: Variant = colony.get("founding")
	if not colony.has("founding"):
		for worker: Dictionary in workers:
			worker["ant_id"] = worker.get("id")
			worker["size"] = 0
			worker["seeks_protein"] = false
		return true
	if not founding is Dictionary or workers.size() > 1000:
		return false
	var ids: Variant = founding.get("adult_ids")
	var sizes: Variant = founding.get("adult_sizes")
	var seekers: Variant = founding.get("protein_foragers")
	var counters: Variant = founding.get("counters")
	if (
		not ids is Array or not sizes is Array or not seekers is Array or not counters is Dictionary
		or ids.size() != workers.size() or sizes.size() != workers.size() or seekers.size() > workers.size()
	):
		return false
	for slot: int in workers.size():
		workers[slot]["ant_id"] = ids[slot]
		workers[slot]["size"] = sizes[slot]
		workers[slot]["seeks_protein"] = false
	for slot: Variant in seekers:
		if not _legacy_slot(slot, workers.size()) or workers[int(slot)].seeks_protein:
			return false
		workers[int(slot)].seeks_protein = true
	var partner: Variant = counters.get("worker_partner")
	if not Snapshot.is_safe_integer(partner):
		return false
	if int(partner) != -1:
		if not _legacy_slot(partner, workers.size()):
			return false
		counters.worker_partner = ids[int(partner)]
	if colony.has("earthworks"):
		var earthworks: Variant = colony.earthworks
		if not earthworks is Dictionary or not earthworks.get("jobs") is Array:
			return false
		for job: Variant in earthworks.jobs:
			if not job is Array or job.is_empty() or not _legacy_slot(job[0], workers.size()):
				return false
			job[0] = ids[int(job[0])]
	return true


static func _legacy_slot(value: Variant, count: int) -> bool:
	return Snapshot.is_safe_integer(value) and value >= 0 and value < count


static func _encode_numbers(colony: Dictionary) -> void:
	colony.nursery.queen = _encode_double(colony.nursery.queen)
	for worker: Dictionary in colony.workers:
		for key: String in Snapshot.WORKER_NUMBERS:
			worker[key] = _encode_double(worker[key])
	for sample: Dictionary in colony.trails:
		sample.strength = _encode_double(sample.strength)


static func _decode_numbers(colony: Dictionary) -> bool:
	if not _decode_field(colony.get("nursery"), "queen"):
		return false
	if not colony.get("workers") is Array or not colony.get("trails") is Array:
		return false
	for worker: Variant in colony.workers:
		for key: String in Snapshot.WORKER_NUMBERS:
			if not _decode_field(worker, key):
				return false
	for sample: Variant in colony.trails:
		if not _decode_field(sample, "strength"):
			return false
	return true


# Big-endian IEEE 754 binary64, written as 16 hexadecimal digits.
static func _encode_double(value: float) -> String:
	var bytes := PackedByteArray()
	bytes.resize(8)
	bytes.encode_double(0, value)
	bytes.reverse()
	return bytes.hex_encode()


static func _decode_field(record: Variant, key: String) -> bool:
	if not record is Dictionary:
		return false
	var value: Variant = record.get(key)
	if not value is String or value.length() != 16:
		return false
	for digit: String in value:
		if not "0123456789abcdef".contains(digit):
			return false
	var bytes: PackedByteArray = value.hex_decode()
	bytes.reverse()
	var number := bytes.decode_double(0)
	if not is_finite(number):
		return false
	record[key] = number
	return true
