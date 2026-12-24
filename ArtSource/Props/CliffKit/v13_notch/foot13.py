# ART-CLIFF-1f: the hand way seen from the foot of the cliff, 40, 60 and 80 m along the wall, eyes 1.7 m up, in the crash world's own day fog.
# blender -b --factory-startup -P foot13.py -- <out folder> <today | double> [kit blend]      "today" wants the kit of commit 04e8c1d3f
import sys, os; H13 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H13+"/../v10_far"]; A13 = sys.argv[sys.argv.index("--")+1:]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A13[0]]+A13[2:]
from render10 import *; aim = look; OUT = A13[0]; T = A13[1]
MID = ["Steep_A", "Steep_C", "Steep_B", "Steep_C", "Steep_A", "Steep_Ledge_4", "Steep_B", "Steep_A", "Steep_C", "Steep_B"]; TOP = ["Steep_Top_"+q for q in "BDAECBADCE"]
long = lambda L, r: L[:1]+(TOP if r == 2 else MID[r:]+MID[:r])+L[1:-1]+(TOP[::-1] if r == 2 else MID[::-1])+L[-1:]     # the hillside of render8 with 80 m more wall on both sides
R8.G = [long(L, r) for r, L in enumerate(R8.G)]; R8.HALF = 112.
def hill():
    xs = np.unique(np.round(np.concatenate([np.arange(-400, -140, 5.), np.arange(-140, 140.1, .5), np.arange(145, 401, 5.)]), 3)); ys = np.unique(np.round(np.concatenate([np.arange(-200, -40, 8.), np.arange(-40, 4, 1.), np.arange(4, 10, .2), np.arange(10, 24, 1.), np.arange(24, 130, 6.)]), 3)); X, Y = np.meshgrid(xs, ys, indexing="ij"); Z = R8.ground(X, Y)[0]; n, m = X.shape
    me = bpy.data.meshes.new("hill"); me.from_pydata([tuple(p) for p in np.stack([X, Y, Z], 2).reshape(-1, 3).tolist()], [], [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("hill", me); sc.collection.objects.link(o); OBJ.append(o)
R8.hill = hill
if __name__ == "__main__":
    R(1920, 1080)
    for k in "AB":
        if T == "today": R8.DIP, R8.DEEP = ((-8.5, 2.2, 5.0) if k == "A" else (-7.2, 2.5, 4.5)), 2.05
        clear(); R8.scene(k)
        for d, out in ((40, 7), (60, 7), (80, 7), (40, 25), (60, 25), (80, 25)):   # out = metres from the wall's foot
            x, y = -8+d, -float(out); z = float(R8.ground(np.array(x), np.array(y))[0])+1.7
            for kind in ("game", "clear"): air(kind); aim((x, y, z), (-8, 3, 12), 70); shoot(f"{OUT}/{T}_{k}_{kind}{d}_{out}.png")
