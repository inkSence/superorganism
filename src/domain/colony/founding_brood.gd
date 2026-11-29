extends RefCounted

const Ant = preload("res://src/domain/colony/ant.gd")
const BodyDesign = preload("res://src/domain/colony/body_design.gd")
const EGG_END := 320
const LARVA_END := 830
const PUPA_END := 1220
const HARDENED := 1380
const MIN_NUTRITION := 12
const GOOD_NUTRITION := 24

var ant: Ant:
	get: return _ant
var location: int
var development: int:
	get: return _development
var nutrition := 0
var care := 100
var _ant: Ant
var _development: int


func _init(identity: int, design: int, place: int, progress: int = 0) -> void:
	_ant = Ant.new(identity, Ant.Body.new(BodyDesign.new(design)), _stage_at(progress))
	location = place
	_development = progress


static func _stage_at(progress: int) -> Ant.Stage:
	if progress < EGG_END:
		return Ant.Stage.EGG
	if progress < LARVA_END:
		return Ant.Stage.LARVA
	return Ant.Stage.PUPA if progress < PUPA_END else Ant.Stage.CALLOW


func needs_food(ration: int = GOOD_NUTRITION) -> bool:
	return ant.stage == Ant.Stage.LARVA and nutrition < ration and nutrition * (LARVA_END - EGG_END) < (_development - EGG_END + 100) * ration


func feed(amount: int) -> int:
	var accepted := clampi(amount, 0, GOOD_NUTRITION - nutrition) if ant.stage == Ant.Stage.LARVA else 0
	nutrition += accepted
	return accepted


func groom() -> void:
	care = 100


func ready() -> bool:
	return _development >= HARDENED


func mature() -> Ant:
	assert(ready())
	ant.mature(roundi(adult_size() * 1000))
	return ant


func adult_size() -> float:
	var full_size := 1.12 if ant.body.design.mode == BodyDesign.Mode.LIGHT else 1.23
	return lerpf(0.79, full_size, clampf(float(nutrition - MIN_NUTRITION) / (GOOD_NUTRITION - MIN_NUTRITION), 0.0, 1.0))


func tick(time: int, temperature: int) -> void:
	if ready():
		return
	if time % 12 == 0:
		care = maxi(0, care - 1)
	if care < 30 or (ant.stage == Ant.Stage.LARVA and _development >= LARVA_END - 1 and nutrition < MIN_NUTRITION):
		return
	if temperature < 20 and time % 2 != 0:
		return
	_development += 1
	match _development:
		EGG_END:
			ant.advance_to(Ant.Stage.LARVA)
		LARVA_END:
			ant.advance_to(Ant.Stage.PUPA)
		PUPA_END:
			ant.advance_to(Ant.Stage.CALLOW)
