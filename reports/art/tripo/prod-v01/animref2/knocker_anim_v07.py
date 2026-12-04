"""Knocker A anim v07 = v06 + GM round-1 walk fixes: (1) the hammer makes ONE loop off the floor (peel off 17, carried back loose with its
lowest point about 0.25 m at 24-26 and never under 0.2 m, swung forward and up to a 0.5-0.6 m peak around 34-2, down into the plant at 8), so the
plant is the only time the head is near the floor; (2) the weight visibly goes onto the hammer: its settle is about 4.5 cm deeper than the foot
settles, and the shoulders drop and tilt toward the hammer side about 9 deg at 12 with the arm straight as a strut. Everything else as v06.
Knocker A anim v06: rig keyframe pass after the director's yes on the AI reference picks v02 (board: "Yes: animate from these picks").
Run: blender -b PH_KnockerA_anim_v04.blend --python animref2/knocker_anim_v06.py [-- solve]
Same as anim v05 (GM round 1: smash, punch, idle good, no change) except the WALK, redone as GM's 3-beat CRUTCH WALK:
  walk  : right foot contact 0, the HAMMER PLANTS on the floor ahead 8-16 like a third foot (its contact point locked at 0.000 m and moving
          back with the ground, no slide), left foot contact 20. The body sways and leans onto the hammer while it is planted, a heavy settle
          after every contact (3 per loop), the claw swings loose, the head stays low. Game contract unchanged: 0-40, contacts 0/20, 1.8 m/s.
  smash : v05 keys (follows Wan v06 v3 picks: lift-off 1 s, overhead 2 s; head onto the floor at 30 with a dead stop, held, dragged back).
  punch : v05 keys (v06 v2 reach pose; pull-back 10, coil 14, fast jab to full reach at 18, held to 28).
  idle  : the approved v05 breathing loop (90 frames), hammer at 0.
Rig limit (GM call 12-04, no rig change): no ankle bone, so the long feet roll heel/toe in stance (about 1.7 cm sole dip).
Writes (refuses to overwrite): PH_KnockerA_anim_v06.blend, export/KnockerA_anim_v06.fbx,
  animref2/anim_v06/{stats_anim_v06.json, checks_anim_v06.json, frames_v06/<action>/<view>/f###.png}
"""
import bpy, os, sys, json, math, time
from mathutils import Vector, Euler, Matrix, Quaternion
T0 = time.time()
HERE = os.path.dirname(os.path.abspath(__file__)); PROD = os.path.dirname(HERE)
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
SOLVE = "solve" in ARGS
OUT = os.path.join(HERE, "anim_v07")
OUT_BLEND = os.path.join(PROD, "PH_KnockerA_anim_v07.blend"); OUT_FBX = os.path.join(PROD, "export", "KnockerA_anim_v07.fbx")
OUT_STATS = os.path.join(OUT, "stats_anim_v07.json"); OUT_CHECK = os.path.join(OUT, "checks_anim_v07.json"); FDIR = os.path.join(OUT, "frames_v07")
if not SOLVE:
    if any(os.path.exists(p) for p in (OUT_BLEND, OUT_FBX, OUT_STATS, OUT_CHECK, FDIR)): sys.exit("exists: never overwrite, bump the version")
    os.makedirs(OUT, exist_ok=True)
FPS = 30
sc = bpy.context.scene; sc.render.fps = FPS; sc.render.fps_base = 1
arm = [o for o in sc.objects if o.type == "ARMATURE"][0]; K = bpy.data.objects["KnockerA_mesh"]
arm.rotation_mode = "XYZ"; arm.rotation_euler = (0, 0, 0)
assert arm.location.length < 1e-6 and abs(arm.scale[0] - 1) < 1e-6, "armature must sit at the origin, unscaled"
if arm.animation_data is None: arm.animation_data_create()
arm.animation_data.action = None
pbs = arm.pose.bones
for pb in pbs: pb.rotation_mode = "QUATERNION"
BN = arm.data.bones
PAR = {b.name: (b.parent.name if b.parent else None) for b in BN}
for k in ("R", "L"): assert PAR["thigh_" + k] == "hips" and PAR["shin_" + k] == "thigh_" + k, PAR
print("PARENTS", PAR, flush=True)
I3 = Matrix.Identity(3)
def RX(d): return Matrix.Rotation(math.radians(d), 3, "X")
def chan(act):
    try: return act.fcurves
    except AttributeError:
        from bpy_extras import anim_utils
        return anim_utils.action_get_channelbag_for_slot(act, act.slots[0]).fcurves

# ---------------- measuring the skinned mesh (rigid weights: one group per vertex) ----------------
gname = {g.index: g.name for g in K.vertex_groups}
def vids(names): return [v.index for v in K.data.vertices if v.groups and gname[v.groups[0].group] in names]
FOOT = {"R": vids({"shin_R"}), "L": vids({"shin_L"})}; HAM = vids({"hammer"}); CLAW = vids({"claw_lower"})
def pts(idx):
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); e = K.evaluated_get(dg); m = e.to_mesh()
    r = [e.matrix_world @ m.vertices[i].co for i in idx]; e.to_mesh_clear(); return r
def minz(idx): return min(p.z for p in pts(idx))
def rw(s): return s["M"] if "M" in s else Euler([math.radians(s.get(a, 0)) for a in ("rx", "ry", "rz")], "XYZ").to_matrix()
def set_pose(spec):
    """spec: bone -> dict(rx, ry, rz degrees about world/rest axes, or M = 3x3 world-axis matrix; loc metres). Same convention as
    anim v02-v04 and idle v05: each bone's world delta = parent's delta @ its own Rw."""
    for pb in pbs:
        R3 = pb.bone.matrix_local.to_3x3(); s = spec.get(pb.name, {})
        pb.rotation_quaternion = (R3.inverted() @ rw(s) @ R3).to_quaternion(); pb.location = R3.inverted() @ Vector(s.get("loc", (0, 0, 0)))
def cp(P): return {b: {k: (v.copy() if hasattr(v, "copy") else v) for k, v in s.items()} for b, s in P.items()}
set_pose({})
F0 = minz(FOOT["R"] + FOOT["L"])
REST = {k: pts(v) for k, v in FOOT.items()}
SOLE = {k: [i for i, p in zip(FOOT[k], REST[k]) if p.z < F0 + 0.05] for k in FOOT}
SOLE_REST = {k: round(max(p.z for p in REST[k] if p.z < F0 + 0.05) - F0, 3) for k in FOOT}
RESTP = {k: {i: p for i, p in zip(FOOT[k], REST[k]) if p.z < F0 + 0.06} for k in FOOT}
def pivot(k, back):   # the foot rolls on the sole's back-most vertex (heel) or front-most vertex (toe claw tip)
    c = RESTP[k]; i = max(c, key=lambda i: c[i].y) if back else min(c, key=lambda i: c[i].y); return i, c[i].copy()
