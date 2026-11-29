extends SceneTree

const Terrain = preload("res://src/domain/nest_3d/volume_terrain.gd")
const Trail = preload("res://src/domain/nest_3d/trail_volume.gd")
const World = preload("res://src/domain/nest_3d/nest_world.gd")
const Earthworks = preload("res://src/domain/nest_3d/earthworks.gd")
const Ant = preload("res://src/domain/colony/ant.gd")
const Worker = preload("res://src/domain/nest_3d/nest_worker.gd")
const BodyDesign = preload("res://src/domain/colony/body_design.gd")
const Mesher = preload("res://src/adapters/inbound/nest_3d/terrain_mesh.gd")
const SaveFile = preload("res://src/adapters/outbound/colony_save_file.gd")
const Session = preload("res://src/application/nest_3d_session.gd")

var _failed := 0


func _initialize() -> void:
	_check_volume_and_mesh()
	_check_surface_connection()
	_check_fine_volume()
	_check_continuous_steering()
	_check_food_models()
	_check_test_nest_maturation()
	_check_simulation()
	_check_persistence()
	if _failed == 0:
		print("3D nest domain, geometry and save tests passed.")
	quit(0 if _failed == 0 else 1)


func _check_volume_and_mesh() -> void:
	var terrain := Terrain.new(Terrain.SURFACE_LAYOUT)
	var trail := Trail.new()
	var lower := Vector3i(8, 3, 3)
	var upper := Vector3i(8, 6, 3)
	var above_lower := lower + Vector3i.UP
	var below_upper := upper + Vector3i.DOWN
	var dirty_upper_block := Vector3i(1, 1, 0)
	var mesher := Mesher.new()
	_expect(terrain.dimensions().z == 5, "The default volume has three walkable depth layers and two soil walls")
	_expect(terrain.is_earth(Vector3i(7, 7, 3)) and terrain.is_air(Vector3i(12, 7, 3)),
		"The upper gallery narrows between chambers")
	_expect(terrain.is_earth(Vector3i(6, 3, 3)) and terrain.is_air(Vector3i(12, 4, 3)),
		"The lower tunnel connects to a taller nursery")
	_expect(terrain.neighbors(Vector3i(13, 2, 2)).has(Vector3i(13, 2, 3)), "Workers can still move in depth")
	_expect(not _reachable(terrain, lower, upper), "Overhead galleries are initially disconnected")
	_expect(not terrain.clear_contact(lower, upper), "The earth suppresses straight-line contact")
	_expect(not terrain.excavate(lower, below_upper), "Excavation only reaches an adjacent face")
	_expect(not terrain.excavate(lower, lower), "Existing air cannot be excavated")
	_expect(terrain.changed_blocks(-1).size() == 8, "Initial state exposes the complete chunk layout")
	var first := mesher.build(terrain.read_block(Vector3i(0, 1, 0)))
	var second := mesher.build(terrain.read_block(Vector3i(1, 1, 0)))
	var first_joint := _edge_vertices(first, 5.5)
	var second_joint := _edge_vertices(second, 5.5)
	_expect(not first_joint.is_empty() and first_joint == second_joint, "Neighboring chunks generate identical seam vertices")
	_expect(Mesher.SUBDIVISIONS > 1, "The surface subdivides each domain face")
	var cap := mesher.build(terrain.read_block(Vector3i(1, 0, 0)), 3, 0.49)
	var cap_before := _triangle_count(cap)
	for vertex: Vector3 in cap.surface_get_arrays(0)[Mesh.ARRAY_VERTEX]:
		if not is_equal_approx(vertex.z, 3.49):
			_expect(false, "Cut vertices stay in front of the workers and behind the removed front wall")
			break
	trail.deposit(lower)
	trail.deposit(lower)
	for iteration: int in 8:
		trail.diffuse(terrain)
	var old_strength := trail.at(lower)
	_expect(old_strength > 0.0 and old_strength < 0.34, "Trails fade and diffuse")
	_expect(trail.at(upper) == 0.0 and trail.at(above_lower) == 0.0, "Diffusion respects the wall")
	_expect(terrain.excavate(lower, above_lower), "A worker can remove the first adjacent soil voxel")
	_expect(not _reachable(terrain, lower, upper), "A partially excavated shaft does not connect the tunnels")
	_expect(terrain.excavate(above_lower, below_upper), "A worker can excavate from the new opening")
	_expect(_reachable(terrain, lower, upper) and terrain.clear_contact(lower, upper), "The shaft connects the gangways in 3D")
	_expect(dirty_upper_block in terrain.changed_blocks(1) and terrain.changed_blocks(2).is_empty(), "Only affected blocks and their halos are invalidated")
	_expect(terrain.changed_blocks(0).size() < terrain.changed_blocks(-1).size(), "Excavation does not invalidate the whole terrain")
	var cap_after := _triangle_count(mesher.build(terrain.read_block(Vector3i(1, 0, 0)), 3, 0.49))
	_expect(cap_before - cap_after == 2 * Mesher.SUBDIVISIONS * Mesher.SUBDIVISIONS * 2, "The rendered cut removes exactly the excavated faces")
	for iteration: int in 8:
		trail.deposit(lower)
		trail.diffuse(terrain)
	_expect(trail.at(upper) > 0.0, "Scent reaches the upper level only after the shaft connects it")
	_expect(terrain.changed_blocks(1).size() < terrain.changed_blocks(-1).size(), "The final opening is an incremental mesh edit")


