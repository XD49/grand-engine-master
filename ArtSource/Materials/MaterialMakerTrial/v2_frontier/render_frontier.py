# Old industrial plate on the props, Eevee + ray tracing: cold fog by day, one orange fire at night.  blender -b ../../../Props/CrashField/v02_stage1/CrashField_v02_stage1.blend -P render_frontier.py -- <out folder> <prop>
import bpy, sys, os, math
HERE = os.path.dirname(os.path.abspath(__file__)); MM = HERE; S1 = HERE+"/../../../Props/CrashField/v02_stage1/render_crashfield_s1.py"
src = open(S1).read().split("for n in NAMES:")[0]; __file__ = S1; exec(src); HERE = MM
PROP = NAMES[0]; TALL = "Standing" in PROP; fam = "CF_Locker_Standing" if "Locker" in PROP else "CF_AmmoCase"; o = bpy.data.objects[PROP]; snowmat = bpy.data.materials["snow"]
for g in G.values(): g.hide_render = True
wall.hide_render = True; o.hide_render = False; o.location = (0, 0, 0); me = o.data; cur = me.materials[0]; atlas = me.uv_layers[0].name
FOG = []
def fog(m):                                                            # distance fog: every material fades to the colour of the sky
    t = m.node_tree; b = next(n for n in t.nodes if n.type == "OUTPUT_MATERIAL"); s = b.inputs[0].links[0].from_socket; c = t.nodes.new("ShaderNodeCameraData"); k = t.nodes.new("ShaderNodeMath"); k.operation = "MULTIPLY"; e = t.nodes.new("ShaderNodeMath"); e.operation = "EXPONENT"
    i = t.nodes.new("ShaderNodeMath"); i.operation = "SUBTRACT"; i.inputs[0].default_value = 1; em = t.nodes.new("ShaderNodeEmission"); x = t.nodes.new("ShaderNodeMixShader"); L = t.links.new
    L(c.outputs["View Distance"], k.inputs[0]); L(k.outputs[0], e.inputs[0]); L(e.outputs[0], i.inputs[1]); L(i.outputs[0], x.inputs[0]); L(s, x.inputs[1]); L(em.outputs[0], x.inputs[2]); L(x.outputs[0], b.inputs[0]); FOG.append((k, em)); return m
uv = me.uv_layers.new(name="tile")                                    # flat tile from the side each face looks at, 1.6 m per tile
for p in me.polygons:
    ax = max(range(3), key=lambda i: abs(p.normal[i]))
    for l in p.loop_indices: c = me.vertices[me.loops[l].vertex_index].co; uv.data[l].uv = [((c.y, c.z), (c.x, c.z), (c.x, c.y))[ax][k]/1.6+((.30, .30) if TALL else (.70, .55))[k] for k in (0, 1)]
def mm(state, size, edge=1, u="tile"):
    m = bpy.data.materials.new(f"{state}_{size}_{edge}"); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; tu = t.nodes.new("ShaderNodeUVMap"); tu.uv_map = u; L = t.links.new
    def im(path, cs, v):
        n = t.nodes.new("ShaderNodeTexImage"); n.image = bpy.data.images.load(path, check_existing=True); n.image.colorspace_settings.name = cs; L(v.outputs[0], n.inputs[0]); return n.outputs[0]
    def mixin(f, P, vals):
        for k, v in vals.items():
            x = t.nodes.new("ShaderNodeMix"); x.data_type = "RGBA"; L(f, x.inputs["Factor"]); L(P[k], x.inputs[6]); x.inputs[7].default_value = (*v, 1); P[k] = x.outputs[2]
    def mth(op, a, c, d=0.):
        n = t.nodes.new("ShaderNodeMath"); n.operation = op
        for q, v in zip(n.inputs, (a, c, d)):
            if isinstance(v, (int, float)): q.default_value = v
            else: L(v, q)
        return n.outputs[0]
    P = {k: im(f"{MM}/{size}/Industrial{"Sheet" if u == "tile" else "Plate"}_{state}_{k}.png", "sRGB" if k == "colour" else "Non-Color", tu) for k in ("colour", "metal", "rough", "normal", "snowtop")}
    if edge:                                                           # scraped metal on the model's own edges
        au = t.nodes.new("ShaderNodeUVMap"); au.uv_map = atlas; w = mth("MULTIPLY", im(f"{MM}/../edges/EdgeWear_{fam}_wear.png", "Non-Color", au), .6); mixin(w, P, dict(colour=(.17, .18, .19), metal=(.5,)*3, rough=(.45,)*3))
    if state == "Frosted":                                             # snow on faces that look up, ragged by the graph's own noise picture
        ge = t.nodes.new("ShaderNodeNewGeometry"); sp = t.nodes.new("ShaderNodeSeparateXYZ"); L(ge.outputs["True Normal"], sp.inputs[0]); v = mth("MULTIPLY_ADD", sp.outputs[2], .55, P["snowtop"]); s = mth("SUBTRACT", v, .93); s = mth("MULTIPLY", s, 12.); c = t.nodes.new("ShaderNodeClamp"); L(s, c.inputs[0]); mixin(c.outputs[0], P, dict(colour=(.56, .60, .66), metal=(0,)*3, rough=(.95,)*3))
    nm = t.nodes.new("ShaderNodeNormalMap"); nm.uv_map = u; L(P["normal"], nm.inputs["Color"]); L(nm.outputs[0], b.inputs["Normal"])
    for k, s in (("colour", "Base Color"), ("metal", "Metallic"), ("rough", "Roughness")): L(P[k], b.inputs[s])
    return fog(m)
