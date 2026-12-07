extends Node3D
## A machine on a usable prop's root: `kind` (switch, button, turn, slot, keypad, panel, item, powered, gauge) says what a use does,
## `clip` showing it. It is live while on and every machine in `needs` is: $Door.needs = [$Door.get_path_to($Lever)].

signal used(part: String)  ## a use did something; `part` is the one used
signal switched(on: bool)
signal live_changed(live: bool)
signal refused(why: String)  ## "power", "code", or the item it wants
signal keyed(key: String)
signal picked(item: String)
signal changed  ## its state or output moved: what a machine that needs it listens for

@export_enum("switch", "button", "turn", "slot", "keypad", "panel", "item", "powered", "gauge") var kind := "switch"
@export var on := false
@export var needs: Array[NodePath] = []
@export var clip := ""
@export var run := ""
@export var roll := ""
@export var stops := 1
@export var level := ""
@export var steps := 1
@export var takes := ""
@export var keep := false
@export var item := ""
@export var code := ""
@export var lit := PackedStringArray()
@export var idle := PackedStringArray()
@export var fitted := PackedStringArray()
@export var glint := true

var live := false
var powered := true
var count := 0  # a turn's steps open
var entry := ""  # a keypad's keys so far
var state := ""  # a panel's keys, "1" up
var has_item := false
var shown := 0.0  # a gauge's reading
var keys: Array[String] = []
var _needs: Array = []
var _parts := {}  # name -> MeshInstance3D
var _glint
var _used := false
var _player: AnimationPlayer
var _root: Node
var _at := {}  # each clip's time
var _moves := {}  # clip -> [time it is going to (INF: looping), Callable when it gets there, or null]
var _opening := true
var _reels := []  # roll's reels: [node, rest Quaternion, axis, accumulated radians a frame, where it rests now, how far this roll takes it]


func _ready() -> void:
	_player = find_child("AnimationPlayer", true, false) as AnimationPlayer
	if _player:
		_root = _player.get_node(_player.root_node)
	for p in find_children("*", "MeshInstance3D", true, false):
		_parts[String(p.name)] = p
		var at := String(p.name).rfind("_key_")
		if at >= 0:
			keys.append(String(p.name).substr(at + 5))
	count = steps if on else 0
	_opening = not on
	has_item = on and kind == "slot" and not keep
	state = code if on and kind == "panel" else "0".repeat(keys.size())
	if _has(clip) and (kind in ["switch", "slot", "powered"] or kind == "turn" and steps == 1) and not keep:
		_pose(clip, _on_at(clip) if on else 0.0)
	var glow: BaseMaterial3D
	for n in Array(lit) + Array(idle):
		if _parts.has(n):
			if not glow:  # lamps light up
				glow = (_parts[n].mesh.surface_get_material(0) as BaseMaterial3D).duplicate()
				glow.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
			_parts[n].material_override = glow
	_show(fitted, has_item)
	_glint = preload("glint.gd").new()
	_glint.place(self, _moved())
	used.connect(func(_part: String) -> void: _used = true)
	var linked: Array = []
	for n in needs:
		linked.append(get_node(n))
	wire(linked)


## Uses it, carrying `items`, on `part` where it has keys. Whether it did anything.
func use(items: Array = [], part := "") -> bool:
	if kind == "item":
		items.append(item)
		picked.emit(item)
		used.emit(part)
		hide()
		process_mode = Node.PROCESS_MODE_DISABLED
		return true
	if kind == "gauge" or _moves.has(clip) and kind in ["switch", "turn", "slot", "powered"] or _moves.has(roll):
		return false
	if takes and kind != "slot" and not has_item:
		if takes not in items:
			refused.emit(takes)
			return false
		items.erase(takes)
		has_item = true
		_show(fitted, true)
		used.emit(part)
		return true
	match kind:
		"switch", "button":
			_switch(not on)
		"powered":
			if _has(roll):
				if not powered:
					refused.emit("power")
					return false
				_roll()
				_flip(true)
			elif not _needs.is_empty():  # on with its power, by itself
				if not powered:
					refused.emit("power")
				return false
			else:
				_switch(not on)
		"turn":
			if not powered:
				refused.emit("power")
				return false
			if _opening:
				count += 1
				if steps == 1:  # a gate worked by hand once powered: it stays open
					_play(clip, _len(clip))
				else:  # a wheel's turn: back to its start, a step on
					_play(clip, _len(clip), _pose.bind(clip, 0.0))
			else:
				count -= 1
				_pose(clip, _len(clip))
				_play(clip, 0.0)
			if count == steps or count == 0:
				_opening = count == 0
			_flip(count == steps)
		"slot":
			if keep:
				if takes not in items:
					refused.emit(takes)
					return false
				_show(fitted, true)
				_play(clip, _len(clip), func() -> void:
					_pose(clip, 0.0)
					_show(fitted, false))
				_flip(not on)
			elif has_item:
				items.append(takes)
				has_item = false
				_play(clip, 0.0, _show.bind(fitted, false))
				_flip(false)
			elif takes in items:
				items.erase(takes)
				has_item = true
				_show(fitted, true)
				_play(clip, _on_at(clip))
				_flip(true)
			else:
				refused.emit(takes)
				return false
		"keypad":
			var key := _key(part)
			if key.is_empty():
				return false
			_play(part, _len(part), _pose.bind(part, 0.0))
			keyed.emit(key)
			if not powered:
				refused.emit("power")
			elif key == "C":
				entry = ""
			elif key in ["on", "off"]:
				_flip(key == "on")
			elif code.is_empty():
				_flip(true)
			else:
				if key != "E":
					entry += key
				if key == "E" or entry.length() >= code.length():
					if entry == code:
						_flip(true)
					else:
						refused.emit("code")
					entry = ""
		"panel":
			var k := keys.find(_key(part))
			if k < 0:
				return false
			var up := state[k] == "0"
			state = state.substr(0, k) + ("1" if up else "0") + state.substr(k + 1)
			_play(part, _on_at(part) if up else 0.0)
			if not powered:
				refused.emit("power")
			_flip(state == code)
	used.emit(part)
	return true


