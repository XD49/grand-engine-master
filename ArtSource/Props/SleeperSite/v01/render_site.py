# blender -b --factory-startup -P render_site.py -- <out> <still ...>      ART-SLEEPER-SITE-1 stills: close side back 15 100 100n lit old. Blender, not the game
import sys, os, math; HZ = os.path.dirname(os.path.abspath(__file__)); AZ = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HZ, HZ+"/../../SmallWreck/v03"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AZ[0], "none"]
from render3 import *; import sleeper_site as SS, random
PK = HZ+"/../../Pickups/"; [setattr(o, "hide_render", False) for o in HIDE]
def own(col, rough, alpha=1., glow_=0., bump=0.):
    """a plain material that gets the game's fog like the snow does"""
    m = MATS["snow"].copy(); q = m.node_tree; pb = q.nodes["Principled BSDF"]; [q.links.remove(l) for l in list(q.links) if l.to_node == pb]; pb.inputs["Base Color"].default_value = (*col, 1); pb.inputs["Roughness"].default_value = rough; pb.inputs["Metallic"].default_value = 0; pb.inputs["Emission Color"].default_value = (1, .34, .07, 1); pb.inputs["Emission Strength"].default_value = glow_
    if bump:
        t = q.nodes.new("ShaderNodeTexNoise"); t.inputs["Scale"].default_value = 3.2; t.inputs["Detail"].default_value = 5; b = q.nodes.new("ShaderNodeBump"); b.inputs["Strength"].default_value = bump; q.links.new(t.outputs[0], b.inputs["Height"]); q.links.new(b.outputs[0], pb.inputs["Normal"]); r = q.nodes.new("ShaderNodeValToRGB"); r.color_ramp.elements[0].position = .35; r.color_ramp.elements[1].position = .68; r.color_ramp.elements[0].color = (*[c*.62 for c in col], 1); r.color_ramp.elements[1].color = (*[min(1, c*1.25) for c in col], 1); q.links.new(t.outputs[0], r.inputs[0]); q.links.new(r.outputs[0], pb.inputs["Base Color"])
    if alpha < 1:
        o = next(n for n in q.nodes if n.type == "OUTPUT_MATERIAL"); src = o.inputs[0].links[0].from_socket; x = q.nodes.new("ShaderNodeMixShader"); tr = q.nodes.new("ShaderNodeBsdfTransparent"); q.links.new(tr.outputs[0], x.inputs[1]); q.links.new(src, x.inputs[2]); q.links.new(x.outputs[0], o.inputs[0])
        f = q.nodes.new("ShaderNodeMath"); f.operation = "MULTIPLY_ADD"; f.use_clamp = True; f.inputs[1].default_value = .55; f.inputs[2].default_value = alpha-.27
        if bump: q.links.new(t.outputs[0], f.inputs[0])
        q.links.new(f.outputs[0], x.inputs[0]); m.surface_render_method = "BLENDED"; m.use_transparency_overlap = False
    LK.append(m); return m
ICE, ICE2, CORE_D, CORE_L, STONE, GREY, GICE = own((.46, .55, .62), .22, .62, bump=.35), own((.46, .55, .62), .15, .30, bump=.35), own((.10, .055, .03), .6, glow_=.10), own((.5, .2, .06), .5, glow_=5.), own((.10, .10, .105), .9, bump=.5), own((.045, .045, .048), .6), own((.48, .66, .80), .1, .55)
def bring(f, tex, M, keep=lambda n: True):
    bpy.ops.import_scene.fbx(filepath=PK+f); m = flat_(PK+tex)
    for o in list(bpy.context.selected_objects):
        if o.type != "MESH" or not keep(o.name): bpy.data.objects.remove(o); continue
        o.data.materials.clear(); o.data.materials.append(m); mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = M @ mw; OBJ.append(o)
def fire_place(lit):
    n0 = len(OBJ); x, y = SS.FIRE; RW.camp(x, y, -.03); r = random.Random(3)
    if lit: RW.flames(x, y, .02, .95)
    else:
        for o in OBJ[n0:]:
            if o.type == "MESH" and "Ember" in o.name: o.hide_render = True
    for i in range(8):                                               # the playground's ring of eight stones, .8 m out, now stones and half sunk
        a = i*math.pi/4+r.uniform(-.12, .12); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=1); o = bpy.context.object; o.name = "stone"; o.data.materials.append(STONE)
        for v in o.data.vertices: v.co *= r.uniform(.75, 1.15)
        o.matrix_world = Matrix.Translation((x+.86*math.cos(a), y+.86*math.sin(a), .03)) @ Matrix.Rotation(r.uniform(0, 6), 4, "Z") @ Matrix.Diagonal((r.uniform(.13, .19), r.uniform(.10, .15), r.uniform(.09, .14), 1)); OBJ.append(o)
