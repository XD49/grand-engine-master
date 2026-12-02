# Clash check for the working engine grey box (step 3). Level Designer, 2026-12-02.
# Opens ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row<ROW>_v01.blend (made by make_ld_engine_greybox_s0.py)
# and lists every solid that sits inside a clearance volume it must not touch (rules: Systems' parts list, section C).
# Writes: reports/Level Designer - Engine grey box clash report.md (+ a .json next to the blend).
# Run: blender -b --factory-startup --python tools/blender/ld_greybox_clash.py   (GASKET_ROW=73 default)
import bpy, os, re, json, math

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
VER = "v08"
ROW = int(os.environ.get("GASKET_ROW", "73"))
EPS = 0.02           # volumes are shrunk by this much, so touching faces don't count

FLAT = re.compile(r"^(COL_)?(Apron|LowBay|Intake|BasinFuel|BasinOre|Core|Socket|Ground)")
ALL = re.compile(r".")
RULES = {   # volume kind -> (solids it must not touch, solids allowed even if they match, volume kinds it must not touch, why)
    "Insert":   (ALL, re.compile(r"^(COL_)?(Hopper|HopperLip|HopperRidge|HopperCollar|HopperTag|Basin|BasinLip|BasinDivider|Plate|PlateLip|PlateRib|PlateZone|Plinth)_|^GBWall_Sill|^Arch_"), [],   # v05b: Art's Lips arch frame (o 0..0.12) sits on the pit's back wall, inside the drop tile
                 "nothing solid 0.1-1.0 m over the inserter's three tiles except its pick/drop point (basin, plate)"),
    "Belt":     (ALL, re.compile(r"^GBWall_Sill"), ["NoBuild_stair"], "belts lie on open ground or the port sill"),
    "Walk":     (re.compile(r"^COL_|^Step|^GBWall_(Wall|Pier|Fallen)|^Drive_"), None, [], "no collider under 2.0 m over a walk lane, tread or deck"),
    "Cam3p":    (ALL, None, [], "the 3rd-person camera must not hit anything over the flight above head height"),
    "Lever":    (re.compile(r"^(COL_)?(Stair|Landing)_"), None, [], "the top step must not end inside the 1.5 m lever ring"),
    "IsoLimit": (ALL, re.compile(r"^(COL_)?(Stair|StairStringer|StairRail|Landing|Pulpit|PulpitRail|PulpitGrate|PulpitPost|Gutter|GutterSpout|IP|BarLip|BarFrame|BarHole)_"), [],
                 "iso view: low bay clear over 1.0 m (stairs, Pulpit and face fittings like the bar mouths allowed), nothing over 4.9 m within 7 m of the face"),
    "Bot":      (re.compile(r"^COL_|^Step|^GBWall_(Wall|Pier|Fallen)"), None, ["Belt"], "a bot spot is free standing room, not on a belt lane"),
    "BarDrop":  (ALL, re.compile(r"^(BarLip|BarFrame|BarHole|Plate|PlateLip|PlateRib|PlateZone|Plinth)_|^Arch_"), [],
                 "a bar falls clear from its mouth (o -0.3..0.6) onto the shelf: only the mouth parts and the shelf there"),
    "Reserve":  (ALL, re.compile(r"^Drive_"), [], "the Casting Wheel slot and flywheel bay hold only the drive (outline must be cut)"),
}
STRICT_FACE = {"IsoLimit_face": None}            # the face iso box allows nothing (handled below)


def inside(sh, p):
    x, y, z = p
    if sh["shape"] == "box":
        x0, x1, y0, y1, z0, z1 = sh["b"]
        return x0 + EPS < x < x1 - EPS and y0 + EPS < y < y1 - EPS and z0 + EPS < z < z1 - EPS
    cx, cy = sh["c"]; z0, z1 = sh["z"]
    return (x - cx) ** 2 + (y - cy) ** 2 < (sh["r"] - EPS) ** 2 and z0 + EPS < z < z1 - EPS


