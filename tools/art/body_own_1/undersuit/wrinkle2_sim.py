# SUIT-WRINKLE-2 step 1: real folds as SHAPE by a Blender cloth run (method chosen over a cloth-brush sculpt: the folds come from
# the pose itself, so they have direction, forks, pinched ends and differ left/right without hand placing; it is repeatable).
# - high = PL_UnderSuit SIMPLE-subdivided (level 3 used: level 2's 1-1.5 cm edges were too coarse for folds), zip tube + plug left out,
#   given slack by WR2_GROW (final .06);
# - the armature goes from rest (frame 1) into the bake stance over 80 frames and holds: idle rifle stance, legs 35% toward the
#   crouch-aim so the knee pits bunch; inner elbows, knee pits, the waist and the ankles compress and the cloth buckles;
# - it collides with the suit itself shrunk 5 mm; SELF COLLISION OFF in the final run (WR2_SELF=0): on, it made spikes and ran 60% longer;
# - pinned: collar + cuff ribs, pads (1.0), the seam lines (.5), a waist band (.35), pin edges softened; everything else soft-pinned
#   (WR2_SOFT final .3) to the posed low suit so the cloth follows the body but buckles where compressed; gravity .3, bend WR2_BEND 6.
# Then the result goes back to rest per vertex in its own local frame (Surface Deform would not bind headless), offsets smoothed
# (WR2_SMOOTH; final run re-smoothed to 24 passes by wrinkle2_resmooth.py to kill cloth shards) and raw offsets saved.
# Run: blender -b <mask3f blend> -P wrinkle2_sim.py -- <out folder> <subdiv level> [frames]
import bpy, bmesh, sys, os, math, json
import numpy as np
from mathutils import Vector as V, Matrix
from mathutils.kdtree import KDTree
a = sys.argv[sys.argv.index("--") + 1:]; OUT = a[0]; LEV = int(a[1]); SOFT = float(os.environ.get("WR2_SOFT", ".5")); NF = int(a[2]) if len(a) > 2 else 110; KEYF = NF - 30      # slow move into the stance (fast moves tunnel), then 30 frames to settle
os.makedirs(OUT, exist_ok=True)
HERE = os.path.dirname(os.path.abspath(__file__)); CH = os.path.abspath(HERE + "/../../../..") + "/ArtSource/Characters/BaseMesh/v03/mixamo/Rifle_Pack_49"
US6 = "D:/Game Dev/art-out/body-own-1/us6"
sc = bpy.context.scene; ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE"); su = bpy.data.objects["PL_UnderSuit"]
def clip(f):
    old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f"{CH}/{f}.fbx"); new = [o for o in bpy.data.objects if o not in old]
    act = next(o for o in new if o.type == "ARMATURE").animation_data.action
    for o in new: bpy.data.objects.remove(o)
    for ly in getattr(act, "layers", []):
        for st in ly.strips:
            for cb in st.channelbags:
                for fc in [fc for fc in cb.fcurves if fc.data_path.endswith(".scale")]: cb.fcurves.remove(fc)
    return act
def grab(act, t):
    ARM.animation_data_create(); ARM.animation_data.action = act; ARM.animation_data.action_slot = act.slots[0]
    r0, r1 = act.frame_range; sc.frame_set(int(r0 + (r1 - r0) * t)); bpy.context.view_layer.update()
    return {pb.name: pb.matrix_basis.copy() for pb in ARM.pose.bones}
idle = grab(clip("idle"), .1); cr = grab(clip("idle crouching aiming"), .3)
ARM.animation_data.action = None
LEG = ("UpLeg", "Leg", "Foot", "ToeBase")
tgt = {}
for n, m in idle.items():
    if any(n.endswith(s) for s in LEG):
        l0, r0, _ = m.decompose(); l1, r1, _ = cr[n].decompose(); r = r0.slerp(r1, .35); tgt[n] = Matrix.LocRotScale(l0, r, None)
    else: tgt[n] = m
for pb in ARM.pose.bones: pb.rotation_mode = "QUATERNION"
def key(f, mats):
    for pb in ARM.pose.bones:
        pb.matrix_basis = mats[pb.name] if mats else Matrix()
        pb.keyframe_insert("location", frame=f); pb.keyframe_insert("rotation_quaternion", frame=f)
