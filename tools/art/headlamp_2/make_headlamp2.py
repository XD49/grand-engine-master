# HEADLAMP-2 (director 2 Jan: "The lamp.. i think it can be bigger. And it can sit flush with the goggle. So it read as 1 big band. The light can
# be bigger or else player in 3rd person can [not] see it."): PL_HeadLamp_01, same gear_id HEAD.LAMP.BAND_01, same handover layout.
#   * the lamp band sits ON the goggle's top edge all round (front frame, side wings, back strap): its lower edge is found by ray on the
#     goggle mesh per angle, tucked 1.5 mm under it, and starts at the goggle's own outer surface, so the two read as one tall band;
#     the band face slopes back to 2.5 mm over the knit at its top edge; band webbing is dark (near the goggle black) so the join reads as one;
#   * the housing grows out of that joined band above the goggle bridge: a curved plate rises from the band up to the housing top, the
#     housing's lower rim sits 1 mm above the goggle frame top (never over the lenses); lens = LENS x today's (env LENS, 1.5 or 2);
#   * crown strap kept (a bigger lamp needs it to stay up), re-aimed from above the housing to the band top at the back;
#     battery kept on the back of the joined band, inside its height;
#   * texture set, materials, rig (100 % Head), facts as HEADLAMP-1.
# Run: LENS=2 blender -b HeadLamp_v01.blend -P make_headlamp2.py -- <work dir>
import bpy, bmesh, math, sys, os, json, numpy as np
from mathutils import Vector as V, Matrix
from mathutils.bvhtree import BVHTree
WK = sys.argv[sys.argv.index("--") + 1]; TEX = WK + "/tex"; os.makedirs(TEX, exist_ok=True); TS = 128   # tex shared by both sizes (same atlas)
MOUNT = os.environ.get("MOUNT") == "1"; CLEAN = os.environ.get("HOUS_CLEAN") == "1" or MOUNT; MS = float(os.environ.get("MOUNT_SCALE", "1")) if MOUNT else 1.0       # v06: mount footprint + standoff scale (bolt heads, rivets, lamp, band stay)
VER = os.environ.get("VER") or ("v05" if MOUNT else ("v04" if CLEAN else "v03"))
if CLEAN: TEX = WK + f"/tex_{VER}_L2"; os.makedirs(TEX, exist_ok=True)   # v05 = v04 + the modelled mount (slotted base plate, yoke arms, pivot bolts, strap rivets)      # v04 = v03 geometry + the clean housing map (2x only)
ARM = bpy.data.objects["Armature"]; KN = bpy.data.objects["PL_Balaclava_01"]; GO = bpy.data.objects["PL_Goggles_01"]
kb = bmesh.new(); kb.from_mesh(KN.data); kb.transform(KN.matrix_world); TK = BVHTree.FromBMesh(kb)
HC = V((0, -.024, 0))                                                    # head bone axis (x=0, y=-.024)
def surf(a, z, off):                                                     # knit surface point at angle a (deg from front, +x = his left) and height z
    d = V((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)); h = TK.ray_cast(V((HC.x, HC.y, z)) + d * .3, -d, .3)
    if h[0] is None:                                                     # above the skull's widest band: cast from the head centre, aimed up at z
        c0 = V((HC.x, HC.y, 1.70)); e = math.atan2(z - 1.70, .09); dd = (d * math.cos(e) + V((0, 0, math.sin(e)))).normalized(); h = TK.ray_cast(c0 + dd * .3, -dd, .3)
    return h[0] + h[1] * off, h[1]
bm = bmesh.new(); UV = {}; MATI = {}                                      # face -> list of uv per loop (filled later), face -> material index
def face(vs, uvs, mat=0):
    f = bm.faces.new(vs); UV[f] = uvs; MATI[f] = mat; return f
def rect(u0, v0, u1, v1): return (u0 / TS, v0 / TS, u1 / TS, v1 / TS)
# ---- UV regions (texels, 128 atlas): band strip, top strap strip, housing, plate/hinges, battery, lens
R_BAND, R_TOP, R_HOUS, R_PLATE, R_BATT, R_LENS = rect(0, 0, 128, 22), rect(0, 24, 128, 38), rect(0, 40, 64, 72), rect(66, 40, 128, 72), rect(0, 74, 64, 106), rect(96, 96, 128, 128)
R_STEEL = rect(66, 76, 94, 104)                                            # bare steel: pivot bolts + rivets (v05)
def ruv(R, s, t): return (R[0] + (R[2] - R[0]) * s, R[1] + (R[3] - R[1]) * t)
# ---- goggle top edge per angle (ray scan down on the goggle mesh) + its outer offset over the knit there
old = bpy.data.objects.get("PL_HeadLamp_01")
if old: bpy.data.objects.remove(old)
for m in [m for m in bpy.data.materials if m.name.startswith("PL_HeadLamp_01")]: bpy.data.materials.remove(m)      # v1 materials/maps: the new ones keep the same names
for im in [im for im in bpy.data.images if im.name.startswith("PL_HeadLamp_01")]: bpy.data.images.remove(im)
LS = float(os.environ.get("LENS", "2")); OVL = float(os.environ.get("OVL", "6")) / 1000; gb_ = bmesh.new(); gb_.from_mesh(GO.data); gb_.transform(GO.matrix_world); TGo = BVHTree.FromBMesh(gb_)
def dirv(a): return V((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0))
def gtop(a):
    d = dirv(a); z = 1.79
    while z > 1.62:
        h = TGo.ray_cast(V((HC.x, HC.y, z)) + d * .3, -d, .3)
        if h[0] is not None:
            z3 = z - OVL - .001; h3 = TGo.ray_cast(V((HC.x, HC.y, z3)) + d * .3, -d, .3); k = TK.ray_cast(V((HC.x, HC.y, z3)) + d * .3, -d, .3)   # goggle face offset just under the overlap
            off = (h3[0] - k[0]).length if (k[0] is not None and h3[0] is not None) else .004
            return z, max(off, .0025)
        z -= .0005
    return None, None
