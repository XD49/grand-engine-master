# BODY-2K-1 head, rebuild B: hand-authored topology (not a lathe).
# Loops circle each eye (3 rings of 8) and the mouth (4 half-rings of 7); the nose is bridge + tip + two wings
# built on the outer mouth loop; cheek and jaw run ear -> chin; the back of the skull and the neck are thin.
# Level CAP LINE ring at z 1.744 (helmet rim / wrap edge) and level NECK RING at z 1.548 (8 sides).
# Half head is authored (x >= 0, character left), then mirrored. World space, v03 scale, faces -y.
# import: build_head(collection) -> object; SHARP = edge pairs kept hard (brow, cheekbone, jaw).
import bpy, bmesh, math
from mathutils import Vector

P = {}          # name -> (x, y, z)
def yc(x, y0): return y0 + 8.0 * x * x          # front-of-face curvature

# ---- eye: 3 rings of 8 around (.034, 1.690); angle 0 = outward, 90 = up
EC = (0.034, 1.690)
EYE = [("E0", .0105, .0038, (-.108, -.109)),     # lid opening: (upper y0, lower y0)
       ("E1", .0150, .0085, (-.115, -.111)),     # lids: upper lid is the shelf that shades the painted eye
       ("E2", .0210, .0140, (-.121, -.116))]     # socket rim / orbit
for nm, rx, rz, (yu, yl) in EYE:
    for k in range(8):
        a = math.radians(45 * k); x = EC[0] + rx * math.cos(a); z = EC[1] + rz * math.sin(a)
        y0 = yu if 0 < k < 4 else (yl if k > 4 else (yu + yl) / 2)
        P["%s_%d" % (nm, k)] = (x, yc(x, y0), z)

# ---- mouth: half-rings of 7 from top centre round the corner to bottom centre (explicit points)
MOUTH = {
 "M0": [(0, 1.6262, -.119), (.008, 1.6265, -.119), (.016, 1.6260, -.119), (.0205, 1.625, -.119), (.016, 1.6240, -.119), (.008, 1.6235, -.119), (0, 1.6238, -.119)],
 "M1": [(0, 1.6360, -.125), (.011, 1.6355, -.125), (.020, 1.6320, -.122), (.0255, 1.625, -.120), (.020, 1.6180, -.121), (.011, 1.6140, -.123), (0, 1.6130, -.123)],
 "M2": [(0, 1.6470, -.127), (.016, 1.6440, -.124), (.029, 1.6360, -.120), (.034, 1.625, -.119), (.029, 1.6120, -.119), (.016, 1.6050, -.119), (0, 1.6030, -.118)],
 "M3": [(0, 1.6610, None), (.021, 1.6560, -.126), (.038, 1.6430, -.120), (.044, 1.625, -.119), (.038, 1.6070, -.119), (.022, 1.5940, -.121), (0, 1.5890, -.125)]}
for nm, pts in MOUTH.items():
    for k, (x, z, y0) in enumerate(pts):
        P["%s_%d" % (nm, k)] = (x, (yc(x, y0) if y0 is not None else -.145), z)   # M3_0 = nose tip