PIV = {k: {"heel": pivot(k, True), "toe": pivot(k, False)} for k in FOOT}
FOOT_LEN = {k: round(PIV[k]["heel"][1].y - PIV[k]["toe"][1].y, 3) for k in FOOT}
print("F0 %.3f  sole verts R %d L %d  foot length (toe->heel pivots) %s" % (F0, len(SOLE["R"]), len(SOLE["L"]), FOOT_LEN), flush=True)
HIP0 = BN["hips"].head_local.copy()
H0 = {k: BN["thigh_" + k].head_local.copy() for k in FOOT}; K0 = {k: BN["shin_" + k].head_local.copy() for k in FOOT}
A0 = {k: BN["shin_" + k].tail_local.copy() for k in FOOT}
L1 = {k: (K0[k] - H0[k]).length for k in FOOT}
def hipj(k, loc, Dh): return HIP0 + Vector(loc) + Dh @ (H0[k] - HIP0)
def put_leg(P, k, Dh, Dth, Dsh): P["thigh_" + k] = {"M": Dh.inverted() @ Dth}; P["shin_" + k] = {"M": Dth.inverted() @ Dsh}

# ---------------- the LOCKED IDLE (idle v05 recipe, director-approved) with the hammer at 0 ----------------
LEAN, OUT_ = 14.0, 30.0
SPLAY = {"R": 14.0, "L": -16.0}; K0D = 4.0
POSE = {"hips": {"loc": (0, 0, 0), "ry": 4}, "spine": {"ry": LEAN, "rx": 8}, "head": {"ry": -LEAN * 0.5, "rx": -4},
        "shoulder_R": {"ry": 0}, "hammer": {"ry": OUT_, "rx": 6}, "claw_upper": {"ry": -10, "rx": -6}, "claw_lower": {"ry": 6, "rx": -14}}
KNEE = {"R": K0D, "L": K0D}
def idle_legs(P):
    Rh = rw(P["hips"])
    for k in FOOT:
        P["thigh_" + k] = {"ry": SPLAY[k], "rx": -KNEE[k]}; P["shin_" + k] = {"M": (Rh @ rw(P["thigh_" + k])).inverted()}
def apply(): idle_legs(POSE); set_pose(POSE)
def plant():
    KNEE["R"] = KNEE["L"] = K0D; POSE["hips"]["loc"] = (0, 0, 0); apply()
    z = {k: minz(FOOT[k]) for k in FOOT}; hi = max(z, key=z.get); lo = "L" if hi == "R" else "R"
    dz = F0 - z[hi]; POSE["hips"]["loc"] = (0, 0, dz); apply()
    a, b = K0D, 45.0
    for _ in range(24):
        KNEE[lo] = (a + b) / 2; apply()
        if minz(FOOT[lo]) < F0: a = KNEE[lo]
        else: b = KNEE[lo]
    KNEE[lo] = (a + b) / 2; apply(); return dz
def hammer_to(P, target, lo, hi, n=22):
    """shoulder_R ry (droop -, lift +) bisected so the hammer block's lowest point sits `target` m above the ground"""
    for _ in range(n):
        mid = (lo + hi) / 2; P["shoulder_R"]["ry"] = mid; set_pose(P)
        if minz(HAM) - F0 > target: hi = mid
        else: lo = mid
    P["shoulder_R"]["ry"] = (lo + hi) / 2; set_pose(P); return P["shoulder_R"]["ry"]
REST_RANGE = (-70.0, 45.0)
IDLE_DZ = plant(); hammer_to(POSE, 0.0, *REST_RANGE); IDLE = cp(POSE)
set_pose(IDLE); IDLE_HAM = round(minz(HAM) - F0, 4)
KN_W = {k: pbs["shin_" + k].head.copy() for k in FOOT}                       # idle knee points (world): the feet are fixed below them
DTH_IDLE = {k: rw(IDLE["hips"]) @ rw(IDLE["thigh_" + k]) for k in FOOT}
S0 = {k: (A0[k] - K0[k]).normalized() for k in FOOT}                         # idle shin direction (shins are level: world delta = I)
print("LOCKED IDLE hips dz %.3f knee R %.1f L %.1f shoulder_R %.2f -> hammer low %.4f m (v05: -0.02)" %
      (IDLE_DZ, KNEE["R"], KNEE["L"], IDLE["shoulder_R"]["ry"], IDLE_HAM), flush=True)

# ---------------- attacks: feet locked flat on their idle spots, hips solved so both legs fit ----------------
def pitch(v): return math.degrees(math.atan2(-v.y, -v.z))                   # forward tilt of a downward limb (deg)
def signed_bend(k, H, Kp, A):
    """sagittal knee bend: + = knee forward of the hip-ankle line (fine), - = knee bent backwards"""
    return pitch(Kp - H) - pitch(A - Kp)
def plant_attack(P):
    """both feet stay exactly where the idle has them (flat, level shins). The hips' authored height-free pose (y offset, rotations)
    is kept; hips x and z are solved so each hip joint sits one thigh length from its fixed knee."""
    Dh = rw(P["hips"]); x, y, z = P["hips"]["loc"]
    def F(x, z): return [(hipj(k, (x, y, z), Dh) - KN_W[k]).length - L1[k] for k in ("R", "L")]
    for _ in range(30):
        f0 = F(x, z)
        if max(abs(v) for v in f0) < 1e-7: break
        e = 1e-5; fx = F(x + e, z); fz = F(x, z + e)
        a, b, c, d = (fx[0] - f0[0]) / e, (fz[0] - f0[0]) / e, (fx[1] - f0[1]) / e, (fz[1] - f0[1]) / e
        det = a * d - b * c; x -= (d * f0[0] - b * f0[1]) / det; z -= (-c * f0[0] + a * f0[1]) / det
    res = max(abs(v) for v in F(x, z)); P["hips"]["loc"] = (x, y, z); bends = {}
    for k in FOOT:
        H = hipj(k, (x, y, z), Dh); d_new = (KN_W[k] - H).normalized(); d_old = (DTH_IDLE[k] @ (K0[k] - H0[k])).normalized()
        put_leg(P, k, Dh, d_old.rotation_difference(d_new).to_matrix() @ DTH_IDLE[k], I3)
        bends[k] = round(signed_bend(k, H, KN_W[k], KN_W[k] + S0[k] * (A0[k] - K0[k]).length), 2)
    return bends, res
IDLE_UB = {b: dict(s) for b, s in cp(IDLE).items() if not (b.startswith("thigh_") or b.startswith("shin_"))}
CL = BN["claw_lower"]; CDIR = (CL.tail_local - CL.head_local).normalized()
def attack_pose(ch):
    P = cp(IDLE_UB)
    for name, v in ch.items():
        if name in ("hy", "slide"): continue
        b, ax = name.split("."); P.setdefault(b, {}); P[b][ax] = P[b].get(ax, 0.0) + v
    hl = IDLE["hips"]["loc"]; P["hips"]["loc"] = (hl[0], hl[1] + ch.get("hy", 0.0), hl[2])
    if ch.get("slide"): P["claw_lower"]["loc"] = tuple(CDIR * ch["slide"])
    bends, res = plant_attack(P); return P, bends, res
EASE = {"lin": lambda u: u, "smooth": lambda u: u * u * (3 - 2 * u), "in": lambda u: u * u, "out": lambda u: 1 - (1 - u) ** 2,
        "in3": lambda u: u ** 3}
def table(keys):
    full, cur = [], {}
    names = sorted({n for _, c, _ in keys if c for n in c})
    for f, c, e in keys:
        cur = {n: 0.0 for n in names} if c is None else dict(cur, **c); cur = {n: cur.get(n, 0.0) for n in names}; full.append((f, cur, e))
    return full
