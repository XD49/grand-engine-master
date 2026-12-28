# shared rig helpers for rig9 / poses9 (exec'd inside Blender on the rig file).
# Contact test = interpenetration VOLUME between two parts, measured by sampling points inside both (islands = the
# primitives a part was joined from). A pose is clean when no pair gains more than TOL over its rest-pose overlap
# (pins sitting in their cheeks are in the rest overlap and stay constant while the joint turns).
import bpy, math
from mathutils import Vector, Quaternion, Matrix
from mathutils.bvhtree import BVHTree
OB = bpy.data.objects
AXV = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}
J = [o for o in OB if o.type == "MESH" and "joint_kind" in o]
ROT = [o for o in J if o["joint_kind"] in ("hinge", "swivel")]
SOLID = [o for o in J if o["joint_kind"] != "stretch"]
TOL = 4e-7                      # 0.4 cm3 of new interpenetration
def axis(o): a = o["joint_axis"]; return AXV[a[1]] * (1 if a[0] == "+" else -1)
def setj(o, deg): o.rotation_quaternion = Quaternion(o["rest_q"]) @ Quaternion(axis(o), math.radians(deg))
def reset():
    for o in J: o.rotation_quaternion = Quaternion(o["rest_q"]); o.location = Vector(o["rest_loc"])
def upd(): bpy.context.view_layer.update()
ISL = {}
def islands(o):
    if o.name in ISL: return ISL[o.name]
    me = o.data; par = list(range(len(me.vertices)))
    def f(i):
        while par[i] != i: par[i] = par[par[i]]; i = par[i]
        return i
    for e in me.edges:
        a, b = f(e.vertices[0]), f(e.vertices[1])
        if a != b: par[a] = b
    grp = {}
    for p in me.polygons: grp.setdefault(f(p.vertices[0]), []).append(p)
    out = []
    for g, polys in grp.items():
        vids = sorted({v for p in polys for v in p.vertices}); idx = {v: i for i, v in enumerate(vids)}
        co = [me.vertices[v].co.copy() for v in vids]
        t = BVHTree.FromPolygons(co, [tuple(idx[v] for v in p.vertices) for p in polys])
        mn = Vector([min(c[i] for c in co) for i in range(3)]); mx = Vector([max(c[i] for c in co) for i in range(3)])
        out.append((t, mn, mx, co))
    ISL[o.name] = out; return out
def wbox_isl(o, isl):
    M = o.matrix_world; pts = [M @ c for c in isl[3]]
    return Vector([min(p[i] for p in pts) for i in range(3)]), Vector([max(p[i] for p in pts) for i in range(3)])
_RD = Vector((0.31, 0.17, 1.0)).normalized()
def inside(isl, q):
    """ray parity (robust on concave islands; the old nearest-normal test gave false hits on his concave boxes)"""
    t = isl[0]; mn, mx = isl[1], isl[2]
    if not all(mn[k] - 1e-6 <= q[k] <= mx[k] + 1e-6 for k in range(3)): return False
    n = 0; o = Vector(q)
    for _ in range(16):
        loc, nrm, _i, d = t.ray_cast(o, _RD)
        if loc is None: break
        n += 1; o = loc + _RD * 1e-6
    return n % 2 == 1
PINS = {}
def _find_pins():
    """small rod islands holding a parent-child joint: a pin may turn inside its own lugs (found once, at rest)."""
    reset(); upd()
    for ch in SOLID:
        par = ch.parent
        if par is None or par not in SOLID: continue
        P = Vector(ch["pivot_world"])
        for o, oth in ((ch, par), (par, ch)):
            Mi = o.matrix_world.inverted()
            ks = {k for k, isl in enumerate(islands(o)) if len(isl[3]) <= 16 and inside(isl, Mi @ P)}
            if ks: PINS[(o.name, oth.name)] = ks
def pair_vol(a, b):
    """interpenetration volume (m3) between parts a and b in the current pose (joint pins ignored)."""
    upd(); Ma, Mb = a.matrix_world, b.matrix_world; Mai, Mbi = Ma.inverted(), Mb.inverted()
    pa, pb = PINS.get((a.name, b.name)), PINS.get((b.name, a.name))
    IA = [(i, *wbox_isl(a, i)) for k, i in enumerate(islands(a)) if not pa or k not in pa]; IB = [(i, *wbox_isl(b, i)) for k, i in enumerate(islands(b)) if not pb or k not in pb]
    if not IA or not IB: return 0.0
    amn = Vector([min(x[1][k] for x in IA) for k in range(3)]); amx = Vector([max(x[2][k] for x in IA) for k in range(3)])
    IB = [x for x in IB if all(x[1][k] <= amx[k] and x[2][k] >= amn[k] for k in range(3))]
    vol = 0.0
    for ia, an, ax in IA:
        for ib, bn, bx in IB:
            lo = Vector([max(an[k], bn[k]) for k in range(3)]); hi = Vector([min(ax[k], bx[k]) for k in range(3)])
            ext = hi - lo
            if min(ext) <= 0: continue
            h = max(0.0015, (ext.x * ext.y * ext.z / 1500) ** (1 / 3)); n = [max(1, int(ext[k] / h)) for k in range(3)]
            c = 0
            for i in range(n[0]):
                for j in range(n[1]):
                    for k in range(n[2]):
                        p = lo + Vector(((i + 0.5) * ext.x / n[0], (j + 0.5) * ext.y / n[1], (k + 0.5) * ext.z / n[2]))
                        if inside(ia, Mai @ p) and inside(ib, Mbi @ p): c += 1
            vol += c * ext.x * ext.y * ext.z / (n[0] * n[1] * n[2])
    return vol
def bbox_hit(a, b):
    def bb(o):
        M = o.matrix_world; pts = [M @ Vector(c) for c in o.bound_box]
        return Vector([min(p[i] for p in pts) for i in range(3)]), Vector([max(p[i] for p in pts) for i in range(3)])
    (a0, a1), (b0, b1) = bb(a), bb(b)
    return all(a0[k] <= b1[k] and a1[k] >= b0[k] for k in range(3))
REST = {}
_find_pins()
REL = {}
def _rel(A, Bo): return A.matrix_world.inverted() @ Bo.matrix_world
def _same(m1, m2): return all(abs(m1[i][j] - m2[i][j]) < 1e-5 for i in range(4) for j in range(4))
def vols(pairs):
    """overlap per pair; a pair whose relative placement equals rest keeps its rest value (rigid: no change, no sampling noise)"""
    upd(); out = {}
    for a, b in pairs:
        A, Bo = OB[a], OB[b]; r = _rel(A, Bo)
        if (a, b) in REL and (a, b) in REST and REST[(a, b)] is not None and _same(r, REL[(a, b)]): out[(a, b)] = REST[(a, b)]; continue
        out[(a, b)] = pair_vol(A, Bo) if bbox_hit(A, Bo) else 0.0
    return out
def new_hits(pairs):
    v = vols(pairs); bad = {}
    for k, x in v.items():
        r = REST.get(k)
        if r is None: REST[k] = r = None
        if r is not None and x - r > TOL: bad[k] = round((x - r) * 1e6, 2)
    return bad
def rest_of(pairs):
    reset(); upd(); missing = [p for p in pairs if p not in REST]
    REST.update(vols(missing))
    for a, b in missing: REL[(a, b)] = _rel(OB[a], OB[b])
def subtree(o):
    s = {o.name}
    for c in o.children_recursive:
        if c.type == "MESH" and c.get("joint_kind") != "stretch": s.add(c.name)
    return s
def wp(o, local=(0, 0, 0)): return o.matrix_world @ Vector(local)
