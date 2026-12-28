# blender -b --factory-startup -P render3.py -- <out folder> slope|in|far [slopes or distances] [open]      ART-WRECK-S3 stills. Blender, not the game
import sys, os, math; H6 = os.path.dirname(os.path.abspath(__file__)); A6 = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [H6, H6+"/../v02", H6+"/../v01", H6+"/../../CrashPilot/v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A6[0]]
import render_pilot as RP; from render_pilot import *; import render_wreck as RW, tail3, wreck, numpy as np
CF = H6+"/../../CrashField"; TX = {"CF_Locker_Standing": "CF_Locker_Standing", "CF_AmmoCase_Closed": "CF_AmmoCase", "CF_KitBag": "CF_KitBag", "CF_Crewman_Slumped": "CF_Crewman_Slumped"}; MT = RW.MT
with bpy.data.libraries.load(CF+"/v02_stage1/CrashField_v02_stage1.blend") as (a, b): b.objects = list(TX)
for o in b.objects: o.data.materials.clear(); o.data.materials.append(fogged(*[f"{CF}/v04_dirt/tex/{TX[o.name]}_{k}.png" for k in ("A", "N", "MS")])); SRC[o.name] = o
def flat_(img, col=None):
    m = bpy.data.materials.new("flat"); m.use_nodes = True; b_ = m.node_tree.nodes["Principled BSDF"]; b_.inputs["Roughness"].default_value = .8
    if img: i = m.node_tree.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(img, check_existing=True); m.node_tree.links.new(i.outputs[0], b_.inputs["Base Color"])
    else: b_.inputs["Base Color"].default_value = (*col, 1)
    fog(m, b_); return m
bpy.ops.import_scene.fbx(filepath=H6+"/../../Pistol/d0_256_A/PistolA_d0_256.fbx"); PG = [o for o in bpy.context.selected_objects if o.type == "MESH"]; bpy.context.view_layer.update(); PM = flat_(H6+"/../../Pistol/d0_256_A/PistolA_d0_atlas_256.png")
for o in PG: o.data.materials.clear(); o.data.materials.append(PM); o["w"] = [q for r in o.matrix_world for q in r]; sc.collection.objects.unlink(o) if o.name in sc.collection.objects else 0
BARK = flat_(None, (.075, .058, .045)); CUT = flat_(None, (.20, .15, .10))
def add(o, M): o.parent = None; sc.collection.objects.link(o); o.matrix_world = M; OBJ.append(o)
def piece(p, turn, r=.045, seed=0):
    """one piece of wood, 1.1 m long, 9 cm thick, six sided: a stand-in, the game draws its own"""
    v = [(e*.55, r*(1+.15*math.sin(k*2.3+seed))*math.cos(k*math.pi/3), r*math.sin(k*math.pi/3)) for e in (-1, 1) for k in range(6)]; me = bpy.data.meshes.new("wood"); me.from_pydata(v, [], [(k, (k+1) % 6, 6+(k+1) % 6, 6+k) for k in range(6)]+[tuple(range(5, -1, -1)), tuple(range(6, 12))]); me.materials.append(BARK); me.materials.append(CUT); me.polygons[6].material_index = me.polygons[7].material_index = 1; add(bpy.data.objects.new("wood", me), Matrix.Translation(p) @ Matrix.Rotation(turn, 4, "Z"))
def hill(sl):
    """rough snow on a slope. The ground is NOT lowered under the hull"""
    RW.ground_(); g = tail3.rise(sl)
    for v in OBJ[-1].data.vertices: v.co.z += g(v.co.y)
def put(sl=3., far=False, shut=False, fire=True, things=True, turn=0, bed=True):
    clear(); hill(sl); G_ = OBJ[-1]; T, li, f = tail3.make3(MT, sc.collection.objects.link, sl, far=far)
    if not shut: bpy.data.objects.remove(T.pop())
    OBJ.extend(T); bpy.context.view_layer.update()
    if things and not far:
        RW.camp(*f["fire"]); fire and RW.flames(*f["fire"])
        for n, p, t in tail3.FINDS:
            M = Matrix.Translation(p) @ Matrix.Rotation(t, 4, "Z")
            if n == "Pistol": [add(o.copy(), M @ Matrix.Translation((0, 0, .0)) @ Matrix.Rotation(math.pi/2, 4, "Y") @ Matrix([o["w"][i*4:i*4+4] for i in range(4)])) for o in PG]
            else: add(SRC[n].copy(), M)
        for i, (p, t) in enumerate(tail3.WOOD_LOOSE if bed else tail3.WOOD_IN): piece(p, t, seed=i)
        for i, p in enumerate(tail3.WOOD_BED if bed else []): piece(p, math.pi/2, seed=i)
    if not far:
        for i, (x, y, t) in enumerate([] if bed else tail3.WOOD_OUT):
            z = max((o.matrix_world @ q).z for o in (G_, T[1]) for h, q, *_ in [o.ray_cast((x, y, 9), (0, 0, -1))] if h); piece((x, y, z+.03), t, seed=i)
    Q = Matrix.Rotation(math.radians(turn), 4, "Z")
    for o in OBJ: o.matrix_world = Q @ o.matrix_world
    bpy.context.view_layer.update(); return li, f
def air2(k): RW.air_(k); sync(); [setattr(q, "default_value", 48.) for q in FOOT]
def man(x, y, t, z): b = body(x, y, t); b.location.z = z; return b
HIDE = [o for o in sc.collection.all_objects if o.type == "MESH" and o not in OBJ and max(o.dimensions) > 60]; print("HIDE", [(o.name, tuple(o.dimensions)) for o in HIDE]); [setattr(o, "hide_render", True) for o in HIDE]          # the flat test ground would cover a steep hill
W, NUM = A6[1], [int(q) for q in A6[2:] if q.isdigit()]; R(1600, 900)
if W == "slope":
    for sl in NUM:
        g = tail3.rise(sl); put(sl, shut=True, fire=False, things=False); man(-5.6, 2.4, 1.6, g(2.4)); air2("clear"); z0 = g(2.4)
        for n, c, t, l in (("side", (-13.5, 1.5, z0+2.6), (0, 4.6, 1.6+z0*.5), 62), ("low", (9.5, 13.5, g(13.5)+2.0), (0, 4.4, z0*.4+1.2), 66), ("top", (5.5, -6.5, g(-6.5)+2.2), (0, 3.4, 1.4), 62), ("tail", (-9.5, 12.5, g(12.5)+1.8), (0, 5.5, z0*.4+1.0), 66)): aim(c, t, l); shoot(f"{OUT}/s{sl}_{n}.png")
        put(sl); man(-1.95, 2.4, 1.57, -.02); air2("clear"); fl.color = (1, .55, .25); RW.lampon((-.30, 4.05, .65), 45); aim((-7.6, .4, g(.4)+1.8), (-.6, 3.0, .7), 60); shoot(f"{OUT}/s{sl}_door.png")
if W in ("in", "wood"):
    [setattr(o, "hide_render", False) for o in HIDE]; li, f = put(3); air2("clear"); fl.color = (1, .55, .25); RW.lampon((*f["fire"], .65), 80)
    for n, c, t, l in () if W == "wood" else (("bed", (-.55, .55, 1.75), (.35, 4.6, .75), 78), ("door", (-2.5, 2.35, 1.72), (.6, 3.2, .45), 72), ("fire", (-.9, 4.9, 1.75), (.85, 1.4, .55), 78), ("hole", (-1.05, 2.5, 1.55), (1.0, 3.9, 1.9), 80), ("roof", (6.0, -1.2, 4.6), (.9, 3.6, 2.2), 50), ("broken", (-4.6, -3.6, tail3.rise(3)(-3.6)+1.8), (-.2, .1, .5), 66), ("locker", (-1.0, 2.9, 1.6), (.65, 4.7, .75), 58), ("wood", (.6, 3.4, 1.7), (-1.0, .9, .2), 62)): aim(c, t, l); shoot(f"{OUT}/i_{n}.png")
    put(3); air2("clear"); RW.lampon((-.30, 4.05, .65), 80); aim((-1.0, 4.3, 1.45), (.75, 1.7, .25), 52); shoot(f"{OUT}/i_under.png"); put(3, fire=False); air2("clear"); RW.lampon((-.30, 3.6, 1.6), 60); aim((-1.0, 4.95, 1.7), (-.2, 2.7, .2), 72); shoot(f"{OUT}/i_loose.png")
if W == "far":
    R(1920, 1080); op = "open" in A6
    for y in [22.5*i for i in range(16)]:
        for k in (0, 1):
            put(3, far=bool(k), shut=not op, turn=y, fire=False, things=False); air2("game")
            for d in NUM: e = tail3.rise(3)(-d*math.cos(math.radians(y))); aim((0, -d, 1.9+e), (0, 0, 3), 70); shoot(f"{OUT}/f{d}_{op:d}_{y:g}_{k}.png")          # he stands on the slope, 1.9 m over it
    for d in NUM: print("FAR", "door open" if op else "door shut", d, "m:", " ".join("%.1f" % change(f"{OUT}/f{d}_{op:d}_{y:g}_0.png", f"{OUT}/f{d}_{op:d}_{y:g}_1.png")[2] for y in [22.5*i for i in range(16)]))
