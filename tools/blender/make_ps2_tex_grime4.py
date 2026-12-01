# PS2-method textures, round 4: grime baked into the model's own texture (work list #19). Art Director, 2026-12-01.
# Director on round 3: "The wear and grime are floating." Round 3 put grime on in two loose layers:
#   - a shader darkening by height (0-1.6 m) times big world noise: it ignored the shape, so it slid over edges;
#   - soot-drip decals: separate alpha quads held 1.5 cm off the wall: at 500 px they read as stickers.
# Round 4 bakes one dirt map per model (like a PS2 lightmap / baked vertex colour), from the model's own shape:
#   ambient occlusion (corners, under ledges, where it meets the ground), a ground band broken by noise,
#   soot streaks that run down the walls, and lighter worn edges on the outer corners.
#   The map is 128 px (rocks) / 512 px (a whole joined tower), 16 grey levels, point-filtered, multiplied over the tiling texture. No decals.
# Run: blender -b --factory-startup --python tools/blender/make_ps2_tex_grime4.py -- render   then   -- cards
import bpy, os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import make_ps2_tex_wear as W                       # wear-in-texture step stays (T.make is patched)
T, S, V = W.T, W.S, W.V
VER = "v11"
T.VER = VER; T.TEX = os.path.join(S.OUT, "tex", VER); os.makedirs(T.TEX, exist_ok=True)
TOWERS = ((0.0, 8.0), (-14.0, 30.0), (12.0, 26.0), (-30.0, 48.0))
LIFT = 1.3                                           # baked value = multiplier / LIFT (edges may brighten)

def grimeable(m):
    return m and m.use_nodes and any(n.type == "TEX_IMAGE" for n in m.node_tree.nodes) and "Hide" not in m.name

def groups():
    """join each tower's parts into one model, and all rocks into one, so each gets one dirt map"""
    g = {i: [] for i in range(len(TOWERS))}; g["rocks"] = []
    for o in bpy.data.objects:
        if o.type != "MESH" or not any(grimeable(m) for m in o.data.materials): continue
        if o.name.startswith("Rock"): g["rocks"].append(o); continue
        from mathutils import Vector
        c = sum((o.matrix_world @ Vector(b) for b in o.bound_box), Vector()) / 8
        for i, (x, y) in enumerate(TOWERS):
            if abs(c.x - x) < 3.5 and abs(c.y - y) < 3.5: g[i].append(o); break
    out = []
    for k, objs in g.items():
        if not objs: continue
        bpy.ops.object.select_all(action="DESELECT")
        for o in objs: o.select_set(True)
        bpy.context.view_layer.objects.active = objs[0]; bpy.ops.object.join()
        j = bpy.context.object; j.name = "Dirt_%s" % k; out.append(j)
    return out

