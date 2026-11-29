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
