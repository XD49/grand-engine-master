# ART-HAULER-TEX-1: the Nose's own laid-out skin. The shape is v01's, untouched: this only says where in the picture each face lies.
# Import it in Blender: build() -> v01's Shape with s.auv, one uv for each corner (0..1, v up). One picture, one material, 64 px a metre.
import sys, os, math; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV+"/../v01"); import shape, pieces; from shape import *
N = 2048; D = 64.
# the sheet's areas: x, y, width, height in pixels from the top left
AREA = dict(out=(8, 8, 896, 1258), inn=(912, 8, 808, 880), floor=(912, 896, 742, 316), wallA=(8, 1274, 360, 300), wallB=(376, 1274, 360, 300), wallC=(744, 1274, 300, 300), hump=(1052, 1274, 300, 300), cap=(1360, 1274, 150, 150), plate=(1360, 1432, 270, 142), crate=(1728, 8, 128, 128), crate2=(1864, 8, 128, 128), seat=(1728, 144, 128, 128), desk=(1864, 144, 176, 128),
            glass=(1728, 280, 64, 64), dial=(1800, 280, 64, 64), edge=(8, 1582, 2032, 16), beam=(8, 1606, 2032, 32), pipe=(8, 1646, 2032, 16), rail=(8, 1670, 2032, 16), torn=(8, 1694, 2032, 96), canvas=(8, 1798, 2032, 48), belly=(1728, 352, 312, 312))
AREAS = {"Hauler_Nose": AREA,
         "Hauler_Mid": dict(out=(8, 8, 1248, 1042), inn=(8, 1058, 1248, 880), floor=(1264, 8, 316, 1165), wingT=(1588, 8, 368, 520), wingU=(1588, 536, 368, 520), edge=(1588, 1064, 452, 16), pipe=(1588, 1088, 452, 32), rail=(1588, 1128, 452, 16), float=(1264, 1181, 700, 190), wallA=(1264, 1379, 360, 300), crate=(1632, 1379, 128, 128), crate2=(1768, 1379, 128, 128), plate=(1632, 1515, 270, 142), beam=(1264, 1687, 776, 32), canvas=(1264, 1727, 776, 48), dial=(1904, 1379, 64, 64), belly=(1264, 1783, 776, 120), torn=(8, 1946, 2032, 94)),
         "Hauler_Tail": dict(out=(8, 8, 916, 1258), inn=(932, 8, 668, 880), floor=(932, 896, 668, 316), wingT=(1608, 8, 248, 452), wingU=(1608, 468, 248, 452), crate=(1864, 8, 128, 128), crate2=(1864, 144, 128, 128), dial=(1864, 280, 64, 64), cap=(1864, 352, 176, 236), fin=(1608, 928, 432, 200), wallA=(8, 1274, 360, 300), plate=(376, 1274, 270, 142), belly=(654, 1274, 312, 300), edge=(8, 1582, 2032, 16), beam=(8, 1606, 2032, 32), pipe=(8, 1646, 2032, 16), rail=(8, 1670, 2032, 16), torn=(8, 1694, 2032, 96), canvas=(8, 1798, 2032, 48))}
