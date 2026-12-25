# ART-SIDES-1: the eight pieces. Grid of the player's building system (GridBuild.cs / GridWall.cs, survival/build-1): cell 1 m, level 1 m, floor top flush with the level.
# A piece = {material: (verts, faces)}; origin = the middle of its footprint on the ground (floors: top face at z 0). Faces: x along the wall, -y is the OUTSIDE.
import bmesh, math
from mathutils import Vector as V, Matrix as M
TILE = dict(PourConcrete=(2, 4), CastSteel=(2, 2), SalvageSheet=(2, 2), FrameSteel=(1, 1), Canvas=(2, 2), Band=(1, 1), Tape=(1, 1), Glow=(1, 1), Lamp=(1, 1))
class Piece:
    def __init__(s, name): s.name = name; s.v = []; s.f = []; s.m = []; s.uo = []
    def poly(s, pts, m, uo=(0, 0)): i = len(s.v); s.v += [tuple(p) for p in pts]; s.f.append(tuple(range(i, i+len(pts)))); s.m.append(m); s.uo.append(uo)
    def strip(s, A, B, m, close=True, uo=(0, 0)):                        # faces between two outlines of the same length
        n = len(A)
        for i in range(n if close else n-1): j = (i+1) % n; s.poly((A[i], A[j], B[j], B[i]), m, uo)
    def box(s, a, b, m, bev=0, rot=None, at=(0, 0, 0), uo=(0, 0), skip=""):  # one-face bevel only
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); c = [(p+q)/2 for p, q in zip(a, b)]; d = [q-p for p, q in zip(a, b)]
        for q in bm.verts: q.co = V([q.co[i]*d[i]+c[i] for i in range(3)])
        if bev: bmesh.ops.bevel(bm, geom=list(bm.edges), offset=bev, segments=1, affect="EDGES")
        bm.normal_update(); T = M.Translation(at) @ (rot or M.Identity(4))
        for f in bm.faces:
            n = f.normal
            if any(k in skip and n[ax]*sg > .9 for k, ax, sg in (("x", 0, -1), ("X", 0, 1), ("y", 1, -1), ("Y", 1, 1), ("z", 2, -1), ("Z", 2, 1))): continue
            s.poly([T @ q.co for q in f.verts], m, uo)
        bm.free()
    def beam(s, p, q, w, t, m, up=(0, 0, 1), skip="", uo=(0, 0)):       # a straight member from p to q, w wide, t deep
        p, q = V(p), V(q); d = q-p; z = d.normalized(); u = V(up) if abs(z.dot(V(up))) < .95 else V((0, 1, 0)); x = z.cross(u).normalized(); y = z.cross(x); R = M((x, y, z)).transposed().to_4x4(); s.box((-w/2, -t/2, 0), (w/2, t/2, d.length), m, 0, R, p, uo, skip)
    def tris(s): return sum(len(f)-2 for f in s.f)
def ring(x0, x1, z0, z1, y, c=0):                                       # outline in a wall face, corners cut by c, seen from -y
    return [(x0, y, z0), (x1, y, z0), (x1, y, z1-c), (x1-c, y, z1), (x0+c, y, z1), (x0, y, z1-c)] if c else [(x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1)]
# ---------------------------------------------------------------- the machines: POURED
PROF = [(-.50, 0), (-.50, .25), (-.38, .55), (-.32, 2.72), (-.20, 3.0)]  # outside of the wall from the foot up: a flared foot, a slight lean, one heavy edge
def pour_wall():                                                         # 2 cells long, 3 levels, fills the cell's depth; both ends open: it runs into the next piece with no joint
    p = Piece("Poured_Wall_2x3"); C = "PourConcrete"; yz = lambda z: -.38+.06*(z-.55)/2.17
    for sg in (-1, 1):
        for (y0, z0), (y1, z1) in zip(PROF, PROF[1:]):
            if sg == -1 and z0 == .55: continue
            q = [(-1, sg*-y0, z0), (1, sg*-y0, z0), (1, sg*-y1, z1), (-1, sg*-y1, z1)]; q = [(a, y0 if sg == -1 else -y0, z0) for a in (-1, 1)]+[(a, y1 if sg == -1 else -y1, z1) for a in (1, -1)]; p.poly(q if sg == -1 else q[::-1], C)
    p.poly([(-1, -.2, 3), (1, -.2, 3), (1, .2, 3), (-1, .2, 3)], C)
    A = [(-1, yz(.55), .55), (1, yz(.55), .55), (1, yz(2.72), 2.72), (-1, yz(2.72), 2.72)]; B = [(-.80, yz(1.42), 1.42), (.80, yz(1.42), 1.42), (.80, yz(2.34), 2.34), (-.80, yz(2.34), 2.34)]; p.strip(A, B, C)   # the furnace mouth, wide and low: a splay, then a cast lining, then the heat
    D = [(-.62, -.10, 1.72), (.62, -.10, 1.72), (.62, -.10, 2.06), (-.62, -.10, 2.06)]; p.strip(B, D, "CastSteel", uo=(1, 0)); E = [(x*.96, .04, 1.89+(z-1.89)*.8) for x, y, z in D]; p.strip(D, E, "CastSteel"); p.poly(E, "Glow"); return p
def pour_floor():                                                        # 2 x 2 cells, top flush; a runner for the metal down the middle, it joins the next one end to end
    p = Piece("Poured_Floor_2x2"); C, S = "PourConcrete", "CastSteel"; T = -.3
    for sg in (-1, 1):
        for x0, x1, z0, z1, m in ((1, .42, 0, 0, C), (.42, .34, 0, .05, S), (.34, .26, .05, .05, S), (.26, .22, .05, -.03, S)):
            q = [(sg*x0, -1, z0), (sg*x0, 1, z0), (sg*x1, 1, z1), (sg*x1, -1, z1)]; p.poly(q if sg == -1 else q[::-1], m) if False else p.poly(q[::-1] if sg == -1 else q, m, (.0, 0))
    p.poly([(-.22, -1, -.03), (.22, -1, -.03), (.22, 1, -.03), (-.22, 1, -.03)], "Glow")
    P = [(-1, 0), (-.42, 0), (-.34, .05), (-.26, .05), (-.22, -.03), (.22, -.03), (.26, .05), (.34, .05), (.42, 0), (1, 0)]
    for y, o in ((-1, 1), (1, -1)):
        for (a, za), (b, zb) in zip(P, P[1:]): q = [(a, y, T), (b, y, T), (b, y, zb), (a, y, za)]; p.poly(q[::o], C)
    for x, o in ((-1, -1), (1, 1)): q = [(x, -1, T), (x, 1, T), (x, 1, 0), (x, -1, 0)]; p.poly(q[::o], C)
    return p
