# PACK-V15 export: the pack from pack15_HIGH3.blend as one FBX on the player's skeleton (Body_B "Armature"), heat 0.
#  rigid on the Chest bone: chest (carved salvage + refitted back wall), grille_door (12-bar glow ring, m14_grille_glow), basket, fuel, embers (m14_embers),
#                           pk15_lash (rope lashings + rag pad, joined)
#  skinned to the coat's weights: pk15_harness (scrap board on the atlas + shoulder straps + anchor plates + waist rope, joined)
# Body_B itself is not exported (the player already has it). The ember light is not exported: Unity adds a point light at the basket (import note).
# usage: blender -b pack15_HIGH3.blend --python export_pack15.py -- <out_dir> <fbx name>
import bpy, sys, os
A = sys.argv[sys.argv.index("--") + 1:]; OUT, NAME = A[0], A[1]; os.makedirs(OUT, exist_ok=True)
OB = bpy.data.objects; sc = bpy.context.scene
def join(names, new):
    objs = [o for o in OB if o.type == "MESH" and o.name.startswith(names)]
    for o in bpy.context.selected_objects: o.select_set(False)
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    with bpy.context.temp_override(active_object=objs[0], selected_editable_objects=objs, selected_objects=objs): bpy.ops.object.join()
    objs[0].name = new; objs[0].data.name = new; return objs[0]
lash = join(("pk_rope", "pk_rag"), "pk15_lash")
harn = join(("pk_board", "pk_strap", "pk_tie"), "pk15_harness")
for o in (lash, harn):                                                       # one UV layer named atlas everywhere (flat-material parts get a dummy 0,0)
    if "atlas" not in o.data.uv_layers:
        o.data.uv_layers.new(name="atlas")
    for l in [l for l in o.data.uv_layers if l.name != "atlas"]: o.data.uv_layers.remove(l)
# anchor plates (pk_scrap) onto the atlas steel plate like the board; then drop every unused slot (the mob's embers carried 4 spare slots)
me = harn.data; ia = next(i for i, m in enumerate(me.materials) if m and m.name == "m15_atlas"); uv = me.uv_layers["atlas"].data
for p in me.polygons:
    m = me.materials[p.material_index]
    if m and m.name == "pk_scrap":
        p.material_index = ia
        for k, li in enumerate(p.loop_indices): uv[li].uv = (0.19 + 0.02 * (k in (1, 2)), 0.41 + 0.02 * (k in (2, 3)))
for n in ("chest", "grille_door", "basket", "fuel", "embers", "pk15_lash", "pk15_harness"):
    o = OB[n]
    me = o.data; used = sorted({p.material_index for p in me.polygons}); remap = {old: new for new, old in enumerate(used)}
    keep = [me.materials[i] for i in used]
    for p in me.polygons: p.material_index = remap[p.material_index]
    me.materials.clear()
    for m in keep: me.materials.append(m)
KEEP = ["chest", "grille_door", "basket", "fuel", "embers", "pk15_lash", "pk15_harness"]
for o in bpy.context.selected_objects: o.select_set(False)
ARM = OB["Armature"]; ARM.select_set(True)
for n in KEEP: OB[n].select_set(True)
tris = {n: sum(len(p.vertices) - 2 for p in OB[n].data.polygons) for n in KEEP}
mats = sorted({m.name for n in KEEP for m in OB[n].data.materials if m})
print("TRIS", tris, sum(tris.values())); print("MATS", mats)
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, NAME), use_selection=True, object_types={"ARMATURE", "MESH"}, add_leaf_bones=False,
                         bake_anim=False, mesh_smooth_type="FACE", apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", path_mode="STRIP")
print("FBX", os.path.join(OUT, NAME))
