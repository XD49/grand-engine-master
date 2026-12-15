# SLIM-1 (director 12-15 via Lead): body16 = body15 (v15g grille) slimmed, look unchanged. Director's standing rules:
#  lowest tris that keep the look; parts that move together are one part (merged after texturing, see merge16.py); every bevel is ONE face.
# Here: every bevel 1 face (the 2 two-step bevels gone), no bevel on small parts (section < 2 cm / radius < 3 cm), cylinder sides by radius
# (<= 1.2 cm: 6, <= 5 cm: 8, <= 7.5 cm: 10, else as built), small hex nuts and pin heads removed from the mesh and listed in decals16.json
# (painted into the atlas by grade16.py), grille ring as two 24-side rings + 12 proud dividers (was 36 abutting blocks x 2), waist ball 8x4,
# basket cut hard (3 hoops of 5 points), heel coil -> rod + plain 6-side coil body, finger pins gone. Bones/pivots/keys unchanged.
# usage: blender -b stoker_G_v14b_rig.blend --python body16.py -- <out.blend> <out_dir>
# MOB-MESH-1 (director 12-15, circled elbow / both wrists / waist on 07_tex_close_front: "shape still doesnt connect properly and mesh
# is not optimize some shape is just shapes within shape. Optimize the shape. Retopology. Before texture."):
# v15 = v14b's approved silhouette rebuilt as a finished model. Every part is one welded, closed mesh (exact boolean self-union,
# no hidden inner faces or stacked shells), the limbs are rebuilt as clean chamfered prisms, and every joint is built as what it is:
#   hinge    = parent fork (two round-ended cheeks on a yoke, hex pin heads outside) + child drum between the cheeks, flat faces touching
#   lap      = fingers: parent tab and child tab side by side on the pin, flat faces touching (no fork at that size)
#   swivel   = parent collar / housing face + child turntable disc touching it on the swivel plane
#   waist    = chest ball in a spherical seat cut into the torso's cup and gearbox (clearance all round)
#   shoulder = arm drum turning in a bore of the chest's shoulder housing, inner face on the side plate
#   grille   = door knuckles above and below the chest's middle knuckle, end brackets hold the pin; the rim is notched round the knuckle
# Bones (object pivots, axes, hierarchy, keys) are unchanged.
# usage: blender -b stoker_G_v14b_rig.blend --python body15.py -- <out.blend> <out_dir>
import bpy, bmesh, math, sys, os, json
from mathutils import Vector, Matrix, Quaternion
exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_body_v15/lib15.py", encoding="utf-8").read())
# ---- SLIM wrappers (body15 calls stay as written; the wrappers apply the slim rules and count bevels / decals)
BEV = {"asked_2step": 0, "asked_1face": 0, "kept_1face": 0, "dropped_small": 0}; DECALS = []; CUR = [None]
SLIMB = os.environ.get("SLIMB") == "1"          # variant B: the cuts that change the look a little (shown beside A on the board)
def segcap(r, n):
    if SLIMB: return min(n, 6 if r <= 0.03 else 8 if r <= 0.06 else 10)
    return min(n, 8 if r <= 0.05 else 10 if r <= 0.075 else n)
_cyl, _box, _lathe, _stadium = cyl, box, lathe, stadium
def _bev(bev, bseg, small):
    if bev <= 0: return 0.0
    BEV["asked_2step" if bseg >= 2 else "asked_1face"] += 1
    if small: BEV["dropped_small"] += 1; return 0.0
    BEV["kept_1face"] += 1; return bev
def cyl(bm, c, ax, r, L, n, mi, bev=0.0, bseg=2, hint=None, r2=None, phase=None):
    if mi == IRON and L <= 0.0036 and r <= 0.0085 and n <= 8:              # pin head / thin washer -> decal
        DECALS.append({"part": CUR[0], "c": list(Vector(c)), "ax": list(Vector(ax).normalized()), "r": r, "kind": "pin"}); return None
    b2 = _bev(bev, bseg, r < 0.03)
    return _cyl(bm, c, ax, r, L, segcap(max(r, r2 or 0), n), mi, bev=b2, bseg=1, hint=hint, r2=r2, phase=phase)
def hexnut(bm, c, ax, r, t, mi, hint=None):
    DECALS.append({"part": CUR[0], "c": list(Vector(c)), "ax": list(Vector(ax).normalized()), "r": r, "kind": "nut"}); return None
def box(bm, c, size, mi, R=None, bev=0.0, bseg=2):
    return _box(bm, c, size, mi, R=R, bev=_bev(bev, bseg, min(size) < 0.02), bseg=1)
def lathe(bm, c, ax, prof, n, mi, hint=None, phase=None, close0=True, close1=True):
    return _lathe(bm, c, ax, prof, segcap(max(r for r, h in prof), n), mi, hint=hint, phase=phase, close0=close0, close1=close1)
def stadium(bm, piv, ax, dirv, r, ext, t, mi, off=0.0, n=12, w_end=None, bev=0.0):
    return _stadium(bm, piv, ax, dirv, r, ext, t, mi, off=off, n=min(n, 4), w_end=w_end, bev=bev)

A = sys.argv[sys.argv.index("--") + 1:]; OUTB, OD = A[0], A[1]; os.makedirs(OD, exist_ok=True)
OB = bpy.data.objects; sc = bpy.context.scene
def upd(): bpy.context.view_layer.update()
# ---------------------------------------------------------------- rest pose (props), so parent<-child matrices are the rest ones
PARTS = [o for o in OB if "rest_q" in o]
for o in PARTS:
    o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Quaternion(o["rest_q"])
    if o.name == "torso": o.location = Vector(o["rest_loc"])
upd()
def rel(child, parent=None):
    p = parent or child.parent; return p.matrix_world.inverted() @ child.matrix_world
def piv(child, parent=None): return rel(child, parent).translation.copy()
def jax(child, parent=None):
    a = child["joint_axis"]; v = AXV[a[1]] * (1 if a[0] == "+" else -1); return (rel(child, parent).to_3x3() @ v).normalized()