# ---- named face points (x, y, z)
P.update({
 "F0": (0, -.119, 1.744), "F1": (.020, -.116, 1.744), "F2": (.040, -.108, 1.744), "F3": (.056, -.095, 1.744), "F4": (.068, -.078, 1.744),   # cap line, front
 "B0": (0, -.124, 1.711), "B1": (.019, yc(.019, -.124), 1.715), "B2": (.036, yc(.036, -.124), 1.717), "B3": (.055, yc(.055, -.123), 1.711), "B4": (.068, -.088, 1.702),  # brow ridge
 "N2": (0, -.119, 1.692), "N1": (0, -.130, 1.676),                                  # nasion, bridge
 "T": (.073, -.071, 1.681), "C2": (.057, yc(.057, -.124), 1.664), "C3": (.072, -.068, 1.655),   # temple, cheekbone
 "L1": (.059, yc(.059, -.121), 1.638), "L2": (.070, -.062, 1.630),
 "J1": (.056, yc(.056, -.120), 1.612), "J2": (.063, -.058, 1.603),                  # jaw, front part
 "H1": (.030, yc(.030, -.122), 1.587), "H0": (0, -.106, 1.578),
 "U0": (0, -.080, 1.566), "U1": (.032, -.080, 1.572), "U2": (.050, -.045, 1.578), "U3": (.055, -.010, 1.586),   # under the jaw: a shelf, so the jaw angle reads   # chin side, under chin
})
# ---- side / back rows: (face edge point, side, back-side, back centre); narrow at the neck, widest above the ears
ROWS = [("F4", (.075, -.044, 1.744), (.075, -.006, 1.744), (.055, .058, 1.744), (0, .078, 1.744)),
        ("B4", (.079, -.045, 1.702), (.079, -.005, 1.702), (.058, .062, 1.702), (0, .084, 1.702)),
        ("T",  (.079, -.040, 1.680), (.078, -.003, 1.680), (.057, .060, 1.680), (0, .082, 1.680)),
        ("C3", (.077, -.037, 1.655), (.075, .000, 1.655), (.054, .054, 1.655), (0, .075, 1.655)),
        ("L2", (.073, -.034, 1.630), (.071, .002, 1.630), (.047, .044, 1.630), (0, .061, 1.630)),
        ("J2", (.066, -.033, 1.600), (.064, -.006, 1.598), (.040, .036, 1.600), (0, .049, 1.600))]      # Q5, S5 = jaw line to the angle under the ear
for i, (f, q, s_, k, b) in enumerate(ROWS):
    P["Q%d" % i], P["S%d" % i], P["K%d" % i], P["Bk%d" % i] = q, s_, k, b
# crown ring (scaled cap ring) and top
CAP = ["F0", "F1", "F2", "F3", "F4", "Q0", "S0", "K0", "Bk0"]
for j, n in enumerate(CAP):
    x, y, z = P[n]
    P["Cr%d" % j] = (x * .91, y * .92 - .003, 1.774)          # upper skull
    P["Cs%d" % j] = (x * .57, y * .60 - .010, 1.797)          # crown
P["TOP"] = (0, -.012, 1.811)
# neck: 8 sides (half = 5 points), neck ring level at 1.548, base 1.515
for j, (x, y) in enumerate([(0, -.057), (.041, -.041), (.057, 0), (.041, .039), (0, .053)]):
    P["NK%d" % j] = (x, y, 1.548); P["NB%d" % j] = (x * 1.05, y * 1.05, 1.515)

# ---- faces (half). Order does not matter; normals are recalculated.
F = []
def ring_band(a, b, n, closed):
    for k in range(n if closed else n - 1):
        k2 = (k + 1) % n; F.append(("%s_%d" % (a, k), "%s_%d" % (a, k2), "%s_%d" % (b, k2), "%s_%d" % (b, k)))
ring_band("E0", "E1", 8, True); ring_band("E1", "E2", 8, True)
F += [("E0_0", "E0_1", "E0_7"), ("E0_1", "E0_2", "E0_6", "E0_7"), ("E0_2", "E0_3", "E0_5", "E0_6"), ("E0_3", "E0_4", "E0_5")]   # eye surface (painted)
for a, b in (("M0", "M1"), ("M1", "M2"), ("M2", "M3")): ring_band(a, b, 7, False)
F += [("M0_0", "M0_1", "M0_5", "M0_6"), ("M0_1", "M0_2", "M0_4", "M0_5"), ("M0_2", "M0_3", "M0_4")]     # closed lips
F += [("F0", "F1", "B1", "B0"), ("F1", "F2", "B2", "B1"), ("F2", "F3", "B3", "B2"), ("F3", "F4", "B4", "B3"),
      ("B0", "B1", "E2_3", "N2"), ("N2", "E2_3", "E2_4"), ("N2", "E2_4", "E2_5", "N1"), ("N1", "E2_5", "M3_1", "M3_0"),
      ("B1", "B2", "E2_2", "E2_3"), ("B2", "B3", "E2_1", "E2_2"), ("B3", "B4", "E2_0", "E2_1"),
      ("E2_0", "B4", "T", "E2_7"), ("E2_7", "T", "C2", "E2_6"), ("E2_5", "E2_6", "C2", "M3_2"), ("E2_5", "M3_2", "M3_1"),
      ("T", "C3", "L1", "C2"), ("C2", "L1", "M3_3", "M3_2"), ("C3", "L2", "J1", "L1"), ("L1", "J1", "M3_4", "M3_3"),
      ("L2", "J2", "J1"), ("J1", "J2", "H1", "M3_4"), ("M3_4", "H1", "M3_5"), ("M3_5", "H1", "H0", "M3_6"),
      ("H0", "H1", "U1", "U0"), ("H1", "J2", "U2", "U1"), ("J2", "Q5", "U3", "U2"), ("Q5", "S5", "U3"),
      ("U0", "U1", "NK1", "NK0"), ("U1", "U2", "NK1"), ("U2", "U3", "NK2", "NK1"), ("U3", "S5", "NK2"),
      ("S5", "K5", "NK3", "NK2"), ("K5", "Bk5", "NK4", "NK3")]