def pour_door():                                                         # 4 cells wide, 4 levels, hole 2 x 3 m: one block of concrete, a thick cast lining, a lintel that leans out over you
    p = Piece("Poured_Doorway_4x4"); C, S = "PourConcrete", "CastSteel"
    O0 = [(-2, -.5, 0), (-1.42, -.5, 0), (-1.42, -.5, 3.0), (-1.0, -.62, 3.42), (1.0, -.62, 3.42), (1.42, -.5, 3.0), (1.42, -.5, 0), (2, -.5, 0), (2, -.5, 3.45), (1.7, -.62, 4.0), (-1.7, -.62, 4.0), (-2, -.5, 3.45)]
    for q in ((0, 1, 2, 11), (6, 7, 8, 5), (2, 3, 10, 11), (4, 5, 8, 9), (3, 4, 9, 10)):
        p.poly([O0[i] for i in q], C); p.poly([(O0[i][0], -O0[i][1], O0[i][2]) for i in q][::-1], C)
    bk = lambda a: (a[0], -a[1], a[2])
    for a, b in ((7, 8), (8, 9), (9, 10), (10, 11), (11, 0)): p.poly([O0[a], bk(O0[a]), bk(O0[b]), O0[b]], C)
    F = [O0[i] for i in (1, 2, 3, 4, 5, 6)]; I = [(-1.0, -.24, 0), (-1.0, -.24, 2.72), (-.72, -.24, 3.0), (.72, -.24, 3.0), (1.0, -.24, 2.72), (1.0, -.24, 0)]
    p.strip(I, F, S, close=False); p.strip([bk(a) for a in F], [bk(a) for a in I], S, close=False); p.strip([bk(a) for a in I], I, S, close=False); return p
def pour_pier():                                                         # 1 cell, 4 levels: a corner or a rib. One casting, the seam of its mould down each face
    p = Piece("Poured_Pier_1x4"); S = "CastSteel"
    def sec(r, c, z): return [(-r+c, -r, z), (r-c, -r, z), (r, -r+c, z), (r, r-c, z), (r-c, r, z), (-r+c, r, z), (-r, r-c, z), (-r, -r+c, z)]
    L = [sec(.74, .16, 0), sec(.74, .16, .35), sec(.60, .15, .8), sec(.42, .12, 3.7), sec(.30, .10, 4.0)]
    for a, b in zip(L, L[1:]): p.strip(a, b, S, uo=(1, 0))
    p.poly(L[-1], S); return p
def sq(r, c, z, x=0, y=0): return [(x+a, y+b, z) for a, b in ((-r+c, -r), (r-c, -r), (r, -r+c), (r, r-c), (r-c, r), (-r+c, r), (-r, r-c), (-r, -r+c))]
def pour_stack():                                                        # 3 x 3 cells, 12 levels: the stack. Three pours, each set back on the last, a steel throat, heat in four low mouths
    p = Piece("Poured_Stack_3x12"); C, S = "PourConcrete", "CastSteel"
    L = [(1.5, .3, 0, C), (1.5, .3, .6, C), (1.32, .28, 1.2, C), (1.22, .26, 4.0, C), (1.02, .24, 4.4, C), (.92, .22, 7.6, C), (.76, .2, 8.0, C), (.70, .18, 10.9, S), (.86, .2, 11.2, S), (.86, .2, 11.8, S), (.74, .18, 12, S), (.50, .14, 12, S), (.46, .12, 11.2, S)]
    for a, b in zip(L, L[1:]): p.strip(sq(*a[:3]), sq(*b[:3]), a[3], uo=(1, 0))
    p.poly(sq(.46, .12, 11.2), "Glow")
    for t in range(4):                                                   # the mouths: a cast frame set in the foot, the heat inside
        R = M.Rotation(t*math.pi/2, 4, "Z"); f = lambda x, y, z: tuple(R @ V((x, y, z)))
        A = [(-.62, -1.44, 1.5), (.62, -1.44, 1.5), (.62, -1.42, 2.3), (-.62, -1.42, 2.3)]; B = [(-.44, -1.44, 1.68), (.44, -1.44, 1.68), (.44, -1.42, 2.12), (-.44, -1.42, 2.12)]; D = [(x, -1.335, z) for x, y, z in B]; E = [(x, -1.24, z) for x, y, z in A]
        p.strip([f(*q) for q in A], [f(*q) for q in B], S); p.strip([f(*q) for q in E], [f(*q) for q in A], S); p.strip([f(*q) for q in B], [f(*q) for q in D], S); p.poly([f(*q) for q in D], "Glow")
    return p
def pour_pot():                                                          # 2 x 2 cells: a melt pot in its cradle, tipped to +x, a lip, and the metal running out of it
    p = Piece("Poured_Pot_2x2"); S = "CastSteel"; T = M.Translation((0, 0, 1.75)) @ M.Rotation(math.radians(24), 4, "Y"); n = 10
    c = lambda r, z: [tuple(T @ V((r*math.cos(2*math.pi*(i+.5)/n), r*math.sin(2*math.pi*(i+.5)/n), z))) for i in range(n)]
    R = [c(.45, -.75), c(.72, -.5), c(.80, .45), c(.90, .5), c(.90, .66), c(.72, .66), c(.70, .42)]
    p.poly(R[0][::-1], S); [p.strip(a, b, S) for a, b in zip(R, R[1:])]; p.poly(R[-1], "Glow")
    q = lambda x, y, z: tuple(T @ V((x, y, z))); lip = [q(.70, -.2, .56), q(1.12, -.12, .60), q(1.12, .12, .60), q(.70, .2, .56)]; low = [q(.70, -.26, .40), q(1.12, -.16, .50), q(1.12, .16, .50), q(.70, .26, .40)]; p.strip(low, lip, S); p.poly(low[::-1], S); p.poly(lip, "Glow")
    x, y, z = q(1.10, 0, .60); w = .09; pts = [(x-.05, z), (x+.10, z-.06), (x+.17, z-.35), (x+.19, .0)]
    for (a, za), (b, zb) in zip(pts, pts[1:]): p.strip([(a-w*.6, -w, za), (a+w*.6, -w, za), (a+w*.6, w, za), (a-w*.6, w, za)], [(b-w*.6, -w, zb), (b+w*.6, -w, zb), (b+w*.6, w, zb), (b-w*.6, w, zb)], "Glow")
    for s in (-1, 1): a, b = [(-.70, s*1.0, 0), (.70, s*1.0, 0), (.30, s*1.0, 2.0), (-.30, s*1.0, 2.0)], [(-.70, s*.84, 0), (.70, s*.84, 0), (.30, s*.84, 2.0), (-.30, s*.84, 2.0)]; p.poly(a if s < 0 else a[::-1], S); p.poly(b[::-1] if s < 0 else b, S); p.strip(b, a, S) if s < 0 else p.strip(a, b, S)
    return p
