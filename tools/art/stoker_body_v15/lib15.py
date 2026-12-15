# MOB-MESH-1 library: clean low-poly primitives built straight into a bmesh (closed shells, quads where possible),
# exact-boolean weld of all shells of one part into one manifold mesh, and the seating / interpenetration checks.
# exec()'d by body15.py and check15.py.
import bpy, bmesh, math
from mathutils import Vector, Matrix, Quaternion
from mathutils.bvhtree import BVHTree

AXV = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}
def V(*a): return Vector(a[0] if len(a) == 1 else a)

def frame(ax, hint=None):
    """3x3 matrix whose columns are (u, v, w=ax), u as close to hint as possible."""
    w = Vector(ax).normalized()
    h = Vector(hint) if hint is not None else (Vector((1, 0, 0)) if abs(w.x) < 0.9 else Vector((0, 1, 0)))
    u = (h - w * h.dot(w));
    if u.length < 1e-6: u = (Vector((0, 1, 0)) - w * w.y)
    u.normalize(); v = w.cross(u)
    return Matrix((u, v, w)).transposed()

def _mat(bm, faces, mi):
    for f in faces: f.material_index = mi

def _bevel_edges(bm, edges, w, seg):
    if w <= 0 or not edges: return
    bmesh.ops.bevel(bm, geom=list(edges), offset=w, segments=seg, affect="EDGES", profile=0.5, clamp_overlap=True)

def ring_prism(bm, rings, mi, cap0=True, cap1=True):
    """rings = list of equal-length vertex-coordinate lists; quads between them, ngon caps."""
    vr = [[bm.verts.new(p) for p in r] for r in rings]; n = len(rings[0]); fs = []
    for a, b in zip(vr, vr[1:]):
        for i in range(n):
            j = (i + 1) % n; fs.append(bm.faces.new((a[i], a[j], b[j], b[i])))
    if cap0: fs.append(bm.faces.new(list(reversed(vr[0]))))
    if cap1: fs.append(bm.faces.new(vr[-1]))
    _mat(bm, fs, mi); return vr, fs

def cyl(bm, c, ax, r, L, n, mi, bev=0.0, bseg=2, hint=None, r2=None, phase=None):
    """closed n-gon cylinder centred at c along ax, length L. bev = chamfer on both cap rims (2-step)."""
    F = frame(ax, hint); c = Vector(c); w = F.col[2]; ph = (math.pi / n) if phase is None else phase
    def ring(rr, z): return [c + F @ Vector((rr * math.cos(ph + 2 * math.pi * i / n), rr * math.sin(ph + 2 * math.pi * i / n), z)) for i in range(n)]
    rb = r if r2 is None else r2
    if bev > 0 and bseg >= 2:
        k = bev * (1 - math.cos(math.pi / 4)); s = bev * math.sin(math.pi / 4)
        rings = [ring(r - bev, -L / 2), ring(r - k, -L / 2 + bev - s), ring(r, -L / 2 + bev), ring(rb, L / 2 - bev), ring(rb - k, L / 2 - bev + s), ring(rb - bev, L / 2)]
    elif bev > 0:
        rings = [ring(r - bev, -L / 2), ring(r, -L / 2 + bev), ring(rb, L / 2 - bev), ring(rb - bev, L / 2)]
    else:
        rings = [ring(r, -L / 2), ring(rb, L / 2)]
    return ring_prism(bm, rings, mi)

def hexnut(bm, c, ax, r, t, mi, hint=None):
    return cyl(bm, c, ax, r, t, 6, mi, bev=0.0, hint=hint, phase=0.0)

def box(bm, c, size, mi, R=None, bev=0.0, bseg=2):
    g = bmesh.ops.create_cube(bm, size=1.0); vs = g["verts"]
    M = Matrix.Translation(Vector(c)) @ ((R.to_4x4()) if R is not None else Matrix.Identity(4)) @ Matrix.Diagonal((*size, 1))
    bmesh.ops.transform(bm, matrix=M, verts=vs)
    fs = list({f for v in vs for f in v.link_faces}); _mat(bm, fs, mi)
    if bev > 0:
        es = list({e for v in vs for e in v.link_edges}); _bevel_edges(bm, es, bev, bseg)
    return vs

def poly_plate(bm, outline2d, F, c, t, mi, bev=0.0):
    """extrude a 2D outline (CCW, in F's u,v plane) by thickness t along F's w, centred on c."""
    c = Vector(c); w = F.col[2]
    r0 = [c + F @ Vector((x, y, -t / 2)) for x, y in outline2d]; r1 = [c + F @ Vector((x, y, t / 2)) for x, y in outline2d]
    vr, fs = ring_prism(bm, [r0, r1], mi)
    if bev > 0:
        es = [e for e in {e for f in fs for e in f.edges} if len(e.link_faces) == 2 and e.calc_face_angle(0) > math.radians(60)]
        _bevel_edges(bm, es, bev, 1)
    return vr

