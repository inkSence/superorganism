extends SceneTree

const World = preload("res://src/domain/nest_3d/nest_world.gd")
const Earthworks = preload("res://src/domain/nest_3d/earthworks.gd")
const Founding = preload("res://src/domain/nest_3d/colony_founding.gd")
const Terrain = preload("res://src/domain/nest_3d/volume_terrain.gd")
const Ant = preload("res://src/domain/colony/ant.gd")
const Worker = preload("res://src/domain/nest_3d/nest_worker.gd")
const Design = preload("res://src/domain/colony/body_design.gd")
const Clock = preload("res://src/application/simulation_clock.gd")
const SaveFile = preload("res://src/adapters/outbound/colony_save_file.gd")

var _errors := 0


func _initialize() -> void:
	for seed: int in [17, 42, 73]:
		_check_lifecycle(seed)
	_check_limited_brood()
	_check_social_feedback()
	_check_save()
	_check_legacy_identity()
	_check_time_acceleration()
	if _errors == 0:
		print("Colony founding, biological experiments and persistence passed.")
	quit(0 if _errors == 0 else 1)


func _check_lifecycle(seed: int) -> void:
	var world: World = World.founding(Earthworks.new(2.0, 1), seed)
	var colony := world._founding
	_expect(world._workers.is_empty() and colony.queen.y == Founding.SURFACE
		and world._terrain.revision() == 0, "A lone queen starts above untouched earth")
	var seal_revision := -1
	var external_stock: Array[int] = []
	var closed_time := 0
	var reopen_time := 0
	var worker_care := 0
	var claustral_excursions := 0
	var seen_transport := false
	var seen_feeding := false
	var first_return := 0
	var first_ant: Ant
	var first_ant_stages: Array[String] = []
	var followed_into_adulthood := false
	for tick: int in 5000:
		var previous_action := colony.queen.activity
		world.step()
		for child: Founding.Brood in colony.brood:
			if child.ant.id != 0:
				continue
			if first_ant == null:
				first_ant = child.ant
			if not first_ant_stages.has(child.ant.stage_name()):
				first_ant_stages.append(child.ant.stage_name())
		if not followed_into_adulthood and first_ant != null and first_ant.stage == Ant.Stage.ADULT:
			followed_into_adulthood = world._workers.any(func(worker: Worker) -> bool: return worker.ant == first_ant)
		seen_transport = seen_transport or colony.queen.earth
		seen_feeding = seen_feeding or colony.queen.activity == "feed"
		if colony.seal_at >= 0 and seal_revision < 0:
			closed_time = tick + 1
			seal_revision = world._terrain.revision()
			_expect(colony.dug == Founding.DIGS and colony.loose_surface + 1 == colony.dug, "All soil is tracked")
			_expect(world._terrain.is_earth(colony.mouth()) and world._terrain.surface_exit() == Terrain.NO_CELL,
				"A real voxel seals the entrance")
			_expect(not _reachable(world._terrain, colony.queen_cell(), colony.mouth() + Vector3i.UP),
				"The sealed chamber has no passage to the surface")
			_expect(not world._terrain.changed_blocks(seal_revision - 1).is_empty(), "Closure refreshes mesh blocks")
			for stock in world._sources.values():
				external_stock.append(stock.stock())
		if seal_revision >= 0 and not colony.reopened and colony.queen.y == Founding.SURFACE:
			claustral_excursions += 1
		if colony.first_hatch >= 0 and colony.first_worker < 0:
			_expect(world._workers.is_empty(), "Freshly hatched workers cannot walk yet")
		if colony.reopened and reopen_time == 0:
			reopen_time = tick + 1
			_expect(world._terrain.revision() > seal_revision and world._terrain.surface_exit() == colony.mouth(),
				"Workers reopen the same entrance")
			_expect(_reachable(world._terrain, colony.den(), colony.mouth() + Vector3i.UP),
				"The chamber can reach the surface only after the plug is moved")
			var sources := world._sources.values()
			for index: int in sources.size():
				_expect(sources[index].stock() == external_stock[index], "First workers grow without external food")
		if colony.first_food >= 0 and first_return == 0:
			first_return = tick + 1
			_expect(previous_action == "receive", "The milestone coincides with a local transfer")
		for worker: Worker in world._workers:
			worker_care += int(worker.current_activity() == "care")
	_expect(seen_transport and seen_feeding and claustral_excursions == 0, "The queen carries earth, feeds brood and stays inside")
	_expect(colony.queen.energy + colony.queen.fat < Founding.Queen.INITIAL_ENERGY + Founding.Queen.INITIAL_FAT
		and colony.queen.muscle < Founding.Queen.INITIAL_MUSCLE, "Founding uses reserves and flight muscle")
	_expect(closed_time > 0 and colony.first_hatch > closed_time and colony.first_worker > colony.first_hatch
		and reopen_time >= colony.first_worker and first_return > reopen_time, "Milestones follow the actual founding order")
	var adult_sizes: Array[int] = []
	for worker: Worker in world._workers:
		adult_sizes.append(worker.ant.body.size_per_mille)
	_expect(adult_sizes.size() > 4 and adult_sizes.max() > adult_sizes[0]
		and colony.next_id == colony.brood.size() + world._workers.size(),
		"Development yields small first workers and larger later workers")
	_expect(worker_care > 0 and world.read_view().earthworks.removed > 0, "Workers later care for brood and expand the chamber")
	_expect(first_ant_stages == ["egg", "larva", "pupa", "callow"] and followed_into_adulthood,
		"The first egg remains the same Ant through maturation and joins the workers")
	_expect(colony.queen.ant.role == Ant.Role.QUEEN and colony.queen.ant.id == Ant.QUEEN_ID,
		"The founding queen is an adult Ant with a separate identity")
	print("Seed %d · closure %d · hatch %d · mobile %d · open %d · feed %d · workers %d · care ticks %d"
		% [seed, closed_time, colony.first_hatch, colony.first_worker, reopen_time, first_return, colony.born, worker_care])