def pour_blank():                                                        # one cast blank, 1.2 m, the shape of its mould, a dead head left on top
    p = Piece("Cast_Blank"); S = "CastSteel"; A = [(-.6, -.2, 0), (.6, -.2, 0), (.6, .2, 0), (-.6, .2, 0)]; B = [(-.53, -.13, .28), (.53, -.13, .28), (.53, .13, .28), (-.53, .13, .28)]; p.strip(A, B, S, uo=(.4, 0)); p.poly(B, S); return p
# ---------------------------------------------------------------- the rebels: BOLTED
def bolt(p, x, y, z, ax="y", r=.022):                                    # a four-sided stud, 6 triangles
    e = .02; a = [(-r, -r), (r, -r), (r, r), (-r, r)]; tip = [(q[0]*.7, q[1]*.7) for q in a]
    f = (lambda q, d: (x+q[0], y-d, z+q[1])) if ax == "y" else (lambda q, d: (x+q[0], y+q[1], z+d)); A, B = [f(q, 0) for q in a], [f(q, e) for q in tip]; p.poly(B, "Tape"); [p.poly((A[i], A[(i+1) % 4], B[(i+1) % 4], B[i]), "Tape") for i in range(4) if i in (0, 1)]
def gusset(p, x, y, z, sx, sz, s=.17):                                   # a corner plate, two bolts
    q = [(x, y, z), (x+sx*s, y, z), (x+sx*s, y, z+sz*.05), (x+sx*.05, y, z+sz*s), (x, y, z+sz*s)]; p.poly(q if sx*sz > 0 else q[::-1], "FrameSteel", (.3, .1)); bolt(p, x+sx*.035, y, z+sz*.12); bolt(p, x+sx*.12, y, z+sz*.03)
def bolt_wall():                                                         # 1 cell, 2 levels: a light welded frame, a sheet below, cloth lashed on above, a brace behind
    p = Piece("Bolted_Wall_1x2"); F = "FrameSteel"; w = .06; e = .5
    for s in (-1, 1): p.box((s*(e-w) if s < 0 else e-w, -w/2, 0), (s*e+w if s < 0 else e, w/2, 1.98), F, skip="z")
    for z in (0, 1.0, 1.92): p.box((-e+w, -w/2, z), (e-w, w/2, z+w), F, skip="xX")
    p.beam((-e+w, .02, .1), (e-w, .02, 1.0), .05, .03, F, skip="zZ"); p.beam((e-w, .02, 1.06), (-e+w, .02, 1.92), .05, .03, F, skip="zZ")
    p.box((-.5, -.055, 0), (.5, -.032, 1.22), "SalvageSheet", skip="", uo=(.5, 0)); X = [-.49, -.26, .02, .27, .49]; Z = [.98, 1.40, 1.94]; g = [[(x+.012*((i+2*j) % 3-1), -.06-(.07*math.sin((i+.5)/5*3.1)*(1 if j == 1 else .55 if j == 0 else 0))-.012*(i % 2), z-(.04+(0, .11, .02, .15, .05)[i] if j == 0 else .05*(i % 2) if j == 2 else 0)) for i, x in enumerate(X)] for j, z in enumerate(Z)]; [p.strip(a, b, "Canvas", close=False, uo=(.4, .1)) for a, b in zip(g, g[1:])]; [p.box((x-.02, -.085, 1.86), (x+.02, .05, 2.0), "Tape", skip="zY") for x in (-.47, .02, .45)]
    p.box((.16, -.10, .30), (.47, -.056, .78), "SalvageSheet", uo=(.2, 1.3)); [bolt(p, x, -.10, z) for x in (.2, .43) for z in (.34, .74)]
    for sx in (-1, 1): gusset(p, sx*e, -.034, 0.02, -sx, 1)
    p.box((-e-.012, -.045, 1.30), (-e+w+.012, .045, 1.52), "Tape"); return p
def bolt_floor():                                                        # 1 cell, 0.08 thick, top at 0: an open frame, three boards that do not match, you see through it
    p = Piece("Bolted_Floor_1x1"); F = "FrameSteel"
    for s in (-1, 1): p.box((min(s*.5, s*.44), -.5, -.08), (max(s*.5, s*.44), .5, -.01), F)
    for s in (-1, 0, 1): y = s*.47; p.box((-.44, y-.03, -.08), (.44, y+.03, -.03), F, skip="xX")
    for y0, y1, a, uo in ((-.49, -.19, .6, (0, 0)), (-.15, .18, -1.1, (1.1, .1)), (.215, .49, .4, (.6, 1.2))): c = (y0+y1)/2; p.box((-.485, y0-c, -.025), (.485, y1-c, 0), "SalvageSheet", 0, M.Rotation(math.radians(a), 4, "Z"), (0, c, 0), uo); [bolt(p, x, c, -.004, "z") for x in (-.45, .45)]
    return p
def bolt_door():                                                         # 1 cell, 2 levels: the same frame, a cloth tied back, the colour of the unit on the jamb, one cold lamp
    p = Piece("Bolted_Doorway_1x2"); F = "FrameSteel"; e = .5; w = .06
    for s in (-1, 1): p.box((min(s*e, s*(e-w)), -w/2, 0), (max(s*e, s*(e-w)), w/2, 2.0), F, skip="z"); gusset(p, s*e, -.034, 1.98, -s, -1, .2)
    p.box((-e+w, -w/2, 1.94), (e-w, w/2, 2.0), F, skip="xX"); p.box((.428, -.045, 1.12), (.512, .045, 1.74), "Band", skip="")
    X = [-.44, -.415, -.39, -.365, -.34, -.32]; D = [.01, .06, .0, .055, .005, .05]; top = [(x, y, 1.93) for x, y in zip(X, D)]; mid = [(-.44+(x+.44)*.55, y*1.2, 1.0) for i, (x, y) in enumerate(zip(X, D))]; low = [(x, y*1.8-.01, .07+.09*((i*2) % 3)/2) for i, (x, y) in enumerate(zip(X, D))]
    for a, b in ((low, mid), (mid, top)): p.strip(a, b, "Canvas", close=False)
    p.box((-.13, -.13, 2.0), (.13, .0, 2.07), F); p.box((-.115, -.125, 1.975), (.115, -.065, 2.0), "Lamp", skip="Z"); return p