## Sets it on or off without a use.
func set_on(value: bool) -> void:
	match kind:
		"turn":
			count = steps if value else 0
			_opening = not value
			if steps == 1:
				_play(clip, _len(clip) if value else 0.0)
		"panel":
			state = code if value else "0".repeat(keys.size())
			for k in keys.size():
				var part := _control(keys[k])
				_play(part, _on_at(part) if state[k] == "1" else 0.0)
		"slot":
			has_item = value and not keep
			_show(fitted, has_item)
		"item":
			visible = not value
			return
	if kind in ["switch", "slot", "powered"] and not keep:
		_play(clip, _on_at(clip) if value else 0.0)
	_flip(value)


## Every clip where it is going, at once (a loop keeps running): for a capture.
func settle() -> void:
	for c in _moves.keys():
		var move: Array = _moves[c]
		if move[0] == INF:
			continue
		_moves.erase(c)
		_pose(c, move[0])
		if move[1]:
			move[1].call()


## Its needs as nodes, the machines it reads, in place of `needs`' paths.
func wire(machines: Array) -> void:
	for m in _needs:
		m.changed.disconnect(_refresh)
	_needs = machines
	for m in _needs:
		m.changed.connect(_refresh)
	_refresh()


func output() -> float:
	if kind == "turn":
		return float(count) / steps if powered else 0.0
	if kind == "gauge":
		return shown
	return 1.0 if live else 0.0


func _flip(value: bool) -> void:
	if value != on:
		on = value
		switched.emit(on)
		if on and not powered and kind != "powered":
			refused.emit("power")
	_refresh()


func _switch(value: bool) -> void:
	if kind == "button":
		_play(clip, _len(clip), _pose.bind(clip, 0.0))
	else:
		_play(clip, _on_at(clip) if value else 0.0)
	_flip(value)


func _refresh() -> void:
	var was := live
	powered = _needs.all(func(m): return m.live)
	if kind == "powered" and not _needs.is_empty() and powered != on:
		on = powered
		_play(clip, _on_at(clip) if on else 0.0)
		switched.emit(on)
	if kind == "gauge":
		shown = _needs[0].output() if not _needs.is_empty() else 0.0
		on = shown > 0.0
	live = on and powered
	_show(lit, live)
	_show(idle, powered and not on)
	for k in keys.size():
		_show(_parts.keys().filter(func(n): return n.ends_with("_lamp_" + keys[k])), powered and state.substr(k, 1) == "1")
	if _has(run) and live != _moves.has(run):
		if live:
			_moves[run] = [INF, null]
		else:
			_moves.erase(run)
	if _has(level):
		_play(level, output() * _len(level))
	if live != was:
		live_changed.emit(live)
	changed.emit()


func _process(delta: float) -> void:
	_glint.wants = not _used and kind != "gauge" and not (kind == "powered" and not _needs.is_empty() and not _has(roll))
	for c in _moves.keys():
		var move: Array = _moves[c]
		var t: float = _at.get(c, 0.0)
		if move[0] == INF:
			_pose(c, fmod(t + delta, _len(c)))
			continue
		t = move_toward(t, move[0], delta)
		_pose(c, t)
		if t == move[0]:
			_moves.erase(c)
			if move[1]:
				move[1].call()


func _play(c: String, to: float, then = null) -> void:
	if _has(c):
		_moves[c] = [to, then]
	elif then:
		then.call()


