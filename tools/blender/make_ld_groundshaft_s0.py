# Stage-0 grey boxes of the Ground Shaft kit (working names), Level Designer 2026-12-06.
# Spec: Systems "Fuel tiers and freeze rule v04" (f) pieces + warm strip, (h) crossing, (j) Belt Tunnel;
#       "M1 on one page v03" section 7 (warm ring, shafts shrink with the ring).
# Headless only (home PC busy): no renders. Run:
#   "C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python tools/blender/make_ld_groundshaft_s0.py
# Every piece: origin = tile centre on the ground (Grid.ToTile rounds, so tile centres are whole metres).
# Blender +Y = the shaft / belt direction = Unity +Z after export (axis_forward -Z, up Y).
# Shaft axis height 0.42 m; every piece tops out at 0.6 m (shaft_ground_h, hop-able), except the
# take-off's bronze bearing block against the Engine face (0.9 m, never in a walking line).
import bpy, os
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OD = os.path.join(ROOT, "ArtSource", "Buildings", "GroundShaft")
os.makedirs(OD, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
STEEL, STEEL_D, BRONZE, ROD, BELT, HOLE, MARK, COL = (
    "#8a8378", "#5e5952", "#a8783c", "#b0aaa0", "#336b75", "#151515", "#d8b040", "#ff00ff")
AX = 0.42      # shaft axis height
R_ROD = 0.11   # rod radius
TOP = 0.60     # shaft_ground_h


def hexcol(h):
    h = h.lstrip("#"); return [(int(h[i:i + 2], 16) / 255) ** 1.2 for i in (0, 2, 4)] + [1.0]


def new_coll(name):
    c = bpy.data.collections.new(name); sc.collection.children.link(c); return c


def parent_to(ob, par):
    bpy.context.view_layer.update(); ob.parent = par; ob.matrix_parent_inverse = par.matrix_world.inverted()


def put(ob, coll, col, name, par):
    for c in ob.users_collection: c.objects.unlink(ob)
    coll.objects.link(ob); ob.color = hexcol(col); ob.name = name; ob.data.name = name
    if par is not None: parent_to(ob, par)
    return ob


def box(coll, par, name, lo, hi, col):
    lo, hi = Vector(lo), Vector(hi)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(lo + hi) / 2)
    ob = bpy.context.active_object; ob.scale = hi - lo
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    ob = put(ob, coll, col, name, par)
    if name.startswith("COL_"): ob.display_type = "WIRE"; ob.hide_render = True
    return ob


def cyl(coll, par, name, a, b, r, col, verts=10):
    a, b = Vector(a), Vector(b); d = b - a
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=r, depth=d.length, location=(a + b) / 2)
    ob = bpy.context.active_object; ob.rotation_euler = d.to_track_quat("Z", "Y").to_euler()
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    return put(ob, coll, col, name, par)


def wedge(coll, par, name, x0, x1, y0, y1, z_top0, z_top1, z_bot, col):
    """a ramp: top goes from z_top0 at y0 to z_top1 at y1, flat bottom at z_bot"""
    v = [(x0, y0, z_bot), (x1, y0, z_bot), (x1, y1, z_bot), (x0, y1, z_bot),
         (x0, y0, z_top0), (x1, y0, z_top0), (x1, y1, z_top1), (x0, y1, z_top1)]
    f = [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    me = bpy.data.meshes.new(name); me.from_pydata(v, [], f); me.update()
    ob = bpy.data.objects.new(name, me); coll.objects.link(ob); ob.color = hexcol(col)
    if par is not None: parent_to(ob, par)
    return ob


def empty(coll, par, name, loc, size=0.25, kind="ARROWS"):
    e = bpy.data.objects.new(name, None); e.empty_display_type = kind; e.empty_display_size = size
    e.location = loc; coll.objects.link(e)
    if par is not None: parent_to(e, par)
    return e


def rod(coll, par, name, y0, y1):
    """the turning rod with a flat key bar so the spin reads from 3rd person"""
    cyl(coll, par, name, (0, y0, AX), (0, y1, AX), R_ROD, ROD)
    box(coll, par, name + "_Key", (-0.025, y0 + 0.02, AX + R_ROD - 0.01), (0.025, y1 - 0.02, AX + R_ROD + 0.03), MARK)


def saddle(coll, par, name, y0, y1):
    """bearing saddle: a pedestal under the rod and a cap over it (the 0.6 m top)"""
    box(coll, par, name + "_Ped", (-0.30, y0, 0.0), (0.30, y1, AX - R_ROD), STEEL_D)
    box(coll, par, name + "_Cap", (-0.22, y0, AX + R_ROD), (0.22, y1, TOP), STEEL_D)
    box(coll, par, name + "_Bolt", (-0.27, y0 + 0.02, AX - 0.04), (0.27, y1 - 0.02, AX + 0.04), BRONZE)


def cradle(coll, par, name, y0, y1):
    """the low iron trough the rod lies in: a sill and two cheeks"""
    box(coll, par, name + "_Sill", (-0.42, y0, 0.0), (0.42, y1, 0.08), STEEL_D)
    box(coll, par, name + "_CheekL", (-0.42, y0, 0.08), (-0.30, y1, 0.34), STEEL)
    box(coll, par, name + "_CheekR", (0.30, y0, 0.08), (0.42, y1, 0.34), STEEL)


def stats(coll):
    mesh = [o for o in coll.objects if o.type == "MESH" and not o.name.startswith("COL_")]
    tris = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in mesh)
    verts = sum(len(o.data.vertices) for o in mesh)
    print("PIECE", coll.name, "verts", verts, "tris", tris)
    return verts, tris


