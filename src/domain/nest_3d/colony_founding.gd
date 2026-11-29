extends RefCounted

const Observation = preload("res://src/domain/colony/founding_observation.gd")
const FoodStock = preload("res://src/domain/colony/food_stock.gd")
const State = preload("res://src/domain/colony/founding_snapshot.gd")
const Terrain = preload("res://src/domain/nest_3d/volume_terrain.gd")
const Queen = preload("res://src/domain/colony/founding_queen.gd")
const Brood = preload("res://src/domain/colony/founding_brood.gd")
const Worker = preload("res://src/domain/nest_3d/nest_worker.gd")
const BodyDesign = preload("res://src/domain/colony/body_design.gd")
const Nursery = preload("res://src/domain/nest_3d/nursery.gd")
const DEPTH := 6
const SURFACE := 20
const CHAMBER := 16
const SIDE_START := 14
const DIGS := 7
const EGG_INTERVAL := 145
const MAX_BROOD := 8

var queen: Queen
var brood: Array[Brood] = []
var adult_sizes: Array[int] = []
var adult_ids: Array[int] = []
var site := -1
var dug := 0
var seal_at := -1
var reopened := false
var loose_surface := 0
var first_hatch := -1
var first_worker := -1
var first_food := -1
var born := 0
var next_egg := 0
var next_id := 0
var working_brood := -1
var worker_partner := -1
var temperature := 23


func _init(start_column: int = SIDE_START) -> void:
	queen = Queen.new(start_column, SURFACE)


func den() -> Vector3i:
	return Vector3i(site + 2, CHAMBER, DEPTH)


func mouth() -> Vector3i:
	return Vector3i(site, SURFACE - 1, DEPTH)


func queen_cell() -> Vector3i:
	return Vector3i(queen.x, queen.y, DEPTH)


func dig_cell(index: int) -> Vector3i:
	if index < SURFACE - CHAMBER:
		return Vector3i(site, SURFACE - index - 1, DEPTH)
	return Vector3i(site + index - (SURFACE - CHAMBER) + 1, CHAMBER, DEPTH)


func dig_stand(index: int) -> Vector3i:
	return mouth() + Vector3i.UP if index == 0 else dig_cell(index - 1)


func step(terrain: Terrain, tick: int, design: BodyDesign, workers: Array[Worker], nursery: Nursery, max_workers: int) -> void:
	var humid := seal_at >= 0 and queen.y == CHAMBER
	queen.metabolize(tick, 72 if humid else 35)
	if tick % 8 == 0:
		_sample_social_support(terrain, workers)
	for child: Brood in brood.duplicate():
		var was_callow := child.stage() == "callow"
		child.tick(tick, temperature)
		if not was_callow and child.stage() == "callow" and first_hatch < 0:
			first_hatch = tick
		if child.ready() and workers.size() < max_workers and child.id != working_brood:
			var worker := Worker.new(workers.size(), BodyDesign.new(child.body), den(), terrain.cell_size())
			var size := roundi(child.adult_size() * 1000)
			worker.founder_size = size / 1000.0
			workers.append(worker)
			adult_sizes.append(size)
			adult_ids.append(child.id)
			brood.erase(child)
			born += 1
			if first_worker < 0:
				first_worker = tick
	if not queen.advance():
		return
	if queen.duration > 0:
		_complete_action(terrain, tick, design, workers, nursery)
		queen.duration = 0
	if seal_at < 0:
		_build(terrain)
	else:
		_tend(tick, design, nursery)


func _sample_social_support(terrain: Terrain, workers: Array[Worker]) -> void:
	var visible := 0
	for worker: Worker in workers:
		if worker.cell.distance_squared_to(queen_cell()) > 4 or not terrain.clear_contact(worker.cell, queen_cell()):
			continue
		queen.observe_worker(worker.current_activity() == "care")
		visible += 1
		if visible == 4:
			break