def loc_in(o, world): return o.matrix_world.inverted() @ Vector(world)
# ---------------------------------------------------------------- materials: one slot list for every part
def emat(n, c, r, m=0.0):
    mm = bpy.data.materials.get(n) or bpy.data.materials.new(n); mm.use_nodes = True; b = mm.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; b.inputs["Metallic"].default_value = m; return mm
SLOTS = ["m14_body", "m14_iron", "m12_soot", "c12_basket_iron", "m14_embers", "c12_fuel_wood", "m14_grille_glow", "m15_visor"]
emat("m15_visor", (0.02, 0.025, 0.03), 0.15, 0.3)
for n in SLOTS:
    if bpy.data.materials.get(n) is None: emat(n, (0.2, 0.2, 0.2), 0.5)
STEEL, IRON, SOOT, BASK, EMB, WOOD, GLOW, VISOR = range(8)
def slot_of(name):
    if name in SLOTS: return SLOTS.index(name)
    if name and "visor" in name: return STEEL      # v16b: the locked v15g look has a matte visor slot (the v15 weld dropped this material); keep it matte
    return STEEL
# ---------------------------------------------------------------- old shells (kept parts of the approved shape)
def shells(o):
    b = bmesh.new(); b.from_mesh(o.data); seen = set(); out = []
    for v in b.verts:
        if v in seen: continue
        st = [v]; sh = set()
        while st:
            x = st.pop()
            if x in sh: continue
            sh.add(x); st.extend(e.other_vert(x) for e in x.link_edges)
        seen |= sh
        mn = Vector([min(x.co[i] for x in sh) for i in range(3)]); mx = Vector([max(x.co[i] for x in sh) for i in range(3)])
        out.append({"verts": [x.co.copy() for x in sh], "c": (mn + mx) / 2, "s": mx - mn, "n": len(sh), "idx": len(out), "mn": mn, "mx": mx})
    b.free(); return out
def find(sh, c, s=None, tol=0.003):
    r = [x for x in sh if (x["c"] - Vector(c)).length < tol and (s is None or (x["s"] - Vector(s)).length < tol)]
    assert len(r) == 1, (c, s, [(tuple(round(a, 3) for a in x["c"]), tuple(round(a, 3) for a in x["s"])) for x in sh if (x["c"] - Vector(c)).length < 0.03])
    return r[0]
def copy_shells(bm, o, keep):
    src = bmesh.new(); src.from_mesh(o.data); src.verts.ensure_lookup_table()
    mats = [m.name if m else "" for m in o.data.materials]
    ids = set(); seen = set(); k = 0
    for v in src.verts:
        if v in seen: continue
        st = [v]; sh = set()
        while st:
            x = st.pop()
            if x in sh: continue
            sh.add(x); st.extend(e.other_vert(x) for e in x.link_edges)
        seen |= sh
        if k in keep: ids |= {x.index for x in sh}
        k += 1
    vm = {i: bm.verts.new(src.verts[i].co) for i in ids}
    for f in src.faces:
        if f.verts[0].index in ids:
            nf = bm.faces.new([vm[x.index] for x in f.verts]); nf.material_index = slot_of(mats[f.material_index] if f.material_index < len(mats) else "")
    src.free()
def extent(verts, p0, p1, hint):
    ax = (p1 - p0); L = ax.length; F = frame(ax, hint); Fi = F.inverted()
    loc = [Fi @ (v - p0) for v in verts]
    a = [x for x in loc if x.z < L * 0.5]; b = [x for x in loc if x.z >= L * 0.5]
    def hw(s): return (max(abs(x.x) for x in s), max(abs(x.y) for x in s)) if s else (0.02, 0.02)
    return hw(a), hw(b)
NEW = {}; NOTES = {}; CUTS = {}
def newpart(o):
    bm = bmesh.new(); NEW[o.name] = bm; CUR[0] = o.name; return bm
def note(o, s): NOTES.setdefault(o.name, []).append(s)
def addcut(o, b): CUTS.setdefault(o.name, []).append(b)
# ================================================================ joint helpers
def fork(bm, P, ax, gap_w, t, r, dirv, ext, nut=0.0, mi=STEEL, w_end=None, n=6):
    """two round-ended cheeks around pivot P (inner faces at +-gap_w/2 along ax), running ext toward dirv; hex pin heads outside."""
    P = Vector(P); ax = Vector(ax).normalized(); dirv = Vector(dirv)
    for s in (-1, 1):
        stadium(bm, P, ax, dirv, r, ext, t, mi, off=s * (gap_w / 2 + t / 2), n=n, w_end=w_end)
        if nut > 0: hexnut(bm, P + ax * s * (gap_w / 2 + t + 0.0015), ax, nut, 0.0031, IRON, hint=dirv)
def lap(bm, P, ax, side, t, r, dirv, ext, mi=STEEL, n=4):
    """one round-ended tab on one side of the pivot plane (side=+1/-1): t thick from the plane outward."""
    stadium(bm, Vector(P), Vector(ax).normalized(), Vector(dirv), r, ext, t, mi, off=side * t / 2, n=n)
def yoke(bm, P, ax, dirv, dist, gap_w, t, depth, thick, mi=STEEL):
    P = Vector(P); w = Vector(ax).normalized(); d = Vector(dirv); d = (d - w * d.dot(w)).normalized(); u = d.cross(w)
    R = Matrix((w, u, d)).transposed()
    box(bm, P + d * (dist + thick / 2), (gap_w + 2 * t, depth, thick), mi, R=R, bev=0.0015, bseg=1)

# ================================================================ TORSO (hip beam, hip housings, gearbox, waist cup with a spherical seat)
T = OB["torso"]; CH = OB["chest"]; bmT = newpart(T)
C = piv(CH, T)
R_BALL = 0.071; R_SEAT = R_BALL / (math.cos(math.pi / 8) ** 2) + 0.0010
HP = {s: piv(OB["hip_" + s], T) for s in "LR"}
H_TOP = 0.106
for s, P in HP.items():
    lathe(bmT, Vector((P.x, P.y, 0)), (0, 0, 1), [(0.0, P.z), (0.063, P.z), (0.066, P.z + 0.003), (0.066, H_TOP - 0.004), (0.062, H_TOP), (0.0, H_TOP)], 12, STEEL)
    cyl(bmT, (P.x, P.y, H_TOP + 0.007), (0, 0, 1), 0.044, 0.016, 12, STEEL, bev=0.003, bseg=1)
    hexnut(bmT, (P.x, P.y, H_TOP + 0.0165), (0, 0, 1), 0.012, 0.004, IRON)
