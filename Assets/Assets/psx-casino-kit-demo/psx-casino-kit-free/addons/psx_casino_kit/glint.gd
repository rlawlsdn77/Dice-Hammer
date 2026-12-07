extends Sprite3D
## The sparkle machine.gd and pickup.gd put over what can be used while their `glint` is on and they still `wants` it.
## `shown` turns every one off at once: preload("res://addons/psx_casino_kit/glint.gd").shown = false

static var shown := true

var wants := true
var _time := 0.0


func _init() -> void:
	name = "Glint"
	var img := Image.create(16, 16, false, Image.FORMAT_RGBA8)
	for y in 16:
		for x in 16:
			var d := Vector2(absf(x - 7.5), absf(y - 7.5))
			var v := clampf(1.0 - (d.x * d.y) / 6.0 - d.length() / 9.0, 0.0, 1.0)
			img.set_pixel(x, y, Color(1, 1, 0.9, v))
	texture = ImageTexture.create_from_image(img)
	pixel_size = 0.01
	billboard = BaseMaterial3D.BILLBOARD_ENABLED
	shaded = false
	texture_filter = BaseMaterial3D.TEXTURE_FILTER_NEAREST
	cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	visible = false


## Puts it on `host` over `parts` (all its meshes if none): above a small one, before the face (+Z) of a tall one.
func place(host: Node3D, parts: Array) -> void:
	host.add_child(self)
	var meshes: Array = parts if not parts.is_empty() else host.find_children("*", "MeshInstance3D", true, false)
	var box := AABB()
	var first := true
	for m: MeshInstance3D in meshes:
		var b := _local(host, m) * m.get_aabb()
		box = b if first else box.merge(b)
		first = false
	var c := box.get_center()
	position = Vector3(c.x, box.end.y + 0.03, box.end.z) if box.size.y < 0.5 else Vector3(c.x, c.y, box.end.z + 0.04)
	_time = host.global_position.x * 0.7  # neighbours glint out of step


func _process(delta: float) -> void:
	_time += delta
	var t := fmod(_time, 1.6)
	var s := sin(clampf(t / 0.8, 0.0, 1.0) * PI)
	var host := get_parent()
	if not "glint" in host:  # its prop's script taken off
		queue_free()
		return
	visible = shown and wants and host.glint and host.visible and s > 0.02
	var cam := get_viewport().get_camera_3d()
	var far := global_position.distance_to(cam.global_position) / 3.0 if cam else 1.0
	scale = Vector3.ONE * maxf(0.01, s) * clampf(far, 0.5, 4.0)  # about one size on screen, near or far
	rotation.z = t * 1.5


static func _local(host: Node3D, n: Node3D) -> Transform3D:
	var t := Transform3D.IDENTITY
	while n and n != host:
		t = n.transform * t
		n = n.get_parent() as Node3D
	return t
