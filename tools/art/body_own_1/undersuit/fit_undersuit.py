# BODY-OWN-1 / UNDER-1: textures on, skin to the Mixamo skeleton, poses from Coder 5's clips, proof renders, outline data.
#   blender -b <work>/stage.blend -P fit_undersuit.py -- <work folder> <render folder>
# Weights come from OUR inner form (BodyOwn_v01, built from v03's numbers only), skinned here by Blender's bone heat; nothing is taken from v03's surface.
# The glove liners keep hand D2's own hand-set weights. v03's parts are loaded at the very end, hidden, only to project their outline for the Lead.
import bpy, sys, os, math, json
import numpy as np
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
from mathutils.interpolate import poly_3d_calc
from bpy_extras.object_utils import world_to_camera_view
HP = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HP + "/../../../.."); CH = ROOT + "/ArtSource/Characters/BaseMesh"
W, OUT = sys.argv[sys.argv.index("--") + 1:][:2]; os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; I = json.load(open(W + "/info.json"))
FAM = list(I["res"]); G = [bpy.data.objects[n] for n in FAM]
for o in list(sc.objects):
    if o not in G: bpy.data.objects.remove(o)
# ---- one material per piece, the painted A / N / MS
for o in G:
    m = bpy.data.materials.new(o.name); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]
    def im(s, cs):
        n = t.nodes.new("ShaderNodeTexImage"); n.image = bpy.data.images.load(f"{W}/tex/{o.name}_{s}.png"); n.image.colorspace_settings.name = cs
        if s == "MS": n.image.alpha_mode = "CHANNEL_PACKED"
        return n
    a, n, ms = im("A", "sRGB"), im("N", "Non-Color"), im("MS", "Non-Color"); nm = t.nodes.new("ShaderNodeNormalMap"); iv = t.nodes.new("ShaderNodeInvert")
    t.links.new(a.outputs[0], b.inputs["Base Color"]); t.links.new(n.outputs[0], nm.inputs["Color"]); t.links.new(nm.outputs[0], b.inputs["Normal"])
    t.links.new(ms.outputs[0], b.inputs["Metallic"]); t.links.new(ms.outputs[1], iv.inputs["Color"]); t.links.new(iv.outputs[0], b.inputs["Roughness"])
    o.data.materials.clear(); o.data.materials.append(m); o.data.polygons.foreach_set("material_index", [0] * len(o.data.polygons))
    if "cp" in o.data.attributes: o.data.attributes.remove(o.data.attributes["cp"])
# ---- the skeleton, and our inner form skinned to it by bone heat
with bpy.data.libraries.load(CH + "/v03_zones/Mannequin_v03_zoned.blend") as (a, b): b.objects = [n for n in a.objects]
arm = next(o for o in b.objects if o and o.type == "ARMATURE"); sc.collection.objects.link(arm)
for o in b.objects:
    if o and o is not arm: bpy.data.objects.remove(o)
with bpy.data.libraries.load("D:/Game Dev/art-out/body-own-1/BodyOwn_v01.blend") as (a, b): b.objects = [n for n in a.objects]
inner = next(o for o in b.objects if o and o.type == "MESH"); sc.collection.objects.link(inner); inner.parent = None; inner.modifiers.clear(); inner.vertex_groups.clear()
for o in b.objects:
    if o and o is not inner: bpy.data.objects.remove(o)
bpy.ops.object.select_all(action="DESELECT"); inner.select_set(True); arm.select_set(True); bpy.context.view_layer.objects.active = arm
bpy.ops.object.parent_set(type="ARMATURE_AUTO"); print("INNER groups", len(inner.vertex_groups), "verts", len(inner.data.vertices))
bone = {b.name for b in arm.data.bones}; me = inner.data; nm_ = [g.name for g in inner.vertex_groups]
Wv = [{nm_[g.group]: g.weight for g in v.groups if nm_[g.group] in bone and g.weight > .001} for v in me.vertices]; P = [inner.matrix_world @ v.co for v in me.vertices]
me.calc_loop_triangles(); TR = [([P[i] for i in t.vertices], [Wv[i] for i in t.vertices]) for t in me.loop_triangles]
def tree(ok):
    T = [t for t in TR if ok(sum(t[0], V()) / 3)]; return T, BVHTree.FromPolygons([p for t in T for p in t[0]], [(3 * i, 3 * i + 1, 3 * i + 2) for i in range(len(T))])
REG = {"armL": tree(lambda c: c.x > .25 and c.z > 1.2), "armR": tree(lambda c: c.x < -.25 and c.z > 1.2), "legL": tree(lambda c: c.x > 0 and c.z < .86), "legR": tree(lambda c: c.x < 0 and c.z < .86),
       "core": tree(lambda c: abs(c.x) < .30 and c.z > .80), "all": tree(lambda c: True)}
def region(c):
    if abs(c.x) > .27 and c.z > 1.25: return "armL" if c.x > 0 else "armR"
    if c.z < .84: return "legL" if c.x > 0 else "legR"
    return "core"