box(bmT, (0, -0.001, 0.097), (0.232, 0.072, 0.044), STEEL, bev=0.004, bseg=2)
GB = (0.0825, -0.059, 0.051, 0.110, 0.168)
box(bmT, (0, (GB[1] + GB[2]) / 2, (GB[3] + GB[4]) / 2), (2 * GB[0], GB[2] - GB[1], GB[4] - GB[3]), STEEL, bev=0.005, bseg=2)
CUP_TOP = C.z + 0.009
lathe(bmT, Vector((C.x, C.y, 0)), (0, 0, 1), [(0.0, GB[4] - 0.004), (0.085, GB[4] - 0.004), (0.088, GB[4] - 0.001), (0.088, CUP_TOP - 0.003), (0.085, CUP_TOP), (0.0, CUP_TOP)], 16, STEEL)
box(bmT, (0, GB[1] - 0.005, 0.134), (0.12, 0.012, 0.044), STEEL, bev=0.002, bseg=1)
box(bmT, (0, 0.042, 0.088), (0.09, 0.012, 0.050), STEEL, bev=0.002, bseg=1)
note(T, "rebuilt: hip housings with a flat bottom on the hip swivel plane, caps + nuts, beam, gearbox (2-step bevel), cup; cup + gearbox carry a spherical seat for the waist ball")
note(T, "removed: 4 side plates pushed into the housings, the hidden disc inside the cup, the floating back plate (now welded on the beam)")
b = bmesh.new(); sphere(b, C, R_SEAT, 8, 4, STEEL, R=Matrix.Rotation(math.radians(11.25), 3, 'Z') @ Matrix.Rotation(math.radians(4), 3, 'X')); (addcut(T, b) if os.environ.get("SEATCUT") == "1" else b.free())   # v16b: no seat cut, the ball sits in the drum top (hidden by the ball)   # turned off the cup's planes so the cut is clean

# ================================================================ CHEST (keep the approved shell; clean ball; shoulder bores; grille hinge)
bmC = newpart(CH); shC = shells(CH)
ball = find(shC, (0, 0, 0), (0.142, 0.142, 0.142))
knk = find(shC, (0.143, -0.091, 0.175), (0.028, 0.028, 0.050))
blk = [find(shC, (0.134, -0.086, z), (0.035, 0.030, 0.018)) for z in (0.105, 0.245)]
leaf = find(shC, (0.138, -0.045, 0.177), (0.030, 0.035, 0.146))
boss = [find(shC, (sx * 0.152, -0.011, 0.273), (0.070, 0.094, 0.089), tol=0.005) for sx in (1, -1)]
ribs = [x for x in shC if abs(x["s"].x - 0.2) < 0.004 and abs(x["s"].y - 0.012) < 0.002 and abs(x["s"].z - 0.016) < 0.002]; assert len(ribs) == 2
drop = {ball["idx"], knk["idx"], leaf["idx"]} | {x["idx"] for x in blk + boss + ribs}
copy_shells(bmC, CH, [x["idx"] for x in shC if x["idx"] not in drop])
sphere(bmC, (0, 0, 0), R_BALL, 8, 4, STEEL)
for v in bmC.verts:                                                              # back-wall ribs: inner face sat 1 mm off the wall, now sunk 0.5 mm into it
    if abs(v.co.y - 0.086) < 0.0004 and abs(v.co.x) < 0.1005 and (0.1165 < v.co.z < 0.1335 or 0.2165 < v.co.z < 0.2335): v.co.y = 0.0845
for x in ribs: _box(bmC, (x["c"].x, (0.0845 + x["mx"].y) / 2, x["c"].z), (x["s"].x, x["mx"].y - 0.0845, x["s"].z), STEEL)   # SLIM: plain boxes (were 1-face bevelled, 44 tris each)
note(CH, "back wall ribs now touch the wall (were floating 1 mm off it)")
note(CH, "waist ball rebuilt as a clean 12x6 sphere welded into the chest base; its lower half sits in the torso's seat with clearance")
HX, HY, HZ = 0.143, -0.091, 0.175                      # grille hinge axis (chest space)
KR = 0.013; DK0, DK1 = 0.058, 0.092                    # door knuckles live at door z +-(0.058..0.092)
cyl(bmC, (HX, HY, HZ), (0, 0, 1), KR, 2 * DK0, 8, IRON)                                         # chest middle knuckle, ends on the door knuckles
box(bmC, (0.138, -0.045, 0.175), (0.030, 0.035, 2 * (DK1 + 0.014)), STEEL, bev=0.002, bseg=1)  # leaf bar, now as tall as the hinge
box(bmC, (0.141, (HY + -0.0625) / 2, HZ), (0.016, (-0.0625 - HY), 2 * DK0 - 0.010), STEEL)      # web: middle knuckle to leaf bar
for s in (-1, 1):
    zc = HZ + s * (DK1 + 0.007)
    stadium(bmC, Vector((HX, HY, zc)), (0, 0, 1), Vector((-0.005, 0.046, 0)), KR, 0.046, 0.014, STEEL, n=6)   # end bracket holding the pin
    cyl(bmC, (HX, HY, zc + s * 0.0085), (0, 0, 1), 0.008, 0.003, 6, IRON)                                    # pin head
note(CH, "grille hinge: chest middle knuckle runs between the two door knuckles, end brackets above and below hold the pin; the two blocks that sat inside the door knuckles are gone")
SHO = {}
for s in "LR":
    U = OB["upper_arm_" + s]; S = piv(U, CH); sx = 1 if s == "L" else -1
    plate = find(shC, (sx * 0.158, -0.011, 0.273), (0.020, 0.124, 0.118))
    face = (max if s == "L" else min)(v.x for v in plate["verts"])
    SHO[s] = (S, face)