# the five small pieces share one set, 2048 x 1024. out, inn, floor belong to the hull slice
SMALLS = dict(out=(8, 8, 1258, 288), floor=(1274, 8, 316, 288), eng=(1600, 8, 440, 496), inn=(8, 304, 880, 288), fin=(896, 304, 474, 480), prop=(1378, 304, 214, 112), hub=(1378, 424, 214, 84), wingT=(8, 600, 480, 330), wingU=(1598, 516, 330, 480), flap=(496, 600, 96, 264), belly=(600, 600, 288, 264), engF=(1936, 516, 104, 104), engB=(1936, 628, 104, 104), glass=(1936, 740, 64, 64), torn=(896, 792, 694, 96), beam=(896, 896, 694, 32), edge=(896, 936, 694, 16), pipe=(896, 960, 694, 16), rail=(896, 984, 694, 16))
AREAS.update({n: SMALLS for n in pieces.SMALL}); NH = 2048
ORIG = {"Hauler_HullSlice": (-.05, 0.), "Hauler_Nose": (0., 0.), "Hauler_Mid": (.05, None), "Hauler_Tail": (0., 0.)}; IN0 = {"Hauler_HullSlice": -.05, "Hauler_Nose": 1.25, "Hauler_Mid": .05, "Hauler_Tail": .05}; NAME = "Hauler_Nose"; OX = OV = 0.; ROT = ()          # where each outside and inside sheet starts; ROT = areas laid on their side
IX0 = 1.25                                                 # the inside sheet starts at this x
class Rec(Shape):
    def __init__(s, *a): super().__init__(*a); s.tag = []; s.how = []; s.pads = []; s.last = []
    def face(s, pts, uv, m=PL, away=None, tint=STEEL, inside=False):
        n = len(s.F); super().face(pts, uv, m, away, tint, inside)
        if len(s.F) > n: s.how.append((s.tag[0] if s.tag else ("?",), m, tuple(tint), inside or s.indoor)); s.last.append(s.tag[-1] if s.tag else ("?",))
def tagged(cls, name, label=None):
    f = getattr(cls, name)
    def g(self, *a, **k):
        s = self.s if isinstance(self, Hull) else self; s.tag.append((label or name, a, k))
        try: return f(self, *a, **k)
        finally: s.tag.pop()
    setattr(cls, name, g)
def _plate(s, *a, _f=pieces.plate, **k):
    s.tag.append(("plate", a, k))
    try: _f(s, *a, **k)
    finally: s.tag.pop()
def _blade(s, *a, _f=pieces.blade, **k):
    s.tag.append(("blade", a, k))
    try: return _f(s, *a, **k)
    finally: s.tag.pop()
def _prop(s, *a, _f=pieces.prop, **k):
    s.tag.append(("prop", a, k))
    try: return _f(s, *a, **k)
    finally: s.tag.pop()
class HR(Hull):
    def __init__(s, *a, **k): super().__init__(*a, **k); HR.one = s
def raw(name):
    """a small piece as its own lines draw it, before it is turned and laid down"""
    HR.one = None; s, _ = pieces.SMALL[name](); return s, dict(cx=0., h=HR.one, fire=(60., 0.))
def build(name="Hauler_Nose"):
    keep = {n: getattr(Hull, n) for n in ("build", "band", "pad", "wall", "rags")}; global NAME, AREA, OX, OV, IX0, ROT, NH; NAME = name; tiny = name in pieces.SMALL; NH = 1024 if tiny else 2048; AREA = AREAS[name]; OX, OV = ORIG.get(name, (0., 0.)); IX0 = IN0.get(name, 0.); ROT = ("floor",) if name == "Hauler_Mid" else ("out", "inn", "floor", "wingT") if tiny else (); kb = {n: getattr(Shape, n) for n in ("beam", "box", "loft", "spike")}; pieces._C.clear()
    for n in keep: tagged(Hull, n)
    for n in kb: tagged(Shape, n)
    old = pieces.Shape, pieces.plate, pieces.blade, pieces.prop, pieces.Hull; pieces.Shape, pieces.plate, pieces.blade, pieces.prop, pieces.Hull = Rec, _plate, _blade, _prop, HR
    try: s, info = raw(name) if tiny else pieces.make(name)
    finally:
        pieces.Shape, pieces.plate, pieces.blade, pieces.prop, pieces.Hull = old; [setattr(Hull, n, f) for n, f in keep.items()]; [setattr(Shape, n, f) for n, f in kb.items()]; pieces._C.clear()
    h = info["h"]; cx = info["cx"]; OV = pc(h, 1) if OV is None else OV; s.auv = [(lay if h else lay_small)(s, h, k, cx) for k in range(len(s.F))]; return s, info
def pc(h, c):
    """round the hull in metres -> from the column number"""
    u = lambda q: {"D": 1.77, "E": 7.23}.get(q, q); k = [u(q) for q in COLS]+[8.]; c = min(max(c, 0), 8); i = next(i for i in range(17) if c <= k[i+1]+1e-9); return h.per[i]+(h.per[i+1]-h.per[i])*(c-k[i])/(k[i+1]-k[i])
