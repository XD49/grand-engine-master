# MOB-LOOK-6b: key poses (stand, mid-stride, crouch-pick, feed, sit), lengths, step length, collision proof. Saves the rig file.
# Run: blender -b stage9.blend --python poses9.py -- OUT.blend lim9.json OUT_dir
import bpy, sys, json, math
exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v09/riglib9.py", encoding="utf-8").read())
from mathutils import Vector, Quaternion
A = sys.argv[sys.argv.index("--") + 1:]; OUTB, LIMJ, OUTD = A[0], A[1], A[2]
LIM = json.load(open(LIMJ)); TORSO = OB["torso"]
def P(n): return Vector(OB[n]["pivot_world"])
def yz(v): return (v.y, v.z)
def ang(v): return math.atan2(v[1], v[0])
def rot(v, t): c, s = math.cos(t), math.sin(t); return (v[0] * c - v[1] * s, v[0] * s + v[1] * c)
def sub(a, b): return (a[0] - b[0], a[1] - b[1])
def add(a, b): return (a[0] + b[0], a[1] + b[1])
def nrm(a): return math.hypot(*a)
D = math.degrees; R_ = math.radians
TP = P("torso")
# ------------------------------------------------------------------ lengths (world metres, rest)
L = {}
for sd in "LR":
    L["thigh_" + sd] = (P("shin_" + sd) - P("thigh_" + sd)).length
    L["shin_" + sd] = (P("ankle_" + sd) - P("shin_" + sd)).length
    L["upper_arm_" + sd] = (P("forearm_" + sd) - P("upper_arm_" + sd)).length
    L["forearm_" + sd] = (P("hand_" + sd) - P("forearm_" + sd)).length
def lowest(o):
    M = o.matrix_world; return min((M @ v.co for v in o.data.vertices), key=lambda w: w.z)
reset(); upd()
FT = {sd: lowest(OB["finger_a2_" + sd]) for sd in "LR"}
LEN = {"thigh_m": round(L["thigh_L"], 4), "shin_m": round(L["shin_L"], 4), "foot_height_ankle_pin_m": round(P("ankle_L").z, 4),
       "foot_height_roll_pin_m": round(P("foot_L").z, 4), "hip_width_m": round((P("thigh_L") - P("thigh_R")).length, 4),
       "hip_height_stand_m": round(P("thigh_L").z, 4), "hip_swivel_height_m": round(P("hip_L").z, 4),
       "upper_arm_m": round(L["upper_arm_L"], 4), "forearm_m": round(L["forearm_L"], 4),
       "wrist_to_fingertip_m": round((FT["R"] - P("hand_R")).length, 4), "shoulder_height_m": round(P("upper_arm_L").z, 4),
       "height_m": round(max((o.matrix_world @ Vector(c)).z for o in SOLID for c in o.bound_box), 3), "mass_kg_assumed": 60}
print("LEN", LEN)
def within(n, a): lo, hi = LIM[n]; return lo - 1e-6 <= a <= hi + 1e-6
# ------------------------------------------------------------------ planar IK (all pitch joints share world X; angles add)
def leg_ik(sd, hipP, p, ankT):
    """hipP: thigh pin (y,z) world; p: torso pitch rad; ankT: ankle pin target (y,z). returns (thigh, shin, ankle) deg or None"""
    H0, K0, A0 = yz(P("thigh_" + sd)), yz(P("shin_" + sd)), yz(P("ankle_" + sd))
    t0, s0 = sub(K0, H0), sub(A0, K0); a, b = nrm(t0), nrm(s0); d = sub(ankT, hipP); dl = nrm(d)
    if dl > a + b - 1e-6 or dl < abs(a - b) + 1e-6: return None
    x = (a * a - b * b + dl * dl) / (2 * dl); h = math.sqrt(max(0, a * a - x * x)); u = (d[0] / dl, d[1] / dl); nv = (-u[1], u[0])
    best = None
    for sg in (1, -1):
        K = (hipP[0] + u[0] * x + nv[0] * h * sg, hipP[1] + u[1] * x + nv[1] * h * sg)
        th = ang(sub(K, hipP)) - ang(t0) - p; sh = ang(sub(ankT, K)) - ang(s0) - p - th
        th, sh = (math.atan2(math.sin(th), math.cos(th)), math.atan2(math.sin(sh), math.cos(sh)))
        an = -(p + th + sh)
        c = (D(th), D(sh), D(an))
        if within("thigh_" + sd, c[0]) and within("shin_" + sd, c[1]) and within("ankle_" + sd, c[2]):
            if best is None or K[0] < best[1]: best = (c, K[0])                          # knee forward (-Y)
    return best[0] if best else None
