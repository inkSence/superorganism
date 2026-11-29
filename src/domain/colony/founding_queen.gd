extends RefCounted

const FoodStock = preload("res://src/domain/foraging/food_stock.gd")
const Ant = preload("res://src/domain/colony/ant.gd")
const INITIAL_ENERGY := 2600
const INITIAL_FAT := 1450
const INITIAL_MUSCLE := 150
const INITIAL_PROTEIN := 20
const WATER_CAPACITY := 600
const FIRST_WORKER_FOOD := 420
const INSECT_NUTRITION := 18
const MOVEMENT_TICKS := 6
const DIG_TICKS := 20
const REST_TICKS := 18

# Integer quantities keep transfers and saved state exact. The nest supplies local observations.
var ant: Ant:
	get: return _ant
var _ant := Ant.new(Ant.QUEEN_ID, Ant.Body.new(), Ant.Stage.ADULT, Ant.Role.QUEEN)
var energy := INITIAL_ENERGY
var fat := INITIAL_FAT
var muscle := INITIAL_MUSCLE
var protein := INITIAL_PROTEIN
var water := WATER_CAPACITY
var support := 0
var hygiene := 0
var x: int
var y: int
var target_x: int
var target_y: int
var heading_x := 1
var heading_y := 0
var wait := 0
var duration := 0
var activity := "search"
var brood_target := -1
var earth := false


func _init(column: int, height: int) -> void:
	x = column
	y = height
	target_x = x
	target_y = y


func metabolize(tick: int, humidity: int) -> void:
	if tick % 12 == 0:
		hygiene = mini(120, hygiene + 1)
	energy = maxi(0, energy - (1 if tick % 2 == 0 else 0))
	if muscle > 0 and tick % 18 == 0:
		muscle -= 1
		protein += 1
	if energy < 500 and fat > 0:
		fat -= 1
		energy += 1
	if tick % 8 == 0:
		water = maxi(0, water - (1 if humidity >= 60 else 3))
	if tick % 4 == 0:
		support = maxi(0, support - 1)


func observe_worker(care_observed: bool) -> void:
	support = mini(100, support + (7 if care_observed else 3))


func accepts_site(cover: int, moisture: int, diggable: bool) -> bool:
	return cover >= 60 and moisture >= 45 and moisture <= 85 and diggable


func can_lay(body_cost: int) -> bool:
	return energy >= 220 and water >= 70 and protein >= body_cost


func lay(body_cost: int) -> void:
	assert(can_lay(body_cost))
	energy -= 40
	protein -= body_cost


func fund_feeding(maximum: int) -> int:
	var amount := mini(maximum, mini(protein, maxi(0, energy - 60) / 3))
	protein -= amount
	energy -= 3 * amount
	return amount


func wants_food(kind: int) -> bool:
	return protein < 180 if kind == FoodStock.Kind.INSECT else energy < INITIAL_ENERGY - FIRST_WORKER_FOOD


func accept_food(kind: int) -> bool:
	if not wants_food(kind):
		return false
	if kind == FoodStock.Kind.INSECT:
		protein += INSECT_NUTRITION
		return true
	energy += FIRST_WORKER_FOOD
	return true


func begin(action: String, ticks: int, individual: int = -1) -> void:
	activity = action
	wait = ticks
	duration = ticks
	brood_target = individual


func travel(column: int, height: int, action: String = "search") -> void:
	target_x = column
	target_y = height
	heading_x = signi(column - x)
	heading_y = signi(height - y)
	begin(action, MOVEMENT_TICKS)


func progress() -> float:
	return 0.0 if duration <= 0 else 1.0 - float(wait) / duration


func moving() -> bool:
	return x != target_x or y != target_y


func advance() -> bool:
	if wait > 0:
		wait -= 1
	if wait != 0:
		return false
	if moving():
		x = target_x
		y = target_y
	return true