func _check_surface_connection() -> void:
	var terrain := Terrain.new(Terrain.CONNECTED_LAYOUT)
	var exit := terrain.surface_exit()
	var mouth := exit + Vector3i.UP
	var food := World.SURFACE_SOURCES[0]
	var upper := Vector3i(8, 6, 3)
	var lower := World.DEPOT
	_expect(terrain.is_air(exit) and terrain.is_earth(exit + Vector3i.RIGHT),
		"The side cut opens through the roof only at the entrance")
	_expect(terrain.movement_support(exit, mouth) != Vector3i.ZERO and terrain.movement_support(mouth, food) == Vector3i.UP,
		"The shaft connects to walking on topsoil")
	_expect(_reachable(terrain, upper, food) and _reachable(terrain, food, upper),
		"The surface source is reachable in both directions")
	_expect(_reachable(terrain, lower, food) and _reachable(terrain, food, lower),
		"The starting chamber connects to the surface in both directions without excavation")
	_expect(not terrain.clear_contact(exit, food), "Soil shields the surface source from the underground segment")
	_expect(not terrain.is_air(mouth + Vector3i.UP), "The simulated surface is bounded vertically")
	var upper_route := {}
	for x: int in range(7, 10):
		for z: int in range(1, 4):
			var cell := Vector3i(x, 6, z)
			upper_route[cell] = terrain.neighbors(cell)
	for target: Vector3i in World.SHAFT:
		_expect(terrain.excavate(target + Vector3i.DOWN, target), "The optional shaft is still excavatable")
	for cell: Vector3i in upper_route:
		for neighbor: Vector3i in upper_route[cell]:
			_expect(terrain.movement_support(cell, neighbor) != Vector3i.ZERO,
				"Existing routes in the upper gallery stay usable after excavation")