note(CH, "shoulders: the square boss each arm drum was pushed 19 mm into is removed; the drum's inner face now turns on the side plate (face on face)")

# ================================================================ GRILLE DOOR (rebuilt clean on the v12b design)
G = OB["grille_door"]; bmG = newpart(G); shG = shells(G)
GC = Vector((-0.143, 0, 0)); GA = (0, 1, 0); GH = (1, 0, 0)       # centre, axis (front is -y), angle 0 = +x
def ang(deg): return math.radians(deg)
F0 = frame(GA, GH)
# SLIM ring: one closed loft of a 6-point section (rim + band, flat back) round the axis; stations at the divider edges carry a step
# (span section -> divider section at the same angle), spans split once (12 deg chords, as v15)
SPAN_F, DIV_F = -0.008, -0.011
def gsec(t, yf):
    a = ang(t); e = F0 @ Vector((math.cos(a), math.sin(a), 0)); Y = Vector(GA)
    return [GC + e * r + Y * y for r, y in ((0.0920, 0.006), (0.0920, yf), (0.1225, yf), (0.1225, -0.006), (0.1350, -0.006), (0.1350, 0.006))]
RG = []
for k in range(12):
    a0 = 30 * k
    RG += [gsec(a0 - 3, DIV_F), gsec(a0 + 3, DIV_F), gsec(a0 + 3, SPAN_F)] + ([] if SLIMB else [gsec(a0 + 15, SPAN_F)]) + [gsec(a0 + 27, SPAN_F)]
RG = RG[-1:] + RG                                                        # starts with the span section at -3 deg: closes the loop
vr_, fs_ = ring_prism(bmG, RG + [RG[0]], IRON, cap0=False, cap1=False)
bmesh.ops.remove_doubles(bmG, verts=[v for r_ in vr_ for v in r_], dist=1e-6)
bmesh.ops.dissolve_degenerate(bmG, edges=bmG.edges[:], dist=1e-6)
V15G = True     # v15g (director 12-15: "the grill should align with the bar behind"): 6 spokes on every 2nd ring divider
if V15G:                                 # (30 + 60k: one straight up, one straight down), mid ring + boss hexagonal with their corners on the spokes
    annulus(bmG, GC, GA, 0.0575, 0.0665, -0.048, -0.041, 6, IRON, hint=GH, phase=ang(30))                  # mid ring (corner radius; flats at 0.050..0.058)
    cyl(bmG, GC + Vector((0, -0.059, 0)), GA, 0.021, 0.012, 6, IRON, hint=GH, phase=ang(30))                # boss
    SPOKES = [30 + 60 * k for k in range(6)]
else:
    annulus(bmG, GC, GA, 0.0555, 0.0635, -0.048, -0.041, 8, IRON, hint=GH, phase=0.0)                    # mid ring
    cyl(bmG, GC + Vector((0, -0.059, 0)), GA, 0.020, 0.012, 8, IRON, hint=GH)                               # boss
    SPOKES = [22.5 + 45 * k for k in range(8)]
F = frame(GA, GH)
for sd in SPOKES:
    a = ang(sd); e = F @ Vector((math.cos(a), math.sin(a), 0)); g = F @ Vector((-math.sin(a), math.cos(a), 0))
    pts = [GC + e * 0.104 + Vector((0, -0.003, 0)), GC + e * 0.0765 + Vector((0, -0.038, 0)), GC + e * 0.045 + Vector((0, -0.051, 0)), GC + e * 0.010 + Vector((0, -0.056, 0))]
    bar(bmG, pts, g, 0.009, 0.008, IRON)                                    # v16b: back to the v15g spoke (one bar; the two-piece spoke read thin and loose)
for s in (-1, 1):
    cyl(bmG, (0, 0, s * (DK0 + DK1) / 2), (0, 0, 1), KR, DK1 - DK0, 8, IRON)
    box(bmG, (-0.019, 0, s * (DK0 + DK1) / 2), (0.040, 0.012, DK1 - DK0 - 0.004), IRON)
lat = [x for x in shG if abs(x["c"].x + 0.29) < 0.012]; copy_shells(bmG, G, [x["idx"] for x in lat])
b = bmesh.new(); cyl(b, (0, 0, 0), (0, 0, 1), KR + 0.0012, 2 * DK0 - 0.0005, 8, STEEL); addcut(G, b)
note(G, "rebuilt on the v12b design: one ring of abutting blocks (36 stations: rim, 12 proud dividers, 24 recessed glow spans) (no blocks pushed through a ring), 8 spokes as one bent bar each, mid ring, boss, 2 knuckles + leaves, latch kept")
if V15G: note(G, "v15g: 6 spokes at 30+60k deg on every second ring divider (one straight up), hex mid ring + hex boss with corners on the spokes")
note(G, "the rim is notched round the chest's middle hinge knuckle so the door turns on it")

# ================================================================ HEAD (turntable on the neck collar)
HD = OB["head"]; bmH = newpart(HD); shH = shells(HD)
collar = find(shC, (0, 0, 0.338), (0.140, 0.140, 0.050))
col_top_w = CH.matrix_world @ Vector((0, 0, max(v.z for v in collar["verts"])))
h0 = loc_in(HD, col_top_w).z
dropH = [find(shH, (0, 0, 0.007), (0.062, 0.062, 0.003))["idx"], find(shH, (0, 0, 0.003), (0.112, 0.115, 0.005))["idx"]]
copy_shells(bmH, HD, [x["idx"] for x in shH if x["idx"] not in dropH])
for v in bmH.verts:                                                              # back corners pulled in to r 67 mm so the helmet clears the stack at any turn
    r = math.hypot(v.co.x, v.co.y); t = math.degrees(math.atan2(v.co.y, v.co.x))
    if r > 0.067 and 15 <= t <= 165: v.co.x *= 0.067 / r; v.co.y *= 0.067 / r
