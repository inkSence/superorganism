extends RefCounted

# Detached read data for the founding view. Coordinates are in nest cells.
class Point:
	var x: float
	var y: float
	var z: float

	func _init(column: float, height: float, depth: float) -> void:
		x = column
		y = height
		z = depth


class QueenPose:
	var id: int
	var position: Point
	var heading_x: int
	var heading_y: int
	var activity: String
	var progress: float
	var moving: bool
	var carries_earth: bool
	var brood_target: int
	var food_donor: int = -1


class BroodPose:
	var id: int
	var position: Point
	var stage: String
	var size: float
	var carried: bool


var queen: QueenPose
var brood: Array[BroodPose]
var milestone: int
var reserves: float
var hydration: float
var social_support: int
var surface_pile: Point
var surface_soil: int


func _init(observation: Dictionary) -> void:
	var pose: Dictionary = observation.queen
	queen = QueenPose.new()
	queen.id = pose.id
	queen.position = _point(pose.position)
	queen.heading_x = pose.heading_x
	queen.heading_y = pose.heading_y
	queen.activity = pose.activity
	queen.progress = pose.progress
	queen.moving = pose.moving
	queen.carries_earth = pose.carries_earth
	queen.brood_target = pose.brood_target
	queen.food_donor = pose.food_donor
	for observed: Dictionary in observation.brood:
		var child := BroodPose.new()
		child.id = observed.id
		child.position = _point(observed.position)
		child.stage = observed.stage
		child.size = observed.size
		child.carried = observed.carried
		brood.append(child)
	milestone = observation.milestone
	reserves = observation.reserves
	hydration = observation.hydration
	social_support = observation.social_support
	surface_pile = _point(observation.surface_pile)
	surface_soil = observation.surface_soil


static func _point(coordinates: Array) -> Point:
	return Point.new(coordinates[0], coordinates[1], coordinates[2])
