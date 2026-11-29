extends RefCounted

const BodyDesign = preload("res://src/domain/colony/body_design.gd")
const Ant = preload("res://src/domain/colony/ant.gd")
const EGG_TICKS := 17
const FIRST_ID := 1000

var ant: Ant:
	get: return _ant
var age: int:
	get: return _age

var _ant: Ant
var _age: int


func _init(individual_id: int, design: BodyDesign, initial_age: int = 0) -> void:
	_ant = Ant.new(FIRST_ID + individual_id, Ant.Body.new(design), _stage_at(initial_age, design))
	_age = initial_age


func _stage_at(progress: int, design: BodyDesign) -> Ant.Stage:
	if progress < EGG_TICKS:
		return Ant.Stage.EGG
	if progress < int(design.development_ticks * 0.73):
		return Ant.Stage.LARVA
	return Ant.Stage.PUPA if progress < design.development_ticks else Ant.Stage.CALLOW


func develop() -> bool:
	_age += 1
	var stage := _stage_at(_age, ant.body.design)
	if stage != ant.stage:
		ant.advance_to(stage)
	if ant.stage != Ant.Stage.CALLOW:
		return false
	ant.mature()
	return true


func capture() -> Dictionary:
	return {"id": ant.id - FIRST_ID, "body": ant.body.design.mode, "age": age}