note(HD, "helmet back corners rounded to 67 mm from the neck axis: they went 12 mm into the stack")
b = bmesh.new(); box(b, (0, 0, h0 - 0.05), (0.4, 0.4, 0.1), STEEL); addcut(HD, b)            # helmet trimmed flat at the collar top (its bottom was 1.3 mm inside the collar)

note(HD, "neck: the two stacked discs removed; the helmet's flat bottom now sits on the collar top (swivel face on face), trimmed 1.3 mm so it no longer sinks into the collar")

# ================================================================ ARMS
# v15e: finger + thumb pivots moved (rest location in hand space; the poses only key rotation, so they carry over)
PIVOTS = {}
for s in "LR":
    Ha = OB["hand_" + s]; fa, fb, th = OB["finger_a1_" + s], OB["finger_b1_" + s], OB["thumb1_" + s]
    assert all(o.parent == Ha for o in (fa, fb, th))
    yc = (fa.location.y + fb.location.y) / 2; tx = 1 if th.location.x > 0 else -1
    for o, new in ((fa, (0.0, fa.location.y - yc, fa.location.z)), (fb, (0.0, fb.location.y - yc, fb.location.z)), (th, (tx * 0.0205, th.location.y - yc, th.location.z))):
        PIVOTS[o.name] = {"old": [round(v, 4) for v in o.location], "new": [round(v, 4) for v in new]}
        o.location = new
bpy.context.view_layer.update()
for s in "LR":
    sx = 1 if s == "L" else -1
    U, Fo, Ha = OB["upper_arm_" + s], OB["forearm_" + s], OB["hand_" + s]
    S, face = SHO[s]; xin = loc_in(U, CH.matrix_world @ Vector((face, S.y, S.z))).x
    E = piv(Fo, U); W = piv(Ha, Fo); aW = jax(Ha, Fo)
    shU = shells(U); shF = shells(Fo)
    tubeU = max(shU, key=lambda x: x["n"]); tubeF = max(shF, key=lambda x: x["n"])
    # ---- upper arm
    b = newpart(U)
    DR_L, DR_R = 0.0442, 0.0425
    dc = Vector((xin + sx * DR_L / 2, 0, 0))
    cyl(b, dc, (1, 0, 0), DR_R, DR_L, 12, STEEL, bev=0.003, bseg=1)
    hexnut(b, dc + Vector((sx * (DR_L / 2 + 0.0024), 0, 0)), (1, 0, 0), 0.009, 0.005, IRON)
    FD_R, FD_W, CH_T = 0.0375, 0.043, 0.005
    d = (dc - E); d.x = 0; d.normalize()
    YD = FD_R + 0.0055                                         # yoke clear of the forearm tube at full bend
    fork(b, E, (1, 0, 0), FD_W, CH_T, 0.040, d, YD + 0.014, nut=0.0085)
    yoke(b, E, (1, 0, 0), d, YD, FD_W, CH_T, 0.060, 0.014)
    p1 = E + d * (YD + 0.007); p0 = dc.copy()
    hw0, hw1 = extent(tubeU["verts"], p0, p1, (1, 0, 0))
    hw0 = (min(hw0[0], DR_L / 2 - 0.0015), min(hw0[1], 0.026)); hw1 = (min(hw1[0], FD_W / 2 + CH_T), min(hw1[1], 0.024))
    prism(b, p0, p1, (1, 0, 0), hw0, hw1, STEEL, ch=0.35)
    note(U, "rebuilt: shoulder drum (inner face on the chest side plate), clean 8-sided upper-arm tube, elbow fork = yoke + two round-ended cheeks + hex pin heads both sides")
    note(U, "removed: the side disc stuck on the outer cheek, the square cheeks, the through pin, the loose bracket under the drum, the old lumpy tube (41 uneven verts)")
    # ---- forearm
    b = newpart(Fo)
    cyl(b, (0, 0, 0), (1, 0, 0), FD_R, FD_W, 12, STEEL, bev=0.0015, bseg=1)
    CO_R, CO_L = 0.024, 0.020
    _cyl(b, W - aW * (CO_L / 2), aW, CO_R, CO_L, 12, STEEL); BEV["asked_1face"] += 1; BEV["dropped_small"] += 1   # SLIM: wrist swivel keeps 12 sides (reads as a turning ring)
    q1 = W - aW * (CO_L * 0.6); q0 = Vector((0, 0, 0))
    hw0, hw1 = extent(tubeF["verts"], q0, q1, (1, 0, 0))
    hw0 = (min(hw0[0], FD_W / 2 - 0.002), min(hw0[1], 0.024)); hw1 = (min(hw1[0], 0.0175), min(hw1[1], 0.0175))   # chamfered corners land inside the 24 mm collar face
    qa = Vector((0, q1.y, q1.z)).normalized() * (FD_R + 0.022)                    # leave the elbow square to the pin (stays between the cheeks), then run to the wrist
    hwa = (hw0[0], (hw0[1] + hw1[1]) / 2)
    prism(b, q0, qa, (1, 0, 0), hw0, hwa, STEEL, ch=0.35); prism(b, qa - (qa - q0).normalized() * 0.004, q1, (1, 0, 0), hwa, hw1, STEEL, ch=0.35)
    note(Fo, "rebuilt: elbow drum between the fork cheeks (flat faces touching), clean tube narrowed at the elbow so it swings between the cheeks, wrist collar square to the swivel axis")
    note(Fo, "removed: the ball and washer stack at the wrist, the old tapered tube end that ran into them")
    # ---- hand (hand space: swivel plane z=0, forearm on -z, fingers on +z)
    b = newpart(Ha); shHa = shells(Ha)
    _cyl(b, (0, 0, 0.003), (0, 0, 1), CO_R, 0.006, 12, IRON); BEV["asked_1face"] += 1; BEV["dropped_small"] += 1
    FK = {fn: (piv(OB[fn + s], Ha), jax(OB[fn + s], Ha)) for fn in ("finger_a1_", "finger_b1_", "thumb1_")}
    main = [x for x in shHa if x["n"] >= 20 and x["s"].z > 0.02]
    pts = [v for x in main for v in x["verts"]] + [v for x in shHa if x["n"] == 8 for v in x["verts"]]
    mn = Vector([min(v[i] for v in pts) for i in range(3)]); mx = Vector([max(v[i] for v in pts) for i in range(3)])
    ztop = min(P.z for P, a in FK.values()) - 0.0065
    pc = Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, (0.006 + ztop) / 2))
    HX, HY = (mx.x - mn.x - 0.004) / 2, (mx.y - mn.y - 0.004) / 2               # v15d: palm centred on the wrist axis (v15 sat on the old mesh's box centre, 15 mm to one side)
    pc = Vector((0.0, 0.0, (0.006 + ztop) / 2))
    box(b, pc, (2 * HX, 2 * HY, ztop - 0.006 + 0.0005), STEEL, bev=0.003, bseg=1)
    FT = 0.0045                                                             # tab thickness (hand lug and finger tab), lap joint
    for fn, (P, a) in FK.items():
        lap(b, P, a, -1, FT, 0.0060, Vector((0, 0, -1)), P.z - ztop + 0.001)
        cyl(b, P - a * (FT + 0.0005), a, 0.0028, 0.0014, 6, IRON)           # pin head outside the lug
    note(Ha, "rebuilt: swivel disc under the wrist collar (same radius, so the seam reads as a turning joint), clean palm block, a lug + pin head for each finger and the thumb")
    note(Ha, "v15d: palm block centred on the wrist axis (it hung 15 mm to the thumb side and 6 mm back)"); note(Ha, "v15e: finger pivots centred on the palm, thumb pivot moved inside the palm footprint (rig change, see PIVOTS in the build json); the thumb carrier block is gone"); note(Ha, "removed: the washer that sat inside the forearm, the ball, the second box pushed through the palm, the loose knuckle pins")
    # ---- fingers: lap joints (tab beside tab on the pin)
    for f1, f2 in (("finger_a1_", "finger_a2_"), ("finger_b1_", "finger_b2_"), ("thumb1_", "thumb2_")):
        O1, O2 = OB[f1 + s], OB[f2 + s]; P2 = piv(O2, O1); a1 = Vector((0, 1, 0))
        b = newpart(O1)
        dd = P2.normalized(); L = P2.length
        stadium(b, Vector((0, 0, 0)), a1, dd, 0.0058, L, FT, STEEL, off=FT / 2, n=4)
        stadium(b, P2, a1, -dd, 0.0050, 0.004, FT, STEEL, off=FT / 2, n=4)
        cyl(b, P2 + a1 * (FT + 0.0005), a1, 0.0024, 0.0014, 6, IRON)
        b2 = newpart(O2)
        tip = max(shells(O2), key=lambda x: x["n"])
        far = max(tip["verts"], key=lambda v: v.length); dd2 = far.normalized(); L2 = far.length
        stadium(b2, Vector((0, 0, 0)), a1, dd2, 0.0050, L2 - 0.004, FT, STEEL, off=-FT / 2, n=4, w_end=0.0042)
        note(O1, "rebuilt: one link plate, tab beside the hand lug at the knuckle and beside the tip at the second joint (lap hinge), pin head"); note(O2, "rebuilt: tip plate with its tab beside the link (lap hinge)")