func _check_fine_volume() -> void:
	var terrain := Terrain.new()
	_expect(terrain.dimensions() == Terrain.FINE_SIZE and terrain.cell_size() == 0.5,
		"The default terrain doubles the resolution on all three axes")
	_expect(Vector3(terrain.dimensions()) * terrain.cell_size() == Vector3(Terrain.SIZE),
		"The refined map keeps the same physical extent")
	_expect(terrain.is_air(Vector3i(5, 6, 4)) and terrain.is_earth(Vector3i(5, 7, 4)),
		"A chamber shoulder occupies half of an original cell height")
	_expect(terrain.is_air(Vector3i(5, 6, 4)) and terrain.is_earth(Vector3i(5, 6, 7)),
		"The chamber can vary in depth at the finer resolution")
	var food := World.FINE_SOURCES[0]
	_expect(_reachable(terrain, World.FINE_DEPOT, food) and _reachable(terrain, food, World.FINE_DEPOT),
		"The finer starter passage connects the depot to the surface in both directions")
	var lower := Vector3i(16, 7, 7)
	var upper := Vector3i(16, 12, 7)
	for target: Vector3i in Terrain.FINE_SHAFT:
		_expect(terrain.movement_support(target + Vector3i.DOWN, target) == Vector3i.ZERO,
			"An unexcavated face blocks movement")
		_expect(terrain.excavate(target + Vector3i.DOWN, target), "Workers can excavate each fine voxel individually")
	_expect(terrain.clear_contact(lower, upper), "The small shaft opens a direct passage between galleries")
	_expect(_reachable(terrain, lower, upper), "The direct passage is walkable")
	_expect(terrain.movement_support(upper, Terrain.FINE_SHAFT.back()) != Vector3i.ZERO,
		"Workers can enter the newly opened shaft from above")
	_expect(terrain.changed_blocks(0).size() < terrain.changed_blocks(-1).size(),
		"Fine excavations rebuild only the affected blocks")


func _check_continuous_steering() -> void:
	var terrain := Terrain.new(Terrain.CONNECTED_LAYOUT)
	var shaft := terrain.surface_exit()
	var lip := shaft + Vector3i.UP
	var home := lip + Vector3i.RIGHT
	var worker := Worker.new(0, Ant.adult_worker(0, BodyDesign.new(BodyDesign.Mode.LIGHT)), home)
	var behavior := Worker.BehaviorProfile.new()
	var random := RandomNumberGenerator.new()
	random.seed = 17
	worker.move([lip], [], [], lip, behavior, random, terrain)
	for tick: int in 5:
		worker.tick()
	var at_lip := worker.read_pose()
	worker.move([shaft], [], [], shaft, behavior, random, terrain)
	_expect(at_lip.heading.is_equal_approx(worker.read_pose().heading)
		and at_lip.up.is_equal_approx(worker.read_pose().up),
		"The worker starts turning at the shaft without snapping to its vertical heading")
	var previous: Vector3 = at_lip.position
	var angles: Array[float] = []
	for tick: int in 5:
		worker.tick()
		var pose := worker.read_pose()
		var displacement: Vector3 = pose.position - previous
		var angle := atan2(displacement.x, -displacement.y)
		if absf(angle) > 0.025:
			angles.append(angle)
		_expect(absf(pose.heading.dot(pose.up)) < 0.00001
			and is_equal_approx(pose.heading.length(), 1.0) and is_equal_approx(pose.up.length(), 1.0),
			"The 3D pose stays orthonormal while transferring from the ground to the wall")
		for sample: int in 9:
			_expect(_has_body_clearance(terrain, previous.lerp(pose.position, float(sample) / 8.0)),
				"The curved step and displayed interpolation fit inside the shaft")
		if tick == 0:
			_expect(pose.heading.x < -0.20 and pose.heading.y < -0.05,
				"The visible pose follows an intermediate angle in the side section")
			var restored := Worker.restore(worker.capture(), terrain, home)
			_expect(restored != null and restored.read_pose() == pose,
				"An in-flight pose is reconstructed from the existing save fields")
		previous = pose.position
	_expect(angles.size() >= 3 and angles[0] < -0.15 and angles[-1] > 0.05,
		"The actual turn contains several distinct oblique directions in the side section")
	_expect(worker.position.is_equal_approx(Vector3(shaft))
		and worker.read_pose().heading.is_equal_approx(Vector3.DOWN), "The curve rejoins the vertical shaft")


