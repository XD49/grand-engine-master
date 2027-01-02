# BAREHANDS-1 check: in the game poses, (1) forearm skin that pokes OUT through the sleeve (a ray straight out from the forearm axis meets no sleeve; normals are not trusted: the mirrored sleeve's are flipped), (2) the sleeve edge lifting off the skin
# (a gap you could see into), per hand. Poses: rest, idle, idle aiming, crouch aiming, run a/b, wrist bent up/down 40 deg.
# Run: blender -b Suit_bh1.blend -P check_barehands1.py
import bpy, bmesh, math
from mathutils import Vector as V, Matrix
from mathutils.bvhtree import BVHTree
ROOT = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/BaseMesh/v03/mixamo/Rifle_Pack_49/"
sc = bpy.context.scene; ARM = bpy.data.objects["Armature"]; dg = bpy.context.evaluated_depsgraph_get()
def clip(f):
    old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=ROOT + f + ".fbx"); new = [o for o in bpy.data.objects if o not in old]
    act = next(o for o in new if o.type == "ARMATURE").animation_data.action
    for o in new: bpy.data.objects.remove(o)
    for ly in getattr(act, "layers", []):
        for st in ly.strips:
            for cb in st.channelbags:
                for fc in [fc for fc in cb.fcurves if fc.data_path.endswith(".scale")]: cb.fcurves.remove(fc)
    return act
C = {k: clip(k) for k in ("idle", "idle aiming", "idle crouching aiming", "run forward")}
def pose(k, t):
    a = C[k]; ARM.animation_data_create(); ARM.animation_data.action = a; ARM.animation_data.action_slot = a.slots[0]
    r0, r1 = a.frame_range; sc.frame_set(int(r0 + (r1 - r0) * t)); bpy.context.view_layer.update()
def rest():
    if ARM.animation_data: ARM.animation_data.action = None
    for pb in ARM.pose.bones: pb.matrix_basis = Matrix()
    bpy.context.view_layer.update()
def bend(deg):
    rest()
    for s in ("Left", "Right"):
        pb = ARM.pose.bones[f"mixamorig:{s}Hand"]; pb.rotation_mode = "XYZ"; pb.rotation_euler = (math.radians(deg), 0, 0)
    bpy.context.view_layer.update()
def ev(n):
    o = bpy.data.objects[n].evaluated_get(dg); m = o.to_mesh(); b = bmesh.new(); b.from_mesh(m); b.transform(o.matrix_world); o.to_mesh_clear(); return b
HO = bpy.data.objects["PL_BareHands"]; SIDE = {}
for v in HO.data.vertices:
    w = {HO.vertex_groups[g.group].name: g.weight for g in v.groups}; SIDE[v.index] = "Left" if sum(x for k, x in w.items() if "Left" in k) >= sum(x for k, x in w.items() if "Right" in k) else "Right"
def check(tag):
    dgu = bpy.context.evaluated_depsgraph_get(); dgu.update()
    su = ev("PL_UnderSuit"); T = BVHTree.FromBMesh(su); hb = ev("PL_BareHands"); hb.verts.ensure_lookup_table()
    out = []
    for s in ("Left", "Right"):
        pb = ARM.pose.bones[f"mixamorig:{s}Hand"]; W = ARM.matrix_world @ pb.head; F = (W - ARM.matrix_world @ ARM.pose.bones[f"mixamorig:{s}ForeArm"].head).normalized()
        poke = 0; deep = 0.0; n = 0
        sl = [v for v in hb.verts if (v.co - W).dot(F) <= -.040 and SIDE[v.index] == s]              # forearm skin 40+ mm above the wrist: must be inside the sleeve
        cen = sum((v.co for v in sl), V()) / max(1, len(sl))                                               # centre of the forearm's own section (the bone runs off-centre)
        for v in sl:
            d = (v.co - W).dot(F)
            n += 1; ax = cen + F * (d - (cen - W).dot(F)); r = (v.co - ax); r = r.normalized() if r.length > 1e-6 else V((0, 0, 1))     # ray straight out from the section centre
            if T.ray_cast(v.co + r * 1e-4, r, .10)[0] is None:                                              # no sleeve outside this skin point = it shows
                poke += 1; p, nn, i, dist = T.find_nearest(v.co); deep = max(deep, dist)
        # sleeve edge gap: suit verts at the sleeve end (last 8 mm) -> distance to the skin
        HT = BVHTree.FromBMesh(hb); g = [HT.find_nearest(v.co)[3] for v in su.verts if -.040 < (v.co - W).dot(F) < -.025 and (v.co - W).cross(F).length < .045]
        out.append(f"{s[0]} poke {poke}/{n} deepest {deep*1000:.1f} mm, sleeve-end gap max {max(g)*1000 if g else -1:.1f} mm")
    print("HANDCHK", tag, " | ".join(out))
rest(); check("rest")
GL = bpy.data.objects["PL_Gloves_01"]; gb = ev("PL_Gloves_01"); GT = BVHTree.FromBMesh(gb); hb = ev("PL_BareHands"); hb.verts.ensure_lookup_table()
for s in ("Left", "Right"):
    d = sorted(GT.find_nearest(v.co)[3] for v in hb.verts if SIDE[v.index] == s); print("GLOVEGAP", s, "hand->glove mm p50/p90", round(d[len(d) // 2] * 1000, 1), round(d[int(len(d) * .9)] * 1000, 1))
for k, t in (("idle", .1), ("idle aiming", .3), ("idle crouching aiming", .3), ("run forward", .25), ("run forward", .75)): pose(k, t); check(f"{k} {t}")
bend(40); check("wrist +40"); bend(-40); check("wrist -40")
