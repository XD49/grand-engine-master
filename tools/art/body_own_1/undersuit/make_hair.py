# BODY-OWN-1 / UNDER-3 hair PROPOSAL: five modelled hair pieces + a beard, built on the UNDER-3 head, tinted, one row picture.
#   blender -b <work>/UnderSuit_v03.blend -P make_hair.py -- <work folder> <render folder>
# Each piece = the scalp inside a style's hairline, lifted off the head (solidify with a rim, thickness per style),
# broken into clumps (stretched noise), reduced to a tri budget. A ponytail is a tapered tube. Proposal quality, not final.
import bpy, bmesh, sys, os, math, json
import numpy as np
from mathutils import Vector as V
A = sys.argv[sys.argv.index("--") + 1:]; W, R = A[0], A[1]; os.makedirs(R, exist_ok=True); sc = bpy.context.scene
HEAD = bpy.data.objects["PL_UnderHead"]; ARM = bpy.data.objects["Armature"]
if ARM.animation_data: ARM.animation_data.action = None          # T pose, so the pieces sit where the head is in the FBX
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()

def base():                                                         # evaluated head, one subdivision so the shell is round
    me = bpy.data.meshes.new_from_object(HEAD.evaluated_get(bpy.context.evaluated_depsgraph_get())); me.transform(HEAD.matrix_world)
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=1, use_grid_fill=True, smooth=.6); bmesh.ops.triangulate(bm, faces=bm.faces[:])
    bm.to_mesh(me); bm.free(); return me
BASE = base()

jag = lambda c: .0045 * math.sin(c.x * 420 + c.y * 95) * math.sin(c.y * 300 - c.x * 170 + c.z * 60)     # broken hairline, not a ruler edge
def zline(y, lo):                                                   # hairline height along the head, front to back
    ys, zs = [-.18, -.09, -.045, -.02, .0, .025, .045, .07], [1.752, 1.748, 1.738, 1.728, 1.724, 1.675, 1.618, 1.585]
    return np.interp(y, ys, zs) - lo
smooth = lambda e, w: max(0., min(1., e / w)) ** .8
def piece(name, keep, thick, target, edge, clump=.004, scale=38, stretch=(1, 1, .25), post=None, taper=.014):
    """keep(c): face centre inside the style; thick(c): full thickness; edge(c): metres inside the hairline (thickness fades to 0 over taper)"""
    bm = bmesh.new(); bm.from_mesh(BASE); bm.faces.ensure_lookup_table()
    dead = [f for f in bm.faces if not keep(f.calc_center_median())]; bmesh.ops.delete(bm, geom=dead, context="FACES")
    bm.normal_update()
    for v in bm.verts: v.co += v.normal * .0009                       # a hair's breadth off the skin: no z-fighting where it fades out
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    from mathutils.kdtree import KDTree
    bmv = bmesh.new(); bmv.from_mesh(me); bd = [v.co.copy() for v in bmv.verts if v.is_boundary]; bmv.free(); kd = KDTree(max(1, len(bd)))
    for i, c in enumerate(bd): kd.insert(c, i)
    kd.balance(); dist = lambda c: kd.find(c)[2] if bd else 1.
    tk = [thick(v.co) * smooth(min(max(edge(v.co), 0) + .003, dist(v.co)), taper) for v in me.vertices]; T = max(tk) or .004   # fades to nothing at every border
    vg = o.vertex_groups.new(name="t")
    for v, t in zip(me.vertices, tk): vg.add([v.index], max(.0, t / T), "REPLACE")
    so = o.modifiers.new("s", "SOLIDIFY"); so.thickness = T; so.offset = 1; so.vertex_group = "t"; so.use_rim = True; so.use_even_offset = True; so.thickness_vertex_group = .0
    tx = bpy.data.textures.new(name + "_n", "CLOUDS"); tx.noise_scale = 1 / scale; tx.noise_depth = 2
    em = bpy.data.objects.new(name + "_e", None); sc.collection.objects.link(em); em.scale = stretch
    d = o.modifiers.new("d", "DISPLACE"); d.texture = tx; d.strength = clump; d.mid_level = .5; d.texture_coords = "OBJECT"; d.texture_coords_object = em; d.vertex_group = "t"
    dg = bpy.context.evaluated_depsgraph_get(); m2 = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data = m2
    if post:
        for v in m2.vertices: post(v.co)
    tri = sum(len(p.vertices) - 2 for p in m2.polygons); dc = o.modifiers.new("dc", "DECIMATE"); dc.ratio = min(1, target / max(tri, 1))
    m3 = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); o.modifiers.clear(); o.data = m3
    for p in m3.polygons: p.use_smooth = True
    return o