def site(state="cold", trees=True, sleeper=True):
    clear(); RW.ground_(); OBJ[-1].scale = (1.7, 1.7, 1)
    if not sleeper: return
    if state == "old":
        for c, s, m in (((0, 0, 1.1), (3.2, 2.4, 2.2), GREY), ((0, .2, 2.45), (1.4, 1.2, .5), GREY), ((-1.75, 0, .88), (.3, 1.6, 1.2), GREY), ((1.75, 0, .88), (.3, 1.6, 1.2), GREY), ((0, -1.26, 1.21), (1.3, .12, 1.1), GREY), ((0, 0, 1.375), (4.3, 3.5, 2.75), GICE), ((0, -1.25, 1.21), (.55, .55, .55), CORE_D)):
            bpy.ops.mesh.primitive_cube_add(size=1); o = bpy.context.object; o.data.materials.append(m); o.matrix_world = Matrix.Translation(c) @ Matrix.Diagonal((*s, 1)); OBJ.append(o)
    else:
        T = SS.make_s(MT, ICE2 if state == "lit" else ICE, CORE_L if state == "lit" else CORE_D, sc.collection.objects.link); OBJ.extend(T.values())
    fire_place(state == "lit"); bring("LogPile/d0_256_A/LogPileA_d0_256.fbx", "LogPile/d0_256_A/LogPileA_d0_atlas_256.png", Matrix.Translation((*SS.PILE, -.06)) @ Matrix.Rotation(1.2, 4, "Z") @ Matrix.Scale(.62, 4))
    for x, y, h, t in ((-13, 9, 1.75, 0), (17, 21, 1.95, 2), (24, 4, 1.5, 4), (-34, 30, 1.8, 1), (8, 44, 1.9, 3)) if trees else (): bring("DeadTree/d0_256/DeadTreeA_d0_256.fbx", "DeadTree/d0_256/DeadTreeA_d0_atlas_256.png", Matrix.Translation((x, y, -.15)) @ Matrix.Rotation(t, 4, "Z") @ Matrix.Scale(h, 4))
    bpy.context.view_layer.update()
def air2(k): air(k); fogsync(); sync()
R(1920, 1080); print("FOOT", [q.default_value for q in FOOT])
CAM = dict(close=((-2.7, -7.4, 1.75), (.1, -.6, 1.1), 62), side=((-7.2, -1.6, 1.9), (0, -.3, 1.0), 58), back=((5.5, 6.6, 2.2), (0, 0, .9), 58), lit=((-2.7, -7.4, 1.75), (.1, -.6, 1.1), 62), old=((-2.7, -7.4, 1.75), (.1, -.6, 1.1), 62))
for k in AZ[1:]:
    d = "".join(q for q in k if q.isdigit())
    if d:
        d = int(d); site("old" if "o" in k else "lit" if "l" in k else "cold", sleeper="n" not in k, trees="x" not in k)
        if "n" not in k and d < 60: body(1.6, -4.6, .3)
        air2("game"); t = math.radians(-20); aim((math.sin(t)*d, -math.cos(t)*d, 1.75), (0, 0, 1.6 if d < 60 else 2.6), 70)
    else: site(k if k in ("lit", "old") else "cold", trees=False); body(*((2.3, -4.1) if k != "back" else (3.3, 2.8)), .4); air2("clear"); aim(*CAM[k])
    if "l" in k and k != "close" and k != "old" : fl.color = (1, .5, .2); RW.lampon((*SS.FIRE, .7), 90)
    else: RW.lampon((0, 0, 0), 0)
    shoot(f"{OUT}/{k}.png")
if "100x" in AZ and "100n" in AZ: q = px(f"{OUT}/100n.png")-px(f"{OUT}/100x.png"); m = np.abs(q) >= 3; y, x = np.nonzero(m); print("COUNT the sleeper alone at 100 m: tall", np.ptp(y)+1, "wide", np.ptp(x)+1, "pixels", int(m.sum()), "darker", round(float(q[m].mean()), 1))