def sh_aabb(sh):
    if sh["shape"] == "box":
        x0, x1, y0, y1, z0, z1 = sh["b"]; return (x0 + EPS, x1 - EPS, y0 + EPS, y1 - EPS, z0 + EPS, z1 - EPS)
    cx, cy = sh["c"]; r = sh["r"] - EPS; z0, z1 = sh["z"]
    return (cx - r, cx + r, cy - r, cy + r, z0 + EPS, z1 - EPS)


def aabb_hit(a, b):
    return a[0] < b[1] and b[0] < a[1] and a[2] < b[3] and b[2] < a[3] and a[4] < b[5] and b[4] < a[5]


def tri_box(tri, b):
    """Akenine-Moller separating-axis test: does triangle tri (3 points) overlap the box b?"""
    c = ((b[0] + b[1]) / 2, (b[2] + b[3]) / 2, (b[4] + b[5]) / 2); h = ((b[1] - b[0]) / 2, (b[3] - b[2]) / 2, (b[5] - b[4]) / 2)
    v = [tuple(p[i] - c[i] for i in range(3)) for p in tri]
    for i in range(3):
        if min(p[i] for p in v) > h[i] or max(p[i] for p in v) < -h[i]: return False
    e = [tuple(v[(k + 1) % 3][i] - v[k][i] for i in range(3)) for k in range(3)]
    n = (e[0][1] * e[1][2] - e[0][2] * e[1][1], e[0][2] * e[1][0] - e[0][0] * e[1][2], e[0][0] * e[1][1] - e[0][1] * e[1][0])
    d = sum(n[i] * v[0][i] for i in range(3)); r = sum(h[i] * abs(n[i]) for i in range(3))
    if abs(d) > r: return False
    for ed in e:
        for ax in ((0, -ed[2], ed[1]), (ed[2], 0, -ed[0]), (-ed[1], ed[0], 0)):
            if ax == (0, 0, 0): continue
            ps = [sum(ax[i] * p[i] for i in range(3)) for p in v]; rr = sum(h[i] * abs(ax[i]) for i in range(3))
            if min(ps) > rr or max(ps) < -rr: return False
    return True


def tri_hits(sh, tri):
    if sh["shape"] == "box": return tri_box(tri, sh_aabb(sh))
    if not tri_box(tri, sh_aabb(sh)): return False
    for s in range(0, 7):                                  # cylinder: sample the triangle
        for t in range(0, 7 - s):
            u = s / 6; w = t / 6; q = 1 - u - w
            p = tuple(tri[0][i] * q + tri[1][i] * u + tri[2][i] * w for i in range(3))
            if inside(sh, p): return True
    return False


def vol_vol(a, b):
    return aabb_hit(sh_aabb(a), sh_aabb(b)) and (a["shape"] == "box" and b["shape"] == "box" or _cyl_box(a, b))


def _cyl_box(a, b):
    cy, bx = (a, b) if a["shape"] == "cyl" else (b, a)
    if bx["shape"] != "box": return True
    x0, x1, y0, y1 = sh_aabb(bx)[:4]; cx, cyy = cy["c"]
    px, py = min(max(cx, x0), x1), min(max(cyy, y0), y1)
    return (px - cx) ** 2 + (py - cyy) ** 2 < (cy["r"] - EPS) ** 2


def base(n): return re.sub(r"_(S|E|N|W)$", "", n)


def face_of(n):
    m = re.search(r"_(S|E|N|W)$", n); return m.group(1) if m else "-"


def subkind(n):
    m = re.match(r"VOL_([A-Za-z0-9]+)_?([A-Za-z]*)", n); return m.group(1), m.group(2)


