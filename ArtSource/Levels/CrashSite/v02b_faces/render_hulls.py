# blender -b --factory-startup -P render_hulls.py -- <file.fbx> <tag> <out folder>     each hull outside and through its torn mouth, back faces NOT drawn (as in Unity). Eevee.
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"); from rig import *
f, tag, out = sys.argv[sys.argv.index("--")+1:][:3]; os.makedirs(out, exist_ok=True); before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f); new = [o for o in bpy.data.objects if o not in before]; light("day")
def cull(c):
    m = bpy.data.materials.new("cull"); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = .8; g = t.nodes.new("ShaderNodeNewGeometry"); tr = t.nodes.new("ShaderNodeBsdfTransparent"); mx = t.nodes.new("ShaderNodeMixShader")
    t.links.new(g.outputs["Backfacing"], mx.inputs[0]); t.links.new(b.outputs[0], mx.inputs[1]); t.links.new(tr.outputs[0], mx.inputs[2]); t.links.new(mx.outputs[0], t.nodes["Material Output"].inputs[0]); m.use_backface_culling = True; m.use_backface_culling_shadow = False; return m
ST, IN, SN = cull((.16, .165, .17)), cull((.09, .09, .095)), cull((.5, .53, .57))
for o in new:
    if o.type == "MESH": o.data.materials.clear(); o.data.materials.append(SN if o.name.startswith("BERM") else IN if o.name.startswith(("DEB", "MRK", "SCORCH", "HULL_Nose_")) else ST)
sc.render.resolution_x, sc.render.resolution_y = 1200, 800; D = {o.name: o for o in new}
for h, L in (("Mid", 15), ("Nose", 10.6), ("Tail", 11)):
    M = D["HULL_"+h].matrix_world; P = lambda x, y, z: (M @ V((x, y, z)))
    man = body(0, 0); p = P(-1.3, -1.3, 0); man.location = (p.x, p.y, 0); a = P(-9, -9.5 if h != "Mid" else 9.5, 0); look((a.x, a.y, 3.4), P(L*.38, 0, 1.6), 50); shoot(f"{out}/{h}_{tag}.png")
    a = P(-4.5, .8, 1.7); look(a, P(L*.5, 0, 1.7), 60); shoot(f"{out}/{h}_mouth_{tag}.png"); clear()
