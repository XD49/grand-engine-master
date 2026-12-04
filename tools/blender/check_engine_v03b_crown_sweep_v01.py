"""Crown sweep for the Engine v03b board (GM spec v03b section 4): the Governor turned a full 360 deg about the centre axis, on BOTH
Tall God v02 and v03b Open Bore, at low revs and at full revs; the closest gap to everything that stands still (towers, rings, flues,
crane heads, wells, the cage on v03b, the arches). Both blends are opened READ ONLY (never saved).

Turning sets
  v02  full revs = the rev pose as built (Crown_Arm_rev*, Crown_Link_rev*, Crown_Ball_rev*, Crown_Sleeve_rev). v02 has no posed low-revs
       set (the idle / shift parts sit unposed in excluded collections), so low revs = each rev arm and its ball swung in about its top
       pivot until the arm hangs 30 deg from vertical; links and sleeve left out (not re-solved: a reach check, not a rig).
       The v02 cage turns with it in v02's design; it was swept on its own in crown sweep v01 (0.20 m): left out here.
  v03b low / full = the TG_gov_low / TG_gov_full sets (45 / 75 deg). The flange sits on the fixed cage collar (the bearing seat): left out.
Still = every rendered mesh with its top above 20 m that is not turning; light (Beam_core / Beam_halo) and exhaust puff cards are not parts.
Gap = least of (turning vertex -> still surface) and (still vertex -> turning surface), BVH overlap = touching (gap 0). 2 deg steps.
Run:  blender -b --factory-startup --python tools/blender/check_engine_v03b_crown_sweep_v01.py
Out:  renders/ART_EngineV03b_crown_sweep_v01.json (results + plot points for the board sheet)
"""
import bpy, os, math, json
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
OUTJ = os.path.join(GBD, "renders", "ART_EngineV03b_crown_sweep_v01.json")
if os.path.exists(OUTJ): raise SystemExit("REFUSE: exists: " + OUTJ)
FILES = {"v02": os.path.join(GBD, "ART_EngineTallGod_v02.blend"), "v03b": os.path.join(GBD, "ART_EngineV03b_OpenBore_v01.blend")}
STEP = 2.0

def world_mesh(o, dg):
    e = o.evaluated_get(dg); me = e.to_mesh(); mw = o.matrix_world
    vs = [mw @ v.co for v in me.vertices]; fs = [tuple(p.vertices) for p in me.polygons]; e.to_mesh_clear(); return vs, fs

def pack(items):
    V, Fc, own = [], [], []
    for name, vs, fs in items:
        off = len(V); V += vs; Fc += [tuple(off + i for i in f) for f in fs]; own += [name] * len(fs)
    return V, Fc, own

def sweep(turn_items, still_items):
    SV, SF, SOWN = pack(still_items); SB = BVHTree.FromPolygons(SV, SF)
    VOWN = {}
    for fi, f in enumerate(SF):
        for i in f: VOWN.setdefault(i, SOWN[fi])
    MV, MF, MOWN = pack(turn_items)
    MVOWN = {}
    for fi, f in enumerate(MF):
        for i in f: MVOWN.setdefault(i, MOWN[fi])
    rmax = max(math.hypot(v.x, v.y) for v in MV) + 3.0; zlo = min(v.z for v in MV) - 3.0; zhi = max(v.z for v in MV) + 3.0
    SV_near = [(i, v) for i, v in enumerate(SV) if math.hypot(v.x, v.y) < rmax and zlo < v.z < zhi]
    rows = []; best = None
    for k in range(int(360 / STEP)):
        R = Matrix.Rotation(math.radians(k * STEP), 3, "Z"); rv = [R @ v for v in MV]; MB = BVHTree.FromPolygons(rv, MF)
        ov = MB.overlap(SB); g, pa, pb, ws, wm = 1e9, None, None, None, None
        for vi, v in enumerate(rv):
            h = SB.find_nearest(v, 4.0)
            if h[0] is not None and h[3] < g: g, pa, pb, ws, wm = h[3], v.copy(), h[0], SOWN[h[2]], MVOWN.get(vi)
        for i, v in SV_near:
            h = MB.find_nearest(v, 4.0)
            if h[0] is not None and h[3] < g: g, pa, pb, ws, wm = h[3], h[0], v.copy(), VOWN.get(i), MOWN[h[2]]
        touching = sorted({(MOWN[a], SOWN[b]) for a, b in ov})
        if touching: g = 0.0
        rows.append({"deg": k * STEP, "gap_m": round(g, 3), "touching": touching[:8], "n_touching": len(touching), "still": ws, "turning": wm,
                     "p_turn": [round(c, 3) for c in pa] if pa else None, "p_still": [round(c, 3) for c in pb] if pb else None})
        if best is None or g < best["gap_m"]: best = rows[-1]
    return rows, best, SV, MV

