# blender -b --factory-startup -P check4.py      ART-WRECK-S4: is there room for his body (.39 m from his middle) with every thing AND the wood in it; how far the wood and the rag lie from the fire; is each outside piece in sight of him
import sys, os, math; HC4 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HC4]; import tail4; p = HC4+"/../v03/check3.py"; s = open(p, encoding="utf8").read(); s = s[:s.index("for sl in (0,)")]; __file__ = p
old = "    return BVHTree.FromPolygons(v, F)\ns, w, pl"; assert s.count(old) == 1
s = s.replace(old, """    for q, t in list(tail3.WOOD_LOOSE)+[(q, math.pi/2) for q in tail3.WOOD_BED]: put([V((e*.55, a*.045, b*.045)) for e in (-1, 1) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (0, 1, 2, 3), (4, 5, 6, 7)], Matrix.Translation(q) @ Matrix.Rotation(t, 4, "Z"))
"""+old).replace('("pistol", .1, 2.78, .5)', '("light gun", .3, 3.5, .7)'); exec(compile(s, p, "exec"), globals())
def near_(q, t): d = V((math.cos(t), math.sin(t), 0)); r_ = V((fx[0], fx[1], 0))-V((q[0], q[1], 0)); k = max(-.55, min(.55, r_.dot(d))); return (r_-d*k).length
print("FIRE to the wood, m:", "loose", [round(near_(*q), 2) for q in tail3.WOOD_LOOSE], "under the bed", [round(near_(q, math.pi/2), 2) for q in tail3.WOOD_BED], "gun", round(near_(tail4.GUN[0], 0), 2))
for sl in tail3.SLOPES:
    s_, w_, pl_, *_ = tail3.tail3(sl); g = tail3.rise(sl); TW, TA = tree(w_), [tree(q) for q in (s_, w_, pl_)]; hit = lambda x, y: max((TW.ray_cast(V((x, y, 6)), V((0, 0, -1)))[0] or V((0, 0, -9))).z, g(y)); o = []
    for nm, e in (("8 m before the door", (-10, 2.4)), ("4 m", (-6, 2.4)), ("at the ramp's foot", (-3.6, 2.4)), ("15 m down the hill", (-8, 14)), ("beside the far wall", (6, 2.4))):
        E_ = V((*e, g(e[1])+1.7)); n = 0
        for x, y, t in tail3.WOOD_OUT:
            q, k = tail4.lay(hit, x, y, t); see = 0
            for u in (-.45, -.2, 0, .2, .45):
                P_ = V(q)+V((math.cos(t)*u, math.sin(t)*u, -math.sin(k)*u+.04)); d = P_-E_; ok = all(T_.ray_cast(E_, d.normalized(), d.length-.05)[0] is None for T_ in TA); m = [E_.lerp(P_, i/60) for i in range(60)]; see += ok and all(a.z >= g(a.y) for a in m)
            n += see >= 3
        o.append(f"{nm}: {n} of 4")
    print("SEEN", sl, "deg |", " | ".join(o))
