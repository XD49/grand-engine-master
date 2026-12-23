# blender -b --factory-startup -P cover_sunk.py -- <out folder>      the rocks sunk 0.2 and 0.4 m into the snow (LD-ROCK-1): height that shows, hidden ground for a whole man 1.8 m and for the game's own test (two points, 1.6 and 0.9 m up); a front view with a 3 m line
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H]; import bmesh; from render_rocks import *; from mathutils.bvhtree import BVHTree; OUT = sys.argv[sys.argv.index("--")+1]
for n in NAMES:
    b = bmesh.new(); b.from_mesh(D[n].data); T = BVHTree.FromBMesh(b); top = max(v.co.z for v in b.verts); b.free(); r = []
    for sink in (.2, .4):
        for el in (19, 27, 36):
            for who in ("man", "game", "crouch"):
                cell = []
                for az in (0, 180):
                    a, e = math.radians(az), math.radians(el); eye = V((math.sin(a)*math.cos(e), -math.cos(a)*math.cos(e), math.sin(e))); back = V((-math.sin(a), math.cos(a), 0)); side = V((back.y, -back.x, 0)); pts = [(0, 1.6), (0, .9)] if who == "game" else [(s, z) for s in (-.3, .3) for z in (.15, .66)]+[(-.12, 1.1), (.12, 1.1)] if who == "crouch" else [(s, z) for s in (-.3, .3) for z in (.15, 1.08)]+[(-.12, 1.8), (.12, 1.8)]; k = 0
                    for i in range(-45, 46):
                        for j in range(80):
                            p = side*i*.1+back*j*.1+V((0, 0, sink))
                            if T.find_nearest(p+V((0, 0, .5)))[3] < .3 or T.ray_cast(p+V((0, 0, 9)), V((0, 0, -1)), 8.9)[0]: continue
                            k += all(T.ray_cast(p+side*s+V((0, 0, z)), eye)[0] for s, z in pts)
                    cell.append(round(k*.01, 1))
                r.append(f"{who}{el} {cell[0]}/{cell[1]}")
        print("SUNK", n[10:], sink, "shows %.2f" % (top-sink), *r); r = []
sc.render.resolution_x, sc.render.resolution_y = 1920, 420; cam.data.type = "ORTHO"; cam.data.ortho_scale = 6.9*1920/420; cam.data.sensor_fit = "HORIZONTAL"; x = -15.4
for n in NAMES[:5]: xs = [v.co.x for v in D[n].data.vertices if v.co.z > .4]; put(n, x-min(xs)).location.z = -.4; print("AT", n, round((x+(max(xs)-min(xs))/2+15.77)/31.54, 3)); x += max(xs)-min(xs)+.5
light("day"); [setattr(k.inputs[1], "default_value", 0) for k, _ in FOG]; look((0, -40, 2.4), (0, 0, 2.4)); shoot(OUT+"/sunk.png"); print("LINE3", round(.5-(3-2.4)/6.9, 3))
