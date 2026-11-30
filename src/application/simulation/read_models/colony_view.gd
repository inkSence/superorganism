extends RefCounted

const FoundingObservation = preload("res://src/application/simulation/read_models/founding_observation.gd")
const SpatialView = preload("res://src/application/simulation/read_models/spatial_view.gd")
const FoodKind = preload("res://src/domain/foraging/food_stock.gd").Kind


static func ant_observation(observation: Dictionary) -> Dictionary:
	if observation.has("memory"):
		observation.memory = SpatialView.cell(observation.memory)
	return observation


static func from_domain(view: Dictionary) -> Dictionary:
	if view.has("founding"):
		view.founding = FoundingObservation.new(view.founding)
	for field: String in ["depot", "nursery_cell", "mark", "shaft_base"]:
		view[field] = SpatialView.cell(view[field])
	for worker: Dictionary in view.workers:
		if worker.has("soil_load"):
			worker.soil_face = SpatialView.cell(worker.soil_face)
			worker.soil_route = SpatialView.cell(worker.soil_route)
	for source: Dictionary in view.food:
		source.cell = SpatialView.cell(source.cell)
	var earth: Dictionary = view.earthworks
	for pile: Dictionary in earth.piles:
		pile.cell = SpatialView.cell(pile.cell)
	for face: Dictionary in earth.faces:
		face.cell = SpatialView.cell(face.cell)
	for decision: Dictionary in earth.decisions:
		decision.face = SpatialView.cell(decision.face)
		decision.memory = SpatialView.cell(decision.memory)
	for job: Dictionary in earth.jobs:
		for field: String in ["face", "stand", "position", "destination"]:
			job[field] = SpatialView.cell(job[field])
	return view