def bolt_post():                                                         # 1 cell, 2 levels: a thin post bolted to a foot plate, a band, a wrap of tape, two knee braces to carry a floor
    p = Piece("Bolted_Post_1x2"); F = "FrameSteel"; p.box((-.17, -.17, 0), (.17, .17, .02), F, skip="z"); [bolt(p, x, y, .02, "z", .026) for x in (-.13, .13) for y in (-.13, .13)]; p.box((-.05, -.05, .02), (.05, .05, 1.98), F, skip="zZ")
    for sx, sy in ((1, 0), (-1, 0), (0, 1), (0, -1)): p.beam((sx*.05, sy*.05, 1.51), (sx*.42, sy*.42, 1.94), .045, .035, F, skip="zZ", up=(sy, sx, 0))
    p.box((-.5, -.04, 1.94), (.5, .04, 2.0), F); p.box((-.04, -.5, 1.94), (.04, .5, 2.0), F); p.box((-.06, -.06, 1.02), (.06, .06, 1.20), "Band", skip="zZ"); p.box((-.058, -.058, .55), (.058, .058, .72), "Tape", skip="zZ"); return p
def bolt_stair():                                                        # 1 cell, 1 level down, four steps of 0.25: two channel sides, sheet treads. Top at z 1 on the -y side
    p = Piece("Bolted_Stair_1x1"); F = "FrameSteel"
    for s in (-1, 1): a = [(s*.46, -.5, .72), (s*.46, -.5, .96), (s*.46, .5, .10), (s*.46, .5, 0), (s*.46, .32, 0)]; b = [(s*.40, y, z) for x, y, z in a]; p.poly(a if s > 0 else a[::-1], F); p.poly(b[::-1] if s > 0 else b, F); p.strip(b, a, F) if s > 0 else p.strip(a, b, F)
    for i in range(4): y = -.5+i*.25; z = 1-i*.25-.001; p.box((-.47, y, z-.035), (.47, y+.27, z), "SalvageSheet", uo=(i*.4, i*.3)); [bolt(p, x, y+.13, z-.004, "z") for x in (-.43, .43)]
    return p
# ---------------------------------------------------------------- v03: the rest of the set
def face(p, pts, m, out, uo=(0, 0)):                                     # a face turned so that it looks along `out`
    v = [V(q) for q in pts]; n = V((0, 0, 0))
    for a, b in zip(v, v[1:]+v[:1]): n += a.cross(b)
    if n.length > 1e-6: p.poly(pts if n.dot(V(out)) > 0 else pts[::-1], m, uo)
UP, C_, S_ = (0, 0, 1), "PourConcrete", "CastSteel"
RUN = [(-1, 0), (-.42, 0), (-.34, .05), (-.26, .05), (-.22, -.03), (.22, -.03), (.26, .05), (.34, .05), (.42, 0), (1, 0)]   # the floor seen from its end, with the runner
def skirt(p, runs, T=-.3, RUN=RUN):                                               # the four edges of a 2 x 2 floor; runs = the sides (0 -y, 1 +x, 2 +y, 3 -x) where a runner crosses
    for k in range(4):
        R = M.Rotation(k*math.pi/2, 4, "Z"); g = lambda x, z: tuple(R @ V((x, -1, z))); L = RUN if k in runs else [(-1, 0), (1, 0)]
        for (a, za), (b, zb) in zip(L, L[1:]): face(p, [g(a, T), g(b, T), g(b, zb), g(a, za)], C_, R @ V((0, -1, 0)))
def pour_wall_plain(n=2):                                                # the wall with no mouth, 1 or 2 cells long; one long cast rib, so that it is not a blank sheet
    p = Piece(f"Poured_Wall_Plain_{n}x3"); h = n/2
    for sg in (-1, 1):
        for (y0, z0), (y1, z1) in zip(PROF, PROF[1:]): face(p, [(-h, -sg*y0, z0), (h, -sg*y0, z0), (h, -sg*y1, z1), (-h, -sg*y1, z1)], C_, (0, sg, .01), (.7, 0))
    face(p, [(-h, -.2, 3), (h, -.2, 3), (h, .2, 3), (-h, .2, 3)], C_, UP); w = .16
    A = [(-w, -.50, .25), (w, -.50, .25), (w, -.36, 2.55), (-w, -.36, 2.55)]; B = [(-w*.6, -.56, .25), (w*.6, -.56, .25), (w*.6, -.47, 2.45), (-w*.6, -.47, 2.45)]
    face(p, B, S_, (0, -1, 0)); [face(p, [A[i], A[j], B[j], B[i]], S_, o) for i, j, o in ((0, 1, (0, 0, -1)), (1, 2, (1, 0, 0)), (2, 3, UP), (3, 0, (-1, 0, 0)))]; return p
def pour_corner():                                                       # 1 cell, 3 levels: the wall turns. Walls go on to -x and to +y; the outside is -y and +x. Turned round it is the inner corner too
    p = Piece("Poured_Corner_1x3"); o = lambda d, z: [(-.5, d, z), (-d, d, z), (-d, .5, z)]; i = lambda d, z: [(-.5, -d, z), (d, -d, z), (d, .5, z)]
    for (d0, z0), (d1, z1) in zip(PROF, PROF[1:]):
        for g, s in ((o, 1), (i, -1)):
            a, b = g(d0, z0), g(d1, z1); face(p, [a[0], a[1], b[1], b[0]], C_, (0, -s, .01)); face(p, [a[1], a[2], b[2], b[1]], C_, (s, 0, .01), (1, 0))
    a, b = o(-.2, 3), i(-.2, 3); face(p, [a[0], a[1], b[1], b[0]], C_, UP); face(p, [a[1], a[2], b[2], b[1]], C_, UP); return p
