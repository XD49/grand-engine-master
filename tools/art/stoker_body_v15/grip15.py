# MOB-LOOK-1b (Lead 12-15) grip: the stick sat 13 mm inside the centred v15d palm (its grip point was set on the old off-centre palm) and the
# fingers hung open beside it. Step 1: slide the stick (hand-space x only) out to the palm face, 0.6 mm clear. Step 2: per pose that holds the
# stick, curl each left finger and the thumb about its own hinge (local y) until it touches the stick, with no push-in into the stick,
# the palm or another finger (lib15 BVH penetration test, contact < 0.2 mm counts as touching). Only rotation keys change.
# usage: blender -b stoker_G_v15e_rig.blend --python grip15.py -- <out.blend> <out.json>
import bpy, bmesh, sys, json, math
from mathutils import Vector, Quaternion
from mathutils.bvhtree import BVHTree
exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_body_v15/lib15.py", encoding="utf-8").read())
A = sys.argv[sys.argv.index("--") + 1:]; OUTB, OUTJ = A[0], A[1]; XZ = [float(v) for v in A[2].split(",")] if len(A) > 2 else None; ONLY1 = len(A) > 3
O = bpy.data.objects; sc = bpy.context.scene; VL = bpy.context.view_layer
FR = [1, 21, 41, 61, 81, 101]
if ONLY1: FR = [1]
ST, HA = O["stick"], O["hand_L"]
def stick_bvh():                                   # the stick has only 12 verts: sample it densely so a finger edge across it is caught
    b = bmesh.new(); b.from_mesh(ST.data); b.transform(ST.matrix_world)
    bmesh.ops.subdivide_edges(b, edges=[e for e in b.edges if e.calc_length() > 0.05], cuts=120, use_grid_fill=True)
    bmesh.ops.triangulate(b, faces=b.faces[:]); b.normal_update()
    t = BVHTree.FromBMesh(b); hc = HA.matrix_world.translation
    pts = [p for p in [v.co.copy() for v in b.verts] + [f.calc_center_median() for f in b.faces] if (p - hc).length < 0.14]; b.free(); return t, pts   # only the part near the hand can touch it
def fcs(o):
    ad = o.animation_data
    for L in ad.action.layers:
        for s in L.strips:
            cb = s.channelbag(ad.action_slot)
            if cb: return [f for f in cb.fcurves if f.data_path == "rotation_quaternion"]
def setkey(o, fr, q):
    for f in fcs(o):
        for k in f.keyframe_points:
            if int(round(k.co[0])) == fr: k.co[1] = q[f.array_index]; k.handle_left[1] = k.handle_right[1] = q[f.array_index]
        f.update()
REP = {"poses": {}}
# ---- 1. stick out to the palm face (frame 1 = stand; the stick keeps its own rotation keys)
sc.frame_set(1); VL.update()
x0, z0 = ST.location.x, ST.location.z; best = None
# grip point (hand space, m): the stick rests ON the palm top between the two fingers (palm side +x... -x) and the thumb, like a claw.
# XZ = target x and the lowest z; z is raised in 0.2 mm steps until the stick is 0.6 mm clear of the palm.
gx, gz = XZ if XZ else (x0, z0)
for i in range(0, 600):
    ST.location.x, ST.location.z = gx, gz + i * 0.0002; VL.update()
    ts, ps = stick_bvh(); th, ph = bvh_world(HA)
    if penetration(ts, ps, th, ph) == 0.0 and gap(ts, ps, th, ph) >= 0.0006: best = (ST.location.x, ST.location.z); break
assert best is not None
ad = ST.animation_data                                  # the stick's location is keyed (one key): move the key, or frame_set puts it back
for L in ad.action.layers:
    for st_ in L.strips:
        for f in st_.channelbag(ad.action_slot).fcurves:
            if f.data_path == "location" and f.array_index in (0, 2):
                v = best[0] if f.array_index == 0 else best[1]
                for k in f.keyframe_points: k.co[1] = v; k.handle_left[1] = k.handle_right[1] = v
                f.update()
