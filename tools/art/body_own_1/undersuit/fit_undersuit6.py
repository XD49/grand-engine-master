# BODY-OWN-1 / UNDER-6 (UNDER-5 fit, saves v06) (UNDER-4's fit, saves UnderSuit_v06.blend; UNDER-3's fit; collar + neck weighted by height, never to the Head bone): one texture set + a per-player tint (suit albedo x tint, through the _T mask), skin to the Mixamo skeleton, proofs.
#   blender -b <work>/stage.blend -P fit_undersuit5.py -- <work folder> <render folder>
# Tint rule for the game: base = lerp(A, A * TINT * 2, T.r); TINT per player: orange (.86,.30,.05) default, red (.82,.10,.07), blue (.12,.30,.66), black (.095,.095,.10).
# Weights come from OUR inner form (BodyOwn_v01, built from v03's numbers only), skinned here by Blender's bone heat; nothing is taken from v03's surface.
# The gloves keep the CC0 MakeHuman hand weights (mapped to the Mixamo bones by hand_mh). No v03 geometry is loaded.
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
# ---- one material per piece, the painted A / N / MS, tinted through T
TN = []; TINT = {"orange": (.86, .30, .05), "red": (.82, .10, .07), "blue": (.12, .30, .66), "black": (.095, .095, .10)}
def tint(cw):
    for n in TN: n.inputs["B"].default_value = (*[c * 2 for c in TINT[cw]], 1)
for o in G:
    m = bpy.data.materials.new(o.name); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]
    def im(s, cs):
        n = t.nodes.new("ShaderNodeTexImage"); n.image = bpy.data.images.load(f"{W}/tex/{o.name}_{s}.png"); n.image.colorspace_settings.name = cs
        if s == "MS": n.image.alpha_mode = "CHANNEL_PACKED"
        return n
    a, n, ms = im("A", "sRGB"), im("N", "Non-Color"), im("MS", "Non-Color"); nm = t.nodes.new("ShaderNodeNormalMap"); iv = t.nodes.new("ShaderNodeInvert")
    tk = im("T", "Non-Color"); mul = t.nodes.new("ShaderNodeMix"); mul.data_type = "RGBA"; mul.blend_type = "MULTIPLY"; mul.inputs["Factor"].default_value = 1; TN.append(mul)
    mix = t.nodes.new("ShaderNodeMix"); mix.data_type = "RGBA"; t.links.new(a.outputs[0], mul.inputs["A"]); t.links.new(a.outputs[0], mix.inputs["A"]); t.links.new(mul.outputs["Result"], mix.inputs["B"]); t.links.new(tk.outputs[0], mix.inputs["Factor"])
    t.links.new(mix.outputs["Result"], b.inputs["Base Color"]); t.links.new(n.outputs[0], nm.inputs["Color"]); t.links.new(nm.outputs[0], b.inputs["Normal"])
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
        if any(g.weight > 0 for g in v.groups): continue            # the MakeHuman hand keeps its own weights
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
# collar + the neck inside it: weights by height only (Spine2 -> Neck), never Head, so the rim cannot follow the jaw (UNDER-3's tooth)
ZT6 = ((-.090, 1.564), (-.079, 1.575), (-.057, 1.598), (-.035, 1.620), (.070, 1.625))      # collar top as make_undersuit6
def ZT(c):
    y = min(max(c.y, ZT6[0][0]), ZT6[-1][0])
    for (y0, z0), (y1, z1) in zip(ZT6, ZT6[1:]):
        if y <= y1: return z0 + (z1 - z0) * (y - y0) / (y1 - y0)
def nk_w(z):                                                       # UNDER-6: the tall collar's top half turns with the head (up to .6 Head), so the chin stays over its front
    t = min(1., max(0., (z - 1.49) / .09)); n = .65 * t; h = .6 * min(1., max(0., (z - 1.545) / .05))
    return {"mixamorig:Spine2": (1 - n) * (1 - h), "mixamorig:Neck": n * (1 - h), "mixamorig:Head": h}
