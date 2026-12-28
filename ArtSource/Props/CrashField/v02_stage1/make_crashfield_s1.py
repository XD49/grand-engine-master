# ART-CRASH-2: stage 1 crash-field props, hand-built from the approved v01_grey shapes.
#   blender -b --factory-startup -P make_crashfield_s1.py -- <work folder>
# Step 1 of 3: meshes, UVs, AO bake, and the mesh data the texture painter needs. Then paint_crashfield_s1.py, then finish_crashfield_s1.py.
# Metres, +Z up, front faces -Y, origin = ground contact centre.
import bpy, bmesh, os, sys, math, json
import numpy as np
from math import sin, cos, pi, radians
from mathutils import Vector as V, Matrix as M
WORK = sys.argv[sys.argv.index("--")+1]; os.makedirs(WORK, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
PARTS = ["canvas", "web", "steel", "bare", "inner", "mag", "dark", "coat", "fleece", "cap", "skin", "glove", "trouser", "boot", "sweater", "door", "doorin", "rail", "lid"]
PI = {n: i for i, n in enumerate(PARTS)}
dummy = [bpy.data.materials.new("p_"+n) for n in PARTS]

def vol(me):
    bm = bmesh.new(); bm.from_mesh(me); v = bm.calc_volume(); bm.free(); return v

class B:
    """A prop made of closed shells. Every shell gets its own clean strip UV in metres while it is lofted."""
    def __init__(s): s.shells = []; s.x = M.Identity(4); s.cur = 0.0; s.split = False; s.new()
    def new(s):
        s.bm = bmesh.new(); s.uv = s.bm.loops.layers.uv.new("UVMap"); s.cp = s.bm.verts.layers.float_vector.new("cp"); s.shells.append(s.bm)
    def rings(s, rings, part, cap0=None, cap1=None, seam=0, open0=False, open1=False, parts=None):
        """part: name for the walls, parts: optional list per strip; cap0/cap1: cap part names (default = part)"""
        s.new(); bm = s.bm; rings = [list(r[seam:])+list(r[:seam]) for r in rings]
        R = [];
        for r in rings:
            q = []
            for p in r:
                v = bm.verts.new(s.x @ V(p)); v[s.cp] = V(p); q.append(v)
            R.append(q)
        n = len(R[0]); cum = []
        for r in rings:
            c = [0.0]
            for i in range(n): c.append(c[-1]+(V(r[(i+1) % n])-V(r[i])).length)
            cum.append([a-c[-1]/2 for a in c])
        vv = [0.0]
        for a, c in zip(rings, rings[1:]): vv.append(vv[-1]+sum((V(p)-V(q)).length for p, q in zip(a, c))/n)
        w = max(-c[0] for c in cum); x0 = s.cur+w
        for k in range(len(R)-1):
            for i in range(n):
                j = (i+1) % n; f = bm.faces.new((R[k][i], R[k][j], R[k+1][j], R[k+1][i])); f.material_index = PI[parts[k] if parts else part]
                for l, uv in zip(f.loops, ((cum[k][i], vv[k]), (cum[k][i+1], vv[k]), (cum[k+1][i+1], vv[k+1]), (cum[k+1][i], vv[k+1]))): l[s.uv].uv = (x0+uv[0], uv[1])
        s.cur = x0+w+.1
        if s.split and n == 8:                                      # boxes: one island per side, they pack far tighter than one long strip
            bm.faces.ensure_lookup_table()
            for q, f in enumerate(bm.faces):
                for l in f.loops: l[s.uv].uv.x += (q % n)//2*.2
            s.cur += .8
        for r, src, op, cp, rev in ((R[0], rings[0], open0, cap0, True), (R[-1], rings[-1], open1, cap1, False)):
            if op: continue
            f = bm.faces.new(r[::-1] if rev else r); f.material_index = PI[cp or (parts[0 if rev else -1] if parts else part)]
            P = {v: V(p) for v, p in zip(r, src)}; c = sum(P.values(), V())/n
            nn = V((0, 0, 0))
            for a, b_ in zip(f.verts, list(f.verts)[1:]+[f.verts[0]]): nn += (P[a]-c).cross(P[b_]-c)
            nn.normalize(); up = V((0, 0, 1)) if abs(nn.z) < .8 else V((0, 1, 0)); u = up.cross(nn).normalized(); t = nn.cross(u)
            pu = [(P[l.vert]-c).dot(u) for l in f.loops]; m = max(abs(a) for a in pu)
            for l, a in zip(f.loops, pu): l[s.uv].uv = (s.cur+m+a, (P[l.vert]-c).dot(t))
            s.cur += 2*m+.1
        return R
    def box(s, c, d, part, rot=None, skip=(), taper=1.0):
        """skip: local face directions to leave out, e.g. ('+y',)"""
        o = s.x; s.x = o @ M.Translation(V(c)) @ (rot.to_4x4() if rot else M.Identity(4)); s.new(); bm = s.bm; i = s.x
        X, Y, Z = d[0]/2, d[1]/2, d[2]/2
        loc = o.inverted() @ s.x
        F = {'-y': ((-X, -Y, -Z), (X, -Y, -Z), (X, -Y, Z), (-X, -Y, Z)), '+x': ((X, -Y, -Z), (X, Y, -Z), (X, Y, Z), (X, -Y, Z)), '+y': ((X, Y, -Z), (-X, Y, -Z), (-X, Y, Z), (X, Y, Z)),
             '-x': ((-X, Y, -Z), (-X, -Y, -Z), (-X, -Y, Z), (-X, Y, Z)), '+z': ((-X, -Y, Z), (X, -Y, Z), (X, Y, Z), (-X, Y, Z)), '-z': ((-X, Y, -Z), (X, Y, -Z), (X, -Y, -Z), (-X, -Y, -Z))}
        dx, dy, dz = d
        off = {'-y': (0, 0), '+x': (dx, 0), '+y': (dx+dy, 0), '-x': (-dy, 0), '+z': (0, dz), '-z': (0, -dy)}
        vs = {}
        for k, f in F.items():
            if k in skip: continue
            q = []
            for p in f:
                if p not in vs:
                    pp = (p[0]*taper, p[1], p[2]*taper) if p[1] < 0 and taper != 1 else p
                    vs[p] = bm.verts.new(s.x @ V(pp)); vs[p][s.cp] = loc @ V(pp)
                q.append(vs[p])
            f_ = bm.faces.new(q); f_.material_index = PI[part]
            a, b_ = V(f[1])-V(f[0]), V(f[3])-V(f[0])
            for l, uv in zip(f_.loops, ((0, 0), (a.length, 0), (a.length, b_.length), (0, b_.length))): l[s.uv].uv = (s.cur+dy+uv[0]+off[k][0], dy+uv[1]+off[k][1])
        s.cur += 2*(dx+dy)+.1; s.x = o
    def tube(s, pts, rad, part, up=(0, 0, 1), n=6, parts=None, capend=None):
        P = [V(p) for p in pts]; up = V(up); rr = []; u = None; k = 1/cos(pi/n)
        for i, p in enumerate(P):
            t = (P[min(i+1, len(P)-1)]-P[max(i-1, 0)]).normalized()
            u = (t.cross(up) if u is None else u-t*u.dot(t)).normalized(); w = u.cross(t).normalized()
            a, c = rad[i] if isinstance(rad[i], tuple) else (rad[i], rad[i])
            rr.append([p+u*cos(2*pi*(j+.5)/n)*a*k+w*sin(2*pi*(j+.5)/n)*c*k for j in range(n)])
        return s.rings(rr, part, parts=parts, cap1=capend, seam=n//2)
    def strap(s, pts, w, t, side, part):
        P = [V(p) for p in pts]; side = V(side).normalized(); rr = []
        for i, p in enumerate(P):
            d = (P[min(i+1, len(P)-1)]-P[max(i-1, 0)]).normalized(); nrm = d.cross(side).normalized(); sd = nrm.cross(d).normalized()
            rr.append([p+sd*w/2*a+nrm*t/2*c for a, c in ((1, 1), (-1, 1), (-1, -1), (1, -1))])
        s.rings(rr, part)
    def mesh(s, name, union, smooth, cull=False, limit=0):
        obs = []
        for k, bm in enumerate(s.shells):
            if not bm.faces: bm.free(); continue
            if all(len(e.link_faces) == 2 for e in bm.edges):
                bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
            me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
            for m in dummy: me.materials.append(m)
            o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); obs.append(o)
        a = obs[0]; bpy.context.view_layer.objects.active = a
        if union:
            for o in obs[1:]:
                before = a.data.copy(); v0 = vol(a.data)
                for k in range(6):                                 # a union that eats the body is retried with a hair of offset
                    md = a.modifiers.new("u", "BOOLEAN"); md.operation = "UNION"; md.solver = "EXACT"; md.object = o; md.material_mode = "INDEX"; md.use_self = k > 0; md.use_hole_tolerant = k > 2
                    bpy.ops.object.modifier_apply(modifier=md.name)
                    if vol(a.data) > v0*.995 and vol(a.data) > vol(o.data): break
                    print("RETRY", name, k, o.name); a.data = before.copy(); o.data.transform(M.Translation((.0011, -.0007, .0009)))
                else: raise RuntimeError("union failed "+name)
                bpy.data.objects.remove(o)
            if limit:
                me = a.data; me.calc_loop_triangles(); n = len(me.loop_triangles)
                if n > limit*1.04:
                    md = a.modifiers.new("d", "DECIMATE"); md.ratio = limit*1.04/n; bpy.ops.object.modifier_apply(modifier=md.name)
        else:
            bpy.ops.object.select_all(action="DESELECT")
            for o in obs: o.select_set(True)
            bpy.ops.object.join()
        a.name = a.data.name = name; me = a.data; bm = bmesh.new(); bm.from_mesh(me)
        if union:
            bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.007); bmesh.ops.dissolve_degenerate(bm, dist=.002, edges=bm.edges)
        if cull:
            z = min(v.co.z for v in bm.verts); bm.normal_update()
            bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.normal.z < -.7 and all(v.co.z < z+.02 for v in f.verts)], context="FACES")
        bmesh.ops.triangulate(bm, faces=bm.faces, quad_method="BEAUTY" if union else "FIXED", ngon_method="BEAUTY" if union else "EAR_CLIP")
        z = min(v.co.z for v in bm.verts); bmesh.ops.translate(bm, verts=bm.verts, vec=(0, 0, -z))
        bm.to_mesh(me); bm.free(); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); me.set_sharp_from_angle(angle=radians(smooth))
        return a