az = math.radians(next(v for k, v in AZ.items() if k in PROP)); bpy.context.view_layer.update(); fog(cur); fog(snowmat)
c = [V(b) for b in o.bound_box]; lo, hi = [V([f(p[i] for p in c) for i in range(3)]) for f in (min, max)]; mid = (lo+hi)/2
def light(sky, amb, k, se, rot, fe):
    bg.inputs[0].default_value = (*sky, 1); bg.inputs[1].default_value = amb; sun.data.energy = se; sun.data.angle = .9; sun.data.color = (.86, .92, 1); sun.rotation_euler = [math.radians(a) for a in rot]; fire.data.energy = fe
    for a, em in FOG: a.inputs[1].default_value = -k; em.inputs[0].default_value = (*sky, 1); em.inputs[1].default_value = amb
def day(): light((.33, .39, .49), .62, .030, .75, (35, 0, -52), 0)
def night(): light((.020, .026, .036), 1, .035, .05, (55, 0, 40), 230)
right = V((math.cos(az), math.sin(az), 0)); fwd = V((-math.sin(az), math.cos(az), 0)); ex = o.location
def far():
    cam.data.angle = math.radians(42); look(V((0, 0, 2.0))-fwd*15, (0, 0, .9)); sc.render.resolution_x, sc.render.resolution_y = 1920, 1080; sc.render.use_border = sc.render.use_crop_to_border = True
    sc.render.border_min_x = .5-115/1920; sc.render.border_max_x = .5+115/1920; sc.render.border_min_y = .5-140/1080; sc.render.border_max_y = .5+90/1080
for tag, m in (("cur", cur), ("dry", mm("Dry", 128)), ("frost", mm("Frosted", 128)), ("frost512", mm("Frosted", 512)), ("dry512", mm("Dry", 512)), ("dryflat", mm("Dry", 128, 0))):
    me.materials[0] = m; sc.render.use_border = False; sc.render.resolution_x = sc.render.resolution_y = 540; e = math.radians(20 if TALL else 26); d = V((math.sin(az)*math.cos(e), -math.cos(az)*math.cos(e), math.sin(e)))
    D = (hi-lo).length*(2.05 if TALL else 1.95); fire.location = mid-right*(1.5 if TALL else 1.0)-fwd*(1.1 if TALL else .8)+V((0, 0, .1)); near = "512" in tag; q = mid+V((0, 0, .45)) if TALL else mid
    for lt, f in (("day", day), ("night", night)):
        f(); fire.data.energy *= .35 if TALL else .16; cam.data.angle = math.radians(28); sc.render.use_border = False; sc.render.resolution_x = sc.render.resolution_y = 540
        if not near: look(mid+D*d, mid); shoot(f"{PROP}_{tag}_close_{lt}")
        look(q+(1.5 if TALL else .85)*d, q); shoot(f"{PROP}_{tag}_near_{lt}")
        if tag in ("cur", "dry", "frost"): p0 = fire.location.copy(); f(); fire.location = -right*3.5-fwd*1.6+V((0, 0, .6)); far(); shoot(f"{PROP}_{tag}_far_{lt}"); fire.location = p0
if TALL:                                                               # the same tile where a tile belongs: a flat wall 6.4 x 3.2 m
    o.hide_render = True; wall.hide_render = False; wall.scale = (6.4, .12, 3.2); wall.location = (0, .06, 1.6); bpy.context.view_layer.update(); me = wall.data; uv = me.uv_layers.new(name="wall"); sc.render.use_border = False; sc.render.resolution_x, sc.render.resolution_y = 1092, 680
    for p in me.polygons:
        for l in p.loop_indices: c = me.vertices[me.loops[l].vertex_index].co; uv.data[l].uv = (c.x*4+.2, c.z*2) if abs(p.normal.z) < .5 else (c.x*4, c.y*.075)
    for st in ("Dry", "Frosted"):
        me.materials[0] = mm(st, 128, 0, "wall"); cam.data.angle = math.radians(34); look((-1.6, -5, 1.6), (0, 0, 1.55)); fire.location = (-2.3, -1.5, .7)
        for lt, f in (("day", day), ("night", night)): f(); fire.data.energy *= .75; shoot(f"wall_{st}_{lt}")