def torso_pts(dy, dz, p):
    """world (y,z) of a rest point after the torso moves (dy,dz) and pitches p about its pivot"""
    def f(pt): r = rot(sub(yz(pt), yz(TP)), p); return (TP.y + dy + r[0], TP.z + dz + r[1])
    return f
POSE = {}
def apply(pose):
    reset()
    dy, dz, p = pose.get("_torso", (0, 0, 0))
    TORSO.location = Vector(TORSO["rest_loc"]) + Vector((0, dy, dz)); TORSO.rotation_quaternion = Quaternion(TORSO["rest_q"]) @ Quaternion((1, 0, 0), p)
    for n, a in pose.items():
        if not n.startswith("_"): setj(OB[n], a)
    upd()
# ------------------------------------------------------------------ collision proof for a whole pose (all pairs; vs rest overlap)
ALLP = {tuple(sorted((a.name, b.name))) for a in SOLID for b in SOLID if a.name < b.name}
rest_of(ALLP)
ALLOW = {("core_drum", "stick")}
def check(pose):
    apply(pose); bad = {k: v for k, v in new_hits(ALLP).items() if k not in ALLOW}
    ground = min(min((o.matrix_world @ v.co).z for v in o.data.vertices) for o in SOLID)
    return bad, ground
# ------------------------------------------------------------------ stand
POSE["stand"] = {}
# ------------------------------------------------------------------ step length (double support, flat feet, pitch 0)
AY = {sd: yz(P("ankle_" + sd)) for sd in "LR"}; HZ = TP.z
def stride(s, dz):
    """front (L) ankle forward s/2, rear (R) back s/2; torso lowered dz. returns pose or None"""
    pose = {"_torso": (0, -dz if False else 0, -dz, 0)[:0] or (0, -dz, 0)}
    f = torso_pts(0, -dz, 0)
    for sd, sgn in (("L", -1), ("R", 1)):
        r = leg_ik(sd, f(P("thigh_" + sd)), 0, (AY[sd][0] + sgn * s / 2, AY[sd][1]))
        if r is None: return None
        pose["thigh_" + sd], pose["shin_" + sd], pose["ankle_" + sd] = r
    return pose
def max_step(dz_max):
    best = None
    for i in range(1, 200):
        s = i * 0.005; ok = None
        for j in range(0, int(dz_max / 0.002) + 1):
            pz = stride(s, j * 0.002)
            if pz is not None: ok = pz; break
        if ok is None: break
        best = (s, ok)
    return best
S_COMF = max_step(0.1 * HZ); S_MAX = max_step(HZ * 0.6)
print("STEP comfortable (hip drop <=10%)", S_COMF[0], "max", S_MAX[0])
# collision on the comfortable stride; back off if needed
s, pose = S_COMF
while True:
    bad, g = check(pose)
    if not bad: break
    s -= 0.005; pose = None
    for j in range(0, 60):
        pose = stride(s, j * 0.002)
        if pose: break
print("STRIDE", s, pose, "ground", round(g, 4))
LEN["step_length_comfortable_m"] = round(s, 3); LEN["step_length_max_geometric_m"] = round(S_MAX[0], 3)
pose = dict(pose); pose["upper_arm_L"] = 15; pose["upper_arm_R"] = -15     # arms counter-swing (L leg forward -> L arm back)
POSE["mid_stride"] = pose
# ------------------------------------------------------------------ crouch: right (open) hand fingertip as low as it gets
def arm_pt(sd, f, p, sh, el, pt0):
    S0, E0 = yz(P("upper_arm_" + sd)), yz(P("forearm_" + sd))
    Sw = f(P("upper_arm_" + sd)); e = add(Sw, rot(sub(E0, S0), p + R_(sh))); return add(e, rot(sub(yz(pt0), E0), p + R_(sh) + R_(el)))