def chans_at(full, f):
    for (fa, ca, _), (fb, cb, e) in zip(full, full[1:]):
        if fa <= f <= fb:
            u = EASE[e]((f - fa) / (fb - fa)); return {n: ca[n] + (cb[n] - ca[n]) * u for n in ca}
    return dict(full[-1][1])
def attack_frames(name, keys, end, rest_frames, extra=None):
    full = table(keys); out = []
    for f in range(end + 1):
        ch = chans_at(full, f)
        if extra: ch = extra(f, ch)
        P, bends, res = attack_pose(ch); set_pose(P)
        if f in rest_frames: hammer_to(P, 0.0, *REST_RANGE); hm = "rest"
        else:
            hm = "free"
            if minz(HAM) - F0 < -0.0005: b = P["shoulder_R"]["ry"]; hammer_to(P, 0.0, b, b + 60.0); hm = "lifted to 0"
        out.append(dict(P=P, bends=bends, res=res, hm=hm))
    print("ATTACK %s: max hips residual %.1e m, min knee bend R %.1f L %.1f" % (name, max(o["res"] for o in out),
          min(o["bends"]["R"] for o in out), min(o["bends"]["L"] for o in out)), flush=True)
    return out

# ---------------- walk: per-frame leg solve, same game contract as v04 ----------------
WT, ST = 40, 22                       # loop frames, stance frames per foot (duty 0.55: double support 0-2 and 20-22)
V = 2.4 / (WT / FPS)                  # ground speed at 1.0x (1.8 m/s); the game plays 1.33x for 2.4 m/s
LAND = {"R": 0, "L": 20}; OTHER = {"R": "L", "L": "R"}
KL, ABS, ABS_F, KB = 10.0, 9.0, 8, 34.0   # (KL/ABS unused since the hips height is authored) thigh lift mid-swing (deg)
TOEUP = 10.0                          # extra toe-up (shin forward) mid-swing so the long toe claws clear the ground
DX = {"R": -0.08, "L": 0.08}          # feet a little wider than rest, narrower than the idle's splay
WH = dict(roll=3.0, yaw=18.0, sway=0.06, ry0=2.0)   # yaw: the stance-side hip follows its foot back, shortening the stride under the body
PLANT0, PLANT1 = 8, 16                # the hammer is planted on the floor from frame 8 to 16 (GM: between the right and left contacts)
def PLANT_W(f):                        # weight on the hammer: rises over the plant, peaks at 12
    if PLANT0 <= f <= PLANT1 + 2: return math.sin(math.pi * (f - PLANT0) / (PLANT1 + 2 - PLANT0)) ** 2
    return 0.0
def kap_auth(tau): return KL + (ABS * math.sin(math.pi * tau / ABS_F) if tau < ABS_F else 0.0)
def walk_hips(f):
    a = 2 * math.pi * f / WT; b = 2 * math.pi * (f - 12) / WT
    lean = PLANT_W(f)          # 0..1 while the hammer carries weight
    return {"loc": (-WH["sway"] * math.cos(b) - 0.05 * lean, 0.0, 0.0), "rx": 0.0, "ry": WH["ry0"] + WH["roll"] * math.cos(b) - 3.0 * lean,
            "rz": WH["yaw"] * math.cos(a)}
BD = 6.0                               # deg of roll over which a pivot vertex settles from its rest height onto the floor
def foot_P(k, mode, s, beta=0.0):
    p = PIV[k][mode][1]; drop = (p.z - F0) * min(1.0, abs(beta) / BD); return p + Vector((DX[k], s, -drop))
def roll(Q, kap, k): return math.degrees((Q @ RX(kap) @ S0[k]).angle(S0[k]))
def wv(k, kap, p): return (K0[k] - H0[k]) + RX(kap) @ (p - K0[k])   # hip joint -> rest point p, leg shape with knee bend kap
def legQ(k, H, kap, mode, s, beta=0.0): return wv(k, kap, PIV[k][mode][1]).rotation_difference(foot_P(k, mode, s, beta) - H).to_matrix()
def toe_below(k, H, Q, kap): t = PIV[k]["toe"][1]; return (H + Q @ wv(k, kap, t)).z < t.z - 1e-5
def zreq(k, HJ, kap, mode, s, beta=0.0):
    P = foot_P(k, mode, s, beta); w2 = wv(k, kap, PIV[k][mode][1]).length_squared; d2 = (P.x - HJ.x) ** 2 + (P.y - HJ.y) ** 2
    return None if w2 < d2 else P.z + math.sqrt(w2 - d2) - HJ.z
def primary(k, HJ, kap, s):
    """the leg carrying the body: its knee bend is authored, the hips height follows; contact on the heel, or the toe once the foot rolls"""
    for mode in ("heel", "toe"):
        beta = 0.0
        for _ in range(4):
            z = zreq(k, HJ, kap, mode, s, beta); H = HJ + Vector((0, 0, z)); Q = legQ(k, H, kap, mode, s, beta); beta = roll(Q, kap, k)
        if mode == "heel" and toe_below(k, H, Q, kap): continue
        return z, dict(Q=Q, kap=kap, mode=mode, s=s, short=0.0, beta=beta)
KPK = {}
def kpeak(k, mode):
    if (k, mode) not in KPK:
        p = PIV[k][mode][1]; KPK[(k, mode)] = max((wv(k, a / 2, p).length, a / 2) for a in range(-40, 81))[1]
    return KPK[(k, mode)]
def rear(k, H, s):
    """the trailing leg in double support: the hips height is set, its knee bend is solved so the contact point stays on the ground"""
    for mode in ("heel", "toe"):
        p = PIV[k][mode][1]; lo = max(0.0, kpeak(k, mode)); beta = 0.0
        for _ in range(4):
            u = (foot_P(k, mode, s, beta) - H).length; g = lambda a: wv(k, a, p).length - u
            if g(lo) < 0: kap, short = lo, u - wv(k, lo, p).length
            else:
                a, b = lo, 110.0
                for _ in range(40):
                    m = (a + b) / 2
                    if g(m) > 0: a = m
                    else: b = m
                kap, short = (a + b) / 2, 0.0
            Q = legQ(k, H, kap, mode, s, beta); beta = roll(Q, kap, k)
        if mode == "heel" and toe_below(k, H, Q, kap): continue
        return dict(Q=Q, kap=kap, mode=mode, s=s, short=short, beta=beta)
SETTLE = ((LAND["R"], 0.035), (8, 0.08), (LAND["L"], 0.035))     # (contact frame, settle depth m): right foot, HAMMER, left foot
def settle(f, f0, d, n=9):   # a quick drop after a contact, a slower recovery
    t = (f - f0) % WT
    return d * math.sin(math.pi * t / n) ** 2 * (1.0 if t < n / 2 else 1.0) if t < n else 0.0
def walk_z(f): return Z0 - sum(settle(f, f0, d) for f0, d in SETTLE)
def stance_frame(f, SL):
    hp = walk_hips(f); z = walk_z(f); hp["loc"] = (hp["loc"][0], 0.0, z); Dh = rw(hp); tau = {k: (f - LAND[k]) % WT for k in FOOT}; legs_ = {}
    for k in FOOT:
        if tau[k] <= ST: legs_[k] = rear(k, hipj(k, hp["loc"], Dh), SL[k] + V * tau[k] / FPS)
    return hp, Dh, legs_, tau