def stadium(bm, piv, ax, dirv, r, ext, t, mi, off=0.0, n=12, w_end=None, bev=0.0):
    """hinge cheek / lug: plate normal to ax, round end of radius r centred on piv (+ax*off), straight sides running
    ext along dirv (end width 2*w_end)."""
    w = Vector(ax).normalized(); d = Vector(dirv); d = (d - w * d.dot(w)).normalized(); u = d.cross(w)
    F = Matrix((u, d, w)).transposed()   # columns u, d(=v), w
    we = r if w_end is None else w_end
    pts = [(we, ext), (-we, ext)]
    for i in range(n + 1):
        a = math.pi + math.pi * i / n; pts.append((r * math.cos(a), r * math.sin(a)))
    # ensure CCW (u,v): pts go (+we,ext)->(-we,ext)->arc from angle pi to 2pi (left, bottom, right): CCW
    return poly_plate(bm, pts, F, Vector(piv) + w * off, t, mi, bev=bev)

def lathe(bm, c, ax, prof, n, mi, hint=None, phase=None, close0=True, close1=True):
    """revolve prof [(radius, height)] around ax through c; radius 0 ends become poles, else ngon caps."""
    F = frame(ax, hint); c = Vector(c); ph = (math.pi / n) if phase is None else phase
    rings = [[c + F @ Vector((r * math.cos(ph + 2 * math.pi * i / n), r * math.sin(ph + 2 * math.pi * i / n), h)) for i in range(n)] for r, h in prof]
    return ring_prism(bm, rings, mi, cap0=close0, cap1=close1)

def prism(bm, p0, p1, hint, hw0, hw1, mi, ch=0.3, bev=0.0, bseg=2, mid=None):
    """chamfered-rectangle (octagon) section tube from p0 to p1; hw = (half width along hint, half depth).
    ch = corner chamfer as a fraction of the smaller half width. mid = optional [(t, hw)] stations."""
    p0, p1 = Vector(p0), Vector(p1); ax = (p1 - p0); L = ax.length; F = frame(ax, hint)
    def sect(hw, z, o=(0.0, 0.0)):
        a, b = hw; k = ch * min(a, b)
        pts = [(a, -b + k), (a, b - k), (a - k, b), (-a + k, b), (-a, b - k), (-a, -b + k), (-a + k, -b), (a - k, -b)]
        return [p0 + F @ Vector((x + o[0], y + o[1], z)) for x, y in pts]
    st = [(0.0, hw0)] + (mid or []) + [(1.0, hw1)]
    rings = []
    if any(len(x) > 2 for x in st):                                     # stations with a centre offset (u, v): (t, hw, off)
        return ring_prism(bm, [sect(x[1], x[0] * L, x[2] if len(x) > 2 else (0.0, 0.0)) for x in st], mi)
    for t, hw in st:
        z = t * L
        if bev > 0 and t in (0.0, 1.0):
            inner = (hw[0] - bev, hw[1] - bev)
            if t == 0.0: rings += [sect(inner, 0.0), sect(hw, bev)]
            else: rings += [sect(hw, L - bev), sect(inner, L)]
        else: rings.append(sect(hw, z))
    return ring_prism(bm, rings, mi)

def sphere(bm, c, r, u, v, mi, R=None):
    M = Matrix.Translation(Vector(c)) @ (R.to_4x4() if R is not None else Matrix.Identity(4))
    g = bmesh.ops.create_uvsphere(bm, u_segments=u, v_segments=v, radius=r, matrix=M)
    _mat(bm, list({f for vv in g["verts"] for f in vv.link_faces}), mi); return g["verts"]


def annulus(bm, c, ax, r_in, r_out, y0, y1, n, mi, hint=None, phase=None):
    """closed ring (washer) of n sides around ax through c, spanning y0..y1 along ax. All quads."""
    F = frame(ax, hint); c = Vector(c); ph = (math.pi / n) if phase is None else phase
    prof = [(r_in, y0), (r_out, y0), (r_out, y1), (r_in, y1)]
    R = [[bm.verts.new(c + F @ Vector((r * math.cos(ph + 2 * math.pi * i / n), r * math.sin(ph + 2 * math.pi * i / n), h))) for i in range(n)] for r, h in prof]
    fs = []
    for k in range(4):
        a, b = R[k], R[(k + 1) % 4]
        for i in range(n):
            j = (i + 1) % n; fs.append(bm.faces.new((a[i], a[j], b[j], b[i])))
    _mat(bm, fs, mi); return fs