def shift(o, d):
    o.data.transform(M.Translation(V(d))); return o
def centre(o):
    lo = [v.co for v in o.data.vertices if v.co.z < .03]; d = [-(min(c[i] for c in lo)+max(c[i] for c in lo))/2 for i in (0, 1)]
    shift(o, (*d, 0)); return d
def rect(w, d, z, ch=0.0, cx=0, cy=0):
    x, y = w/2, d/2
    if not ch: return [(cx+a*x, cy+c*y, z) for a, c in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    return [(cx+px, cy+py, z) for px, py in ((-x+ch, -y), (x-ch, -y), (x, -y+ch), (x, y-ch), (x-ch, y), (-x+ch, y), (-x, y-ch), (-x, -y+ch))]
INFO = {}

# ------------------------------------------------------------------ kit bag
def kitbag():
    s = B(); sec = [(-.62, 0), (.62, 0), (1, .30), (.90, .70), (.45, .97), (-.40, 1), (-.88, .74), (-1, .32)]
    def ring(x, w, h, z=0, y=0, tilt=0.0): return [(x+tilt*(q-.5), y+p*w, z+q*h) for p, q in sec]
    # flat round base, lumpy with hard things inside, then a hard-tied neck and a flared mouth
    s.rings([ring(-.385, .160, .285, .012, .01, -.04), ring(-.355, .188, .335, 0, .01, -.03), ring(-.16, .180, .315, 0, .012),
             ring(.02, .190, .335, 0, .0, .03), ring(.17, .165, .255, 0, -.01, .03), ring(.265, .120, .195, 0, -.02, .03),
             ring(.315, .042, .075, .065, -.03, .02), ring(.375, .098, .165, .035, -.045, .04), ring(.425, .125, .215, .02, -.05, .07), ring(.365, .05, .09, .085, -.04, .02)],
            "canvas", parts=["canvas"]*8+["dark"], cap1="dark")
    # side pocket with a flap, on the front
    s.box((-.165, -.178, .150), (.235, .09, .175), "canvas", M.Rotation(radians(-9), 3, 'X'), taper=.84)
    # wide shoulder strap
    s.strap([(-.33, .03, .30), (-.27, -.02, .385), (-.13, -.09, .415), (.02, -.17, .345), (.11, -.245, .18), (.165, -.315, .025), (.27, -.33, .016), (.345, -.24, .02), (.325, -.06, .085)],
            .085, .022, (.35, 1, .25), "web")
    o = s.mesh("CF_KitBag", True, 42, cull=True); INFO["CF_KitBag"] = {"shift": list(centre(o))}; return [o]

# ---------------------------------------------------------------- ammo case
W, D, H, L, HY, HZ = .50, .29, .185, .062, .29/2+.010, .187
def ammo(opened):
    s = B(); s.split = True; ch, t = .03, .022
    body = [rect(W-.03, D-.03, 0, ch), rect(W-.03, D-.03, H-.045, ch), rect(W, D, H-.035, ch), rect(W, D, H, ch), rect(W-2*t, D-2*t, H, ch*.6), rect(W-2*t, D-2*t, H-.075, ch*.6)]
    s.rings(body, "steel", parts=["steel"]*3+["bare", "inner"], cap1="inner")
    a = radians(-104) if opened else 0
    piv = M.Translation((0, HY, HZ)) @ M.Rotation(a, 4, 'X') @ M.Translation((0, -HY, -HZ))
    s.x = piv; g = H
    s.rings([rect(W-2*t, D-2*t, g+L-.03, ch*.6), rect(W-2*t, D-2*t, g, ch*.6), rect(W, D, g, ch), rect(W, D, g+L-.018, ch), rect(W-.035, D-.035, g+L, ch)], "lid", parts=["inner", "bare", "lid", "lid"], cap0="inner")
    for x in (-.17, .17):
        s.box((x, 0, g+L+.004), (.05, D-.07, .014), "lid", skip=('-z',))
        s.box((x, -D/2-.012, g-.012), (.052, .026, .085), "bare", skip=() if opened else ('+y',))
    s.x = M.Identity(4)
    s.rings([[(x, HY+.016*cos(q), HZ+.016*sin(q)) for q in (0, pi/2, pi, 3*pi/2)] for x in (-.19, .19)], "bare")
    yb = -(D-.03)/2
    s.strap([(-.09, yb+.004, H-.06), (-.08, yb-.045, H-.085), (.08, yb-.045, H-.085), (.09, yb+.004, H-.06)], .028, .018, (0, .35, 1), "bare")
    for i, x in enumerate((-.155, -.052, .051, .154)):            # four rifle magazines standing in the box
        s.box((x, (.004, -.006, .003, -.002)[i], H-.045), (.078, .20, (.075, .085, .07, .08)[i]), "mag", M.Rotation(radians((2, -3, 1, 4)[i]), 3, 'Z'), skip=('-z',))
    o = s.mesh("CF_AmmoCase_"+("Open" if opened else "Closed"), False, 30)
    if not opened:                                                 # nothing inside can be seen when it is shut
        bm = bmesh.new(); bm.from_mesh(o.data)
        bmesh.ops.delete(bm, geom=[f for f in bm.faces if PARTS[f.material_index] in ("inner", "mag") or (PARTS[f.material_index] == "bare" and abs(f.normal.z) > .9 and abs(f.calc_center_median().z-H) < .002 and len(f.verts) == 3 and max(abs(v.co.x) for v in f.verts) > .2 and abs(f.calc_center_median().y) < D/2)], context="FACES")
        bm.to_mesh(o.data); bm.free(); o.data.set_sharp_from_angle(angle=radians(30))
    INFO[o.name] = {"lid_hinge": [0, HY, HZ], "lid_hinge_axis": "X", "lid_open_deg": -104}
    return o

# ------------------------------------------------------------------- locker
def locker(down, ajar):
    s = B(); s.split = True; w, d, h, t, ch = .50, .43, 1.80, .025, .03; f, bk = -d/2, d/2; hx = w/2-.012
    def tube(a, h0, h1, y, c): return [(px, y, (h0+h1)/2+pz) for px, pz, _ in rect(a, h1-h0, 0, c)]
    def crush(p, k=1.0):                                            # top corner, latch side, driven in and down
        x, y, z = p
        if z > h-.16 and x < 0:
            m = k*(1 if y < 0 else .35); return (x+.085*m, y+.05*m*(y < 0), z-.12*m)
        return p
    s.x = M.Identity(4)
    R = [tube(w, 0, h, bk, ch), tube(w, 0, h, f, ch), tube(w-2*t, .07, h-.05, f, ch*.5), tube(w-2*t, .07, h-.05, bk-.04, ch*.5)]
    s.rings([[crush(p) for p in r] for r in R], "steel", parts=["steel", "bare", "inner"], cap1="inner")
    s.box((0, .03, 1.42), (w-2*t-.004, d-.10, .02), "inner", skip=('+y', '-x', '+x'))
    a = radians((36 if down else 30) if ajar else 0)
    s.x = M.Translation((hx, f-.010, 0)) @ M.Rotation(a, 4, 'Z') @ M.Translation((-hx, -f+.010, 0))
    dw, z0, z1 = w-.04, .06, h-.045; y0 = f-.002
    def panel(a_, p0, p1, y, c): return [crush((px-.004, y, (p0+p1)/2+pz), .85) for px, pz, _ in rect(a_, p1-p0, 0, c)]
    s.rings([panel(dw, z0, z1, y0, .02), panel(dw, z0, z1, y0-.026, .02), panel(dw-.09, z0+.06, z1-.06, y0-.026, .02), panel(dw-.11, z0+.07, z1-.07, y0-.012, .02)], "door", cap0="doorin")
    for z in (1.40, 1.48, 1.56, .22, .30, .38):                     # louvres: a wedge each
        y = y0-.012; s.new(); bm = s.bm; q = []
        for p in ((-.13, y, z), (.13, y, z), (.13, y-.026, z-.012), (-.13, y-.026, z-.012), (-.13, y, z+.045), (.13, y, z+.045)):
            v = bm.verts.new(s.x @ V(p)); v[s.cp] = V(p); q.append(v)
        for idx, uvs, pt in (((3, 2, 5, 4), ((0, 0), (.26, 0), (.26, .06), (0, .06)), "door"), ((0, 1, 2, 3), ((0, .2), (.26, .2), (.26, .23), (0, .23)), "dark"),
                             ((0, 3, 4), ((.3, 0), (.33, 0), (.3, .05)), "door"), ((1, 5, 2), ((.4, 0), (.4, .05), (.43, 0)), "door")):
            fc = bm.faces.new([q[i] for i in idx]); fc.material_index = PI[pt]
            for l, uv in zip(fc.loops, uvs): l[s.uv].uv = (s.cur+uv[0], uv[1])
        s.cur += .55
    s.box((-.168, y0-.042, .93), (.04, .036, .17), "bare", skip=('+y',))
    s.x = M.Identity(4)
    for z in (.30, 1.46): s.box((hx+.014, f-.012, z), (.028, .034, .11), "bare")
    z = 1.38                                                       # torn mounting rail
    s.strap([(.33, bk+.017, z), (-.22, bk+.017, z), (-.34, bk+.03, z+.03), (-.46, bk+(.06 if down else .085), z+.12), (-.53, bk+(.085 if down else .145), z+.24)], .09, .03, (0, 0, 1), "rail")
    n = "CF_Locker_"+("Down" if down else "Standing")+("" if ajar else "_Closed"); o = s.mesh(n, False, 30)
    if not ajar:
        bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[q for q in bm.faces if PARTS[q.material_index] in ("inner", "doorin")], context="FACES")
        bm.to_mesh(o.data); bm.free()
    X = M.Identity(4)
    if down:                                                       # on its back, propped crooked on the wrenched rail end
        X = M.Rotation(radians(-2.0), 4, 'Y') @ M.Rotation(radians(3.2), 4, 'X') @ M.Rotation(radians(-90), 4, 'X')
    o.data.transform(X); zz = min((X @ V((a_, bk, 0))).z for a_ in (-w/2, w/2))+.03 if down else min(v.co.z for v in o.data.vertices); X = M.Translation((0, 0, -zz)) @ X; o.data.transform(M.Translation((0, 0, -zz)))
    c = V((0, .72, 0)) if down else V((0, 0, 0))
    lo = [v.co for v in o.data.vertices]; c = V((0, (min(p.y for p in lo)+max(p.y for p in lo))/2, 0)) if down else c
    if down: c.y = round(c.y, 2)
    o.data.transform(M.Translation(-c)); X = M.Translation(-c) @ X
    p0, p1 = X @ V((hx, f-.010, 0)), X @ V((hx, f-.010, h))
    INFO[n] = {"door_hinge_bottom": [round(v, 3) for v in p0], "door_hinge_top": [round(v, 3) for v in p1], "door_ajar_deg": 36 if down else 30}
    return o