def pour_roof():                                                         # 2 x 2 cells, lies on the wall tops: a thick slab, a groove at each side where two pours meet, a shallow coffer under it that is closed on all sides
    p = Piece("Poured_Roof_2x2"); T = [(-1, .28), (-.86, .42), (.86, .42), (1, .28)]; r = lambda a, z: [(-a, -a, z), (a, -a, z), (a, a, z), (-a, a, z)]
    [face(p, [(a, -1, za), (b, -1, zb), (b, 1, zb), (a, 1, za)], C_, UP) for (a, za), (b, zb) in zip(T, T[1:])]
    for A, B in ((r(1, 0), r(.8, 0)), (r(.8, 0), r(.62, .14))): [face(p, [A[k], A[(k+1) % 4], B[(k+1) % 4], B[k]], C_, (0, 0, -1)) for k in range(4)]
    face(p, r(.62, .14), C_, (0, 0, -1))
    for y in (-1, 1): face(p, [(-1, y, 0), (1, y, 0)]+[(a, y, z) for a, z in T[::-1]], C_, (0, y, 0))
    for x in (-1, 1): face(p, [(x, -1, 0), (x, 1, 0), (x, 1, .28), (x, -1, .28)], C_, (x, 0, 0))
    return p
def pour_floor_plain(): p = Piece("Poured_Floor_Plain_2x2"); face(p, [(-1, -1, 0), (1, -1, 0), (1, 1, 0), (-1, 1, 0)], C_, UP); skirt(p, ()); return p
LID = [(-1, 0), (-.42, 0), (-.34, .05), (.34, .05), (.42, 0), (1, 0)]
def pour_floor_cover():                                                  # 2 x 2: the runner goes on under a cast lid with slots, so that he can walk across it. For doorways
    p = Piece("Poured_Floor_Cover_2x2"); [face(p, [(a, -1, za), (b, -1, zb), (b, 1, zb), (a, 1, za)], S_ if abs(a+b) < 1 else C_, UP) for (a, za), (b, zb) in zip(LID, LID[1:])]
    [face(p, [(-.2, y-.035, .053), (.2, y-.035, .053), (.2, y+.035, .053), (-.2, y+.035, .053)], "Glow", UP) for y in (-.8, -.4, 0, .4, .8)]; skirt(p, (0, 2), RUN=LID); return p
def pour_floor_turn():                                                   # 2 x 2: the runner comes in at -y and leaves at +x
    p = Piece("Poured_Floor_Turn_2x2"); L = RUN[1:-1]; g = lambda s, z: [(s, -1, z), (s, -s, z), (1, -s, z)]
    for (a, za), (b, zb) in zip(L, L[1:]): A, B = g(a, za), g(b, zb); m = "Glow" if a == -.22 else S_; face(p, [A[0], A[1], B[1], B[0]], m, UP); face(p, [A[1], A[2], B[2], B[1]], m, UP)
    r = .42
    for q in ([(-1, -1), (-r, -1), (-r, r), (-1, 1)], [(-r, r), (1, r), (1, 1), (-1, 1)], [(r, -1), (1, -1), (1, -r), (r, -r)]): face(p, [(*a, 0) for a in q], C_, UP)
    skirt(p, (0, 1)); return p
def pour_mould():                                                        # 2 x 2: the runner comes in at -y and fills a mould in the floor
    p = Piece("Poured_Mould_2x2"); O = lambda d, z: [(.22+d, -1, z), (.22+d, -.72-d*.4, z), (.62+d, -.5-d, z), (.62+d, .62+d, z), (-.62-d, .62+d, z), (-.62-d, -.5-d, z), (-.22-d, -.72-d*.4, z), (-.22-d, -1, z)]
    L = [O(.2, 0), O(.12, .05), O(.04, .05), O(0, -.03)]; Q = [(1, -1, 0), (1, -.8, 0), (1, -.7, 0), (1, 1, 0), (-1, 1, 0), (-1, -.7, 0), (-1, -.8, 0), (-1, -1, 0)]
    for A, B, m in [(Q, L[0], C_)]+[(a, b, S_) for a, b in zip(L, L[1:])]: [face(p, [A[i], A[i+1], B[i+1], B[i]], m, UP) for i in range(7)]
    G = L[-1]; face(p, [G[0], G[1], G[6], G[7]], "Glow", UP); face(p, [G[1], G[2], G[5], G[6]], "Glow", UP); face(p, [G[2], G[3], G[4], G[5]], "Glow", UP); skirt(p, (0,)); return p
def pour_ramp():                                                         # 2 x 2 cells, up 1 level to +y, a low cast kerb on each side
    p = Piece("Poured_Ramp_2x2"); k = .16; w = .74; face(p, [(-w, -1, 0), (w, -1, 0), (w, 1, 1), (-w, 1, 1)], C_, UP)
    for s in (-1, 1): face(p, [(s*1, -1, 0), (s*1, 1, 0), (s*1, 1, 1+k), (s*1, -1, k)], C_, (s, 0, 0)); face(p, [(s*w, -1, k), (s*1, -1, k), (s*1, 1, 1+k), (s*w, 1, 1+k)], S_, UP); face(p, [(s*w, -1, 0), (s*w, 1, 1), (s*w, 1, 1+k), (s*w, -1, k)], S_, (-s, 0, 0)); face(p, [(s*w, -1, 0), (s*1, -1, 0), (s*1, -1, k), (s*w, -1, k)], S_, (0, -1, 0)); face(p, [(s*w, 1, 1), (s*1, 1, 1), (s*1, 1, 1+k), (s*w, 1, 1+k)], S_, (0, 1, 0))
    face(p, [(-1, 1, 0), (1, 1, 0), (1, 1, 1), (-1, 1, 1)], C_, (0, 1, 0)); return p
