# SLIM-1 export (director 12-15 via Lead): v16 slim Stoker -> ONE skinned mesh with rigid weights (1 bone per moving part, weight 1.0).
# 1. heat 0 (as export15tex.py), 2. parts that never move against each other are merged (basket + embers + fuel -> chest, hips -> torso,
# feet -> ankles), 3. one bone per remaining part, bone pose = the part's world matrix every frame (copy transforms, baked 1..101),
# 4. every part's verts bound as N1 @ v (N1 = the part's frame-1 world matrix without scale; the heel springs carry the stretch as bone scale),
# 5. CHECK: skinned verts vs the object rig on every frame 1..101 -> max error printed and written to the json (must be ~0),
# 6. FBX: armature + 1 mesh, one baked take 1..101.
# usage: blender -b wired.blend --python export16.py -- <out.blend> <out_dir> <fbx name> <out.json>
import bpy, os, sys, json, bmesh
from mathutils import Matrix, Vector
A = sys.argv[sys.argv.index("--") + 1:]; OUTB, OD, FBXN, OUTJ = A[0], A[1], A[2], A[3]; os.makedirs(OD, exist_ok=True)
OB = bpy.data.objects; sc = bpy.context.scene; VL = bpy.context.view_layer
F0, F1 = 1, 101
sc.frame_set(F0)
# ---- 1. heat 0
R = bpy.data.materials["m14_grille_glow"].node_tree.nodes["Principled BSDF"]; E = bpy.data.materials["m14_embers"].node_tree.nodes["Principled BSDF"]
R.inputs["Base Color"].default_value = (0.030, 0.027, 0.025, 1); R.inputs["Roughness"].default_value = 0.85; R.inputs["Emission Strength"].default_value = 0.0
E.inputs["Emission Strength"].default_value = 0.0
for l in [o for o in OB if o.type == "LIGHT" and o.name.startswith("emberL")]: l.data.energy = 0.0
for m in ("m14_grille_glow", "m14_embers"): bpy.data.materials[m]["heat_formula"] = "v16: see ArtSource/Characters/Stoker/G/v16/IMPORT_NOTE_v16.md"
# ---- 2. merge rigid children into their parent (they have no keys and no constraints)
MERGE = [("embers", "chest"), ("fuel", "chest"), ("basket", "chest"), ("hip_L", "torso"), ("hip_R", "torso"), ("foot_L", "ankle_L"), ("foot_R", "ankle_R")]
def append_mesh(dst, src):
    T = dst.matrix_world.inverted() @ src.matrix_world
    b = bmesh.new(); b.from_mesh(dst.data); b2 = bmesh.new(); b2.from_mesh(src.data); b2.transform(T)
    if T.determinant() < 0: bmesh.ops.reverse_faces(b2, faces=b2.faces)
    names = [m.name for m in dst.data.materials]
    for m in src.data.materials:
        if m.name not in names: dst.data.materials.append(m); names.append(m.name)
    remap = [names.index(m.name) for m in src.data.materials]
    uvs = b2.loops.layers.uv.active; uvd = b.loops.layers.uv.active
    vm = {v: b.verts.new(v.co) for v in b2.verts}
    for f in b2.faces:
        nf = b.faces.new([vm[v] for v in f.verts]); nf.material_index = remap[f.material_index] if remap else 0; nf.smooth = f.smooth
        if uvs and uvd:
            for l0, l1 in zip(f.loops, nf.loops): l1[uvd].uv = l0[uvs].uv
    b.to_mesh(dst.data); b.free(); b2.free()
for c, p in MERGE:
    co, po = OB[c], OB[p]
    for k in list(co.children):
        mw = k.matrix_world.copy(); k.parent = po; k.matrix_world = mw
    append_mesh(po, co); bpy.data.objects.remove(co)
VL.update()
PARTS = [o for o in OB if o.type == "MESH" and not o.name.startswith("_")]
print("PARTS", len(PARTS), [o.name for o in PARTS])
# ---- 3. armature: one bone per part (rest = the part's frame-1 world matrix without scale), parented like the objects
sc.frame_set(F0); VL.update()
N1 = {o.name: Matrix.LocRotScale(*(lambda d: (d[0], d[1], Vector((1, 1, 1))))(o.matrix_world.decompose())) for o in PARTS}
arm = bpy.data.armatures.new("Stoker_Armature"); AO = bpy.data.objects.new("Stoker_Armature", arm); sc.collection.objects.link(AO)
VL.objects.active = AO; bpy.ops.object.mode_set(mode="EDIT")
EB = {}
for o in PARTS:
    e = arm.edit_bones.new(o.name); e.head = (0, 0, 0); e.tail = (0, 0.05, 0); e.matrix = N1[o.name]; EB[o.name] = e
def bone_parent(o):
    p = o.parent
    while p is not None and p.name not in EB: p = p.parent
    return p