func _check_food_models() -> void:
	var home := Vector3i(20, 4, 5)
	var design := BodyDesign.new(BodyDesign.Mode.LIGHT)
	var worker := Worker.new(0, Ant.adult_worker(0, design), home, 0.5)
	var source := Worker.FoodSource.new(Worker.FoodStock.Kind.HONEYDEW, home.x, home.y, home.z)
	var insect := Worker.FoodSource.new(Worker.FoodStock.Kind.INSECT, home.x + 1, home.y, home.z)
	worker.collect(insect)
	_expect(insect.stock() == Worker.FoodStock.CAPACITY and worker.food_kind() == Worker.EMPTY,
		"A worker cannot harvest a different cell")
	worker.collect(source)
	_expect(source.stock() == Worker.FoodStock.CAPACITY - 2 and worker.read_pose().crop == 2,
		"Harvesting debits the source and fills the crop up to the worker's capacity")
	var snapshot := worker.capture()
	var restored := Worker.restore(snapshot, Terrain.new(), home)
	_expect(restored != null and restored.capture() == snapshot, "A carried food load survives a round trip")
	worker.give_food_unit()
	worker.give_food_unit()
	_expect(worker.read_pose().crop == 0 and worker.deliver_food() == null, "Giving away the last unit leaves an empty crop")
	source.regrow(Worker.FoodStock.RENEWAL_INTERVAL)
	insect.harvest(Worker.FoodStock.CAPACITY)
	insect.regrow(Worker.FoodStock.RENEWAL_INTERVAL)
	_expect(source.stock() == Worker.FoodStock.CAPACITY - 1 and insect.stock() == 0,
		"Liquid sources replenish, and consumed insect material stays consumed")


func _check_test_nest_maturation() -> void:
	var world := World.new(Earthworks.new(2.0, 1), 42, 0)
	world._nursery.accept_sugar(4)
	world._nursery.accept_protein(20)
	for tick: int in 60:
		world.step()
	_expect(world._nursery._brood.size() == 1, "The test nest has one individual egg")
	if world._nursery._brood.size() != 1:
		return
	var individual: Ant = world._nursery._brood[0].ant
	for tick: int in 100:
		if not world._workers.is_empty():
			break
		world.step()
	_expect(world._workers.size() == 1 and world._workers[0].ant == individual
		and individual.stage == Ant.Stage.ADULT, "The test nest keeps the same Ant from the nursery to the world")
	var state := world.capture_snapshot()
	var restored := World.restore_snapshot(Earthworks.new(2.0, 1), state)
	_expect(restored != null and restored.capture_snapshot().to_record() == state.to_record(),
		"An individual born in a test layout retains its identity on load")