key(1, None); key(KEYF, tgt)
sc.frame_start, sc.frame_end = 1, NF; sc.frame_set(1)
# ---- pin weights from the painter's part per triangle (us6 npz, rest pose) matched to the suit's vertices
A = np.load(US6 + "/PL_UnderSuit.npz"); P = json.load(open(US6 + "/info.json"))["parts"]
mw = su.matrix_world; me = su.data; kd = KDTree(len(me.vertices))
for i, v in enumerate(me.vertices): kd.insert(mw @ v.co, i)
kd.balance(); pin = np.zeros(len(me.vertices))
HARD = {P.index(k) for k in ("rib", "pad", "zipper", "plug")}; DROP = {P.index(k) for k in ("zipper", "plug")}; drop = np.zeros(len(me.vertices), bool)
for t in range(len(A["part"])):
    if A["part"][t] in HARD:
        for c in A["pos"][t]:
            _, j, d = kd.find(V(c.tolist()))
            if d < 1e-4:
                pin[j] = 1.
                if A["part"][t] in DROP: drop[j] = True
for e in me.edges:
    if e.use_edge_sharp:
        for j in e.vertices: pin[j] = max(pin[j], .5)
Z = np.array([(mw @ v.co).z for v in me.vertices]); pin = np.maximum(pin, .35 * np.clip(1 - np.abs(Z - 1.04) / .025, 0, 1)); hard = pin > .999
E2 = np.array([e.vertices[:] for e in me.edges])
for _ in range(3):                      # soften pin edges (a hard pin next to free cloth crumpled into a line: 4th try)
    s = np.zeros_like(pin); c = np.zeros_like(pin); np.add.at(s, E2[:, 0], pin[E2[:, 1]]); np.add.at(s, E2[:, 1], pin[E2[:, 0]]); np.add.at(c, E2[:, 0], 1); np.add.at(c, E2[:, 1], 1)
    pin = np.where(hard, 1., .5 * pin + .5 * s / np.maximum(c, 1))
pin = np.maximum(pin, SOFT)   # soft pin everywhere: follows the body, still buckles where compressed
# ---- high copy: SIMPLE subdivision (shape kept, weights interpolated), armature, cloth
hi = su.copy(); hi.data = su.data.copy(); hi.name = "SuitHi"; sc.collection.objects.link(hi); hi.modifiers.clear()
bmz = bmesh.new(); bmz.from_mesh(hi.data); bmz.verts.ensure_lookup_table()      # the zip tube + plug are not cloth: out of the high (they shattered the belly)
bmesh.ops.delete(bmz, geom=[bmz.verts[j] for j in np.nonzero(drop)[0]], context="VERTS"); keep = np.nonzero(~drop)[0]; bmz.to_mesh(hi.data); bmz.free(); pin = pin[keep]
g = hi.vertex_groups.new(name="pin")
for j, w in enumerate(pin):
    if w > 0: g.add([j], float(w), "REPLACE")
for o in sc.objects: o.select_set(False)
bpy.context.view_layer.objects.active = hi; hi.select_set(True)
if LEV:
    sd = hi.modifiers.new("sd", "SUBSURF"); sd.subdivision_type = "SIMPLE"; sd.levels = LEV
    with bpy.context.temp_override(object=hi, active_object=hi): bpy.ops.object.modifier_apply(modifier="sd")
am = hi.modifiers.new("arm", "ARMATURE"); am.object = ARM
cl = hi.modifiers.new("cloth", "CLOTH"); cs = cl.settings
cs.quality = 10; cs.mass = .25; cs.air_damping = 2.
cs.tension_stiffness = cs.compression_stiffness = 25.; cs.shear_stiffness = 12.; cs.bending_stiffness = float(os.environ.get("WR2_BEND", "5"))   # canvas weight: broad folds (1.2 crumpled the belly into shards)
cs.shrink_min = -float(os.environ.get("WR2_GROW", ".07")); cs.vertex_group_mass = "pin"; cs.pin_stiffness = float(os.environ.get("WR2_PS", "6")); cl.settings.effector_weights.gravity = .3   # snug suit: weak pin + full gravity sagged 4-20 cm (2nd try)
cc = cl.collision_settings; cc.collision_quality = 5; cc.distance_min = .002; cc.use_self_collision = os.environ.get("WR2_SELF", "1") == "1"; cc.self_distance_min = .0015; cc.self_friction = 8.
cl.point_cache.frame_start, cl.point_cache.frame_end = 1, NF
# ---- collider: the suit itself, posed, 5 mm in
co = su.copy(); co.data = su.data; co.name = "SuitCollider"; sc.collection.objects.link(co)
dp = co.modifiers.new("in", "DISPLACE"); dp.direction = "NORMAL"; dp.mid_level = 0.; dp.strength = -.005
col = co.modifiers.new("col", "COLLISION"); co.collision.thickness_outer = .002; co.collision.cloth_friction = 12.
co.hide_render = True
import time; t0 = time.time()
for f in range(1, NF + 1):
    sc.frame_set(f)
    if f % 10 == 0: print("FRAME", f, round(time.time() - t0, 1), flush=True)