def tube(name, pts, rads, sides=8):                                 # tapered tube along points (ponytail)
    bm = bmesh.new(); rings = []
    for i, (p, r) in enumerate(zip(pts, rads)):
        t = (V(pts[min(i + 1, len(pts) - 1)]) - V(pts[max(i - 1, 0)])).normalized(); a = t.cross(V((1, 0, 0))).normalized(); b = t.cross(a)
        rings.append([bm.verts.new(V(p) + (a * math.cos(k * 2 * math.pi / sides) + b * math.sin(k * 2 * math.pi / sides)) * r * (1 + .14 * ((k * 7 + i * 3) % 3 - 1))) for k in range(sides)])
    for r0, r1 in zip(rings, rings[1:]):
        for k in range(sides): bm.faces.new((r0[k], r0[(k + 1) % sides], r1[(k + 1) % sides], r1[k]))
    bm.faces.new(rings[-1][::-1]); bmesh.ops.triangulate(bm, faces=bm.faces[:]); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); [setattr(p, "use_smooth", True) for p in me.polygons]; return o
def join(objs, name):
    bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in objs]; bpy.context.view_layer.objects.active = objs[0]; bpy.ops.object.join(); objs[0].name = name; return objs[0]

X = lambda c: abs(c.x)
EAR = lambda c, side=0: X(c) > .072 and -.038 < c.y < .032 and c.z < 1.737 - side
inside = lambda lo=0: (lambda c: c.z - zline(c.y, lo) + jag(c))
scalp = lambda lo=0, side=0: (lambda c: inside(lo)(c) > 0 and not EAR(c, side))
top = lambda c, z0=1.70, w=.09: max(0, min(1, (c.z - z0) / w))
def sweep(c):                                                       # side part: the long top combed over to the left, a little forward
    k = top(c, 1.72, .08); c.x -= .022 * k; c.z += .006 * k; c.y -= .006 * k
def fringe(c):                                                      # messy: front hair falls onto the forehead in clumps
    e = c.z - zline(c.y, 0)
    if c.y < -.06 and e < .04:
        w = (1 - max(0, e) / .04) * (.55 + .45 * math.sin(c.x * 260) * math.sin(c.x * 71 + 1.3)); c.z -= .030 * w; c.y -= .006 * w
    if X(c) > .06 and -.04 < c.y < .04 and e < .03: c.z -= .014 * (1 - max(0, e) / .03)   # over the top of the ears
P = {}
P["crew cut"] = piece("H_Crew", scalp(), lambda c: .0035, 300, inside(), clump=.0010, scale=90, taper=.008)
P["side part"] = piece("H_SidePart", scalp(), lambda c: .008 + .032 * top(c) * (1 - .5 * max(0, c.x - .02) / .07) - .007 * math.exp(-((c.x - .030) / .005) ** 2) * (c.y < .02), 650, inside(), clump=.0045, scale=45, stretch=(.30, 1, 1), post=sweep)
P["slick back"] = piece("H_Slick", scalp(.004), lambda c: .006 + .012 * top(c, 1.68, .10) + .016 * max(0, c.y + .02) / .08, 500, inside(.004), clump=.0022, scale=70, stretch=(.18, 1, .6))
P["messy medium"] = piece("H_Messy", scalp(.004, .02), lambda c: .014 + .030 * top(c, 1.66, .12), 900, inside(.004), clump=.020, scale=20, post=fringe, taper=.010)
long_ = piece("H_Long", scalp(.004), lambda c: .006 + .010 * top(c, 1.68, .10), 480, inside(.004), clump=.0022, scale=70, stretch=(.18, 1, .6))
tail = tube("H_Tail", [(0, .050, 1.690), (0, .078, 1.655), (0, .090, 1.600), (0, .092, 1.540), (0, .088, 1.475), (0, .082, 1.430)], [.024, .021, .019, .016, .012, .004])
band = tube("H_Band", [(0, .068, 1.668), (0, .078, 1.650)], [.0245, .0245], 8)
P["long, tied"] = join([long_, tail, band], "H_LongTied")
MOUTH = lambda c: ((c.x / .030) ** 2 + ((c.z - 1.636) / .010) ** 2)                                # lips stay bare
bedge = lambda c: min(1.668 - .028 * max(0, (c.y + .10) / .10) - c.z + jag(c) * .6, (MOUTH(c) - 1) * .012, c.z - (1.575 if c.y < -.10 else 1.60))
P["beard (+ crew cut)"] = piece("H_Beard", lambda c: c.y < .005 and X(c) < .088 and bedge(c) > 0, lambda c: .006, 360, bedge, clump=.0022, scale=80, stretch=(1, 1, .3), taper=.010)