func _complete_action(terrain: Terrain, tick: int, design: BodyDesign, workers: Array[Worker], nursery: Nursery) -> void:
	var child := _find_brood(working_brood)
	match queen.activity:
		"dig":
			if queen.energy >= 7 and terrain.excavate(queen_cell(), dig_cell(dug)):
				queen.energy -= 7
				queen.earth = true
				dug += 1
		"deposit":
			if queen.earth:
				queen.earth = false
				loose_surface += 1
		"seal":
			if queen.earth and terrain.close_foundation_exit(queen_cell()):
				queen.earth = false
				seal_at = tick
				next_egg = tick + 18
		"lay":
			if queen.can_lay(design.brood_cost) and brood.size() < MAX_BROOD:
				queen.lay(design.brood_cost)
				brood.append(Brood.new(next_id, design.mode, site + 1))
				next_id += 1
				next_egg = tick + EGG_INTERVAL
		"groom":
			if child != null:
				child.groom()
		"self_groom":
			queen.hygiene = 0
		"feed":
			if child != null and child.needs_food(_ration()):
				var amount := mini(3, _ration() - child.nutrition)
				var provisions := nursery.take_protein(amount) if reopened else 0
				child.feed(provisions + queen.fund_feeding(amount - provisions))
		"move_brood":
			if child != null:
				child.location = site + 2
				child.groom()
		"water":
			if queen.y == CHAMBER:
				queen.water = mini(Queen.WATER_CAPACITY, queen.water + 160)
		"receive":
			if worker_partner >= 0 and worker_partner < workers.size():
				var donor := workers[worker_partner]
				if donor.cell.distance_squared_to(queen_cell()) <= 1 and terrain.clear_contact(donor.cell, queen_cell()):
					var kind := donor.food_kind()
					if kind >= 0 and queen.accept_food(kind):
						donor.give_food_unit()
						if first_food < 0 and kind != FoodStock.Kind.INSECT:
							first_food = tick
			worker_partner = -1
	working_brood = -1


func _build(terrain: Terrain) -> void:
	if site < 0:
		# Two patches of covered, workable topsoil can be discovered at contact distance.
		var cover := 75 if queen.x in [17, 21] else 25
		var moisture := 68 if queen.x >= 17 else 43
		if queen.accepts_site(cover, moisture, terrain.is_earth(queen_cell() + Vector3i.DOWN)):
			site = queen.x
		else:
			queen.travel(queen.x + (1 if queen.x < 21 else -1), SURFACE)
			return
	if queen.earth:
		if dug == DIGS:
			if _approach(site, SURFACE - 2, "carry"):
				queen.begin("seal", Queen.DIG_TICKS)
		elif _approach(site - 1, SURFACE, "carry"):
			queen.begin("deposit", 8)
		return
	if queen.energy < 7:
		queen.begin("rest", Queen.REST_TICKS)
		return
	var stand := dig_stand(dug)
	if _approach(stand.x, stand.y):
		var target := dig_cell(dug)
		queen.heading_x = signi(target.x - stand.x)
		queen.heading_y = signi(target.y - stand.y)
		queen.begin("dig", Queen.DIG_TICKS)


func _approach(x: int, y: int, action: String = "search") -> bool:
	if queen.x == x and queen.y == y:
		return true
	if queen.y == y:
		queen.travel(queen.x + signi(x - queen.x), queen.y, action)
	elif queen.x == site:
		queen.travel(queen.x, queen.y + signi(y - queen.y), action)
	else:
		queen.travel(queen.x + signi(site - queen.x), queen.y, action)
	return false


func _tend(tick: int, design: BodyDesign, nursery: Nursery) -> void:
	if not _approach(site + 1 if queen.y != CHAMBER else queen.x, CHAMBER):
		return
	if queen.water < 350:
		queen.begin("water", 20)
		return
	if queen.energy < 20:
		queen.begin("rest", Queen.REST_TICKS)
		return
	var child := _care_target(nursery)
	var demand := _care_demand(child, nursery)
	var priority := demand * 100 / (100 + 3 * queen.support)
	if child != null and (priority > 27 or demand >= 92):
		if not _approach(child.location, CHAMBER):
			return
		working_brood = child.id
		if child.location == site + 1:
			queen.travel(site + 2, CHAMBER, "move_brood")
			queen.brood_target = child.id
		elif child.needs_food(_ration()) and (queen.protein > 0 or (reopened and nursery.has_protein())):
			queen.begin("feed", 18, child.id)
		else:
			queen.begin("groom", 15, child.id)
		return
	if queen.hygiene > 100:
		queen.begin("self_groom", 14)
		return
	if tick >= next_egg and brood.size() < 4 and queen.can_lay(design.brood_cost) and demand < 80:
		if _approach(site + 1, CHAMBER):
			queen.begin("lay", 20)
		return
	if child != null and demand >= 22 and child.location == queen.x and queen.support < 15 and tick % 39 < 12:
		working_brood = child.id
		queen.begin("inspect", 11, child.id)
		return
	queen.begin("rest", Queen.REST_TICKS)


func _ration() -> int:
	if first_food >= 0:
		return Brood.GOOD_NUTRITION
	@warning_ignore("integer_division")
	return 15 + clampi((queen.protein - 25) / 15, 0, 4)


func _care_demand(child: Brood, nursery: Nursery) -> int:
	if child == null:
		return 0
	if child.location == site + 1:
		return 95
	if child.needs_food(_ration()) and (queen.protein > 0 or (reopened and nursery.has_protein())):
		return 91
	return 100 - child.care