def main():
    blend = os.path.join(SRC, "LD_EngineGB_s0_row%d_%s.blend" % (ROW, VER))
    bpy.ops.wm.open_mainfile(filepath=blend)
    shapes = json.load(open(os.path.join(SRC, "LD_EngineGB_shapes_row%d_%s.json" % (ROW, VER))))["shapes"]
    solids = []
    for o in bpy.data.objects:
        if o.type != "MESH" or "solid" not in o.keys() or FLAT.match(o.name): continue
        mw = o.matrix_world; vs = [mw @ v.co for v in o.data.vertices]
        o.data.calc_loop_triangles()                     # Blender's own split: n-gons with holes (cut slots) stay open
        tris = [tuple(tuple(vs[i]) for i in t.vertices) for t in o.data.loop_triangles]
        bb = (min(v.x for v in vs), max(v.x for v in vs), min(v.y for v in vs), max(v.y for v in vs), min(v.z for v in vs), max(v.z for v in vs))
        solids.append((o.name, bb, tris, len(vs) == 8))   # 8 verts = a box collider: also test "volume inside the box"
    hits = []
    for vn, sh in shapes.items():
        kind, sub = subkind(vn)
        if kind not in RULES: continue
        forbid, allow, vkinds, why = RULES[kind]
        if kind == "IsoLimit" and sub == "face": allow = None
        ab = sh_aabb(sh)
        ctr = ((ab[0] + ab[1]) / 2, (ab[2] + ab[3]) / 2, (ab[4] + ab[5]) / 2)
        for sn, bb, tris, isbox in solids:
            if not forbid.search(sn) or (allow and allow.search(sn)) or not aabb_hit(ab, bb): continue
            inbox = isbox and bb[0] < ctr[0] < bb[1] and bb[2] < ctr[1] < bb[3] and bb[4] < ctr[2] < bb[5]
            if inbox or any(tri_hits(sh, t) for t in tris):
                hits.append({"volume": vn, "solid": sn, "kind": kind, "why": why})
        for vk in vkinds:
            for wn, wsh in shapes.items():
                if wn == vn or not wn.startswith("VOL_" + vk) or face_of(wn) != face_of(vn): continue
                if vol_vol(sh, wsh): hits.append({"volume": vn, "solid": wn, "kind": kind, "why": why})
    # group: same pair on several faces -> one line
    grp = {}
    for h in hits:
        k = (h["kind"], base(h["volume"]), base(h["solid"]))
        grp.setdefault(k, {"faces": set(), "why": h["why"]})["faces"].add(face_of(h["volume"]))
    json.dump(hits, open(os.path.join(SRC, "LD_EngineGB_clash_row%d_%s.json" % (ROW, VER)), "w"), indent=1)
    out = os.path.join(ROOT, "reports", "Level Designer - Engine grey box clash report%s.md" % ("" if ROW == 73 else " row %d" % ROW))
    L = ["# Level Designer: engine grey box clash report (wall row %d)" % ROW, "",
         "Made by `tools/blender/ld_greybox_clash.py` on `ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row%d_%s.blend`. "
         "Each line is a solid inside a clearance volume it must not touch (Systems' parts list, section C). Volumes are shrunk %.2f m, so touching doesn't count. All 4 faces are checked; a line lists the faces it happens on." % (ROW, VER, EPS), "",
         "**%d clashes (%d pairs over the 4 faces).**" % (len(grp), len(hits)), "",
         "| Volume type | Volume | Solid / volume it hits | Faces | Rule |", "|---|---|---|---|---|"]
    for (kind, vb, sb), g in sorted(grp.items()):
        L.append("| %s | `%s` | `%s` | %s | %s |" % (kind, vb, sb, "".join(f for f in "SENW" if f in g["faces"]), g["why"]))
    open(out, "w", encoding="utf-8").write("\n".join(L) + "\n")
    print("CLASH", len(grp), "groups", len(hits), "pairs ->", out)
    for (kind, vb, sb), g in sorted(grp.items()): print("C", kind, vb, sb, "".join(sorted(g["faces"])))


main()