for i in range(5):                                    # side / back bands
    r0 = [ROWS[i][0]] + [c + str(i) for c in ("Q", "S", "K", "Bk")]; r1 = [ROWS[i + 1][0]] + [c + str(i + 1) for c in ("Q", "S", "K", "Bk")]
    for j in range(4): F.append((r0[j], r0[j + 1], r1[j + 1], r1[j]))
for j in range(len(CAP) - 1):                         # cap -> upper skull -> crown -> top
    F.append((CAP[j], CAP[j + 1], "Cr%d" % (j + 1), "Cr%d" % j)); F.append(("Cr%d" % j, "Cr%d" % (j + 1), "Cs%d" % (j + 1), "Cs%d" % j))
    F.append(("Cs%d" % j, "Cs%d" % (j + 1), "TOP"))
for j in range(4): F.append(("NK%d" % j, "NK%d" % (j + 1), "NB%d" % (j + 1), "NB%d" % j))

SHARP = [("B1", "B2"), ("B2", "B3"),                                      # brow ridge, above the eyes
         ("S5", "Q5"), ("Q5", "J2"), ("J2", "H1"), ("H1", "H0"),                             # jaw line, ear to chin
         ("M0_0", "M0_1"), ("M0_1", "M0_2"), ("M0_2", "M0_3")]                 # lip line

def ear(bm, side):
    """Bowl with a rim, set at eye-to-nose height, tilted back. 6-point loops: root (in the skull), rim, bowl, centre."""
    o = [(-.004, 1.688), (.010, 1.692), (.020, 1.684), (.020, 1.664), (.011, 1.650), (.001, 1.655)]      # (y, z) outline
    cy, cz = .008, 1.671
    root = [bm.verts.new((side * .071, y, z)) for y, z in o]
    rim = [bm.verts.new((side * (.083 + .003 * (j in (1, 2))), y + .010 + .004 * (j in (1, 2, 3)), z)) for j, (y, z) in enumerate(o)]
    bowl = [bm.verts.new((side * .080, cy + (y - cy) * .55 + .006, cz + (z - cz) * .6)) for y, z in o]
    c = bm.verts.new((side * .076, cy + .004, cz - .002))
    n = 6
    for j in range(n):
        j2 = (j + 1) % n
        bm.faces.new((root[j], root[j2], rim[j2], rim[j])); bm.faces.new((rim[j], rim[j2], bowl[j2], bowl[j]))
        bm.faces.new((bowl[j], bowl[j2], c))

def build_head(col, name="Head2kB"):
    bm = bmesh.new(); V = {}
    def v(nm, sd):
        x, y, z = P[nm]
        key = (nm, 0 if abs(x) < 1e-6 else sd)
        if key not in V: V[key] = bm.verts.new((x * sd, y, z))
        return V[key]
    for sd in (1, -1):
        for f in F:
            vs = [v(n, sd) for n in f]
            if sd < 0: vs.reverse()
            if len(set(vs)) == len(vs): bm.faces.new(vs)
    bm.faces.new([v("NB%d" % j, 1) for j in range(5)] + [v("NB%d" % j, -1) for j in (3, 2, 1)])   # neck cap (inside collar)
    bm.edges.ensure_lookup_table()
    sharp = set()
    for a, b in SHARP:
        for sd in (1, -1):
            va, vb = v(a, sd), v(b, sd); sharp.add(frozenset((va, vb)))
    for e in bm.edges: e.smooth = frozenset(e.verts) not in sharp
    for sd in (1, -1): ear(bm, sd)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    for f in bm.faces: f.smooth = True
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(name, me); col.objects.link(ob)
    return ob
