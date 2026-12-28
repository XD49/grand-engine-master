# Current look beside Material Maker, Eevee + ray tracing.  blender -b ../../Props/CrashField/v02_stage1/CrashField_v02_stage1.blend -P render_mm.py -- <out folder> <prop> <graph>
# Same scene, light and camera as render_crashfield_s1.py: that file is read and run up to its loop.
import bpy, sys, os, math
HERE = os.path.dirname(os.path.abspath(__file__)); S1 = HERE+"/../../Props/CrashField/v02_stage1/render_crashfield_s1.py"
src = open(S1).read().split("for n in NAMES:")[0]; MM = HERE; __file__ = S1; exec(src); HERE = MM
PROP, GRAPH = NAMES[0], sys.argv[-1]; o = bpy.data.objects[PROP]; fam = "CF_AmmoCase" if "Ammo" in PROP else "CF_Locker_Standing"
for g in G.values(): g.hide_render = True
wall.hide_render = True; o.hide_render = False; o.location = (0, 0, 0); me = o.data; cur = me.materials[0]; atlas = me.uv_layers[0].name
uv = me.uv_layers.new(name="tile")                                    # flat tile from the side each face looks at, 1.6 m per tile
for p in me.polygons:
    ax = max(range(3), key=lambda i: abs(p.normal[i]))
    for l in p.loop_indices: c = me.vertices[me.loops[l].vertex_index].co; uv.data[l].uv = [((c.y, c.z), (c.x, c.z), (c.x, c.y))[ax][k]/1.6+(.13, .06)[k] for k in (0, 1)]
def mm(size, edge):
    m = bpy.data.materials.new(f"{GRAPH}_{size}_{edge}"); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; tu = t.nodes.new("ShaderNodeUVMap"); tu.uv_map = "tile"
    def im(path, cs, u):
        n = t.nodes.new("ShaderNodeTexImage"); n.image = bpy.data.images.load(path, check_existing=True); n.image.colorspace_settings.name = cs; t.links.new(u.outputs[0], n.inputs[0]); return n.outputs[0]
    P = {k: im(f"{HERE}/{size}/{GRAPH}_{k}.png", "sRGB" if k == "colour" else "Non-Color", tu) for k in ("colour", "metal", "rough", "normal")}
    if edge:                                                          # bare worn metal where the edge graph says so
        au = t.nodes.new("ShaderNodeUVMap"); au.uv_map = atlas; w = im(f"{HERE}/edges/EdgeWear_{fam}_wear.png", "Non-Color", au)
        for k, v in (("colour", (.30, .31, .315, 1)), ("metal", (.5,)*3+(1,)), ("rough", (.45,)*3+(1,))):
            x = t.nodes.new("ShaderNodeMix"); x.data_type = "RGBA"; t.links.new(w, x.inputs["Factor"]); t.links.new(P[k], x.inputs[6]); x.inputs[7].default_value = v; P[k] = x.outputs[2]
    nm = t.nodes.new("ShaderNodeNormalMap"); nm.uv_map = "tile"; t.links.new(P["normal"], nm.inputs["Color"]); t.links.new(nm.outputs[0], b.inputs["Normal"])
    for k, s in (("colour", "Base Color"), ("metal", "Metallic"), ("rough", "Roughness")): t.links.new(P[k], b.inputs[s])
    return m
az = math.radians(next(v for k, v in AZ.items() if k in PROP)); bpy.context.view_layer.update()
c = [V(b) for b in o.bound_box]; lo, hi = [V([f(p[i] for p in c) for i in range(3)]) for f in (min, max)]; mid = (lo+hi)/2
def day(): bg.inputs[0].default_value = (.74, .78, .84, 1); bg.inputs[1].default_value = .55; sun.data.energy = 2.4; sun.data.angle = .15; sun.data.color = (1, 1, 1); sun.rotation_euler = (math.radians(48), 0, math.radians(-52)); fire.data.energy = 0
def night(): bg.inputs[0].default_value = (.115, .135, .17, 1); bg.inputs[1].default_value = .22; sun.data.energy = .10; sun.data.color = (.75, .84, 1); sun.rotation_euler = (math.radians(55), 0, math.radians(40)); fire.data.energy = 260
right = V((math.cos(az), math.sin(az), 0)); fwd = V((-math.sin(az), math.cos(az), 0)); fire.location = -right*3.5-fwd*1.6+V((0, 0, .6))
def far():
    cam.data.angle = math.radians(42); look(V((0, 0, 2.0))-fwd*15, (0, 0, .9)); sc.render.resolution_x, sc.render.resolution_y = 1920, 1080; sc.render.use_border = sc.render.use_crop_to_border = True
    sc.render.border_min_x = .5-115/1920; sc.render.border_max_x = .5+115/1920; sc.render.border_min_y = .5-140/1080; sc.render.border_max_y = .5+90/1080
for tag, m in (("cur", cur), ("mm128", mm(128, 0)), ("mm512", mm(512, 0)), ("mm128e", mm(128, 1))):
    me.materials[0] = m; day(); sc.render.use_border = False; sc.render.resolution_x = sc.render.resolution_y = 540; e = math.radians(20); d = V((math.sin(az)*math.cos(e), -math.cos(az)*math.cos(e), math.sin(e)))
    cam.data.angle = math.radians(28); D = (hi-lo).length*(2.05 if "Standing" in PROP else 1.95); look(mid+D*d, mid); shoot(f"{PROP}_{tag}_close")
    q = mid+V((0, 0, .45)) if "Standing" in PROP else mid; look(q+(1.5 if "Standing" in PROP else .85)*d, q); shoot(f"{PROP}_{tag}_near")
    far(); shoot(f"{PROP}_{tag}_day15"); night(); shoot(f"{PROP}_{tag}_night")
# the same tile where a tile belongs: a flat wall 4.8 x 2.4 m (three repeats across), seen from 5 m
o.hide_render = True; wall.hide_render = False; wall.scale = (4.8, .12, 2.4); wall.location = (0, .06, 1.2); bpy.context.view_layer.update(); me = wall.data; me.materials[0] = mm(128, 0); uv = me.uv_layers.new(name="tile")
for p in me.polygons:
    for l in p.loop_indices: c = me.vertices[me.loops[l].vertex_index].co; uv.data[l].uv = (c.x*4.8/1.6, c.z*2.4/1.6)
sc.render.use_border = False; sc.render.resolution_x, sc.render.resolution_y = 1080, 620; cam.data.angle = math.radians(32); look((-1.2, -5, 1.6), (0, 0, 1.15)); fire.location = (-2.2, -1.6, .6)
day(); shoot(f"{PROP}_wall_day"); night(); shoot(f"{PROP}_wall_night")
