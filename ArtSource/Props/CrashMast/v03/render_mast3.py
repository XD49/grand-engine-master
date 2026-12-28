# blender -b --factory-startup -P render_mast3.py -- <out folder> [close] [day] [far]      ART-MAST-3: today's pick (TC) against X and W, turned 0, 45, 90, 135 degrees, in the game's day fog
import sys, os; H3 = os.path.dirname(os.path.abspath(__file__)); A3 = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [H3, H3+"/../v02"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A3[0]]
from render_mast2 import *; import mast3
def stand3(k, yaw=0, dist=False):
    clear(); R8.scene("A")
    if k:
        z = float(base(np.array(AT.x), np.array(AT.y))[0])
        for o in mast3.make3(k, MT, sc.collection.objects.link, dist)[0]: OBJ.append(o); o.location = (AT.x, AT.y, z); o.rotation_euler = (0, 0, math.radians(yaw))
    for o in OBJ: o.location.z += UP
    bpy.context.view_layer.update()
R(1920, 1080); T0 = 24+UP; only = set(A3[1:]); KS = ("TC", "X", "W"); YS = (0, 45, 90, 135)
if not only or "close" in only:
    for k in KS:
        for y in (0, 45, 90, 135): stand3(k, y); q = body(-3.6, 9.2, .4); q.location.z = float(base(np.array(-3.6), np.array(9.2))[0])+UP; air("clear"); fogsync(); aim((-9.5, -9, T0+3.2), (1.2, 11.5, T0+7.5), 70); shoot(f"{OUT}/{k}_{y}_close.png")
if not only or "day" in only:
    stand3("")
    for d in (300, 400): day(); aim((-30, -d, 1.7), (0, 0, UP+14), 70); shoot(f"{OUT}/d{d}_none.png")
    for k in KS:
        for y in YS:
            stand3(k, y)
            for d in (300, 400): day(); aim((-30, -d, 1.7), (0, 0, UP+14), 70); shoot(f"{OUT}/d{d}_{k}_{y}.png")
if not only or "far" in only:
    for k in (A3[2:] or KS[1:2]):
        for y in YS:
            for f in (0, 1): stand3(k, y, bool(f)); day(); aim((-20, -210, float(low(np.array(-20.), np.array(-210.))[0])+UP+1.7), (0, 0, UP+20), 70); shoot(f"{OUT}/f210_{k}_{y}_{f}.png")
            print("FAR", k, y, "210 m: worst patch %.1f" % change(f"{OUT}/f210_{k}_{y}_0.png", f"{OUT}/f210_{k}_{y}_1.png")[2])
