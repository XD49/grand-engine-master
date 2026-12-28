# ART-VEH-1: three grey vehicle hulls (stage 0). blender -b --factory-startup -P make_veh1.py
# Everything here is written in UNITY axes: x right, y up, z forward, metres, origin on the ground under the middle.
import bpy, bmesh, os, json, math
from math import sin, cos, pi, radians
from mathutils import Vector as V, Matrix as M
from mathutils.bvhtree import BVHTree
OUT = os.path.dirname(os.path.abspath(__file__))
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene; sc.unit_settings.system = 'METRIC'
def T(p): return V((-p[0], -p[2], p[1]))              # Unity -> Blender (front faces -Y)
MATS = []
for n, c, a in (("VEH_Hull", (.30, .31, .32), 1), ("VEH_Run", (.075, .078, .082), 1), ("VEH_Glass", (.42, .50, .56), .35)):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = .8 if a == 1 else .2; b.inputs["Alpha"].default_value = a
    m.diffuse_color = (*c, a); MATS.append(m)
HULL, RUN, GLASS = 0, 1, 2

class Mesh:
    def __init__(s): s.bm = bmesh.new(); s.free = None
    def shell(s, rings, m=HULL):
        R = [[s.bm.verts.new(T(p)) for p in r] for r in rings]; n = len(R[0]); F = []
        for a, c in zip(R, R[1:]):
            for i in range(n): F.append(s.bm.faces.new((a[i], a[(i+1) % n], c[(i+1) % n], c[i])))
        F += [s.bm.faces.new(R[0][::-1]), s.bm.faces.new(R[-1])]
        for f in F: f.material_index = m
        bmesh.ops.recalc_face_normals(s.bm, faces=F)
    def box(s, x0, x1, y0, y1, z0, z1, m=HULL):
        s.shell([[(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)] for z in (z0, z1)], m)
    def side(s, prof, x0, x1, m=HULL, inset=0):
        """a side outline of (z, y) pushed across from x0 to x1"""
        s.shell([[(x, y, z) for z, y in prof] for x in (x0, x1)], m)
    def taper(s, secs, m=HULL):
        """boxes along z: (z, half width bottom, half width top, y0, y1)"""
        s.shell([[(-a, y0, z), (a, y0, z), (b, y1, z), (-b, y1, z)] for z, a, b, y0, y1 in secs], m)
    def bar(s, p, q, r, m=RUN, n=6):
        p, q = V(p), V(q); d = (q-p).normalized(); u = d.cross(V((0, 1, 0)) if abs(d.y) < .9 else V((1, 0, 0))).normalized(); w = d.cross(u)
        s.shell([[tuple(c + (u*cos(2*pi*(i+.5)/n) + w*sin(2*pi*(i+.5)/n))*r) for i in range(n)] for c in (p, q)], m)
    def mark(s):
        """faces so far are the ones the clearance test uses (what comes after may touch the hull on purpose)"""
        s.free = len(s.bm.faces)
def mirror(f):
    for k in (-1, 1): f(k)

OBJ = {}; FREE = {}; TOP = {}
def obj(name, mesh, parent, pivot=(0, 0, 0)):
    me = bpy.data.meshes.new(name); bm = mesh.bm
    bmesh.ops.translate(bm, vec=-T(pivot), verts=bm.verts)
    bm.to_mesh(me); [me.materials.append(m) for m in MATS]
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.parent = parent; o.location = T(pivot); OBJ[name] = o; FREE[name] = mesh.free
    return o
def empty(name, parent, at, size=.12):
    o = bpy.data.objects.new(name, None); sc.collection.objects.link(o); o.empty_display_type = "ARROWS"; o.empty_display_size = size
    o.location = T(at); o.parent = parent; return o