def export(coll, fname):
    bpy.ops.object.select_all(action="DESELECT")
    for o in coll.objects: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(OD, fname), use_selection=True, apply_scale_options="FBX_SCALE_ALL",
                             axis_forward="-Z", axis_up="Y", bake_space_transform=False, object_types={"EMPTY", "MESH"},
                             use_mesh_modifiers=True, add_leaf_bones=False, bake_anim=False)


# ---------------------------------------------------------------- (1) Ground Shaft: one 1 m tile, laid by the metre along +Y
c = new_coll("GroundShaft")
root = empty(c, None, "GroundShaft", (0, 0, 0), 0.5, "PLAIN_AXES")
cradle(c, root, "Cradle", -0.5, 0.5)
saddle(c, root, "Saddle", -0.5, -0.36)          # one saddle per metre, at the tile seam behind
spin = empty(c, root, "SHAFT_Spin", (0, 0, AX), 0.3, "SINGLE_ARROW")  # Coder: spin rod children about local Y
spin.rotation_euler = (-1.5708, 0, 0)          # arrow along +Y
rod_par = empty(c, root, "Rod", (0, 0, 0), 0.1)
rod(c, rod_par, "RodMesh", -0.36, 0.5)
empty(c, root, "SHAFT_In", (0, -0.5, AX)); empty(c, root, "SHAFT_Out", (0, 0.5, AX))
box(c, root, "COL_GroundShaft", (-0.5, -0.5, 0.0), (0.5, 0.5, TOP), COL)
stats(c); export(c, "PH_GroundShaft_s0_v01.fbx")

# ---------------------------------------------------------------- (2) Bevel Box: 1 x 1 gearbox, L (90 turn) and T (split)
def bevel(name, outs, ox):
    c = new_coll(name)
    root = empty(c, None, name, (ox, 0, 0), 0.5, "PLAIN_AXES")
    o = Vector((ox, 0, 0))
    box(c, root, "Housing", o + Vector((-0.42, -0.42, 0)), o + Vector((0.42, 0.42, 0.50)), STEEL_D)
    box(c, root, "Lid", o + Vector((-0.36, -0.36, 0.50)), o + Vector((0.36, 0.36, 0.55)), STEEL)
    gear = empty(c, root, "GEAR_Spin", o + Vector((0, 0, 0.55)), 0.2, "SINGLE_ARROW")  # Coder: spin about local Z
    cyl(c, gear, "SunWheel", o + Vector((0, 0, 0.55)), o + Vector((0, 0, TOP)), 0.24, BRONZE, 12)
    box(c, gear, "SunWheel_Spoke", o + Vector((-0.22, -0.03, 0.58)), o + Vector((0.22, 0.03, TOP + 0.005)), MARK)
    sides = {"S": (0, -1), "N": (0, 1), "E": (1, 0), "W": (-1, 0)}
    used = {"S": "SHAFT_In"}; used.update(outs)
    for s, (dx, dy) in sides.items():
        d = Vector((dx, dy, 0))
        if s in used:   # bronze port collar out to the tile edge
            cyl(c, root, "Port_" + s, o + d * 0.42 + Vector((0, 0, AX)), o + d * 0.5 + Vector((0, 0, AX)), 0.15, BRONZE, 10)
            empty(c, root, used[s], o + d * 0.5 + Vector((0, 0, AX)))
        else:           # blank boss plate
            lo = o + Vector((-0.12 if dx == 0 else 0.42 * dx, -0.12 if dy == 0 else 0.42 * dy, AX - 0.12))
            hi = o + Vector((0.12 if dx == 0 else 0.46 * dx, 0.12 if dy == 0 else 0.46 * dy, AX + 0.12))
            box(c, root, "Blank_" + s, tuple(min(a, b) for a, b in zip(lo, hi)), tuple(max(a, b) for a, b in zip(lo, hi)), STEEL)
    box(c, root, "COL_" + name, o + Vector((-0.5, -0.5, 0)), o + Vector((0.5, 0.5, TOP)), COL)
    stats(c); export(c, "PH_%s_s0_v01.fbx" % name)
    # the FBX keeps the root at ox; reset so the Coder gets origin = tile centre
    return c, root


cL, rL = bevel("BevelBox_L", {"E": "SHAFT_Out_A"}, 0.0)
cT, rT = bevel("BevelBox_T", {"E": "SHAFT_Out_A", "W": "SHAFT_Out_B"}, 0.0)