ST.location.x, ST.location.z = best; REP["stick_old_xz_mm"] = [round(x0 * 1000, 1), round(z0 * 1000, 1)]; REP["stick_new_xz_mm"] = [round(best[0] * 1000, 1), round(best[1] * 1000, 1)]; print("STICK", REP["stick_old_xz_mm"], "->", REP["stick_new_xz_mm"])
# ---- 1b. the feed pose (61) turns the stick in the hand to push it into the firebox: give it its own grip point there (location keys at
# every pose: the 5 holding poses keep the point above, 61 gets the nearest point where the stick clears the palm and the door ring)
def lockeys(vals):
    for L in ad.action.layers:
        for st_ in L.strips:
            cb = st_.channelbag(ad.action_slot)
            for i in (0, 2):
                f = next((f for f in cb.fcurves if f.data_path == "location" and f.array_index == i), None)
                f.keyframe_points.clear()
                for fr_, v in vals.items(): k = f.keyframe_points.insert(fr_, v[0 if i == 0 else 1]); k.interpolation = "LINEAR"
                f.update()
sc.frame_set(61); VL.update()
GD = bvh_world(O["grille_door"])
def clear61(x, z):
    ST.location.x, ST.location.z = x, z; VL.update(); t, p = stick_bvh(); th = bvh_world(HA)
    return penetration(t, p, *th) == 0.0 and gap(t, p, *th) >= 0.0006 and penetration(t, p, *GD) == 0.0
c61 = sorted(((x0 + dx * 0.002 - best[0]) ** 2 + (z0 + dz * 0.002 - best[1]) ** 2, x0 + dx * 0.002, z0 + dz * 0.002) for dx in range(-30, 31) for dz in range(-30, 31))
p61 = next(((x, z) for _, x, z in c61 if clear61(x, z)), None)
print("FEED grip", p61 and [round(v * 1000, 1) for v in p61])
V = {f_: best for f_ in (1, 21, 41, 81, 101)}; V[61] = p61 or best; lockeys(V); REP["stick_feed_xz_mm"] = p61 and [round(v * 1000, 1) for v in p61]
# ---- 2. curl
CH = [("finger_a1_L", "finger_a2_L"), ("finger_b1_L", "finger_b2_L"), ("thumb1_L", "thumb2_L")]
Y = Vector((0, 1, 0))
def chain(a, b, obst, lim=110):
    """curl both joints of one finger together (each toward the palm side) from the current pose until the first contact of either segment
    with an obstacle (the last angle with no penetration), then curl the tip segment alone until it touches too. A part already inside
    something at the start is opened first."""
    qa, qb = a.rotation_quaternion.copy(), b.rotation_quaternion.copy()
    def put(t1, t2):
        a.rotation_quaternion = qa @ Quaternion(Y, math.radians(t1)); b.rotation_quaternion = qb @ Quaternion(Y, math.radians(t2)); VL.update()
    def sign(o):
        tip = max((v.co for v in o.data.vertices), key=lambda c: c.length); Hi = HA.matrix_world.inverted(); r = []
        for d in (5, -5):
            put(d if o == a else 0, d if o == b else 0); r.append((Hi @ (o.matrix_world @ tip)).x)
        return 1 if r[0] < r[1] else -1
    sa, sb = sign(a), sign(b)
    def pen(t1, t2):
        put(t1, t2); return max(penetration(*bvh_world(o), *ob) for o in (a, b) for ob in obst)
    def sweep(f, lim, step=1.0):                       # first contact along f(t), t in [0, lim]: returns the last free t (refined to 0.1)
        if pen(*f(0)) > 0: return None
        last, t = 0.0, 0.0
        while t < lim:
            t += step
            if pen(*f(t)) > 0: break
            last = t
        else: return lim
        lo, hi = last, t
        while hi - lo > 0.1:
            m = (lo + hi) / 2
            if pen(*f(m)) > 0: hi = m
            else: lo = m
        return lo
    note = ""
    if pen(0, 0) > 0:                                   # open both until free
        for t in [x * 0.5 for x in range(1, 300)]:      # smallest turn either way that frees it (both joints together)
            if pen(-sa * t, -sb * t) == 0: o1, o2 = -sa * t, -sb * t; note = "opened %.1f" % t; break
            if pen(sa * t, sb * t) == 0: o1, o2 = sa * t, sb * t; note = "closed %.1f" % t; break
        else: o1 = o2 = 0.0; note = "STILL IN"
    else: o1 = o2 = 0.0
    t = sweep(lambda u: (o1 + sa * u, o2 + sb * u), lim); t = t or 0.0
    t1, t2 = o1 + sa * t, o2 + sb * t
    u = sweep(lambda v: (t1, t2 + sb * v), max(0.0, lim - abs(t2)) + 20) or 0.0
    t2 += sb * u; put(t1, t2)
    R = {}
    for o, th in ((a, t1), (b, t2)):
        T = bvh_world(o); R[o.name] = {"deg": round(th, 1), "gap_mm": round(gap(*T, *obst[0]) * 1000, 2), "pen_mm": round(max(penetration(*T, *ob) for ob in obst) * 1000, 2), "note": note}
    return R
