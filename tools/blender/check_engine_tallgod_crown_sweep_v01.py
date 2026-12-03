"""Engine v03 Tall God v02: can the crown turn a full 360 deg without hitting anything? (Art fact check for the director, via the Lead)
Opens ART_EngineTallGod_v02.blend READ ONLY (never saved). Turns the crown parts about the vertical axis through (0, 0) in 1 deg steps
and measures the closest gap to everything that stands still near the summit (towers, flues, rings, rungs, crane wells, shutters,
folded cranes, basins, hatches, the body, the exhaust parts). Two turning sets:
  GOV  = the Governor flyball set as shown (rev state): Crown_Arm_rev*, Crown_Link_rev*, Crown_Ball_rev*, Crown_Sleeve_rev
  CAGE = the crown cage and top: CrE_hoop*, CrE_rib*, Crown_TopCollar, Crown_Cap, BeamMouthRing, BeamMouth
Gap = the least of (turning vertex -> still surface) and (still vertex -> turning surface); overlap = BVH face overlap (touching / passing through).
The light beam (Beam_core / Beam_halo) is a glow on the axis, not a part: left out. Idle / shift governor states sit in excluded collections: not swept.
Run: blender -b --factory-startup --python tools/blender/check_engine_tallgod_crown_sweep_v01.py
Out: renders/ART_EngineTallGod_crown_sweep_v01.json and renders/ART_EngineTallGod_crown_sweep_tight_v01.png.
Result (2026-12-04): the cage turns free (0.20 m to the tower rings once BeamMouth, seated in TG_body, is set aside); the governor arms /
links / balls hit all four towers from 17 deg off the built angle (free only +/-16 deg). Sheet: reports/board/img/Art - Engine v03 crown sweep v01.png
"""
import bpy, os, math, json
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
SRC = os.path.join(GBD, "ART_EngineTallGod_v02.blend")
OUTJ = os.path.join(GBD, "renders", "ART_EngineTallGod_crown_sweep_v01.json")
OUTR = os.path.join(GBD, "renders", "ART_EngineTallGod_crown_sweep_tight_v01.png")
for p in (OUTJ, OUTR):
    if os.path.exists(p): raise SystemExit("REFUSE: exists: " + p)
bpy.ops.wm.open_mainfile(filepath=SRC)
sc = bpy.context.scene; dg = bpy.context.evaluated_depsgraph_get()

def world_mesh(o):
    e = o.evaluated_get(dg); me = e.to_mesh(); mw = o.matrix_world
    vs = [mw @ v.co for v in me.vertices]; fs = [tuple(p.vertices) for p in me.polygons]; e.to_mesh_clear(); return vs, fs
GOV = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith(("Crown_Arm_rev", "Crown_Link_rev", "Crown_Ball_rev", "Crown_Sleeve_rev"))]
CAGE = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith(("CrE_hoop", "CrE_rib", "Crown_TopCollar", "Crown_Cap", "BeamMouthRing", "BeamMouth"))]
MOVING = set(o.name for o in GOV + CAGE)
def near_summit(o):
    ps = [o.matrix_world @ Vector(c) for c in o.bound_box]
    mx_z = max(p.z for p in ps); r_min = min(max(abs(p.x), abs(p.y)) for p in ps)
    return mx_z > 20.0 and o.visible_get() and o.hide_render is False
STILL = [o for o in bpy.data.objects if o.type == "MESH" and o.name not in MOVING and not o.name.startswith(("Beam_core", "Beam_halo", "Crown_", "CrE_")) and near_summit(o)]

def pack(objs):
    V, Fc, own = [], [], []
    for o in objs:
        vs, fs = world_mesh(o); off = len(V); V += vs; Fc += [tuple(off + i for i in f) for f in fs]; own += [o.name] * len(fs)
    return V, Fc, own
SV, SF, SOWN = pack(STILL); SB = BVHTree.FromPolygons(SV, SF)
# still vertices that could ever come near a turning part: radius 1.5 .. 7, z 21 .. 35
SV_near = [(i, v) for i, v in enumerate(SV) if 1.5 < math.hypot(v.x, v.y) < 7.0 and 21.0 < v.z < 35.0]
VOWN = {}
for fi, f in enumerate(SF):
    for i in f: VOWN.setdefault(i, SOWN[fi])

