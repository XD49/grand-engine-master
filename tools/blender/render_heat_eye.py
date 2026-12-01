# Eye-level render of a heat/frost ground map with the real engine outline + Gasket, for the heat-vs-wall option card.
# Art, 2026-12-02. Usage: blender -b --factory-startup --python render_heat_eye.py -- <ground.png> <half_m> <out.png> [outline_ver]
# The ground PNG is a top view in world metres (x east, y north; +-half_m), as drawn by tools/comfy/heat_frost_lib.py.
# Blender after the FBX import: south = +y, east = -x (the build's 180 deg turn), so the plane's UVs are turned to match.
import bpy, sys, os, math
from mathutils import Vector
argv = sys.argv[sys.argv.index("--") + 1:]
GROUND, HALFM, OUT = argv[0], float(argv[1]), argv[2]; OVER = argv[3] if len(argv) > 3 else "v11"
LAY = r"D:\Game Dev\Dopamine Factory\GrandEngine\Assets\_Game\Art\Layout"
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
for f in ("PH_EngineOutline_s0_%s.fbx" % OVER, "PH_Gasket_s0_v07.fbx", "LD_Trays_Z2_s0.fbx"):
    p = os.path.join(LAY, f)
    if os.path.exists(p): bpy.ops.import_scene.fbx(filepath=p, axis_forward="-Z", axis_up="Y")
for o in list(bpy.data.objects):
    if o.name.startswith(("COL_", "VOL_", "Vol_")) or "Volume" in o.name: o.hide_render = True
# ground plane with the map; world (x, y) -> blender (-x, -y)
bpy.ops.mesh.primitive_plane_add(size=2 * HALFM, location=(0, 0, 0.01)); g = bpy.context.active_object; g.name = "HeatGround"
uv = g.data.uv_layers.active.data
for loop in g.data.loops:
    co = g.data.vertices[loop.vertex_index].co                    # local -h..h
    wx, wy = -co.x, -co.y                                          # world metres
    uv[loop.index].uv = ((wx + HALFM) / (2 * HALFM), (wy + HALFM) / (2 * HALFM))
m = bpy.data.materials.new("M_HeatGround"); m.use_nodes = True; nt = m.node_tree
tex = nt.nodes.new("ShaderNodeTexImage"); tex.image = bpy.data.images.load(GROUND); tex.interpolation = "Linear"
nt.links.new(tex.outputs["Color"], nt.nodes["Principled BSDF"].inputs["Base Color"]); g.data.materials.append(m)
sc = bpy.context.scene
sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading
sh.light = "STUDIO"; sh.color_type = "TEXTURE"; sh.show_shadows = True; sh.show_cavity = True
sc.world = sc.world or bpy.data.worlds.new("W"); sh.background_type = "VIEWPORT"; sh.background_color = (0.58, 0.62, 0.68)
sc.render.resolution_x, sc.render.resolution_y = 1200, 700; sc.render.film_transparent = False
sc.view_settings.view_transform = "Standard"; sc.view_settings.exposure = 1.5
sc.world.color = (0.30, 0.34, 0.40)
for o in bpy.data.objects:                                         # untextured models: their material colour
    if o.type == "MESH" and o is not g:
        for ms in o.material_slots:
            if ms.material and ms.material.use_nodes:
                b = ms.material.node_tree.nodes.get("Principled BSDF")
                if b: ms.material.diffuse_color = b.inputs["Base Color"].default_value
def cam(loc, look, lens):
    c = bpy.data.cameras.new("C"); c.lens = lens; c.clip_end = 1000; o = bpy.data.objects.new("C", c); sc.collection.objects.link(o)
    o.location = loc; o.rotation_euler = (Vector(look) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); sc.camera = o
# 3rd-person eye: behind and above the player who stands in the south court, looking out across the court to the south wall
# world player at (6, -34): blender (-6, 34). Camera 5 m behind (toward the engine), 3.2 m up.
EYE = [float(a) for a in argv[4].split(",")] if len(argv) > 4 else [-6.0, 24.0, 17.0, 0.0, 70.0, 0.0, 24.0]
cam(tuple(EYE[:3]), tuple(EYE[3:6]), EYE[6])
sc.render.filepath = OUT; bpy.ops.render.render(write_still=True); print("RENDERED", OUT)