def mask_group():
    """emission = dirt multiplier / LIFT, from the shape (Cycles bake)"""
    ng = bpy.data.node_groups.new("DirtMask", "ShaderNodeTree")
    ng.interface.new_socket("Out", in_out="OUTPUT", socket_type="NodeSocketShader")
    N = ng.nodes; L = ng.links.new
    def math(op, a, b=None, clamp=False):
        n = N.new("ShaderNodeMath"); n.operation = op; n.use_clamp = clamp
        for i, v in enumerate((a, b)):
            if v is None: continue
            if isinstance(v, (int, float)): n.inputs[i].default_value = v
            else: L(v, n.inputs[i])
        return n.outputs[0]
    geo = N.new("ShaderNodeNewGeometry"); tc = N.new("ShaderNodeTexCoord")
    ao = N.new("ShaderNodeAmbientOcclusion"); ao.inputs["Distance"].default_value = 0.7; ao.samples = 16
    cav = math("SUBTRACT", 1.0, ao.outputs["AO"])                                   # 0 open .. 1 deep corner
    sep = N.new("ShaderNodeSeparateXYZ"); L(geo.outputs["Position"], sep.inputs[0])
    nsep = N.new("ShaderNodeSeparateXYZ"); L(geo.outputs["Normal"], nsep.inputs[0])
    vert = math("SUBTRACT", 1.0, math("ABSOLUTE", nsep.outputs["Z"]))             # 1 on walls
    nz = N.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 1.4; nz.inputs["Detail"].default_value = 2.0
    L(tc.outputs["Object"], nz.inputs["Vector"])
    gnd = math("MULTIPLY", math("SUBTRACT", 1.0, math("DIVIDE", sep.outputs["Z"], 1.4), True),
               math("ADD", 0.45, nz.outputs["Fac"]))                               # splash band at the foot, ragged top
    # soot streaks: noise squashed vertically -> long vertical runs, only on walls
    mp = N.new("ShaderNodeMapping"); mp.inputs["Scale"].default_value = (3.0, 3.0, 0.3)
    L(geo.outputs["Position"], mp.inputs["Vector"])
    sn = N.new("ShaderNodeTexNoise"); sn.inputs["Scale"].default_value = 1.0; sn.inputs["Detail"].default_value = 0.0
    L(mp.outputs[0], sn.inputs["Vector"])
    st = math("MULTIPLY", math("MULTIPLY", math("SUBTRACT", sn.outputs["Fac"], 0.52), 6.0, True), vert)
    # worn outer edges: bevel normal differs from the face normal near an edge; open corners only
    bv = N.new("ShaderNodeBevel"); bv.inputs["Radius"].default_value = 0.035; bv.samples = 8
    dp = N.new("ShaderNodeVectorMath"); dp.operation = "DOT_PRODUCT"
    L(bv.outputs[0], dp.inputs[0]); L(geo.outputs["Normal"], dp.inputs[1])
    edge = math("MULTIPLY", math("MULTIPLY", math("SUBTRACT", 1.0, dp.outputs["Value"]), 14.0, True), ao.outputs["AO"])
    m = math("SUBTRACT", 1.0, math("MULTIPLY", math("MULTIPLY", cav, 1.6, True), 0.7))
    m = math("MULTIPLY", m, math("SUBTRACT", 1.0, math("MULTIPLY", gnd, 0.55, True)))
    m = math("MULTIPLY", m, math("SUBTRACT", 1.0, math("MULTIPLY", st, 0.45)))
    m = math("MULTIPLY", m, math("ADD", 1.0, math("MULTIPLY", edge, 0.35)))
    m = math("DIVIDE", m, LIFT, True)
    em = N.new("ShaderNodeEmission"); L(m, em.inputs["Color"])
    go = N.new("NodeGroupOutput"); L(em.outputs[0], go.inputs[0])
    return ng