FTIPS = {}
for sd in "LR":
    o = OB["finger_a2_" + sd]; M = o.matrix_world; FTIPS[sd] = sorted((M @ v.co for v in o.data.vertices), key=lambda w: w.z)[:4]
    o = OB["thumb2_" + sd]; M = o.matrix_world; FTIPS[sd] += sorted((M @ v.co for v in o.data.vertices), key=lambda w: w.z)[:2]
cands = []
for dzi in range(0, 41):
    dz = dzi * 0.005
    for pi_ in range(0, 19):
        p = R_(pi_ * 5); f = torso_pts(0, -dz, p); legs = {}
        okl = True
        for sd in "LR":
            r = leg_ik(sd, f(P("thigh_" + sd)), p, AY[sd])
            if r is None: okl = False; break
            legs[sd] = r
        if not okl: continue
        for shi in range(int(LIM["upper_arm_R"][0] / 5), int(LIM["upper_arm_R"][1] / 5) + 1):
            for eli in range(int(LIM["forearm_R"][0] / 5), int(LIM["forearm_R"][1] / 5) + 1):
                z = min(arm_pt("R", f, p, shi * 5, eli * 5, q)[1] for q in FTIPS["R"])
                cands.append((z, dz, pi_ * 5, shi * 5, eli * 5, legs))
GR = {}
for c in cands:
    if -0.002 <= c[0] <= 0.025: GR.setdefault((c[1], c[2]), []).append(c)
order = sorted(GR, key=lambda k: (k[1], -k[0]))                  # least lean first, then deepest knee crouch
print("CROUCH groups reaching the ground", len(order), "least lean", order[0] if order else None)
done = None; tried = 0; why = {}
for k in order:
    for z, dz, pd, sh, el, legs in sorted(GR[k], key=lambda c: abs(c[4]))[:3]:
        pose = {"_torso": (0, -dz, R_(pd)), "upper_arm_R": sh, "forearm_R": el, "upper_arm_L": -20, "forearm_L": -30}
        for sd in "LR": pose["thigh_" + sd], pose["shin_" + sd], pose["ankle_" + sd] = legs[sd]
        bad, g = check(pose); tried += 1
        for kk in bad: why[kk] = why.get(kk, 0) + 1
        if not bad and g > -0.003: done = (z, pose); break
    if done or tried > 150: break
print("CROUCH tried", tried, "why", sorted(why.items(), key=lambda kv: -kv[1])[:6])
print("CROUCH", done)
POSE["crouch_pick"] = done[1]; LEN["crouch_lowest_fingertip_m"] = round(done[0], 3)
# ------------------------------------------------------------------ feed: core open ~100 deg, stick tip into its mouth
dr = OB["core_drum"]; ev = [v.co for v in dr.data.vertices if any(dr.material_slots[p.material_index].material and dr.material_slots[p.material_index].material.name.startswith("c6emb") and v.index in p.vertices for p in dr.data.polygons)]
EMB = sum(ev, Vector()) / len(ev)                                                     # ember basket centre, drum-local (the stick goes in here)
st = OB["stick"]; FC = []; MOUTHS = {}
reset(); upd(); _M = st.matrix_world; TIPI = [i for i, v in enumerate(st.data.vertices) if (_M @ v.co).y < min((_M @ w.co).y for w in st.data.vertices) + 0.004]   # front end of the stick
for ca in (80, 100, 120, 140):
    apply({"core_drum": ca}); dr = OB["core_drum"]; Md = dr.matrix_world
    mouth = Md @ EMB; MOUTHS[ca] = mouth; print("MOUTH", ca, tuple(round(c, 3) for c in mouth))
    for shi in range(-36, 7):
        for eli in range(-12, 15):
            for hw in (-40, -20, 0, 20, 40):
                pose = {"core_drum": ca, "upper_arm_L": shi * 5, "forearm_L": eli * 5, "hand_L": hw}
                apply(pose); M = st.matrix_world; tip = sum((M @ st.data.vertices[i].co for i in TIPI), Vector()) / len(TIPI)
                FC.append(((tip - mouth).length, pose))
FC.sort(key=lambda c: c[0]); best = None
for d, pose in FC[:60]:
    bad, g = check(pose)
    if not bad: best = (d, pose); break