for o in G:
    if o.name not in ("PL_UnderSuit", "PL_UnderHead"): continue
    mw = o.matrix_world; n1 = 0
    for v in o.data.vertices:
        c = mw @ v.co
        if c.z < 1.47 or math.hypot(c.x, c.y + .02) > .09: continue
        k = 0.
        if o.name == "PL_UnderHead":
            d = c.z - ZT(c)
            if d > .03: continue
            k = min(1., max(0., d / .03))                                   # inside the collar: height rule; 3 cm above it: its own weights
        w0 = {o.vertex_groups[g.group].name: g.weight for g in v.groups}; w1 = nk_w(min(c.z, 1.63))
        w = {b: w1.get(b, 0) * (1 - k) + w0.get(b, 0) * k for b in set(w0) | set(w1)}; t = sum(w.values()) or 1
        for gi in [g.group for g in v.groups]: o.vertex_groups[gi].remove([v.index])
        for b_, y in w.items():
            if y > .001: (o.vertex_groups.get(b_) or o.vertex_groups.new(name=b_)).add([v.index], y / t, "REPLACE")
        n1 += 1
    print("NECKW", o.name, n1)
inner.hide_render = True; inner.hide_viewport = True
bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=W + "/UnderSuit_v06.blend", compress=True)
bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in (arm, *G)]; bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=W + "/PL_UnderSuit6_Skinned.fbx", use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", use_armature_deform_only=False, add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", primary_bone_axis="Y", secondary_bone_axis="X")
# ---- renders in suit.jpg's setup (ART-PILOT-1 fit_suit.py): grey world, one soft sun, orthographic
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"; w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.36, .365, .38, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l); cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"
def shot(name, t, az, osz, rx, ry, el=.18):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
def play(c):
    old = set(bpy.data.objects); f = c.split("|"); bpy.ops.import_scene.fbx(filepath=f"{CH}/v03/mixamo/{f[0]}/{f[1]}.fbx"); new = [o for o in bpy.data.objects if o not in old]; a = next(o for o in new if o.type == "ARMATURE").animation_data.action; [bpy.data.objects.remove(o) for o in new]
    arm.animation_data_create(); arm.animation_data.action = a; arm.animation_data.action_slot = a.slots[0]; return a.frame_range
LA = arm.pose.bones["mixamorig:LeftArm"]; A = arm.matrix_world
from mathutils import Matrix as M4
def lift(deg):                                                     # swing the left upper arm about the world y axis at the shoulder (+ down, - up)
    LA.matrix_basis.identity(); bpy.context.view_layer.update(); hw = A @ LA.head; R = M4.Translation(hw) @ M4.Rotation(math.radians(deg), 4, "Y") @ M4.Translation(-hw)
    LA.matrix = A.inverted() @ R @ A @ LA.matrix; bpy.context.view_layer.update()
def turn(deg):
    for n, k in (("mixamorig:Neck", .6), ("mixamorig:Head", .4)): pb = arm.pose.bones[n]; pb.rotation_mode = "XYZ"; pb.rotation_euler = (0, math.radians(deg * k), 0)
    bpy.context.view_layer.update()
tint("orange")
shot("tpose_q34", (0, 0, .92), 25, 2.0, 1100, 1250); shot("tpose_back", (0, 0, .92), 205, 2.0, 1100, 1250)
shot("close_headf", (0, -.07, 1.645), 0, .34, 700, 700, .02); shot("close_heads", (0, -.03, 1.645), 90, .34, 700, 700, .02); shot("close_headq", (0, -.07, 1.645), 30, .34, 700, 700, .05)
shot("far_head", (0, -.03, 1.40), 25, 1.0, 180, 180, .10)
shot("close_neckf", (0, -.04, 1.56), 0, .26, 700, 700, -.12); shot("close_necks", (0, -.02, 1.56), 90, .26, 700, 700, .02); shot("close_neckb", (0, .02, 1.56), 180, .26, 700, 700, .05)
shot("close_ear", (.075, -.01, 1.655), 70, .14, 700, 700, .05)
turn(60); shot("close_neck_turn", (0, -.03, 1.58), 0, .32, 700, 700, .02); turn(-60); shot("close_neck_turn2", (0, -.03, 1.58), 30, .32, 700, 700, .02); turn(0)
turn(60); shot("close_head_turn", (0, -.05, 1.645), 0, .34, 700, 700, .02); turn(0)
shot("close_headb", (0, .0, 1.645), 150, .34, 700, 700, .05)
print("FIT DONE")