func _check_limited_brood() -> void:
	var nourished := Founding.Brood.new(0, 0, 0)
	var deprived := Founding.Brood.new(1, 0, 0)
	var cool := Founding.Brood.new(2, 0, 0)
	for tick: int in 1500:
		for child in [nourished, deprived, cool]:
			child.groom()
		if nourished.needs_food():
			nourished.feed(3)
		if cool.needs_food():
			cool.feed(3)
		nourished.tick(tick, 23)
		deprived.tick(tick, 23)
		cool.tick(tick, 17)
	_expect(nourished.ready() and deprived.ant.stage == Ant.Stage.LARVA and not cool.ready(),
		"Food deprivation stalls a larva and cooler conditions slow development")


func _check_social_feedback() -> void:
	var world: World = World.founding(Earthworks.new(2.0, 1), 42)
	while world._founding.seal_at < 0 and world._tick < 600:
		world.step()
	var colony := world._founding
	for tick: int in 25:
		world.step()
	colony.next_egg = world._tick + 145
	colony.brood.clear()
	var child := Founding.Brood.new(0, 0, colony.site + 2, Founding.Brood.PUPA_END - 20)
	child.care = 55
	colony.brood.append(child)
	colony.next_id = 1
	colony.queen.begin("rest", 1)
	var data := world.capture()
	var alone := World.restore(Earthworks.new(2.0, 1), data)
	_expect(alone != null, "A controlled care fixture can be reconstructed")
	if alone == null:
		return
	var helper := Worker.new(0, Ant.adult_worker(0, Design.new(0)), colony.den(), world._terrain.cell_size())
	helper.service("care")
	var another := Worker.new(1, Ant.adult_worker(1, Design.new(0)), colony.den() + Vector3i.RIGHT, world._terrain.cell_size())
	another.service("care")
	var separated := Worker.new(2, Ant.adult_worker(2, Design.new(0)), colony.mouth() + Vector3i.UP, world._terrain.cell_size())
	var group: Array[Worker] = [separated]
	var old_column := colony.queen.x
	colony.queen.x = colony.site
	colony.queen.y = Founding.SURFACE - 2
	colony._sample_social_support(world._terrain, group)
	_expect(colony.queen.support == 0, "A nearby worker across the sealed entrance does not influence the queen")
	colony.queen.x = old_column
	colony.queen.y = Founding.CHAMBER
	group.assign([helper])
	for sample: int in 6:
		colony._sample_social_support(world._terrain, group)
	var single_support := colony.queen.support
	group.append(another)
	for sample: int in 6:
		colony._sample_social_support(world._terrain, group)
	_expect(single_support > 0 and colony.queen.support > single_support, "Local contact and nursing increase support")
	var empty: Array[Worker] = []
	var alone_cares := 0
	var supported_cares := 0
	for tick: int in 20:
		alone._founding.step(alone._terrain, alone._tick + tick, Design.new(0), empty, alone._nursery, 0)
		colony.step(world._terrain, world._tick + tick, Design.new(0), group, world._nursery, 0)
		alone_cares += int(alone._founding.queen.activity == "groom")
		supported_cares += int(colony.queen.activity == "groom")
	_expect(alone_cares > supported_cares, "Social support suppresses queen care at matched initial demand")
	var resumed := false
	for tick: int in 800:
		colony.step(world._terrain, world._tick + tick + 20, Design.new(0), empty, world._nursery, 0)
		resumed = resumed or colony.queen.activity == "groom"
	_expect(resumed, "The queen resumes care after helpers disappear")