TH = .0025; NB = 32; WB = float(os.environ.get("BAND_W", "22")) / 1000; TUCK = OVL; TOP_OFF = .0025          # TUCK = overlap: the lamp band's lower edge lies OVER the goggle band's top edge by OVL
GT = [gtop(360 * i / NB) for i in range(NB)]
for i in range(NB):                                                       # angles with no goggle hit (should not happen): neighbours' mean
    if GT[i][0] is None: GT[i] = tuple((GT[i - 1][k] + GT[(i + 1) % NB][k]) / 2 for k in (0, 1))
print("GTOP", [(round(360 * i / NB), round(z, 4), round(o * 1000, 1)) for i, (z, o) in enumerate(GT)][::4])
def bandpt(i, v, extra=0.):                                               # v: 0 = lower edge (on the goggle), 1 = top edge
    a = 360 * i / NB; z0, o0 = GT[i]; z = z0 - TUCK + (WB + TUCK) * v; off = o0 + .0008 + (TOP_OFF - o0 - .0008) * v ** .8 + extra     # lower edge 0.8 mm proud of the goggle face
    return surf(a, z, off)
# ---- joined band: 3 rows x NB stations (outer surface), top edge strip, bottom edge strip (tucked into the goggle top)
BR = [0, .5, 1]; bv = [[bm.verts.new(bandpt(i, v)[0]) for v in BR] for i in range(NB)]
bin_ = [[bm.verts.new(bandpt(i, v, -(GT[i][1] + (TOP_OFF - GT[i][1]) * v ** .8) + .0006)[0]) for v in (0, 1)] for i in range(NB)]   # inner edge, 0.6 mm off the knit
for i in range(NB):
    j = (i + 1) % NB; s0, s1 = i / NB, (i + 1) / NB
    for r in range(len(BR) - 1):
        t0, t1 = .15 + .7 * BR[r], .15 + .7 * BR[r + 1]
        face((bv[i][r], bv[j][r], bv[j][r + 1], bv[i][r + 1]), [ruv(R_BAND, s0, t0), ruv(R_BAND, s1, t0), ruv(R_BAND, s1, t1), ruv(R_BAND, s0, t1)])
    face((bv[i][-1], bv[j][-1], bin_[j][1], bin_[i][1]), [ruv(R_BAND, s0, .86), ruv(R_BAND, s1, .86), ruv(R_BAND, s1, 1), ruv(R_BAND, s0, 1)])   # top edge
    face((bin_[i][0], bin_[j][0], bv[j][0], bv[i][0]), [ruv(R_BAND, s0, 0), ruv(R_BAND, s1, 0), ruv(R_BAND, s1, .14), ruv(R_BAND, s0, .14)])       # bottom edge
# ---- housing size and place: lens LS x today's (13.3 mm radius), housing radius lens/.78, depth grows half as fast
RH = .017 * LS; DEP = .026 * (1 + .5 * (LS - 1)); z0f, o0f = GT[0]; TILT = 6
zc_ = z0f + .001 + RH * .95                                               # lower rim 1 mm over the goggle frame top
# ---- plate: rises out of the band front up to the housing top; curved to the knit, same face offset the band has at that height
if not MOUNT:
    PA = [-1, -.5, 0, .5, 1]; ang = math.degrees(math.asin(min(.95, (RH * 1.15) / .11)))   # half width in degrees round the forehead
    PZ0 = z0f + WB * .55; PZ1 = zc_ + RH * 1.05; PZs = [PZ0, (PZ0 + PZ1) / 2, PZ1]
    def plate_off(z): v = min(1, max(0, (z - (z0f - TUCK)) / (WB + TUCK))); return o0f + (TOP_OFF - o0f) * v ** .8 + .0012
    PGv = [[bm.verts.new(surf(a * ang, z, plate_off(z) if abs(a) < .99 else plate_off(z) * .6)[0]) for a in PA] for z in PZs]
    for r in range(2):
        for c in range(4):
            uvs = [ruv(R_PLATE, c / 4, r / 2), ruv(R_PLATE, (c + 1) / 4, r / 2), ruv(R_PLATE, (c + 1) / 4, (r + 1) / 2), ruv(R_PLATE, c / 4, (r + 1) / 2)]
            face((PGv[r][c], PGv[r][c + 1], PGv[r + 1][c + 1], PGv[r + 1][c]), uvs)
    PB = [[bm.verts.new(surf(a * ang, z, .0008)[0]) for a in PA] for z in (PZs[-1],)]          # plate top rim down to the knit
    for c in range(4):
        face((PGv[2][c + 1], PGv[2][c], PB[0][c], PB[0][c + 1]), [ruv(R_PLATE, c / 4, .94), ruv(R_PLATE, (c + 1) / 4, .94), ruv(R_PLATE, (c + 1) / 4, 1), ruv(R_PLATE, c / 4, 1)])
    for c in (0, 4):                                                          # plate side rims down to the knit (upper half; the lower half meets the band)
        q = surf(PA[c] * ang, PZs[1], .0008)[0]; vq = bm.verts.new(q)
        face((PGv[1][c], PGv[2][c], PB[0][c], vq) if c == 0 else (PGv[2][c], PGv[1][c], vq, PB[0][c]), [ruv(R_PLATE, .9, .5), ruv(R_PLATE, 1, .5), ruv(R_PLATE, 1, 1), ruv(R_PLATE, .9, 1)])