def land_mismatch(k, sk, SL):
    f = LAND[k]; o = OTHER[k]; hp = walk_hips(f); Dh = rw(hp); HJ = {j: hipj(j, hp["loc"], Dh) for j in FOOT}
    zo, _ = primary(o, HJ[o], kap_auth(20), SL[o] + V * 20 / FPS); zk = zreq(k, HJ[k], KL, "heel", sk)
    return (-1e9 if zk is None else zk - zo), HJ[k]
Z0, ZB, Z_HI = -0.125, 0.035, 12      # hips height (m from rest): about the idle height (-0.10), 2 small bobs per loop
TRAVEL = V * ST / FPS                  # how far a planted foot moves back under the body during its stance (1.44 m)
SL = {}                                # foot y offset (from rest) at touchdown: the ankle's stance path is centred under the hip joint (+FWD)
FWD = -0.5                             # the foot lands well ahead and leaves the ground under the body (the long foot rolls least)
for k in FOOT:
    hp = walk_hips(LAND[k]); Dh = rw(hp); SL[k] = (hipj(k, hp["loc"], Dh).y - A0[k].y) - TRAVEL / 2 + FWD
def set_SL():
    global TRAVEL
    TRAVEL = V * ST / FPS
    for k in FOOT:
        hp = walk_hips(LAND[k]); Dh = rw(hp); SL[k] = (hipj(k, hp["loc"], Dh).y - A0[k].y) - TRAVEL / 2 + FWD
if "sweep" in ARGS:
    res = []
    for st in (16, 18, 20):
        for yaw in (14.0, 20.0):
            for z0 in (0.05, 0.0, -0.05, -0.1):
                for fwd in (-0.5, -0.6, -0.7, -0.8, -0.9):
                    ST, Z0, FWD = st, z0, fwd; WH["yaw"] = yaw; set_SL()
                    L_ = [l for f in range(WT) for l in stance_frame(f, SL)[2].values()]
                    res.append((max(abs(l["beta"]) for l in L_), max(l["kap"] for l in L_), max(l["short"] for l in L_), st, yaw, z0, fwd,
                                sum(l["mode"] == "heel" for l in L_), len(L_)))
    res.sort()
    for r in res[:25]: print("SWEEP maxroll %.1f maxknee %.1f short %.3f | st %d yaw %.0f z0 %.2f fwd %.2f | heel %d/%d" % r)
    sys.exit(0)
print("WALK touchdown foot offsets (m, - = ahead):", {k: round(v, 3) for k, v in SL.items()}, flush=True)
STF = {f: stance_frame(f, SL) for f in range(WT)}
TILT = 9.0                             # deg: the shoulders drop and tilt toward the hammer side at the height of the plant (12)
def walk_upper(f, hp):
    a = 2 * math.pi * f / WT; yaw = hp["rz"]; roll = hp["ry"] - WH["ry0"]
    w = PLANT_W(f)
    return {"spine": {"ry": 8.0 - 0.7 * roll - TILT * w, "rx": 12.0 + 1.5 * math.cos(2 * a) + 12.0 * w, "rz": -0.75 * yaw + 6.0 * w},
            "head": {"ry": -4.0 - 0.3 * roll + 3.0 * w, "rx": -4.0 - 1.0 * math.cos(2 * a) - 5.0 * w, "rz": -0.25 * yaw - 3.0 * w},
            "shoulder_R": {"ry": -14.0, "rx": 12.0 * math.cos(a - 0.5)}, "hammer": {"ry": OUT_, "rx": 6.0},   # block held as in the idle so it lands flat; the swing comes from the shoulder keys
            "claw_upper": {"ry": -10.0, "rx": -6.0 - 16.0 * math.cos(a - 0.4)}, "claw_lower": {"ry": 6.0, "rx": -16.0 - 10.0 * math.cos(a - 1.2)}}
HAM_CLEAR = 0.05
SH = ("rx", "ry", "rz")
def sh_get(P): return [P["shoulder_R"].get("rx", 0.0), P["shoulder_R"].get("ry", 0.0), P["hammer"].get("ry", OUT_) - OUT_]   # 3rd: hammer block turn
def sh_set(P, v): P["shoulder_R"] = {"rx": v[0], "ry": v[1]}; P["hammer"] = {"ry": OUT_ + v[2], "rx": 6.0}
BODY = []
for f in range(WT):
    hp, Dh, legs_, tau = STF[f]; P = walk_upper(f, hp); P["hips"] = hp; meta = dict(tau=dict(tau), z=round(hp["loc"][2], 4), legs={})
    for k in FOOT:
        if k in legs_: sol = legs_[k]; ph = "stance"
        else:
            s_ = (tau[k] - ST) / (WT - ST); fo, fl = (LAND[k] + ST) % WT, LAND[k]
            so, sl = STF[fo][2][k], STF[fl][2][k]; e = EASE["smooth"](s_)
            bump = math.sin(math.pi * s_)   # no ankle: lift the thigh forward and bend the knee nearly as much, so the long foot stays level-ish
            Q = RX(-KB * bump) @ so["Q"].to_quaternion().slerp(sl["Q"].to_quaternion(), e).to_matrix()
            sol = dict(Q=Q, kap=so["kap"] + (sl["kap"] - so["kap"]) * e + (KB - TOEUP) * bump, mode="air", s=None, short=0.0, beta=0.0); ph = "swing"
        put_leg(P, k, Dh, sol["Q"], sol["Q"] @ RX(sol["kap"]))
        meta["legs"][k] = dict(phase=ph, mode=sol["mode"], kap=round(sol["kap"], 2), s=None if sol["s"] is None else round(sol["s"], 4),
                               short=round(sol["short"], 4), beta=round(sol["beta"], 2))
    BODY.append((P, meta))
# --- the hammer plant: pick the contact vertex and spot at frame 12 (mid-plant), then solve shoulder_R (rx, ry, rz) on every plant frame so
#     that vertex sits on its target (x, y) moving back with the ground at V and the hammer's lowest point is exactly on the floor
HAM_AHEAD = 0.30                      # mid-plant contact this far ahead (-y) of where the hammer rests in the idle
set_pose(IDLE); HP0 = pts(HAM); hv0 = min(range(len(HAM)), key=lambda i: HP0[i].z); HC0 = HP0[hv0].copy()
def ham_err(P, tgt, vi):
    sh_set(P, P["_sh"]); set_pose(P); q = pts(HAM); c = q[vi]
    lo = min(range(len(q)), key=lambda i: q[i].z); P['_lo'] = lo
    return [c.y - tgt.y, q[lo].z - F0] + ([] if P.get('_x') is None else [c.x - P['_x']])
def solve_plant(P, tgt, vi, x0):
    v = list(x0)
    for _ in range(40):
        P["_sh"] = v; e0 = ham_err(P, tgt, vi)
        if max(abs(x) for x in e0) < 2e-4: break
        J = []; nd = 2 if P.get('_x') is None else 3
        for j in range(nd):
            v2 = list(v); v2[j] += 0.25; P["_sh"] = v2; J.append([(a_ - b_) / 0.25 for a_, b_ in zip(ham_err(P, tgt, vi), e0)])
        Jm = Matrix(J).transposed(); dv = (Jm.transposed() @ Jm + Matrix.Identity(nd) * 1e-3).inverted() @ (Jm.transposed() @ Vector(e0))
        m_ = max(abs(x) for x in dv); dv = dv * (min(1.0, 6.0 / m_) if m_ > 0 else 1.0); v = [v[0] - dv[0], v[1] - dv[1], v[2] - (dv[2] if nd == 3 else 0.0)]
    P["_sh"] = v; e = ham_err(P, tgt, vi); lo = P.pop('_lo'); P.pop('_x', None); e = e[:2] + [lo]; del P["_sh"]; return v, e