# ---------------------------------------------------------------- (3) Belt Tunnel: ONE end; the pair = this + a copy turned 180
# Belt comes in along +Y at belt height (0.12, like Belts.cs Track), dives under the hood at the +Y half.
# Exit end = same mesh rotated 180 deg about Z on the far side of the gap (1-4 tiles, belt_tunnel_gap_max).
c = new_coll("BeltTunnel")
root = empty(c, None, "BeltTunnel", (0, 0, 0), 0.5, "PLAIN_AXES")
box(c, root, "BeltIn", (-0.46, -0.5, 0.0), (0.46, -0.05, 0.12), BELT)
wedge(c, root, "Ramp", -0.38, 0.38, -0.05, 0.40, 0.12, -0.25, -0.30, BELT)
box(c, root, "Throat", (-0.40, -0.05, -0.02), (0.40, 0.42, 0.01), HOLE)
box(c, root, "WallL", (-0.48, -0.05, 0.0), (-0.40, 0.5, 0.50), STEEL)
box(c, root, "WallR", (0.40, -0.05, 0.0), (0.48, 0.5, 0.50), STEEL)
box(c, root, "Roof", (-0.48, -0.05, 0.46), (0.48, 0.5, 0.56), STEEL_D)
box(c, root, "Lip", (-0.48, -0.12, 0.40), (0.48, -0.05, 0.58), BRONZE)
box(c, root, "Back", (-0.48, 0.42, 0.0), (0.48, 0.5, 0.56), STEEL_D)
box(c, root, "Arrow", (-0.05, 0.05, 0.56), (0.05, 0.40, 0.59), MARK)      # flow direction, read from above
box(c, root, "ArrowHead", (-0.14, 0.30, 0.56), (0.14, 0.38, 0.59), MARK)
empty(c, root, "BELT_In", (0, -0.5, 0.12)); empty(c, root, "BELT_Under", (0, 0.4, -0.25))
box(c, root, "COL_BeltTunnel", (-0.5, -0.12, 0.0), (0.5, 0.5, TOP), COL)   # belt half stays walk-on like a belt
stats(c); export(c, "PH_BeltTunnel_s0_v01.fbx")

# ---------------------------------------------------------------- (4) Take-off: the first tile out of an Engine face socket
# Tile centre 0.5 m off the face; the face plane is at local y = -0.5. The bronze bearing block is the Ancients' old
# socket (sunk 0.2 m into the face stone); the Master bolts a drive flange and the first rod onto it.
c = new_coll("ShaftTakeoff")
root = empty(c, None, "ShaftTakeoff", (0, 0, 0), 0.5, "PLAIN_AXES")
box(c, root, "SocketBlock", (-0.5, -0.70, 0.0), (0.5, -0.32, 0.90), BRONZE)
box(c, root, "SocketCrown", (-0.38, -0.70, 0.90), (0.38, -0.36, 1.02), BRONZE)
box(c, root, "Footing", (-0.5, -0.5, 0.0), (0.5, 0.5, 0.08), STEEL_D)
spin = empty(c, root, "SHAFT_Spin", (0, 0, AX), 0.3, "SINGLE_ARROW"); spin.rotation_euler = (-1.5708, 0, 0)
rod_par = empty(c, root, "Rod", (0, 0, 0), 0.1)
cyl(c, rod_par, "Flange", (0, -0.32, AX), (0, -0.22, AX), 0.30, STEEL, 12)
for i, (x, z) in enumerate(((0.2, 0), (-0.2, 0), (0, 0.2), (0, -0.2))):
    box(c, rod_par, "FlangeBolt%d" % i, (x - 0.03, -0.24, AX + z - 0.03), (x + 0.03, -0.19, AX + z + 0.03), BRONZE)
rod(c, rod_par, "RodMesh", -0.22, 0.5)
cradle(c, root, "Cradle", -0.10, 0.5)
saddle(c, root, "Saddle", 0.30, 0.44)
empty(c, root, "FACE_Plane", (0, -0.5, 0), 0.4, "PLAIN_AXES"); empty(c, root, "SHAFT_Out", (0, 0.5, AX))
box(c, root, "COL_ShaftTakeoff", (-0.5, -0.5, 0.0), (0.5, 0.5, TOP), COL)
box(c, root, "COL_ShaftTakeoff_Block", (-0.5, -0.5, TOP), (0.5, -0.32, 0.90), COL)
stats(c); export(c, "PH_ShaftTakeoff_s0_v01.fbx")

# ---------------------------------------------------------------- spread the pieces out in the .blend for the reader (FBX already written at 0,0)
for i, n in enumerate(("GroundShaft", "BevelBox_L", "BevelBox_T", "BeltTunnel", "ShaftTakeoff")):
    bpy.data.objects[n].location.x = i * 2.0
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OD, "PH_GroundShaft_kit_s0_v01.blend"))
print("DONE", OD)
