# blender -b --factory-startup -P render_mast4.py -- <out folder> close|day|ring <looks> [distances]      day = pixels changed at 300 m, ring = far file against near file; both from 16 directions, 22.5 degrees apart
import sys, os; H6 = os.path.dirname(os.path.abspath(__file__)); A6 = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [H6, H6+"/../v03"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A6[0], "none"]
from render_mast3 import *; import mast4, numpy as np
def RAW(p):
    i = bpy.data.images.load(p); w, h = i.size; a = np.empty(w*h*4, np.float32); i.pixels.foreach_get(a); bpy.data.images.remove(i); return a.reshape(h, w, 4)[::-1, :, :3].mean(2)*255
def st(k, y, d=False):
    clear(); R8.scene("A")
    if k:
        z = float(base(np.array(AT.x), np.array(AT.y))[0])
        for o in mast4.make4(k, MT, sc.collection.objects.link, d)[0]: OBJ.append(o); o.location = (AT.x, AT.y, z); o.rotation_euler = (0, 0, math.radians(y))
    for o in OBJ: o.location.z += UP
    bpy.context.view_layer.update()
KS = A6[2].split(","); YS = [22.5*i for i in range(16)]; g = lambda p: RAW(p)
if A6[1] == "close":
    for k in KS:
        for y in (0, 22.5, 45, 90, 247.5): st(k, y); q = body(-3.6, 9.2, .4); q.location.z = float(base(np.array(-3.6), np.array(9.2))[0])+UP; air("clear"); fogsync(); aim((-9.5, -9, T0+3.2), (1.2, 11.5, T0+7.5), 70); shoot(f"{OUT}/{k}_{y:g}_close.png")
if A6[1] == "day":
    def cam(): day(); aim((-30, -300, 1.7), (0, 0, UP+14), 70)
    st("", 0); cam(); shoot(f"{OUT}/none.png"); n = g(f"{OUT}/none.png")[:560]
    for k in KS:
        W = []
        for y in YS: st(k, y); cam(); shoot(f"{OUT}/d_{k}_{y:g}.png"); W.append(int((np.abs(n-g(f"{OUT}/d_{k}_{y:g}.png")[:560]) >= 3).sum()))
        print("DAY", k, "300 m, pixels:", W, "least", min(W), "most", max(W))
if A6[1] == "ring":
    for k in KS:
        W = {}
        for y in YS:
            for f in (0, 1):
                st(k, y, bool(f)); day()
                for d in map(int, A6[3:]): cy = AT.y-d; aim((AT.x, cy, float(low(np.array(AT.x), np.array(cy))[0])+UP+1.7), (AT.x, AT.y, UP+20), 70); shoot(f"{OUT}/r{d}_{k}_{y:g}_{f}.png")
            for d in A6[3:]: W.setdefault(d, []).append(change(f"{OUT}/r{d}_{k}_{y:g}_0.png", f"{OUT}/r{d}_{k}_{y:g}_1.png")[2])
        for d in W: print("RING", k, d, "m:", " ".join("%.1f" % q for q in W[d]), "worst %.1f" % max(W[d]), "over 3:", sum(q > 3 for q in W[d]))