## The clip `c`'s tracks at `t` seconds, set on its parts: each clip keeps its own time, so a lever stays thrown while an engine runs.
func _pose(c: String, t: float) -> void:
	if not _has(c):  # a key's press ends here through _play's callback, its clip there or not
		return
	_at[c] = t
	var a := _player.get_animation(c)
	for i in a.get_track_count():
		var node := _root.get_node_or_null(NodePath(String(a.track_get_path(i)).get_slice(":", 0))) as Node3D
		if not node:
			continue
		match a.track_get_type(i):
			Animation.TYPE_POSITION_3D:
				node.position = a.position_track_interpolate(i, t)
			Animation.TYPE_ROTATION_3D:
				node.quaternion = a.rotation_track_interpolate(i, t)
			Animation.TYPE_SCALE_3D:
				node.scale = a.scale_track_interpolate(i, t)
	if c == roll:
		var f := t * 30.0
		for r in _reels:
			var acc: PackedFloat32Array = r[3]
			var k := mini(int(f), acc.size() - 2)
			var turned: float = lerpf(acc[k], acc[k + 1], f - k) * r[5] / acc[acc.size() - 1]
			r[0].quaternion = r[1] * Quaternion(r[2], r[4] + turned)


func _has(c: String) -> bool:
	return not c.is_empty() and _player != null and _player.has_animation(c)


func _len(c: String) -> float:
	return _player.get_animation(c).length if _has(c) else 0.0


## Where `c` holds on: its end, or its middle when it ends where it starts (a recipe's track without keys plays there and back).
func _on_at(c: String) -> float:
	if not _has(c):
		return 0.0
	var a := _player.get_animation(c)
	for i in a.get_track_count():
		var same := true
		match a.track_get_type(i):
			Animation.TYPE_POSITION_3D:
				same = a.position_track_interpolate(i, 0.0).is_equal_approx(a.position_track_interpolate(i, a.length))
			Animation.TYPE_ROTATION_3D:
				same = a.rotation_track_interpolate(i, 0.0).is_equal_approx(a.rotation_track_interpolate(i, a.length))
			Animation.TYPE_SCALE_3D:
				same = a.scale_track_interpolate(i, 0.0).is_equal_approx(a.scale_track_interpolate(i, a.length))
		if not same:
			return a.length
	return a.length / 2


## Plays `roll` through, each reel on to a random step; the reels are the clip's rotation tracks turning a whole turn or more.
func _roll() -> void:
	var a := _player.get_animation(roll)
	if _reels.is_empty():
		var n := int(ceil(a.length * 30.0)) + 1
		for i in a.get_track_count():
			if a.track_get_type(i) != Animation.TYPE_ROTATION_3D:
				continue
			var node := _root.get_node_or_null(NodePath(String(a.track_get_path(i)).get_slice(":", 0))) as Node3D
			var rest := a.rotation_track_interpolate(i, 0.0)
			var axis := Vector3.ZERO
			var acc := PackedFloat32Array([0.0])
			var was := rest
			for k in range(1, n):
				var q := a.rotation_track_interpolate(i, minf(k / 30.0, a.length))
				var d := was.inverse() * q
				was = q
				if d.w < 0.0:  # the same turn the short way round
					d = -d
				if d.get_angle() < 1e-4:
					acc.append(acc[k - 1])
					continue
				if axis == Vector3.ZERO:
					axis = d.get_axis().normalized()
				acc.append(acc[k - 1] + d.get_angle() * signf(d.get_axis().dot(axis)))
			if node and acc[n - 1] > TAU - 0.01:
				_reels.append([node, rest, axis, acc, 0.0, 0.0])
	var step := TAU / stops
	for r in _reels:
		var whole: float = r[3][r[3].size() - 1]
		r[5] = whole + fposmod(step * (randi() % stops) - r[4] - whole, TAU)
	_at[roll] = 0.0
	_play(roll, a.length, func() -> void:
		for r in _reels:
			r[4] = fposmod(r[4] + r[5], TAU))


## The parts a use moves: its clip's or roll's, a keypad's or a panel's keys.
func _moved() -> Array:
	var out: Array = []
	for c in [clip, roll]:
		if not _has(c):
			continue
		var a := _player.get_animation(c)
		for i in a.get_track_count():
			var n := String(a.track_get_path(i)).get_slice(":", 0).get_file()
			if _parts.has(n) and _parts[n] not in out:
				out.append(_parts[n])
	for k in keys:
		if _control(k):
			out.append(_parts[_control(k)])
	return out


func _key(part: String) -> String:
	var at := part.rfind("_key_")
	return part.substr(at + 5) if at >= 0 and _parts.has(part) else ""


func _control(key: String) -> String:
	for n in _parts:
		if n.ends_with("_key_" + key):
			return n
	return ""


func _show(names, value: bool) -> void:
	for n in names:
		if _parts.has(n):
			_parts[n].visible = value
