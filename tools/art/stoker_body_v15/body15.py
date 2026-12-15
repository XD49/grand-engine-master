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
    if name and "visor" in name: return VISOR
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
def extent2(verts, p0, p1, hint, cuts=(0.0, 0.5, 1.0)):
    """per slab along p0->p1: (centre offset u, v), (half width u, v) of the verts, in frame(p1-p0, hint)."""
    ax = (p1 - p0); L = ax.length; F = frame(ax, hint); Fi = F.inverted(); loc = [Fi @ (v - p0) for v in verts]; out = []
    for c0, c1 in zip(cuts[:-1], cuts[1:]):
        s = [x for x in loc if c0 * L <= x.z <= c1 * L] or loc
        lo = [min(x[i] for x in s) for i in (0, 1)]; hi = [max(x[i] for x in s) for i in (0, 1)]
        out.append(((lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (hi[0] - lo[0]) / 2, (hi[1] - lo[1]) / 2))
    return F, out
NEW = {}; NOTES = {}; CUTS = {}; POST = {}
def newpart(o):
    bm = bmesh.new(); NEW[o.name] = bm; return bm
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
R_BALL = 0.071; R_SEAT = R_BALL / (math.cos(math.pi / 12) ** 2) + 0.0010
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
box(bmT, (0, 0.048, 0.075), (0.09, 0.028, 0.060), STEEL, bev=0.002, bseg=1)   # v15c: back plate back at the v14b height and depth
note(T, "v15c: back plate back at the v14b height and depth (v15 had raised it 18 mm)")
note(T, "rebuilt: hip housings with a flat bottom on the hip swivel plane, caps + nuts, beam, gearbox (2-step bevel), cup; cup + gearbox carry a spherical seat for the waist ball")
note(T, "removed: 4 side plates pushed into the housings, the hidden disc inside the cup, the floating back plate (now welded on the beam)")
b = bmesh.new(); sphere(b, C, R_SEAT, 12, 6, STEEL, R=Matrix.Rotation(math.radians(7.5), 3, 'Z') @ Matrix.Rotation(math.radians(4), 3, 'X')); addcut(T, b)   # turned off the cup's planes so the cut is clean

# ================================================================ CHEST (keep the approved shell; clean ball; shoulder bores; grille hinge)
bmC = newpart(CH); shC = shells(CH)
ball = find(shC, (0, 0, 0), (0.142, 0.142, 0.142))
knk = find(shC, (0.143, -0.091, 0.175), (0.028, 0.028, 0.050))
blk = [find(shC, (0.134, -0.086, z), (0.035, 0.030, 0.018)) for z in (0.105, 0.245)]
leaf = find(shC, (0.138, -0.045, 0.177), (0.030, 0.035, 0.146))
boss = [find(shC, (sx * 0.152, -0.011, 0.273), (0.070, 0.094, 0.089), tol=0.005) for sx in (1, -1)]
drop = {ball["idx"], knk["idx"], leaf["idx"]} | {x["idx"] for x in blk + boss}
copy_shells(bmC, CH, [x["idx"] for x in shC if x["idx"] not in drop])
sphere(bmC, (0, 0, 0), R_BALL, 12, 6, STEEL)
for v in bmC.verts:                                                              # back-wall ribs: inner face sat 1 mm off the wall, now sunk 0.5 mm into it
    if abs(v.co.y - 0.086) < 0.0004 and abs(v.co.x) < 0.1005 and (0.1165 < v.co.z < 0.1335 or 0.2165 < v.co.z < 0.2335): v.co.y = 0.0845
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
# v15c: back to the v14b ring: 12 separate glow blocks with gaps + 12 thin ribs, own shells sitting on a thin 12-sided backing ring
PR = [(0.0920, -0.0090), (0.0980, -0.0090), (0.0980, -0.0040), (0.1350, -0.0040), (0.1350, 0.0000), (0.0920, 0.0000)]
lathe(bmG, GC, GA, PR + [PR[0]], 12, IRON, hint=GH, phase=math.radians(0.0), close0=False, close1=False)              # ring frame in one piece, 12 sides (one flat under each block): inner ring + thin backing
bmesh.ops.remove_doubles(bmG, verts=bmG.verts, dist=1e-6)
POST["grille_door"] = bgl = bmesh.new()                                                       # blocks, dividers, spokes: own closed shells seated on the frame (0.05 mm off the contact face, so faces never coincide), added after the weld
for k in range(12):
    a = 15 + 30 * k
    sector(bgl, GC, GA, ang(a - 10.5), ang(a + 10.5), 0.1027, 0.1258, -0.0140, -0.00405, GLOW, hint=GH)   # glow block (v14b size)
    a = 30 * k
    sector(bgl, GC, GA, ang(a - 1.3), ang(a + 1.3), 0.0984, 0.1258, -0.0170, -0.00405, IRON, hint=GH)    # divider (v14b front face), between the inner ring and the lip
annulus(bmG, GC, GA, 0.0555, 0.0635, -0.048, -0.041, 8, IRON, hint=GH, phase=0.0)                        # mid ring (flat faces at the spoke angles)
cyl(bmG, GC + Vector((0, -0.059, 0)), GA, 0.020, 0.012, 8, IRON, hint=GH, phase=0.0)                       # boss (flat faces at the spoke angles)
F = frame(GA, GH); c16, c8 = math.cos(math.pi / 16), math.cos(math.pi / 8)
for k in range(8):                                                                                       # 8 even spokes, each two bars that end flat on the ring faces
    a = ang(22.5 + 45 * k); e = F @ Vector((math.cos(a), math.sin(a), 0)); g = F @ Vector((-math.sin(a), math.cos(a), 0))
    P = lambda r, y: GC + e * r + Vector((0, y, 0))
    bar(bgl, [P(0.092 * math.cos(math.pi / 12) / math.cos(math.pi / 24) - 0.0008, -0.0045), P(0.0870, -0.0045), P(0.0670, -0.0430), P(0.0635 * c8 + 0.00005, -0.0445)], g, 0.011, 0.0085, IRON)   # inner ring -> mid ring
    bar(bgl, [P(0.0555 * c8 - 0.00005, -0.0445), P(0.0480, -0.0470), P(0.0260, -0.0590), P(0.020 * c8 + 0.00005, -0.059)], g, 0.011, 0.0085, IRON)      # mid ring -> boss
for s in (-1, 1):
    cyl(bmG, (0, 0, s * (DK0 + DK1) / 2), (0, 0, 1), KR, DK1 - DK0, 8, IRON)
    box(bmG, (-0.019, 0, s * (DK0 + DK1) / 2), (0.040, 0.012, DK1 - DK0 - 0.004), IRON)
lat = [x for x in shG if abs(x["c"].x + 0.29) < 0.012]; copy_shells(bmG, G, [x["idx"] for x in lat])
b = bmesh.new(); cyl(b, (0, 0, 0), (0, 0, 1), KR + 0.0012, 2 * DK0 - 0.0005, 8, STEEL); addcut(G, b)
note(G, "v15c: v14b ring restored: 12 separate glow blocks with gaps (10 mm proud) and 12 thin ribs between them, own closed shells sitting on a thin 12-sided backing ring with the inner ring; 8 even spokes, inner ring to mid ring to boss, each end flat on a ring face; mid ring, boss, 2 knuckles + leaves, latch kept")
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
    Fu, sl = extent2(tubeU["verts"], p0, p1, (1, 0, 0), (0.0, 0.25, 0.85, 1.0))   # v14b tube section (off-centre), measured
    L = (p1 - p0).length; ax_ = (p1 - p0) / L; hu, hv = sl[1][2], sl[1][3]
    def at(t, cu, cv, h):                                                            # station on the tube, kept clear of the chest side plate
        c = p0 + ax_ * (t * L) + Fu.col[0] * cu + Fu.col[1] * cv
        c.x += sx * max(0.0, 0.0015 + h - sx * (c.x - xin)); return c
    hr = DR_L / 2 - 0.0015; hvr = min(hv, DR_R - 0.0015)                          # root as deep as the drum (the folded forearm clears it in 'feed')
    hw1 = (FD_W / 2 + CH_T, 0.024)
    Fa = frame(p1 - p0, (1, 0, 0))
    def so(t, cu, cv, h):                                                            # station offset in the tube's own frame
        q = Fa.inverted() @ (at(t, cu, cv, h) - (p0 + ax_ * (t * L))); return (q.x, q.y)
    prism(b, p0, p1, (1, 0, 0), (hr, hvr), hw1, STEEL, ch=0.30,                      # one tube: drum-deep root, v14b box section, taper into the elbow yoke
          mid=[(0.24, (hr, hv), so(0.24, 0, sl[0][1], hr)), (0.30, (hu, hv), so(0.30, sl[1][0], sl[1][1], hu)), (0.77, (hu, hv), so(0.77, sl[1][0], sl[1][1], hu))])
    note(U, "v15c: tube back to the v14b box section (55 x 96 mm), root as deep as the shoulder drum, tapers into the elbow yoke over the last quarter")
    note(U, "rebuilt: shoulder drum (inner face on the chest side plate), clean 8-sided upper-arm tube, elbow fork = yoke + two round-ended cheeks + hex pin heads both sides")
    note(U, "removed: the side disc stuck on the outer cheek, the square cheeks, the through pin, the loose bracket under the drum, the old lumpy tube (41 uneven verts)")
    # ---- forearm
    b = newpart(Fo)
    cyl(b, (0, 0, 0), (1, 0, 0), FD_R, FD_W, 12, STEEL, bev=0.0015, bseg=1)
    CO_R, CO_L = 0.024, 0.020
    cyl(b, W - aW * (CO_L / 2), aW, CO_R, CO_L, 12, STEEL, bev=0.002, bseg=1)
    q1 = W - aW * (CO_L * 0.6); q0 = Vector((0, 0, 0))
    Ff, slf = extent2(tubeF["verts"], q0, q1, (1, 0, 0), (0.0, 0.25, 0.8, 1.0))
    qa = Vector((0, q1.y, q1.z)).normalized() * (FD_R + 0.022)                    # leave the elbow square to the pin (stays between the cheeks), then run to the wrist
    dq = (q1 - qa); Lq = dq.length; aq = dq / Lq; Fq = frame(dq, (1, 0, 0))
    fu, fv, fhu, fhv = max(extent2(tubeF["verts"], q0, q1, (1, 0, 0), (0.0, 0.2, 0.4, 0.6, 0.8, 1.0))[1][:4], key=lambda r: r[2] * r[3])   # fullest slab (the old tube has few mid verts)
    fhv = min(fhv, 0.0350); fv = max(min(fv, 0.004), -0.004); fu = 0.0; fhu = min(fhu, 0.0190)                     # v14b's left forearm had a 5 mm bulge the right one lacks; both use the right side's depth
    def atf(t): return qa + aq * (t * Lq) + Fq.col[0] * fu + Fq.col[1] * fv
    hr = (FD_W / 2 - 0.002, 0.024)                                                   # root 24 mm deep inside the cheeks: clears the upper arm when folded ('feed')
    prism(b, q0, qa, (1, 0, 0), hr, hr, STEEL, ch=0.30)                                                        # root between the cheeks, as deep as the drum allows
    Fb = frame(q1 - (qa - aq * 0.004), (1, 0, 0)); ob = Fb.inverted() @ (Fq.col[0] * fu + Fq.col[1] * fv); ob = (ob.x, ob.y)
    prism(b, qa - aq * 0.004, q1, (1, 0, 0), hr, (0.0175, 0.0175), STEEL, ch=0.30,     # one tube: root size, v14b box section, taper into the wrist collar (corners land inside it)
          mid=[(0.20, (fhu, fhv), ob), (0.70, (fhu, fhv), ob)])
    note(Fo, "v15c: tube back to the v14b section (38 x 70 mm, front width matched to the v14b silhouette), narrow root between the elbow cheeks, tapers into the wrist collar in the last 30%")
    note(Fo, "rebuilt: elbow drum between the fork cheeks (flat faces touching), clean tube narrowed at the elbow so it swings between the cheeks, wrist collar square to the swivel axis")
    note(Fo, "removed: the ball and washer stack at the wrist, the old tapered tube end that ran into them")
    # ---- hand (hand space: swivel plane z=0, forearm on -z, fingers on +z)
    b = newpart(Ha); shHa = shells(Ha)
    cyl(b, (0, 0, 0.003), (0, 0, 1), CO_R, 0.006, 12, IRON, bev=0.0012, bseg=1)
    FK = {fn: (piv(OB[fn + s], Ha), jax(OB[fn + s], Ha)) for fn in ("finger_a1_", "finger_b1_", "thumb1_")}
    main = [x for x in shHa if x["n"] >= 20 and x["s"].z > 0.02]
    pts = [v for x in main for v in x["verts"]] + [v for x in shHa if x["n"] == 8 for v in x["verts"]]
    mn = Vector([min(v[i] for v in pts) for i in range(3)]); mx = Vector([max(v[i] for v in pts) for i in range(3)])
    ztop = min(P.z for P, a in FK.values()) - 0.0065
    pc = Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, (0.006 + ztop) / 2))
    box(b, pc, (mx.x - mn.x - 0.004, mx.y - mn.y - 0.004, ztop - 0.006 + 0.0005), STEEL, bev=0.0065, bseg=1)                                   # v15c: chamfer back (6.5 mm, was 3)
    FT = 0.0045                                                             # tab thickness (hand lug and finger tab), lap joint
    for fn, (P, a) in FK.items():
        lap(b, P, a, -1, FT, 0.0060, Vector((0, 0, -1)), P.z - ztop + 0.001)
        cyl(b, P - a * (FT + 0.0005), a, 0.0028, 0.0014, 6, IRON)           # pin head outside the lug
    note(Ha, "rebuilt: swivel disc under the wrist collar (same radius, so the seam reads as a turning joint), clean palm block, a lug + pin head for each finger and the thumb")
    note(Ha, "v15c: palm block chamfer back to 6.5 mm (v15 had 3 mm, read as a plain box)"); note(Ha, "removed: the washer that sat inside the forearm, the ball, the second box pushed through the palm, the loose knuckle pins")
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
    cyl(b, (0, 0, -0.006), (0, 0, 1), 0.039, 0.012, 12, IRON, bev=0.004, bseg=1)        # 4 mm chamfer: the rim clears the thigh block in a deep crouch
    fork(b, Tp, (1, 0, 0), TD_W, HC_T, 0.031, (0, 0, 1), -Tp.z - 0.006, nut=0.009)
    note(Hp, "rebuilt: swivel disc whose top face is the housing's bottom face (was 5 mm inside it), fork cheeks hung from the disc, pin heads both sides")
    b = newpart(Th); K = piv(Sh, Th)
    cyl(b, (0, 0, 0), (1, 0, 0), TD_R, TD_W, 12, STEEL, bev=0.0015, bseg=1)
    SD_R, SD_W, KC_T = 0.0375, 0.062, 0.0055
    d = (Vector((0, 0, 0)) - K).normalized(); YD = SD_R + 0.004
    fork(b, K, (1, 0, 0), SD_W, KC_T, 0.029, d, YD + 0.014, nut=0.0)                 # cheeks r 29 mm: the 37.5 mm knee drum shows round them
    out = 1 if (Th.matrix_world.to_3x3() @ Vector((1, 0, 0))).x * sx > 0 else -1
    xo = K + Vector((out * (SD_W / 2 + KC_T), 0, 0)); xi = K - Vector((out * (SD_W / 2 + KC_T), 0, 0))
    cyl(b, xo + Vector((out * 0.0075, 0, 0)), (1, 0, 0), 0.025, 0.015, 10, STEEL)     # v14b outer boss on the knee pin
    hexnut(b, xo + Vector((out * 0.0165, 0, 0)), (1, 0, 0), 0.010, 0.0031, IRON)
    hexnut(b, xi - Vector((out * 0.0015, 0, 0)), (1, 0, 0), 0.009, 0.0031, IRON)
    note(Th, "v15c: knee cheeks r 29 mm; v14b's outer boss (r 25 mm, 10 sides) back on the pin with a nut, so the knee keeps its mass")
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
rods = [x for x in shB if x["s"].y > 0.1]; copy_shells(b, o, [x["idx"] for x in rods])
for yr in sorted({round(x["c"].y, 3) for x in shB if x["s"].y < 0.02}):
    P = [(0.1093 - 0.019 * 0.388, 0.033 - 0.019 * 0.922), (0.083, -0.030), (0.051, -0.073), (0.0, -0.089), (-0.051, -0.073), (-0.083, -0.030), (-0.1093 + 0.019 * 0.388, 0.033 - 0.019 * 0.922)]   # ends stop on the fire tube (were 8 mm inside it)   # centre line of the old 6 boxes
    bar(b, [Vector((x, yr, z)) for x, z in P], (0, 1, 0), 0.011, 0.011, BASK)