HAM_T = {}; HAM_V = None
P12 = BODY[12][0]; sh_set(P12, [6.0, IDLE["shoulder_R"]["ry"], 0.0]); set_pose(P12)
HAM_V = hv0                           # the same vertex that rests on the floor in the idle
for f in range(PLANT0, PLANT1 + 1):
    HAM_T[f] = Vector((HC0.x, HC0.y - HAM_AHEAD + V * (f - 12) / FPS, F0))
v12, _ = solve_plant(BODY[12][0], HAM_T[12], HAM_V, [6.0, IDLE["shoulder_R"]["ry"], 0.0]); sh_set(BODY[12][0], v12); set_pose(BODY[12][0])
HAM_X = pts([HAM[HAM_V]])[0].x
for f in HAM_T: HAM_T[f].x = HAM_X
PLANT_SOL = {}; x0 = v12
for f in list(range(12, PLANT1 + 1)) + list(range(11, PLANT0 - 1, -1)):
    if f == 11: x0 = PLANT_SOL[12][0]
    BODY[f][0]['_x'] = HAM_X; v, e = solve_plant(BODY[f][0], HAM_T[f], HAM_V, x0); PLANT_SOL[f] = (v, e); x0 = v
print("PLANT idle contact", [round(x,3) for x in HC0], "vertex", HAM_V, flush=True)
for f in sorted(PLANT_SOL): print("PLANT f%02d sh %s err %s tgt %s" % (f, [round(x,2) for x in PLANT_SOL[f][0]], [round(x,4) for x in PLANT_SOL[f][1]], [round(x,3) for x in HAM_T[f]]), flush=True)
# --- off the floor: hand keys for shoulder_R (relative to the plant ends), cyclic Catmull-Rom between them
s16, s8 = PLANT_SOL[PLANT1][0], PLANT_SOL[PLANT0][0]
HK = {PLANT1: s16, PLANT1 + 3: [s16[0] - 4.0, s16[1] + 9.0, s16[2]], 28: [-10.0, IDLE["shoulder_R"]["ry"] + 6.0, 0.0], 34: [s8[0] + 10.0, s8[1] + 12.0, s8[2]],   # swung forward and up, ahead of the plant
      PLANT0 - 3 + WT: [s8[0] + 3.0, s8[1] + 7.0, s8[2]], PLANT0 + WT: s8}                           # coming down onto the plant spot
KF = sorted(HK)
def sh_interp(f):
    ff = f if f >= PLANT1 else f + WT
    for i in range(len(KF) - 1):
        if KF[i] <= ff <= KF[i + 1]: break
    k0, k1 = KF[i], KF[i + 1]; km, kp = KF[max(0, i - 1)], KF[min(len(KF) - 1, i + 2)]
    u = (ff - k0) / (k1 - k0); p0, p1, p2, p3 = HK[km], HK[k0], HK[k1], HK[kp]
    return [0.5 * ((2 * b1) + (-a0 + c2) * u + (2 * a0 - 5 * b1 + 4 * c2 - d3) * u * u + (-a0 + 3 * b1 - 3 * c2 + d3) * u ** 3)
            for a0, b1, c2, d3 in zip(p0, p1, p2, p3)]
HH = {PLANT1: 0.0, PLANT1 + 1: 0.04, 19: 0.30, 25: 0.25, 35: 0.56, 40 + 2: 0.52, 40 + 5: 0.22, 40 + PLANT0: 0.0}   # hammer low (m) off the plant
HHK = sorted(HH)
def ham_h(f):
    ff = f if f >= PLANT1 else f + WT
    for i in range(len(HHK) - 1):
        if HHK[i] <= ff <= HHK[i + 1]: break
    k0, k1 = HHK[i], HHK[i + 1]; u = (ff - k0) / (k1 - k0)
    km = HHK[i - 1] if i > 0 else k0; kp = HHK[i + 2] if i + 2 < len(HHK) else k1
    m0 = (HH[k1] - HH[km]) / (k1 - km) * (k1 - k0) if km != k0 else 0.0          # Catmull-Rom tangents (flat at the plant ends)
    m1 = (HH[kp] - HH[k0]) / (kp - k0) * (k1 - k0) if kp != k1 else 0.0
    h = (2 * u ** 3 - 3 * u ** 2 + 1) * HH[k0] + (u ** 3 - 2 * u ** 2 + u) * m0 + (-2 * u ** 3 + 3 * u ** 2) * HH[k1] + (u ** 3 - u ** 2) * m1
    return max(0.0, h)
WALK = []
for f in range(WT):
    P, meta = BODY[f]
    if PLANT0 <= f <= PLANT1:
        v, e = PLANT_SOL[f]; sh_set(P, v); set_pose(P); hm = "planted"
        meta["ham_err"] = round(max(abs(x) for x in e[:2]), 4); meta["ham_lowest_vertex"] = HAM[e[2]]
    else:
        sh_set(P, sh_interp(f)); hammer_to(P, ham_h(f), -60.0, 40.0); hm = "swinging"
    meta["hammer"] = hm; meta["shoulder_R"] = [round(x, 2) for x in sh_get(P)]; WALK.append(dict(P=P, meta=meta))
print("WALK hips z range %.3f..%.3f, stance knee range %.1f..%.1f, max short %.4f" % (
    min(w["meta"]["z"] for w in WALK), max(w["meta"]["z"] for w in WALK),
    min(l["kap"] for w in WALK for l in w["meta"]["legs"].values() if l["phase"] == "stance"),
    max(l["kap"] for w in WALK for l in w["meta"]["legs"].values() if l["phase"] == "stance"),
    max(l["short"] for w in WALK for l in w["meta"]["legs"].values())), flush=True)