# ------------------------------------------------------------------ parts
def loop_track(half_l, h, x0, x1, z, lugs, r=None):
    """a flat rubber loop with low bars and road wheels showing at the sides, on the ground, round z"""
    m = Mesh(); r = r or h/2; up = h*.5; e = half_l
    prof = [(z-e+.55*r, 0), (z+e-1.15*r, 0), (z+e-.15*r, h*.40), (z+e, h*.66), (z+e-.35*r, h*.95), (z+e-.8*r, h), (z-e+.6*r, h), (z-e+.15*r, h*.88), (z-e, h*.55), (z-e+.12*r, h*.2)]
    m.side(prof, x0, x1, RUN); P = [V((0, y, q)) for q, y in prof]; n = len(P)
    seg = [(P[i], P[(i+1) % n]) for i in range(n)]; tot = sum((b-a).length for a, b in seg); step = tot/lugs
    for k in range(lugs):
        d = (k+.5)*step
        for a, b in seg:
            L = (b-a).length
            if d <= L: break
            d -= L
        t = (b-a).normalized(); nn = V((0, t.z, -t.y)); nn = -nn if nn.dot((a+b)/2 - V((0, h/2, z))) < 0 else nn
        c = a + t*d; w = .028*(1 if h > .6 else .7); o = .03 if h > .6 else .018
        # bars stand inside the ground line at the bottom, so the part still rests at 0
        if t.y == 0 and c.y < .01: continue
        m.shell([[(x, *(c+t*q*w+nn*u)[1:]) for q, u in ((-1, -.01), (1, -.01), (.7, o), (-.7, o))] for x in (x0+.01, x1-.01)], RUN)
    return m
def wheel(r, w, x, y, z):
    m = Mesh(); n = 16
    def ring(rr, xx): return [(xx, y+rr*sin(2*pi*(i+.5)/n), z+rr*cos(2*pi*(i+.5)/n)) for i in range(n)]
    f = 1/cos(pi/n)
    m.shell([ring(r*.93*f, x-w/2), ring(r*f*.985, x-w/2+.04), ring(r*f*.985, x+w/2-.04), ring(r*.93*f, x+w/2)], RUN)
    for i in range(12):                                # tread bars, so rolling shows
        a = 2*pi*i/12; t = V((0, cos(a), -sin(a))); q = V((0, sin(a), cos(a))); c = V((0, y, z))
        m.shell([[tuple(c+V((xx, 0, 0))+t*u*.05+q*h) for u, h in ((-1, r*.93), (1, r*.93), (.7, r), (-.7, r))] for xx in (x-w/2+.015, x+w/2-.015)], RUN)
    k = 1 if x > 0 else -1
    a, b = x+k*(w/2-.02), x+k*(w/2+.012)
    m.shell([ring(r*.52, a), ring(r*.46, b)], HULL)
    s = b+k*.006                                       # one bar across the hub
    m.box(min(b-k*.01, s), max(b-k*.01, s), y-r*.42, y+r*.42, z-.05, z+.05, RUN)
    m.bar((x+k*(w/2-.05), y, z), (x+k*(w/2+.02), y, z), .07, RUN)
    return m

SPEC = {}
def vehicle(n, L, W, H, belly, travel, seats, parts):
    root = empty(n, None, (0, 0, 0), .4); SPEC[n] = dict(L=L, W=W, H=H, belly=belly, travel=travel, seats=seats, parts=parts)
    for i, s in enumerate(seats): empty(n+("_seat" if i == 0 else f"_seat_{i+1}"), root, s)
    empty(n+"_hitch", root, (0, .3, -L/2))
    empty(n+"_exit_left", root, (-(W/2+.7), 0, seats[0][2])); empty(n+"_exit_right", root, (W/2+.7, 0, seats[0][2]))
    return root
def hitch(b, z, y0):
    b.box(-.07, .07, .26, y0, z+.06, z+.13, RUN); b.box(-.05, .05, .27, .33, z, z+.07, RUN)

# ================================================================== SLED 2.8 x 1.1 x 1.1
r = vehicle("Sled", 2.8, 1.1, 1.1, .25, .20, [(0, .76, -.336), (0, .80, -.86)],
            {"Sled_Ski_L": "steer", "Sled_Ski_R": "steer", "Sled_Track": "up"})
