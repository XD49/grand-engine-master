# blender -b --factory-startup -P render.py -- <out> [names]     each piece beside a dark steel wall, day and my own 20:00 (not the game's); the game's 70 degree view. Eevee.
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.dont_write_bytecode = True; sys.path.insert(0, H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"); from rig import *
A = sys.argv[sys.argv.index("--")+1:]; OUT = A[0]; WANT = A[1:]; sc.render.resolution_x, sc.render.resolution_y = 1600, 900; D = bpy.data.objects
[bpy.ops.import_scene.fbx(filepath=H+"/"+f) for f in ("SnowDrifts_v01.fbx", "SnowInside_v01.fbx")]; SRC = {o.name: o for o in D if o.name.startswith(("DRIFT", "SNOW_"))}; MW = {n: o.matrix_world.copy() for n, o in SRC.items()}
def dark(k=.42):                                                       # the project's own steel plate, darkened to wreck steel
    m = mat("Plate_64"); x = [q for q in m.node_tree.nodes if q.type == "VECT_MATH"][0]
    if not m.get("dk"): c = m.node_tree.nodes.new("ShaderNodeMix"); c.data_type = "RGBA"; c.blend_type = "MULTIPLY"; c.inputs[0].default_value = 1; c.inputs[7].default_value = (k, k, k, 1); l = x.outputs[0].links[0].to_socket; m.node_tree.links.new(x.outputs[0], c.inputs[6]); m.node_tree.links.new(c.outputs[2], l); m["dk"] = 1
    return m
U = lambda a, z, i, L: (a/1.6+i*.3, z/1.6)
def put(n, x): o = SRC[n].copy(); sc.collection.objects.link(o); o.matrix_world = Matrix.Translation((x, 0, 0))@MW[n]; o.hide_render = False; OBJ.append(o); [o.data.materials.clear(), o.data.materials.append(MATS["snow"])] if n.startswith("DRIFT") else fogged(o)
from mathutils import Matrix
def fogged(o):
    m = o.data.materials[0]; i = [q for q in m.node_tree.nodes if q.type == "TEX_IMAGE"][0]; i.image = bpy.data.images.load(H+"/SnowInside_256.png"); i.interpolation = "Linear"; b = m.node_tree.nodes["Principled BSDF"]; L = m.node_tree.links; L.new(i.outputs[0], b.inputs["Base Color"]); [L.remove(l) for l in b.inputs["Alpha"].links]
    g = m.node_tree.nodes.new("ShaderNodeMath"); g.operation = "GREATER_THAN"; g.inputs[1].default_value = .5; L.new(i.outputs[1], g.inputs[0]); L.new(g.outputs[0], b.inputs["Alpha"]); b.inputs["Roughness"].default_value = .95; b.inputs["Specular IOR Level"].default_value = .1
for o in SRC.values(): o.hide_render = True
V_ = {"S": ([("DRIFT_S", 0)], (-.6, -3.9, 1.75), (.1, -.3, .55), (1.5, -.7)), "M": ([("DRIFT_M", 0)], (-.9, -4.9, 1.8), (.1, -.5, .6), (2.1, -.9)), "L": ([("DRIFT_L", 0)], (-1.4, -6.4, 1.85), (.2, -.7, .75), (3.2, -1.2)),
      "row": ([("DRIFT_End_Left", -5.85), ("DRIFT_M_Join", -3.25), ("DRIFT_L_Join", .75), ("DRIFT_S_Join", 4), ("DRIFT_End_Right", 5.85)], (-4.2, -8.8, 2.1), (-.6, -.6, .5), (1.4, -3.6)), "crest": ([("DRIFT_End_Left", -3.6), ("DRIFT_L_Join", 0), ("DRIFT_End_Right", 3.6)], (-3.4, -1.5, 2.5), (1.2, -.5, .7), (3.9, -1.2))}
for n, k, d, bx in (("SJ", "S_Join", 4.2, 1.5), ("MJ", "M_Join", 5.0, 2.2), ("LJ", "L_Join", 6.4, 3.3), ("EL", "End_Left", 4.4, 1.9), ("ER", "End_Right", 4.4, 1.9)): V_[n] = ([("DRIFT_"+k, 0)], (-.35*d, -d, 1.8), (.1, -.5, .6), (bx, -1))
for n, (ps, c, a, mx) in V_.items():
    if WANT and n not in WANT: continue
    clear(); [put(*p) for p in ps]; box(-14, 14, 0, .3, -.2, 3.1, dark(), U); body(*mx, .5); look(c, a)
    for t in ("day", "night"):
        fire.location = (c[0]-1.6, c[1]+1.1, .8) if n != 'crest' else (-1, -4.5, .8); light(t, {'row': 520, 'L': 330, 'M': 230}.get(n, 170)); shoot(f"{OUT}/{n}_{t}.png")
if not WANT or "inside" in WANT:                                       # a closed dark hull: the only day comes through the hole
    clear(); D["Plane"].hide_render = True; m = dark(); put("SNOW_Inside", 0); box(-3, 3, -6, .2, -.2, 0, m, U); box(-3, 3, -6, .2, 2.5, 2.7, m, U); box(-3.2, -3, -6, .2, 0, 2.5, m, U); box(3, 3.2, -6, .2, 0, 2.5, m, U); box(-3, 3, -6.2, -6, 0, 2.5, m, U)
    h = [(-.42, .55), (-.2, .30), (.18, .24), (.47, .45), (.40, .98), (.08, 1.22), (-.30, 1.05)]; O_ = [(-3, 0), (3, 0), (3, 2.5), (-3, 2.5)]; q = [(0, 1, (0, 1, 2, 3)), (1, 2, (3, 4)), (2, 3, (4, 5, 6)), (3, 0, (6, 0))]; vs = [(x, 0, z) for x, z in O_+h]; F = [(a, b, *[4+i for i in reversed(k)]) for a, b, k in q]; mesh(vs, F, [[(vs[i][0]/1.6, vs[i][2]/1.6) for i in f] for f in F], [m]); body(1.55, -1.5, 1.9)
    al = bpy.data.lights.new("hole", "AREA"); ao = D.new("hole", al); sc.collection.objects.link(ao); al.shape = "RECTANGLE"; al.size, al.size_y = 1.3, 1.3; ao.location = (0, .75, 1.35); ao.rotation_euler = (math.radians(-62), 0, 0)
    look((-1.7, -3.7, 1.8), (.3, -1.0, .25)); sun.hide_render = True
    for t in ("day", "night"):
        fire.location = (-1.4, -1.5, .5); light(t, 120); bg.inputs[0].default_value = (*((.035, .037, .04) if t == "day" else (.004, .006, .008)), 1); al.energy = 130 if t == "day" else 1.2; al.color = (.9, .95, 1); fl.energy = 0 if t == "day" else 110; shoot(f"{OUT}/inside_{t}.png")