# ------------------------------------------------------------------ crewman
def ell(c, u, v, a, b, n=10):
    c, u, v = V(c), V(u).normalized(), V(v).normalized()
    return [c+u*a*cos(2*pi*(j+.5)/n)*1.05+v*b*sin(2*pi*(j+.5)/n)*1.05 for j in range(n)]
def boot(s, ankle, toe, up, side, L=.29):
    a, d, u, q = V(ankle), V(toe).normalized(), V(up).normalized(), V(side).normalized()
    def r(o, w, lo, hi): return [a+d*o+q*x*w+u*z for x, z in ((-1, lo), (1, lo), (1, hi*.55+lo*.45), (.6, hi), (-.6, hi), (-1, hi*.55+lo*.45))]
    s.rings([r(-.085, .045, -.09, .02), r(-.02, .056, -.09, .06), r(.09, .058, -.09, .015), r(L-.10, .048, -.09, -.02)], "boot")
def head(s, c, up, face):
    c, w, f = V(c), V(up).normalized(), V(face).normalized(); u = w.cross(f).normalized(); f = u.cross(w)
    prof = [(-.135, .045, .050, .030), (-.075, .068, .080, .018), (.0, .078, .098, 0), (.030, .079, .099, 0), (.032, .094, .114, -.002), (.075, .092, .112, -.006), (.125, .062, .078, -.012), (.142, .025, .032, -.014)]
    HEAD.append((c, w, f))
    s.rings([[c+w*z+f*o+u*a*cos(2*pi*(j+.5)/8)*1.06+f*d*sin(2*pi*(j+.5)/8)*1.06 for j in range(8)] for z, a, d, o in prof], "skin", parts=["skin"]*3+["cap"]*4, cap1="cap", seam=6)