func _care_target(nursery: Nursery) -> Brood:
	var chosen: Brood = null
	var maximum := -1
	for child: Brood in brood:
		var score := _care_demand(child, nursery)
		if score > maximum:
			chosen = child
			maximum = score
	return chosen


func _find_brood(identity: int) -> Brood:
	for child: Brood in brood:
		if child.id == identity:
			return child
	return null


func direct_worker(worker: Worker, terrain: Terrain, nursery: Nursery) -> bool:
	if worker.food_kind() >= 0 and queen.activity == "rest" and not queen.moving() and worker.cell.distance_squared_to(queen_cell()) <= 1 and terrain.clear_contact(worker.cell, queen_cell()):
		if queen.wants_food(worker.food_kind()):
			worker_partner = worker.id
			queen.heading_x = signi(worker.cell.x - queen.x) if worker.cell.x != queen.x else -1
			queen.heading_y = 0
			queen.begin("receive", Worker.CONTACT_TICKS)
			worker.face_queen(-queen.heading_x)
			worker.service("share")
			return true
	if worker.is_returning():
		return false
	if first_food >= 0 and worker.cell == den() and worker.id % 2 == 0:
		worker.seeks_protein = not nursery.has_protein() or queen.protein < 30
	for child: Brood in brood:
		if worker.cell != Vector3i(child.location, CHAMBER, DEPTH) or child.id == working_brood:
			continue
		if child.needs_food():
			var amount := nursery.take_protein(mini(3, Brood.GOOD_NUTRITION - child.nutrition))
			if amount > 0:
				child.feed(amount)
				child.groom()
				worker.service("care")
				return true
		if child.care < 66:
			child.groom()
			worker.service("care")
			return true
	if not reopened and worker.wants_to_mine() and worker.cell == mouth() + Vector3i.DOWN:
		worker.dig(mouth())
		return true
	return false


func worker_stimulus(worker: Worker, terrain: Terrain) -> Vector3i:
	if reopened or worker.is_returning():
		return Terrain.NO_CELL
	var shaft := Vector3i(site, worker.cell.y, DEPTH)
	var target := shaft if worker.cell.x != site else mouth() + Vector3i.DOWN
	return target if terrain.clear_contact(worker.cell, target) else Terrain.NO_CELL


func observe() -> Observation:
	var view := Observation.new()
	var pose := Observation.QueenPose.new()
	pose.moving = queen.moving()
	pose.progress = queen.progress()
	var weight := smoothstep(0.0, 1.0, pose.progress) if pose.moving else 0.0
	pose.position = Observation.Point.new(lerpf(queen.x, queen.target_x, weight), lerpf(queen.y, queen.target_y, weight), DEPTH)
	pose.heading_x = queen.heading_x
	pose.heading_y = queen.heading_y
	pose.activity = queen.activity
	pose.carries_earth = queen.earth
	pose.brood_target = working_brood
	if worker_partner >= 0:
		pose.food_donor = adult_ids[worker_partner]
	view.queen = pose
	for child: Brood in brood:
		var item := Observation.BroodPose.new()
		item.id = child.id
		item.stage = child.stage()
		item.size = child.adult_size()
		item.carried = child.id == working_brood and queen.activity == "move_brood"
		item.position = Observation.Point.new(child.location, CHAMBER, DEPTH)
		if item.carried:
			item.position = Observation.Point.new(pose.position.x + 0.33, pose.position.y + 0.10 + sin(weight * PI) * 0.16, DEPTH)
		view.brood.append(item)
	view.milestone = read_milestone()
	view.reserves = float(queen.energy + queen.fat) / (Queen.INITIAL_ENERGY + Queen.INITIAL_FAT)
	view.hydration = float(queen.water) / Queen.WATER_CAPACITY
	view.social_support = queen.support
	view.surface_pile = Observation.Point.new(site - 1, SURFACE, DEPTH)
	view.surface_soil = loose_surface
	return view


func read_milestone() -> int:
	if first_food >= 0:
		return 6
	if reopened:
		return 5
	if first_worker >= 0:
		return 4
	if first_hatch >= 0:
		return 3
	if seal_at >= 0:
		return 2
	return int(site >= 0)


func capture(workers: Array[Worker]) -> Dictionary:
	var state := State.new()
	for key: String in State.COUNTERS:
		state.counters[key] = get(key)
	for key: String in State.QUEEN_VALUES:
		state.queen[key] = queen.get(key)
	state.queen_action = queen.activity
	state.queen_earth = queen.earth
	state.reopened = reopened
	for child: Brood in brood:
		var values: Dictionary[String, int] = {}
		for key: String in State.CHILD_VALUES:
			values[key] = child.get(key)
		state.children.append(values)
	state.adult_ids.assign(adult_ids)
	state.adult_sizes.assign(adult_sizes)
	for worker: Worker in workers:
		if worker.seeks_protein:
			state.protein_foragers.append(worker.id)
	return state.to_record()