func _check_save() -> void:
	var world: World = World.founding(Earthworks.new(2.0, 1), 42)
	var file_path := "user://founding-test-%d.json" % OS.get_process_id()
	var save := SaveFile.new(file_path)
	var checked: Dictionary[String, bool] = {}
	for tick: int in 3500:
		world.step()
		var activity := world._founding.queen.activity
		if activity not in ["dig", "carry", "seal", "feed", "move_brood", "receive"] or checked.has(activity):
			continue
		checked[activity] = true
		_expect(save.write(world.capture_snapshot()) == OK, "Can save mid-action: " + activity)
		var result := save.read()
		var restored := World.restore_snapshot(Earthworks.new(2.0, 1), result.snapshot) if result.error == OK else null
		_expect(restored != null and restored.capture() == world.capture(), "Mid-action round trip: " + activity)
		if restored != null:
			var reference := World.restore(Earthworks.new(2.0, 1), world.capture())
			for step: int in 25:
				restored.step()
				reference.step()
			_expect(restored.capture() == reference.capture(), "Deterministic continuation: " + activity)
	_expect(checked.size() == 6, "All action checkpoints were exercised")
	DirAccess.remove_absolute(file_path)


func _check_legacy_identity() -> void:
	var world: World = World.founding(Earthworks.new(2.0, 1), 42)
	while world._tick < 3000 and world._founding.worker_partner < 0:
		world.step()
	var state := world.capture_snapshot()
	var donor_slot := -1
	for worker: World.Snapshot.WorkerState in state.workers:
		if worker.ant_id == state.founding.counters.worker_partner:
			donor_slot = worker.id
	_expect(donor_slot >= 0 and not state.founding.children.is_empty(),
		"The legacy fixture has both a food donor and brood")
	if donor_slot < 0 or state.founding.children.is_empty():
		return
	# A later egg can enter the active population before an older sibling.
	var old_donor := state.workers[donor_slot].ant_id
	var new_donor: int = state.founding.children[0].id
	state.workers[donor_slot].ant_id = new_donor
	state.workers[donor_slot].seeks_protein = true
	state.founding.children[0].id = old_donor
	state.founding.counters.worker_partner = new_donor
	var file_path := "user://founding-legacy-%d.json" % OS.get_process_id()
	var save := SaveFile.new(file_path)
	_expect(save.write(state) == OK, "Can write the lineage fixture")
	var document: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(file_path))
	document.version = 3
	var record: Dictionary = document.colony.founding
	record.adult_ids = []
	record.adult_sizes = []
	record.protein_foragers = []
	record.counters.worker_partner = donor_slot
	for worker: Dictionary in document.colony.workers:
		record.adult_ids.append(worker.ant_id)
		record.adult_sizes.append(worker.size)
		if worker.seeks_protein:
			record.protein_foragers.append(worker.id)
		for key: String in ["ant_id", "size", "seeks_protein"]:
			worker.erase(key)
	for job: Array in document.colony.earthworks.jobs:
		job[0] = record.adult_ids.find(job[0])
	var file := FileAccess.open(file_path, FileAccess.WRITE)
	file.store_string(JSON.stringify(document))
	file.close()
	var result := save.read()
	var restored: World = World.restore_snapshot(Earthworks.new(2.0, 1), result.snapshot) if result.error == OK else null
	_expect(restored != null and restored.capture_snapshot().to_record() == state.to_record(),
		"Version 3 maps size, task preference and donor slot to the individual Ant")
	if restored != null:
		state.workers[donor_slot].ant_id = old_donor
		_expect(World.restore_snapshot(Earthworks.new(2.0, 1), state) == null,
			"Restore rejects the same Ant identity in brood and the active population")
	DirAccess.remove_absolute(file_path)


func _check_time_acceleration() -> void:
	var normal: World = World.founding(Earthworks.new(2.0, 1), 42)
	var fast: World = World.founding(Earthworks.new(2.0, 1), 42)
	for step: int in 960:
		normal.step()
	var clock := Clock.new()
	for frame: int in 120:
		clock.advance(Clock.MAX_TICKS_PER_ADVANCE * Clock.TICK_SECONDS, fast.step)
	_expect(normal.capture() == fast.capture(), "Batched video frames preserve the simulation state at the same tick")
	var expected_tick: int = fast._tick + 3
	var count := clock.advance(Clock.MAX_TICKS_PER_ADVANCE * Clock.TICK_SECONDS, fast.step, func() -> bool:
		return fast._tick == expected_tick
	)
	_expect(count == 3 and fast._tick == expected_tick and clock.backlog() == 0,
		"An observation milestone stops acceleration exactly at its tick")


func _reachable(terrain: Terrain, start: Vector3i, destination: Vector3i) -> bool:
	var visited := {start: true}
	var queue: Array[Vector3i] = [start]
	while not queue.is_empty():
		var cell: Vector3i = queue.pop_back()
		if cell == destination:
			return true
		for neighbor: Vector3i in terrain.neighbors(cell):
			if not visited.has(neighbor):
				queue.append(neighbor)
				visited[neighbor] = true
	return false


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_errors += 1
		push_error(message)
