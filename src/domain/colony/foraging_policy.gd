extends RefCounted

enum Mode { BALANCED, EXPLORE, FOLLOW_TRAILS }

var mode: int


func _init(selected: int) -> void:
	mode = selected


func choose_outbound(
	available: Array[Vector2i],
	scent: PackedFloat32Array,
	heading: Vector2i,
	random: RandomNumberGenerator
) -> Vector2i:
	if available.size() == 1:
		return available[0]
	var best_direction := Vector2i.ZERO
	var best_score := -1.0
	var scent_weight := 1.2
	var momentum := 0.57
	match mode:
		Mode.EXPLORE:
			scent_weight = 0.27
			momentum = 0.34
		Mode.FOLLOW_TRAILS:
			scent_weight = 4.0
			momentum = 0.68
	for index in range(available.size()):
		var direction := available[index]
		if direction == -heading:
			continue
		var score := scent[index] * scent_weight + random.randf()
		if direction == heading:
			score += momentum
		if score > best_score:
			best_direction = direction
			best_score = score
	return best_direction


static func accepts(value: Variant) -> bool:
	return typeof(value) == TYPE_INT and value >= Mode.BALANCED and value <= Mode.FOLLOW_TRAILS
