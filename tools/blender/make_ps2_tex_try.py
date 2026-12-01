# #32: the approved PS2 look (round 4: photo tiles + wear + baked dirt map) tried on other models and places.
# Art Director, 2026-12-01. Director: "I like this look now. Can we try this on other models or places too, before we commit?"
# Same light, haze and PS2 resolution as the calib (make_style_calib.build), with three new subjects:
#   the engine (P1 stepped pyramid grey box), the factory buildings (drill, smelters, walls) and Home from the factory camera.
# Each shot is rendered twice: textured without dirt, then with the baked dirt maps.
# Run: blender -b --factory-startup --python tools/blender/make_ps2_tex_try.py
import bpy, math, os, sys
import numpy as np
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_ps2_tex_grime4 as G4                     # round 4 bake (also patches T.make with the wear step)
import make_buildings_s0 as B
T, S, V = G4.T, G4.S, G4.V
VER = "v12"
T.VER = VER; T.TEX = os.path.join(S.OUT, "tex", VER); os.makedirs(T.TEX, exist_ok=True)
OUTR = os.path.join(S.OUT, "try")
os.makedirs(OUTR, exist_ok=True)
ENG = os.path.join(V.ROOT, "ArtSource", "Relic", "Options", "Pyramid", "PH_RelicOpt2_PyramidP1_s0_v01.blend")
EX, EY = 45.0, 30.0                                  # engine position (south face toward -Y)
HX, HY = 63.0, 9.0                                   # the buildings, south-east of the plinth
PHOTOKEY = dict(stone="stone", bone="stone", steel="steel", steel_hi="steel", steel_lo="steel_lo", blued="steel_lo",
                belt="steel_lo", liner="liner", burnished="scrap", brass="scrap",
                Steel="steel", SteelDark="steel_lo", Brick="stone", WallBody="stone", WallCap="steel_lo",
                OreTint="scrap", OutMarker="liner", OwnerBand="steel_lo")
GLOW = dict(ember=("#FF8A3A", 4.0), heat=("#FFB060", 3.0), FurnaceGlow=("#FF6A1A", 3.0), StatusLamp=("#5ED16A", 3.0))

def base_name(m):
    n = m.name.split(".")[0]
    for p in ("M_PH_", "PH_"):
        if n.startswith(p): return n[len(p):]
    return None

def append_engine():
    with bpy.data.libraries.load(ENG) as (src, dst): dst.objects = [n for n in src.objects]
    coll = bpy.data.collections.new("Engine"); bpy.context.scene.collection.children.link(coll)
    out = []
    for o in dst.objects:
        if o is None: continue
        if o.type != "MESH" or o.hide_render or o.name.split(".")[0] in ("Ground", "PH_PlayerScale", "PH_BeltScale", "PitGlow"):
            bpy.data.objects.remove(o); continue
        o.data = o.data.copy()                       # quadrants are linked copies: own mesh before join
        coll.objects.link(o); out.append(o)
    for o in out:
        if o.parent is None: o.location += Vector((EX, EY, 0))
    return out

def buildings():
    groups = []
    for fn, x, y in ((B.drill, HX, HY), (B.smelter, HX + 3.0, HY + 0.5), (B.smelter, HX + 4.4, HY + 0.5)):
        root, _ = fn(); root.location = (x, y, 0 if fn is not B.drill else 0.5)
        groups.append(root)
    R = S.R
    S.V.obj("Deposit", [R.p_cyl((HX, HY, 0), (HX, HY, 0.5), 1.3, 8, r2=1.1)], "rock")
    for i in range(6):
        root, _ = B.wall(); root.location = (HX - 2.5 + i, HY + 3.0, 0); groups.append(root)
    return groups

def tree_meshes(root):
    out = [root] if root.type == "MESH" else []
    for c in root.children: out += tree_meshes(c)
    return out