else:
    def gti(a):                                                                # goggle top + face offset at any angle (linear on GT)
        f = (a % 360) / (360 / NB); i0 = int(f) % NB; i1 = (i0 + 1) % NB; w = f - int(f); return GT[i0][0] * (1 - w) + GT[i1][0] * w, GT[i0][1] * (1 - w) + GT[i1][1] * w
    def boff(a, z):                                                           # the band's outer offset over the knit at angle a, height z
        z0, o0 = gti(a); v = min(1, max(0, (z - (z0 - TUCK)) / (WB + TUCK))); return o0 + .0008 + (TOP_OFF - o0 - .0008) * v ** .8
    # ---- mount base plate: covers the band front full height (1.8 mm proud of it) and rises behind the housing to its top
    PA = [-1, -.5, 0, .5, 1]; ang = math.degrees(math.asin(min(.95, (RH + .012) * MS / .11)))
    PZ0 = z0f - TUCK - .001; PZ1 = z0f + WB + .002 + (zc_ + RH * .3 - (z0f + WB + .002)) * MS; PZs = [PZ0, z0f + WB + .002, PZ1]        # rows: under the band, band top, just over the housing centre
    # (the plate no longer reaches the housing top: at 2x that is above the brow and the plate ran up the crown; the pivots hold the lamp now)
    print("PLATE TOP", round(PZ1, 4), "hit z", round(surf(0, PZ1, .003)[0].z, 4), "side hit z", round(surf(ang, PZ1, .003)[0].z, 4))
    def plate_off(z, a=0.): return boff(a, z) + .0018 * MS
    PGv = [[bm.verts.new(surf(a * ang, z, plate_off(z, a * ang) - (.0006 if abs(a) > .99 else 0))[0]) for a in PA] for z in PZs]
    for r in range(2):
        for c in range(4):
            uvs = [ruv(R_PLATE, c / 4, r / 2), ruv(R_PLATE, (c + 1) / 4, r / 2), ruv(R_PLATE, (c + 1) / 4, (r + 1) / 2), ruv(R_PLATE, c / 4, (r + 1) / 2)]
            face((PGv[r][c], PGv[r][c + 1], PGv[r + 1][c + 1], PGv[r + 1][c]), uvs)
    PB = [[bm.verts.new(surf(a * ang, z, .0008)[0]) for a in PA] for z in (PZs[-1],)]
    BB = [bm.verts.new(surf(a * ang, PZ0, boff(a * ang, PZ0) - .0008)[0]) for a in PA]       # bottom rim down onto the goggle lip
    for c in range(4):
        face((PGv[2][c + 1], PGv[2][c], PB[0][c], PB[0][c + 1]), [ruv(R_PLATE, c / 4, .94), ruv(R_PLATE, (c + 1) / 4, .94), ruv(R_PLATE, (c + 1) / 4, 1), ruv(R_PLATE, c / 4, 1)])
        face((PGv[0][c], PGv[0][c + 1], BB[c + 1], BB[c]), [ruv(R_PLATE, c / 4, .94), ruv(R_PLATE, (c + 1) / 4, .94), ruv(R_PLATE, (c + 1) / 4, 1), ruv(R_PLATE, c / 4, 1)])
    for c in (0, 4):
        vq = bm.verts.new(surf(PA[c] * ang, PZs[1], .0008)[0]); R9 = [ruv(R_PLATE, .9, .5), ruv(R_PLATE, 1, .5), ruv(R_PLATE, 1, 1), ruv(R_PLATE, .9, 1)]
        face((PGv[1][c], PGv[2][c], PB[0][c], vq) if c == 0 else (PGv[2][c], PGv[1][c], vq, PB[0][c]), R9)
        face((PGv[0][c], PGv[1][c], vq, BB[c]) if c == 0 else (PGv[1][c], PGv[0][c], BB[c], vq), R9)
    # ---- slot bars: beyond each plate edge a bar over the band, a 4.8 mm slot between: the webbing shows running through the mount
    ZB3 = (z0f - TUCK - .0015 * MS, z0f - TUCK + (WB + TUCK) * .4, z0f + WB + .0015 * MS)
    for s in (-1, 1):
        AA = (s * (ang + 2.5 * MS), s * (ang + 6.0 * MS))
        O = [[bm.verts.new(surf(a, z, boff(a, z) + max(.0012, .0022 * MS))[0]) for a in AA] for z in ZB3]; I = [[bm.verts.new(surf(a, z, boff(a, z) - .0006)[0]) for a in AA] for z in ZB3]
        for r in range(2):
            face((O[r][0], O[r][1], O[r + 1][1], O[r + 1][0]), [ruv(R_PLATE, 0, .0), ruv(R_PLATE, .3, 0), ruv(R_PLATE, .3, .45), ruv(R_PLATE, 0, .45)])
            face((I[r][0], O[r][0], O[r + 1][0], I[r + 1][0]), [ruv(R_PLATE, .3, 0), ruv(R_PLATE, .36, 0), ruv(R_PLATE, .36, .45), ruv(R_PLATE, .3, .45)])
            face((O[r][1], I[r][1], I[r + 1][1], O[r + 1][1]), [ruv(R_PLATE, .3, 0), ruv(R_PLATE, .36, 0), ruv(R_PLATE, .36, .45), ruv(R_PLATE, .3, .45)])
        face((I[0][0], I[0][1], O[0][1], O[0][0]), [ruv(R_PLATE, 0, .45), ruv(R_PLATE, .3, .45), ruv(R_PLATE, .3, .5), ruv(R_PLATE, 0, .5)])
        face((O[2][0], O[2][1], I[2][1], I[2][0]), [ruv(R_PLATE, 0, .45), ruv(R_PLATE, .3, .45), ruv(R_PLATE, .3, .5), ruv(R_PLATE, 0, .5)])