REP = {"step_deg": STEP, "axis": "vertical through (0, 0)", "cases": {}}
for ver, path in FILES.items():
    bpy.ops.wm.open_mainfile(filepath=path); dg = bpy.context.evaluated_depsgraph_get()
    vis = [o for o in bpy.data.objects if o.type == "MESH" and not o.hide_render]
    if ver == "v02":
        arms = [o for o in vis if o.name.startswith("Crown_Arm_rev")]; links = [o for o in vis if o.name.startswith("Crown_Link_rev")]
        balls = [o for o in vis if o.name.startswith("Crown_Ball_rev")]; sleeve = [o for o in vis if o.name.startswith("Crown_Sleeve_rev")]
        turning_names = {o.name for o in arms + links + balls + sleeve}
        skip = lambda n: n in turning_names or n.startswith(("Beam_core", "Beam_halo", "Crown_", "CrE_", "BeamMouth"))
        full = [(o.name,) + world_mesh(o, dg) for o in arms + links + balls + sleeve]
        # low revs: swing each arm (+ its nearest ball and link) in about its top pivot to 30 deg from vertical
        low = []; info = []
        for a in arms:
            av, af = world_mesh(a, dg)
            piv = min(av, key=lambda v: math.hypot(v.x, v.y) - 0.3 * v.z)
            ballo = min(balls, key=lambda b: (b.matrix_world.translation - piv).length if True else 0)
            bv, bf = world_mesh(ballo, dg); bc = sum(bv, Vector()) / len(bv)
            d = bc - piv; radial = Vector((d.x, d.y, 0)).normalized()
            th0 = math.atan2(Vector((d.x, d.y)).length, -d.z); th1 = math.radians(30.0)
            axis = Vector((0, 0, 1)).cross(radial).normalized()
            R = Matrix.Translation(piv) @ Matrix.Rotation(th0 - th1, 4, axis) @ Matrix.Translation(-piv)   # +angle about z x radial swings the arm in
            parts = [(a.name, av, af), (ballo.name, bv, bf)]
            for nm, vs, fs in parts: low.append((nm, [R @ v for v in vs], fs))
            info.append({"arm": a.name, "pivot": [round(c, 2) for c in piv], "theta_built_deg": round(math.degrees(th0), 1), "theta_low_deg": 30.0})
        sets = {"low": (low, {"how": "rev arms + balls swung in to 30 deg about their top pivots; links and sleeve left out (not re-solved: they sit inside the arms' reach)", "arms": info}), "full": (full, {"how": "the rev pose as built"})}
    else:
        gl = [o for o in bpy.data.collections["TG_gov_low"].objects if o.type == "MESH"]
        gf = [o for o in bpy.data.collections["TG_gov_full"].objects if o.type == "MESH"]
        assert gl and gf
        for o in gl: o.hide_viewport = False          # the low set is saved hidden: unhide (read only) so its placement is evaluated
        bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
        turning_names = {o.name for o in gl + gf}
        skip = lambda n: n in turning_names or n.startswith(("Beam_core", "Beam_halo")) or "_puff" in n
        sets = {"low": ([(o.name,) + world_mesh(o, dg) for o in gl if "flange" not in o.name], {"how": "TG_gov_low (arms 45 deg)", "left_out": "flange (seated on the cage collar)"}),
                "full": ([(o.name,) + world_mesh(o, dg) for o in gf if "flange" not in o.name], {"how": "TG_gov_full (arms 75 deg)", "left_out": "flange (seated on the cage collar)"})}
    still_objs = [o for o in vis if not skip(o.name) and max((o.matrix_world @ Vector(c)).z for c in o.bound_box) > 20.0]
    still = [(o.name,) + world_mesh(o, dg) for o in still_objs]
    for rev, (turn, how) in sets.items():
        rows, best, SV, MV = sweep(turn, still)
        key = "%s_%s" % (ver, rev)
        zt = [v.z for v in MV]; rt = [math.hypot(v.x, v.y) for v in MV]
        # plot points: still verts near the crown (decimated), turning verts at the worst angle
        R = Matrix.Rotation(math.radians(best["deg"]), 3, "Z")
        sp = [[round(v.x, 2), round(v.y, 2), round(v.z, 2)] for v in SV if math.hypot(v.x, v.y) < 8.0 and 24.0 < v.z < 40.0]
        mp = [[round(c, 2) for c in (R @ v)] for v in MV]
        REP["cases"][key] = {"turning": how, "min_gap_m": best["gap_m"], "at_deg": best["deg"], "worst": best,
                             "touching_deg": [r["deg"] for r in rows if r["gap_m"] == 0.0], "max_gap_m": max(r["gap_m"] for r in rows),
                             "turning_lowest_z": round(min(zt), 3), "turning_reach_r": round(max(rt), 3), "turning_top_z": round(max(zt), 3),
                             "reach_below_32_2": round(max([r for r, z in zip(rt, zt) if z < 32.2] or [0.0]), 3),
                             "curve": [(r["deg"], r["gap_m"]) for r in rows], "plot_still": sp[::max(1, len(sp) // 6000)], "plot_turn": mp[::max(1, len(mp) // 3000)]}
        print(key, "MIN", best["gap_m"], "at", best["deg"], best["still"], best["turning"], best["touching"][:4], flush=True)
    REP["still_parts_" + ver] = sorted(o.name for o in still_objs)
with open(OUTJ, "w", encoding="utf-8") as f: json.dump(REP, f, indent=0, default=str)
print("DONE", flush=True)