b = Mesh()
b.box(-.25, .25, .56, .62, -1.36, .30)                                   # tunnel: roof and two walls, open below for the track
mirror(lambda k: b.box(*sorted((k*.225, k*.25)), .30, .57, -1.36, .22))
mirror(lambda k: b.side([(-1.12, .30), (.12, .30), (.34, .46), (.34, .50), (.10, .335), (-1.12, .335)], *sorted((k*.25, k*.50))))  # foot boards, toes up
b.shell([[(x*w, y, z) for x, y in ((-1, y0), (1, y0), (.62, y1), (-.62, y1))]                              # cowl
         for z, w, y0, y1 in ((.12, .30, .50, .90), (.42, .40, .47, .93), (.92, .38, .46, .80), (1.24, .27, .47, .62), (1.38, .17, .49, .55))])
b.taper([(-1.10, .15, .13, .61, .80), (-.66, .16, .14, .61, .80), (-.58, .16, .14, .61, .76), (-.10, .14, .12, .61, .76), (.16, .10, .08, .61, .80)], RUN)   # seat, one step up for the second rider
b.shell([[(x*w, y, z) for x, y, z in ((-1, .90, .50+d), (1, .90, .50+d), (.8, 1.10, .30+d), (-.8, 1.10, .30+d))] for w, d in ((.27, 0), (.27, .02))], GLASS)
b.bar((0, .88, .22), (0, 1.0, .10), .025); b.bar((-.36, 1.0, .05), (.36, 1.0, .05), .018)                                         # steering post and bars
mirror(lambda k: b.bar((k*.24, .62, -1.12), (k*.24, .92, -1.12), .015)); mirror(lambda k: b.bar((k*.24, .62, -1.37), (k*.24, .92, -1.37), .015))
b.box(-.42, .42, .64, .67, -1.39, -1.10, RUN)                                                                                    # log rack, logs lie across
mirror(lambda k: (b.bar((k*.36, .50, .84), (k*.4675, .50, .98), .03), b.bar((k*.36, .50, 1.10), (k*.4675, .50, .98), .03), b.box(k*.4675-.045, k*.4675+.045, .46, .54, .935, 1.025, RUN)))
hitch(b, -1.40, .60); b.box(-.25, .25, .54, .60, -1.36, -1.27)
obj("Sled_Body", b, r)
def ski(k):
    m = Mesh(); x = k*.4675
    m.side([(.38, 0), (1.20, 0), (1.32, .05), (1.40, .15), (1.38, .17), (1.29, .085), (1.18, .035), (.38, .03)], x-.10, x+.10, RUN)
    m.box(x-.012, x+.012, .03, .075, .55, 1.14, RUN); m.mark()
    m.bar((x, .03, .98), (x, .58, .98), .024, HULL)                       # leg: slides up through the collar on the arms
    obj("Sled_Ski_"+("L" if k < 0 else "R"), m, r, (x, 0, .98))
mirror(ski)
m = loop_track(.61, .33, -.19, .19, -.62, 24); obj("Sled_Track", m, r, (0, .165, -.62))

# ================================================================== CRAWLER 4.6 x 2.5 x 2.4
r = vehicle("Crawler", 4.6, 2.5, 2.4, .45, .30, [(0, .95, .552), (-.36, .95, -.50), (.36, .95, -.50), (0, .95, -.50)],
            {"Crawler_Track_L": "up", "Crawler_Track_R": "up"})