pc, pn = surf(0, zc_, plate_off(zc_))
# housing: axis forward, tilted down; 12 sides now (bigger: fewer facets show), a bezel lip, lens recessed
ax = V((0, -math.cos(math.radians(TILT)), -math.sin(math.radians(TILT)))).normalized(); ux = V((1, 0, 0)); uy = ax.cross(ux).normalized()
base = pc + pn * .0005; NS_ = 12
def circ(c, r): return [bm.verts.new(c + (ux * math.cos(2 * math.pi * k / NS_) + uy * math.sin(2 * math.pi * k / NS_)) * r) for k in range(NS_)]
back = circ(base - ax * .004, RH * .90); front = circ(base + ax * DEP, RH); lip = circ(base + ax * (DEP + .003 * LS), RH * .80); lens = circ(base + ax * (DEP - .0005), RH * .78)
for k in range(NS_):
    k1 = (k + 1) % NS_; s0, s1 = k / NS_, (k + 1) / NS_
    face((back[k], back[k1], front[k1], front[k]), [ruv(R_HOUS, s0, 0), ruv(R_HOUS, s1, 0), ruv(R_HOUS, s1, .62), ruv(R_HOUS, s0, .62)])
    face((front[k], front[k1], lip[k1], lip[k]), [ruv(R_HOUS, s0, .62), ruv(R_HOUS, s1, .62), ruv(R_HOUS, s1, .80), ruv(R_HOUS, s0, .80)])
    face((lip[k], lip[k1], lens[k1], lens[k]), [ruv(R_HOUS, s0, .80), ruv(R_HOUS, s1, .80), ruv(R_HOUS, s1, 1), ruv(R_HOUS, s0, 1)])