def mitt(s, p, d, up):
    p, d = V(p), V(d).normalized(); s.tube([p, p+d*.05, p+d*.12, p+d*.175], [(.034, .03), (.052, .03), (.048, .026), (.026, .016)], "glove", up)
HEAD = []
SL = ["coat", "coat", "coat", "fleece"]

def crew_slumped(coat):
    s = B()
    def tr(y, z, a, b, x=0, lean=0, roll=0):
        u = V((cos(roll), 0, sin(roll))); v = u.cross(V((0, sin(lean), cos(lean)))); return ell((x, y, z), u, v, a, b)
    if coat:
        s.rings([tr(.02, .02, .235, .205), tr(.05, .13, .225, .19, 0, .1), tr(.095, .245, .195, .155, 0, .25), tr(.095, .25, .212, .172, 0, .25), tr(.107, .295, .212, .172, 0, .25), tr(.107, .30, .195, .155, 0, .25),
                 tr(.128, .45, .238, .168, .012, .12, -.03), tr(.12, .575, .245, .15, .022, -.15, -.07), tr(.095, .655, .165, .125, .03, -.3, -.09)], "coat", parts=["coat", "coat", "dark", "dark", "dark", "coat", "coat", "coat"])
        def col(y, z, a, b, x=.034): return tr(y, z, a, b, x, -.42, -.09)
        s.rings([col(.092, .605, .155, .135), col(.065, .665, .195, .175), col(.042, .765, .168, .168), col(.040, .740, .115, .12)], "fleece")
        s.strap([(.0, -.085, .60), (-.035, -.063, .49), (-.05, -.058, .36), (-.05, -.074, .27)], .13, .03, (1, 0, 0), "coat")
        def sk(y, pr, dy=None): return [(x, y+(dy[i] if dy else 0), z) for i, (x, z) in enumerate(pr)]
        P0 = [(-.23, 0), (.23, 0), (.245, .10), (.17, .21), (.03, .235), (-.10, .245), (-.20, .21), (-.25, .10)]
        P1 = [(-.34, 0), (.36, 0), (.30, .09), (.19, .20), (.035, .165), (-.10, .285), (-.225, .265), (-.29, .10)]
        P2 = [(-.47, 0), (.52, 0), (.38, .04), (.255, .175), (.07, .06), (-.10, .355), (-.255, .345), (-.36, .07)]
        P3 = [(-.42, .008), (.46, .008), (.34, .028), (.245, .145), (.07, .04), (-.115, .32), (-.24, .31), (-.32, .05)]
        hem = [-.03, .0, .02, -.02, .07, -.03, -.03, .0]; mix = lambda A, B_, k: [(a[0]*(1-k)+b[0]*k, a[1]*(1-k)+b[1]*k) for a, b in zip(A, B_)]
        s.rings([sk(.10, P0), sk(-.17, P1), sk(-.45, mix(P1, P2, .82), [q*.8 for q in hem]), sk(-.51, P2, hem), sk(-.44, P3, hem)], "coat", parts=["coat", "coat", "fleece", "dark"], cap1="dark")
        r0, r1, r2 = (.055, .06), (.088, .088), (.078, .08)
    else:
        s.rings([tr(.02, .015, .180, .150), tr(.045, .12, .178, .145, 0, .1), tr(.10, .255, .158, .118, 0, .25), tr(.128, .45, .188, .128, .012, .12, -.03), tr(.12, .575, .190, .112, .022, -.15, -.07), tr(.092, .645, .095, .085, .03, -.3, -.09)],
                "sweater", parts=["trouser", "trouser", "sweater", "sweater", "sweater"])
        s.tube([(.032, .085, .625), (.044, .025, .69)], [(.062, .062), (.056, .056)], "sweater", (0, 1, 0))   # roll neck
        r0, r1, r2 = (.045, .05), (.062, .064), (.054, .056)
    head(s, (.052, -.034, .733), (.17, -.55, .80), (.10, -.80, -.60))
    hip = [(.10, .02, .10)] if not coat else []
    s.tube(hip+[(.13, -.34, .10), (.185, -.52, .10), (.235, -.88, .085)], ([(.095, .092)] if not coat else [])+[(.08, .075), (.072, .07), (.058, .058)], "trouser")
    boot(s, (.24, -.90, .095), (.45, -.25, .9), (-.05, .96, .22), (1, 0, -.5))
    s.tube(([(-.10, .02, .10)] if not coat else [])+[(-.15, -.33, .15), (-.178, -.50, .245), (-.182, -.60, .25), (-.19, -.72, .11)], ([(.095, .092)] if not coat else [])+[(.08, .08), (.076, .078), (.072, .075), (.056, .058)], "trouser", (1, 0, 0))
    boot(s, (-.19, -.735, .092), (-.18, -1, 0), (0, 0, 1), (1, -.18, 0))
    k = (0, 0) if coat else (-.02, 0)
    cu = (.082, .080) if coat else (.046, .044)
    pa = SL if coat else ["sweater"]*4
    s.tube([(-.13, .13, .575), (-.27-k[0]*2, .105, .525), (-.335-k[0]*2, .035, .34), (-.205, -.143, .285), (-.12, -.20, .285)], [r0, r1, r2, (.073, .071) if coat else (.046, .046), cu], pa[0], (1, 0, 0), parts=pa, capend="dark" if coat else None)
    mitt(s, (-.13, -.195, .285), (.80, -.42, -.10), (0, .2, 1))
    s.tube([(.17, .125, .55), (.31+k[0]*2, .095, .485), (.39+k[0]*2, .04, .27), (.448, -.112, .103), (.475, -.20, .068)], [r0, r1, r2, (.071, .067) if coat else (.046, .046), (.08, .070) if coat else cu], pa[0], (1, 0, 0), parts=pa, capend="dark" if coat else None)
    mitt(s, (.468, -.18, .058), (.30, -1, -.08), (0, 0, 1))
    o = s.mesh("CF_Crewman_Slumped"+("" if coat else "_NoCoat"), True, 42, cull=True, limit=900 if coat else 680); shift(o, SH[0]); return o

