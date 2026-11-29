class_name NestSoil
extends RefCounted

const CELL_MASS := 8
enum Kind { LOAM, CLAY, GRIT }
const KINDS := [Kind.LOAM, Kind.CLAY, Kind.GRIT]

var kind: int
var hardness: int
var cohesion: int
var moisture: int


func _init(material: int, grain_resistance: int, bonding: int, humidity: int) -> void:
	kind = material
	hardness = grain_resistance
	cohesion = bonding
	moisture = humidity


func resistance() -> int:
	return hardness + cohesion - moisture


static func at(cell: Vector3i) -> NestSoil:
	var stratum := posmod(cell.x * 5 + cell.z * 7 + cell.y * 3, 13)
	if stratum < 3:
		return new(Kind.CLAY, 5, 4, 2)
	if stratum < 6:
		return new(Kind.GRIT, 6, 1, 1)
	return new(Kind.LOAM, 3, 3, 2)