b = Mesh(); w = .58; t = .04
b.side([(-2.22, .62), (-2.05, .45), (1.55, .45), (2.12, .72), (2.12, .76), (1.55, .50), (-2.22, .50)], -w, w)                    # floor pan
mirror(lambda k: b.side([(-2.22, .50), (1.55, .48), (2.12, .74), (2.12, 1.27), (-2.22, 1.27)], *sorted((k*w, k*(w-t)))))         # tub walls
b.box(-w+t, w-t, .49, 1.27, 1.48, 1.52)                                                                                                  # firewall
b.box(-w, w, .5, 1.27, -2.22, -2.18); b.box(-w, w, .5, 1.27, -1.14, -1.10)
b.shell([[(-x, y, z), (x, y, z), (x, y2, z), (-x, y2, z)] for z, x, y, y2 in ((1.50, .575, 1.20, 1.52), (2.10, .575, .78, 1.40), (2.24, .50, .84, 1.28))]) # nose over the engine
b.box(-.95, .95, .60, .76, 2.235, 2.30); mirror(lambda k: b.box(*sorted((k*.40, k*.50)), .62, .74, 2.05, 2.25, RUN))                                                                                            # bumper
mirror(lambda k: b.side([(-2.25, 1.14), (-2.22, 1.255), (2.10, 1.255), (2.28, 1.12), (2.28, 1.16), (2.12, 1.30), (-2.25, 1.30)], *sorted((k*w, k*1.25))))   # track guards
def cab(b, hw, hw2, y0, ys, y1, zr, zf, zf2, zr2, th, doorz):
    """cabin of panels round an empty room: y0 floor of the panels, ys sill, y1 roof top; zf/zf2 front low/high, zr/zr2 back"""
    def at(y, k): f = (y-y0)/(y1-y0); return hw+(hw2-hw)*f, (zf+(zf2-zf)*f), (zr+(zr2-zr)*f)
    a, s, c = at(y0, 0), at(ys, 0), at(y1-.06, 0)
    yc = y1-.06
    for k in (-1, 1):                                                       # sides: panel to the sill, posts, glass
        b.shell([[(k*(q[0]-d), y, q[2]) for q, y in ((a, y0), (s, ys))] + [(k*(q[0]-d), y, q[1]) for q, y in ((s, ys), (a, y0))] for d in (0, th)])
        for z0, z1, zz0, zz1 in ((s[2], s[2]+.09, c[2], c[2]+.09), (doorz-.04, doorz+.04, doorz-.04, doorz+.04), (s[1]-.09, s[1], c[1]-.09, c[1])):
            b.shell([[(k*(s[0]-d), ys, z0), (k*(s[0]-d), ys, z1), (k*(c[0]-d), yc, zz1), (k*(c[0]-d), yc, zz0)] for d in (0, th)])
        b.shell([[(k*(s[0]-d), ys, s[2]+.05), (k*(s[0]-d), ys, s[1]-.05), (k*(c[0]-d), yc, c[1]-.05), (k*(c[0]-d), yc, c[2]+.05)] for d in (.015, .025)], GLASS)
    for i, sg in ((1, -1), (2, 1)):                                         # front and back
        if i == 2: b.shell([[(-a[0], y0, a[i]+d*sg), (a[0], y0, a[i]+d*sg), (s[0], ys, s[i]+d*sg), (-s[0], ys, s[i]+d*sg)] for d in (0, th)])
        for k in (-1, 1): b.shell([[(k*s[0], ys, s[i]+d*sg), (k*(s[0]-.09), ys, s[i]+d*sg), (k*(c[0]-.09), yc, c[i]+d*sg), (k*c[0], yc, c[i]+d*sg)] for d in (0, th)])
        b.shell([[(-s[0]+.05, ys, s[i]+d*sg), (s[0]-.05, ys, s[i]+d*sg), (c[0]-.05, yc, c[i]+d*sg), (-c[0]+.05, yc, c[i]+d*sg)] for d in (.015, .025)], GLASS)
    e = .03; q = c
    b.shell([[(-q[0]-e, yc, q[2]-e), (q[0]+e, yc, q[2]-e), (q[0]+e, yc, q[1]+.10), (-q[0]-e, yc, q[1]+.10)], [(-q[0]+.04, y1, q[2]+.04), (q[0]-.04, y1, q[2]+.04), (q[0]-.04, y1, q[1]-.02), (-q[0]+.04, y1, q[1]-.02)]])
