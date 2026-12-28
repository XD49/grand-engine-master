# blender -b --factory-startup -P render_mast5.py -- <out folder> close|day|ring <S|X> <rise> [distances]      the mast on a hill that starts 4.5 m in front of it, passes <rise> 15 m behind it and flattens out at 17 m. day = pixels changed at 300 m from 16 sides, ring = far file against near file
import sys, os; HER5 = os.path.dirname(os.path.abspath(__file__)); ARG5 = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HER5, HER5+"/../v03"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[ARG5[0], "none"]
from render_mast3 import *; import mast5
def RAW(p):
    i = bpy.data.images.load(p); w, h = i.size; a = np.empty(w*h*4, np.float32); i.pixels.foreach_get(a); bpy.data.images.remove(i); return a.reshape(h, w, 4)[::-1, :, :3].mean(2)*255
LK5, RI5 = ARG5[2], int(ARG5[3]); lift8 = lambda y: RI5/15*(np.clip(y-AT.y, -4.5, 17)+4.5); zb = lambda x, y: float(base(np.array(float(x)), np.array(float(y)))[0])
def st(k, turn=0, d=False, flat=False):
    """turn = the mast turns AND the hill stays: only for counting the far file; the real one always has its back to the hill"""
    clear(); R8.scene("A"); h = next(o for o in OBJ if o.name.startswith("hill"))
    if not flat:
        for v in h.data.vertices: v.co.z += float(lift8(v.co.y)) if v.co.y > 3 else 0
    if k:
        T5 = mast5.make5(LK5, RI5, MT, sc.collection.objects.link, d)[0]
        if d: N5 = mast5.make5(LK5, RI5, MT, sc.collection.objects.link)[0]; bpy.data.objects.remove(N5[0]); T5.append(N5[1])          # the far mast keeps the near one's snow piece
        for o in T5: OBJ.append(o); o.location = (AT.x, AT.y, zb(AT.x, AT.y)+(0 if flat else float(lift8(AT.y)))); o.rotation_euler = (0, 0, math.radians(turn))
    for o in OBJ: o.location.z += UP
    bpy.context.view_layer.update()
G = lambda x, y: zb(x, y)+float(lift8(y))+UP
if ARG5[1] == "close":
    st(1); q = body(-3.6, 9.2, .4); q.location.z = G(-3.6, 9.2); q = body(3.0, 24.5, 2.); q.location.z = G(3., 24.5); air("clear"); fogsync(); t = G(0, 11.5)
    for n, c, l, f in (("front", (-3, -16, t+1.5), (1.5, 13, t+7), 75), ("side", (-24, 13, t+5), (0, 17.5, t+7.2), 60), ("side2", (27, 14, t+6), (0, 17.5, t+7.2), 60), ("back", (7, 33, t+9.5), (0, 12, t+7), 70), ("foot", (-6.5, 6.6, t+1.0), (0, 11.4, t+.4), 60), ("tie", (4.5, 21.5, t+7), (.2, 26, t+5.4), 60)): aim(c, l, f); shoot(f"{OUT}/{LK5}{RI5}_{n}.png")
if ARG5[1] == "day":
    def cam8(): day(); aim((-30, -300, 1.7), (0, 0, UP+14), 70)
    for fl in (0, 1):
        st("", flat=bool(fl)); cam8(); shoot(f"{OUT}/none{fl}.png"); n = RAW(f"{OUT}/none{fl}.png")[:560]; st(1, flat=bool(fl)); cam8(); shoot(f"{OUT}/d{fl}_{LK5}{RI5}.png"); m = np.abs(n-RAW(f"{OUT}/d{fl}_{LK5}{RI5}.png")[:560]) >= 3; y, x = np.nonzero(m); print("DAY", LK5, "rise", RI5, "level ground" if fl else "hill", "300 m: pixels", int(m.sum()), "tall", int(np.ptp(y))+1)
if ARG5[1] == "ring":
    W = {}
    for t in [22.5*i for i in range(16)]:
        for f in (0, 1):
            st(1, t, bool(f), True); day()
            for d in map(int, ARG5[4:]): cy = AT.y-d; aim((AT.x, cy, float(low(np.array(AT.x), np.array(cy))[0])+UP+1.7), (AT.x, AT.y, UP+20), 70); shoot(f"{OUT}/r{d}_{LK5}{RI5}_{t:g}_{f}.png")
        for d in ARG5[4:]: W.setdefault(d, []).append(change(f"{OUT}/r{d}_{LK5}{RI5}_{t:g}_0.png", f"{OUT}/r{d}_{LK5}{RI5}_{t:g}_1.png")[2])
    for d in W: print("RING", LK5, RI5, d, "m:", " ".join("%.1f" % q for q in W[d]), "worst %.1f" % max(W[d]), "over 3:", sum(q > 3 for q in W[d]))