note(o, "rebuilt: each of the 3 hoops is one bent bar (was 6 boxes pushed into each other), the 5 rods kept and welded where they cross the hoops")
# ================================================================ HEEL SPRING: closed coil (was an open tube with 8 open edges)
for s_ in "LR":
    o = OB["heel_spring_" + s_]; b = newpart(o); sv = shells(o)[0]["verts"]
    y0, y1 = min(v.y for v in sv), max(v.y for v in sv); RC = 0.0080; WR = 0.0020; TURNS = 3; NP = 6 * TURNS + 1; yc = y1 - 0.030
    pts = [Vector((RC * math.cos(2 * math.pi * TURNS * k / (NP - 1)), y0 + WR + (yc - y0 - WR) * k / (NP - 1), RC * math.sin(2 * math.pi * TURNS * k / (NP - 1)))) for k in range(NP)]
    pts = [Vector((0, y0 + 0.004, 0)), Vector((0, y0 + 0.010, 0))] + [q + Vector((0, 0.016, 0)) for q in pts if q.y + 0.016 < yc] + [Vector((0, yc + 0.006, 0)), Vector((0, y1 - 0.005, 0))]   # straight rods at both ends, coil between                         # straight end rod up to the shin anchor, so the coil stays clear of the shin
    sweep(b, pts, WR, IRON, up=(0, 1, 0))
    Sh_ = OB["shin_" + s_]; top = loc_in(Sh_, o.matrix_world @ Vector((0, y1, 0))); bot = loc_in(Sh_, o.matrix_world @ Vector((0, y0, 0))); dv = (top - bot).normalized()
    cb = bmesh.new(); cyl(cb, top - dv * 0.012, dv, 0.0095, 0.050, 8, STEEL); addcut(Sh_, cb)                    # socket in the shin the end rod slides in as the spring stretches
    Ft_ = OB["foot_" + s_]; fb = loc_in(Ft_, o.matrix_world @ Vector((0, y0, 0))); fd = (loc_in(Ft_, o.matrix_world @ Vector((0, y1, 0))) - fb).normalized()
    cb = bmesh.new(); cyl(cb, fb, fd, 0.0080, 0.024, 8, STEEL); addcut(Ft_, cb)                                     # and one in the heel block for the bottom rod
    note(Sh_, "socket (r 8 mm) at the back for the heel spring's end rod"); note(Ft_, "socket (r 8 mm) in the heel block for the heel spring's bottom rod")
    note(o, "rebuilt: closed 3-turn coil with a straight end rod to the shin (was an open tube whose coil ran 4 mm into the shin)")
