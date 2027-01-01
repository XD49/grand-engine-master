# MANNEQUIN-4 (Art, 1 Jan 2027): soften the sharp edges where the legs meet the body and at the shoulders.
# blender -b ArtSource/Characters/BaseMesh/v03_zones/Mannequin_v03_zoned.blend --python soften_joints_v04.py -- <out_dir>
# v03 stays untouched. Skeleton frozen (names, heads, tails asserted unchanged). Same 15 zones, same seams (welded, then split).
# Method: join the zones, weld the seams, bevel (1 segment) only the steep edges in the hip band and round each armhole,
# relax those verts, copy the weights back from the old surface, split by zone material, flat face shading as before.
import bpy, bmesh, os, sys, math
from mathutils import Vector
OUT = sys.argv[sys.argv.index("--") + 1:][0]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene
arm = next(o for o in sc.objects if o.type == "ARMATURE")
bones_before = [(b.name, tuple(round(c, 6) for c in b.head_local), tuple(round(c, 6) for c in b.tail_local)) for b in arm.data.bones]
zones = [o for o in sc.objects if o.type == "MESH" and o.name.startswith("Body_")]
tris_before = sum(len(p.vertices) - 2 for o in zones for p in o.data.polygons)

# keep an untouched copy of the surface for the weight transfer
bpy.ops.object.select_all(action="DESELECT")
for o in zones: o.select_set(True)
bpy.context.view_layer.objects.active = zones[0]
bpy.ops.object.duplicate(); ref_parts = list(bpy.context.selected_objects); bpy.ops.object.join(); ref = bpy.context.object; ref.name = "ref_v03"
for m in list(ref.modifiers): ref.modifiers.remove(m)
bpy.ops.object.select_all(action="DESELECT")
for o in zones: o.select_set(True)
bpy.context.view_layer.objects.active = zones[0]
bpy.ops.object.join(); body = bpy.context.object; body.name = "body_v04"

me = body.data
if "custom_normal" in me.attributes: me.attributes.remove(me.attributes["custom_normal"])
bm = bmesh.new(); bm.from_mesh(me)
bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)          # weld the seams

def in_shoulder(c): return 0.12 < abs(c.x) < 0.32 and c.y > 1.33 and c.y < 1.56
def in_hip(c): return 0.84 < c.y < 1.11 and not (abs(c.x) < 0.07 and c.y < 0.97 and c.z > 0.03)   # front crotch stays as it was
def region(c): return in_shoulder(c) or in_hip(c)
ANG = math.radians(32)
edges = [e for e in bm.edges if len(e.link_faces) == 2 and all(region(v.co) for v in e.verts) and e.calc_face_angle(0) > ANG]
print("BEVEL EDGES", len(edges))
res = bmesh.ops.bevel(bm, geom=edges, offset=0.014, offset_type="OFFSET", segments=1, profile=0.5, affect="EDGES", clamp_overlap=True)
newf = set(res["faces"])
from collections import Counter
for _ in range(3):               # each new bevel face joins the zone of the old faces around it
    for f in list(newf):
        c = Counter(g.material_index for e in f.edges for g in e.link_faces if g not in newf)
        if c: f.material_index = c.most_common(1)[0][0]; newf.discard(f)
print("UNASSIGNED BEVEL FACES", len(newf))
moved = {v for v in bm.verts if region(v.co)}
for _ in range(3):
    bmesh.ops.smooth_vert(bm, verts=list(moved), factor=0.45, use_axis_x=True, use_axis_y=True, use_axis_z=True)
# the one vertex of the armhole ring that jutted out at the back (x +-0.244, z -0.069): smoothing pulls it in; report where it went
for v in bm.verts:
    if 0.20 < abs(v.co.x) < 0.26 and 1.40 < v.co.y < 1.45 and v.co.z < -0.05: print("BACK ARMHOLE VERT", tuple(round(c, 3) for c in v.co))
bm.to_mesh(me); bm.free()

# weights back from the old surface (unchanged verts get their own weights back exactly)
for g in ref.vertex_groups:
    if g.name not in body.vertex_groups: body.vertex_groups.new(name=g.name)
dt = body.modifiers.new("wt", "DATA_TRANSFER"); dt.object = ref; dt.use_vert_data = True
dt.data_types_verts = {"VGROUP_WEIGHTS"}; dt.vert_mapping = "POLYINTERP_NEAREST"
dt.layers_vgroup_select_src = "ALL"; dt.layers_vgroup_select_dst = "NAME"
bpy.context.view_layer.objects.active = body
body.modifiers.move(body.modifiers.find("wt"), 0)
bpy.ops.object.modifier_apply(modifier="wt")
nowt = sum(1 for v in me.vertices if sum(g.weight for g in v.groups) < 0.5)
print("VERTS WITH WEAK WEIGHTS", nowt)
bpy.data.objects.remove(ref)

# split by zone material, flat faces (the game draws flat faces)
for p in me.polygons: p.use_smooth = False
bpy.ops.object.select_all(action="DESELECT"); body.select_set(True)
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.mesh.separate(type="MATERIAL"); bpy.ops.object.mode_set(mode="OBJECT")
zobjs = {}
for o in [o for o in sc.objects if o.type == "MESH"]:
    keep = o.data.materials[o.data.polygons[0].material_index]
    o.data.materials.clear(); o.data.materials.append(keep)
    for p in o.data.polygons: p.material_index = 0
    z = keep.name[5:]; o.name = o.data.name = "Body_" + z; zobjs[z] = o
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS"); bm.to_mesh(o.data); bm.free()
    for g in list(o.vertex_groups):
        if not any(g.index in [x.group for x in v.groups] for v in o.data.vertices): o.vertex_groups.remove(g)
tris_after = sum(len(p.vertices) - 2 for o in zobjs.values() for p in o.data.polygons)
pos = {}
for z, o in zobjs.items():
    for v in o.data.vertices: pos.setdefault(tuple(round(c, 5) for c in (o.matrix_world @ v.co)), []).append((z, v.index))
seams = [l for l in pos.values() if len({z for z, _ in l}) > 1]
wdiff = 0.0
for l in seams:
    ws = [{zobjs[z].vertex_groups[g.group].name: g.weight for g in zobjs[z].data.vertices[i].groups if g.weight > 1e-4} for z, i in l]
    for w in ws[1:]:
        for k in set(w) | set(ws[0]): wdiff = max(wdiff, abs(w.get(k, 0) - ws[0].get(k, 0)))
rep = [f"tris v03 {tris_before} -> v04 {tris_after}", f"zones {len(zobjs)}", f"seam vertex sets {len(seams)}, max seam weight difference {wdiff:.5f}",
       f"zone tris { {z: sum(len(p.vertices) - 2 for p in o.data.polygons) for z, o in sorted(zobjs.items())} }"]
print("\n".join(rep))
with open(os.path.join(OUT, "mesh_report.txt"), "w") as f: f.write("\n".join(rep) + "\n")
assert [(b.name, tuple(round(c, 6) for c in b.head_local), tuple(round(c, 6) for c in b.tail_local)) for b in arm.data.bones] == bones_before
bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True)
for o in zobjs.values(): o.select_set(True)
bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, "Mannequin_v04_zoned.fbx"), use_selection=True, object_types={"ARMATURE", "MESH"},
                         apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", use_armature_deform_only=False,
                         add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", primary_bone_axis="Y", secondary_bone_axis="X")
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "Mannequin_v04_zoned.blend"))
print("DONE")