def locate(h, p, d=0.):
    """the place on the hull nearest to a point -> x, metres round"""
    O = [h.P(p.x, c, d) for c in range(8)]; best = None
    for i in range(8):
        a, b = O[i], O[(i+1) % 8]; e = b-a; f = min(1, max(0, (p-a).dot(e)/max(1e-9, e.dot(e)))); q = (p-a-e*f).length
        if best is None or q < best[0]-1e-6: best = (q, i+f)
    return p.x, pc(h, best[1])
def put(area, px, py):
    x, y, w, hh = AREA[area]; px, py = (py, px) if area in ROT else (px, py); px, py = min(max(px, .5), w-.5), min(max(py, .5), hh-.5); return ((x+px)/N, 1-(y+py)/NH)
def fit(area, raw, seed=0):
    """the whole face on the whole area"""
    a = [min(q[i] for q in raw) for i in (0, 1)]; b = [max(q[i] for q in raw) for i in (0, 1)]; _, _, w, hh = AREA[area]; return [put(area, (q[0]-a[0])/max(1e-6, b[0]-a[0])*w, (q[1]-a[1])/max(1e-6, b[1]-a[1])*hh) for q in raw]
def strip(area, raw, seed, k=1.):
    """a long face on a long strip, its long side along it"""
    a = [min(q[i] for q in raw) for i in (0, 1)]; b = [max(q[i] for q in raw) for i in (0, 1)]; e = [b[i]-a[i] for i in (0, 1)]; _, _, w, hh = AREA[area]
    if e[1] > e[0]: raw = [(q[1]-a[1], q[0]-a[0]) for q in raw]; e = e[::-1]
    else: raw = [(q[0]-a[0], q[1]-a[1]) for q in raw]
    g = min(D*k, (w-4)/max(e[0], .01)); f = min(1., (hh-1)/max(1e-6, e[1]*D*k)); o = (seed*397.3) % max(1, w-e[0]*g-2); m = (hh-e[1]*D*k*f)/2; m = m if e[1]*D*k*f > hh*.5 else hh*.12
    if area == "torn": m = (hh-e[1]*D*k*f)*((seed*.618) % 1)
    return [put(area, o+1+q[0]*g, m+q[1]*D*k*f) for q in raw]
