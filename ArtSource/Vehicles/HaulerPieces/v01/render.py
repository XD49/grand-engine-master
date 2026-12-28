# blender -b --factory-startup -P render.py -- <out> <job ...>     jobs: look (quick views) | final      Blender, not the game
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); A = sys.argv[sys.argv.index("--")+1:]; OUT = A[0]; os.makedirs(OUT, exist_ok=True); sys.path[:0] = [HV, HV+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]
from rig import *; import rig, pieces; from pieces import DECK; import numpy as np
def dirty(m):
    """the steel picture x the colour painted on the corners"""
    t = m.node_tree; b = next(n for n in t.nodes if n.type == "BSDF_PRINCIPLED"); i = b.inputs["Base Color"]; src = i.links[0].from_socket if i.links else None; a = t.nodes.new("ShaderNodeVertexColor"); a.layer_name = "Dirt"; tex = next((n for n in t.nodes if n.type == "TEX_IMAGE" and "colour" in n.image.name or n.type == "TEX_IMAGE" and "Tarp" in n.image.name), None)
    l = tex.outputs[0].links[0]; to = l.to_socket; x = t.nodes.new("ShaderNodeMix"); x.data_type = "RGBA"; x.blend_type = "MULTIPLY"; x.inputs[0].default_value = 1; t.links.new(tex.outputs[0], x.inputs[6]); t.links.new(a.outputs[0], x.inputs[7]); t.links.new(x.outputs[2], to); m.use_backface_culling = True; return m
cl = bpy.data.materials.new("cloth"); cl.use_nodes = True; q = cl.node_tree; pb = q.nodes["Principled BSDF"]; i = q.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(HV+"/../../../Props/CrashMast/v02/tex/Tarp_Dark_128.png"); u = q.nodes.new("ShaderNodeUVMap"); u.uv_map = "tile"; q.links.new(u.outputs[0], i.inputs[0]); q.links.new(i.outputs[0], pb.inputs["Base Color"]); pb.inputs["Roughness"].default_value = .95; fog(cl, pb)
def packed(m):
    """packed snow in broad patches on what looks up; the game lays its own"""
    t = m.node_tree; N, K = t.nodes.new, t.links.new; b = next(n for n in t.nodes if n.type == "BSDF_PRINCIPLED"); g = N("ShaderNodeNewGeometry"); z = N("ShaderNodeSeparateXYZ"); K(g.outputs["True Normal"], z.inputs[0]); o = N("ShaderNodeTexCoord"); n = N("ShaderNodeTexNoise"); n.inputs["Scale"].default_value = .75; n.inputs["Detail"].default_value = 7; n.inputs["Roughness"].default_value = .62; K(o.outputs["Object"], n.inputs["Vector"])
    a = N("ShaderNodeMath"); a.operation = "MULTIPLY_ADD"; a.inputs[1].default_value = .62; K(z.outputs[2], a.inputs[0]); K(n.outputs[0], a.inputs[2]); e = N("ShaderNodeMapRange"); e.inputs[1].default_value, e.inputs[2].default_value = .985, 1.10; K(a.outputs[0], e.inputs[0])
    for q, v in (("Base Color", (.50, .53, .58, 1)), ("Metallic", 0.), ("Roughness", .95)):
        l = b.inputs[q].links[0].from_socket; s = N("ShaderNodeMix"); i = (0, 2, 3, 0)
        if q == "Base Color": s.data_type = "RGBA"; i = (0, 6, 7, 2)
        K(e.outputs[0], s.inputs[0]); K(l, s.inputs[i[1]]); s.inputs[i[2]].default_value = v; K(s.outputs[i[3]], b.inputs[q])
    return m