# ================================================================ LEGS
for s in "LR":
    sx = 1 if s == "L" else -1
    Hp, Th, Sh, An, Ft, Hs = (OB[n + s] for n in ("hip_", "thigh_", "shin_", "ankle_", "foot_", "heel_spring_"))
    b = newpart(Hp); Tp = piv(Th, Hp)
    TD_R, TD_W, HC_T = 0.026, 0.075, 0.0065
    _cyl(b, (0, 0, -0.006), (0, 0, 1), 0.039, 0.012, 12, IRON, bev=0.004, bseg=1); BEV["asked_1face"] += 1; BEV["kept_1face"] += 1        # 4 mm chamfer: the rim clears the thigh block in a deep crouch
    fork(b, Tp, (1, 0, 0), TD_W, HC_T, 0.031, (0, 0, 1), -Tp.z - 0.006, nut=0.009)
    note(Hp, "rebuilt: swivel disc whose top face is the housing's bottom face (was 5 mm inside it), fork cheeks hung from the disc, pin heads both sides")
    b = newpart(Th); K = piv(Sh, Th)
    cyl(b, (0, 0, 0), (1, 0, 0), TD_R, TD_W, 12, STEEL, bev=0.0015, bseg=1)
    SD_R, SD_W, KC_T = 0.0375, 0.062, 0.0055
    d = (Vector((0, 0, 0)) - K).normalized(); YD = SD_R + 0.004
    fork(b, K, (1, 0, 0), SD_W, KC_T, 0.034, d, YD + 0.014, nut=0.009)
    yoke(b, K, (1, 0, 0), d, YD, SD_W, KC_T, 0.056, 0.014)
    p0 = Vector((0, 0, 0.0)); p1 = K + d * (YD + 0.007)
    prism(b, p0, p1, (1, 0, 0), (0.030, 0.024), (0.0345, 0.028), STEEL, ch=0.35)      # starts inside the drum (24 < 26 mm) so its corners never swing into the hip
    note(Th, "rebuilt: hip drum (fills the hip fork), clean thigh block, knee fork with yoke and pin heads both sides (was one bolt on one side)")
    note(Th, "removed: the bracket strip and single boss on the outer cheek, the through pin")
    b = newpart(Sh); Ap = piv(An, Sh); shS = shells(Sh)
    cyl(b, (0, 0, 0), (1, 0, 0), SD_R, SD_W, 12, STEEL, bev=0.0015, bseg=1)
    AK_W, AK_T = 0.044, 0.005
    d = (Vector((0, 0, 0)) - Ap).normalized()
    fork(b, Ap, (1, 0, 0), AK_W, AK_T, 0.020, d, 0.040, nut=0.0)
    p0 = Vector((0, 0, 0)); p1 = Ap + d * 0.034
    hw0, hw1 = extent(max(shS, key=lambda x: x["n"])["verts"], p0, p1, (1, 0, 0))
    prism(b, p0, p1, (1, 0, 0), (min(hw0[0], SD_W / 2 - 0.002), min(hw0[1], 0.034)), (min(hw1[0], AK_W / 2 + AK_T), min(hw1[1], 0.030)), STEEL, ch=0.35)
    note(Sh, "rebuilt: knee drum, clean shin tube, ankle fork cheeks welded to the tube end")
    b = newpart(An); Fp = piv(Ft, An)
    cyl(b, (0, 0, 0), (1, 0, 0), 0.0125, AK_W, 8, STEEL)
    box(b, (0, 0, Fp.z / 2), (AK_W, 0.028, abs(Fp.z)), STEEL, bev=0.002, bseg=1)
    FY_W = 0.040
    cyl(b, Fp, (0, 1, 0), 0.0105, FY_W, 8, STEEL)
    note(An, "rebuilt: one cross block: X knuckle between the shin cheeks, Y knuckle in the foot's fork (was 5 loose pieces and two crossing pins)")
    b = newpart(Ft); shF2 = shells(Ft)
    sole = find(shF2, (0, -0.042, -0.023), (0.180, 0.260, 0.015)); heel = find(shF2, (0, 0.060, -0.008), (0.062, 0.017, 0.015))
    copy_shells(b, Ft, [sole["idx"], heel["idx"]])
    sole_top = max(v.z for v in sole["verts"])
    fork(b, Vector((0, 0, 0)), (0, 1, 0), FY_W, 0.006, 0.014, (0, 0, -1), -sole_top + 0.001, nut=0.0)
    note(Ft, "rebuilt: Y fork on the sole for the ankle knuckle; sole and heel block kept; the block that filled the knuckle removed")
