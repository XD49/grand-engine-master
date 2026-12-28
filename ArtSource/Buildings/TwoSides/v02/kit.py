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
        A = [(-.62, -1.36, 1.5), (.62, -1.36, 1.5), (.62, -1.34, 2.3), (-.62, -1.34, 2.3)]; B = [(-.44, -1.36, 1.68), (.44, -1.36, 1.68), (.44, -1.34, 2.12), (-.44, -1.34, 2.12)]; D = [(x, -1.2, z) for x, y, z in B]; E = [(x, -1.24, z) for x, y, z in A]
        p.strip([f(*q) for q in A], [f(*q) for q in B], S); p.strip([f(*q) for q in E], [f(*q) for q in A], S); p.strip([f(*q) for q in B], [f(*q) for q in D], S); p.poly([f(*q) for q in D], "Glow")
    return p
def pour_pot():                                                          # 2 x 2 cells: a melt pot in its cradle, tipped to +x, a lip, and the metal running out of it
    p = Piece("Poured_Pot_2x2"); S = "CastSteel"; T = M.Translation((-.25, 0, 1.75)) @ M.Rotation(math.radians(24), 4, "Y"); n = 10
    c = lambda r, z: [tuple(T @ V((r*math.cos(2*math.pi*(i+.5)/n), r*math.sin(2*math.pi*(i+.5)/n), z))) for i in range(n)]
    R = [c(.45, -.75), c(.72, -.5), c(.80, .45), c(.90, .5), c(.90, .66), c(.72, .66), c(.70, .42)]
    p.poly(R[0][::-1], S); [p.strip(a, b, S) for a, b in zip(R, R[1:])]; p.poly(R[-1], "Glow")
    q = lambda x, y, z: tuple(T @ V((x, y, z))); lip = [q(.70, -.2, .56), q(1.12, -.12, .60), q(1.12, .12, .60), q(.70, .2, .56)]; low = [q(.70, -.26, .40), q(1.12, -.16, .50), q(1.12, .16, .50), q(.70, .26, .40)]; p.strip(low, lip, S); p.poly(low[::-1], S); p.poly(lip, "Glow")
    x, y, z = q(1.10, 0, .60); w = .09; pts = [(x-.05, z), (x+.10, z-.06), (x+.17, z-.35), (x+.19, .0)]
    for (a, za), (b, zb) in zip(pts, pts[1:]): p.strip([(a-w*.6, -w, za), (a+w*.6, -w, za), (a+w*.6, w, za), (a-w*.6, w, za)], [(b-w*.6, -w, zb), (b+w*.6, -w, zb), (b+w*.6, w, zb), (b-w*.6, w, zb)], "Glow")
    for s in (-1, 1): a, b = [(-.95, s*1.0, 0), (.45, s*1.0, 0), (.05, s*1.0, 2.0), (-.55, s*1.0, 2.0)], [(-.95, s*.84, 0), (.45, s*.84, 0), (.05, s*.84, 2.0), (-.55, s*.84, 2.0)]; p.poly(a if s < 0 else a[::-1], S); p.poly(b[::-1] if s < 0 else b, S); p.strip(b, a, S) if s < 0 else p.strip(a, b, S)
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
    for z in (.04, 1.0, 1.92): p.box((-e+w, -w/2, z), (e-w, w/2, z+w), F, skip="xX")
    p.beam((-e+w, .02, .1), (e-w, .02, 1.0), .05, .03, F, skip="zZ"); p.beam((e-w, .02, 1.06), (-e+w, .02, 1.92), .05, .03, F, skip="zZ")
    p.box((-.47, -.055, .06), (.40, -.032, 1.22), "SalvageSheet", skip="", uo=(.5, 0)); X = [-.49, -.26, .02, .27, .49]; Z = [.98, 1.40, 1.94]; g = [[(x+.012*((i+2*j) % 3-1), -.06-(.07*math.sin((i+.5)/5*3.1)*(1 if j == 1 else .55 if j == 0 else 0))-.012*(i % 2), z-(.04+(0, .11, .02, .15, .05)[i] if j == 0 else .05*(i % 2) if j == 2 else 0)) for i, x in enumerate(X)] for j, z in enumerate(Z)]; [p.strip(a, b, "Canvas", close=False, uo=(.4, .1)) for a, b in zip(g, g[1:])]; [p.box((x-.02, -.085, 1.86), (x+.02, .05, 2.0), "Tape", skip="zY") for x in (-.47, .02, .45)]
    p.box((.16, -.10, .30), (.47, -.056, .78), "SalvageSheet", uo=(.2, 1.3)); [bolt(p, x, -.10, z) for x in (.2, .43) for z in (.34, .74)]
    for sx in (-1, 1): gusset(p, sx*e, -.034, 0.02, -sx, 1)
    p.box((-e-.012, -.045, 1.30), (-e+w+.012, .045, 1.52), "Tape"); return p
