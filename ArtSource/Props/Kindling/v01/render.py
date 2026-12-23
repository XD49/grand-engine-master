# blender -b --factory-startup -P render.py -- <out folder>      old kindling, new heap, stick, log side by side; hand; several
import sys, os, math, random; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H, H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *; import kindling as K
O = sys.argv[sys.argv.index("--")+1]; os.makedirs(O, exist_ok=True); KM = K.material(); fog(KM, KM.node_tree.nodes["Principled BSDF"]); C = lambda *c: tuple(lin(v*255) for v in c)
OLD, WOOD = flat("old kindling", C(.66, .55, .4)), flat("wood", C(.46, .34, .22))
def rods(L, R, m, bundle, at, yaw, z=None, name="rods"):                    # exactly the game's bundle (LoopWood.BundleMesh), or one plain round piece
    vs, F = [], []; rnd = random.Random(7)
    def rod(c, r, a, b, n=6):
        k = len(vs)
        for z_ in (a, b): vs.extend((z_*L, (c[0]+math.cos(i*math.tau/n)*r)*R, (c[1]+math.sin(i*math.tau/n)*r)*R) for i in range(n))
        F.extend((k+i, k+(i+1) % n, k+n+(i+1) % n, k+n+i) for i in range(n)); F.append(tuple(range(k+n-1, k-1, -1))); F.append(tuple(range(k+n, k+2*n)))
    if bundle:
        rod((0, 0), .45, -.5, .5)
        for i in range(8): a = (i+.3*rnd.random())*math.tau/8; rod((math.cos(a)*.8, math.sin(a)*.8), .4, -.5+.06*rnd.random()-.03, .5-.06*rnd.random()+.03)
    else: rod((0, 0), 1, -.5, .5, 10)
    me = bpy.data.meshes.new(name); me.from_pydata(vs, [], F); me.materials.append(m); me.update()
    import bmesh; b = bmesh.new(); b.from_mesh(me); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.to_mesh(me); b.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); OBJ.append(o); o.location = (*at, R*.9 if z is None else z); o.rotation_euler = (0, 0, yaw); return o
def new(n, at, yaw=0., z=-.01): o = K.build(n, KM); sc.collection.objects.link(o); OBJ.append(o); o.location = (*at, z); o.rotation_euler = (0, 0, yaw); return o
old = lambda at, yaw, z=None: rods(.5, .04, OLD, True, at, yaw, z); stick = lambda at, yaw: rods(1., .05, WOOD, False, at, yaw); log = lambda at, yaw: rods(2., LOGR, WOOD, False, at, yaw)
LOGR = .18                                                                # log 18 cm, stick 2.5 cm x2, kindling 4 cm; all x2, the game world's own size factor (TerrainSettings sizeCWood)
def row(): old((-1.35, 0), .35); new("Kindling_HeapA", (-.45, 0), .4); stick((.42, 0), .5); log((1.75, .55), .8)
def lit(): fire.location = (.05, -1.5, .5); fl.energy = 75
if __name__ == "__main__":
    row(); lit()
    for lt in ("day", "night"):
        light(lt, 75); look((0, -2.55, 1.6), (0, 0, .15)); shoot(f"{O}/row_3_{lt}.png", (360, 260, 1560, 860)); look((0, -9.87, 1.6), (0, 0, .5)); shoot(f"{O}/row_10_{lt}.png", (790, 500, 1190, 660))
        look((-.45, -1.1, 1.0), (-.45, 0, .06), 50); shoot(f"{O}/close_{lt}.png", (420, 200, 1500, 960))
    clear(); o = body(-.1, .1, math.radians(-25)); bpy.context.view_layer.update(); hv = [o.matrix_world @ v.co for v in o.data.vertices if v.co.x > .18 and v.co.z < .92 and v.co.z > .6 and abs(v.co.y) < .15]; low = min(v.z for v in hv); hv = [v for v in hv if v.z < low+.11]; hc = sum(hv, V())/len(hv); print("fist", hc); new("Kindling_Hand", (hc.x, hc.y), .15, hc.z); fire.location = (1.0, -1.1, .45)
    for lt in ("day", "night"): light(lt, 75); look((.5, -1.5, 1.3), (.18, 0, .82), 50); shoot(f"{O}/hand_{lt}.png", (420, 200, 1500, 960))
    r = random.Random(3); clear(); PT = [(.25*r.uniform(-1, 1), .25*r.uniform(-1, 1), r.uniform(0, 6)) for _ in range(8)]; lit()     # eight items, laid as the game lays them: within 0.25 m
    for i, (x, y, a) in enumerate(PT): old((x-.9, y), .2+a*.12, .04+.05*(i//3)); new("Kindling_Heap"+"AB"[i % 2], (x*1.3+.75, y*1.3), a, -.01+.03*(i//3))
    for lt in ("day", "night"): light(lt, 75); look((0, -2.55, 1.6), (0, 0, .15)); shoot(f"{O}/many_{lt}.png", (460, 260, 1460, 760))
    clear(); g = flat("wild twigs", C(.3, .3, .3)); lit()                # today's "Dead twigs" under trees (ItemShapes.TwigBundle, f = .8): four rods 1.8 cm x 0.5 m, 3 cm apart
    for k in range(4): rods(.5, .009, g, False, (-.42, (k-1.5)*.03), math.radians(k*23*.3), .02+k*.01)
    new("Kindling_HeapB", (.42, 0), .3)
    for lt in ("day", "night"): light(lt, 75); look((0, -2.55, 1.6), (0, 0, .15)); shoot(f"{O}/wild_{lt}.png", (610, 380, 1310, 730))