func _check_simulation() -> void:
	for seed: int in [17, 42, 73]:
		_check_starter_route(seed)
		var world := World.new(Earthworks.new(2.0, 1), seed, World.INITIAL_WORKERS, Terrain.SURFACE_LAYOUT)
		var terrain := Terrain.new(Terrain.SURFACE_LAYOUT)
		var started := Time.get_ticks_usec()
		for tick: int in 110:
			world.step()
		var before := world.read_view()
		_expect(before.opened == 0 and before.delivered > 0, "Nectar is collected before marking construction")
		_expect(before.workers.all(func(pose: Dictionary) -> bool: return pose.position.y < 5.0), "The upper level is inaccessible before digging")
		_expect(world.read_trails().keys().all(func(cell: Vector3i) -> bool: return cell.y < 5), "The trail stays in the lower level")
		world.set_marked(true)
		var crossed := false
		var saw_soil_carrier := false
		var picked_honeydew := false
		var first_surface_tick := 0
		var carried_honeydew_below := false
		var opened_at := 0
		var synchronized := 0
		for tick: int in 1390:
			world.step()
			if tick % 5 != 0:
				continue
			var view := world.read_view()
			while synchronized < view.opened:
				var target := World.SHAFT[synchronized]
				terrain.excavate(target + Vector3i.DOWN, target)
				synchronized += 1
			var carried := 0
			for pose: Dictionary in view.workers:
				carried += int(pose.cargo == Worker.EARTH)
				crossed = crossed or pose.position.y > 5.25
				picked_honeydew = picked_honeydew or pose.cargo == 0
				carried_honeydew_below = carried_honeydew_below or (pose.cargo == 0 and pose.position.y < 9.0)
				if pose.position.y >= 9.9 and first_surface_tick == 0:
					first_surface_tick = view.tick
					var state := world.capture()
					var restored := World.restore(Earthworks.new(2.0, 1), state)
					_expect(restored != null and restored.capture() == state, "A worker at the surface can be restored")
				if not _has_body_clearance(terrain, pose.position):
					_expect(false, "Every sampled worker move has full 3D body clearance")
					break
			saw_soil_carrier = saw_soil_carrier or carried > 0
			_expect(view.opened == view.loose + carried, "Excavated mass equals carried material plus the pile")
			if view.opened == 2 and opened_at == 0:
				opened_at = view.tick
		var after := world.read_view()
		_expect(crossed and saw_soil_carrier and after.loose == 2, "Workers both excavate and climb through the shaft")
		_expect(first_surface_tick > 0 and picked_honeydew and carried_honeydew_below,
			"Workers emerge, collect honeydew at the plant and carry it back into the nest")
		_expect(after.nursery.grown > 0 and after.shared > 0 and after.delivered > before.delivered, "Protein feeds developing brood and sugars are shared")
		print("3D seed %d · shaft tick %d · surface tick %d · food %d · shares %d · grown %d · %.2f ms/tick incl. checks" % [
			seed, opened_at, first_surface_tick, after.delivered, after.shared, after.nursery.grown, (Time.get_ticks_usec() - started) / 1500000.0,
		])


func _check_starter_route(seed: int) -> void:
	var world := World.new(Earthworks.new(2.0, 1), seed)
	var terrain := Terrain.new()
	var reached_surface := 0
	var carried_back := 0
	for tick: int in 500:
		world.step()
		for pose: Dictionary in world.read_view().workers:
			if reached_surface == 0 and pose.position.y >= 19.9:
				reached_surface = tick + 1
			if carried_back == 0 and pose.cargo == 0 and pose.position.y < 6.0:
				carried_back = tick + 1
			_expect(_has_body_clearance(terrain, pose.position), "Workers stay in open terrain on the starter route")
	_expect(reached_surface > 0 and reached_surface <= 260 and carried_back > reached_surface,
		"Without a dig command, workers reach the surface within 13 seconds and return with honeydew")
	_expect(world.read_view().opened == 0, "The starter route requires no excavation")
	print("3D starter route seed %d · surface tick %d · honeydew in starting gallery tick %d" % [seed, reached_surface, carried_back])


