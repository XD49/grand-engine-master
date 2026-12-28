# ART-HAULER-TEX-1: the Nose's own laid-out skin. The shape is v01's, untouched: this only says where in the picture each face lies.
# Import it in Blender: build() -> v01's Shape with s.auv, one uv for each corner (0..1, v up). One picture, one material, 64 px a metre.
import sys, os, math; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV+"/../v01"); import shape, pieces; from shape import *
N = 2048; D = 64.
# the sheet's areas: x, y, width, height in pixels from the top left
AREA = dict(out=(8, 8, 896, 1258), inn=(912, 8, 808, 880), floor=(912, 896, 742, 316), wallA=(8, 1274, 360, 300), wallB=(376, 1274, 360, 300), wallC=(744, 1274, 300, 300), hump=(1052, 1274, 300, 300), cap=(1360, 1274, 150, 150), plate=(1360, 1432, 270, 142), crate=(1728, 8, 128, 128), crate2=(1864, 8, 128, 128), seat=(1728, 144, 128, 128), desk=(1864, 144, 176, 128),
            glass=(1728, 280, 64, 64), dial=(1800, 280, 64, 64), edge=(8, 1582, 2032, 16), beam=(8, 1606, 2032, 32), pipe=(8, 1646, 2032, 16), rail=(8, 1670, 2032, 16), torn=(8, 1694, 2032, 96), canvas=(8, 1798, 2032, 48), belly=(1728, 352, 312, 312))
IX0 = 1.25                                                 # the inside sheet starts at this x
class Rec(Shape):
    def __init__(s, *a): super().__init__(*a); s.tag = []; s.how = []; s.pads = []
    def face(s, pts, uv, m=PL, away=None, tint=STEEL, inside=False):
        n = len(s.F); super().face(pts, uv, m, away, tint, inside)
        if len(s.F) > n: s.how.append((s.tag[0] if s.tag else ("?",), m, tuple(tint), inside or s.indoor))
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
def build(name="Hauler_Nose"):
    keep = {n: getattr(Hull, n) for n in ("build", "band", "pad", "wall", "rags")}; kb = {n: getattr(Shape, n) for n in ("beam", "box", "loft", "spike")}; pieces._C.clear()
    for n in keep: tagged(Hull, n)
    for n in kb: tagged(Shape, n)
    old = pieces.Shape, pieces.plate; pieces.Shape, pieces.plate = Rec, _plate
    try: s, info = pieces.make(name)
    finally:
        pieces.Shape, pieces.plate = old; [setattr(Hull, n, f) for n, f in keep.items()]; [setattr(Shape, n, f) for n, f in kb.items()]; pieces._C.clear()
    h = info["h"]; cx = info["cx"]; per = h.per; s.auv = [lay(s, h, k, cx) for k in range(len(s.F))]; return s, info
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
    x, y, w, hh = AREA[area]; px, py = min(max(px, .5), w-.5), min(max(py, .5), hh-.5); return ((x+px)/N, 1-(y+py)/N)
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
    def skin(d, ref=None):
        L = [locate(h, p, d) for p in P]; T_ = h.per[-1]; lo = max(q[1] for q in L)
        if ref: L = [(x, min((y, y+T_, y-T_), key=lambda z: abs(z-r[1]))) for (x, y), r in zip(L, ref)]
        elif lo-min(q[1] for q in L) > T_/2: L = [(x, y if y > T_/2 else y+T_) for x, y in L]
        return [put("inn", (x-IX0)*D, (y-pc(h, 1.77))*D) if d else put("out", x*D, y*D) for x, y in L]
    if t == "build":
        if tr: return strip("edge" if abs(n.x) < .5 or len(P) == 4 else "torn", raw, k)
        if m == IN:
            if abs(mid.z-DECK) < .01 and n.z > .9: return [put("floor", (p.x-IX0)*D, (p.y+2.46)*D) for p in P]
            return skin(T, raw)
        if len(P) > 6: return [put("cap", 75+p.y*D, 150-6-(p.z-min(q.z for q in P))*D) for p in P]
        return skin(0, raw)
    if t in ("band", "pad"): return skin(T if inside else 0)
    if t == "wall":
        if tr: return strip("beam", raw, k)
        A = "wallC" if mid.x < 3 else "wallB" if n.x < 0 else "wallA"; w = AREA[A][2]; g = 1 if A != "wallC" else 1.; return [put(A, w/2+p.y*D, AREA[A][3]-2-(p.z-DECK)*D) for p in P]
    if t == "plate":
        if not tr and tint != tuple(SOOT) and n.z > 0:
            (x0, y0), (x1, y1), o = a[0][:3]; e = V((x1-x0, y1-y0, 0)); L = e.length; e.normalize(); d = V((*o, 0)); w = AREA["plate"]
            return [put("plate", w[2]/2+((p-V((x0, y0, 0))).dot(e)-L/2)*D*.98, (p-V((x0, y0, 0))).dot(d)*D*1.02) for p in P]
        return strip("edge" if tr else "torn", raw, k)
    if t in ("rags", "spike"): return strip("torn", raw, k) if not tr else strip("beam", raw, k)
    if tint == tuple(GLASS) and t == "box": return fit("dial", raw)
    if m == CL: return fit("seat", raw) if mid.x < 4 else strip("canvas", raw, k)
    if t == "loft" and mid.x > 3.2 and not inside: return [put("hump", (p.x-3.5)*D*1.05+30, 150+(p.y*1.0 if abs(n.z) > .6 else math.copysign(.65+.75-(p.z-h.P(p.x, 4.5).z), p.y))*D) for p in P]
    if t == "loft": return fit("desk", raw) if n.x > .5 or n.z > .3 else strip("beam", raw, k)
    if t == "box" and m == IN: return fit("crate2" if mid.z > .85 else "crate", raw)
    if t == "box" and m != CL: return strip("rail", raw, k, 1.) if abs(mid.z-DECK) < .05 else strip("beam", raw, k)
    return strip("beam" if t == "beam" and max(abs(n.x), abs(n.y), abs(n.z)) and tint != tuple(GLASS) else "pipe", raw, k)
def info_json(path):
    """what the painter must know: the section, the torn outline, the raised pads and frames"""
    import json; s, i = build(); h = i["h"]; J = dict(area=AREA, ix0=IX0, per=h.per, cols=[{"D": 1.77, "E": 7.23}.get(q, q) for q in COLS]+[8.], table=h.table, soot=[(tuple(p), r, q) for p, r, q in s.soot], fire=i["fire"], rows=h.rows, T=T, DECK=DECK, BOT=BOT, cells=[], pads=[], bands=[])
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
    s = info_json(HV+"/nose.json"); from collections import Counter; print("TAGS", Counter((q[0][0], q[1], q[3]) for q in s.how)); print("faces", len(s.F), len(s.auv)); print("PADS"); import json; [print({k: (round(v, 2) if isinstance(v, float) else v) for k, v in p.items()}) for p in json.load(open(HV+"/nose.json"))["pads"]]; [print(b) for b in json.load(open(HV+"/nose.json"))["bands"]]