cl = lambda k: ruv(R_LENS, .5 + .5 * math.cos(2 * math.pi * k / NS_), .5 + .5 * math.sin(2 * math.pi * k / NS_))
face(lens[::-1], [cl(k) for k in range(NS_)][::-1], mat=1)
def box(c, sx, sy, sz, R, xa=V((1, 0, 0)), ya=None, za=V((0, 0, 1))):
    ya = ya or za.cross(xa).normalized(); vs = [bm.verts.new(c + xa * sx * i + ya * sy * j + za * sz * k) for i in (-1, 1) for j in (-1, 1) for k in (-1, 1)]
    F = ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3))
    for n_, q in enumerate(F): face([vs[i] for i in q], [ruv(R, (n_ % 3) / 3, (n_ // 3) / 2), ruv(R, (n_ % 3 + 1) / 3, (n_ // 3) / 2), ruv(R, (n_ % 3 + 1) / 3, (n_ // 3 + 1) / 2), ruv(R, (n_ % 3) / 3, (n_ // 3 + 1) / 2)])
for s in (-1, 1):                                                         # hinge cheeks, scaled with the housing
    box(base + ux * s * (RH + .003 * MS) + ax * (.008 * LS), .003 * MS, .009 * LS ** .5 * MS, .008 * LS ** .5 * MS, R_PLATE, xa=ux, ya=ax, za=uy)
if not MOUNT:
    kc = base + ux * -(RH + .0075) + ax * (.010 * LS)
    k6a = [bm.verts.new(kc + (ax * math.cos(2 * math.pi * k / 6) + uy * math.sin(2 * math.pi * k / 6)) * .0055) for k in range(6)]
    k6b = [bm.verts.new(v.co + ux * -.005) for v in k6a]
    for k in range(6):
        k1 = (k + 1) % 6; face((k6a[k], k6b[k], k6b[k1], k6a[k1]), [ruv(R_PLATE, k / 6, .9), ruv(R_PLATE, k / 6, 1), ruv(R_PLATE, (k + 1) / 6, 1), ruv(R_PLATE, (k + 1) / 6, .9)])
    face(k6b[::-1], [ruv(R_PLATE, .9, .9)] * 6)
else:
    def hexp(c, axis, r, h, R, rot=.52):                                      # hex prism (bolt head / rivet): 6 sides + outer cap
        a_ = V((0, 0, 1)) if abs(axis.z) < .9 else V((1, 0, 0)); e1 = axis.cross(a_).normalized(); e2 = axis.cross(e1).normalized()
        A = [bm.verts.new(c + (e1 * math.cos(2 * math.pi * k / 6 + rot) + e2 * math.sin(2 * math.pi * k / 6 + rot)) * r) for k in range(6)]; B = [bm.verts.new(v.co + axis * h) for v in A]
        for k in range(6):
            k1 = (k + 1) % 6; face((A[k], B[k], B[k1], A[k1]), [ruv(R, k / 6, 0), ruv(R, k / 6, .3), ruv(R, (k + 1) / 6, .3), ruv(R, (k + 1) / 6, 0)])
        face(B[::-1], [ruv(R, .5 + .45 * math.cos(2 * math.pi * k / 6), .65 + .3 * math.sin(2 * math.pi * k / 6)) for k in range(6)][::-1])
    for s in (-1, 1):                                                         # yoke arm from the base plate out to each housing lug, pivot bolt through it
        xo = RH + .0075 * MS; p2 = base + ux * s * xo + ax * (.008 * LS); xp = min(xo, .11 * math.sin(math.radians(ang)) - .002)   # arm root on the plate edge
        aa = s * math.degrees(math.asin(min(.95, xp / .11))); p1 = surf(aa, zc_ - .004, plate_off(zc_ - .004, aa))[0].copy(); p1.x = s * xp
        ya_ = (p2 - p1).normalized(); za_ = ux.cross(ya_).normalized()
        xa_ = ya_.cross(za_).normalized(); box((p1 + p2) / 2, .0015 * MS, (p2 - p1).length / 2 + .004 * MS, .0058 * MS, R_PLATE, xa=xa_, ya=ya_, za=za_)
        hexp(p2 + ux * s * .0015 * MS, ux * s, .0048, .0035, R_STEEL)       # bolt head keeps its size
# ---- crown strap: from just above the plate top over the crown to the band top at the back (angles found by ray)
def crown_hit(el):
    d = V((0, -math.cos(el), math.sin(el))); c0 = V((0, -.028, 1.70)); h = TK.ray_cast(c0 + d * .3, -d, .3); return h
ZMAX = max(crown_hit(math.radians(e))[0].z for e in range(10, 170)); ZST = min(PZ1 + (-.003 if MOUNT else .002), ZMAX - .006)   # a 2x plate reaches the crown: start just below the top
el0 = next(math.radians(e) for e in range(10, 90) if crown_hit(math.radians(e))[0].z > ZST)
zb = GT[NB // 2][0] - TUCK + WB; el1 = next(math.radians(e) for e in range(170, 90, -1) if crown_hit(math.radians(e))[0].z > zb - .004)
NT = 12; top = []; W3 = .010; TN = []
for j in range(NT + 1):
    el = el0 + (el1 - el0) * j / NT; h = crown_hit(el); p_ = h[0] + h[1] * .0012; n_ = h[1]
    TN.append(n_); x = V((1, 0, 0)); top.append([bm.verts.new(p_ + x * W3), bm.verts.new(p_ - x * W3), bm.verts.new(p_ - x * W3 + n_ * TH), bm.verts.new(p_ + x * W3 + n_ * TH)])
for j in range(NT):
    A, B = top[j], top[j + 1]; s0, s1 = j / NT, (j + 1) / NT
    face((A[3], A[2], B[2], B[3]), [ruv(R_TOP, s0, .85), ruv(R_TOP, s0, .15), ruv(R_TOP, s1, .15), ruv(R_TOP, s1, .85)])
    face((A[0], A[3], B[3], B[0]), [ruv(R_TOP, s0, 1), ruv(R_TOP, s0, .86), ruv(R_TOP, s1, .86), ruv(R_TOP, s1, 1)])
    face((A[2], A[1], B[1], B[2]), [ruv(R_TOP, s0, .14), ruv(R_TOP, s0, 0), ruv(R_TOP, s1, 0), ruv(R_TOP, s1, .14)])
if MOUNT:                                                                  # two rivets fix the crown strap where it leaves the plate top
    zt_ = PZ1 + .005; jr = next((j for j in range(NT) if top[j + 1][0].co.z >= zt_), 0)            # the strap segment that crosses 5 mm over the plate top
    za_, zb_ = top[jr][0].co.z, top[jr + 1][0].co.z; w_ = min(1, max(0, (zt_ - za_) / max(1e-6, zb_ - za_)))
    oc = ((top[jr][2].co + top[jr][3].co) * (1 - w_) + (top[jr + 1][2].co + top[jr + 1][3].co) * w_) / 2; on = (TN[jr] * (1 - w_) + TN[jr + 1] * w_).normalized()
    for sx in (-1, 1): hexp(oc + V((sx * .0045 - oc.x, 0, 0)), on, .0032, .0016, R_STEEL, rot=0)
# ---- battery on the back of the joined band (inside the band height), curved to the skull
BA = (160, 170, 180, 190, 200); ib = NB // 2; zmid = GT[ib][0] - TUCK + (WB + TUCK) / 2; BZ = (zmid - WB * .42, zmid + WB * .42)
BI = TOP_OFF + TH * .3; BO = BI + .012
bi = [[bm.verts.new(surf(a, z, BI)[0]) for a in BA] for z in BZ]; bo = [[bm.verts.new(surf(a, z, BO)[0]) for a in BA] for z in BZ]
NA = len(BA)
for c in range(NA - 1):
    s0, s1 = c / (NA - 1), (c + 1) / (NA - 1)
    face((bo[0][c], bo[0][c + 1], bo[1][c + 1], bo[1][c]), [ruv(R_BATT, s0, .2), ruv(R_BATT, s1, .2), ruv(R_BATT, s1, .8), ruv(R_BATT, s0, .8)])
    face((bi[1][c], bo[1][c], bo[1][c + 1], bi[1][c + 1]), [ruv(R_BATT, s0, .8), ruv(R_BATT, s0, 1), ruv(R_BATT, s1, 1), ruv(R_BATT, s1, .8)])
    face((bi[0][c + 1], bo[0][c + 1], bo[0][c], bi[0][c]), [ruv(R_BATT, s1, 0), ruv(R_BATT, s1, .2), ruv(R_BATT, s0, .2), ruv(R_BATT, s0, 0)])
for c, sgn in ((0, 1), (NA - 1, -1)):
    q = (bi[0][c], bo[0][c], bo[1][c], bi[1][c]) if sgn > 0 else (bi[1][c], bo[1][c], bo[0][c], bi[0][c])
    face(q, [ruv(R_BATT, .9, .1), ruv(R_BATT, 1, .1), ruv(R_BATT, 1, .9), ruv(R_BATT, .9, .9)])
# cable: from the battery's right end along the band to the housing's right side is carried INSIDE the strap (no loose cable: it would clip)
me = bpy.data.meshes.new("PL_HeadLamp_01"); uvl = None
bm.faces.ensure_lookup_table(); bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
uvlay = bm.loops.layers.uv.new("UVMap")
for f in bm.faces:
    for lp, uv in zip(f.loops, UV[f]): lp[uvlay].uv = uv
    f.material_index = MATI[f]
bm.to_mesh(me); bm.free()
ob = bpy.data.objects.new("PL_HeadLamp_01", me); bpy.context.scene.collection.objects.link(ob)
for p in me.polygons: p.use_smooth = False
# ---- rig: 100 % Head
ob.parent = GO.parent; ob.matrix_parent_inverse = GO.matrix_parent_inverse.copy(); ob.matrix_basis = GO.matrix_basis.copy()   # same space as the goggles
bpy.context.view_layer.update(); me.transform(ob.matrix_world.inverted()); me.update()
vg = ob.vertex_groups.new(name="mixamorig:Head"); vg.add(list(range(len(me.vertices))), 1.0, "REPLACE")
md = ob.modifiers.new("Armature", "ARMATURE"); md.object = ARM
ob["gear_id"] = "HEAD.LAMP.BAND_01"; ob["per_player"] = True
# ---- texture (128): painted, worn. pid map per region.
rng = np.random.default_rng(7); yy, xx = np.mgrid[0:TS, 0:TS]; pid = np.zeros((TS, TS), int)
def reg(R, k): x0, y0, x1, y1 = [int(round(c * TS)) for c in R]; pid[y0:y1, x0:x1] = k
for R, k in ((R_BAND, 1), (R_TOP, 1), (R_HOUS, 2), (R_PLATE, 3), (R_BATT, 4), (R_LENS, 5)) + (((R_STEEL, 6),) if MOUNT else ()): reg(R, k)
def noise(sc, seed):
    r = np.random.default_rng(seed); g = r.random((TS // sc + 2, TS // sc + 2)); xs = xx / sc; ys = yy / sc; x0 = xs.astype(int); y0 = ys.astype(int); fx = xs - x0; fy = ys - y0
    return (g[y0, x0] * (1 - fx) + g[y0, x0 + 1] * fx) * (1 - fy) + (g[y0 + 1, x0] * (1 - fx) + g[y0 + 1, x0 + 1] * fx) * fy
n1, n2, n3, wn = noise(8, 1), noise(3, 2), noise(16, 3), rng.random((TS, TS))
col = np.zeros((TS, TS, 3)); rough = np.full((TS, TS), .8); metal = np.zeros((TS, TS)); T = np.zeros((TS, TS)); hgt = np.zeros((TS, TS))
# webbing: dark olive-grey weave, stitched edges, wear fuzz, tint mask on
web = pid == 1; tone = .16 + .05 * n1 + .04 * (wn - .5) + .03 * ((xx + yy) % 2)
col[web] = (np.array([.15, .155, .135]) * (tone / .18)[..., None])[web]; T[web] = 1; rough[web] = .92
for R in (R_BAND, R_TOP):
    y0, y1 = int(R[1] * TS), int(R[3] * TS); hh = y1 - y0
    for yy_ in (y0 + max(1, hh // 6), y1 - 1 - max(1, hh // 6)):
        st = (yy == yy_) & web & ((xx // 2) % 2 == 0); col[st] *= .55; hgt[st] -= .6               # stitch rows near both edges
    top_ = web & (yy >= y1 - max(2, hh // 5)) & (yy < y1); col[top_] = col[top_] * .6 + np.array([.62, .66, .72]) * .4 * (n2[top_] > .45)[..., None]   # rime on the top edge
# painted metal: housing (dark olive drab), plate + hinges (same), battery (black-grey plastic)
pm = (pid == 2) | (pid == 3); paint = np.array([.24, .25, .20]) * (.85 + .3 * n1)[..., None] * (.9 + .2 * wn)[..., None]
col[pm] = paint[pm]; rough[pm] = .62 + .2 * n2[pm]
chips = pm & (n2 * .6 + wn * .4 > .78); col[chips] = np.array([.40, .40, .39]) * (.8 + .4 * wn[chips])[..., None]; metal[chips] = 1; rough[chips] = .42
ex = (pid == 2) & (((yy - int(R_HOUS[1] * TS)) / ((R_HOUS[3] - R_HOUS[1]) * TS)) > .58) & (((yy - int(R_HOUS[1] * TS)) / ((R_HOUS[3] - R_HOUS[1]) * TS)) < .84)   # bezel: worn to bare steel on the lip
col[ex & (wn > .35)] = np.array([.36, .36, .35]); metal[ex & (wn > .35)] = 1; rough[ex] = .45
rib = (pid == 2) & (((yy - int(R_HOUS[1] * TS)) % 4) == 0) & (((yy - int(R_HOUS[1] * TS)) / ((R_HOUS[3] - R_HOUS[1]) * TS)) < .5); hgt[rib] += .8; col[rib] *= 1.12   # cooling ribs
ht = (pid == 2) & (((xx - int(R_HOUS[0] * TS)) / ((R_HOUS[2] - R_HOUS[0]) * TS) + .25) % 1 < .5) & (((yy - int(R_HOUS[1] * TS)) / ((R_HOUS[3] - R_HOUS[1]) * TS)) < .62)
col[ht] = col[ht] * .72 + np.array([.62, .66, .72]) * .28 * (n2[ht] > .5)[..., None]               # rime on the housing's upper half, speckled
if CLEAN:                                                                   # HOUS_CLEAN=1 (2x lamp): repaint housing + plate with no per-texel noise (it read as speckle at 3 mm a texel)
    hv = np.where(pid == 2, (yy - int(R_HOUS[1] * TS)) / ((R_HOUS[3] - R_HOUS[1]) * TS), 0.)
    n6 = noise(6, 11); n12 = noise(12, 12)
    col[pm] = (np.array([.24, .25, .20]) * (.88 + .22 * n12 + .08 * n6)[..., None])[pm]; rough[pm] = .64 + .14 * n12[pm]; metal[pm] = 0
    ch2 = pm & (n6 * .65 + n12 * .35 > np.where(pid == 3, .82 if MOUNT else .74, .74))   # fewer chips on the (now visible) base plate; col[ch2] = np.array([.38, .38, .37]) * (.9 + .15 * n12[ch2])[..., None]; metal[ch2] = 1; rough[ch2] = .42   # chips: whole patches
    ex2 = (pid == 2) & (hv > .6) & (hv < .82); wear = ex2 & (n6 > .35)                                                     # lip worn to steel in long runs
    col[ex2] = np.array([.27, .28, .24]); col[wear] = np.array([.36, .36, .35]) * (.92 + .12 * n12[wear])[..., None]; metal[wear] = 1; rough[ex2] = .45
    rib = (pid == 2) & (((yy - int(R_HOUS[1] * TS)) % 4) == 0) & (hv < .5); col[rib] *= 1.12                              # ribs (height set above)
    up = (pid == 2) & (((xx - int(R_HOUS[0] * TS)) / ((R_HOUS[2] - R_HOUS[0]) * TS) + .25) % 1 < .5) & (hv < .62)
    rim = up & (n12 * .7 + n6 * .3 > .52); col[rim] = col[rim] * .7 + np.array([.62, .66, .72]) * .3                       # rime in soft drifts on the upper half
    g2 = pm & (n12 < .33); col[g2] *= (.8 + .5 * n12[g2])[..., None]                                                       # grime in broad low spots
    wn = np.where(pm, .5, wn)                                                                                             # no grain in the normal there
if MOUNT:                                                                  # bare dark steel for bolt heads + rivets, smooth wear, no grain
    st6 = pid == 6; n5 = noise(5, 14); col[st6] = (np.array([.30, .30, .29]) * (.8 + .35 * n5)[..., None])[st6]; metal[st6] = 1; rough[st6] = .38 + .15 * n5[st6]
    rs = st6 & (n5 < .3); col[rs] = col[rs] * .7 + np.array([.24, .17, .11]) * .3                                          # a little rust in the recesses
    wn = np.where(st6, .5, wn)
bt = pid == 4; col[bt] = (np.array([.12, .12, .12]) * (.8 + .4 * n1) [..., None])[bt]; rough[bt] = .75
lbl = bt & (xx > 12) & (xx < 40) & (yy > 84) & (yy < 96); col[lbl] = np.array([.42, .40, .32]) * (.6 + .5 * n2[lbl])[..., None]   # scuffed label patch, no text
col[bt & (n2 * .5 + wn * .5 > .8)] *= 1.9                                                          # scratches
gr = ((pm & ~CLEAN) | bt) & (n3 < .35); col[gr] *= (.75 + .6 * n3[gr])[..., None]                             # grime in the low spots
# lens: dark glass with a reflector ring + LED dot, a crack, grainy rime at the bottom
le = pid == 5; cx_, cy_ = (R_LENS[0] + R_LENS[2]) / 2 * TS, (R_LENS[1] + R_LENS[3]) / 2 * TS; rr = np.hypot(xx - cx_ + .5, yy - cy_ + .5) / (TS * (R_LENS[2] - R_LENS[0]) / 2)
col[le] = np.array([.16, .17, .17]); col[le & (rr > .35) & (rr < .9)] = (np.array([.42, .43, .43]) * (.7 + .5 * np.cos(rr * 18)[..., None]))[le & (rr > .35) & (rr < .9)]
col[le & (rr < .18)] = np.array([.75, .72, .62]); rough[le] = .12; metal[le & (rr > .35)] = .8
crack = le & (np.abs((xx - cx_) * .7 - (yy - cy_) + 3) < .8) & (rr < .8); col[crack] = np.array([.6, .62, .64])
frl = le & (yy < cy_ - 4) & ((noise(4, 13) > .5) if CLEAN else (wn > .45))   # clean: rime in soft clumps, not per texel; col[frl] = col[frl] * .4 + np.array([.78, .82, .88]) * .6; rough[frl] = .7
# normal from height (ribs, stitches) + a little grain
hgt = hgt + .15 * (wn - .5) * (pid != 5); gx = np.roll(hgt, -1, 1) - np.roll(hgt, 1, 1); gy = np.roll(hgt, -1, 0) - np.roll(hgt, 1, 0)
nrm = np.dstack([-gx * .5, -gy * .5, np.ones((TS, TS))]); nrm /= np.linalg.norm(nrm, axis=2, keepdims=True)
def save(a, nm, lin=False):
    im = bpy.data.images.new(nm, TS, TS, alpha=True); px = np.ones((TS, TS, 4), np.float32)
    if a.ndim == 2: px[..., :3] = a[..., None]
    else: px[..., :3] = a
    im.pixels.foreach_set(px.ravel()); im.filepath_raw = f"{TEX}/{nm}.png"; im.file_format = "PNG"; im.save()
    if lin: im.colorspace_settings.name = "Non-Color"
    return im
iA = save(np.clip(col, 0, 1), "PL_HeadLamp_01_A"); iT = save(T, "PL_HeadLamp_01_T", True); iR = save(rough, "PL_HeadLamp_01_R", True)
iM = save(metal, "PL_HeadLamp_01_M", True); iN = save(nrm * .5 + .5, "PL_HeadLamp_01_N", True)
# ---- materials (nearest filtering like the PS2 rule)
def mat(nm, emit=False):
    m = bpy.data.materials.new(nm); m.use_nodes = True; nt = m.node_tree; bs = nt.nodes["Principled BSDF"]
    def tex(im, cs=None):
        t = nt.nodes.new("ShaderNodeTexImage"); t.image = im; t.interpolation = "Closest"; return t
    ta, tr, tm, tn = tex(iA), tex(iR), tex(iM), tex(iN); nm_ = nt.nodes.new("ShaderNodeNormalMap")
    nt.links.new(ta.outputs[0], bs.inputs["Base Color"]); nt.links.new(tr.outputs[0], bs.inputs["Roughness"]); nt.links.new(tm.outputs[0], bs.inputs["Metallic"])
    nt.links.new(tn.outputs[0], nm_.inputs["Color"]); nt.links.new(nm_.outputs[0], bs.inputs["Normal"])
    if emit: bs.inputs["Emission Color"].default_value = (1, .93, .8, 1); bs.inputs["Emission Strength"].default_value = 0.0   # the game drives this when the lamp is on
    return m
me.materials.append(mat("PL_HeadLamp_01")); me.materials.append(mat("PL_HeadLamp_01_Lens", True))
# ---- facts: beam origin + direction in head-bone space, tris, clearance to the goggles
hbm = ARM.matrix_world @ ARM.pose.bones["mixamorig:Head"].matrix; inv = hbm.inverted()
org = base + ax * (DEP + .001); gb = bmesh.new(); gb.from_mesh(GO.data); gb.transform(GO.matrix_world); TG = BVHTree.FromBMesh(gb)
lb = bmesh.new(); lb.from_mesh(me); lb.transform(ob.matrix_world); cl_ = min((TG.find_nearest(v.co)[3] for v in lb.verts), default=0)
tris = sum(len(p.vertices) - 2 for p in me.polygons)
F = {"name": "PL_HeadLamp_01", "gear_id": "HEAD.LAMP.BAND_01", "per_player": True, "tris": tris, "verts": len(me.vertices),
     "materials": ["PL_HeadLamp_01 (webbing, painted metal, battery)", "PL_HeadLamp_01_Lens (lens: drive emission/light here)"],
     "texture": f"{TS}x{TS}: A, T (tint mask = webbing), R, M, N; nearest filtering", "bone": "mixamorig:Head 100 %",
     "beam_origin_head_space_m": [round(c, 4) for c in inv @ org], "beam_dir_head_space": [round(c, 4) for c in (inv.to_3x3() @ ax).normalized()],
     "beam_origin_world_rest_m": [round(c, 4) for c in org], "min_gap_to_goggles_mm": round(cl_ * 1000, 1), "lens_scale_vs_v1": LS, "lens_diameter_mm": round(2 * RH * .78 * 1000, 1), "housing_diameter_mm": round(2 * RH * 1000, 1), "mount_scale": MS, "mount": ("modelled mount: base plate over the band, slot bars, yoke arms, hex pivot bolts, 2 strap rivets" if MOUNT else "none"), "band": "directly above the goggle band, lower edge overlapping its top edge by %d mm on the outside, %d mm tall" % (round(OVL * 1000), round(WB * 1000))}
json.dump(F, open(WK + f"/HEADLAMP_facts_{VER}_L{LS:g}.json", "w"), indent=1); print("LAMP", json.dumps(F)); print("LAMPMATS", [m.name for m in me.materials])
bpy.ops.wm.save_as_mainfile(filepath=WK + f"/HeadLamp_{VER}_L{LS:g}.blend", copy=True); print("LAMP SAVED")
