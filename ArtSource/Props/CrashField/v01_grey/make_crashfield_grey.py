# ART-CRASH-1: grey-box crash-field props (stage 0). Run:
#   blender -b --factory-startup -P make_crashfield_grey.py
# Metres, +Z up, front of every prop faces -Y, origin = ground contact centre.
import bpy, bmesh, os, math, json
from math import sin, cos, pi, radians
from mathutils import Vector as V, Matrix as M
OUT = os.path.dirname(os.path.abspath(__file__))

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
sc.unit_settings.system = 'METRIC'
mat = bpy.data.materials.new("CF_Grey"); mat.use_nodes = True
b = mat.node_tree.nodes["Principled BSDF"]
b.inputs["Base Color"].default_value = (.27, .27, .27, 1); b.inputs["Roughness"].default_value = .85
mat.diffuse_color = (.27, .27, .27, 1)

class B:
    """One mesh being built out of closed shells."""
    def __init__(s): s.bm = bmesh.new(); s.x = M.Identity(4)
    def v(s, p): return s.bm.verts.new(s.x @ V(p))
    def rings(s, rings, cap0=True, cap1=True, loop=False):
        R = [[s.v(p) for p in r] for r in rings]; n = len(R[0])
        pairs = list(zip(R, R[1:])) + ([(R[-1], R[0])] if loop else [])
        for a, c in pairs:
            for i in range(n):
                j = (i+1) % n
                s.bm.faces.new((a[i], a[j], c[j], c[i]))
        if cap0 and not loop: s.bm.faces.new(R[0][::-1])
        if cap1 and not loop: s.bm.faces.new(R[-1])
        return R
    def box(s, c, d, rot=None, ch=0.0):
        """box centre c, size d; ch = one-face bevel on the 4 local-Z edges"""
        o = s.x
        s.x = o @ M.Translation(V(c)) @ (rot.to_4x4() if rot else M.Identity(4))
        s.rings([rect(d[0], d[1], z, ch) for z in (-d[2]/2, d[2]/2)])
        s.x = o
    def tube(s, pts, rad, up=(0, 0, 1), n=6, cap0=True, cap1=True, ph=.5):
        """pts path, rad list of (across, along-up) half sizes"""
        P = [V(p) for p in pts]; up = V(up); rr = []; u = None
        for i, p in enumerate(P):
            t = (P[min(i+1, len(P)-1)] - P[max(i-1, 0)]).normalized()
            u = (t.cross(up) if u is None else u - t*u.dot(t)).normalized(); w = u.cross(t).normalized()
            a, c = rad[i] if isinstance(rad[i], tuple) else (rad[i], rad[i])
            k = 1/cos(pi/n) if ph else 1
            rr.append([p + u*cos(2*pi*(j+ph)/n)*a*k + w*sin(2*pi*(j+ph)/n)*c*k for j in range(n)])
        return s.rings(rr, cap0, cap1)
    def strap(s, pts, w, t, side):
        """flat band: width w along side vector, thickness t"""
        P = [V(p) for p in pts]; side = V(side).normalized(); rr = []
        for i, p in enumerate(P):
            d = (P[min(i+1, len(P)-1)] - P[max(i-1, 0)]).normalized()
            nrm = d.cross(side).normalized(); sd = nrm.cross(d).normalized()
            rr.append([p + sd*w/2*a + nrm*t/2*c for a, c in ((1, 1), (-1, 1), (-1, -1), (1, -1))])
        s.rings(rr)
    def done(s, name, ground=True, lift=0.0):
        bm = s.bm
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bmesh.ops.dissolve_degenerate(bm, dist=1e-5, edges=bm.edges)
        if ground:
            z = min(v.co.z for v in bm.verts)
            bmesh.ops.translate(bm, verts=bm.verts, vec=(0, 0, lift - z))
        low = [v.co for v in bm.verts if v.co.z < .03]
        cx = (min(c.x for c in low)+max(c.x for c in low))/2; cy = (min(c.y for c in low)+max(c.y for c in low))/2
        bmesh.ops.translate(bm, verts=bm.verts, vec=(-cx, -cy, 0))
        bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
        me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
        ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob)
        me.materials.append(mat); ob["contact_shift"] = [round(-cx, 4), round(-cy, 4)]
        return ob