# ---- material: tint x strand bands; one node to change colour
mat = bpy.data.materials.new("Hair"); mat.use_nodes = True; nt = mat.node_tree; b = nt.nodes["Principled BSDF"]
tc = nt.nodes.new("ShaderNodeTexCoord"); wv = nt.nodes.new("ShaderNodeTexWave"); wv.wave_type = "BANDS"; wv.bands_direction = "X"; wv.inputs["Scale"].default_value = 45; wv.inputs["Distortion"].default_value = 1.2; wv.inputs["Detail"].default_value = 1
nz = nt.nodes.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 90
mx = nt.nodes.new("ShaderNodeMix"); mx.data_type = "RGBA"; mx.blend_type = "MULTIPLY"; mx.inputs["Factor"].default_value = 1; RGB = mx.inputs["A"]
mr = nt.nodes.new("ShaderNodeMapRange"); mr.inputs["To Min"].default_value = .78; mr.inputs["To Max"].default_value = 1.08
nt.links.new(tc.outputs["Object"], wv.inputs["Vector"]); nt.links.new(wv.outputs["Fac"], mr.inputs["Value"]); nt.links.new(mr.outputs["Result"], mx.inputs["B"]); nt.links.new(mx.outputs["Result"], b.inputs["Base Color"])
b.inputs["Roughness"].default_value = .62
for o in P.values(): o.data.materials.clear(); o.data.materials.append(mat)
TINT = {"black": (.018, .016, .015), "dark brown": (.075, .045, .026), "light brown": (.20, .125, .07), "blond": (.46, .34, .19), "grey": (.38, .37, .35)}
def tint(k): RGB.default_value = (*TINT[k], 1)

# ---- renders, same grey world + sun as fit_undersuit3.py, suit in the default orange
for m in bpy.data.materials:
    if m.use_nodes:
        for n in m.node_tree.nodes:
            if n.bl_idname == "ShaderNodeMix" and n.blend_type == "MULTIPLY" and m.name != "Hair": n.inputs["B"].default_value = (1.72, .60, .10, 1)
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"; w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.36, .365, .38, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l); cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"
cam = sc.camera if sc.camera else cam
def shot(n, az, t=(0, -.055, 1.675), osz=.36, el=.10):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 6; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler()
    cam.data.type = "ORTHO"; cam.data.ortho_scale = osz; sc.render.resolution_x = sc.render.resolution_y = 520; sc.render.filepath = f"{R}/{n}.png"; bpy.ops.render.render(write_still=True)
def only(keys):
    for k, o in P.items(): o.hide_render = k not in keys
crew = P["crew cut"]; TR = {k: sum(len(p.vertices) - 2 for p in o.data.polygons) for k, o in P.items()}
tint("dark brown"); only([]); shot("hair_none", 35)
for i, k in enumerate(P):
    only([k] + (["crew cut"] if k.startswith("beard") else [])); shot(f"hair_{i}", 35 if "long" not in k else 130, osz=.36 if "long" not in k else .44, t=(0, -.055, 1.675) if "long" not in k else (0, .0, 1.62))
for j, c in enumerate(TINT): tint(c); only(["side part"]); shot(f"tint_{j}", 35)
json.dump({"tris": TR, "tints": TINT}, open(f"{R}/hair_info.json", "w"), indent=1); print("HAIR TRIS", TR)
bpy.ops.wm.save_as_mainfile(filepath=W + "/Hair_proposal_v01.blend"); print("HAIR DONE")