func _check_persistence() -> void:
	var file_path := "user://nest-3d-test-%d.json" % OS.get_process_id()
	var save_file := SaveFile.new(file_path)
	var session := Session.new(save_file)
	_expect(session.load_saved() == ERR_FILE_NOT_FOUND, "Missing slot returns an error")
	_expect(session.save() == OK, "The 3D save adapter writes an initial colony")
	session.set_marked(true)
	for tick: int in 350:
		session.step()
	var state := session._world.capture()
	_expect(state.opened.size() == Terrain.FINE_SHAFT.size(), "The save fixture contains all four excavations")
	_expect(session.save() == OK, "A second save replaces the slot")
	var document: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(file_path))
	_expect(document.version == SaveFile.FORMAT_VERSION and document.colony.layout == Terrain.FINE_LAYOUT,
		"File format and map layout are separate")
	_expect(document.colony.random == str(state.random) and document.colony.workers[0].cell is Array
		and not document.colony.trails.is_empty(), "Portable JSON preserves coordinates, exact RNG state and trail samples")
	var oversized := session._world.capture_snapshot()
	oversized.workers[0].activity = "x".repeat(SaveFile.MAX_FILE_BYTES)
	_expect(save_file.write(oversized) == ERR_INVALID_DATA, "Oversize is rejected before replacement")
	var loaded := Session.new(SaveFile.new(file_path))
	_expect(loaded.load_saved() == OK and state == loaded._world.capture(), "Save/load preserves the terrain, memory and state")
	for tick: int in 150:
		session.step()
		loaded.step()
		if (tick + 1) % 50 == 0:
			_expect(session._world.capture() == loaded._world.capture(), "The same state resumes deterministically")
	var legacy := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.DEEP_LAYOUT)
	legacy.set_marked(true)
	for tick: int in 120:
		legacy.step()
	var previous_format := document.duplicate(true)
	previous_format.version = 1
	for worker: Dictionary in previous_format.colony.workers:
		for key: String in ["ant_id", "size", "seeks_protein"]:
			worker.erase(key)
	_put_save_text(file_path, JSON.stringify(previous_format, "", true, true))
	_expect(loaded.load_saved() == OK and loaded._world.capture() == state,
		"The previous JSON format remains readable for existing test nests")
	var old_state := legacy.capture()
	_expect(old_state.schema == 1 and old_state.opened.size() == 2, "The old layout save fixture includes excavated tunnels")
	_expect(save_file.write(legacy.capture_snapshot()) == OK and loaded.load_saved() == OK
		and loaded._world.capture() == old_state, "The portable format retains the selected layout and worker paths")
	var gallery_world := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.GALLERIES_LAYOUT)
	for tick: int in 120:
		gallery_world.step()
	var gallery_state := gallery_world.capture()
	var old_gallery := World.restore(Earthworks.new(2.0, 1), gallery_state)
	_expect(old_gallery != null and old_gallery.capture() == gallery_state,
		"Earlier shallow map saves preserve worker routes through the original galleries")
	var chambers := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.CHAMBERS_LAYOUT)
	for tick: int in 120:
		chambers.step()
	var chambers_state := chambers.capture()
	var old_chambers := World.restore(Earthworks.new(2.0, 1), chambers_state)
	_expect(old_chambers != null and old_chambers.capture() == chambers_state
		and old_chambers.read_geometry(-1).surface_exit == Terrain.NO_CELL,
		"Earlier shallow chamber saves keep their original map and food locations")
	var surface_world := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.SURFACE_LAYOUT)
	var old_surface := World.restore(Earthworks.new(2.0, 1), surface_world.capture())
	_expect(old_surface != null and old_surface.capture() == surface_world.capture(),
		"Earlier surface maps still restore with their original excavation state")
	var connected_world := World.new(Earthworks.new(2.0, 1), 42, 22, Terrain.CONNECTED_LAYOUT)
	connected_world.set_marked(true)
	for tick: int in 230:
		connected_world.step()
	var connected_state := connected_world.capture()
	var restored_connected := World.restore(Earthworks.new(2.0, 1), connected_state)
	_expect(restored_connected != null and restored_connected.capture() == connected_state
		and restored_connected.read_geometry(-1).cell_size == 1.0,
		"The previous connected layout retains its exact excavation and worker coordinates")
	state.loose = -1
	_expect(World.restore(Earthworks.new(2.0, 1), state) == null, "Impossible soil totals are rejected")
	var prior := loaded._world.capture()
	_put_save_text(file_path, JSON.stringify({"version": SaveFile.FORMAT_VERSION + 1, "colony": {}}))
	_expect(loaded.load_saved() == ERR_UNAVAILABLE, "Unknown save format is rejected")
	var invalid := session._world.capture_snapshot()
	invalid.loose = -1
	_expect(save_file.write(invalid) == OK and loaded.load_saved() == ERR_FILE_CORRUPT, "Invalid domain data is rejected")
	_put_save_text(file_path, '{"version":1,"colony":')
	_expect(loaded.load_saved() == ERR_FILE_CORRUPT, "Truncated JSON is rejected")
	_reject_save_record(file_path, loaded, document, "random", "9223372036854775808")
	_reject_save_record(file_path, loaded, document, "random", int(document.colony.random))
	_reject_save_record(file_path, loaded, document, "opened", [[0, 1.5, 2]])
	_reject_save_record(file_path, loaded, document, "tick", 1.5)
	_reject_save_record(file_path, loaded, document, "stock", [false, 0, 0])
	_reject_save_record(file_path, loaded, document, "nursery", {})
	var invalid_nursery: Dictionary = document.colony.nursery.duplicate()
	invalid_nursery.queen = "7ff0000000000000"
	_reject_save_record(file_path, loaded, document, "nursery", invalid_nursery)
	var duplicate_trails: Array = document.colony.trails.duplicate()
	duplicate_trails.append(duplicate_trails[0])
	_reject_save_record(file_path, loaded, document, "trails", duplicate_trails)
	_expect(loaded._world.capture() == prior, "Failed loads preserve the running 3D colony")

	for random: int in [-9223372036854775807 - 1, 9223372036854775807]:
		var boundary := session._world.capture_snapshot()
		boundary.random = random
		_expect(save_file.write(boundary) == OK, "Both signed 64-bit RNG boundaries can be written")
		var result := save_file.read()
		_expect(result.error == OK and result.snapshot.random == random, "RNG boundaries round-trip exactly")
	DirAccess.remove_absolute(file_path)