# ---- posed result as a plain mesh; rest-space copy through Surface Deform bound to the posed low suit
dg = bpy.context.evaluated_depsgraph_get()
hp = bpy.data.meshes.new_from_object(hi.evaluated_get(dg)); HP = bpy.data.objects.new("SuitHi_posed", hp); sc.collection.objects.link(HP); HP.matrix_world = hi.matrix_world.copy()
# carry the cloth result back to rest: the same high WITHOUT cloth (armature only) has the same vertex ids posed and at rest; each
# vertex's offset from its armature-only posed spot is stored in that spot's own frame (normal, tangent) and re-applied at rest.
# (Surface Deform would not bind headless.)
def frames(mesh, mw):
    mesh.calc_loop_triangles(); P = np.array([mw @ v.co for v in mesh.vertices]); Nn = np.array([(mw.to_3x3() @ v.normal).normalized() for v in mesh.vertices])
    e0 = np.array([e.vertices[:] for e in mesh.edges]); nb = np.full(len(P), -1); nb[e0[:, 0]] = e0[:, 1]; nb[e0[:, 1]] = e0[:, 0]
    T = P[nb] - P; T -= Nn * np.sum(T * Nn, 1, keepdims=True); T /= np.linalg.norm(T, axis=1, keepdims=True) + 1e-12; Bt = np.cross(Nn, T)
    return P, np.stack([T, Bt, Nn], 1)
hi.modifiers["cloth"].show_viewport = False; bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
m0 = bpy.data.meshes.new_from_object(hi.evaluated_get(dg)); P0, F0 = frames(m0, hi.matrix_world)
ARM.data.pose_position = "REST"; bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
m1 = bpy.data.meshes.new_from_object(hi.evaluated_get(dg)); P1, F1 = frames(m1, hi.matrix_world)
ARM.data.pose_position = "POSE"; hi.modifiers["cloth"].show_viewport = True
C = np.array([HP.matrix_world @ v.co for v in hp.vertices]); loc = np.einsum("nij,nj->ni", F0, C - P0)
EH = np.array([e.vertices[:] for e in hp.edges]); np.savez(OUT + "/raw_offsets.npz", loc=loc, P0=P0, F0=F0, P1=P1, F1=F1, EH=EH); SM = int(os.environ.get("WR2_SMOOTH", "3"))
for _ in range(SM):                      # light smoothing of the offset field: removes paper-crumple shards, keeps the broad folds
    s = np.zeros_like(loc); c = np.zeros(len(loc)); np.add.at(s, EH[:, 0], loc[EH[:, 1]]); np.add.at(s, EH[:, 1], loc[EH[:, 0]]); np.add.at(c, EH[:, 0], 1); np.add.at(c, EH[:, 1], 1)
    loc = .5 * loc + .5 * s / np.maximum(c, 1)[:, None]
R = P1 + np.einsum("nij,ni->nj", F1, loc); Cs = P0 + np.einsum("nij,ni->nj", F0, loc)
for v, r in zip(hp.vertices, Cs): v.co = HP.matrix_world.inverted() @ V(r.tolist())
hp.update()
hr = hp.copy(); iw = hi.matrix_world.inverted()
for v, r in zip(hr.vertices, R): v.co = iw @ V(r.tolist())
hr.update(); HR = bpy.data.objects.new("SuitHi_rest", hr); sc.collection.objects.link(HR); HR.matrix_world = hi.matrix_world.copy()
# rest-space check: how far the high sits from the low (out = slack / folds, in = pressed)
bm = bmesh.new(); bm.from_mesh(su.data); bm.transform(su.matrix_world)
from mathutils.bvhtree import BVHTree
bvh = BVHTree.FromBMesh(bm); d = []
for v in hr.vertices:
    p = HR.matrix_world @ v.co; q, n, _, _ = bvh.find_nearest(p); d.append((p - q).dot(n))
d = np.array(d); print("REST OFFSET mm  p1 %.1f  p50 %.1f  p99 %.1f  max %.1f" % tuple(np.percentile(d, [1, 50, 99, 100]) * 1000))
for o in (hi, co): o.hide_render = True; o.hide_viewport = True
sc.frame_set(NF)
bpy.ops.wm.save_as_mainfile(filepath=OUT + f"/Suit_wr2_sim_L{LEV}.blend", copy=True)
print("SIM DONE", round(time.time() - t0, 1))