def crew_side(coat):
    s = B()
    def tr(x, y, z, a, b, yaw=0, pitch=0):
        n = V((-cos(yaw), -sin(yaw), pitch)).normalized(); u = (V((0, 0, 1))-n*n.z).normalized(); return ell((x, y, z), u, n.cross(u), a, b)
    if coat:
        s.rings([tr(.20, .0, .205, .185, .17, -.35), tr(.09, .045, .20, .19, .165, -.2), tr(-.02, .07, .188, .170, .145, -.05), tr(-.025, .07, .188, .187, .162, -.05), tr(-.07, .076, .188, .187, .162, .02), tr(-.075, .077, .188, .170, .145, .02),
                 tr(-.24, .065, .225, .215, .16, .15, .03), tr(-.375, .035, .245, .235, .145, .3, .03), tr(-.46, .0, .235, .15, .12, .45, 0)], "coat", parts=["coat", "coat", "dark", "dark", "dark", "coat", "coat", "coat"])
        s.rings([tr(-.42, .015, .235, .145, .13, .5), tr(-.475, -.012, .225, .19, .175, .5), tr(-.565, -.065, .205, .165, .165, .5), tr(-.54, -.05, .205, .115, .115, .5)], "fleece")
        ax = V((.62, -.78, 0)).normalized(); q = V((-ax.y, ax.x, 0))
        def sk(o, pr, d=None):
            c = V((.12, .03, 0))+ax*o; return [c+q*x+ax*(d[i] if d else 0)+V((0, 0, z)) for i, (x, z) in enumerate(pr)]
        P0 = [(-.15, 0), (.17, 0), (.19, .14), (.150, .32), (.05, .385), (-.07, .375), (-.15, .30), (-.17, .13)]
        P1 = [(-.17, 0), (.34, 0), (.215, .10), (.145, .295), (.045, .365), (-.075, .36), (-.15, .28), (-.18, .11)]
        P2 = [(-.23, 0), (.55, 0), (.30, .055), (.155, .255), (.05, .338), (-.09, .33), (-.17, .25), (-.215, .09)]
        P3 = [(-.19, .008), (.49, .008), (.265, .040), (.13, .225), (.04, .30), (-.075, .292), (-.14, .22), (-.18, .07)]
        hem = [-.02, .05, .02, .02, -.03, .0, .02, .0]; mix = lambda A, B_, k: [(a[0]*(1-k)+b[0]*k, a[1]*(1-k)+b[1]*k) for a, b in zip(A, B_)]
        s.rings([sk(0, P0), sk(.17, P1), sk(.37, mix(P1, P2, .8), [v*.8 for v in hem]), sk(.43, P2, hem), sk(.36, P3, hem)], "coat", parts=["coat", "coat", "fleece", "dark"], cap1="dark")
        r = [(.055, .055), (.088, .086), (.080, .078), (.074, .072), (.075, .072), (.083, .078)]; r2 = [(.07, .07), (.08, .08), (.075, .076), (.071, .070), (.080, .070)]
    else:
        s.rings([tr(.21, -.01, .175, .165, .125, -.35), tr(.10, .04, .17, .168, .128, -.2), tr(-.05, .072, .165, .150, .112, 0), tr(-.24, .065, .205, .182, .122, .15, .03), tr(-.375, .035, .225, .192, .108, .3, .03), tr(-.45, .005, .22, .095, .082, .45, 0)],
                "sweater", parts=["trouser", "trouser", "sweater", "sweater", "sweater"])
        s.tube([(-.43, .012, .222), (-.52, -.045, .195)], [(.062, .062), (.056, .056)], "sweater")
        r = [(.045, .045), (.063, .062), (.055, .055), (.046, .046), (.046, .043)]; r2 = [(.05, .05), (.06, .06), (.055, .055), (.046, .046), (.046, .043)]
    head(s, (-.592, -.095, .165), (-.86, -.44, -.22), (.42, -.90, -.02))
    k = [] if coat else [(.155, .0, .245)]; k2 = [] if coat else [(.17, .02, .10)]; rr = [] if coat else [(.092, .09)]
    s.tube(k+[(.30, -.20, .245), (.405, -.36, .235), (.46, -.385, .22), (.60, -.27, .15), (.72, -.17, .115)], rr+[(.082, .08), (.078, .078), (.074, .076), (.066, .066), (.056, .056)], "trouser")
    boot(s, (.735, -.155, .115), (.50, -.86, -.10), (-.78, -.60, 0), (0, .1, 1))
    s.tube(k2+[(.30, -.12, .085), (.45, -.24, .082), (.52, -.24, .08), (.66, -.10, .07), (.80, .06, .062)], rr+[(.08, .078), (.076, .076), (.074, .074), (.066, .066), (.056, .056)], "trouser")
    boot(s, (.815, .08, .062), (.72, -.69, .05), (-.68, -.73, 0), (0, 0, 1))
    pa = SL if coat else ["sweater"]*4; e = 0 if coat else -.03
    s.tube([(-.43, .05, .29), (-.335, -.005, .42), (-.175, -.035, .398), (-.115, -.125, .325), (-.20, -.225, .205), (-.265, -.29, .125)] if coat else
           [(-.40, .03, .34), (-.34, .0, .385), (-.13, -.05, .335), (-.20, -.218, .20), (-.27, -.29, .125)], r, pa[0], (0, -1, .3), parts=pa if not coat else ['coat']*4+['fleece'], capend="dark" if coat else None)
    mitt(s, (-.265, -.285, .13), (-.78, -.42, -.42), (0, 0, 1))
    z = 0 if coat else -.02
    s.tube([(-.38, -.05, .11), (-.30, -.20, .085+z), (-.20, -.36, .08+z), (-.33, -.432, .074+z), (-.42, -.42, .07+z)], r2, pa[0], parts=pa, capend="dark" if coat else None)
    mitt(s, (-.41, -.42, .066+z), (-1, .22, -.05), (0, 0, 1))
    o = s.mesh("CF_Crewman_Side"+("" if coat else "_NoCoat"), True, 42, cull=True, limit=900 if coat else 680); shift(o, SH[1]); return o