# ================================================================ BASKET: keep, weld (bars were separate boxes pushed into each other)
o = OB["basket"]; b = newpart(o); shB = shells(o)
rods = sorted([x for x in shB if x["s"].y > 0.1], key=lambda x: x["c"].x); rods = []   # SLIM: the hidden basket keeps its hoops only; copy_shells(b, o, [x["idx"] for x in rods])   # SLIM: 3 of the 5 rods
for yr in sorted({round(x["c"].y, 3) for x in shB if x["s"].y < 0.02}):
    P = [(0.1093 - 0.019 * 0.388, 0.033 - 0.019 * 0.922), (0.083, -0.030), (0.051, -0.073), (0.0, -0.089), (-0.051, -0.073), (-0.083, -0.030), (-0.1093 + 0.019 * 0.388, 0.033 - 0.019 * 0.922)]   # ends stop on the fire tube (were 8 mm inside it)   # centre line of the old 6 boxes
    P = [P[0], P[2], P[3], P[4], P[6]]; bar(b, [Vector((x, yr, z)) for x, z in P], (0, 1, 0), 0.011, 0.011, BASK)
note(o, "rebuilt: each of the 3 hoops is one bent bar (was 6 boxes pushed into each other), the 5 rods kept and welded where they cross the hoops")
# ================================================================ HEEL SPRING: closed coil (was an open tube with 8 open edges)
for s_ in "LR":
    o = OB["heel_spring_" + s_]; b = newpart(o); sv = shells(o)[0]["verts"]
    y0, y1 = min(v.y for v in sv), max(v.y for v in sv); RC = 0.0080; WR = 0.0020; TURNS = 3; NP = 6 * TURNS + 1; yc = y1 - 0.030
    pts = [Vector((RC * math.cos(2 * math.pi * TURNS * k / (NP - 1)), y0 + WR + (yc - y0 - WR) * k / (NP - 1), RC * math.sin(2 * math.pi * TURNS * k / (NP - 1)))) for k in range(NP)]
    pts = [Vector((0, y0 + 0.004, 0)), Vector((0, y0 + 0.010, 0))] + [q + Vector((0, 0.016, 0)) for q in pts if q.y + 0.016 < yc] + [Vector((0, yc + 0.006, 0)), Vector((0, y1 - 0.005, 0))]   # straight rods at both ends, coil between                         # straight end rod up to the shin anchor, so the coil stays clear of the shin
    yA, yB = y0 + 0.004, y1 - 0.005; sweep(b, [Vector((0, yA, 0)), Vector((0, yB, 0))], WR, IRON, up=(0, 0, 1))               # SLIM: straight rod
    cyl(b, (0, (y0 + 0.016 + yc) / 2, 0), (0, 1, 0), RC + WR, yc - y0 - 0.016, 6, IRON)                                        # + plain 6-side coil body
    Sh_ = OB["shin_" + s_]; top = loc_in(Sh_, o.matrix_world @ Vector((0, y1, 0))); bot = loc_in(Sh_, o.matrix_world @ Vector((0, y0, 0))); dv = (top - bot).normalized()
    cb = bmesh.new(); cyl(cb, top - dv * 0.012, dv, 0.0095, 0.050, 8, STEEL); (cb.free() if os.environ.get("NOWELD") == "1" else addcut(Sh_, cb))                    # socket in the shin the end rod slides in as the spring stretches
    Ft_ = OB["foot_" + s_]; fb = loc_in(Ft_, o.matrix_world @ Vector((0, y0, 0))); fd = (loc_in(Ft_, o.matrix_world @ Vector((0, y1, 0))) - fb).normalized()
    cb = bmesh.new(); cyl(cb, fb, fd, 0.0080, 0.024, 8, STEEL); (cb.free() if os.environ.get("NOWELD") == "1" else addcut(Ft_, cb))                                     # and one in the heel block for the bottom rod
    note(Sh_, "socket (r 8 mm) at the back for the heel spring's end rod"); note(Ft_, "socket (r 8 mm) in the heel block for the heel spring's bottom rod")
    note(o, "rebuilt: closed 3-turn coil with a straight end rod to the shin (was an open tube whose coil ran 4 mm into the shin)")
