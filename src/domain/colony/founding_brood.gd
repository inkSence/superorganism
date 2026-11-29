extends RefCounted

const EGG_END := 320
const LARVA_END := 830
const PUPA_END := 1220
const HARDENED := 1380
const MIN_NUTRITION := 12
const GOOD_NUTRITION := 24

var id: int
var body: int
var location: int
var development := 0
var nutrition := 0
var care := 100


func _init(identity: int, design: int, place: int) -> void:
	id = identity
	body = design
	location = place


func stage() -> String:
	if development < EGG_END:
		return "egg"
	if development < LARVA_END:
		return "larva"
	return "pupa" if development < PUPA_END else "callow"


func needs_food(ration: int = GOOD_NUTRITION) -> bool:
	return stage() == "larva" and nutrition < ration and nutrition * (LARVA_END - EGG_END) < (development - EGG_END + 100) * ration


func feed(amount: int) -> int:
	var accepted := mini(amount, GOOD_NUTRITION - nutrition) if stage() == "larva" else 0
	nutrition += accepted
	return accepted


func groom() -> void:
	care = 100


func ready() -> bool:
	return development >= HARDENED


func adult_size() -> float:
	return lerpf(0.79, 1.12 if body == 0 else 1.23, clampf(float(nutrition - MIN_NUTRITION) / (GOOD_NUTRITION - MIN_NUTRITION), 0.0, 1.0))


func tick(time: int, temperature: int) -> void:
	if ready():
		return
	if time % 12 == 0:
		care = maxi(0, care - 1)
	if care < 30 or (stage() == "larva" and development >= LARVA_END - 1 and nutrition < MIN_NUTRITION):
		return
	if temperature < 20 and time % 2 != 0:
		return
	development += 1