func _put_save_text(file_path: String, content: String) -> void:
	var file := FileAccess.open(file_path, FileAccess.WRITE)
	if file == null:
		_expect(false, "The test can write a save fixture")
		return
	file.store_string(content)
	file.close()


func _reject_save_record(file_path: String, session: Session, document: Dictionary, field: String, value: Variant) -> void:
	var invalid := document.duplicate(true)
	invalid.colony[field] = value
	_put_save_text(file_path, JSON.stringify(invalid, "", true, true))
	_expect(session.load_saved() == ERR_FILE_CORRUPT, "Invalid save field is rejected: " + field)



func _reachable(terrain: Terrain, from: Vector3i, goal: Vector3i) -> bool:
	var visited := {from: true}
	var pending: Array[Vector3i] = [from]
	var cursor := 0
	while cursor < pending.size():
		var current := pending[cursor]
		if current == goal:
			return true
		cursor += 1
		for option: Vector3i in terrain.neighbors(current):
			if not visited.has(option):
				pending.append(option)
				visited[option] = true
	return false


func _has_body_clearance(terrain: Terrain, point: Vector3) -> bool:
	var radius := Vector3.ONE * Terrain.BODY_RADIUS
	var low := Vector3i((point - radius + Vector3.ONE * 0.5).floor())
	var high := Vector3i((point + radius + Vector3.ONE * 0.5).floor())
	for z: int in range(low.z, high.z + 1):
		for y: int in range(low.y, high.y + 1):
			for x: int in range(low.x, high.x + 1):
				if not terrain.is_air(Vector3i(x, y, z)):
					return false
	return true


func _edge_vertices(mesh: ArrayMesh, boundary: float) -> Dictionary:
	var edge := {}
	for vertex: Vector3 in mesh.surface_get_arrays(0)[Mesh.ARRAY_VERTEX]:
		if is_equal_approx(vertex.x, boundary):
			edge[vertex] = true
	return edge


func _triangle_count(mesh: ArrayMesh) -> int:
	return int(mesh.surface_get_array_index_len(0) / 3.0)


func _expect(condition: bool, message: String) -> void:
	if not condition:
		_failed += 1
		push_error(message)