# ================================================================ weld every new part, cut sockets, report
REP = {}
for n, bm in NEW.items():
    o = OB[n]; me = o.data
    if me.users > 1: o.data = me.copy(); me = o.data
    me.materials.clear()
    for m in SLOTS: me.materials.append(bpy.data.materials[m])
    weld(o, bm)
    if n in CUTS: print('PRECUT', n, stats(o)); cut(o, CUTS[n])
    if n in POST:                                                                 # parts that sit face on face on the welded body (own closed shells)
        pb = bmesh.new(); pb.from_mesh(o.data); tmp = bpy.data.meshes.new("_post"); POST[n].to_mesh(tmp); pb.from_mesh(tmp); pb.to_mesh(o.data); pb.free(); bpy.data.meshes.remove(tmp)
    for p in o.data.polygons: p.use_smooth = False
    REP[n] = stats(o); print("PART", n, REP[n])
sc.frame_set(1); upd()
for o in [o for o in OB if o.name.startswith("_")]: bpy.data.objects.remove(o)
tot = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in OB if o.type == "MESH")
json.dump({"parts": REP, "notes": NOTES, "total_tris": tot}, open(os.path.join(OD, "build15.json"), "w"), indent=1)
print("TOTAL", tot)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True); print("SAVED", OUTB)