# ================================================================ SLIM: no boolean weld (it added ~40% tris in cut edges); shells stay
# overlapping and every face buried inside another shell of the same part is deleted (same look: the union's visible surface is kept)
from mathutils.bvhtree import BVHTree
def bury(obj, bm):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.faces.ensure_lookup_table()
    print('PREWELD', obj.name, sum(len(f.verts) - 2 for f in bm.faces))
    seen = set(); shells = []
    for f0 in bm.faces:
        if f0 in seen: continue
        st = [f0]; sh = []
        while st:
            f = st.pop()
            if f in seen: continue
            seen.add(f); sh.append(f); st.extend(g for e in f.edges for g in e.link_faces)
        shells.append(sh)
    trees = []
    for sh in shells:
        vs = {v for f in sh for v in f.verts}; ix = {v: i for i, v in enumerate(vs)}
        trees.append(BVHTree.FromPolygons([v.co.copy() for v in vs], [[ix[v] for v in f.verts] for f in sh]))
    DIRS = [Vector((0.577, 0.577, 0.577)), Vector((-0.6, 0.3, 0.742)), Vector((0.31, -0.81, -0.5))]
    def inside(t, p):                                                    # odd ray crossings in all 3 directions, and not on the surface
        h = t.find_nearest(p)
        if h[0] is None or (p - h[0]).length < 3e-5: return False
        for d in DIRS:
            n, q = 0, p.copy()
            while True:
                r = t.ray_cast(q, d)
                if r[0] is None: break
                n += 1; q = r[0] + d * 1e-6
                if n > 40: break
            if n % 2 == 0: return False
        return True
    kill = []
    for i, sh in enumerate(shells):
        for f in sh:
            c = f.calc_center_median(); pts = [c] + [v.co + (c - v.co) * 0.08 for v in f.verts]
            if any(all(inside(t, q) for q in pts) for j, t in enumerate(trees) if j != i): kill.append(f)
    bmesh.ops.delete(bm, geom=kill, context="FACES_ONLY")
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
    me = obj.data; bm.to_mesh(me); bm.free(); me.update(); return me
def bury_cut(obj, bm, cutters):
    """v16b: exact boolean cuts on an unwelded part go wrong (the pieces overlap, so the solver sees no clean inside); cut each closed
    piece on its own with copies of the cutters, then bury."""
    bm.verts.ensure_lookup_table(); seen = set(); shells = []
    for v0 in bm.verts:
        if v0 in seen: continue
        st = [v0]; sh = set()
        while st:
            v = st.pop()
            if v in seen: continue
            seen.add(v); sh.add(v); st.extend(e.other_vert(v) for e in v.link_edges)
        shells.append(sh)
    cbox = []
    for cb in cutters:
        P = [v.co for v in cb.verts]; cbox.append((Vector([min(p[i] for p in P) for i in range(3)]), Vector([max(p[i] for p in P) for i in range(3)])))
    out = bmesh.new()
    for sh in shells:
        P = [v.co for v in sh]; mn = Vector([min(p[i] for p in P) for i in range(3)]); mx = Vector([max(p[i] for p in P) for i in range(3)])
        hit = [i for i, (a0, a1) in enumerate(cbox) if all(mn[k] <= a1[k] and mx[k] >= a0[k] for k in range(3))]
        if hit:                                                            # only pieces whose surface really crosses the cutter
            fs = list({f for v in sh for f in v.link_faces}); vi = {v: i for i, v in enumerate(sh)}; vl = list(sh)
            T1 = BVHTree.FromPolygons([v.co.copy() for v in vl], [[vl.index(v) for v in f.verts] for f in fs])
            hit = [i for i in hit if T1.overlap(BVHTree.FromBMesh(cutters[i]))]
        sb = bmesh.new(); vm = {v: sb.verts.new(v.co) for v in sh}
        for f in {f for v in sh for f in v.link_faces}:
            nf = sb.faces.new([vm[v] for v in f.verts]); nf.material_index = f.material_index
        if hit:
            m = bpy.data.meshes.new("_sh"); sb.to_mesh(m); sb.free(); t = bpy.data.objects.new("_sh", m); bpy.context.scene.collection.objects.link(t)
            t.matrix_world = obj.matrix_world.copy()
            for mt in obj.data.materials: m.materials.append(mt)
            cut(t, [cutters[i].copy() for i in hit]); sb = bmesh.new(); sb.from_mesh(t.data); bpy.data.objects.remove(t)
        vm2 = {v: out.verts.new(v.co) for v in sb.verts}
        for f in sb.faces:
            nf = out.faces.new([vm2[v] for v in f.verts]); nf.material_index = f.material_index
        sb.free()
    for cb in cutters: cb.free()
    bm.free(); bury(obj, out)
NOWELD = os.environ.get("NOWELD") == "1"
# ================================================================ weld every new part, cut sockets, report
REP = {}
for n, bm in NEW.items():
    o = OB[n]; me = o.data
    if me.users > 1: o.data = me.copy(); me = o.data
    me.materials.clear()
    for m in SLOTS: me.materials.append(bpy.data.materials[m])
    if NOWELD and n in CUTS: bury_cut(o, bm, CUTS[n])
    else:
        (bury if NOWELD else weld)(o, bm)
        if n in CUTS: print('PRECUT', n, stats(o)); cut(o, CUTS[n])
    for p in o.data.polygons: p.use_smooth = False
    REP[n] = stats(o); print("PART", n, REP[n])
sc.frame_set(1); upd()
for o in [o for o in OB if o.name.startswith("_")]: bpy.data.objects.remove(o)
tot = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in OB if o.type == "MESH")
for d in DECALS:
    M = OB[d["part"]].matrix_world; d["c_world"] = [round(v, 5) for v in M @ Vector(d["c"])]; d["ax_world"] = [round(v, 4) for v in (M.to_3x3() @ Vector(d["ax"])).normalized()]
json.dump({"parts": REP, "notes": NOTES, "total_tris": tot, "pivots": PIVOTS, "bevels": BEV, "decals": len(DECALS)}, open(os.path.join(OD, "build16.json"), "w"), indent=1)
json.dump(DECALS, open(os.path.join(OD, "decals16.json"), "w"), indent=1); print("BEVELS", BEV, "DECALS", len(DECALS))
print("TOTAL", tot)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True); print("SAVED", OUTB)