def rect(w, d, z, ch=0.0, cx=0, cy=0):
    x, y = w/2, d/2
    if not ch: return [(cx+a*x, cy+c*y, z) for a, c in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    return [(cx+px, cy+py, z) for px, py in ((-x+ch, -y), (x-ch, -y), (x, -y+ch), (x, y-ch), (x-ch, y), (-x+ch, y), (-x, y-ch), (-x, -y+ch))]

# ------------------------------------------------------------------ kit bag
def kitbag():
    s = B()
    # section: flat on the ground, bulging low, softer on top. (y, z) in half-width / height units
    sec = [(-.62, 0), (.62, 0), (1, .30), (.90, .70), (.45, .97), (-.40, 1), (-.88, .74), (-1, .32)]
    def ring(x, w, h, z=0, y=0, tilt=0.0): return [(x + tilt*(q-.5), y+p*w, z+q*h) for p, q in sec]
    # x, half width, height, lift, sideways, lean of the end face
    R = [ring(-.365, .115, .20, .035, .01, -.03), ring(-.335, .165, .30, .0, .01, -.02),
         ring(-.19, .185, .335, 0, .012), ring(-.135, .162, .295, 0, .012), ring(-.08, .182, .315, 0, .01),
         ring(.05, .178, .275, 0, 0), ring(.105, .155, .245, 0, -.004), ring(.16, .172, .26, 0, -.01),
         ring(.265, .135, .215, .0, -.02, .02), ring(.325, .055, .10, .055, -.03, .03),   # gathered neck
         ring(.425, .105, .185, .03, -.04, .05), ]
    # mouth folds back inside so the open neck reads as a dark hole
    R.append(ring(.375, .045, .08, .085, -.038, .02))
    s.rings(R)
    # one carry strap: fixed near the closed end, standing in a loop, falling to the neck
    s.strap([(-.30, .03, .27), (-.275, .0, .345), (-.20, -.06, .395), (-.09, -.13, .375), (.02, -.20, .27), (.09, -.255, .13),
             (.15, -.31, .025), (.24, -.33, .012), (.32, -.27, .014), (.345, -.14, .03), (.335, -.06, .09)],
            .06, .018, (.35, 1, .25))
    return s.done("CF_KitBag")

# ---------------------------------------------------------------- ammo case
def ammo(opened):
    s = B(); W, D, H, L = .50, .29, .175, .065   # body height H, lid height L, on a foot plate
    ch, t, z0 = .03, .022, .02
    s.box((0, 0, z0/2), (.44, .20, z0+.004))
    top = z0+H
    body = [rect(W-.03, D-.03, z0, ch), rect(W-.03, D-.03, top-.035, ch), rect(W, D, top-.03, ch), rect(W, D, top, ch)]
    if opened: body += [rect(W-2*t, D-2*t, top, ch*.6), rect(W-.06, D-.06, z0+.03, ch*.6)]
    s.rings(body)
    for x in (-.17, .17): s.box((x, -D/2-.004, top-.045), (.055, .026, .05))      # latch seats
    hy, hz = D/2+.012, top+.004
    s.rings([[(x, hy+.017*cos(a), hz+.017*sin(a)) for a in [pi/4*k for k in range(6*0, 8, 2)]] for x in (-.19, .19)])  # hinge barrel
    # lid, built closed, swung about the hinge for the open one
    if opened: s.x = M.Translation((0, hy, hz)) @ M.Rotation(radians(-104), 4, 'X') @ M.Translation((0, -hy, -hz))
    g = top + .008
    lid = [rect(W, D, g, ch), rect(W, D, g+L-.024, ch), rect(W-.03, D-.03, g+L-.008, ch)]
    if opened: s.rings([rect(W-.07, D-.07, g+L-.026, ch*.6), rect(W-2*t, D-2*t, g, ch*.6)] + lid)
    else: s.rings(lid)
    for x in (-.17, .17):                                          # latches hang from the lid front
        z = g-.02 if not opened else g+.005
        s.box((x, -D/2-.016, z), (.05, .034, .08))
    zt = g+L-.008
    for x in (-.13, .13): s.box((x, 0, zt+.004), (.05, D-.06, .02))   # lid ribs
    s.x = M.Identity(4)
    yb = -(D-.03)/2                                                # carry handle, latch side, hanging on the body
    s.strap([(-.09, yb+.006, top-.055), (-.08, yb-.045, top-.075), (.08, yb-.045, top-.075), (.09, yb+.006, top-.055)], .026, .018, (0, .35, 1))
    return s.done("CF_AmmoCase_" + ("Open" if opened else "Closed"))

# ------------------------------------------------------------------- locker
def locker(down):
    s = B(); W, D, H, t, ch = .50, .43, 1.80, .025, .03
    if down: s.x = M.Rotation(radians(-90), 4, 'X')               # onto its back, door to the sky
    f, bk = -D/2, D/2
    # carcass: outer skin, front rim, inner skin. Verts dented by hand after.
    def tube(w, h0, h1, y, c): return [(px, y, (h0+h1)/2+pz) for px, pz, _ in rect(w, h1-h0, 0, c)]
    R = s.rings([tube(W, 0, H, bk, ch), tube(W, 0, H, f, ch), tube(W-2*t, .07, H-.05, f, ch*.5), tube(W-2*t, .07, H-.05, bk-.04, ch*.5)])
    inv = s.x.inverted()
    def push(vs, d):
        for q in vs: q.co = s.x @ ((inv @ q.co) + V(d))
    # crushed top corner (left, front)
    for r in (1, 2): push([q for q in R[r] if (inv@q.co).z > H-.14 and (inv@q.co).x < 0], (.035, .03, -.05))
    push([q for q in R[0] if (inv@q.co).z > H-.1 and (inv@q.co).x < 0], (.01, 0, -.02))
    s.box((0, .03, 1.42), (W-2*t+.01, D-.10, .018))                # hat shelf
    # door, hinge on +X side, ajar
    hx = W/2-.012
    a = radians(32 if down else 30)
    keep = s.x
    s.x = keep @ M.Translation((hx, f-.012, 0)) @ M.Rotation(a, 4, 'Z') @ M.Translation((-hx, 0, 0))
    dw, dz0, dz1 = W-.04, .06, H-.045
    def panel(w, z0, z1, y, c): return [(px-.004, y, (z0+z1)/2+pz) for px, pz, _ in rect(w, z1-z0, 0, c)]
    s.rings([panel(dw, dz0, dz1, .006, .02), panel(dw, dz0, dz1, -.02, .02), panel(dw-.09, dz0+.07, dz1-.07, -.02, .02), panel(dw-.11, dz0+.08, dz1-.08, -.008, .02)])
    for z in (1.42, 1.50, 1.58): s.box((0, -.016, z), (.24, .022, .03), M.Rotation(radians(28), 3, 'X'))   # louvres
    s.box((-.165, -.034, .93), (.035, .04, .15))                   # handle
    s.x = keep
    for z in (.30, 1.52): s.box((hx+.012, f-.012, z), (.03, .034, .11))     # hinge blocks
    # torn mounting rail across the back: flat steel bar, one end wrenched away from the wall side
    z = 1.38
    if down: bend = [(.33, bk+.022, z), (-.22, bk+.022, z), (-.33, bk-.02, z+.03), (-.43, bk-.14, z+.09), (-.47, bk-.30, z+.13)]
    else: bend = [(.33, bk+.022, z), (-.22, bk+.022, z), (-.34, bk+.03, z+.03), (-.46, bk+.07, z+.12), (-.53, bk+.09, z+.25)]
    s.strap(bend, .09, .03, (0, 0, 1))
    if not down:
        return s.done("CF_Locker_Standing")
    # rest it on the rail (head end) and the foot edge
    tilt = math.atan2(.036, 1.38)
    s.bm.transform(M.Rotation(tilt, 4, 'X'))
    return s.done("CF_Locker_Down")

# ------------------------------------------------------------------ crewman
def ell(c, u, v, a, b, n=10, front=1.0):
    """ring: centre c, half size a along u, b along v (front = extra depth on the -v... side)"""
    c, u, v = V(c), V(u).normalized(), V(v).normalized(); out = []
    for j in range(n):
        th = 2*pi*(j+.5)/n; x, y = cos(th), sin(th)
        out.append(c + u*a*x*1.05 + v*b*y*(front if y > 0 else 1)*1.05)
    return out

def boot(s, ankle, toe_dir, up, side, L=.29):
    """chunky boot: shaft is part of the leg tube; this is the foot block"""
    a, d, u, q = V(ankle), V(toe_dir).normalized(), V(up).normalized(), V(side).normalized()
    def r(o, w, lo, hi): return [a + d*o + q*x*w + u*z for x, z in ((-1, lo), (1, lo), (1, hi*.55+lo*.45), (.6, hi), (-.6, hi), (-1, hi*.55+lo*.45))]
    s.rings([r(-.085, .045, -.09, .02), r(-.02, .056, -.09, .06), r(.09, .058, -.09, .015), r(L-.10, .048, -.09, -.02)])

def head(s, c, up, face, k=1.0):
    """faceless head with a knit cap: 8 sides, brow edge from the cap roll"""
    c, w, f = V(c), V(up).normalized(), V(face).normalized(); u = w.cross(f).normalized(); f = u.cross(w)
    prof = [(-.125, .045, .050, .035), (-.075, .068, .080, .018), (.0, .078, .098, 0), (.030, .079, .099, 0),
            (.032, .094, .114, -.002), (.075, .092, .112, -.006), (.125, .062, .078, -.012), (.142, .025, .032, -.014)]
    s.rings([[c + w*z*k + f*o*k + u*a*k*cos(2*pi*(j+.5)/8)*1.06 + f*d*k*sin(2*pi*(j+.5)/8)*1.06 for j in range(8)] for z, a, d, o in prof])

def mitt(s, p, d, up):
    p, d = V(p), V(d).normalized()
    s.tube([p, p+d*.05, p+d*.12, p+d*.175], [(.034, .03), (.052, .03), (.048, .026), (.026, .016)], up, 6)

def crew_slumped():
    s = B(); X = (1, 0, 0)
    # the body leans on a wall plane at y = +0.27 (before the origin shift); he faces -Y
    def tr(y, z, a, bb, x=0, lean=0, roll=0, front=1.0):          # torso ring, tilted
        u = V((cos(roll), 0, sin(roll))); n = V((0, sin(lean), cos(lean)))   # spine dir
        v = u.cross(n)
        return ell((x, y, z), u, v, a, bb, 10, front)
    s.rings([tr(.02, .02, .235, .205, 0, 0), tr(.05, .13, .225, .19, 0, .1), tr(.095, .245, .195, .155, 0, .25),   # hips
             tr(.095, .25, .212, .172, 0, .25), tr(.107, .295, .212, .172, 0, .25), tr(.107, .30, .195, .155, 0, .25),   # belt
             tr(.118, .345, .215, .168, .0, .2), tr(.135, .45, .235, .165, .012, .12, -.03),
             tr(.12, .575, .245, .15, .022, -.15, -.07), tr(.095, .655, .165, .125, .03, -.3, -.09)])
    # thick turned-up collar
    def col(y, z, a, bb, x=.032): return tr(y, z, a, bb, x, -.42, -.09)
    s.rings([col(.092, .61, .15, .13), col(.07, .655, .18, .165), col(.045, .745, .165, .165), col(.045, .735, .11, .11)])
    # coat front: one flap over the other, collar to belt
    s.strap([(.0, -.085, .60), (-.035, -.063, .49), (-.05, -.058, .36), (-.05, -.074, .27)], .13, .03, (1, 0, 0))
    head(s, (.052, -.034, .733), (.17, -.55, .80), (.10, -.80, -.60))
    # coat skirt: from the hips forward over both thighs and spread on the snow, open split at the hem
    def sk(y, prof, dy=None): return [(x, y+(dy[i] if dy else 0), z) for i, (x, z) in enumerate(prof)]
    P0 = [(-.23, .0), (.23, .0), (.245, .10), (.17, .21), (.03, .235), (-.10, .245), (-.20, .21), (-.25, .10)]
    P1 = [(-.34, .0), (.36, .0), (.30, .09), (.19, .20), (.035, .165), (-.10, .285), (-.225, .265), (-.29, .10)]
    P2 = [(-.47, .0), (.52, .0), (.38, .04), (.255, .175), (.07, .06), (-.10, .355), (-.255, .345), (-.36, .07)]
    P3 = [(-.42, .008), (.46, .008), (.34, .028), (.245, .145), (.07, .04), (-.115, .32), (-.24, .31), (-.32, .05)]
    hem = [-.03, .0, .02, -.02, .07, -.03, -.03, .0]
    s.rings([sk(.10, P0), sk(-.17, P1), sk(-.51, P2, hem), sk(-.44, P3, hem)])
    # legs: his right (-x) half bent with the knee up, his left (+x) straight out
    s.tube([(.13, -.34, .10), (.185, -.52, .10), (.235, -.88, .085)], [(.08, .075), (.072, .07), (.058, .058)], (0, 0, 1), 6)
    boot(s, (.24, -.90, .095), (.45, -.25, .9), (-.05, .96, .22), (1, 0, -.5))
    s.tube([(-.15, -.33, .15), (-.178, -.50, .245), (-.182, -.60, .25), (-.19, -.72, .11)], [(.08, .08), (.076, .078), (.072, .075), (.056, .058)], (1, 0, 0), 6)
    boot(s, (-.19, -.735, .092), (-.18, -1, 0), (0, 0, 1), (1, -.18, 0))
    # arms: his right one lies in the lap, his left one has slid to the snow, palm up
    s.tube([(-.13, .13, .575), (-.27, .105, .525), (-.335, .035, .34), (-.27, -.09, .285), (-.12, -.20, .285)],
           [(.055, .06), (.088, .088), (.078, .08), (.074, .072), (.072, .07)], (1, 0, 0), 6)
    mitt(s, (-.13, -.195, .285), (.80, -.42, -.10), (0, .2, 1))
    s.tube([(.17, .125, .55), (.31, .095, .485), (.39, .04, .27), (.43, -.05, .13), (.475, -.20, .065)],
           [(.055, .06), (.088, .088), (.078, .08), (.072, .07), (.070, .062)], (1, 0, 0), 6)
    mitt(s, (.468, -.18, .058), (.30, -1, -.08), (0, 0, 1))
    return s.done("CF_Crewman_Slumped")

def crew_side():
    """Lying on his left side, curled against the cold. Head to -X, front to -Y."""
    s = B()
    def tr(x, y, z, a, bb, yaw=0, pitch=0, front=1.0):            # shoulders axis is up (Z)
        n = V((-cos(yaw), -sin(yaw), pitch)).normalized(); u = (V((0, 0, 1)) - n*n.z).normalized()
        v = n.cross(u)                                              # +v = his back or front, symmetric enough
        return ell((x, y, z), u, v, a, bb, 10, front)
    s.rings([tr(.20, .0, .205, .185, .17, -.35), tr(.09, .045, .20, .19, .165, -.2), tr(-.02, .07, .188, .170, .145, -.05),
             tr(-.025, .07, .188, .187, .162, -.05), tr(-.07, .076, .188, .187, .162, .02), tr(-.075, .077, .188, .170, .145, .02), tr(-.12, .078, .195, .187, .158, .05), tr(-.24, .065, .225, .215, .16, .15, .03), tr(-.375, .035, .245, .235, .145, .3, .03),
             tr(-.46, .0, .235, .15, .12, .45, 0)])
    s.rings([tr(-.43, .01, .235, .135, .12, .5), tr(-.475, -.012, .23, .158, .145, .5), tr(-.545, -.055, .215, .142, .14, .5), tr(-.535, -.05, .215, .10, .10, .5)])
    head(s, (-.592, -.095, .165), (-.86, -.44, -.22), (.42, -.90, -.02))
    # skirt: over the hips and thighs (thighs point -Y/+X), tail of the coat falls on the snow behind him
    ax = V((.62, -.78, 0)).normalized(); q = V((ax.y, -ax.x, 0)) * -1       # q points to his back/legs side (+x,+y)
    def sk(o, prof, d=None):
        c = V((.12, .03, 0)) + ax*o
        return [c + q*x + ax*(d[i] if d else 0) + V((0, 0, z)) for i, (x, z) in enumerate(prof)]
    P0 = [(-.15, .0), (.17, .0), (.19, .14), (.165, .32), (.06, .395), (-.07, .385), (-.15, .30), (-.17, .13)]
    P1 = [(-.17, .0), (.30, .0), (.225, .10), (.16, .305), (.05, .375), (-.075, .365), (-.15, .28), (-.18, .11)]
    P2 = [(-.23, .0), (.53, .0), (.31, .045), (.175, .285), (.05, .345), (-.09, .335), (-.17, .25), (-.215, .09)]
    P3 = [(-.19, .008), (.47, .008), (.27, .032), (.15, .25), (.04, .305), (-.075, .295), (-.14, .22), (-.18, .07)]
    hem = [-.02, .04, .03, .0, -.03, .0, .02, .0]
    s.rings([sk(0, P0), sk(.17, P1), sk(.43, P2, hem), sk(.36, P3, hem)])
    # legs: upper (right) knee further forward, both shins fold back
    s.tube([(.30, -.20, .245), (.405, -.36, .235), (.46, -.385, .22), (.60, -.27, .15), (.72, -.17, .115)],
           [(.082, .08), (.078, .078), (.074, .076), (.066, .066), (.056, .056)], (0, 0, 1), 6)
    boot(s, (.735, -.155, .115), (.50, -.86, -.10), (-.78, -.60, 0), (0, .1, 1))
    s.tube([(.30, -.12, .085), (.45, -.24, .082), (.52, -.24, .08), (.66, -.10, .07), (.80, .06, .062)],
           [(.08, .078), (.076, .076), (.074, .074), (.066, .066), (.056, .056)], (0, 0, 1), 6)
    boot(s, (.815, .08, .062), (.72, -.69, .05), (-.68, -.73, 0), (0, 0, 1))
    # arms hugged to the chest; upper elbow is the top of the silhouette
    s.tube([(-.41, .03, .35), (-.34, -.01, .425), (-.13, -.05, .385), (-.115, -.13, .31), (-.27, -.29, .125)],
           [(.055, .055), (.090, .088), (.080, .08), (.076, .076), (.072, .068)], (0, -1, .3), 6)
    mitt(s, (-.265, -.285, .13), (-.78, -.42, -.42), (0, 0, 1))
    s.tube([(-.38, -.05, .11), (-.30, -.20, .085), (-.20, -.36, .08), (-.27, -.44, .076), (-.42, -.42, .07)],
           [(.07, .07), (.08, .08), (.075, .076), (.072, .072), (.07, .066)], (0, 0, 1), 6)
    mitt(s, (-.41, -.42, .066), (-1, .22, -.05), (0, 0, 1))
    return s.done("CF_Crewman_Side")

obs = [kitbag(), ammo(False), ammo(True), locker(False), locker(True), crew_slumped(), crew_side()]
stats = {}
for o in obs:
    o.data.calc_loop_triangles()
    co = [v.co for v in o.data.vertices]
    e = {}
    for p in o.data.polygons:
        for k in p.edge_keys: e[k] = e.get(k, 0)+1
    stats[o.name] = dict(tris=len(o.data.loop_triangles), verts=len(co), size=[round(max(c[i] for c in co)-min(c[i] for c in co), 3) for i in range(3)],
                         min=[round(min(c[i] for c in co), 3) for i in range(3)], max=[round(max(c[i] for c in co), 3) for i in range(3)],
                         open_edges=sum(1 for n in e.values() if n != 2), zero_area=sum(1 for t in o.data.loop_triangles if t.area < 1e-7),
                         contact_shift=list(o["contact_shift"]))
    print(o.name, stats[o.name])
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, o.name + ".fbx"), use_selection=True, apply_scale_options="FBX_SCALE_ALL",
                             axis_forward="-Z", axis_up="Y", bake_space_transform=False, object_types={"MESH"}, add_leaf_bones=False,
                             bake_anim=False, mesh_smooth_type="FACE")
json.dump(stats, open(os.path.join(OUT, "stats.json"), "w"), indent=1)
# laid out in a row for viewing only; every FBX above was exported at the origin
for i, o in enumerate(obs): o.location.x = (i-3)*1.6
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "CrashField_v01_grey.blend"), compress=True)