def bake(o, ng):
    side = max(o.dimensions); px = 512 if side > 2.5 else 128
    o.data.uv_layers.new(name="Dirt"); o.data.uv_layers.active = o.data.uv_layers["Dirt"]
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=1.15, island_margin=2.0 / px); bpy.ops.object.mode_set(mode="OBJECT")
    im = bpy.data.images.new("DIRT_" + o.name, px, px, alpha=False, float_buffer=True)
    for i, slot in enumerate(o.material_slots):                     # own copy of every material, bake nodes in each
        m = slot.material.copy(); m.name = slot.material.name + "_" + o.name; slot.material = m
        nt = m.node_tree; outn = next(n for n in nt.nodes if n.type == "OUTPUT_MATERIAL")
        m["_surf"] = outn.inputs[0].links[0].from_socket.path_from_id() if outn.inputs[0].links else ""
        gn = nt.nodes.new("ShaderNodeGroup"); gn.node_tree = ng; gn.name = "DirtBake"
        nt.links.new(gn.outputs[0], outn.inputs[0])
        t = nt.nodes.new("ShaderNodeTexImage"); t.image = im; t.name = "DirtImg"; nt.nodes.active = t
    bpy.ops.object.bake(type="EMIT", margin=2)
    a = np.array(im.pixels[:], np.float32).reshape(px, px, 4)
    a[..., :3] = np.round(np.clip(a[..., :3], 0, 1) * 15) / 15                       # 16 grey levels, PS2-style
    im.pixels.foreach_set(a.ravel())
    p = os.path.join(T.TEX, "DIRT_%s.png" % o.name); im.filepath_raw = p; im.file_format = "PNG"; im.save()
    for slot in o.material_slots:                                   # wire: albedo x dirt x LIFT, point-filtered, Dirt UV
        m = slot.material; nt = m.node_tree; outn = next(n for n in nt.nodes if n.type == "OUTPUT_MATERIAL")
        nt.nodes.remove(nt.nodes["DirtBake"]); t = nt.nodes["DirtImg"]; t.interpolation = "Closest"
        if m["_surf"]: nt.links.new(nt.path_resolve(m["_surf"]), outn.inputs[0])
        if not grimeable(m): nt.nodes.remove(t); continue
        uv = nt.nodes.new("ShaderNodeUVMap"); uv.uv_map = "Dirt"; nt.links.new(uv.outputs[0], t.inputs[0])
        b = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED"); src = b.inputs["Base Color"].links[0].from_socket
        mix = nt.nodes.new("ShaderNodeMix"); mix.data_type = "RGBA"; mix.blend_type = "MULTIPLY"; mix.inputs["Factor"].default_value = 1.0
        lift = nt.nodes.new("ShaderNodeMix"); lift.data_type = "RGBA"; lift.blend_type = "MULTIPLY"; lift.inputs["Factor"].default_value = 1.0
        lift.inputs[7].default_value = (LIFT, LIFT, LIFT, 1)
        nt.links.new(t.outputs["Color"], lift.inputs[6]); nt.links.new(src, mix.inputs[6]); nt.links.new(lift.outputs[2], mix.inputs[7])
        nt.links.new(mix.outputs[2], b.inputs["Base Color"])
    return p

def render():
    p = os.path.join(S.OUT, "T19_P_ingame_%s.png" % VER)
    sc = S.build(); T.texture_scene()
    eng = sc.render.engine; sc.render.engine = "CYCLES"; sc.cycles.samples = 64
    try: sc.cycles.device = "GPU"
    except Exception: pass
    ng = mask_group()
    for o in groups(): print("BAKED", bake(o, ng))
    sc.render.engine = eng
    if os.path.exists(p): print("EXISTS", p)
    else: sc.render.filepath = p; bpy.ops.render.render(write_still=True); print("WROTE", p)
    bl = os.path.join(S.OUT, "T19_P_scene_%s.blend" % VER)
    if not os.path.exists(bl): V.save_blend(bl)

def cards():
    P = V.load(os.path.join(S.OUT, "T19_P_ingame_%s.png" % VER)); P3 = V.load(os.path.join(S.OUT, "T19_P_ingame_v10.png"))
    S.out(S.frame(S.up(P, 2), S.ORANGE), "Art - PS2 calib v4 grime baked in-game.png")
    g = np.zeros((S.PH * 2, S.PW * 2, 4), np.float32); g[..., 3] = 1             # round 3 | round 4 / zooms
    y0, x0, h, w = 100, 130, 141, 250
    for i, t in enumerate((P3, S.frame(P, S.ORANGE, 4), S.up(P3[y0:y0 + h, x0:x0 + w], 2)[:S.PH, :S.PW], S.up(P[y0:y0 + h, x0:x0 + w], 2)[:S.PH, :S.PW])):
        r, c = divmod(i, 2); hh, ww = t.shape[:2]
        g[r * S.PH:r * S.PH + hh, c * S.PW:c * S.PW + ww] = t
    S.out(g, "Art - PS2 calib v4 floating vs baked.png")

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "render"
    render() if arg == "render" else cards()
