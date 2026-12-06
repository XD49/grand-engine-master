# Siphon rigid rig v02: cut elbows and knees (rigid parts, no skinning), key walk / kneel / carry on one timeline.
# blender -b <rigid_v01 blend> --python this -- <out blend> <frame prefix>
import bpy, bmesh, sys, math
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]; blend, out = a[0], a[1]
O = {o.name.replace("Siphon_", ""): o for o in bpy.data.objects if o.type == 'MESH'}
sc = bpy.context.scene
sc.frame_set(1)
for o in O.values():
    o.animation_data_clear(); o.rotation_euler = (0, 0, 0)
B = O["Body_Sack"]; B.location.z -= 0.012
bpy.context.view_layer.update()
bz = B.location.z

def wbbox(o):
    bb = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return Vector([min(v[i] for v in bb) for i in range(3)]), Vector([max(v[i] for v in bb) for i in range(3)])

def cut(o, co_w, no_w, name):
    """Split o by a world plane. o keeps the side against the normal; the new object gets the normal side, origin at co_w, child of o."""
    n = o.copy(); n.data = o.data.copy(); n.name = "Siphon_" + name
    for c in o.users_collection: c.objects.link(n)
    for ob, inner, outer in ((o, False, True), (n, True, False)):
        mi = ob.matrix_world.inverted()
        bm = bmesh.new(); bm.from_mesh(ob.data)
        r = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=mi @ co_w,
                                   plane_no=(mi.to_3x3() @ no_w).normalized(), clear_inner=inner, clear_outer=outer)
        ed = [e for e in r["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
        if ed: bmesh.ops.holes_fill(bm, edges=ed)
        bm.to_mesh(ob.data); bm.free()
    bpy.ops.object.select_all(action='DESELECT'); n.select_set(True); bpy.context.view_layer.objects.active = n
    sc.cursor.location = co_w; bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    mw = n.matrix_world.copy(); n.parent = o; n.matrix_parent_inverse = o.matrix_world.inverted(); n.matrix_world = mw
    n.rotation_mode = 'XYZ'
    return n

def reparent(c, p):
    mw = c.matrix_world.copy(); c.parent = p; c.matrix_parent_inverse = p.matrix_world.inverted(); c.matrix_world = mw

L = {}
for s in ("L", "R"):
    arm, claw, leg = O["Arm_" + s], O["Claw_" + s], O["Leg_" + s]
    sh = arm.matrix_world.translation.copy(); wr = claw.matrix_world.translation.copy()
    d = (wr - sh); el = sh + d * 0.5
    O["Forearm_" + s] = cut(arm, el, d.normalized(), "Forearm_" + s)
    reparent(claw, O["Forearm_" + s])
    mn, mx = wbbox(leg); hip = leg.matrix_world.translation.copy()
    knee = Vector((hip.x, hip.y, (hip.z + mn.z) / 2))
    O["Shin_" + s] = cut(leg, knee, Vector((0, 0, -1)), "Shin_" + s)
    L[s] = (hip.z - knee.z, knee.z - mn.z)
    print("PART", s, "upper arm", len(arm.data.polygons), "forearm", len(O["Forearm_" + s].data.polygons),
          "thigh", len(leg.data.polygons), "shin", len(O["Shin_" + s].data.polygons), "thigh/shin len", L[s])
bpy.context.view_layer.update()
print("TRIS", sum(len(p.vertices) - 2 for o in bpy.data.objects if o.type == 'MESH' for p in o.data.polygons))

R = math.radians
ANIM = [O[k] for k in ("Body_Sack", "Arm_L", "Arm_R", "Forearm_L", "Forearm_R", "Claw_L", "Claw_R", "Leg_L", "Leg_R", "Shin_L", "Shin_R", "Lantern")]
def pose(fr, p, dz=0.0, pitch=0.0, roll=0.0):
    """p: name -> y rotation in degrees. +y swings a hanging part backward."""
    for o in ANIM: o.rotation_euler = (0, 0, 0)
    for k, v in p.items(): O[k].rotation_euler.y = R(v)
    B.rotation_euler = (R(roll), R(pitch), 0); B.location.z = bz + dz
    for o in ANIM: o.keyframe_insert("rotation_euler", frame=fr)
    B.keyframe_insert("location", frame=fr)

def walk(f0, N, carry=False):
    for i in range(N + 1):
        t = i / N * 2 * math.pi; s = math.sin(t); sq = math.tanh(2.2 * s) / math.tanh(2.2)
        la, ra = (24 if not carry else 16) * sq, -(24 if not carry else 16) * sq   # thighs
        # the knee only bends on the leg that swings forward (lift), stays locked on the planted leg
        kl = 38 * max(0.0, math.cos(t)) * (1 if sq < 0.95 else 0.3); kr = 38 * max(0.0, -math.cos(t)) * (1 if sq > -0.95 else 0.3)
        p = {"Leg_R": la, "Leg_L": ra, "Shin_R": kr, "Shin_L": kl,
             "Lantern": 9 * math.sin(2 * t - 1.0)}
        if carry:   # arms locked forward and up, holding the load; the body leans back against it
            p.update({"Arm_L": -28, "Arm_R": -28, "Forearm_L": -58 + 3 * math.cos(2 * t), "Forearm_R": -58 + 3 * math.cos(2 * t), "Claw_L": -30, "Claw_R": -30})
            pose(f0 + i, p, dz=0.008 * abs(math.cos(t)) - 0.01, pitch=-5 + 1.5 * math.cos(2 * t), roll=3 * s)
        else:
            p.update({"Arm_R": -16 * sq, "Arm_L": 16 * sq, "Forearm_R": -14 - 10 * sq, "Forearm_L": -14 + 10 * sq, "Claw_R": 10 * sq, "Claw_L": -10 * sq})
            pose(f0 + i, p, dz=0.012 * abs(math.cos(t)), pitch=2.5 * math.cos(2 * t), roll=2 * s)

walk(1, 24)                                   # 1-25 walk
# 30-70 kneel: stand, drop in two held steps (machine: move, stop, move), bow, hold
l1, l2 = L["L"]
def kneel(k):   # k 0..1
    th, shw = 55 * k, 85 * k                  # thigh forward, shin world angle back
    drop = l1 * (1 - math.cos(R(th))) + l2 * (1 - math.cos(R(shw)))
    return {"Leg_L": -th, "Leg_R": -th, "Shin_L": th + shw, "Shin_R": th + shw}, -drop
for fr, k, bow in ((30, 0, 0), (36, 0.5, 0), (40, 0.5, 0), (46, 1, 0), (50, 1, 0), (56, 1, 1), (70, 1, 1)):
    p, dz = kneel(k)
    p.update({"Arm_L": -50 * k - 12 * bow, "Arm_R": -50 * k - 12 * bow, "Forearm_L": -55 * k + 20 * bow, "Forearm_R": -55 * k + 20 * bow, "Claw_L": -20 * k, "Claw_R": -20 * k, "Lantern": 28 * bow})  # claws fold up in front, never through the floor
    pose(fr, p, dz=dz, pitch=-6 * k + 22 * bow)
walk(76, 24, carry=True)                      # 76-100 carry walk
for o in ANIM:
    if o.animation_data and o.animation_data.action:
        for fc in getattr(o.animation_data.action, "fcurves", []):
            for kp in fc.keyframe_points: kp.interpolation = 'LINEAR'
sc.frame_start, sc.frame_end = 1, 100
bpy.ops.wm.save_as_mainfile(filepath=blend)
sc.render.resolution_x = sc.render.resolution_y = 420
import os
for fr in (range(1, 101, 2) if os.environ.get('SIPHON_ALL') else (1, 7, 13, 19, 36, 46, 60, 76, 82, 88, 94)):
    sc.frame_set(fr); sc.render.filepath = f"{out}_{fr:03d}.png"; bpy.ops.render.render(write_still=True)
