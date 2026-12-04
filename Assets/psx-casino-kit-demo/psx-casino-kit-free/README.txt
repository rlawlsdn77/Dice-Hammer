PSX Casino Kit Free
===================

15 PS1-style pieces to build a bank of slot machines on a casino's floor, taken from PSX Casino
Kit (139 pieces for a casino after hours: the gaming floor, slots and tables, the bar, the
cashier's cage, the count room and the vault, security's monitors, the street front, a level to
solve):
https://heyheythere.itch.io/psx-casino-kit
Low-poly, one point-filtered texture atlas, the shading baked into vertex colours, real-world
scale (1 unit = 1 metre).

What's in the zip
-----------------
glb/        one file per piece, with its animations (the best format for Godot, Blender, three.js)
fbx/        one file per piece, with its animations as takes (Unreal, Unity, most 3D apps)
obj/        one file per piece, still (any 3D app)
textures/   atlas.png, the one texture every piece uses, and the seamless damask, dado, frieze,
            mirror, carpet and ceiling textures it tiles from, 128x128 a metre, for your own
            geometry
icons/      an icon per piece, 256x256 PNG with transparency
props.json  every piece: title, group, size, triangles, parts and animations
blender/    every piece in one .blend, the atlas packed in
addons/     the Godot addon, psx_casino_kit/: this folder is a Godot 4.3+ project that opens on
            its gallery (.gdignore keeps Godot out of the other folders)

The grid
--------
Everything snaps to a 2 m grid, 3 m a storey, as PSX Hospital Kit's. A floor or ceiling covers
one 2 x 2 m cell, its pivot at the cell's centre on the floor (the ceiling hangs 3 m above it). A
wall is 2 m long and 0.2 m thick, centred on a cell's edge, its front facing -Y in Blender (+Z in
Godot, -Z in Unity). A post fills the corner where walls meet. The staff door goes in the
doorway at the same point; the sconce against a wall, 0.1 m off its line. The jackpot meter hangs
on its chains from the ceiling.

Godot 4.3 and later
-------------------
Copy addons/psx_casino_kit/ into your project's addons/ folder. Each piece is a scene in props/:
drag it into your level and turn on grid snapping at 1 m. It has a box collider (StaticBody3D) on
each of its parts: the doorway's leave the way through clear and the door's moves with it. A
piece with animations has an AnimationPlayer:

    slot_machine.get_node("AnimationPlayer").play("pull")   # the piece in your level

demo/gallery.tscn shows every piece: drag to turn, arrows to browse, A for all of them.
PSX Casino Kit uses the same addon folder: it installs over this one.
The catalog is lit without distance fog so the whole collection stays visible.
The pieces use one material, props.tres: the atlas times the vertex colours, lit, so your lights
fall on them. For the full PS1 look (vertex snap, affine textures, 240p, dither), PSX Look comes with it, off as it starts.
With PSX Look in res://addons/psx_look/, the gallery shows the pieces through it (P toggles it).

Other engines and apps
----------------------
Use fbx/, glb/ or obj/ with textures/atlas.png. Set the texture's filtering to nearest/point and
turn off mipmaps for the crisp PS1 texels, and multiply it by the vertex colours (the baked
shading) in your material.

License: CC BY 4.0, see LICENSE.txt for the credit line. Made by heyheythere: https://heyheythere.itch.io
