# ART-WRECK-S4: the wreck T of ../v03, the same walls and snow. Only what lies in it changes:
# 1. ten pieces of wood, one plan only: 2 loose by the old ashes, 4 under the bed, 4 in the open in front of the broken end, on the door's side
# 2. the light gun, worn, lies on a pale rag on the ammo case beside the dead crewman, so that it is seen from the door (approved, card sys-finds-1)
# Export: blender -b --factory-startup -P tail4.py -- <folder>
import sys, os, math; H9 = os.path.dirname(os.path.abspath(__file__)); H3_ = H9+"/../v03"; sys.path[:0] = [H3_, H3_+"/../v02", H3_+"/../v01"]; import tail3
from tail3 import V, Shape
CASE = (.62, 3.80, .05); LID = .250                                    # LID: the case's top over the floor
tail3.FINDS[:] = [(n, *((CASE, 1.35) if n == "CF_AmmoCase_Closed" else (p, t))) for n, p, t in tail3.FINDS if n != "Pistol"]
GUN = ((CASE[0]-.02, CASE[1], CASE[2]+LID+.022), 2.5)                  # it lies on its side: the middle and the turn
RAG = ((CASE[0]-.02, CASE[1], CASE[2]+LID), 1.35)
tail3.WOOD_BED[:] = tail3.WOOD_BED[:4]; tail3.WOOD_IN[:] = []
tail3.WOOD_OUT[:] = [(-2.55, -1.25, 1.15), (-2.95, -1.60, .55), (-3.55, -2.30, -.45), (-3.45, -1.45, 1.75)]
def lay(hit, x, y, t):
    """a piece 1.1 m long lies ON the snow: its two ends follow the ground. hit(x, y) is the snow's height. Gives the middle and the pitch"""
    a, b = [hit(x+e*.5*math.cos(t), y+e*.5*math.sin(t)) for e in (-1, 1)]; return (x, y, max((a+b)/2, hit(x, y))+.04), -math.atan2(b-a, 1.0)
def rag():
    """a dirty pale cloth over the lid, .46 x .30, two corners hanging down; 16 triangles"""
    s = Shape(); X, Y = (-.23, -.12, .02, .13, .23), (-.17, 0, .17); z = lambda i, j: .008+(.006 if (i+j) % 2 else 0)-(.10 if (i, j) in ((0, 0), (0, 1)) else .06 if (i, j) == (4, 2) else 0); P = [[V((x*(1.0 if j else .93), y, z(i, j))) for j, y in enumerate(Y)] for i, x in enumerate(X)]
    for i in range(4):
        for j in range(2): s.face([P[i][j], P[i+1][j], P[i+1][j+1], P[i][j+1]], [(P[a][b].x*2, P[a][b].y*2) for a, b in ((i, j), (i+1, j), (i+1, j+1), (i, j+1))], 3)
    return s
def rag_(link): import bpy; q = rag(); me = bpy.data.meshes.new("rag"); me.from_pydata([tuple(v) for v in q.v], [], [tuple(f) for f in q.F]); me.materials.append(bpy.data.materials.new("Rag_Pale")); o = bpy.data.objects.new("Small_Wreck_T4_Rag", me); o.location = RAG[0]; o.rotation_euler.z = RAG[1]; link(o); return o
if __name__ == "__main__":
    p = H3_+"/tail3.py"; s = open(p, encoding="utf8").read(); m = s[s.index("    import bpy; O ="):]
    def r(a, b):
        global m; assert m.count(a) == 1, a; m = m.replace(a, b)
    r('n = "Small_Wreck_T3"', 'n = "Small_Wreck_T4"'); r("PLACE_WoodOther_Out_", "PLACE_Wood_Out_"); r('make3(ms, Lk, sl)', 'make3(ms, Lk, sl, name=n)'); r("make3(ms, Lk, 3); E", "make3(ms, Lk, 3, name=n); E"); i = m.index('[pt(f"PLACE_Wood_Out_'); j = m.index("enumerate(WOOD_OUT)]", i)+len("enumerate(WOOD_OUT)]"); m = m[:i]+'[pt(f"PLACE_Wood_Out_{i+1}_{sl}deg", q_, a, k_) for i, (x, y, a) in enumerate(WOOD_OUT) for q_, k_ in [lay(lambda X_, Y_: max((t.ray_cast(V((X_, Y_, 6)), V((0, 0, -1)))[0] or V((0, 0, -9))).z, gz(Y_)), x, y, a)]]'+m[j:]
    r("far=True)", "far=True, name=n)")
    r('+[pt(f"PLACE_WoodOther_In_{i+1}", p, r_) for i, (p, r_) in enumerate(WOOD_IN)]', '+[pt("PLACE_LightGun", *GUN), rag_(Lk)]')
    import textwrap; g = dict(vars(tail3)); g.update(rag_=rag_, GUN=GUN, lay=lay, __name__="__main__"); exec(compile(textwrap.dedent(m), "tail4 export", "exec"), g)