def pour_intake():                                                       # 2 x 4 cells: the scrap goes in here. A shoulder with an archway through it, 2 m wide and 2.4 m clear, at the high end, and a cast trough on it, from level 4 at -y down to level 3 at +y
    p = Piece("Poured_Intake_2x4"); W_ = [(-1.8, 0), (-1.8, 2.4), (-1.5, 2.65), (-.1, 2.65), (.2, 2.4), (.2, 0)]; h = lambda y: 3.5-.25*y; X = lambda z: 1.0-.05*z; E = [(-2, h(-2)), (2, h(2))]
    for s in (-1, 1):
        a = [(s*X(0), y, 0) for y, z in E]; b = [(s*X(z), y, z) for y, z in E]; c = [(s*(X(z)-.16), y, z+.0) for y, z in E]; d = [(s*(X(z)-.36), y, z-.5) for y, z in E]
        w = [(s*X(z), y, z) for y, z in W_]; m0, m1 = (s*X(h(-1.5)), -1.5, h(-1.5)), (s*X(h(-.1)), -.1, h(-.1))
        [face(p, q, C_, (s, 0, 0)) for q in ([a[0], w[0], w[1], b[0]], [w[1], w[2], m0, b[0]], [w[2], w[3], m1, m0], [w[3], w[4], b[1], m1], [w[5], a[1], b[1], w[4]])]; face(p, [b[0], b[1], c[1], c[0]], S_, UP); face(p, [c[0], c[1], d[1], d[0]], S_, (-s, 0, 1))
    [face(p, [(-X(z0), y0, z0), (X(z0), y0, z0), (X(z1), y1, z1), (-X(z1), y1, z1)], C_, (0, -(y0+y1)-1.6, -1 if z1+z0 > 3 else 0)) for (y0, z0), (y1, z1) in zip(W_, W_[1:])]
    e = lambda s, k: (s*(X(E[k][1])-.36), E[k][0], E[k][1]-.5); face(p, [e(-1, 0), e(1, 0), e(1, 1), e(-1, 1)], S_, UP)
    for k, o in ((0, -1), (1, 1)): y, z = E[k]; x = X(z); face(p, [(-1, y, 0), (1, y, 0), (x, y, z-.5), (-x, y, z-.5)], C_, (0, o, 0)); [face(p, [(s*x, y, z-.5), (s*x, y, z), (s*(x-.16), y, z), (s*(x-.36), y, z-.5)], S_, (0, o, 0)) for s in (-1, 1)]
    return p
def pour_heart():                                                        # 6 x 6 cells, 7 levels: the melt. One great vessel, tall narrow slits on three sides, the tap at the foot of -y
    p = Piece("Poured_Heart_6x7"); L = [(3.0, 1.1, 0, C_), (3.0, 1.1, .7, C_), (2.58, .95, 1.3, S_), (2.34, .86, 4.2, S_), (2.64, .95, 4.6, S_), (2.64, .95, 5.3, S_), (1.7, .65, 6.4, S_), (1.7, .65, 7.0, S_), (1.3, .5, 7.0, S_), (1.2, .45, 6.3, S_)]
    for a, b in zip(L, L[1:]): p.strip(sq(*a[:3]), sq(*b[:3]), a[3], uo=(1, 0))
    p.poly(sq(1.2, .45, 6.3), "Glow"); fy = lambda z: -(2.58-.24*(z-1.3)/2.9)
    def slit(R, x, z0, z1, w, d=.16, foot=None, g=.02, bk=.45):
        f = lambda a, y, z: tuple(R @ V((a, y, z))); W = w+.13; Z0, Z1 = z0-.13 if foot is None else foot, z1+.13; y0 = min(fy(z0), fy(z1)) if foot is None else foot_y; o = R @ V((0, -1, 0))
        A = [f(x-W, y0-d, Z0), f(x+W, y0-d, Z0), f(x+W, y0-d, Z1), f(x-W, y0-d, Z1)]; B = [f(x-w, y0-d, z0), f(x+w, y0-d, z0), f(x+w, y0-d, z1), f(x-w, y0-d, z1)]; G = [f(x-w, y0+g, z0), f(x+w, y0+g, z0), f(x+w, y0+g, z1), f(x-w, y0+g, z1)]; K = [f(x-W, y0+bk, Z0), f(x+W, y0+bk, Z0), f(x+W, y0+bk, Z1), f(x-W, y0+bk, Z1)]
        [face(p, [A[i], A[(i+1) % 4], B[(i+1) % 4], B[i]], S_, o) for i in range(4)]; p.strip(B, G, S_); p.strip(K, A, S_); face(p, G, "Glow", o)
    foot_y = -3.03
    for t in (1, 2, 3): [slit(M.Rotation(t*math.pi/2, 4, "Z"), x, 1.75, 3.7, .11) for x in ((-.95, 0, .95) if t < 3 else (-1.3, 1.3))]
    slit(M.Rotation(3*math.pi/2, 4, "Z"), 0, 2.5, 3.95, .74, -.03, 2.3, .75, .9)   # the feeding mouth, level with the end of the intake
    I = M.Identity(4); slit(I, 0, 2.0, 3.8, .17); slit(I, 0, .12, 1.15, .62, .2, .02); return p
def pour_block():                                                        # 2 x 2 cells, 1 level: the solid mass that carries ramps and floors upward
    p = Piece("Poured_Block_2x1"); face(p, [(-1, -1, 1), (1, -1, 1), (1, 1, 1), (-1, 1, 1)], C_, UP)
    for k in range(4): R = M.Rotation(k*math.pi/2, 4, "Z"); face(p, [tuple(R @ V(q)) for q in ((-1, -1, 0), (1, -1, 0), (1, -1, 1), (-1, -1, 1))], C_, R @ V((0, -1, 0)))
    return p
def pour_press():                                                        # 4 x 2 cells, 5 levels: where parts are joined. Two cast legs, a head, a ram that hangs from it, hot work on the block
    p = Piece("Poured_Press_4x5"); S = S_
    for s in (-1, 1):
        q = lambda x, y, z: (s*x, y, z); a = [q(1.05, -.8, 0), q(2.0, -.8, 0), q(2.0, .8, 0), q(1.05, .8, 0)]; b = [q(1.05, -.55, 3.5), q(1.7, -.55, 3.5), q(1.7, .55, 3.5), q(1.05, .55, 3.5)]; p.strip(a, b, S) if s > 0 else p.strip([a[i] for i in (1, 0, 3, 2)], [b[i] for i in (1, 0, 3, 2)], S)
    p.box((-1.85, -.75, 3.4), (1.85, .75, 5.0), S, .28); p.box((-.8, -.5, 1.75), (.8, .5, 3.6), S, .12); p.box((-.62, -.4, 1.45), (.62, .4, 1.8), S, .08); p.box((-.9, -.62, -.02), (.9, .62, .78), S, .1); p.box((-.55, -.16, .78), (.55, .16, 1.0), "Glow", 0, skip="z"); return p
