extends RefCounted

const BodyDesign = preload("res://src/domain/colony/body_design.gd")

var id: int
var body: BodyDesign
var age: int


func _init(individual_id: int, design: BodyDesign, initial_age: int = 0) -> void:
	id = individual_id
	body = design
	age = initial_age


func develop() -> bool:
	age += 1
	return age >= body.development_ticks


func capture() -> Dictionary:
	return {"id": id, "body": body.mode, "age": age}
