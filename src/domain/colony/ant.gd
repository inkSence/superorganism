extends RefCounted

const Body = preload("res://src/domain/colony/ant_body.gd")

enum Role { WORKER, QUEEN }
enum Stage { EGG, LARVA, PUPA, CALLOW, ADULT }

const QUEEN_ID := -1
const STAGE_NAMES := ["egg", "larva", "pupa", "callow", "adult"]

var id: int:
	get: return _id
var role: Role:
	get: return _role
var stage: Stage:
	get: return _stage
var body: Body:
	get: return _body

var _id: int
var _role: Role
var _stage: Stage
var _body: Body


func _init(identity: int, individual_body: Body, initial_stage: Stage = Stage.EGG, caste: Role = Role.WORKER) -> void:
	assert((identity >= 0 and individual_body.design != null) if caste == Role.WORKER
		else (identity == QUEEN_ID and initial_stage == Stage.ADULT))
	assert(not individual_body.was_raised() or initial_stage == Stage.ADULT)
	_id = identity
	_role = caste
	_stage = initial_stage
	_body = individual_body


static func adult_worker(identity: int, design: Body.BodyDesign, raised_size: int = 0) -> RefCounted:
	return new(identity, Body.new(design, raised_size), Stage.ADULT)


func advance_to(next_stage: Stage) -> void:
	assert(next_stage == _stage + 1 and next_stage < Stage.ADULT)
	_stage = next_stage


func mature(raised_size: int = 0) -> void:
	assert(_stage == Stage.CALLOW)
	assert(raised_size == 0 or Body.accepts_raised_size(raised_size))
	if raised_size > 0:
		_body = _body.completed_growth(raised_size)
	_stage = Stage.ADULT


func stage_name() -> String:
	return STAGE_NAMES[_stage]
