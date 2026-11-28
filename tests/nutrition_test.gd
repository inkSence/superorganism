extends SceneTree

const Worker = preload("res://src/domain/colony/natural_worker.gd")
const Brood = preload("res://src/domain/colony/natural_brood.gd")
const Body = preload("res://src/domain/colony/body_design.gd")
const Food = preload("res://src/domain/colony/food_patch.gd")
const Terrain = preload("res://src/domain/colony/terrain.gd")

var failures := 0


func _initialize() -> void:
	var body := Body.new(Body.Mode.CARRIER)
	var worker := Worker.new(0, body, Terrain.NEST)
	var larva := Brood.new(1, body, Terrain.NEST, Brood.EGG_TICKS)
	var sugar := Food.new(Terrain.NEST)
	var insect := Food.new(Terrain.NEST, 10, 0, Food.Kind.INSECT)
	worker.begin_drinking(sugar)
	_check(worker.protein_units() == 0 and larva.feed_protein_from(worker) == 0, "Sugar cannot feed protein-dependent brood.")
	var snapshot := worker.capture()
	snapshot.busy_ticks = 0
	snapshot.returning = false
	snapshot.trip_has_food = false
	worker.restore_motion(snapshot)
	var crop := worker.crop_units()
	_check(worker.collect_protein(insect) > 0, "Protein is gathered locally from insects.")
	_check(worker.crop_units() == crop, "Protein collection does not change sugar stores.")
	_check(worker.finish_food_trip_at_nest() == 0, "Protein trips do not report preexisting crop as a sugar delivery.")
	snapshot = worker.capture()
	snapshot.busy_ticks = 0
	worker.restore_motion(snapshot)
	_check(larva.feed_protein_from(worker) == 1 and worker.crop_units() == crop, "Brood takes protein without consuming sugar.")
	var protein_only := Worker.new(2, body, Terrain.NEST)
	snapshot = protein_only.capture()
	snapshot.protein = 1
	protein_only.restore_motion(snapshot)
	_check(protein_only.use_for_care(1) == 0 and protein_only.protein_units() == 1, "Protein cannot replace sugar.")
	_check(Worker.valid_motion(snapshot, Terrain.new()), "Protein state can be restored.")
	snapshot.protein = body.capacity + 1
	_check(not Worker.valid_motion(snapshot, Terrain.new()), "Protein capacity is validated.")
	if failures == 0:
		print("Nutrition tests passed.")
	quit(1 if failures else 0)


func _check(condition: bool, message: String) -> void:
	if not condition:
		failures += 1
		push_error(message)