SH = [(-.025, .4336, 0), (-.2587, .1422, 0)]                          # same origin as the approved grey bodies, coat or no coat

# ---- families: the first model of each owns the UV packing and the texture; the others are the same faces, moved or left out
FAM = {"CF_KitBag": (kitbag(), 128), "CF_AmmoCase": ([ammo(True), ammo(False)], 128),
       "CF_Locker_Standing": ([locker(False, True), locker(False, False)], 256), "CF_Locker_Down": ([locker(True, True), locker(True, False)], 256)}
for n, f in (("CF_Crewman_Slumped", crew_slumped), ("CF_Crewman_Side", crew_side)):
    for c in (True, False): FAM[n+("" if c else "_NoCoat")] = ([f(c)], 256 if c else 128)
HD = {k: [list(v) for v in h] for k, h in zip(("CF_Crewman_Slumped", "CF_Crewman_Slumped_NoCoat", "CF_Crewman_Side", "CF_Crewman_Side_NoCoat"), HEAD)}
for k, i in (("CF_Crewman_Slumped", 0), ("CF_Crewman_Slumped_NoCoat", 0), ("CF_Crewman_Side", 1), ("CF_Crewman_Side_NoCoat", 1)): HD[k][0] = list(V(HD[k][0])+V(SH[i]))

