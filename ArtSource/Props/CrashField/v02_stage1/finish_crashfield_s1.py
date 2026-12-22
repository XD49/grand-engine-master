# ART-CRASH-2 step 3 of 3: one material per prop, FBX per variant at the origin, and the .blend.
#   blender -b <work>/stage.blend -P finish_crashfield_s1.py -- <work folder>
import bpy, bmesh, os, sys, json
from mathutils import Vector as V
W = sys.argv[sys.argv.index("--")+1]; HERE = os.path.dirname(os.path.abspath(__file__)); I = json.load(open(W+"/info.json")); ST = I["stats"]
MT = {}
for fam in I["res"]:
    m = bpy.data.materials.new(fam); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; MT[fam] = m
    def im(s, cs):
        n = t.nodes.new("ShaderNodeTexImage"); n.image = bpy.data.images.load(f"{HERE}/tex/{fam}_{s}.png"); n.image.colorspace_settings.name = cs; n.interpolation = "Linear"
        if s == "MS": n.image.alpha_mode = "CHANNEL_PACKED"
        return n
    a, n, ms = im("A", "sRGB"), im("N", "Non-Color"), im("MS", "Non-Color"); nm = t.nodes.new("ShaderNodeNormalMap"); iv = t.nodes.new("ShaderNodeInvert")
    t.links.new(a.outputs[0], b.inputs["Base Color"]); t.links.new(n.outputs[0], nm.inputs["Color"]); t.links.new(nm.outputs[0], b.inputs["Normal"])
    t.links.new(ms.outputs[0], b.inputs["Metallic"]); t.links.new(ms.outputs[1], iv.inputs["Color"]); t.links.new(iv.outputs[0], b.inputs["Roughness"])
bpy.context.preferences.filepaths.save_version = 0
for i, (n, s) in enumerate(ST.items()):
    o = bpy.data.objects[n]; me = o.data; me.polygons.foreach_set("material_index", [0]*len(me.polygons)); me.materials.clear(); me.materials.append(MT[s["texset"]])
    bm = bmesh.new(); bm.from_mesh(me); seen = {}                     # two faces on the same three corners are a zero-thickness fin left by the union
    for f in bm.faces: seen.setdefault(frozenset(v.index for v in f.verts), []).append(f)
    fin = [f for g in seen.values() if len(g) > 1 for f in g]
    if fin:
        print("FIN", n, len(fin), [round(f.calc_area()*1e4, 2) for f in fin], [f.normal.to_tuple(2) for f in fin]); bmesh.ops.delete(bm, geom=fin, context="FACES"); bm.to_mesh(me)
    s["tris"] = len(bm.faces); s["verts"] = len(bm.verts); s["open_edges"] = sum(1 for e in bm.edges if len(e.link_faces) == 1); bm.free()
    if "cp" in me.attributes: me.attributes.remove(me.attributes["cp"])
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=f"{HERE}/{n}.fbx", use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=False,
                             object_types={"MESH"}, add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", path_mode="RELATIVE")
for i, (n, s) in enumerate(ST.items()):                              # a row for viewing, with a named empty on every hinge
    o = bpy.data.objects[n]; o.location = ((i-5)*1.7, 0, 0)
    for k in ("lid_hinge", "door_hinge_bottom", "door_hinge_top"):
        if k in s: e = bpy.data.objects.new(f"{n}_{k}", None); e.empty_display_size = .08; bpy.context.scene.collection.objects.link(e); e.parent = o; e.location = s[k]
for m in list(bpy.data.materials):
    if m.users == 0: bpy.data.materials.remove(m)
bpy.context.scene.render.engine = "BLENDER_EEVEE"
bpy.ops.wm.save_as_mainfile(filepath=HERE+"/CrashField_v02_stage1.blend", compress=True, relative_remap=True)
json.dump(ST, open(HERE+"/stats.json", "w"), indent=1)
