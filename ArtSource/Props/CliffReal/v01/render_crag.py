# blender -b --factory-startup -P render_crag.py -- <out> <picture ...>      ART-CLIFF-REAL-1 stills: front turn above far foot close side. Blender, not the game
import sys, os, math; HC = os.path.dirname(os.path.abspath(__file__)); AC = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HC, HC+"/../../SmallWreck/v03"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AC[0], "none"]
from render3 import *; import crag
def rock_mat():
    """one tiling rock picture laid on from three sides, 64 pixels a metre, darkened in layers and corners. Snow dust where the face leans back"""
    m = MATS["snow"].copy(); m.name = "Rock_Tile"; q = m.node_tree; pb = q.nodes["Principled BSDF"]; [q.links.remove(l) for l in list(q.links) if l.to_node == pb]; n = q.nodes.new; L = q.links.new; pb.inputs["Roughness"].default_value = .92; pb.inputs["Metallic"].default_value = 0
    tc = n("ShaderNodeTexCoord"); mp = n("ShaderNodeMapping"); mp.inputs["Rotation"].default_value = (0, math.radians(-9), 0); L(tc.outputs["Object"], mp.inputs[0]); mp.inputs["Scale"].default_value = (.25, .25, .25)
    i = n("ShaderNodeTexImage"); i.image = bpy.data.images.load(HC+"/../../../_PhotoSource/ambientCG/Rock051/Rock051_1K-JPG_Color.jpg"); i.image.scale(256, 256); i.projection = "BOX"; i.projection_blend = .15; L(mp.outputs[0], i.inputs[0])
    bw = n("ShaderNodeRGBToBW"); L(i.outputs[0], bw.inputs[0]); r = n("ShaderNodeValToRGB"); e = r.color_ramp.elements; e[0].position, e[1].position = .16, .52; e[0].color, e[1].color = (.10, .102, .106, 1), (.80, .80, .81, 1); L(bw.outputs[0], r.inputs[0])
    sx = n("ShaderNodeSeparateXYZ"); mp2 = n("ShaderNodeMapping"); mp2.inputs["Rotation"].default_value = (math.radians(-7), math.radians(9), 0); L(tc.outputs["Object"], mp2.inputs[0]); w = n("ShaderNodeTexNoise"); w.inputs["Scale"].default_value = 1.; w.inputs["Detail"].default_value = 4; sc_ = n("ShaderNodeMapping"); sc_.inputs["Scale"].default_value = (.10, .10, 1.1); L(mp2.outputs[0], sc_.inputs[0]); L(sc_.outputs[0], w.inputs["Vector"])
    rr = n("ShaderNodeValToRGB"); rr.color_ramp.elements[0].position = .32; rr.color_ramp.elements[1].position = .66; rr.color_ramp.elements[0].color = (.55, .55, .56, 1); rr.color_ramp.elements[1].color = (1.35, 1.33, 1.28, 1); L(w.outputs[0], rr.inputs[0]); mu = n("ShaderNodeMix"); mu.data_type = "RGBA"; mu.blend_type = "MULTIPLY"; mu.inputs[0].default_value = 1; L(r.outputs[0], mu.inputs[6]); L(rr.outputs[0], mu.inputs[7])
    va = n("ShaderNodeVertexColor"); va.layer_name = "ao"; mv = n("ShaderNodeMix"); mv.data_type = "RGBA"; mv.blend_type = "MULTIPLY"; mv.inputs[0].default_value = 1; L(mu.outputs[2], mv.inputs[6]); L(va.outputs[0], mv.inputs[7])
    g = n("ShaderNodeNewGeometry"); sz = n("ShaderNodeSeparateXYZ"); L(g.outputs["Normal"], sz.inputs[0]); no = n("ShaderNodeTexNoise"); no.inputs["Scale"].default_value = 2.2; no.inputs["Detail"].default_value = 6; L(tc.outputs["Object"], no.inputs["Vector"]); ma = n("ShaderNodeMath"); ma.operation = "MULTIPLY_ADD"; ma.inputs[1].default_value = 1.1; L(no.outputs[0], ma.inputs[0]); L(sz.outputs[2], ma.inputs[2]); mr = n("ShaderNodeMapRange"); mr.inputs[1].default_value = 1.02; mr.inputs[2].default_value = 1.16; L(ma.outputs[0], mr.inputs[0])
    mx = n("ShaderNodeMix"); mx.data_type = "RGBA"; L(mr.outputs[0], mx.inputs[0]); L(mv.outputs[2], mx.inputs[6]); mx.inputs[7].default_value = (.62, .65, .69, 1); L(mx.outputs[2], pb.inputs["Base Color"]); LK.append(m); return m