def sector(bm, c, ax, a0, a1, r_in, r_out, y0, y1, mi, hint=None):
    """flat-chord annular sector block between angles a0..a1 (radians) in frame(ax, hint)."""
    F = frame(ax, hint); c = Vector(c)
    def P(r, a, y): return c + F @ Vector((r * math.cos(a), r * math.sin(a), y))
    out = [P(r_in, a0, y0), P(r_out, a0, y0), P(r_out, a1, y0), P(r_in, a1, y0)]
    top = [P(r_in, a0, y1), P(r_out, a0, y1), P(r_out, a1, y1), P(r_in, a1, y1)]
    return ring_prism(bm, [out, top], mi)

def bar(bm, pts, side, w, h, mi):
    """4-sided bar along a polyline; w along 'side' (kept perpendicular to the path), h across; mitred at the bends."""
    pts = [Vector(p) for p in pts]; side = Vector(side).normalized(); rings = []
    for i, p in enumerate(pts):
        d0 = (pts[i] - pts[i - 1]).normalized() if i > 0 else None
        d1 = (pts[i + 1] - pts[i]).normalized() if i < len(pts) - 1 else None
        d = (d0 + d1).normalized() if (d0 and d1) else (d0 or d1)
        k = 1.0 / max(0.3, d.dot(d1 if d1 else d0)) if (d0 and d1) else 1.0
        n = d.cross(side).normalized()
        rings.append([p + side * sx * w / 2 + n * sy * h / 2 * k for sx, sy in ((1, 1), (-1, 1), (-1, -1), (1, -1))])
    return ring_prism(bm, rings, mi)

def sweep(bm, pts, hw, mi, up=None):
    """square tube (half width hw) along a polyline, frames carried along the path (no twist flips)."""
    pts = [Vector(p) for p in pts]; n = len(pts); rings = []
    tans = []
    for i in range(n):
        a = pts[max(i - 1, 0)]; b = pts[min(i + 1, n - 1)]; tans.append((b - a).normalized())
    ref = Vector(up) if up is not None else (Vector((0, 0, 1)) if abs(tans[0].z) < 0.9 else Vector((1, 0, 0)))
    side = tans[0].cross(ref)
    if side.length < 1e-6: side = tans[0].cross(Vector((1, 0, 0)) if abs(tans[0].x) < 0.9 else Vector((0, 0, 1)))
    side.normalize()
    for i, p in enumerate(pts):
        t = tans[i]; side = (side - t * side.dot(t)).normalized(); nn = t.cross(side)
        rings.append([p + side * hw * a + nn * hw * b for a, b in ((1, 1), (-1, 1), (-1, -1), (1, -1))])
    return ring_prism(bm, rings, mi)

def seg_for(r):
    return 12 if r >= 0.03 else (8 if r >= 0.011 else 6)

# ---------------------------------------------------------------- weld: exact boolean self-union of every shell in the part
def weld(obj, bm, dissolve_deg=0.5):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    print('PREWELD', obj.name, sum(len(f.verts) - 2 for f in bm.faces))
    me = obj.data; bm.to_mesh(me); bm.free()
    far = bpy.data.objects.get("_far_cube")
    if far is None:
        fm = bpy.data.meshes.new("_far_cube"); b2 = bmesh.new(); bmesh.ops.create_cube(b2, size=0.01, matrix=Matrix.Translation((50, 50, 50))); b2.to_mesh(fm); b2.free()
        far = bpy.data.objects.new("_far_cube", fm); bpy.context.scene.collection.objects.link(far)
    for m in list(obj.modifiers): obj.modifiers.remove(m)
    md = obj.modifiers.new("weld", "BOOLEAN"); md.operation = "UNION"; md.solver = "EXACT"; md.use_self = True; md.object = far
    try: md.material_mode = "INDEX"
    except Exception: pass
    dg = bpy.context.evaluated_depsgraph_get(); ev = obj.evaluated_get(dg)
    nm = bpy.data.meshes.new_from_object(ev); obj.modifiers.remove(md)
    b = bmesh.new(); b.from_mesh(nm); bpy.data.meshes.remove(nm)
    W = obj.matrix_world.inverted() @ Vector((50, 50, 50))
    bmesh.ops.delete(b, geom=[v for v in b.verts if (v.co - W).length < 0.05], context="VERTS")
    clean(b, dissolve_deg)
    b.to_mesh(me); b.free(); me.update()
    return me