cab(b, 1.05, .92, 1.29, 1.56, 2.40, -1.12, 1.56, 1.20, -1.06, .04, .02)
b.box(-1.02, 1.02, 1.29, 1.56, 1.50, 1.54)
b.box(-.24, .24, .50, .95, .33, .78, RUN); b.box(-.23, .23, .95, 1.45, .27, .35, RUN)                                             # driver's seat
b.box(-.54, .54, .50, .95, -.74, -.28, RUN); b.box(-.54, .54, .95, 1.42, -.83, -.75, RUN)                                         # bench for three
b.box(-.30, .30, 1.12, 1.30, 1.16, 1.40, RUN); b.bar((0, .95, 1.18), (0, 1.30, 1.02), .02); b.box(-.17, .17, 1.27, 1.31, .96, 1.06, RUN)   # dash, bar to steer with
b.box(-1.10, 1.10, 1.27, 1.33, -2.22, -1.12)                                                                                     # log deck
for z in (-2.16, -1.20): mirror(lambda k: b.bar((k*1.06, 1.33, z), (k*1.06, 1.85, z), .03))
mirror(lambda k: b.bar((k*1.06, 1.85, -2.16), (k*1.06, 1.85, -1.20), .025))
mirror(lambda k: b.box(k*.98-.07 if k > 0 else k*.98-.07, k*.98+.07, 1.30, 1.42, 1.72, 1.84, RUN))                                # lamps on the guards
hitch(b, -2.30, .50); b.box(-.20, .20, .45, .62, -2.24, -2.16)
obj("Crawler_Body", b, r)
def ctrack(k):
    m = loop_track(.475*4.6, .90, *sorted((k*.63, k*1.235)), 0, 44)
    for i in range(5):                                                    # road wheels, a face of the side
        z = -1.42+i*.68
        m.shell([[(k*x, .30+rr*sin(2*pi*(j+.5)/10), z+rr*cos(2*pi*(j+.5)/10)) for j in range(10)] for x, rr in ((1.225, .27), (1.25, .24))], HULL)
    obj("Crawler_Track_"+("L" if k < 0 else "R"), m, r, (k*.9375, .45, 0))
mirror(ctrack)

# ================================================================== TRUCK 4.6 x 2.0 x 2.1
r = vehicle("Truck", 4.6, 2.0, 2.1, .45, .30, [(0, .95, .552)], {"Truck_Wheel_FL": "steer", "Truck_Wheel_FR": "steer", "Truck_Wheel_BL": "up", "Truck_Wheel_BR": "up"})
b = Mesh()
mirror(lambda k: b.box(*sorted((k*.24, k*.36)), .47, .68, -2.20, 2.20, RUN))                                                      # two chassis rails
b.box(-.38, .38, .50, .54, -.10, 1.30)                                                                                            # floor and foot well
mirror(lambda k: b.side([(.86, .52), (2.18, .60), (2.18, 1.30), (1.90, 1.44), (.86, 1.50)], *sorted((k*.40, k*.36))))           # bonnet: sides, top, front, firewall
b.shell([[(-.40, y-.04, z), (.40, y-.04, z), (.40, y, z), (-.40, y, z)] for z, y in ((.86, 1.50), (1.90, 1.44), (2.18, 1.30))])
b.box(-.40, .40, .60, 1.29, 2.16, 2.21); b.box(-.36, .36, .54, 1.44, 1.32, 1.36)
for i in range(5): b.box(-.30, .30, .74+i*.10, .78+i*.10, 2.20, 2.225, RUN)
b.box(-.92, .92, .50, .68, 2.21, 2.30); mirror(lambda k: b.box(*sorted((k*.28, k*.36)), .52, .66, 2.12, 2.24, RUN))
mirror(lambda k: b.side([(.98, 1.40), (1.05, 1.52), (2.06, 1.52), (2.20, 1.40), (2.20, 1.43), (2.08, 1.56), (1.03, 1.56), (.95, 1.42)], *sorted((k*.38, k*1.0))))  # front guards
mirror(lambda k: b.box(*sorted((k*.44, k*.58)), 1.56, 1.70, 1.92, 2.02, RUN))
mirror(lambda k: b.box(*sorted((k*.36, k*.80)), .50, .54, -.10, .88)); mirror(lambda k: b.box(*sorted((k*.38, k*.80)), .54, 1.45, .85, .89))  # cab floor and front either side of the foot well
cab(b, .84, .76, .50, 1.38, 2.10, -.10, .89, .66, -.06, .04, .40)
b.box(-.24, .24, .54, .95, .33, .78, RUN); b.box(-.23, .23, .95, 1.45, .25, .33, RUN)
b.box(-.74, .74, 1.22, 1.38, .72, .86, RUN); b.bar((0, 1.10, 1.02), (0, 1.27, .93), .02)
b.box(-.17, .17, 1.25, 1.29, .90, .95, RUN)
b.box(-.66, .66, .96, 1.02, -2.24, -.16); b.box(-.30, .30, .68, .96, -2.1, -.3, RUN)                                              # bed
mirror(lambda k: b.box(*sorted((k*.62, k*.66)), 1.02, 1.56, -2.24, -.16)); b.box(-.66, .66, 1.02, 1.56, -.20, -.16); b.box(-.62, .62, 1.02, 1.40, -2.24, -2.20)
mirror(lambda k: b.side([(-2.20, 1.40), (-2.08, 1.52), (-1.05, 1.52), (-.93, 1.40), (-.90, 1.42), (-1.03, 1.56), (-2.10, 1.56), (-2.23, 1.42)], *sorted((k*.66, k*1.0))))
mirror(lambda k: b.box(*sorted((k*.62, k*.92)), .50, .54, -.70, -.10))
b.box(-.36, .36, .48, .66, -2.26, -2.18, RUN); hitch(b, -2.30, .55)
obj("Truck_Body", b, r)
for k, sx in ((-1, "L"), (1, "R")):
    for z, sz in ((1.564, "F"), (-1.564, "B")): obj(f"Truck_Wheel_{sz}{sx}", wheel(.60, .26, k*.85, .60, z), r, (k*.85, .60, z))