from mathutils.bvhtree import BVHTree
def dark(o, far=2.2, rays=24):
    """corners and cracks darker, kept as one colour a point (no picture needed)"""
    me = o.data; T = BVHTree.FromPolygons([v.co for v in me.vertices], [p.vertices[:] for p in me.polygons]); D = []
    for i in range(rays): z = 1-2*(i+.5)/rays; a = i*2.39996; q = math.sqrt(1-z*z); D.append(V((q*math.cos(a), q*math.sin(a), z)))
    c = me.color_attributes.new("ao", "FLOAT_COLOR", "POINT")
    for v in me.vertices:
        w = h = 0
        for d in D:
            k = d.dot(v.normal)
            if k > .1: w += k; r = T.ray_cast(v.co+v.normal*.06, d, far)[3]; h += k*(1 if r is None else (r/far)**.7)
        x = (h/w)**1.4 if w else 1; x = .25+.75*x; c.data[v.index].color = (x, x, x, 1)
with bpy.data.libraries.load(HC+"/Crag_v01.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("Crag_")]
CR = {o.name: o for o in b.objects}; RM = rock_mat()
for n, o in CR.items():
    if n.endswith("Snow"): o.data.materials.append(MATS["snow"]); [p.__setattr__("use_smooth", True) for p in o.data.polygons]
    else: dark(o); o.data.materials.append(RM)
RK, SW = CR["Crag_A"], CR["Crag_A_Snow"]
bpy.context.view_layer.update()
def terrain(gr=None):
    gr = gr or crag.ground
    xs = np.unique(np.r_[np.arange(-320, -40, 8.), np.arange(-40, 40.1, .5), np.arange(40, 321, 8.)]); ys = np.unique(np.r_[np.arange(-240, -20, 8.), np.arange(-20, 24, .5), np.arange(24, 200, 8.)]); X, Y = np.meshgrid(xs, ys, indexing="ij"); Z = gr(X, Y); n, m = X.shape
    me = bpy.data.meshes.new("hill"); me.from_pydata(np.stack([X, Y, Z], 2).reshape(-1, 3).tolist(), [], [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1)]); o = bpy.data.objects.new("hill", me); [p.__setattr__("use_smooth", True) for p in me.polygons]; me.materials.append(MATS["snow"]); add(o, Matrix())
def show(x=None, y=None, t=.3, turn=0):
    clear(); terrain(); add(RK.copy(), Matrix()); add(SW.copy(), Matrix()); bpy.context.view_layer.update()
    if x is not None: man(x, y, t, float(crag.ground(x, y)))
def glow(c):
    m = bpy.data.materials.new("mark"); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (0, 0, 0, 1); b.inputs["Emission Color"].default_value = (*c, 1); b.inputs["Emission Strength"].default_value = 1.; return m
FIND = (1.8, .8, 8.3)
def marks():
    """orange = a ledge bare hands reach without walking round the back; dots = the way to the find; blue = the find's ledge (from climb.py -- 2.9 2)"""
    import json; Ls = json.load(open(HC+"/ledges.json")); F = min(Ls, key=lambda d: (V(d["mid"])-V(FIND)).length); g = .1
    for L, c in (([p for d in Ls if d["hand"] and d is not F for p in d["pts"]], (1, .32, .02)), (F["pts"], (.02, .45, 1))):
        v = [(x+a, y+b, z+.10) for x, y, z in L for a, b in ((-g, -g), (g, -g), (g, g), (-g, g))]; me = bpy.data.meshes.new("mark"); me.from_pydata(v, [], [tuple(range(4*i, 4*i+4)) for i in range(len(L))]); me.materials.append(glow(c)); add(bpy.data.objects.new("mark", me), Matrix())
    m = glow((1, .9, .1)); W = [V(q) for q in F["way"]]; W = W[next(i for i, q in enumerate(W) if q.y > -6.2):]
    for a, b in zip(W, W[1:]):
        n = max(1, round((b-a).length/.35))
        for i in range(n):
            q = a.lerp(b, i/n); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=.09, location=(q.x, q.y-.12, q.z+.2)); o = bpy.context.object; o.data.materials.append(m); OBJ.append(o)
    print("FIND", F["mid"], F["area"], F["steps"])