def pour_split():                                                        # 2 x 2: one runner comes in at -y and leaves at -x and at +x. Turned round it is a branch off a straight run
    p = Piece("Poured_Floor_Split_2x2"); L = RUN[5:-1]; r_ = .42
    for (a, za), (b, zb) in zip(L, L[1:]):
        face(p, [(-1, a, za), (1, a, za), (1, b, zb), (-1, b, zb)], S_, UP)
        for s in (-1, 1): g = lambda d, z: [(s*d, -1, z), (s*d, -d, z), (s*1, -d, z)]; A, B = g(a, za), g(b, zb); face(p, [A[0], A[1], B[1], B[0]], S_, UP); face(p, [A[1], A[2], B[2], B[1]], S_, UP)
    face(p, [(-1, -.22, -.03), (1, -.22, -.03), (1, .22, -.03), (-1, .22, -.03)], "Glow", UP); face(p, [(-.22, -1, -.03), (.22, -1, -.03), (.22, -.22, -.03), (-.22, -.22, -.03)], "Glow", UP)
    face(p, [(-1, r_, 0), (1, r_, 0), (1, 1, 0), (-1, 1, 0)], C_, UP); [face(p, [(s*r_, -1, 0), (s*1, -1, 0), (s*1, -r_, 0), (s*r_, -r_, 0)], C_, UP) for s in (-1, 1)]; skirt(p, (0, 1, 3)); return p
def pour_tee():                                                          # 1 cell, 3 levels: a straight wall along x, outside at -y, and a wall that leaves it to +y
    p = Piece("Poured_Wall_Tee_1x3"); i = lambda s, d, z: [(s*.5, -d, z), (-s*d, -d, z), (-s*d, .5, z)]
    for (d0, z0), (d1, z1) in zip(PROF, PROF[1:]):
        face(p, [(-.5, d0, z0), (.5, d0, z0), (.5, d1, z1), (-.5, d1, z1)], C_, (0, -1, .01))
        for s in (-1, 1):
            a, b = i(s, d0, z0), i(s, d1, z1); d0 > -.5 and face(p, [a[0], a[1], b[1], b[0]], C_, (0, 1, .01)); d0 > -.5 and face(p, [a[1], a[2], b[2], b[1]], C_, (s, 0, .01), (1, 0))
            if d0 == -.5: face(p, [a[0], b[0], b[1], b[2]] if d1 < -.5 else [b[0], b[1], b[2], a[0]], C_, (s, 1, .01)) if d1 != d0 else None
    face(p, [(-.5, -.2, 3), (.5, -.2, 3), (.5, .2, 3), (-.5, .2, 3)], C_, UP); face(p, [(-.2, .2, 3), (.2, .2, 3), (.2, .5, 3), (-.2, .5, 3)], C_, UP); return p
EDGE = [(-.50, .0), (-.66, -.10), (-.66, .46), (-.54, .74), (-.24, .74), (-.06, .42)]   # the lip of a roof from below to the inside: it hangs over the slab's end and stands up as a kerb
def pour_edge():                                                         # 2 cells long, lies on the outer cells of a roof (same level as the slab)
    p = Piece("Poured_Roof_Edge_2x1"); [face(p, [(-1, y0, z0), (1, y0, z0), (1, y1, z1), (-1, y1, z1)], S_ if k == 1 else C_, o) for k, ((y0, z0), (y1, z1), o) in enumerate(zip(EDGE, EDGE[1:], ((0, 0, -1), (0, -1, 0), (0, -1, 1), UP, (0, 1, 1))))]
    [face(p, [(x, y, z) for y, z in EDGE]+[(x, -.50, .42)], C_, (x, 0, 0)) for x in (-1, 1)]; return p
def pour_edge_corner():                                                  # 1 cell: the lip turns. Edges go on to -x and to +y; the outside is -y and +x
    p = Piece("Poured_Roof_Edge_Corner_1x1"); g = lambda d, z: [(-.5, d, z), (-d, d, z), (-d, .5, z)]
    for k, ((d0, z0), (d1, z1)) in enumerate(zip(EDGE, EDGE[1:])):
        a, b = g(d0, z0), g(d1, z1); o = ((0, 0, -1), (0, -1, 0), (0, -1, 1), UP, (0, 1, 1))[k]; m = S_ if k == 1 else C_; face(p, [a[0], a[1], b[1], b[0]], m, o); face(p, [a[1], a[2], b[2], b[1]], m, (-o[1], 0, o[2]), (1, 0))
    face(p, [(-.5, y, z) for y, z in EDGE]+[(-.5, -.50, .42)], C_, (-1, 0, 0)); face(p, [(-y, .5, z) for y, z in EDGE]+[(.50, .5, .42)], C_, (0, 1, 0)); return p
def pour_pier3():                                                        # 1 cell, 3 levels: the pier that stands under a roof, a wide head to carry it; it stays inside its cell
    p = Piece("Poured_Pier_1x3"); L = [(.50, .12, 0), (.50, .12, .35), (.36, .10, .65), (.33, .10, 2.4), (.50, .12, 2.8), (.50, .12, 3.0)]
    for a, b in zip(L, L[1:]): p.strip(sq(*a), sq(*b), S_, uo=(1, 0))
    p.poly(sq(*L[-1]), S_); return p
def pour_flue():                                                         # 2 x 3 cells, in the air from level 4 to 6: the duct from the heart's shoulder (-y) up into the stack (+y). Both ends run into their neighbour
    p = Piece("Poured_Flue_2x3"); w = .46; ax = [(-1.05, 4.62, 5.28), (-.45, 4.70, 5.42), (.75, 5.05, 5.85), (1.25, 5.12, 5.92)]; o = lambda y, a, b, e=0: [(-w-e, y, a-e), (w+e, y, a-e), (w+e, y, b-.2+e), (w-.2+e, y, b+e), (-w+.2-e, y, b+e), (-w-e, y, b-.2+e)]
    R = [o(*q) for q in ax]; [p.strip(a[::-1], b[::-1], S_, uo=(k, 0)) for k, (a, b) in enumerate(zip(R, R[1:]))]
    at = lambda y: next((a0+(a1-a0)*(y-y0)/(y1-y0), b0+(b1-b0)*(y-y0)/(y1-y0)) for (y0, a0, b0), (y1, a1, b1) in zip(ax, ax[1:]) if y0 <= y <= y1)
    for y0, y1, e in ((-1.0, -.66, .14), (.06, .24, .07), (.80, 1.08, .12)): A, B, C, D = o(y0, *at(y0)), o(y0, *at(y0), e), o(y1, *at(y1), e), o(y1, *at(y1)); [p.strip(a[::-1], b[::-1], S_) for a, b in ((A, B), (B, C), (C, D))]
    return p