# ------------------------------------------------------------------ checks
bpy.context.view_layer.update()
def inv(p): return (-p.x, p.z, -p.y)
stats = {}
def tree(o, mat, nf=None):
    me = o.data; return BVHTree.FromPolygons([mat @ v.co for v in me.vertices], [tuple(p.vertices) for p in me.polygons][:nf])
for n, s in SPEC.items():
    P = [inv(o.matrix_world @ v.co) for k, o in OBJ.items() if k.startswith(n) for v in o.data.vertices]
    lo = [min(p[i] for p in P) for i in range(3)]; hi = [max(p[i] for p in P) for i in range(3)]
    body = OBJ[n+"_Body"]; bt = tree(body, body.matrix_world); hits = []
    tris = {k: sum(len(p.vertices)-2 for p in o.data.polygons) for k, o in OBJ.items() if k.startswith(n)}
    for k, how in s["parts"].items():
        o = OBJ[k]
        for up in [s["travel"]*i/4 for i in range(-4, 5)]:
            for st in ((-28, -14, 0, 14, 28) if how == "steer" else (0,)):
                mt = M.Translation(T((0, up, 0))) @ o.matrix_world @ M.Rotation(radians(-st), 4, "Z")
                c = len(tree(o, mt, FREE[k]).overlap(bt))
                if c: hits.append((k, round(up, 2), st, c, sorted({tuple(round(v, 2) for v in inv(body.matrix_world @ body.data.polygons[j].center)) for _, j in tree(o, mt, FREE[k]).overlap(bt)})[:3]))
    belly = min(inv(body.matrix_world @ v.co)[1] for v in body.data.vertices)
    stats[n] = dict(size_LWH=[round(hi[2]-lo[2], 3), round(hi[0]-lo[0], 3), round(hi[1], 3)], lo=[round(v, 3) for v in lo], hi=[round(v, 3) for v in hi], lowest_body_point=round(belly, 3), tris=tris, tris_all=sum(tris.values()), touches=len(hits),
                    points={o.name: [round(v, 3) for v in inv(o.location)] for o in bpy.data.objects if o.parent and o.parent.name == n})
    print("CHK", n, stats[n]["size_LWH"], "lo", stats[n]["lo"], "hi", stats[n]["hi"], "belly", belly, "tris", stats[n]["tris_all"], tris); [print("  HIT", h) for h in hits[:12]]
# ------------------------------------------------------------------ export: every part keeps its own pivot, no turned axes
for n in SPEC:
    bpy.ops.object.select_all(action="DESELECT")
    for o in bpy.data.objects:
        if o.name == n or (o.parent and o.parent.name == n): o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, f"VEH1_{n}.fbx"), use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                             object_types={"MESH", "EMPTY"}, add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE")
json.dump(stats, open(os.path.join(OUT, "stats.json"), "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "VEH1_s0_v01.blend"), compress=True)