def pack(o, res):
    # faces nobody looks at closely (insides, hollow ends) get half the texel density
    uv = o.data.uv_layers[0].data
    for p in o.data.polygons:
        if PARTS[p.material_index] in ("inner", "doorin", "dark"):
            for l in p.loop_indices: uv[l].uv = (uv[l].uv[0]*.5-60, uv[l].uv[1]*.5)
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.select_all(action="SELECT")
    bpy.ops.uv.pack_islands(udim_source="CLOSEST_UDIM", rotate=True, rotate_method="ANY", scale=True, margin_method="FRACTION", margin=1.6/res, shape_method="CONCAVE")
    bpy.ops.object.mode_set(mode="OBJECT")
def arr(o):
    me = o.data; me.calc_loop_triangles(); T = len(me.loop_triangles); uv = me.uv_layers[0].data; cn = me.corner_normals; cp = me.attributes["cp"].data
    sh = {tuple(sorted(e.vertices)): e.use_edge_sharp for e in me.edges}; ec = {}
    for p in me.polygons:
        for k in p.edge_keys: ec[tuple(sorted(k))] = ec.get(tuple(sorted(k)), 0)+1
    A = dict(uv=np.zeros((T, 3, 2)), pos=np.zeros((T, 3, 3)), cp=np.zeros((T, 3, 3)), nrm=np.zeros((T, 3, 3)), fn=np.zeros((T, 3)), part=np.zeros(T, int), sharp=np.zeros((T, 3), bool))
    for i, t in enumerate(me.loop_triangles):
        for k in range(3):
            A["uv"][i, k] = uv[t.loops[k]].uv; A["pos"][i, k] = me.vertices[t.vertices[k]].co; A["cp"][i, k] = cp[t.vertices[k]].vector; A["nrm"][i, k] = cn[t.loops[k]].vector
            A["sharp"][i, k] = sh.get(tuple(sorted((t.vertices[k], t.vertices[(k+1) % 3]))), False)
        A["fn"][i] = t.normal; A["part"][i] = me.polygons[t.polygon_index].material_index
    return A