func restore(state: State, tick: int, worker_count: int) -> bool:
	if state == null:
		return false
	for key: String in State.COUNTERS:
		set(key, state.counters[key])
	if (
		site not in [-1, 17, 21] or dug < 0 or dug > DIGS or (site < 0 and dug != 0)
		or seal_at < -1 or seal_at > tick or (seal_at >= 0 and dug != DIGS)
		or (state.reopened and seal_at < 0) or loose_surface < 0
		or loose_surface + int(state.queen_earth) + int(seal_at >= 0) != dug
		or first_hatch < -1 or first_hatch > tick or first_worker < -1 or first_worker > tick
		or first_food < -1 or first_food > tick or (first_food >= 0 and not state.reopened)
		or (first_hatch >= 0 and (seal_at < 0 or first_hatch <= seal_at))
		or (first_worker >= 0 and (first_hatch < 0 or first_worker <= first_hatch))
		or (state.reopened and worker_count == 0) or (first_food >= 0 and first_food <= first_worker)
		or born != worker_count or born != state.adult_ids.size() or born != state.adult_sizes.size()
		or next_egg < 0 or next_egg > tick + EGG_INTERVAL
		or next_id != born + state.children.size() or temperature < 0 or temperature > 50
		or working_brood < -1 or working_brood >= next_id
		or worker_partner < -1 or worker_partner >= worker_count
		or (seal_at < 0 and next_id > 0)
	):
		return false
	for key: String in State.QUEEN_VALUES:
		queen.set(key, state.queen[key])
	queen.activity = state.queen_action
	queen.earth = state.queen_earth
	reopened = state.reopened
	if (
		queen.activity not in ["search", "carry", "deposit", "dig", "seal", "rest", "water", "lay", "move_brood", "groom", "feed", "receive", "inspect", "self_groom"]
		or queen.wait < 0 or queen.wait > queen.duration or queen.duration > Queen.DIG_TICKS
		or queen.energy < 0 or queen.energy > Queen.INITIAL_ENERGY
		or queen.fat < 0 or queen.fat > Queen.INITIAL_FAT or queen.muscle < 0 or queen.muscle > Queen.INITIAL_MUSCLE
		or queen.protein < 0 or queen.protein > 400 or queen.water < 0 or queen.water > Queen.WATER_CAPACITY
		or queen.support < 0 or queen.support > 100 or queen.hygiene < 0 or queen.hygiene > 120
		or queen.x < 0 or queen.x >= Terrain.FINE_SIZE.x or queen.y < CHAMBER or queen.y > SURFACE
		or queen.target_x < 0 or queen.target_x >= Terrain.FINE_SIZE.x or queen.target_y < CHAMBER or queen.target_y > SURFACE
		or absi(queen.x - queen.target_x) + absi(queen.y - queen.target_y) > 1
		or absi(queen.heading_x) + absi(queen.heading_y) != 1
		or (queen.activity == "receive") != (worker_partner >= 0)
		or queen.brood_target != working_brood
		or (queen.activity == "dig" and dug >= DIGS)
	):
		return false
	adult_ids.assign(state.adult_ids)
	adult_sizes.assign(state.adult_sizes)
	var identities: Dictionary[int, bool] = {}
	for index: int in born:
		var identity := adult_ids[index]
		if identity < 0 or identity >= next_id or identities.has(identity) or adult_sizes[index] < 790 or adult_sizes[index] > 1230:
			return false
		identities[identity] = true
	for entry: Dictionary in state.children:
		if (
			entry.id < 0 or entry.id >= next_id or identities.has(entry.id)
			or not BodyDesign.accepts(entry.body) or entry.location not in [site + 1, site + 2]
			or entry.development < 0 or entry.development > Brood.HARDENED
			or entry.nutrition < 0 or entry.nutrition > Brood.GOOD_NUTRITION
			or entry.care < 0 or entry.care > 100
		):
			return false
		var child := Brood.new(entry.id, entry.body, entry.location)
		child.development = entry.development
		child.nutrition = entry.nutrition
		child.care = entry.care
		brood.append(child)
		identities[child.id] = true
	return working_brood < 0 or _find_brood(working_brood) != null


func restore_workers(workers: Array[Worker], protein_foragers: Array[int]) -> bool:
	for id: int in protein_foragers:
		if id < 0 or id >= workers.size() or workers[id].seeks_protein:
			return false
		workers[id].seeks_protein = true
	for index: int in workers.size():
		workers[index].founder_size = adult_sizes[index] / 1000.0
	return true