def lay(s, h, k, cx):
    (t, *a), m, tint, inside = s.how[k]; P = [V(s.v[i])+V((cx, 0, 0)) for i in s.F[k]]; raw = [(q[0]*2, q[1]*2) for q in s.uv[k]]; n = V()
    for p, q in zip(P, P[1:]+P[:1]): n += p.cross(q)
    n.normalize(); mid = sum(P, V())/len(P); tr = m in (TR, TI)
    N_ = NAME == "Hauler_Nose"
    def skin(d, ref=None):
        L = [locate(h, p, d) for p in P]; T_ = h.per[-1]; lo = max(q[1] for q in L)
        if ref: L = [(x, min((y, y+T_, y-T_), key=lambda z: abs(z-r[1]))) for (x, y), r in zip(L, ref)]
        elif lo-min(q[1] for q in L) > T_/2: L = [(x, y if y > T_/2 else y+T_) for x, y in L]
        return [put("inn", (x-IX0)*D, (y-pc(h, 1.77))*D) if d else put("out", (x-OX)*D, (y-OV)*D) for x, y in L]
    if t == "build":
        if tr: return strip("edge" if abs(n.x) < .5 or len(P) == 4 else "torn", raw, k)
        if m == IN:
            if abs(mid.z-DECK) < .01 and n.z > .9: return [put("floor", (p.x-IX0)*D, (p.y+2.46)*D) for p in P]
            return skin(T, raw)
        if len(P) > 6 and not N_: w = AREA["cap"]; return [put("cap", w[2]/2+p.y*D, w[3]-2-(p.z-min(q.z for q in P))*D) for p in P]
        if OV and max(locate(h, p)[1] for p in P) < OV+.01: return strip("torn", raw, k)
        if len(P) > 6: return [put("cap", 75+p.y*D, 150-6-(p.z-min(q.z for q in P))*D) for p in P]
        return skin(0, raw)
    if t in ("band", "pad"): return skin(T if inside else 0)
    if t == "wall":
        if tr: return strip("beam", raw, k)
        A = "wallA" if not N_ else "wallC" if mid.x < 3 else "wallB" if n.x < 0 else "wallA"; w = AREA[A][2]; g = 1 if A != "wallC" else 1.; return [put(A, w/2+p.y*D, AREA[A][3]-2-(p.z-DECK)*D) for p in P]
    if t == "plate":
        if not tr and tint != tuple(SOOT) and n.z > 0:
            (x0, y0), (x1, y1), o = a[0][:3]; e = V((x1-x0, y1-y0, 0)); L = e.length; e.normalize(); d = V((*o, 0)); w = AREA["plate"]
            return [put("plate", w[2]/2+((p-V((x0, y0, 0))).dot(e)-L/2)*D*.98, (p-V((x0, y0, 0))).dot(d)*D*1.02) for p in P]
        return strip("edge" if tr else "torn", raw, k)
    if t == "blade":                                       # wings: along the aircraft x metres out from the root. The fin: x by height, both sides on one picture
        if NAME == "Hauler_Tail" and abs(n.y) > .85 and a[0][0][2] > .3: return [put("fin", (p.x-7.8)*D, (7.0-p.z)*D) for p in P]
        if m == TR or abs(n.z) < .45: return strip("torn" if m == TR and tint == tuple(SOOT) else "edge" if tr else "torn", raw, k)
        x0, y0, hang = (5.6, 0, 0) if NAME == "Hauler_Mid" else (10.25, 1.3, a[0][0][0].y if hasattr(a[0][0][0], "y") else a[0][0][0][1]); return [put("wingT" if n.z > 0 else "wingU", (p.x-x0)*D, (abs(p.y)-y0 if hang > -3 else 1.8+math.hypot(p.y+3.15, p.z-2.45))*D) for p in P]
    if t == "loft" and NAME == "Hauler_Mid":
        if abs(n.x) > .8 or n.y > .3 or n.z < -.3: return strip("torn", raw, k)
        return [put("float", (p.x-3.5)*D, (abs(p.y)-2.78 if n.z > .3 else 1.3+(.75-p.z))*D) for p in P]
    if t == "beam" and NAME == "Hauler_Mid" and mid.z > 4.6 and tint == tuple(STEEL): return strip("pipe", raw, k)
    if t in ("rags", "spike"): return strip("torn", raw, k) if not tr else strip("beam", raw, k)
    if tint == tuple(GLASS) and t == "box": return fit("dial", raw)
    if m == CL: return fit("seat", raw) if N_ and mid.x < 4 else strip("canvas", raw, k)
    if N_ and t == "loft" and mid.x > 3.2 and not inside: return [put("hump", (p.x-3.5)*D*1.05+30, 150+(p.y*1.0 if abs(n.z) > .6 else math.copysign(.65+.75-(p.z-h.P(p.x, 4.5).z), p.y))*D) for p in P]
    if t == "loft": return fit("desk", raw) if n.x > .5 or n.z > .3 else strip("beam", raw, k)
    if t == "box" and m == IN: return fit("crate2" if mid.z > .85 else "crate", raw)
    if t == "box" and m != CL: return strip("rail", raw, k, 1.) if abs(mid.z-DECK) < .05 else strip("beam", raw, k)
    return strip("beam" if t == "beam" and max(abs(n.x), abs(n.y), abs(n.z)) and tint != tuple(GLASS) else "pipe", raw, k)