def sweep(objs, label, step=1.0):
    MV, MF, MOWN = pack(objs)
    rows = []; best = None
    for k in range(int(360 / step)):
        a = math.radians(k * step); R = Matrix.Rotation(a, 3, "Z")
        rv = [R @ v for v in MV]; MB = BVHTree.FromPolygons(rv, MF)
        ov = MB.overlap(SB)
        g, pa, pb, who_m, who_s = 1e9, None, None, None, None
        for vi, v in enumerate(rv):
            hit = SB.find_nearest(v, 3.0)
            if hit[0] is not None and hit[3] < g: g, pa, pb, who_s, who_m = hit[3], v, hit[0], SOWN[hit[2]], None
        for i, v in SV_near:
            hit = MB.find_nearest(v, 3.0)
            if hit[0] is not None and hit[3] < g: g, pa, pb, who_s, who_m = hit[3], hit[0], v, VOWN.get(i), MOWN[hit[2]]
        touching = sorted({(MOWN[a_], SOWN[b_]) for a_, b_ in ov})
        if touching: g = 0.0
        rows.append({"deg": k * step, "gap_m": round(g, 3), "touching": touching[:12], "n_touching_pairs": len(touching),
                     "still_part": who_s, "turning_part": who_m, "at": [round(c, 2) for c in (pa or Vector())]})
        if best is None or g < best["gap_m"] or (g == best["gap_m"] == 0.0 and len(touching) > best["n_touching_pairs"]): best = rows[-1]
    return rows, best

REP = {"source": "ART_EngineTallGod_v02.blend (read only)", "axis": "vertical through (0, 0)", "step_deg": 1.0,
       "still_parts": sorted(o.name for o in STILL), "gov_parts": sorted(o.name for o in GOV), "cage_parts": sorted(o.name for o in CAGE)}
for objs, lab in ((GOV, "GOV"), (CAGE, "CAGE")):
    rows, best = sweep(objs, lab)
    clear = [r["deg"] for r in rows if r["gap_m"] > 0]
    REP[lab] = {"min_gap_m": best["gap_m"], "at_deg": best["deg"], "worst": best,
                "touching_deg": [r["deg"] for r in rows if r["gap_m"] == 0.0], "max_gap_m": max(r["gap_m"] for r in rows),
                "gap_at_0deg_as_built": rows[0]["gap_m"], "curve": [(r["deg"], r["gap_m"]) for r in rows]}
    print(lab, "MIN", best["gap_m"], "at", best["deg"], best["touching"][:6], best["still_part"], best["turning_part"], flush=True)

# the tightest frame of the governor: turn it to the worst angle and render a close look from outside, above the summit
wdeg = REP["GOV"]["at_deg"]
for o in GOV: o.matrix_world = Matrix.Rotation(math.radians(wdeg), 4, "Z") @ o.matrix_world
bpy.context.view_layer.update()
pt = Vector(REP["GOV"]["worst"]["at"]) if REP["GOV"]["worst"]["at"] else Vector((3.3, 3.3, 30.5))
d = Vector((pt.x, pt.y, 0)).normalized()
side = Vector((-d.y, d.x, 0))
cam_d = bpy.data.cameras.new("Cam_sweep"); cam_d.lens = 35; cam = bpy.data.objects.new("Cam_sweep", cam_d); sc.collection.objects.link(cam)
cam.location = pt + d * 9.0 + side * 6.0 + Vector((0, 0, 5.0))
cam.rotation_euler = (pt - cam.location).to_track_quat("-Z", "Y").to_euler()
sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1200, 800, 100
sc.render.image_settings.file_format = "PNG"; sc.render.filepath = OUTR
# mark the turning set in orange so it reads
mo = bpy.data.materials.new("SW_turning"); mo.use_nodes = True
b = mo.node_tree.nodes.get("Principled BSDF"); b.inputs["Base Color"].default_value = (0.95, 0.45, 0.1, 1); b.inputs["Emission Color"].default_value = (0.95, 0.45, 0.1, 1); b.inputs["Emission Strength"].default_value = 0.3
for o in GOV:
    for s in o.material_slots: s.link = "OBJECT"; s.material = mo
bpy.ops.render.render(write_still=True)
REP["tight_frame"] = {"deg": wdeg, "camera": [round(c, 2) for c in cam.location], "look_at": [round(c, 2) for c in pt]}
with open(OUTJ, "w", encoding="utf-8") as f: json.dump(REP, f, indent=1, default=str)
print("DONE", flush=True)