MT = [packed(dirty(mat("PlateGrid_Dry"))), packed(dirty(mat("TrimSteel_Dry"))), None, None, dirty(cl)]; MATS.pop("PlateGrid_DryFalse0.0"); MATS.pop("TrimSteel_DryFalse0.0"); MT[2:4] = [dirty(mat("PlateGrid_Dry")), dirty(mat("TrimSteel_Dry"))]
PLANE = next(o for o in sc.collection.all_objects if o.type == "MESH" and max(o.dimensions) > 300); PLANE.hide_render = True
def snow(hole=None, open_=(), bank=.38):
    """rough snow; under a hull it lies 4 cm under the floor. hole = (x0, x1, half width); a low bank lies against the closed walls, none in the gaps open_ = [(x0, x1, y side)]"""
    xs = np.concatenate([np.arange(-300, -24, 12.), np.arange(-24, 24.1, .5), np.arange(36, 301, 12.)]); n = len(xs); X, Y = np.meshgrid(xs, xs, indexing="ij"); Z = .10*np.sin(X/2.3+1)*np.sin(Y/3.1)+.06*np.sin(X/1.1+Y/1.7)+.5*np.sin(X/31)*np.sin(Y/27+1)*np.clip((np.hypot(X, Y)-16)/20, 0, 1)
    if hole:
        x0, x1, w = hole; d = np.maximum(np.maximum(x0-X, X-x1), np.abs(Y)-w); f = np.clip(d/2.2, 0, 1); Z = Z*f-.03*(1-f); q = np.exp(-np.clip(np.abs(Y)-w-.45, 0, 9)/.8)*np.clip((X-x0)/1.5, 0, 1)*np.clip((x1-X)/1.5, 0, 1)*(1+.35*np.sin(X*1.3)+.2*np.sin(X*3.1+1))
        for a, b, sd in open_: q = q*np.clip(np.maximum(np.maximum(a-X, X-b)/.9, (np.sign(Y) != sd)*1.), 0, 1)
        Z = Z+bank*q; Z = np.where(d < -.25, -.35, Z)
    me = bpy.data.meshes.new("hill"); me.from_pydata(np.stack([X, Y, Z], 2).reshape(-1, 3).tolist(), [], [(i*n+j, (i+1)*n+j, (i+1)*n+j+1, i*n+j+1) for i in range(n-1) for j in range(n-1)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("hill", me); sc.collection.objects.link(o); OBJ.append(o)
def put(name, hole=True):
    clear(); o = pieces.drawn(name, MT, sc.collection.objects.link); OBJ.append(o); s, info = pieces.make(name)
    if name in pieces.HULLS: h = info["h"]; snow((h.rows[h.in0]-info["cx"], h.rows[h.in1]-info["cx"], 2.85), [(a-info["cx"], b-info["cx"], y) for a, b, y in info["gaps"]])
    else: snow()
    bpy.context.view_layer.update(); return info
def flames(x, y, z=DECK):
    m = bpy.data.materials.get("flame")
    if not m: m = bpy.data.materials.new("flame"); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (0, 0, 0, 1); b.inputs["Emission Color"].default_value = (1, .30, .05, 1); b.inputs["Emission Strength"].default_value = 2.6
    v, F = [], []
    for k in range(3): a = k*1.05; c, s_ = math.cos(a), math.sin(a); n = len(v); v += [(x+q*c*.24, y+q*s_*.24, z+t*.75) for q, t in ((-1, .12), (1, .12), (.55, .5), (.05, 1.-.18*k), (-.7, .45))]; F.append(tuple(range(n, n+5)))
    me = bpy.data.meshes.new("flame"); me.from_pydata(v, [], F); me.materials.append(m); o = bpy.data.objects.new("flame", me); sc.collection.objects.link(o); OBJ.append(o); D_ = HV+"/../../../Buildings/Campfire/d0_256_A/"; bpy.ops.import_scene.fbx(filepath=D_+"CampfireA_d0_256.fbx")
    for o in list(bpy.context.selected_objects):
        OBJ.append(o)
        if o.type == "MESH":
            w = bpy.data.materials.new("camp"); w.use_nodes = True; b = w.node_tree.nodes["Principled BSDF"]; i = w.node_tree.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(D_+("CAMP_Ember_albedo_64.png" if "Ember" in o.name else "CampfireA_d0_atlas_256.png"), check_existing=True); w.node_tree.links.new(i.outputs[0], b.inputs["Base Color"]); o.data.materials.clear(); o.data.materials.append(w); from mathutils import Matrix; mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = Matrix.Translation((x, y, z)) @ mw
def air(kind, fire_at=None):
    light("night" if kind == "night" else "day", 260); fl.energy = 0
    if fire_at: fire.location = (*fire_at, DECK+.65); fl.energy = 330 if kind == "night" else 90; fl.color = (1, .50, .20)
    if kind == "fog": [setattr(k.inputs[1], "default_value", -.022) for k, _ in FOG]
def shoot(n, w=1600, h=900): sc.render.resolution_x, sc.render.resolution_y = w, h; sc.render.filepath = f"{OUT}/{n}.png"; bpy.ops.render.render(write_still=True)
def man(x, y, t=0., z=0.): b = body(x, y, t); b.location.z = z; return b
if __name__ == "__main__":
    J = A[1:]
    if "look" in J:
        for n in [k for k in {**pieces.HULLS, **pieces.SMALL} if k in J or not set(J) & {**pieces.HULLS, **pieces.SMALL}.keys()]:
            i = put(n); hull = n in pieces.HULLS; r = 17 if hull else 10
            man(*((i["stand"][0]-i["cx"], i["stand"][1], 0, DECK) if hull else (-4.5, -2.5, .5))); air("day")
            for k, a in enumerate((-125, -50, 40, 130)): look((r*math.cos(math.radians(a)), r*math.sin(math.radians(a)), 4.2 if hull else 2.4), (0, 0, 1.9 if hull else 1.2), 60); shoot(f"look_{n}_{k}", 1200, 675)
            if hull: air("day", (i["fire"][0]-i["cx"], i["fire"][1])); x, y = i["stand"]; x -= i["cx"]; look((x+(1.2 if n == "Hauler_Tail" else 0), .1, 1.75), (x+(9 if n != "Hauler_Nose" else -9), 0, 1.5), 75); shoot(f"look_{n}_in", 1200, 675)
    # hull: (outside camera, its aim), (inside camera, its aim), the man outside, the man inside
    VIEW = {"Hauler_Nose": (((7.5, -10.2, 2.3), (.2, .2, 2.3)), ((6.0, -1.5, 1.8), (1.2, .7, 1.75)), (4.4, -4.2, -.6), (2.2, -.3, .5)),
            "Hauler_Mid": (((-9.5, 14.5, 2.6), (-.6, .5, 2.4)), ((.2, -1.2, 1.8), (8.6, .5, 1.6)), (-3.4, 4.6, 2.6), (4.3, 1.4, -1.6)),
            "Hauler_Tail": (((-10.5, -8.2, 2.5), (.2, .1, 2.6)), ((-3.9, -.6, 1.8), (3.0, .2, 1.75)), (-6.3, -2.4, -1.), (1.9, 1.0, 2.4))}
    if "final" in J:
        for n in [k for k in VIEW if k in J or not set(J) & VIEW.keys()]:
            (oc, oa), (ic, ia), mo, mi = VIEW[n]
            for t in ("day", "night"):
                i = put(n); f = (i["fire"][0]-i["cx"], i["fire"][1]); flames(*f); man(*mo[:2], mo[2]); man(mi[0], mi[1], mi[2], DECK); air("night" if t == "night" else "day", f); look(oc, oa, 62); shoot(f"{n}_{t}_outside"); look(ic, ia, 78); shoot(f"{n}_{t}_inside")
    if "sunk" in J:                                         # as the game will lay them: 25 cm in, the dug-in edge low, no banks
        from mathutils import Matrix, Vector
        for n, t, cams in (("Hauler_Nose", 2.5, ((-13, -8, 1.3), (11, -9, 1.5))), ("Hauler_Mid", 3, ((-7, -14, 1.2), (6, 14, 1.5))), ("Hauler_Tail", 3, ((13, 8, 1.2), (-10, -9, 1.5)))):
            i = put(n, False); OBJ[-1].hide_render = True; h = i["h"]; snow((h.rows[h.in0]-i["cx"], h.rows[h.in1]-i["cx"], 2.6), bank=0); d = Vector((*pieces.SLIDE[n], 0)); OBJ[0].matrix_world = Matrix.Translation((0, 0, pieces.LIFT-.25)) @ Matrix.Rotation(math.radians(t), 4, Vector((0, 0, 1)).cross(d)); man(*{"Hauler_Nose": (4, -5), "Hauler_Mid": (0, 5), "Hauler_Tail": (-4, -4.6)}[n], .5); air("day")
            for k, c in enumerate(cams): look(c, (0, 0, 1.7), 66); shoot(f"sunk_{n}_{k}", 1200, 675)
    if "small" in J:
        for n, c, a, m in (("Hauler_Engine", (-6.5, -7.5, 2.0), (0, 0, 1.4), (-3.4, -3.2)), ("Hauler_HullSlice", (5.0, 7.5, 2.0), (0, 0, 2.2), (3.0, 2.6)), ("Hauler_Propeller", (-6.0, -5.5, 1.9), (0, 0, 1.8), (-1.6, -2.8)), ("Hauler_Fin", (-6.5, -10., 2.0), (0, 0, 3.7), (-3.6, -2.0)), ("Hauler_WingEnd", (-7.0, 6.0, 2.2), (0, 0, 1.2), (-3.4, .6))):
            put(n); man(*m, .6); air("day"); look(c, a, 62); shoot("small_"+n, 1200, 675)
    if "solid" in J:
        g = [flat(f"col{i}", c) for i, c in enumerate(((.10, .16, .22), (.20, .12, .07), (.08, .17, .12), (.17, .16, .08), (.14, .10, .18)))]
        for n in pieces.HULLS:
            put(n); OBJ[0].hide_render = True; _, P = pieces.solid(n, lambda o: None)
            for k, (v, F) in enumerate(P): me = bpy.data.meshes.new("p"); me.from_pydata(v, [], F); me.materials.append(g[k % 5]); o = bpy.data.objects.new("p", me); sc.collection.objects.link(o); OBJ.append(o)
            (oc, oa), _, mo, mi = VIEW[n]; man(*mo[:2], mo[2]); man(mi[0], mi[1], mi[2], DECK); air("day"); look(oc, oa, 62); shoot("solid_"+n, 1200, 675)