def lay_small(s, h, k, cx):
    (t, *a), m, tint, inside = s.how[k]; (t1, *a1) = s.last[k]; P = [V(s.v[i]) for i in s.F[k]]; raw = [(q[0]*2, q[1]*2) for q in s.uv[k]]; n = V()
    for p, q in zip(P, P[1:]+P[:1]): n += p.cross(q)
    n.normalize(); mid = sum(P, V())/len(P); tr = m in (TR, TI)
    if tint == tuple(GLASS): return fit("glass", raw)
    if t == "prop":                                        # the hub round by length; every blade lies on the same picture: front above, back below
        if len(a1[0][0][0]) == 8: return fit("belly", raw) if len(P) == 8 else [put("hub", q[1]*D, q[0]*D) for q in raw]
        y0, y1 = min(q[1] for q in raw), max(q[1] for q in raw); w = y1-y0
        if t1 == "loft" and len(P) == 4 and w > .3 and max(q[0] for q in raw)-min(q[0] for q in raw) > .2: return [put("prop", q[0]*D+2, (3 if y0 < .01 else 59)+(q[1]-y0)*D) for q in raw]
        return strip("edge", raw, k)
    if t == "loft" and NAME == "Hauler_Engine":
        if m == PL: return [put("eng", q[0]*D, q[1]*D) for q in raw] if len(P) == 4 else [put("engF" if n.x < 0 else "engB", 52+p.y*D, 52-p.z*D) for p in P]
        return fit("belly", raw) if len(P) == 8 else strip("edge", raw, k)
    if t == "blade" and NAME == "Hauler_Fin" and abs(n.y) > .7: return [put("fin", p.x*D, (7.42-p.z)*D) for p in P]
    if t == "blade" and NAME == "Hauler_WingEnd" and abs(n.z) > .45 and not tr: return [put("wingT" if n.z > 0 else "wingU", p.x*D, p.y*D) for p in P]
    if t == "box" and tint == tuple(RUST) and abs(n.z) > .7: return [put("flap", (p.x-4)*D+3, (p.y-1.6)*D+4) for p in P]
    if t in ("blade", "spike", "box"): return strip("torn", raw, k)
    return strip("beam", raw, k)
def info_json(path, name="Hauler_Nose"):
    """what the painter must know: the section, the torn outline, the raised pads and frames"""
    import json; s, i = build(name); h = i["h"]; J = dict(name=name, area=AREA, rot=ROT, ox=OX, ov=OV, ix0=IX0, per=h.per, cols=[{"D": 1.77, "E": 7.23}.get(q, q) for q in COLS]+[8.], table=h.table, soot=[(tuple(p), r, q) for p, r, q in s.soot], fire=i["fire"], rows=h.rows, T=T, DECK=DECK, BOT=BOT, cells=[], pads=[], bands=[])
    for j in range(h.n):
        for c in range(17):
            if h.have(j, c): J["cells"].append([(h.par[a][0], h.along(*a) if a[1] else (h.per[17] if c == 16 else 0.)) for a in ((j, c), (j, (c+1) % 17), (j+1, (c+1) % 17), (j+1, c))])
    seen = set()
    for (t, *a), m, tint, inside in s.how:
        if t in ("pad", "band") and id(a[0]) not in seen:
            seen.add(id(a[0])); g = a[0][1:] if isinstance(a[0][0], Hull) else a[0]; kw = a[1]
            if t == "pad": x0, x1, c0, c1, d0, d1 = g[:6]; J["pads"].append(dict(x0=x0, x1=x1, p0=pc(h, c0), p1=pc(h, c1), tint=g[7] if len(g) > 7 else tint, m=m, inside=bool(inside)))
            else: u = lambda q: {"D": 1.77, "E": 7.23}.get(q, q); J["bands"].append(dict(x=g[0], w=g[1], p0=pc(h, u(g[4][0])), p1=pc(h, u(g[4][-1])), inside=bool(inside)))
    json.dump(J, open(path, "w")); print("JSON", len(J["cells"]), "cells", len(J["pads"]), "pads", len(J["bands"]), "bands", "per", [round(q, 2) for q in h.per]); return s
if __name__ == "__main__":
    from collections import Counter
    for n in AREAS: s = info_json(f"{HV}/{n[7:].lower()}.json" if n in pieces.HULLS else f"{HV}/small.json", n) if n in pieces.HULLS or n == "Hauler_HullSlice" else build(n)[0]; print(n, "faces", len(s.F), len(s.auv), Counter(q[0][0] for q in s.how)); assert all(0 <= c <= 1 for f in s.auv for p in f for c in p)
