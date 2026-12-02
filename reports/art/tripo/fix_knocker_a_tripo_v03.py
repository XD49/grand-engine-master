"""Tripo v03 fix: clean a raw Tripo Knocker model in Blender (CPU only, no render, no paid step).
Steps: join + apply, weld seam duplicates, drop loose bits, fill small holes, dissolve degenerates, make normals
consistent, (optional) decimate to a triangle budget with UV seams kept, smooth by angle, export.
Orientation and scale stay as Tripo sent them (the compare script turns it to +X and scales it to 5.0 m).
Run: blender.exe -b --factory-startup --python reports/art/tripo/fix_knocker_a_tripo_v03.py -- <in model> <tag> [--analyse]
  writes reports/art/tripo/testC-v03/knocker_a_tripo_<tag>.(glb|fbx)  (fbx when the input has quads, so quads survive)
         reports/art/tripo/renders/fixstats_<tag>.json
  refuses an existing tag; --analyse prints the island/hole report and writes nothing.
Settings per model are in CFG below (by tag prefix).
"""
import bpy, bmesh, os, sys, json, time
from mathutils import Vector

T0 = time.time()
HERE = os.path.dirname(os.path.abspath(__file__))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
SRC = os.path.abspath(ARGS[0]); TAG = ARGS[1]; ANALYSE = "--analyse" in ARGS
ODIR = os.path.join(HERE, "testC-v03"); RDIR = os.path.join(HERE, "renders")
QUAD_IN = SRC.lower().endswith(".fbx")
OUT = os.path.join(ODIR, "knocker_a_tripo_%s.%s" % (TAG, "fbx" if QUAD_IN else "glb"))
STATS = os.path.join(RDIR, "fixstats_%s.json" % TAG)
if not ANALYSE and (os.path.exists(OUT) or os.path.exists(STATS)): sys.exit("exists: pick a new tag, never overwrite")

# all sizes are fractions of the model height H
CFG = {
    "smart": dict(weld=0.002, loose_diag=0.03, loose_verts=0, hole_sides=24, hole_perim=0.6, tri_budget=None),
    "quad":  dict(weld=0.002, loose_diag=0.03, loose_verts=0, hole_sides=24, hole_perim=0.6, tri_budget=5000),
}
cfg = next(v for k, v in CFG.items() if k in TAG)

# ---- import into an empty scene ----
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
if QUAD_IN: bpy.ops.import_scene.fbx(filepath=SRC)
else: bpy.ops.import_scene.gltf(filepath=SRC)
meshes = [o for o in bpy.data.objects if o.type == "MESH"]
bpy.ops.object.select_all(action="DESELECT")
for o in meshes: o.select_set(True)
bpy.context.view_layer.objects.active = meshes[0]
if len(meshes) > 1: bpy.ops.object.join()
K = bpy.context.view_layer.objects.active
bpy.ops.object.parent_clear(type="CLEAR_KEEP_TRANSFORM")
for o in list(bpy.data.objects):
    if o is not K: bpy.data.objects.remove(o)
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
bb = [Vector(c) for c in K.bound_box]; H = max(v.z for v in bb) - min(v.z for v in bb)

def islands(bm):
    bm.verts.ensure_lookup_table(); seen = set(); out = []
    for v in bm.verts:
        if v in seen: continue
        stack = [v]; grp = []; seen.add(v)
        while stack:
            x = stack.pop(); grp.append(x)
            for e in x.link_edges:
                y = e.other_vert(x)
                if y not in seen: seen.add(y); stack.append(y)
        out.append(grp)
    return out

def diag(grp):
    xs = [v.co for v in grp]
    mn = Vector((min(c.x for c in xs), min(c.y for c in xs), min(c.z for c in xs)))
    mx = Vector((max(c.x for c in xs), max(c.y for c in xs), max(c.z for c in xs)))
    return (mx - mn).length

def boundary_loops(bm):
    edges = {e for e in bm.edges if e.is_boundary}; loops = []
    while edges:
        e0 = edges.pop(); loop = {e0}; stack = [e0]
        while stack:
            e = stack.pop()
            for v in e.verts:
                for e2 in v.link_edges:
                    if e2 in edges: edges.discard(e2); loop.add(e2); stack.append(e2)
        loops.append(loop)
    return loops

def health(bm):
    isl = islands(bm)
    return dict(tris=sum(len(f.verts) - 2 for f in bm.faces), faces=len(bm.faces),
                quads=sum(1 for f in bm.faces if len(f.verts) == 4), verts=len(bm.verts),
                shells=len(isl), shells_under_20v=sum(1 for g in isl if len(g) < 20),
                open_edges=sum(1 for e in bm.edges if e.is_boundary),
                non_manifold=sum(1 for e in bm.edges if not e.is_manifold), holes=len(boundary_loops(bm)))

bm = bmesh.new(); bm.from_mesh(K.data)
raw = health(bm)
log = []

# 1. weld seam duplicates / touching shells
r = bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=cfg["weld"] * H)
after_weld = health(bm); log.append("weld %.4f H: %d -> %d verts, %d -> %d shells" % (cfg["weld"], raw["verts"], after_weld["verts"], raw["shells"], after_weld["shells"]))