def rails(p, z, x0=-.5, x1=.5, w=.06): [p.box((x0+w, -w/2, a), (x1-w, w/2, a+w), "FrameSteel", skip="xX") for a in z]
def bolt_window():                                                       # 1 cell, 2 levels: sheet to the chest, a gap to look and shoot through, a board propped open over it
    p = Piece("Bolted_Window_1x2"); F = "FrameSteel"; w = .06
    for s in (-1, 1): p.box((min(s*.5, s*.44), -w/2, 0), (max(s*.5, s*.44), w/2, 1.98), F, skip="z"); gusset(p, s*.5, -.034, .02, -s, 1)
    rails(p, (0, .98, 1.56, 1.92)); p.box((-.5, -.055, 0), (.5, -.032, 1.03), "SalvageSheet", uo=(.9, .7)); p.box((-.47, -.055, 1.60), (.47, -.032, 1.95), "SalvageSheet", uo=(.2, .2)); [bolt(p, x, -.055, z) for x in (-.42, .42) for z in (.98, 1.65)]
    p.box((-.42, -.012, -.52), (.42, .012, 0), "SalvageSheet", 0, M.Rotation(math.radians(-58), 4, "X"), (0, -.06, 1.62), (.5, 1.1)); p.beam((.34, -.04, 1.08), (.34, -.40, 1.40), .03, .03, F, skip="zZ"); p.box((-.46, -.12, 1.0), (.46, -.02, 1.09), "Canvas", .02); return p
def bolt_corner():                                                       # 1 cell, 2 levels: a post in the middle, half a wall to -x and half a wall to +y; the outside is -y and +x
    p = Piece("Bolted_Corner_1x2"); F = "FrameSteel"; w = .06; p.box((-.06, -.06, 0), (.06, .06, 2.0), F, skip="z")
    for t in (0, 1):
        R = M.Rotation(t*math.pi/2, 4, "Z") @ M.Scale(-1 if t else 1, 4, (1, 0, 0)); k = len(p.f); v0 = len(p.v)
        p.box((-.5, -w/2, 0), (-.44, w/2, 1.98), F, skip="z"); [p.box((-.44, -w/2, z), (-.06, w/2, z+w), F, skip="xX") for z in (0, 1.0, 1.92)]; p.box((-.5, -.055, 0), (.055 if not t else -.03, -.032, 1.3+.15*t), "SalvageSheet", uo=(.3+t, .4)); p.box((-.48, -.05, 1.25), (.05 if not t else -.03, -.035, 1.93), "Canvas", uo=(.2+t*.6, 0)); [bolt(p, x, -.055, z) for x in (-.40, -.10) for z in (.14, 1.2)]
        for i in range(v0, len(p.v)): p.v[i] = tuple(R @ V(p.v[i]))
        if t: p.f[k:] = [f[::-1] for f in p.f[k:]]
    p.box((-.08, -.08, .9), (.08, .08, 1.12), "Tape", skip="zZ"); return p
def bolt_roof():                                                         # 1 cell: one bent sheet that laps over the next one (to -y), cloth tarred on, a bar lashed across to hold it down in the wind
    p = Piece("Bolted_Roof_1x1"); F = "FrameSteel"; [p.box((-.5, y-.03, 0), (.5, y+.03, .06), F) for y in (-.44, .44)]
    R = M.Rotation(math.radians(3.2), 4, "X"); p.box((-.51, -.58, -.012), (.51, .52, .012), "SalvageSheet", 0, R, (0, 0, .10), (.1, 0)); p.box((-.30, -.56, .012), (.46, .30, .022), "Canvas", 0, R, (0, 0, .10), (.4, .3)); p.beam((-.5, -.12, .125), (.5, -.05, .125), .05, .04, F); [p.box((x-.03, -.14, .05), (x+.03, -.02, .16), "Tape", skip="z") for x in (-.36, .36)]; [bolt(p, x, y, .11+y*.056, "z") for x in (-.46, .46) for y in (-.44, .42)]; return p
def bolt_low():                                                          # 1 cell, 1 level: a breastwork to kneel behind
    p = Piece("Bolted_Low_Wall_1x1"); F = "FrameSteel"; w = .06
    for s in (-1, 1): p.box((min(s*.5, s*.44), -w/2, 0), (max(s*.5, s*.44), w/2, .98), F, skip="z"); gusset(p, s*.5, -.034, .02, -s, 1); p.beam((s*.42, .02, .8), (s*.42, .44, .0), .05, .04, F, skip="zZ")
    rails(p, (.04, .92)); p.box((-.48, -.055, .06), (.2, -.032, .94), "SalvageSheet", uo=(1.2, .3)); p.box((.02, -.085, .12), (.48, -.056, .93), "SalvageSheet", uo=(.4, 1.1)); [bolt(p, x, -.085, z) for x in (.08, .42) for z in (.18, .78)]; p.box((-.5, -.12, .90), (.5, .08, 1.0), "Canvas", .03); return p
ALL = [f() for f in (pour_wall, pour_floor, pour_door, pour_pier, bolt_wall, bolt_floor, bolt_door, bolt_post, pour_stack, pour_pot, pour_blank, bolt_stair, pour_wall_plain, lambda: pour_wall_plain(1), pour_corner, pour_roof, pour_floor_plain, pour_floor_turn, pour_mould, pour_ramp, pour_intake, pour_heart, pour_press, bolt_window, bolt_corner, bolt_roof, bolt_low, pour_block, pour_floor_cover, pour_split, pour_tee, pour_edge, pour_edge_corner, pour_pier3, pour_flue)]
def uvs(p, i):                                                           # each face flat on its main side, in metres, so the size of a pixel never changes
    f = [V(p.v[k]) for k in p.f[i]]; n = V((0, 0, 0))
    for a, b in zip(f, f[1:]+f[:1]): n += a.cross(b)
    n = [abs(q) for q in n]; k = max(range(3), key=lambda a: n[a]+(.001 if a == 2 else 0)); A = {0: (1, 2), 1: (0, 2), 2: (0, 1)}[k]; T = TILE[p.m[i]]; o = p.uo[i]
    if p.m[i] == "FrameSteel" and k != 2: pass
    return [((q[A[0]]+o[0])/T[0], (q[A[1]]+o[1])/T[1]) for q in f]
