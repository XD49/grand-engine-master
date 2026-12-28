# ART-CLOTH-1, after the Checker: the dead at night, and a body after the search.  blender -b --factory-startup -P render_extra.py -- <out folder>      Blender, not the game
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from render_dead import *; import render_mast2 as RM
def teal(p, h=.35):
    """a stand-in for the approved low teal light of materials (UI-DROP-1: 112 206 214, 0.35 m)"""
    m = bpy.data.materials.new("teal"); m.use_nodes = True; q = m.node_tree; q.nodes.clear(); N = q.nodes.new; L = q.links.new; o, mx, tr, em, tc, sx, mr = N("ShaderNodeOutputMaterial"), N("ShaderNodeMixShader"), N("ShaderNodeBsdfTransparent"), N("ShaderNodeEmission"), N("ShaderNodeTexCoord"), N("ShaderNodeSeparateXYZ"), N("ShaderNodeMapRange"); em.inputs[0].default_value = (.162, .617, .672, 1); mr.inputs[1].default_value, mr.inputs[2].default_value, mr.inputs[3].default_value, mr.inputs[4].default_value = 0, 1, .38, 0
    L(tc.outputs["Generated"], sx.inputs[0]); L(sx.outputs[2], mr.inputs[0]); L(mr.outputs[0], mx.inputs[0]); L(tr.outputs[0], mx.inputs[1]); L(em.outputs[0], mx.inputs[2]); L(mx.outputs[0], o.inputs[0]); m.surface_render_method = "BLENDED"
    bpy.ops.mesh.primitive_cylinder_add(radius=.05, depth=h, end_fill_type="NOTHING", location=(p.x, p.y, p.z+h/2+.12)); g = bpy.context.object; g.data.materials.append(m); OBJ.append(g)
def shot(k, pose, d, name, night, lamp=0):
    x, y = AT0; D = V((*WAY, 0)).normalized(); mx, my = x+D.x*d, y+D.y*d; p = field(k, pose, man=(mx, my, math.atan2(D.x, -D.y)+math.pi)); m = V((mx, my, top(mx, my)))
    if k == "D": o = next(o for o in OBJ if o.name.startswith("Cloth_Drop")); c = o.matrix_world @ (sum((V(v.co) for v in o.data.vertices), V())/len(o.data.vertices)); c.z = top(c.x, c.y); teal(c)
    air("night" if night else "game"); sync()
    if night: sun.data.energy = .02; fl.energy = lamp; fl.color = (1, .62, .32); fire.location = m+V((-D.x*.3+.35, -D.y*.3, 1.15))
    aim_(m, p); shoot(f"{AD[0]}/{name}.png")
R(1920, 1080)
for pose in ("Slumped", "Side"): 
    for d in (10, 30): shot("D", pose, d, f"{pose}_D_{d}", 0)
for k in "-0ABC":
    for d in (10, 30): shot(k, "Slumped", d, f"night_{k}_{d}", 1); 
    [shot(k, "Slumped", d, f"lamp_{k}_{d}", 1, 28) for d in (4, 10)]
for pose in ("Slumped", "Side"):
    p = field("D", pose, junk=False); o = next(o for o in OBJ if o.name.startswith("Cloth_Drop")); c = o.matrix_world @ (sum((V(v.co) for v in o.data.vertices), V())/len(o.data.vertices)); c.z = top(c.x, c.y); teal(c); air("clear"); sync(); aim(p+V((-1.5, -2.7, 1.55)), p+V((0, -.1, .38)), 52); shoot(f"{AD[0]}/{pose}_D_close.png")