for o in PARTS:
    p = bone_parent(o)
    if p is not None: EB[o.name].parent = EB[p.name]
bpy.ops.object.mode_set(mode="POSE")
for o in PARTS:
    c = AO.pose.bones[o.name].constraints.new("COPY_TRANSFORMS"); c.target = o
bpy.ops.pose.select_all(action="SELECT")
bpy.ops.nla.bake(frame_start=F0, frame_end=F1, step=1, only_selected=False, visual_keying=True, clear_constraints=True, clear_parents=False, use_current_action=False, bake_types={"POSE"})
bpy.ops.object.mode_set(mode="OBJECT")
AO.animation_data.action.name = "Stoker_take_1_101"
# ---- 4. one mesh: every part bound as N1 @ v, vertex group = its bone, weight 1
sc.frame_set(F0); VL.update()
me = bpy.data.meshes.new("Stoker_v16"); MO = bpy.data.objects.new("Stoker_v16", me); sc.collection.objects.link(MO)
bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap"); dl = bm.verts.layers.deform.verify()
MATS = []; GIDX = {}
for o in PARTS:
    g = MO.vertex_groups.new(name=o.name); GIDX[o.name] = g.index
    b2 = bmesh.new(); b2.from_mesh(o.data); b2.transform(N1[o.name])          # local verts -> N1 @ v_local
    su = b2.loops.layers.uv.active
    used = {f.material_index for f in b2.faces}                              # only materials that faces use (wire15tex left old slots behind)
    for i, m in enumerate(o.data.materials):
        if i in used and m.name not in [x.name for x in MATS]: MATS.append(m)
    rem = [([x.name for x in MATS].index(m.name) if i in used else 0) for i, m in enumerate(o.data.materials)]
    vm = {}
    for v in b2.verts:
        nv = bm.verts.new(v.co); nv[dl][g.index] = 1.0; vm[v] = nv
    for f in b2.faces:
        nf = bm.faces.new([vm[v] for v in f.verts]); nf.material_index = rem[f.material_index] if rem else 0; nf.smooth = f.smooth
        if su:
            for l0, l1 in zip(f.loops, nf.loops): l1[uvl].uv = l0[su].uv
    b2.free()
bm.to_mesh(me); bm.free()
for m in MATS: me.materials.append(m)
MO.parent = AO; md = MO.modifiers.new("Armature", "ARMATURE"); md.object = AO
# lights (emberL) follow the chest bone
for l in [o for o in OB if o.type == "LIGHT"]:
    mw = l.matrix_world.copy(); l.parent = AO; l.parent_type = "BONE"; l.parent_bone = "chest"; l.matrix_world = mw
# ---- 5. check against the object rig
def world_verts(o): return [o.matrix_world @ v.co for v in o.data.vertices]
err = 0.0; worst = None
for f in range(F0, F1 + 1):
    sc.frame_set(f); VL.update()
    dg = bpy.context.evaluated_depsgraph_get(); ev = MO.evaluated_get(dg); em = ev.to_mesh()
    W = [MO.matrix_world @ v.co for v in em.vertices]; ev.to_mesh_clear()
    k = 0
    for o in PARTS:
        for p in world_verts(o):
            d = (W[k] - p).length
            if d > err: err, worst = d, (f, o.name)
            k += 1
print("SKIN_CHECK max error m", err, worst)
# ---- 6. drop the object rig, save, export
for o in PARTS: bpy.data.objects.remove(o)
for o in [o for o in OB if o.type == "EMPTY"]: bpy.data.objects.remove(o)
sc.frame_set(F0)
tris = sum(len(p.vertices) - 2 for p in me.polygons)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True); print("SAVED", OUTB)
bpy.ops.object.select_all(action="DESELECT")
for o in (AO, MO): o.select_set(True)
for l in [o for o in OB if o.type == "LIGHT"]: l.select_set(True)
fbx = os.path.join(OD, FBXN)
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={"ARMATURE", "MESH", "LIGHT"}, apply_scale_options="FBX_SCALE_ALL",
    axis_forward="-Z", axis_up="Y", use_custom_props=True, colors_type="LINEAR", mesh_smooth_type="FACE", add_leaf_bones=False,
    primary_bone_axis="Y", secondary_bone_axis="X", use_armature_deform_only=True,
    bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0,
    bake_anim_simplify_factor=0.0, path_mode="COPY", embed_textures=True)
json.dump({"skin_check_max_error_m": err, "worst": worst, "bones": len(PARTS), "parts": [o for o in GIDX], "merged": MERGE, "tris": tris,
           "materials": [m.name for m in MATS], "fbx_bytes": os.path.getsize(fbx)}, open(OUTJ, "w"), indent=1)
print("FBX", fbx, os.path.getsize(fbx), "TRIS", tris, "MATS", [m.name for m in MATS])