def cut(obj, cutters, op="DIFFERENCE"):
    """exact boolean of obj with temp objects built from the given bmeshes (each closed)."""
    tmp = []
    for i, cb in enumerate(cutters):
        m = bpy.data.meshes.new(f"_cut{i}"); cb.to_mesh(m); cb.free(); t = bpy.data.objects.new(f"_cut{i}", m)
        bpy.context.scene.collection.objects.link(t); t.matrix_world = obj.matrix_world.copy(); tmp.append(t)
    bpy.context.view_layer.update()
    for t in tmp:
        md = obj.modifiers.new("cut", "BOOLEAN"); md.operation = op; md.solver = "EXACT"; md.object = t
        try: md.material_mode = "INDEX"
        except Exception: pass
        dg = bpy.context.evaluated_depsgraph_get(); nm = bpy.data.meshes.new_from_object(obj.evaluated_get(dg)); obj.modifiers.remove(md)
        old = obj.data; obj.data = nm; nm.materials.clear()
        for mm in old.materials: nm.materials.append(mm)
        bpy.data.meshes.remove(old) if old.users == 0 else None
    for t in tmp:
        me = t.data; bpy.data.objects.remove(t); bpy.data.meshes.remove(me)
    b = bmesh.new(); b.from_mesh(obj.data); clean(b); b.to_mesh(obj.data); b.free()

def clean(b, dissolve_deg=0.5):
    bmesh.ops.remove_doubles(b, verts=b.verts, dist=2e-5)
    bmesh.ops.dissolve_degenerate(b, edges=b.edges, dist=2e-5)
    if dissolve_deg > 0:
        bmesh.ops.dissolve_limit(b, angle_limit=math.radians(dissolve_deg), use_dissolve_boundaries=False, verts=b.verts, edges=b.edges, delimit={"MATERIAL"})
    # remove verts that sit in the middle of a straight edge run (left by the boolean) when they have only 2 edges
    for _ in range(3):
        kill = [v for v in b.verts if len(v.link_edges) == 2 and abs((v.link_edges[0].other_vert(v).co - v.co).normalized().dot((v.link_edges[1].other_vert(v).co - v.co).normalized()) + 1) < 1e-4]
        if not kill: break
        bmesh.ops.dissolve_verts(b, verts=kill)
    bmesh.ops.delete(b, geom=[v for v in b.verts if not v.link_faces], context="VERTS")
    bmesh.ops.recalc_face_normals(b, faces=b.faces)

def stats(obj):
    b = bmesh.new(); b.from_mesh(obj.data); seen = set(); shells = 0
    for v in b.verts:
        if v in seen: continue
        shells += 1; st = [v]
        while st:
            x = st.pop()
            if x in seen: continue
            seen.add(x); st.extend(e.other_vert(x) for e in x.link_edges)
    nonman = sum(1 for e in b.edges if not e.is_manifold); tris = sum(len(f.verts) - 2 for f in b.faces)
    ng = sum(1 for f in b.faces if len(f.verts) > 4)
    # thin faces: min height of each triangle fan piece is hard; report faces whose area/perimeter^2 is tiny (slivers)
    sl = 0
    for f in b.faces:
        p = f.calc_perimeter(); a = f.calc_area()
        if p > 0 and a / (p * p) < 0.004 and p > 0.01: sl += 1
    b.free(); return {"tris": tris, "shells": shells, "nonmanifold_edges": nonman, "ngons": ng, "slivers": sl}

# ---------------------------------------------------------------- checks
def bvh_world(o):
    b = bmesh.new(); b.from_mesh(o.data); b.transform(o.matrix_world); b.normal_update()
    t = BVHTree.FromBMesh(b); pts = [v.co.copy() for v in b.verts] + [(l[0].vert.co + l[1].vert.co + l[2].vert.co) / 3 for l in b.calc_loop_triangles()]   # triangle centres (an ngon's centre can fall in its hole)
    b.free(); return t, pts

DIRS = [Vector((0.5773, 0.5774, 0.5773)), Vector((-0.31, 0.83, -0.46)).normalized(), Vector((0.12, -0.36, 0.92)).normalized()]
def inside(t, p):
    votes = 0
    for d in DIRS:
        q = p.copy(); n = 0
        for _ in range(64):
            h = t.ray_cast(q, d)
            if h[0] is None: break
            n += 1; q = h[0] + d * 1e-6
        votes += n % 2
    return votes >= 2

def penetration(ta, pa, tb, pb):
    """max depth (m) of a's sample points inside b and b's inside a."""
    m = 0.0
    for t, pts in ((tb, pa), (ta, pb)):
        for p in pts:
            hit = t.find_nearest(p)
            if hit[0] is None: continue
            if hit[3] < 2e-4: continue     # on the surface = contact
            if (p - hit[0]).dot(hit[1]) < 0 and inside(t, p): m = max(m, hit[3])     # behind the nearest face AND odd ray parity
    return m

def gap(ta, pa, tb, pb):
    return min(min(tb.find_nearest(p)[3] for p in pa), min(ta.find_nearest(p)[3] for p in pb))