print("FEED nearest clean", round(best[0], 3), best[1], "(closest overall", round(FC[0][0], 3), ")")
fp = best[1]
POSE["feed"] = fp; LEN["feed_stick_tip_to_basket_centre_m"] = round(best[0], 3)
# ------------------------------------------------------------------ sit: on a log (thigh ~-90, knee ~90), else report
sit = None
for th in range(-60, -106, -5):
    for sh_ in range(60, 111, 5):
        an = -(th + sh_)
        if not within("ankle_L", an): continue
        pose = {}
        for sd in "LR": pose["thigh_" + sd], pose["shin_" + sd], pose["ankle_" + sd] = th, sh_, an
        # drop the torso until the feet stand on the ground
        apply(pose); fz = min(min((OB[n].matrix_world @ v.co).z for v in OB[n].data.vertices) for n in ("foot_L", "toes_L"))
        fy = OB["foot_L"].matrix_world.translation.y
        pose["_torso"] = (0, -fz, 0); pose["upper_arm_L"] = pose["upper_arm_R"] = -20; pose["forearm_L"] = pose["forearm_R"] = -40
        bad, g = check(pose)
        if not bad:
            hz = min(min((OB[n].matrix_world @ v.co).z for v in OB[n].data.vertices) for n in ("torso", "hip_L", "thigh_L"))
            if sit is None or abs(th + 90) + abs(sh_ - 90) < sit[0]: sit = (abs(th + 90) + abs(sh_ - 90), pose, hz)
if sit:                                                                          # left arm: keep the stick clear of the log (stick above the seat)
    best = None
    for shi in range(-12, 5):
        for eli in range(-12, 1):
            for hw in (-40, -20, 0, 20, 40):
                ps = dict(sit[1]); ps.update({"upper_arm_L": shi * 5, "forearm_L": eli * 5, "hand_L": hw}); apply(ps)
                M = st.matrix_world; lz = min((M @ v.co).z for v in st.data.vertices)
                if lz < sit[2] + 0.03: continue
                sc_ = abs(shi * 5 + 20) + abs(eli * 5 + 40) * 0.5 + abs(hw) * 0.2
                if best is None or sc_ < best[0]: best = (sc_, ps)
    for sc_, ps in ([best] if best else []):
        bad, g = check(ps)
        if not bad: sit = (sit[0], ps, sit[2])
if sit: print("SIT", sit[1], "seat height (lowest torso/hip/thigh point)", round(sit[2], 3)); POSE["sit_on_log"] = sit[1]; LEN["sit_seat_height_m"] = round(sit[2], 3)
else: print("SIT none")
# ------------------------------------------------------------------ keyframes + markers + store
sc = bpy.context.scene; FR = {}
for i, (k, pose) in enumerate(POSE.items()):
    fr = 1 + i * 20; FR[k] = fr; apply(pose)
    for o in J:
        if o["joint_kind"] == "stretch": continue
        o.keyframe_insert("rotation_quaternion", frame=fr)
        if o is TORSO: o.keyframe_insert("location", frame=fr)
    sc.timeline_markers.new(k, frame=fr)
for o in J:
    ad = o.animation_data
    if ad and ad.action:
        for fc in getattr(ad.action, "fcurves", []):
            for kp in fc.keyframe_points: kp.interpolation = "CONSTANT"
sc.frame_start, sc.frame_end = 1, 1 + 20 * (len(POSE) - 1); sc.frame_set(1); reset()
out = {k: {n: (round(v, 2) if not n.startswith("_") else [round(v[0], 4), round(v[1], 4), round(D(v[2]), 2)]) for n, v in p.items()} for k, p in POSE.items()}
sc["poses_json"] = json.dumps(out); sc["lengths_json"] = json.dumps(LEN); sc["limits_json"] = json.dumps(LIM)
json.dump({"poses_deg": out, "pose_frames": FR, "lengths": LEN, "note_torso": "_torso = [dy, dz] metres from rest + pitch deg about world X at the torso pivot (positive = lean forward)"}, open(OUTD + "/poses_v09.json", "w"), indent=1)
# final clean report for every pose
for k, p in POSE.items():
    bad, g = check(p); print("PROOF", k, "clean" if not bad else bad, "lowest z", round(g, 4))
reset(); upd(); sc.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True)
print("SAVED", OUTB)