def G0(x, y): x, y = np.asarray(x, float), np.asarray(y, float); return crag.ground(x*.8+61, y*.9-.02*x)-.9*np.exp(-((x+2.5)/2.5)**2)
def other():
    """another cliff from the same four lumps, turned, sunk and one of them used twice"""
    clear(); terrain(G0)
    for n, x, y, z, t, k in (("P1", 7.4, 1.0, -3.2, -24, 1.), ("P2", -3.2, .6, 0, 26, 1.1), ("P3", -11.4, 1.6, -.3, -48, 1.15), ("P3", 1.6, 3.4, .8, -14, 1.)):
        b0 = next(q for q in crag.BUT if q[0] == crag.PIECES[n][0][0]); z += float(G0(x, y+2))-k*float(crag.ground(b0[1], b0[2]+2))-.3
        for e in ("", "_Snow"): add(CR["Crag_"+n+e].copy(), Matrix.Translation((x, y+2, z)) @ Matrix.Rotation(math.radians(t), 4, "Z") @ Matrix.Scale(k, 4))
    bpy.context.view_layer.update(); man(4.2, -6., .3, float(G0(4.2, -6.)))
def old():
    """the wall the director turned down, put up by its own script"""
    clear(); C8 = HC+"/../../CliffKit/v08_game/"; src = open(C8+"render8.py", encoding="utf8").read(); ns = dict(globals()); D = ns["D"] = {}
    with bpy.data.libraries.load(C8+"CliffGame_v08.blend") as (a, b): names = [n for n in a.objects if not n.startswith("COL_")]; b.objects = names[:]
    for n, o in zip(names, b.objects):
        D[n] = o; i = next((q.image for m in o.data.materials if m and m.use_nodes for q in m.node_tree.nodes if q.type == "TEX_IMAGE" and q.image), None)
        if "Snow" in n or i is None: m = MATS["snow"]
        elif i.name in OLDM: m = OLDM[i.name]
        else:
            m = OLDM[i.name] = MATS["snow"].copy(); t = m.node_tree; pb = t.nodes["Principled BSDF"]; [t.links.remove(l) for l in list(t.links) if l.to_node == pb]; q = t.nodes.new("ShaderNodeTexImage"); q.image = i; t.links.new(q.outputs[0], pb.inputs["Base Color"]); pb.inputs["Roughness"].default_value = .92; LK.append(m); print("OLD", i.filepath, i.size[:])
        o.data.materials.clear(); o.data.materials.append(m)
    exec(src[src.index("ss = lambda"):src.index("R = lambda x, y")], ns); ns["scene"]("A"); bpy.context.view_layer.update(); man(-5, -5, .3, float(ns["ground"](np.array(-5.), np.array(-5.))[0]))
OLDM = {}
def air2(k): air(k); fogsync(); sync()
R(1600, 1000)
CAM = dict(front=((1, -27, 3.2), (-.5, 0, 6.0), 70, (3.2, -7)), turn=((-19.5, -18.5, 3.), (-.5, 1.0, 5.4), 70, (-7.5, -5.8)), side=((21, -15, 3), (3, 1, 5.5), 70, (9, -5)), above=((-9, -17, 24), (-.5, 2.5, 4), 70, (3.2, -7)), close=((3.0, -8.2, 2.0), (.6, 0, 5.2), 70, (-.5, -4.6)), far=((-14, -100, 1.6), (0, 0, 6), 70, None), oldfront=((-4, -46, 4), (0, 0, 10), 70, None), oldturn=((-36, -36, 4), (0, 0, 10), 70, None), oldabove=((-22, -36, 44), (0, 2, 8), 70, None), oldfar=((-14, -100, 1.6), (0, 0, 10), 70, None), markfront=((4, -19, 6.), (1.2, 0, 5.9), 60, None), markturn=((-13, -15, 6.), (-1.5, 1.0, 6.), 60, None), othertall=((-14, -14, 3.), (0, 1, 5), 70, None), other=((1, -27, 3.2), (.5, 0, 5.2), 70, None), otherturn=((19, -18.5, 3.), (1, 1.0, 4.6), 70, None))
if __name__ == "__main__":
    for k in AC[1:]:
        e, t, f, p = CAM[k]; old() if "old" in k else other() if "other" in k else show(*(p or (None, None))); marks() if k.startswith("mark") else None; air2("game" if "far" in k else "clear"); e = V(e); e.z = max(e.z, float(crag.ground(e.x, e.y))+1.6) if "above" not in k and "o" != k[0] else e.z; aim(e, t, f); shoot(f"{OUT}/{k}.png")