# ---------------- smash: hand keys (deltas from the locked idle). Wan v05 order + relative holds, compressed to keep hit frame 30 ----------------
HIT = 30
SMASH_KEYS = [
    (0, None, "lin"),
    (5, {"spine.rx": -3, "spine.ry": -2, "head.rx": 2, "hy": -0.01, "claw_upper.rx": 3}, "smooth"),                     # settle, weight back
    (12, {"shoulder_R.ry": 30, "hammer.rx": -35, "hammer.ry": -10, "spine.rx": -8, "spine.ry": -6, "spine.rz": -8, "head.rx": -4,
          "hy": 0.03, "hips.rz": -6, "claw_upper.rx": 12, "claw_lower.rx": 6}, "smooth"),                                  # lift: hammer drawn back
    (18, {"shoulder_R.ry": 42, "hammer.rx": 168, "hammer.ry": -24, "spine.rx": -14, "spine.ry": -8, "spine.rz": -10, "head.rx": -8,
          "hy": 0.04, "hips.rz": -8, "claw_upper.rx": 20, "claw_lower.rx": 12}, "out"),                                    # overhead
    (23, {"hammer.rx": 182, "spine.rx": -16, "head.rx": -9, "spine.rz": -11}, "smooth"),                                    # top hold
    (27, {"shoulder_R.ry": 22, "hammer.rx": 262, "hammer.ry": -12, "spine.rx": 6, "spine.ry": -5, "spine.rz": 2, "head.rx": 2,
          "hy": 0.08, "hips.rz": 2, "claw_upper.rx": 0, "claw_lower.rx": 0}, "in"),                                      # falling, accelerating
    (HIT, {"shoulder_R.ry": 2, "hammer.rx": 334, "hammer.ry": -6, "spine.rx": 22, "spine.ry": -4, "spine.rz": 8, "head.rx": 8,
           "hy": 0.20, "hips.rz": 6, "claw_upper.rx": -16, "claw_lower.rx": -10}, "in"),                                 # HIT
    (36, {"spine.rx": 20, "head.rx": 6, "hy": 0.19, "hammer.rx": 332}, "out"),                                            # hold on the hit
    (42, {"spine.rx": 12, "spine.rz": 4, "head.rx": 3, "hy": 0.10, "hips.rz": 3, "hammer.rx": 340, "claw_upper.rx": -6, "claw_lower.rx": -4}, "smooth"),
    (52, None, "smooth"),
]
def smash_extra(f, ch):   # the hammer comes back under to hang (rx 334 -> 360 = idle) instead of unwinding backwards
    if f == 52: ch["hammer.rx"] = 360.0
    elif f > 42: ch["hammer.rx"] = 340.0 + 20.0 * EASE["smooth"]((f - 42) / 10)
    return ch
SMASH_REST = set(range(0, 6)) | set(range(HIT, 53))
SMASH = attack_frames("smash", SMASH_KEYS, 52, SMASH_REST, smash_extra)

# ---------------- punch: hand keys. Bigger pull-back, fire 14-18, hold the reach to 28 (GM's punch note), back to idle at 40 ----------------
PH = dict(back=10, coil=14, aim=16, hit=18, hold=28, end=40); PUNCH_REACH = 2.3; SLIDE = 0.5
def punch_keys(D):
    out = {"claw_upper.rx": -69, "claw_lower.rx": 8, "spine.rx": 8, "spine.rz": -12, "spine.ry": -2, "head.rx": 2, "head.rz": -6,
           "shoulder_R.rx": 4, "hips.rz": -6, "hy": 0.08}
    return [(0, None, "lin"),
            (3, {"spine.rx": -1, "hy": -0.005}, "smooth"),
            (PH["back"], {"claw_upper.rx": 34, "claw_upper.ry": 6, "claw_lower.rx": 18, "spine.rx": -6, "spine.rz": 14, "spine.ry": -3,
                          "head.rz": 5, "head.rx": -3, "hips.rz": 4, "hy": 0.04, "slide": -0.1}, "smooth"),
            (PH["coil"], {"claw_upper.rx": 38, "claw_lower.rx": 22, "spine.rz": 18, "hips.rz": 5, "spine.rx": -7, "hy": 0.05}, "smooth"),
            (PH["aim"], dict(out, slide=D - SLIDE), "in"),
            (PH["hit"], dict(out, slide=D), "in"),
            (PH["hold"], dict(out, slide=D, **{"spine.rx": 7, "claw_upper.rx": -68}), "smooth"),
            (PH["end"], None, "smooth")]
def reach_at_hit(D):
    full = table(punch_keys(D)); P, _, _ = attack_pose(chans_at(full, PH["hit"])); set_pose(P); hammer_to(P, 0.0, *REST_RANGE)
    return max(-p.y for p in pts(CLAW))
a, b = -1.5, 1.5
for _ in range(26):
    m = (a + b) / 2
    if reach_at_hit(m) < PUNCH_REACH: a = m
    else: b = m
PD = (a + b) / 2; PUNCH_GOT = round(reach_at_hit(PD), 3)
print("PUNCH forearm slide at hit %.3f m -> claw reach %.3f m" % (PD, PUNCH_GOT), flush=True)
PUNCH = attack_frames("punch", punch_keys(PD), PH["end"], set(range(PH["end"] + 1)))

# ---------------- idle: the approved v05 breathing loop, hammer re-rested at 0 every frame ----------------
NI = 90; IDLEF = []
for f in range(NI):
    ph = 2 * math.pi * f / NI; P = cp(IDLE)
    P["spine"] = {"ry": LEAN + 1.0 * math.sin(ph + 0.6), "rx": 8 + 1.6 * math.sin(ph)}
    P["head"] = {"ry": -LEAN * 0.5 + 1.2 * math.sin(ph + 1.4), "rx": -4 - 1.4 * math.sin(ph - 0.5)}
    P["claw_upper"] = {"ry": -10 + 3.0 * math.sin(ph - 1.0), "rx": -6 + 2.0 * math.sin(ph - 1.2)}
    P["claw_lower"] = {"ry": 6 + 2.0 * math.sin(ph - 1.5), "rx": -14 + 4.0 * math.sin(ph - 1.7)}
    hammer_to(P, 0.0, *REST_RANGE); IDLEF.append(P)

# ---------------- bake: a key on every frame (linear), loops get a cycles modifier ----------------
PREV = {}
def key(frame, P):
    set_pose(P)
    for pb in pbs:
        q = pb.rotation_quaternion.copy()
        if pb.name in PREV and q.dot(PREV[pb.name]) < 0: q.negate(); pb.rotation_quaternion = q
        PREV[pb.name] = q.copy(); pb.keyframe_insert("rotation_quaternion", frame=frame); pb.keyframe_insert("location", frame=frame)
ACTIONS = {}
def bake(name, poses, loop, notes):
    old = bpy.data.actions.get(name)
    if old: bpy.data.actions.remove(old)
    act = bpy.data.actions.new(name); act.use_fake_user = True; arm.animation_data.action = act; PREV.clear()
    for f, P in enumerate(poses): key(f, P)
    for fc in chan(act):
        for kp in fc.keyframe_points: kp.interpolation = "LINEAR"
        if loop: fc.modifiers.new("CYCLES")
    end = len(poses) - 1; act.use_frame_range = True; act.frame_start, act.frame_end = 0, end; act.use_cyclic = loop
    ACTIONS[name] = dict(frames=[0, end], seconds=round(end / FPS, 2), loop=loop, notes=notes); return act
bake("idle", IDLEF + [IDLEF[0]], True, "approved idle v05 breathing loop (3 s), hammer block resting at 0 on every frame (v05 had it 2 cm under); "
     "0-90 (v04 idle was 0-60)")
bake("walk", [w["P"] for w in WALK] + [WALK[0]["P"]], True, "in place, contacts at 0 (right fwd) and 20 (left fwd), 1.8 m/s at 1.0x: play 1.33x "
     "for 2.4 m/s (same contract as v04); 3-beat crutch walk: the hammer plants 8-16 like a third foot, its contact locked to the ground; "
     "one hammer loop off the floor, the weight settles onto it")
bake("smash", [o["P"] for o in SMASH], False, "hit frame %d (%.2f s), 0-52 (same as v04); locked idle at both ends; feet flat on their idle "
     "spots every frame; hammer never under the ground, resting at 0 at the start and from the hit to the end" % (HIT, HIT / FPS))
bake("punch", [o["P"] for o in PUNCH], False, "hit frame %d (%.2f s), 0-40 (same as v04); claw reach %.2f m; pull-back to 10, coil to 14, "
     "fires 14-18, holds the reach to 28; feet flat, hammer resting at 0 every frame" % (PH["hit"], PH["hit"] / FPS, PUNCH_GOT))