# 2. loose bits: small shells (few verts or tiny box)
isl = islands(bm)
if ANALYSE:
    ds = sorted(((len(g), round(diag(g) / H, 4)) for g in isl), key=lambda t: -t[0])
    print("ISLANDS", len(ds), ds[:40]); print("SMALL", ds[-60:])
drop = [g for g in isl if len(g) < cfg["loose_verts"] or diag(g) < cfg["loose_diag"] * H]
dropped_v = sum(len(g) for g in drop)
bmesh.ops.delete(bm, geom=[v for g in drop for v in g], context="VERTS")
log.append("loose: removed %d shells (%d verts)" % (len(drop), dropped_v))

# 3. degenerate faces/edges, duplicate faces (same verts twice = a fan edge), wire edges, loose verts
bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=0.00002 * H)
seenf = {}; dup = []; bm.verts.index_update()
for f in bm.faces:
    k = frozenset(v.index for v in f.verts)
    if k in seenf: dup.append(f)
    else: seenf[k] = f
if dup: bmesh.ops.delete(bm, geom=dup, context="FACES_ONLY")
wire = [e for e in bm.edges if not e.link_faces]
if wire: bmesh.ops.delete(bm, geom=wire, context="EDGES")
lv = [v for v in bm.verts if not v.link_faces]
if lv: bmesh.ops.delete(bm, geom=lv, context="VERTS")
if ANALYSE:
    print("EDGEKINDS", dict(boundary=sum(1 for e in bm.edges if len(e.link_faces) == 1), fan=sum(1 for e in bm.edges if len(e.link_faces) > 2),
                            nm_verts=sum(1 for v in bm.verts if not v.is_manifold)))
log.append("cleanup: %d duplicate faces, %d wire edges, %d loose verts removed" % (len(dup), len(wire), len(lv)))

# 4. fill small holes (sides and perimeter limits); big openings are left alone
loops = boundary_loops(bm)
if ANALYSE:
    print("HOLES", len(loops), sorted(((len(l), round(sum(e.calc_length() for e in l) / H, 3)) for l in loops), key=lambda t: -t[0])[:40])
small = [l for l in loops if len(l) <= cfg["hole_sides"] and sum(e.calc_length() for e in l) <= cfg["hole_perim"] * H]
filled = 0
for l in small:
    res = bmesh.ops.holes_fill(bm, edges=list(l), sides=cfg["hole_sides"]); filled += 1 if res["faces"] else 0
new_faces = [f for f in bm.faces if len(f.verts) > 4]
if new_faces: bmesh.ops.triangulate(bm, faces=new_faces)  # no n-gons in game meshes
log.append("holes: %d found, %d small filled, %d left open" % (len(loops), filled, len(loops) - filled))

# 5. consistent outward normals
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
bm.to_mesh(K.data); K.data.update(); bm.free()

# 6. triangle budget: collapse decimate, keep UV seams so the texture still lines up
def count_tris(me): return sum(len(p.vertices) - 2 for p in me.polygons)
if cfg["tri_budget"] and count_tris(K.data) > cfg["tri_budget"]:
    t_before = count_tris(K.data)
    md = K.modifiers.new("dec", "DECIMATE"); md.decimate_type = "COLLAPSE"; md.delimit = {"UV", "SEAM"}
    md.use_collapse_triangulate = False; md.ratio = cfg["tri_budget"] / t_before
    for _ in range(6):  # nudge the ratio to land near the budget
        dg = bpy.context.evaluated_depsgraph_get(); ev = K.evaluated_get(dg); t_now = count_tris(ev.to_mesh()); ev.to_mesh_clear()
        if abs(t_now - cfg["tri_budget"]) < 0.03 * cfg["tri_budget"]: break
        md.ratio = min(1.0, md.ratio * cfg["tri_budget"] / max(t_now, 1))
    bpy.ops.object.modifier_apply(modifier=md.name)
    log.append("decimate: %d -> %d tris (UV delimit)" % (t_before, count_tris(K.data)))

# 7. normals: drop imported custom normals, smooth by angle (hard edges on plates)
if K.data.has_custom_normals: bpy.ops.mesh.customdata_custom_splitnormals_clear()
bpy.ops.object.shade_smooth_by_angle(angle=0.6109)  # 35 deg

bm = bmesh.new(); bm.from_mesh(K.data); fin = health(bm); bm.free()
print("RAW", raw); print("FIXED", fin); [print("LOG", s) for s in log]
if ANALYSE: sys.exit(0)

os.makedirs(ODIR, exist_ok=True)
bpy.ops.object.select_all(action="DESELECT"); K.select_set(True); K.name = "KnockerTripoFix"
if QUAD_IN:
    bpy.ops.export_scene.fbx(filepath=OUT, use_selection=True, path_mode="COPY", embed_textures=True, mesh_smooth_type="FACE")
else:
    bpy.ops.export_scene.gltf(filepath=OUT, use_selection=True, export_format="GLB")
st = dict(source=os.path.basename(SRC), out=os.path.basename(OUT), cfg=cfg, height_units=round(H, 4), raw=raw, fixed=fin, log=log,
          cpu_seconds=round(time.time() - T0, 1))
json.dump(st, open(STATS, "w"), indent=1); print("WROTE", OUT, STATS)
