# ART-CLOTH-1 (a) stills: the frozen dead with cloth, at 10 m and 30 m from the player in the game's day fog.  blender -b --factory-startup -P render_dead.py -- <out folder> [close] [far] [side]      Blender, not the game
import sys, os, math, json; HD = os.path.dirname(os.path.abspath(__file__)); AD = sys.argv[sys.argv.index("--")+1:]; os.makedirs(AD[0], exist_ok=True); sys.path[:0] = [HD, HD+"/../../CrashPilot/v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AD[0]]
import render_pilot as RP; from render_pilot import *; import dead_cloth as DC, random
CFD = HD+"/../../CrashField"; ST_ = json.load(open(CFD+"/v02_stage1/stats.json"))
with bpy.data.libraries.load(CFD+"/v02_stage1/CrashField_v02_stage1.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("CF_") and "hinge" not in n]
CREW = {}
for o in b.objects: t = ST_[o.name]["texset"]; o.data.materials.clear(); o.data.materials.append(fogged(*[f"{CFD}/v04_dirt/tex/{t}_{k}.png" for k in ("A", "N", "MS")])); o.data.polygons.foreach_set("material_index", [0]*len(o.data.polygons)); SRC[o.name] = o; o.matrix_world = Matrix(); o.parent = None
def flat(path, alpha=True, rough=.95):
    """the cloth's picture in the game's fog, cut out by its alpha"""
    m = MATS["snow"].copy(); q = m.node_tree; pb = q.nodes["Principled BSDF"]; [q.links.remove(l) for l in list(q.links) if l.to_node == pb]; pb.inputs["Emission Strength"].default_value = 0; pb.inputs["Roughness"].default_value = rough; pb.inputs["Metallic"].default_value = 0
    i = q.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(path, check_existing=True); q.links.new(i.outputs[0], pb.inputs["Base Color"])
    if alpha:
        out = next(n for n in q.nodes if n.type == "OUTPUT_MATERIAL"); s = out.inputs[0].links[0].from_socket; mx = q.nodes.new("ShaderNodeMixShader"); tr = q.nodes.new("ShaderNodeBsdfTransparent"); gt_ = q.nodes.new("ShaderNodeMath"); gt_.operation = "GREATER_THAN"; gt_.inputs[1].default_value = .5
        q.links.new(i.outputs[1], gt_.inputs[0]); q.links.new(gt_.outputs[0], mx.inputs[0]); q.links.new(tr.outputs[0], mx.inputs[1]); q.links.new(s, mx.inputs[2]); q.links.new(mx.outputs[0], out.inputs[0]); m.surface_render_method = "DITHERED"
    m.use_backface_culling = False; LK.append(m); return m
CLOTH = flat(HD+"/tex/Cloth_Ochre.png"); STEEL = fogged(*[f"{CFD}/v04_dirt/tex/CF_Locker_Standing_{k}.png" for k in ("A", "N", "MS")])
def plain(rgb):
    m = MATS["snow"].copy(); q = m.node_tree; pb = q.nodes["Principled BSDF"]; [q.links.remove(l) for l in list(q.links) if l.to_node == pb]; pb.inputs["Emission Strength"].default_value = 0; pb.inputs["Base Color"].default_value = (*rgb, 1); LK.append(m); return m
BOX = plain((.78, .52, .12)); KIT = {}
def cloth(kind, pose):
    if (kind, pose) not in KIT:
        if kind == "0": bpy.ops.mesh.primitive_cube_add(size=1); o = bpy.context.object; o.data.transform(Matrix.Translation((-.62 if pose == "Slumped" else .1, -.35 if pose == "Slumped" else -.62, .03)) @ Matrix.Rotation(.5, 4, "Z") @ Matrix.Diagonal((.8, .16, .05, 1))); o.data.materials.append(BOX); [c.objects.unlink(o) for c in o.users_collection]; KIT[kind, pose] = [o]
        elif kind == "-": KIT[kind, pose] = []
        else:
            O, hard = DC.make(kind, pose, SRC["CF_Crewman_"+pose]); [o.data.materials.append(CLOTH) for o in O]; [o.data.materials.append(STEEL) for o in hard]; KIT[kind, pose] = O+hard; print("TRIS", kind, pose, sum(len(p.vertices)-2 for o in O+hard for p in o.data.polygons))
    return KIT[kind, pose]
AT0 = (0., -170.)
def field(kind, pose, turn=.5, junk=True, man=None):
    ks = cloth(kind, pose); stand2(""); x, y = AT0; b = put("CF_Crewman_"+pose, x, y, turn, .03)
    for k in ks: o = k.copy(); sc.collection.objects.link(o); OBJ.append(o); o.matrix_world = b.matrix_world.copy()
    if junk:                                                         # what lies about at the crash: his cloth must not look like these
        for n, dx, dy, t in (("CF_KitBag", -3.6, 2.2, .6), ("CF_Locker_Down", 4.4, 3.4, 1.9), ("CF_AmmoCase_Open", 2.6, -1.6, -.4), ("CF_Locker_Standing", -7.5, 5.5, .4), ("CF_KitBag", 7.4, -.8, 2.2)): put(n, x+dx, y+dy, t, .04)
    if man: q = body(*man); q.location.z = top(man[0], man[1])
    bpy.context.view_layer.update(); return V((x, y, top(x, y)))
def aim_(m, p, pitch=7.):
    """the game's own camera (ValleySettings: 1.85 m back, 0.4 m right, 1.8 m up, 70 degrees), the crosshair near the dead man"""
    F = V((p.x-m.x, p.y-m.y, 0)).normalized(); r_ = V((F.y, -F.x, 0)); q = m+V((0, 0, 1.8))+r_*.4; t = math.radians(pitch); f = F*math.cos(t)-V((0, 0, math.sin(t))); c = q-f*1.85; aim(c, c+f*20, 70)
WAY = (.25, -1)
if __name__ == "__main__":
    R(1920, 1080); do = set(AD[1:]) or {"close", "far", "side"}
    for pose in ("Slumped", "Side"):
        for k in "-0ABC":
            if pose == "Side" and "side" not in do and "close" not in do: continue
            if "close" in do and k != "-":
                p = field(k, pose, junk=False); air("clear"); sync(); aim(p+V((-1.5, -2.7, 1.55)), p+V((0, -.1, .55 if k == "B" else .38)), 52); shoot(f"{AD[0]}/{pose}_{k}_close.png")
                if k in "ABC": aim(p+V((2.6, -1.4, 1.5)), p+V((0, -.1, .55 if k == "B" else .38)), 52); shoot(f"{AD[0]}/{pose}_{k}_close2.png")
            if "far" in do:
                for d in (10, 30):
                    x, y = AT0; D = V((*WAY, 0)).normalized(); mx, my = x+D.x*d, y+D.y*d; p = field(k, pose, man=(mx, my, math.atan2(D.x, -D.y)+math.pi)); air("game"); sync(); m = V((mx, my, top(mx, my)))
                    aim_(m, V((p.x, p.y, p.z))); shoot(f"{AD[0]}/{pose}_{k}_{d}.png")