for n in ("hit_react", "death"):
    a_ = bpy.data.actions[n]; ACTIONS[n] = dict(frames=[0, int(a_.frame_range[1])], seconds=round(a_.frame_range[1] / FPS, 2), loop=False,
                                               notes="unchanged from v04 (starts from the rig's rest pose, not the locked idle)")

# ---------------- checks, read back from the BAKED actions (what the game gets) ----------------
OK_GAP, OK_LIFT, OK_SLIDE = 0.01, 0.02, 0.01
def measure():
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); e = K.evaluated_get(dg); m = e.to_mesh(); M = e.matrix_world
    W = lambda i: M @ m.vertices[i].co; r = {}
    for k in FOOT:
        r["gap_" + k] = round(min(W(i).z for i in FOOT[k]) - F0, 4); r["sole_lift_" + k] = round(max(W(i).z for i in SOLE[k]) - F0, 4)
        r["heel_" + k] = W(PIV[k]["heel"][0]).copy(); r["toe_" + k] = W(PIV[k]["toe"][0]).copy()
    r["hammer_low"] = round(min(W(i).z for i in HAM) - F0, 4); r["claw_reach"] = round(max(-W(i).y for i in CLAW), 3); e.to_mesh_clear(); return r
def use(name): a_ = bpy.data.actions[name]; arm.animation_data.action = a_; arm.animation_data.action_slot = a_.slots[0]
CHECK = {}
def flat_feet_ok(r): return all(abs(r["gap_" + k]) <= OK_GAP and r["sole_lift_" + k] - SOLE_REST[k] <= OK_LIFT for k in FOOT)
for name, frames in (("idle", IDLEF), ("smash", SMASH), ("punch", PUNCH)):
    use(name); rows = []
    for f in range(len(frames)):
        sc.frame_set(f); r = measure(); row = {kk: v for kk, v in r.items() if not kk.startswith(("heel_", "toe_"))}
        row["frame"] = f; row["feet_ok"] = flat_feet_ok(r); row["hammer_ok"] = r["hammer_low"] >= -0.003
        if name != "idle": row["knee_bend"] = frames[f]["bends"]; row["hammer_mode"] = frames[f]["hm"]
        rows.append(row)
    CHECK[name] = rows
use("walk"); rows = []
for f in range(WT):
    sc.frame_set(f); r = measure(); mt = WALK[f]["meta"]; row = dict(frame=f, hips_z=mt["z"], hammer_low=r["hammer_low"], hammer=mt["hammer"])
    row["shoulder_z"] = round(pbs["shoulder_R"].head.z, 4); row["shoulder_L_z"] = round(pbs["claw_upper"].head.z, 4)
    if mt["hammer"] == "planted":
        hc = pts([HAM[HAM_V]])[0]; row["ham_contact"] = [round(hc.x, 4), round(hc.y, 4)]; row["ham_contact_err"] = round(abs(hc.y - HAM_T[f].y), 4)
    for k in FOOT:
        L = mt["legs"][k]; row[k] = dict(L)
        if L["phase"] == "stance":
            exp = foot_P(k, L["mode"], L["s"], L["beta"]); got = r["%s_%s" % (L["mode"], k)]
            row[k].update(contact_err=round((got - exp).length, 4), gap=r["gap_" + k], sole_lift=r["sole_lift_" + k],
                          flat=r["sole_lift_" + k] - SOLE_REST[k] <= OK_LIFT, contact_y=round(got.y, 4))
        else: row[k].update(clearance=r["gap_" + k])
    rows.append(row)
CHECK["walk"] = rows
def stance_rows(): return [(row["frame"], row[k]) for row in rows for k in FOOT if row[k]["phase"] == "stance"]
def swing_mid(): return [row[k]["clearance"] for row in rows for k in FOOT if row[k]["phase"] == "swing" and 2 < (row["frame"] - LAND[k]) % WT - ST < WT - ST - 2]
# contact slide between frames: the contact point should move back exactly V/FPS per frame while the same pivot holds the ground
slides = []
for k in FOOT:
    for f in range(WT - 1):
        a_, b_ = rows[f][k], rows[f + 1][k]
        if a_["phase"] == b_["phase"] == "stance" and a_["mode"] == b_["mode"]: slides.append(abs((b_["contact_y"] - a_["contact_y"]) - V / FPS))
SUMMARY = {
    "idle": dict(frames=NI, feet_ok=sum(r["feet_ok"] for r in CHECK["idle"]), hammer_low_range=[min(r["hammer_low"] for r in CHECK["idle"]), max(r["hammer_low"] for r in CHECK["idle"])]),
    "walk": dict(frames=WT, max_contact_err=max(r["contact_err"] for _, r in stance_rows()), max_stance_gap=max(abs(r["gap"]) for _, r in stance_rows()),
                 max_slide_per_frame=round(max(slides), 4), slide_pairs=len(slides), min_swing_clearance_mid=min(swing_mid()),
                 flat_stance_frames=sum(r["flat"] for _, r in stance_rows()), stance_leg_frames=len(stance_rows()),
                 knee_min_stance=min(r["kap"] for _, r in stance_rows()), hammer_min=min(r["hammer_low"] for r in rows), max_leg_short=max(r["short"] for _, r in stance_rows()),
                 touchdown_offsets_m={k: round(v, 3) for k, v in SL.items()}, hips_z_range=[min(r["hips_z"] for r in rows), max(r["hips_z"] for r in rows)],
                 hammer_plant=[PLANT0, PLANT1], hammer_plant_low=[r["hammer_low"] for r in rows if r["hammer"] == "planted"],
                 hammer_plant_max_err=max(r["ham_contact_err"] for r in rows if r["hammer"] == "planted"),
                 hammer_plant_max_slide=round(max(abs((rows[f + 1]["ham_contact"][1] - rows[f]["ham_contact"][1]) - V / FPS) for f in range(PLANT0, PLANT1)), 4),
                 hammer_plant_x_drift=round(max(r["ham_contact"][0] for r in rows if r["hammer"] == "planted") - min(r["ham_contact"][0] for r in rows if r["hammer"] == "planted"), 4),
                 hammer_swing_min=min(r["hammer_low"] for r in rows if r["hammer"] != "planted")),
}
for name in ("smash", "punch"):
    R_ = CHECK[name]
    SUMMARY[name] = dict(frames=len(R_), feet_ok=sum(r["feet_ok"] for r in R_), max_abs_gap=max(max(abs(r["gap_R"]), abs(r["gap_L"])) for r in R_),
                         hammer_min=min(r["hammer_low"] for r in R_), hammer_min_frame=min(R_, key=lambda r: r["hammer_low"])["frame"],
                         knee_min=min(min(r["knee_bend"].values()) for r in R_), start_end_hammer=[R_[0]["hammer_low"], R_[-1]["hammer_low"]])
