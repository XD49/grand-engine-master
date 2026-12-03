"""Crown sweep v03: the v02 sweep run on v03b Open Bore v03 (the bronze bridge replaces the stone arch under each tower;
the crown itself is unchanged). v02 notes follow.
Crown sweep v02 (GM crown fix, spec v03b section 4a, office/gm 36c744ec + 7605abd6): the RAISED Governor and the drawn-in cage,
on BOTH shapes: Tall God v02 crown fix (ART_EngineTallGod_v02_crownfix_v01.blend) and v03b Open Bore v02 (ART_EngineV03b_OpenBore_v02.blend).
Turning sets per file: GOV REST (TG_gov_rest, balls hanging: the worst case), GOV FULL (TG_gov_full), CAGE (CrE hoops + ribs, the collar,
the beam mouth + ring, the Governor flange: they turn as one with the spindle). Pass mark: >= 0.3 m at every angle, to every still part.
GOV still set = everything not turning (the cage turns with it, so it is not a still part for the Governor); the CAGE still set leaves out
TG_body (the beam mouth is seated in the summit: the bearing seat). Also reports the Governor's highest point at full revs (Systems: FCamCut top).
Both blends are opened READ ONLY. Out: renders/ART_EngineV03b_crown_sweep_v02.json, renders/ART_EngineCrownFix_close_<shape>_v01.png.
v01 notes follow (the v01 sweep found v02 as built touching the towers at both revs).
Crown sweep for the Engine v03b board (GM spec v03b section 4): the Governor turned a full 360 deg about the centre axis, on BOTH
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
OUTJ = os.path.join(GBD, "renders", "ART_EngineV03b_crown_sweep_v03.json")
FILES = {"v03b": os.path.join(GBD, "ART_EngineV03b_OpenBore_v03.blend")}
def closep(v): return os.path.join(GBD, "renders", "ART_EngineCrownFix_close_%s_v02.png" % v)
for p in [OUTJ] + [closep(v) for v in FILES]:
    if os.path.exists(p): raise SystemExit("REFUSE: exists: " + p)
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

PASS_M = 0.3
REP = {"step_deg": STEP, "axis": "vertical through (0, 0)", "pass_mark_m": PASS_M, "cases": {}}
CAGE_P = ("CrE_", "Crown_TopCollar", "BeamMouthRing", "BeamMouth")
for ver, path in FILES.items():
    bpy.ops.wm.open_mainfile(filepath=path)
    for cn in ("TG_gov_rest", "TG_gov_full"):
        for o in bpy.data.collections[cn].objects: o.hide_viewport = False     # read only: evaluate the hidden pose in place
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
    gr = [o for o in bpy.data.collections["TG_gov_rest"].objects if o.type == "MESH"]
    gf = [o for o in bpy.data.collections["TG_gov_full"].objects if o.type == "MESH"]
    cage = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith(CAGE_P) and not o.hide_render] + [o for o in gf if o.name.endswith("_flange")]
    turning = {o.name for o in gr + gf + cage}
    vis = [o for o in bpy.data.objects if o.type == "MESH" and not o.hide_render]
    def is_still(o):
        n = o.name
        return n not in turning and not n.startswith(("Beam_core", "Beam_halo", "TG_gov_")) and "_puff" not in n and max((o.matrix_world @ Vector(c)).z for c in o.bound_box) > 20.0
    still_objs = [o for o in vis if is_still(o)]
    still = [(o.name,) + world_mesh(o, dg) for o in still_objs]
    still_cage = [t for t in still if t[0] != "TG_body"]
    sets = {"gov_rest": ([(o.name,) + world_mesh(o, dg) for o in gr if not o.name.endswith("_flange")], still, "TG_gov_rest (arms 10 deg, balls hanging)"),
            "gov_full": ([(o.name,) + world_mesh(o, dg) for o in gf if not o.name.endswith("_flange")], still, "TG_gov_full (arms 80 deg)"),
            "cage": ([(o.name,) + world_mesh(o, dg) for o in cage], still_cage, "cage drawn in to r 2.4 + collar + beam mouth + flange (TG_body = the seat, left out)")}
    for rev, (turn, st, how) in sets.items():
        rows, best, SV, MV = sweep(turn, st)
        key = "%s_%s" % (ver, rev)
        zt = [v.z for v in MV]; rt = [math.hypot(v.x, v.y) for v in MV]
        R = Matrix.Rotation(math.radians(best["deg"]), 3, "Z")
        sp = [[round(v.x, 2), round(v.y, 2), round(v.z, 2)] for v in SV if math.hypot(v.x, v.y) < 8.0 and 20.0 < v.z < 40.0]
        mp = [[round(c, 2) for c in (R @ v)] for v in MV]
        REP["cases"][key] = {"turning": how, "min_gap_m": best["gap_m"], "at_deg": best["deg"], "PASS": best["gap_m"] >= PASS_M, "worst": best,
                             "touching_deg": [r["deg"] for r in rows if r["gap_m"] == 0.0], "max_gap_m": max(r["gap_m"] for r in rows),
                             "turning_lowest_z": round(min(zt), 3), "turning_reach_r": round(max(rt), 3), "turning_top_z": round(max(zt), 3),
                             "reach_below_32_2": round(max([r for r, z in zip(rt, zt) if z < 32.2] or [0.0]), 3),
                             "curve": [(r["deg"], r["gap_m"]) for r in rows], "plot_still": sp[::max(1, len(sp) // 6000)], "plot_turn": mp[::max(1, len(mp) // 3000)]}
        print(key, "MIN", best["gap_m"], "at", best["deg"], best["still"], best["turning"], best["touching"][:4], flush=True)
    REP["%s_governor_highest_point_full_z" % ver] = REP["cases"]["%s_gov_full" % ver]["turning_top_z"]
    REP["still_parts_" + ver] = sorted(o.name for o in still_objs)
    # a close look at the crown, full revs, the turning parts in orange
    for o in gr: o.hide_viewport = True
    sc = bpy.context.scene
    mo = bpy.data.materials.new("SW_turning"); mo.use_nodes = True
    b = mo.node_tree.nodes.get("Principled BSDF"); b.inputs["Base Color"].default_value = (0.95, 0.45, 0.1, 1); b.inputs["Emission Color"].default_value = (0.95, 0.45, 0.1, 1); b.inputs["Emission Strength"].default_value = 0.3
    for o in gf + cage:
        for sl in o.material_slots: sl.link = "OBJECT"; sl.material = mo
    for o in bpy.data.objects:
        if "_puff" in o.name: o.hide_render = True
    cam_d = bpy.data.cameras.new("Cam_crown"); cam_d.lens = 40; cam = bpy.data.objects.new("Cam_crown", cam_d); sc.collection.objects.link(cam)
    cam.location = Vector((17.0, 9.0, 37.0)); cam.rotation_euler = (Vector((0, 0, 30.5)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1200, 800, 100
    sc.render.image_settings.file_format = "PNG"; sc.render.filepath = closep(ver); bpy.ops.render.render(write_still=True)
REP["ALL_PASS"] = all(c["PASS"] for c in REP["cases"].values())
with open(OUTJ, "w", encoding="utf-8") as f: json.dump(REP, f, indent=0, default=str)
print("ALL_PASS", REP["ALL_PASS"], "DONE", flush=True)
