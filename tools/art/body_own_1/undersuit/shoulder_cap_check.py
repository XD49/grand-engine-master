# SUIT SHOULDER-CAP check (director 2 Jan: "bone weight painting on the shoulder ... rise some vertices up"): the leather shoulder caps are
# loose shells (73 verts each) draped on the cloth. In each pose, every cap vertex's signed distance to the posed cloth under it, minus its
# rest distance = how far it lifts off (+) or sinks in (-). Poses from the real rifle clips + both arms raised.
# Run: blender -b <suit blend> -P shoulder_cap_check.py
import bpy, bmesh, math, os
from mathutils import Vector as V, Matrix
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__)); CH = os.path.abspath(HERE + "/../../../..") + "/ArtSource/Characters/BaseMesh/v03/mixamo/Rifle_Pack_49"
ARM = bpy.data.objects["Armature"]; SU = bpy.data.objects["PL_UnderSuit"]; sc = bpy.context.scene; dg = bpy.context.evaluated_depsgraph_get()
def clip(f):
    old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f"{CH}/{f}.fbx"); new = [o for o in bpy.data.objects if o not in old]
    act = next(o for o in new if o.type == "ARMATURE").animation_data.action
    for o in new: bpy.data.objects.remove(o)
    for ly in getattr(act, "layers", []):
        for st in ly.strips:
            for cb in st.channelbags:
                for fc in [fc for fc in cb.fcurves if fc.data_path.endswith(".scale")]: cb.fcurves.remove(fc)
    return act
def pose(act, t):
    ARM.animation_data_create(); ARM.animation_data.action = act; ARM.animation_data.action_slot = act.slots[0]
    r0, r1 = act.frame_range; sc.frame_set(int(r0 + (r1 - r0) * t)); bpy.context.view_layer.update()
def turn(bone, axis, deg):
    pb = ARM.pose.bones[bone]; ax = (ARM.matrix_world.to_3x3().inverted() @ V(axis)).normalized(); h = pb.head.copy()
    pb.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(deg), 4, ax) @ Matrix.Translation(-h) @ pb.matrix; bpy.context.view_layer.update()
def rest():
    if ARM.animation_data: ARM.animation_data.action = None
    for pb in ARM.pose.bones: pb.matrix_basis = Matrix()
    bpy.context.view_layer.update()
me = SU.data; b0 = bmesh.new(); b0.from_mesh(me); b0.verts.ensure_lookup_table(); seen = set(); caps = {}
for v in b0.verts:                                              # the two 73-vert islands at |x| ~ .22, z ~ 1.49
    if v.index in seen: continue
    st = [v]; comp = []; seen.add(v.index)
    while st:
        x = st.pop(); comp.append(x.index)
        for e in x.link_edges:
            y = e.other_vert(x)
            if y.index not in seen: seen.add(y.index); st.append(y)
    if len(comp) == 73: caps["L" if me.vertices[comp[0]].co.x > 0 else "R"] = comp
CAPV = set(caps["L"]) | set(caps["R"])
def measure():
    dg.update(); o = SU.evaluated_get(dg); m = o.to_mesh(); P = [o.matrix_world @ v.co for v in m.vertices]
    polys = [list(p.vertices) for p in m.polygons if not any(i in CAPV for i in p.vertices)]; o.to_mesh_clear()
    t = BVHTree.FromPolygons(P, polys); out = {}
    for s, ids in caps.items():
        d = []
        for i in ids:
            q, n, _, dd = t.find_nearest(P[i]); d.append(dd if (P[i] - q).dot(n) > 0 else -dd)
        out[s] = d
    return out
rest(); R0 = measure()
acts = {"idle": clip("idle"), "aim": clip("idle aiming"), "run": clip("run forward")}
POSES = [("idle", lambda: pose(acts["idle"], .1)), ("aim", lambda: pose(acts["aim"], .3)), ("run a", lambda: pose(acts["run"], .25)),
         ("run b", lambda: pose(acts["run"], .75)), ("arms up", lambda: (rest(), turn("mixamorig:LeftArm", (0, 1, 0), -60), turn("mixamorig:RightArm", (0, 1, 0), 60)))]
for nm, f in POSES:
    f(); D = measure()
    for s in ("L", "R"):
        rel = [d - r for d, r in zip(D[s], R0[s])]
        print("CAP", nm, s, "lift max %.1f mm  sink max %.1f mm  under-cloth verts %d" % (max(rel) * 1000, -min(rel) * 1000, sum(d < 0 for d in D[s])))
    if ARM.animation_data: ARM.animation_data.action = None
    rest()