for o in G:
    mw = o.matrix_world; n0 = 0
    for v in o.data.vertices:
        if any(g.weight > 0 for g in v.groups): continue            # hand D2 keeps its own weights
        c = mw @ v.co; T, bv = REG[region(c)]; q, _, i, _ = bv.find_nearest(c)
        if q is None: T, bv = REG["all"]; q, _, i, _ = bv.find_nearest(c)
        w = {}
        for k, x in zip(poly_3d_calc(T[i][0], q), T[i][1]):
            for b_, y in x.items(): w[b_] = w.get(b_, 0) + k * y
        w = dict(sorted(w.items(), key=lambda a: -a[1])[:4]); t = sum(w.values()) or 1
        for b_, y in w.items(): (o.vertex_groups.get(b_) or o.vertex_groups.new(name=b_)).add([v.index], y / t, "REPLACE")
        n0 += 1
    md = o.modifiers.new("Armature", "ARMATURE"); md.object = arm; o.parent = arm; o.matrix_parent_inverse = arm.matrix_world.inverted()
    o.data.calc_loop_triangles(); print("SKIN", o.name, "tris", len(o.data.loop_triangles), "transferred", n0, "of", len(o.data.vertices))
inner.hide_render = True; inner.hide_viewport = True
bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=W + "/UnderSuit_v01.blend", compress=True)
bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in (arm, *G)]; bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=W + "/PL_UnderSuit_Skinned.fbx", use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", use_armature_deform_only=False, add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", primary_bone_axis="Y", secondary_bone_axis="X")
# ---- renders in suit.jpg's setup (ART-PILOT-1 fit_suit.py): grey world, one soft sun, orthographic
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"; w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.36, .365, .38, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l); cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"
def shot(name, t, az, osz, rx, ry, el=.18):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
def play(c):
    old = set(bpy.data.objects); f = c.split("|"); bpy.ops.import_scene.fbx(filepath=f"{CH}/v03/mixamo/{f[0]}/{f[1]}.fbx"); new = [o for o in bpy.data.objects if o not in old]; a = next(o for o in new if o.type == "ARMATURE").animation_data.action; [bpy.data.objects.remove(o) for o in new]
    arm.animation_data_create(); arm.animation_data.action = a; arm.animation_data.action_slot = a.slots[0]; return a.frame_range
shot("tpose_q34", (0, 0, .92), 25, 2.0, 1600, 1700)
shot("close_head", (0, -.07, 1.665), 25, .36, 700, 700, .05); shot("close_headf", (0, -.07, 1.665), 0, .36, 700, 700, .02)
shot("close_hand", (.81, -.04, 1.375), 25, .30, 700, 700, .35); shot("close_foot", (.16, -.04, .10), 45, .40, 700, 700, .25)
PK = "Rifle_Pack_49"
for tag, c, fr in (("idle", PK + "|idle", .3), ("run", PK + "|run forward", .1), ("aim", PK + "|idle aiming", .5)):
    r = play(c); sc.frame_set(int(r[0] + (r[1] - r[0]) * fr)); h = arm.matrix_world @ arm.pose.bones["mixamorig:Hips"].head
    shot("pose_" + tag, (h.x, h.y, .90), 25, 2.0, 700, 1000)
    if tag == "aim": shot("close_grip", arm.matrix_world @ arm.pose.bones["mixamorig:RightHand"].head + V((0, 0, 0)), 25, .30, 700, 700, .35)
arm.animation_data.action = None; [setattr(pb, "rotation_quaternion", (1, 0, 0, 0)) for pb in arm.pose.bones]; [setattr(pb, "location", (0, 0, 0)) for pb in arm.pose.bones]; sc.frame_set(1); bpy.context.view_layer.update()
# ---- outline data for the Lead (look_own.py's format, its camera): v03's parts are appended hidden, only to project their outline
RES = 1920; sc.render.resolution_x = sc.render.resolution_y = RES; C = V((0, 0, .95))
def place(az):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), 0)); cam.location = C + d * 10; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = 2.3; bpy.context.view_layer.update()
def proj(objs):
    dg = bpy.context.evaluated_depsgraph_get(); T = []; W_ = []
    for o in objs:
        me = o.evaluated_get(dg).to_mesh(); me.calc_loop_triangles(); M = o.matrix_world; Pp = [world_to_camera_view(sc, cam, M @ v.co) for v in me.vertices]
        T += [[(Pp[i].x, 1 - Pp[i].y) for i in t.vertices] for t in me.loop_triangles]; W_ += [list(sum((M @ me.vertices[i].co for i in t.vertices), V()) / 3) for t in me.loop_triangles]; o.evaluated_get(dg).to_mesh_clear()
    return np.array(T, dtype=np.float32) * RES, np.array(W_, dtype=np.float32)
with bpy.data.libraries.load(CH + "/v03_zones/Mannequin_v03_zoned.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("Body_")]
v03 = [o for o in b.objects if o and o.type == "MESH"]
for o in v03:
    sc.collection.objects.link(o); o.hide_render = True          # kept on its armature modifier: the skeleton is in rest pose again, so it stands as in its file
os.makedirs(OUT + "/ol", exist_ok=True); data = {}
for name, az in (("front", 0), ("side", 90)):
    place(az); sc.render.filepath = f"{OUT}/ol/{name}.png"; bpy.ops.render.render(write_still=True)
    for k, objs in (("_own", G), ("_v03", v03)): data[name + k], data[name + k + "_w"] = proj(objs)
np.savez(OUT + "/ol/proj.npz", px_per_m=RES / 2.3, **data); print("FIT DONE")