SUMMARY["smash"]["hit_hammer_low"] = CHECK["smash"][HIT]["hammer_low"]; SUMMARY["smash"]["hit_frames_around"] = [CHECK["smash"][f]["hammer_low"] for f in range(HIT - 4, HIT + 3)]
SUMMARY["punch"]["reach_at_hit"] = CHECK["punch"][PH["hit"]]["claw_reach"]; SUMMARY["punch"]["reach_hold"] = [CHECK["punch"][f]["claw_reach"] for f in (PH["hit"], 23, PH["hold"])]
print("SUMMARY", json.dumps(SUMMARY), flush=True)
if SOLVE:
    for row in rows: print("W f%02d z %.3f | R %s | L %s | ham %.3f" % (row["frame"], row["hips_z"], {k: row["R"].get(k) for k in ("phase", "mode", "kap", "beta", "contact_err", "gap", "clearance")},
                                                                         {k: row["L"].get(k) for k in ("phase", "mode", "kap", "beta", "contact_err", "gap", "clearance")}, row["hammer_low"]))
    for f in range(0, 53, 2): r = CHECK["smash"][f]; print("S f%02d ham %.3f %s gaps %.3f %.3f bend %s" % (f, r["hammer_low"], r["hammer_mode"], r["gap_R"], r["gap_L"], r["knee_bend"]))
    for f in range(0, 41, 2): r = CHECK["punch"][f]; print("P f%02d ham %.3f reach %.2f gaps %.3f %.3f bend %s" % (f, r["hammer_low"], r["claw_reach"], r["gap_R"], r["gap_L"], r["knee_bend"]))
    print("SOLVE ONLY, nothing written. %.1f s" % (time.time() - T0)); sys.exit(0)

use("idle"); sc.frame_set(0)
bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND, copy=True); print("WROTE", OUT_BLEND, flush=True)
bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True); K.select_set(True); bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=OUT_FBX, use_selection=True, object_types={"ARMATURE", "MESH"}, apply_unit_scale=True,
                         apply_scale_options="FBX_SCALE_ALL", global_scale=1.0, axis_forward="-Z", axis_up="Y", bake_space_transform=False,
                         use_mesh_modifiers=False, mesh_smooth_type="FACE", add_leaf_bones=False, use_armature_deform_only=False,
                         primary_bone_axis="Y", secondary_bone_axis="X", armature_nodetype="NULL",
                         bake_anim=True, bake_anim_use_all_bones=True, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=True,
                         bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, path_mode="STRIP", embed_textures=False)
print("WROTE", OUT_FBX, flush=True)

# ---------------- frames: side (stride + contacts) and 3/4, same flat grey look and cameras as idle v05 ----------------
for o in sc.objects:
    if (o.type == "MESH" and o.name != "KnockerA_mesh") or o.type == "LIGHT": o.hide_render = True
w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs["Color"].default_value = (0.32, 0.32, 0.32, 1); bg.inputs["Strength"].default_value = 1.0
sun = bpy.data.lights.new("RefSun", "SUN"); sun.energy = 3.0; so_ = bpy.data.objects.new("RefSun", sun); sc.collection.objects.link(so_)
so_.rotation_euler = (math.radians(50), 0, math.radians(-120)); sc.view_settings.view_transform = "Standard"
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 16
try: sc.eevee.use_raytracing = True
except AttributeError: pass
CAMS = {"side": dict(loc=(-14.0, -0.6, 3.4), ortho=8.6), "threeq": dict(loc=(-9.8, -11.0, 3.6), ortho=9.8, tgt=(-0.8, -0.6, 3.6))}
CO = {}
for kname, c in CAMS.items():
    cd = bpy.data.cameras.new("Ref_" + kname); cd.type = "ORTHO"; cd.ortho_scale = c["ortho"]
    co = bpy.data.objects.new("Ref_" + kname, cd); sc.collection.objects.link(co); co.location = c["loc"]
    tgt = Vector(c.get("tgt", (0, -0.6, 3.4))); co.rotation_euler = (tgt - co.location).to_track_quat("-Z", "Y").to_euler(); CO[kname] = co
RES = 480
def ground_px(kname): c = CAMS[kname]; return round(RES / 2 + (c["loc"][2] - F0) / c["ortho"] * RES, 1)
sc.render.resolution_x = sc.render.resolution_y = RES; sc.render.resolution_percentage = 100
nfr = 0; RENDER = {"walk": range(WT), "smash": range(53), "punch": range(PH["end"] + 1), "idle": range(0, NI, 15)}
for an, fr in RENDER.items():
    use(an)
    for f in fr:
        sc.frame_set(f)
        for kname in CAMS:
            sc.camera = CO[kname]; sc.render.filepath = os.path.join(FDIR, an, kname, "f%03d.png" % f); bpy.ops.render.render(write_still=True); nfr += 1
    print("FRAMES", an, round(time.time() - T0, 1), flush=True)
def jsafe(o):
    if isinstance(o, dict): return {k: jsafe(v) for k, v in o.items()}
    if isinstance(o, (list, tuple)): return [jsafe(v) for v in o]
    if isinstance(o, Vector): return [round(x, 4) for x in o]
    if isinstance(o, float): return round(o, 4)
    return o
json.dump(jsafe(dict(summary=SUMMARY, frames=CHECK)), open(OUT_CHECK, "w"), indent=1)
stats = dict(fps=FPS, rig="unchanged rig v02 (12 bones, rigid weights, no ankle bone)", actions=ACTIONS,
             hit_frames=dict(smash=dict(frame=HIT, seconds=round(HIT / FPS, 3)), punch=dict(frame=PH["hit"], seconds=round(PH["hit"] / FPS, 3))),
             locked_idle=dict(hips_dz=round(IDLE_DZ, 4), knee_forward_deg=dict(KNEE), shoulder_R_ry=round(IDLE["shoulder_R"]["ry"], 3), hammer_low_m=IDLE_HAM),
             walk=dict(loop_frames=WT, stance_frames=ST, ground_speed_1x=V, game_speed_133x=round(V * 4 / 3, 3), knee_contact_deg=KL, knee_absorb_deg=ABS,
                       swing_knee_lift_deg=KB, feet_lateral_offset_m=DX, hips=WH, touchdown_offsets_m={k: round(v, 4) for k, v in SL.items()},
                       hammer_clearance_m=HAM_CLEAR, foot_length_m=FOOT_LEN, hammer_plant_frames=[PLANT0, PLANT1], hammer_plant_ahead_m=HAM_AHEAD,
                       settles=SETTLE, shoulder_tilt_deg=TILT, hammer_height_keys=HH, style="GM 3-beat crutch walk: right foot 0, hammer plants 8-16, left foot 20"),
             smash=dict(keys=[k[0] for k in SMASH_KEYS], rest_frames="0-5 and %d-52" % HIT),
             punch=dict(timing=PH, reach_target_m=PUNCH_REACH, reach_m=PUNCH_GOT, slide_at_hit_m=round(PD, 4), piston_m=SLIDE),
             wan_timing_ref="refs5 (Wan 2.2 14B v05): smash lift ~1.0 s, top 2.0-2.25 s, impact ~3.0 s, recovery 4.0-4.5 s; punch draw-back ~0.75-1.0 s, out ~1.5 s, held",
             ground_px_480={k: ground_px(k) for k in CAMS}, cams=CAMS, frames_rendered=nfr, minutes=round((time.time() - T0) / 60, 2),
             fbx=os.path.basename(OUT_FBX), texture="export/T_KnockerA_rig_v02.png (+ _emit), unchanged")
json.dump(jsafe(stats), open(OUT_STATS, "w"), indent=1); print("DONE", stats["minutes"], "min", flush=True)
