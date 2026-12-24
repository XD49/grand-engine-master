# blender -b --factory-startup -P render2.py -- <out folder> doors|slope|in|far [slope]      ART-WRECK-S2 stills. Blender, not the game
import sys, os, math; H4 = os.path.dirname(os.path.abspath(__file__)); A4 = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [H4, H4+"/../v01", H4+"/../../CrashPilot/v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A4[0]]
import render_pilot as RP; from render_pilot import *; import render_wreck as RW, tail2, wreck, numpy as np
CF = H4+"/../../CrashField"; TX = {"CF_Locker_Standing": "CF_Locker_Down", "CF_AmmoCase_Closed": "CF_AmmoCase", "CF_KitBag": "CF_KitBag"}; MT = RW.MT
with bpy.data.libraries.load(CF+"/v02_stage1/CrashField_v02_stage1.blend") as (a, b): b.objects = list(TX)
for o in b.objects: o.data.materials.clear(); o.data.materials.append(fogged(*[f"{CF}/v04_dirt/tex/{TX[o.name]}_{k}.png" for k in ("A", "N", "MS")])); SRC[o.name] = o
def hill(sl):
    """the same rough snow as before, on a slope; 0 at the door"""
    RW.ground_(); g = tail2.rise(sl)
    for v in OBJ[-1].data.vertices: v.co.z += g(v.co.y)
    import bmesh; q = bmesh.new(); q.from_mesh(OBJ[-1].data); bmesh.ops.subdivide_edges(q, edges=[e for e in q.edges if all(abs(v.co.x) < 7 and -4 < v.co.y < 11 for v in e.verts)], cuts=5, use_grid_fill=True)
    for v in q.verts:                                               # the ground under the hull must be lowered, or the hill comes up through the floor
        if abs(v.co.x) < 1.95 and -.05 < v.co.y < 6: v.co.z = min(v.co.z, -.35)
    q.to_mesh(OBJ[-1].data); q.free()
def put(sl=0., door=tail2.DOOR_W, far=False, shut=False, fire=True, things=True, turn=0):
    clear(); hill(sl); T, li, f = tail2.make2(MT, sc.collection.objects.link, sl, door, far)
    if not shut: bpy.data.objects.remove(T.pop())
    OBJ.extend(T)
    if things and not far:
        RW.camp(*f["fire"]); fire and RW.flames(*f["fire"])
        for n, p, t in tail2.FINDS: o = SRC[n].copy(); o.parent = None; o.matrix_world = Matrix.Translation(p) @ Matrix.Rotation(t, 4, "Z"); sc.collection.objects.link(o); OBJ.append(o)
    Q = Matrix.Rotation(math.radians(turn), 4, "Z")
    for o in OBJ: o.matrix_world = Q @ o.matrix_world
    bpy.context.view_layer.update(); return li, f
def air2(k): RW.air_(k); sync(); [setattr(q, "default_value", 48.) for q in FOOT]
def man(x, y, t, z): b = body(x, y, t); b.location.z = z; return b
W = A4[1]; R(1600, 900)
if W == "doors":
    for d in (1.0, 1.3, 1.5, 1.8): li, f = put(0, d); man(-3.6, 1.7, 1.9, 0); air2("clear"); RW.lampon((*f["fire"], .65), 45); aim((-7.2, .2, 1.8), (-.6, 3.2, 1.5), 60); shoot(f"{OUT}/door_{d}.png")
if W == "slope":
    for sl in (0, 3, 11):
        g = tail2.rise(sl); put(sl, shut=True, fire=False); man(-5.0, .8, .5, g(.8)); air2("clear"); aim((-11.5, 1.5, 2.2), (0, 4.4, 2.2), 62); shoot(f"{OUT}/slope{sl}_side.png"); aim((8.5, 11.5, g(11.5)+2.0), (0, 4.4, 1.6), 62); shoot(f"{OUT}/slope{sl}_low.png"); aim((5.5, -6.5, g(-6.5)+2.2), (0, 3.4, 1.6), 62); shoot(f"{OUT}/slope{sl}_top.png")
if W == "in":
    li, f = put(3); air2("clear"); RW.lampon((*f["fire"], .65), 80); aim((-.55, .55, 1.75), (.45, 4.6, .75), 78); shoot(f"{OUT}/in_a.png"); aim((-.9, 4.9, 1.75), (.85, 1.0, .55), 78); shoot(f"{OUT}/in_b.png")
if W == "far":
    R(1920, 1080); D = [int(q) for q in A4[2:]]
    for y in [22.5*i for i in range(16)]:
        for k in (0, 1):
            put(0, far=bool(k), shut=True, turn=y, fire=False); air2("game")
            for d in D: aim((0, -d, 1.9), (0, 0, 3), 70); shoot(f"{OUT}/f{d}_{y:g}_{k}.png")
    for d in D: print("FAR", d, "m:", " ".join("%.1f" % change(f"{OUT}/f{d}_{y:g}_0.png", f"{OUT}/f{d}_{y:g}_1.png")[2] for y in [22.5*i for i in range(16)]))