sc.render.engine = "CYCLES"; sc.cycles.samples = 24; sc.cycles.device = "CPU"
w = bpy.data.worlds.new("w"); sc.world = w; w.light_settings.distance = .5
bpy.ops.mesh.primitive_plane_add(size=20); gp = bpy.context.object
stats = {}
for fam, (obs, res) in FAM.items():
    a = obs[0]; pack(a, res)
    # carry the packed UVs to the sibling: same shell order, so match faces by canonical position
    key = lambda me, p: tuple(sorted(tuple(round(c, 3) for c in me.attributes["cp"].data[v].vector) for v in p.vertices))+(p.material_index,)
    m = {}
    for p in a.data.polygons:
        m[key(a.data, p)] = {tuple(round(c, 3) for c in a.data.attributes["cp"].data[a.data.loops[l].vertex_index].vector): tuple(a.data.uv_layers[0].data[l].uv) for l in p.loop_indices}
    for o in obs[1:]:
        miss = 0
        for p in o.data.polygons:
            q = m.get(key(o.data, p))
            if not q: miss += 1; continue
            for l in p.loop_indices: o.data.uv_layers[0].data[l].uv = q[tuple(round(c, 3) for c in o.data.attributes["cp"].data[o.data.loops[l].vertex_index].vector)]
        if miss: print("UVMISS", o.name, miss)
    A = arr(a); np.savez(os.path.join(WORK, fam+".npz"), **A)
    e1, e2 = A["uv"][:, 1]-A["uv"][:, 0], A["uv"][:, 2]-A["uv"][:, 0]; ua = np.abs(e1[:, 0]*e2[:, 1]-e1[:, 1]*e2[:, 0])/2
    ga = np.linalg.norm(np.cross(A["pos"][:, 1]-A["pos"][:, 0], A["pos"][:, 2]-A["pos"][:, 0]), axis=1)/2
    dens = math.sqrt(ua.sum()/ga.sum())*res
    # AO bake (Cycles is allowed for bakes only)
    for o in bpy.data.objects: o.hide_render = o not in (a, gp)
    img = bpy.data.images.new("ao", res*2, res*2, float_buffer=True); mt = bpy.data.materials.new("bk"); mt.use_nodes = True
    nd = mt.node_tree.nodes.new("ShaderNodeTexImage"); nd.image = img; mt.node_tree.nodes.active = nd
    old = [p.material_index for p in a.data.polygons]; keep = list(a.data.materials); a.data.materials.clear(); a.data.materials.append(mt)
    bpy.ops.object.select_all(action="DESELECT"); a.select_set(True); bpy.context.view_layer.objects.active = a
    bpy.ops.object.bake(type="AO", margin=3, use_clear=True)
    px = np.empty(res*2*res*2*4, np.float32); img.pixels.foreach_get(px); np.save(os.path.join(WORK, fam+"_ao.npy"), px.reshape(res*2, res*2, 4)[..., 0]); bpy.data.images.remove(img)
    a.data.materials.clear(); [a.data.materials.append(q) for q in keep]; a.data.polygons.foreach_set("material_index", old)
    for o in obs:
        me = o.data; me.calc_loop_triangles(); co = [v.co for v in me.vertices]; bm = bmesh.new(); bm.from_mesh(me)
        sz = [round(max(c[i] for c in co)-min(c[i] for c in co), 3) for i in range(3)]
        seen = set(); isl = 0; bm.free()
        stats[o.name] = dict(tris=len(me.loop_triangles), verts=len(co), size=sz, tex=res, texset=fam, px_per_m=round(dens), uv_fill=round(float(ua.sum()), 2), tiny=sum(1 for t in me.loop_triangles if t.area < 2e-6), **INFO.get(o.name, {}))
        print("ST", o.name, stats[o.name])
json.dump(dict(stats=stats, parts=PARTS, head=HD, res={k: v[1] for k, v in FAM.items()}), open(os.path.join(WORK, "info.json"), "w"), indent=1)
bpy.data.objects.remove(gp)
for o in bpy.data.objects: o.hide_render = False
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(WORK, "stage.blend"))
