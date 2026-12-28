# blender -b --factory-startup -P check_wreck.py      does he fit, can he walk in, how much wind does it stop (the game's own ray rule: SnowRig.Rays, SnowTestSettings: 5 rays over +-40 deg, 24 m, two heights, low one counts .6)
import sys, os, math, bpy; sys.path[:0] = [os.path.dirname(os.path.abspath(__file__))]; import wreck; from wreck import V; from mathutils.bvhtree import BVHTree
def tree(*S): v, F = [], []; [(F.extend([tuple(i+len(v) for i in f) for f in s.F]), v.extend(s.v)) for s in S]; return BVHTree.FromPolygons(v, F)
def rays(T, at, wind, lo, hi):
    """share of the wind stopped, 0 to 1; wind = where it comes from, degrees; a mesh collider is hit from its front only"""
    tot = 0
    for r in range(5):
        a = math.radians(wind-40+20*r); d = V((math.sin(a), -math.cos(a), 0)); best = 0
        for h, w in ((lo, .6), (hi, 1.)):
            o = V(at)+V((0, 0, h)); go = 0
            while True:
                p, n, i, t = T.ray_cast(o, d, 24-go)
                if p is None: break
                go += t
                if n.dot(d) < 0: best = max(best, math.sqrt(max(0, 1-go/24))*w); break
                o = p+d*.002; go += .002
        tot += best
    return tot/5
def clear_(T, p, r=.30, h=1.79):
    """gap round a standing man: smallest distance from his middle line to the steel, .35 m and more over his feet"""
    return min(T.find_nearest(V((p[0], p[1], p[2]+z)))[3] for z in [.36+i*(h-.36-r)/8 for i in range(9)])
PATH = dict(N=[(0, -2.4, 0), (-.3, -.9, .02), (-.95, .5, .05), (-.95, 1.6, .05), (-.55, 2.6, .05), (-.45, 3.4, .05)], T=[(-3.4, 2.45, 0), (-2.4, 2.45, 0), (-2.2, 2.45, .30), (-1.35, 2.45, .30), (-1.0, 2.45, .05), (-.45, 2.4, .05), (-.45, 1.5, .05), (-.45, 2.7, .05)])
# at T's door he stands on the sill, .30 up: the game steps up to 1.10 m by itself
for k in wreck.LOOK:
    s, w, pl, li, f = wreck.LOOK[k](); T = tree(s); fl = .05; man = (*f["man"], fl)
    up = lambda x, y: (T.ray_cast(V((x, y, 1.0)), V((0, 0, 1)))[0] or V((0, 0, 99))).z-fl
    print("ROOM", k, "headroom at the man", round(up(*f["man"]), 2), "over the fire", round(up(*f["fire"]), 1), "(99 = open sky)", "floor", [round(q, 2) for q in f["floor"]], "gap fire to bed", round(max(abs(f["fire"][1]-f["bed"][1])-.97, 0), 2), "lamp height", round(li[2], 2))
    g = []
    for a, b in zip(PATH[k], PATH[k][1:]): a, b = V(a), V(b); g += [(round(clear_(T, a.lerp(b, i/10)), 2), tuple(round(q, 2) for q in a.lerp(b, i/10))) for i in range(11)]
    print("PATH", k, "tightest", min(g), "needs .30")
    if k == "N": bl = wreck.Shape(); [bl.face(q, [(0, 0)]*4, 3) for c in [[V((-1.9, -.05, 0)), V((1.9, -.05, 0)), V((1.9, -.05, 2.1)), V((-1.9, -.05, 2.1))]] for q in (c, c[::-1])]; X = [("open", T), ("blanket over the mouth, 2.1 m high", tree(s, bl))]
    else: X = [("door dug free", T), ("drift still in the door", tree(s, pl))]
    for nm, t in X:
        for what, at, lo, hi in (("body by the fire", man, .5, 1.3), ("on the bed", (*f["bed"], fl), .5, 1.3), ("the fire", (*f["fire"], fl), .25, .65)):
            q = [rays(t, at, a, lo, hi) for a in range(0, 360, 15)]; print("SHELTER", k, nm, "|", what, "mean", round(sum(q)/len(q), 2), "worst", round(min(q), 2), "at", q.index(min(q))*15, "deg (0 = straight into the front)")
