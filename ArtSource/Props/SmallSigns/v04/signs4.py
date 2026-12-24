# ART-CLOTH-2: the camp and the chute of ../v03 with the finer torn cloth of TornCloth/v02. The wing has no cloth, use v03's.
# After the Checker: the chute's snow edge now goes as deep and as far out as the camp's; the soldier sits 5 cm further from the cloth
# Export: blender -b --factory-startup -P signs4.py -- <folder>          Check: ... -P signs4.py -- check
import sys, os, math; H4 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H4+"/../../TornCloth/v02", H4+"/../v03"]; import spec, torn          # loaded first, so v03's script gets this cloth
import signs3, signs2; from signs3 import V, Matrix; b3 = signs2.build
def build4(k):
    s, w, p, f = b3(k)
    if k == "chute": w.v = [V((.5+(q[0]-.5)*1.35, -.6+(q[1]+.6)*1.35, q[2]-1.05)) if q[2] < -.1 else q for q in w.v]
    if k == "camp": p = [(n, (q[0], q[1]-.05, q[2]), t) if n == "CF_Crewman_Slumped" else (n, q, t) for n, q, t in p]
    w.v = [V((q[0], q[1], min(q[2], -.2126*math.hypot(q[0], q[1])-.05))) if q[2] < -1. else q for q in w.v]          # the edge is under the ground on 12 degrees, whichever way the hill falls; the camp's corners were not
    return s, w, p, f
signs2.build = build4; signs3.NAME3.update(chute="Sign_Chute4", camp="Sign_Camp4"); signs2.NAME2.update(signs3.NAME3)
if __name__ == "__main__":
    if sys.argv[-1] == "check":
        import bpy, math; from mathutils.bvhtree import BVHTree; v, F, _ = torn.sheet(**signs3.ARG["camp"]); T = BVHTree.FromPolygons(v, F); n = "CF_Crewman_Slumped"
        with bpy.data.libraries.load(H4+"/../../CrashField/v02_stage1/CrashField_v02_stage1.blend") as (a, b): b.objects = [n]
        for m, p, t in build4("camp")[2]:
            if m == n: M = Matrix.Translation(p) @ Matrix.Rotation(t, 4, "Z"); z = [(h.y-c.y) for c in (M @ q.co for q in b.objects[0].data.vertices) for h in [T.ray_cast(V((c.x, -4, c.z)), V((0, 1, 0)))[0]] if h]; print("SOLDIER least room before the cloth %.3f m" % min(z))
        for k in ("camp", "chute"):
            w = build4(k)[1]; E = {}
            for f in w.F:
                for i, j in zip(f, tuple(f[1:])+(f[0],)): a, c = [tuple(round(x, 3) for x in w.v[q]) for q in (i, j)]; e = (min(a, c), max(a, c)); E[e] = E.get(e, 0)+1
            rim = {p for e, n_ in E.items() if n_ == 1 for p in e}; lo = min(p[2] for p in rim); rim = [p for p in rim if p[2] < lo+1.]
            for sl in (5, 12, 15): print("RIM", k, sl, "deg, worst height over the ground, all ways: %.2f m" % max(p[2]-math.tan(math.radians(sl))*(p[0]*math.cos(a)+p[1]*math.sin(a)) for p in rim for a in [math.radians(15*i) for i in range(24)]))
    else:
        p = H4+"/../v03/signs3.py"; s = open(p, encoding="utf8").read(); s = s[s.index("    import bpy; O ="):s.index('    signs2.SIGN2["wing"]')]; import textwrap; exec(compile(textwrap.dedent(s), p, "exec"), {**vars(signs3), "__name__": "__main__"})
