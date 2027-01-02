# SUIT COLLAR-BACK (director 2 Jan: "the neck collar looking from the back. Look a bit too big. Can we have it same thickness reference
# from the front"). The collar (7 rings x 16, a single knit wall rolled in at the top lip) stood ~4-5 cm off the back of the neck while
# the front sits ~1 cm off it. Each collar vertex is moved IN along its ray to the neck (the head mesh + the tucked balaclava, the
# outermost thing inside) until its gap equals the FRONT gap of its own ring; never pushed out. The rolled lip (ring 7) moves with the
# outer top ring (ring 6), so the wall/lip thickness stays; ring 6 keeps lip thickness + 4 mm so the lip never cuts the balaclava. The front (|angle| < 35 deg: the zip and the chin), the bottom ring on the
# shoulders and the heights stay as they were; ring 2 moves half way (it meets the trapezius). Weights untouched (rest-pose edit).
# Run: blender -b <suit blend> -P collar_back_fit.py -- <out .blend>      env: CB_MIN_GAP (mm floor, default 8)
import bpy, bmesh, math, sys, os
import numpy as np
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
OUTB = sys.argv[sys.argv.index("--") + 1]; FLOOR = float(os.environ.get("CB_MIN_GAP", "8")) / 1000
su = bpy.data.objects["PL_UnderSuit"]; me = su.data; mw = su.matrix_world; mi = mw.inverted()
b = bmesh.new()
for n in ("PL_UnderHead", "PL_Balaclava_01"):
    o = bpy.data.objects[n]; t = bmesh.new(); t.from_mesh(o.data); t.transform(o.matrix_world); m = bpy.data.meshes.new("t"); t.to_mesh(m); b.from_mesh(m)
NB = BVHTree.FromBMesh(b)
R0, NR, NS = 728, 7, 16
P = {i: mw @ me.vertices[i].co for i in range(R0, R0 + NR * NS)}
assert all(abs(P[R0 + k].z - 1.475) < .002 for k in range(NS)), "ring 1 is not where expected"
CN = V((0, -.030, 0))                                                         # neck axis (neck spans y -.085 .. +.025 at 1.53)
def gap(p):
    c = V((CN.x, CN.y, p.z)); d = (c - p); d.z = 0; d.normalize(); h = NB.ray_cast(p, d, .2)
    return ((h[0] - p).length, d) if h[0] else (None, d)
def ang(p): return math.degrees(math.atan2(p.x - CN.x, -(p.y - CN.y)))
rep = []; moves = {}
for r in range(1, 6):                                                          # rings 2..6 (ring 7 = the lip follows ring 6)
    ids = [R0 + r * NS + k for k in range(NS)]
    fr = [gap(P[i])[0] for i in ids if abs(ang(P[i])) < 20 and gap(P[i])[0]]
    gf = max(FLOOR, min(fr)) if fr else None
    for i in ids:
        p = P[i]; a = abs(ang(p)); g, d = gap(p)
        if g is None or gf is None or a < 35: continue
        w = (.5 if r == 1 else 1.) * min(1., (a - 35) / 25)                   # fade in from 35 to 60 deg off the front
        gt = gf
        if r == 5:                                                             # ring 6: keep the rolled lip (ring 7) outside the balaclava
            q7 = P[i + NS]; gt = max(gf, (p - q7).length + .004)
        mv = max(0., g - gt) * w
        if mv > 0: moves[i] = d * mv
    rep.append((r + 1, round(gf * 1000, 1) if gf else None, round(max([m.length for k, m in moves.items() if k in ids] or [0]) * 1000, 1)))
for k in range(NS):                                                            # the rolled lip keeps its thickness
    i6, i7 = R0 + 5 * NS + k, R0 + 6 * NS + k
    if i6 in moves: moves[i7] = moves[i6]
for i, m in moves.items(): me.vertices[i].co = mi @ (P[i] + m)
me.update()
print("RINGS (ring, front gap mm, max move mm):", rep, "moved", len(moves))
bpy.ops.wm.save_as_mainfile(filepath=OUTB, copy=True); print("COLLAR BACK DONE", OUTB)