def texture_new():
    """the same PS2 photo method on the engine and building materials (each keeps its own base colour)"""
    for m in list(bpy.data.materials):
        k = base_name(m)
        if k in GLOW:
            hx, st = GLOW[k]; m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
            o = nt.nodes.new("ShaderNodeOutputMaterial"); e = nt.nodes.new("ShaderNodeEmission")
            e.inputs[0].default_value = S.R.lin(hx); e.inputs[1].default_value = st; nt.links.new(e.outputs[0], o.inputs[0]); continue
        if k not in PHOTOKEY or (m.use_nodes and any(n.type == "TEX_IMAGE" for n in m.node_tree.nodes)): continue
        if m.name.startswith("M_PH_") and k in T.PHOTO: continue                      # calib materials: done by T.texture_scene
        base = [S.srgb(c) for c in m.diffuse_color[:3]]
        steps = T.make(PHOTOKEY[k], base)
        im = bpy.data.images.load(T.save(steps[-1], "P_try_%s_albedo" % m.name.replace(".", "_")), check_existing=True)
        m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
        out = nt.nodes.new("ShaderNodeOutputMaterial"); b = nt.nodes.new("ShaderNodeBsdfPrincipled")
        b.inputs["Roughness"].default_value = 0.85
        try: b.inputs["Specular IOR Level"].default_value = 0.25
        except Exception: pass
        nt.links.new(b.outputs[0], out.inputs[0])
        nt.links.new(S.tex_node(nt, im, S.DENS.get(PHOTOKEY[k], 128) / S.N, 0).outputs["Color"], b.inputs["Base Color"])

def join(objs, name):
    objs = [o for o in objs if o.type == "MESH" and o.name in bpy.data.objects and any(G4.grimeable(m) for m in o.data.materials)]
    if not objs: return None
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs: o.hide_set(False); o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]; bpy.ops.object.join()
    j = bpy.context.object; j.name = name; return j

def cams():
    R = S.R; out = []
    c = R.cam("C_try_engine", (EX + 9.0, EY - 31.0, 2.2), look=(EX + 1.0, EY - 10.0, 6.0), lens=22); out.append(("engine", c))
    c = R.cam("C_try_factory", (HX + 6.0, HY - 9.0, 2.0), look=(HX + 0.6, HY + 0.4, 0.8), lens=26); out.append(("factory", c))
    p, yw = math.radians(35), math.radians(45); d = Vector((math.cos(p) * math.sin(yw), math.cos(p) * math.cos(yw), -math.sin(p)))
    tgt = Vector((EX + 8.0, EY - 12.0, 3.0))
    c = R.cam("C_try_home", tuple(tgt - d * 200), look=tuple(tgt), ortho=44); out.append(("home", c))
    for _, c in out: c.data.clip_end = 2000
    return out

def render_all(tag):
    sc = bpy.context.scene
    for name, c in cams_list:
        sc.camera = c; p = os.path.join(OUTR, "T32_%s_%s_%s.png" % (name, tag, VER))
        sc.render.filepath = p; bpy.ops.render.render(write_still=True); print("WROTE", p)

if __name__ == "__main__":
    sc = S.build(); T.texture_scene()
    eng = append_engine(); roots = buildings()
    texture_new()
    cams_list = cams()
    render_all("clean")
    eng_c = Vector((EX, EY, 0)); quads = {}
    for o in eng:
        bb = [o.matrix_world @ Vector(b) for b in o.bound_box]; c = sum(bb, Vector()) / 8
        span = max(b.x for b in bb) - min(b.x for b in bb)
        k = "centre" if span > 18 else ("%s%s" % ("E" if c.x > EX else "W", "N" if c.y > EY else "S"))
        quads.setdefault(k, []).append(o)
    joined = [join(v, "Dirt_eng_" + k) for k, v in quads.items()]
    joined += [join(tree_meshes(r), "Dirt_" + r.name) for r in roots]
    eevee = sc.render.engine; sc.render.engine = "CYCLES"; sc.cycles.samples = 64
    try: sc.cycles.device = "GPU"
    except Exception: pass
    ng = G4.mask_group()
    for o in G4.groups() + [j for j in joined if j]: print("BAKED", G4.bake(o, ng))
    sc.render.engine = eevee
    render_all("dirt")
    V.save_blend(os.path.join(OUTR, "T32_try_scene_%s.blend" % VER))
