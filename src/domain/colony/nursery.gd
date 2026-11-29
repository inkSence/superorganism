extends RefCounted

const BodyDesign = preload("res://src/domain/colony/body_design.gd")
const Brood = preload("res://src/domain/colony/brood.gd")
const Ant = preload("res://src/domain/colony/ant.gd")
const FEED_TICKS := 22
const MAX_BROOD := 5

var _sugar := 0
var _protein := 0
var _queen_energy := 0.90
var _lay_delay := 60
var _grown := 0
var _next_brood := 0
var _brood: Array[Brood] = []
var _growth: Dictionary[int, int] = {}


func accept_sugar(units: int) -> void:
	_sugar += units


func accept_protein(units: int) -> void:
	_protein += units


func has_protein() -> bool:
	return _protein > 0


func take_protein(limit: int) -> int:
	var amount := mini(_protein, limit)
	_protein -= amount
	return amount


func feed_worker() -> bool:
	if _sugar <= 0:
		return false
	_sugar -= 1
	return true


func tick(future_body: BodyDesign, worker_slots: int) -> Array[Ant]:
	var matured: Array[Ant] = []
	_queen_energy = maxf(0.0, _queen_energy - 0.0007)
	_lay_delay = maxi(_lay_delay - 1, 0)
	if _queen_energy < 0.72 and feed_worker():
		_queen_energy = minf(1.0, _queen_energy + 0.25)
	if _lay_delay == 0 and _brood.size() < MAX_BROOD and _queen_energy > 0.5 and _sugar >= 3:
		_sugar -= 2
		_lay_delay = 90
		_brood.append(Brood.new(_next_brood, future_body))
		_next_brood += 1
	for larva: Brood in _brood.duplicate():
		if larva.ant.stage == Ant.Stage.LARVA:
			var remaining: int = _growth.get(larva.ant.id, 0)
			if remaining == 0:
				if _protein == 0:
					continue
				_protein -= 1
				remaining = FEED_TICKS
			_growth[larva.ant.id] = remaining - 1
		if larva.age == larva.ant.body.design.development_ticks - 1 and matured.size() >= worker_slots:
			continue
		if larva.develop():
			_growth.erase(larva.ant.id)
			_brood.erase(larva)
			matured.append(larva.ant)
			_grown += 1
	return matured


func read_view() -> Dictionary:
	var stages: Array[String] = []
	for individual: Brood in _brood:
		stages.append(individual.ant.stage_name())
	return {"sugar": _sugar, "protein": _protein, "stages": stages, "grown": _grown}


func capture() -> Dictionary:
	var individuals: Array[Dictionary] = []
	for individual: Brood in _brood:
		individuals.append(individual.capture().merged({"growth": _growth.get(individual.ant.id, 0)}))
	return {
		"sugar": _sugar, "protein": _protein, "queen": _queen_energy, "delay": _lay_delay,
		"grown": _grown, "next_brood": _next_brood, "brood": individuals,
	}


static func restore(data: Dictionary) -> RefCounted:
	for key: String in ["sugar", "protein", "delay", "grown", "next_brood"]:
		if not data.get(key) is int or data[key] < 0 or data[key] > 100000000:
			return null
	if (
		not data.get("queen") is float or not is_finite(data.queen) or data.queen < 0.0 or data.queen > 1.0
		or data.delay > 90 or not data.get("brood") is Array or data.brood.size() > MAX_BROOD
		or data.next_brood != data.grown + data.brood.size()
	):
		return null
	var nursery := new()
	nursery._sugar = data.sugar
	nursery._protein = data.protein
	nursery._queen_energy = data.queen
	nursery._lay_delay = data.delay
	nursery._grown = data.grown
	nursery._next_brood = data.next_brood
	var last_id := -1
	for item: Variant in data.brood:
		if (
			not item is Dictionary or not item.get("id") is int or item.id <= last_id or item.id >= data.next_brood
			or not BodyDesign.accepts(item.get("body")) or not item.get("age") is int or item.age < 0
			or not item.get("growth") is int or item.growth < 0 or item.growth >= FEED_TICKS
		):
			return null
		var design := BodyDesign.new(item.body)
		if item.age >= design.development_ticks or (item.age < Brood.EGG_TICKS and item.growth != 0):
			return null
		nursery._brood.append(Brood.new(item.id, design, item.age))
		if item.age > Brood.EGG_TICKS:
			nursery._growth[Brood.FIRST_ID + item.id] = item.growth
		last_id = item.id
	return nursery


func recognizes_adult(identity: int) -> bool:
	return identity >= Brood.FIRST_ID and identity < Brood.FIRST_ID + _next_brood and _brood.all(
		func(individual: Brood) -> bool: return individual.ant.id != identity)