def wrap(a, b, obst, stk_axis):
    """grid over both hinge angles (local y): keep the pairs with no penetration into any obstacle and the tip segment touching the stick
    (gap <= 1 mm); of those pick the one whose fingertip goes furthest round the stick, away from the finger root (most closed grip)."""
    qa, qb = a.rotation_quaternion.copy(), b.rotation_quaternion.copy()
    c0, ax = stk_axis
    def perp(p): v = p - c0; return v - ax * v.dot(ax)
    a.rotation_quaternion = qa; VL.update(); root = perp(a.matrix_world.translation).normalized()
    tip = max((v.co for v in b.data.vertices), key=lambda c: c.length)
    def put(t1, t2):
        a.rotation_quaternion = qa @ Quaternion(Y, math.radians(t1)); b.rotation_quaternion = qb @ Quaternion(Y, math.radians(t2)); VL.update()
    def ev(t1, t2):
        put(t1, t2); Ta, Tb = bvh_world(a), bvh_world(b)
        if any(penetration(*T, *ob) > 0 for T in (Ta, Tb) for ob in obst): return None
        g = gap(*Tb, *obst[0])
        if g > 0.001: return None
        return -perp(b.matrix_world @ tip).dot(root), g
    def grid(r1, r2):
        best = None
        for t1 in r1:
            for t2 in r2:
                r = ev(t1, t2)
                if r and (best is None or r[0] > best[0]): best = (r[0], r[1], t1, t2)
        return best
    best = grid(range(-60, 61, 4), range(-60, 151, 4))
    if best is None: put(0, 0); return {a.name: {"deg": 0, "note": "NO GRIP"}, b.name: {"deg": 0, "note": "NO GRIP"}}
    _, _, t1, t2 = best
    best = grid([t1 + d * 0.5 for d in range(-6, 7)], [t2 + d * 0.5 for d in range(-6, 7)]) or best
    sc_, g, t1, t2 = best; put(t1, t2); R = {}
    for o, th in ((a, t1), (b, t2)):
        T = bvh_world(o); R[o.name] = {"deg": round(th, 1), "gap_mm": round(gap(*T, *obst[0]) * 1000, 2), "pen_mm": round(max(penetration(*T, *ob) for ob in obst) * 1000, 2)}
    R[b.name]["wrap_mm"] = round(sc_ * 1000, 1); return R
def stick_axis():
    M = ST.matrix_world; P = [M @ v.co for v in ST.data.vertices]
    ax = (M.to_3x3() @ Vector((0, 1, 0))).normalized(); c = sum(P, Vector()) / len(P); return c, ax
for fr in FR:
    sc.frame_set(fr); VL.update(); stk = stick_bvh(); hb = bvh_world(HA); done = []; R = {}
    for s1, s2 in CH:
        a, b = O[s1], O[s2]
        R.update(wrap(a, b, [stk, hb] + done, stick_axis()))
        setkey(a, fr, a.rotation_quaternion); setkey(b, fr, b.rotation_quaternion)
        done += [bvh_world(a), bvh_world(b)]
    REP["poses"][fr] = R; print("FRAME", fr, R)
json.dump(REP, open(OUTJ, "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, copy=True); print("SAVED", OUTB)