def bolt_floor():                                                        # 1 cell, 0.08 thick, top at 0: an open frame, three boards that do not match, you see through it
    p = Piece("Bolted_Floor_1x1"); F = "FrameSteel"
    for s in (-1, 1): p.box((min(s*.5, s*.44), -.5, -.08), (max(s*.5, s*.44), .5, -.01), F)
    for s in (-1, 0, 1): y = s*.47; p.box((-.44, y-.03, -.08), (.44, y+.03, -.03), F, skip="xX")
    for y0, y1, a, uo in ((-.49, -.19, .6, (0, 0)), (-.15, .18, -1.1, (1.1, .1)), (.215, .49, .4, (.6, 1.2))): c = (y0+y1)/2; p.box((-.485, y0-c, -.025), (.485, y1-c, 0), "SalvageSheet", 0, M.Rotation(math.radians(a), 4, "Z"), (0, c, 0), uo); [bolt(p, x, c, -.004, "z") for x in (-.45, .45)]
    return p
def bolt_door():                                                         # 1 cell, 2 levels: the same frame, a cloth half drawn, the colour of the unit over it, one cold lamp
    p = Piece("Bolted_Doorway_1x2"); F = "FrameSteel"; e = .5; w = .06
    for s in (-1, 1): p.box((min(s*e, s*(e-w)), -w/2, 0), (max(s*e, s*(e-w)), w/2, 2.0), F, skip="z"); gusset(p, s*e, -.034, 1.98, -s, -1, .2)
    p.box((-e+w, -w/2, 1.94), (e-w, w/2, 2.0), F, skip="xX"); p.box((-.30, -.055, 1.80), (.30, -.033, 1.97), "Band", 0, M.Rotation(.02, 4, "Y"))
    X = [-.44, -.36, -.29, -.20, -.13, -.05]; D = [.01, .06, .0, .055, .005, .05]; top = [(x, y, 1.93) for x, y in zip(X, D)]; mid = [(x*1.0+.03*i/5, y*1.4, 1.0) for i, (x, y) in enumerate(zip(X, D))]; low = [(x-.10*i/5, y*1.8-.01, .07+.09*((i*2) % 3)/2) for i, (x, y) in enumerate(zip(X, D))]
    for a, b in ((low, mid), (mid, top)): p.strip(a, b, "Canvas", close=False)
    p.box((-.13, -.13, 2.0), (.13, .0, 2.07), F); p.box((-.115, -.125, 1.975), (.115, -.065, 2.0), "Lamp", skip="Z"); return p
def bolt_post():                                                         # 1 cell, 2 levels: a thin post bolted to a foot plate, a band, a wrap of tape, two knee braces to carry a floor
    p = Piece("Bolted_Post_1x2"); F = "FrameSteel"; p.box((-.17, -.17, 0), (.17, .17, .02), F, skip="z"); [bolt(p, x, y, .02, "z", .026) for x in (-.13, .13) for y in (-.13, .13)]; p.box((-.05, -.05, .02), (.05, .05, 1.92), F, skip="zZ")
    for sx, sy in ((1, 0), (-1, 0), (0, 1), (0, -1)): p.beam((sx*.05, sy*.05, 1.45), (sx*.42, sy*.42, 1.88), .045, .035, F, skip="zZ", up=(sy, sx, 0))
    p.box((-.5, -.04, 1.86), (.5, .04, 1.92), F); p.box((-.04, -.5, 1.86), (.04, .5, 1.92), F); p.box((-.06, -.06, 1.02), (.06, .06, 1.20), "Band", skip="zZ"); p.box((-.058, -.058, .55), (.058, .058, .72), "Tape", skip="zZ"); return p
def bolt_stair():                                                        # 1 cell, 1 level down, four steps of 0.25: two channel sides, sheet treads. Top at z 1 on the -y side
    p = Piece("Bolted_Stair_1x1"); F = "FrameSteel"
    for s in (-1, 1): a = [(s*.46, -.5, .72), (s*.46, -.5, .96), (s*.46, .5, .10), (s*.46, .5, 0), (s*.46, .32, 0)]; b = [(s*.40, y, z) for x, y, z in a]; p.poly(a if s > 0 else a[::-1], F); p.poly(b[::-1] if s > 0 else b, F); p.strip(b, a, F) if s > 0 else p.strip(a, b, F)
    for i in range(4): y = -.5+i*.25; z = 1-i*.25-.001; p.box((-.47, y, z-.035), (.47, y+.27, z), "SalvageSheet", uo=(i*.4, i*.3)); [bolt(p, x, y+.13, z-.004, "z") for x in (-.43, .43)]
    return p
ALL = [f() for f in (pour_wall, pour_floor, pour_door, pour_pier, bolt_wall, bolt_floor, bolt_door, bolt_post, pour_stack, pour_pot, pour_blank, bolt_stair)]
def uvs(p, i):                                                           # each face flat on its main side, in metres, so the size of a pixel never changes
    f = [V(p.v[k]) for k in p.f[i]]; n = V((0, 0, 0))
    for a, b in zip(f, f[1:]+f[:1]): n += a.cross(b)
    n = [abs(q) for q in n]; k = max(range(3), key=lambda a: n[a]+(.001 if a == 2 else 0)); A = {0: (1, 2), 1: (0, 2), 2: (0, 1)}[k]; T = TILE[p.m[i]]; o = p.uo[i]
    if p.m[i] == "FrameSteel" and k != 2: pass
    return [((q[A[0]]+o[0])/T[0], (q[A[1]]+o[1])/T[1]) for q in f]
