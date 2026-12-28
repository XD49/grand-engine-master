# ART-MAST-1: the broken mast that marks the nearest hand way, two looks, about 10 m over the snow. Metres, z = 0 is the snow, 1.3 m more goes under it, front to -Y.
# Export: blender -b --factory-startup -P mast.py -- <folder>      one FBX for each look: the steel, its snow foot, COL_ (solid) and LIGHT_ (an empty point: the place for the lamp's light)
# No new pictures: the shared trim-steel and plate pictures (2 m a tile, 64 px/m), made darker by the material (colour x 0.6).
import math, random; from mathutils import Vector as V, Matrix
PL, TR, SN = 0, 1, 2
class Shape:
    def __init__(s): s.v, s.F, s.uv, s.mi, s.warp = [], [], [], [], lambda p: p
    def face(s, pts, uv, m=TR): i = len(s.v); s.v += [tuple(s.warp(V(p))) for p in pts]; s.F.append(tuple(range(i, i+len(pts)))); s.uv.append([(a/2, b/2) for a, b in uv]); s.mi.append(m)
    def beam(s, a, b, w, h=None, m=TR, v0=.01, ends=True, up=(0, 0, 1), b2=None):
        """a square bar from a to b; b2 = its size at b"""
        a, b = V(a), V(b); h = h or w; d = (b-a).normalized(); up = V(up) if abs(d.dot(V(up))) < .95 else V((0, 1, 0)); x = d.cross(up).normalized(); y = x.cross(d); L = (b-a).length; k = (b2 or w)/w
        R = [[c+x*p*w/2*q+y*r*h/2*q for p, r in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for c, q in ((a, 1), (b, k))]
        for i in range(4): j = (i+1) % 4; e = w if i % 2 == 0 else h; s.face([R[0][j], R[0][i], R[1][i], R[1][j]], [(0, v0+e), (0, v0), (L, v0), (L, v0+e)], m)
        if ends: s.face(R[0], [(0, v0), (w, v0), (w, v0+h), (0, v0+h)], m); s.face(R[1][::-1], [(0, v0), (w, v0), (w, v0+h), (0, v0+h)], m)
    def tube(s, rings, n=8, m=PL, flat=.36, inside=False, u0=0.):
        """rings = [(z or list of z, radius)]; eight sides, the corner sides narrower than the four broad ones"""
        def ring(z, r): A = [math.pi/4*(i//2*2)+(-flat if i % 2 == 0 else flat)-math.pi/2 for i in range(8)] if n == 8 else [2*math.pi*i/n for i in range(n)]; return [V((r*math.cos(a), r*math.sin(a), z[i] if isinstance(z, (list, tuple)) else z)) for i, a in enumerate(A)]
        P = [ring(*q) for q in rings]; per = [0]
        for i in range(n): per.append(per[-1]+(P[0][(i+1) % n]-P[0][i]).length)
        for A, B in zip(P, P[1:]):
            for i in range(n):
                j = (i+1) % n; q = [A[i], A[j], B[j], B[i]]; u = [(per[i]+u0, A[i].z), (per[i+1]+u0, A[j].z), (per[i+1]+u0, B[j].z), (per[i]+u0, B[i].z)]
                s.face(q[::-1] if inside else q, u[::-1] if inside else u, m)
        return P
    def lid(s, ring, m=TR, down=False): r = ring[::-1] if down else ring; s.face(r, [(p.x+1, p.y+1.5) for p in r], m)
    def lamp(s, p):
        """an empty lamp housing with a cage, standing on p, clear of the steel; the light sits in the middle of the cage"""
        p = V(p); q = lambda x, y, z: p+V((x, y, z)); s.beam(q(0, 0, -.02), q(0, 0, .14), .30, v0=.25); s.beam(q(0, 0, .52), q(0, 0, .60), .30, v0=.25)
        for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1)): s.beam(q(x*.11, y*.11, .14), q(x*.11, y*.11, .52), .035, ends=False)
        return q(0, 0, .33)
def bend(z0, ang, axis, lean, lax):
    """a kink at height z0, then the whole mast leans"""
    K, Q = Matrix.Rotation(math.radians(ang), 3, axis), Matrix.Rotation(math.radians(lean), 3, lax); c = V((0, 0, z0))
    return lambda p: Q @ (c+K @ (p-c) if p.z > z0 else p)
def drift(s, r0, seed):
    """the snow foot: blown up on one side, a hollow scoured on the other"""
    r = random.Random(seed); n, R = 12, (.30, .75, 1.35, 2.3, 3.4); P = []
    for k, d in enumerate(R):
        for i in range(n): a = 2*math.pi*i/n; lee = .5+.5*math.cos(a-2.4); q = d*(1+.55*lee*(k > 1))*(1+r.uniform(-.07, .07))+r0*.4; h = (.75*lee+.10, .72*lee+.05, .48*lee-.02, .16*lee, -.18)[k]; P.append(V((q*math.cos(a), q*math.sin(a), h)))
    for k in range(4):
        for i in range(n): j = (i+1) % n; q = [P[k*n+i], P[(k+1)*n+i], P[(k+1)*n+j], P[k*n+j]]; s.face(q, [(0, 0)]*4, SN)
def look_a():
    """A: a plated ship's mast, kinked and leaning, its yard snapped on one side, the head torn open"""
    s = Shape(); s.warp = bend(6.7, 11, "Y", 7, V((.35, 1, 0)))
    s.tube([(-1.3, .60), (3.15, .50)]); a = s.tube([(3.02, .60), (3.34, .60)], m=TR, u0=.1); s.lid(a[1]); s.lid(a[0], down=True)
    s.tube([(3.3, .43), (6.45, .37)], u0=.5); a = s.tube([(6.3, .47), (6.6, .47)], m=TR); s.lid(a[1]); s.lid(a[0], down=True)
    top = [10.05, 9.75, 9.1, 8.75, 8.95, 8.55, 9.3, 9.95]; s.tube([(6.55, .32), (8.4, .29)], u0=.9); s.tube([(8.4, .29), (top, .36)], u0=.9); s.tube([(8.35, .25), ([z-.03 for z in top], .33)], m=TR, inside=True); b = s.tube([(8.35, .25), (8.36, .25)], m=TR, inside=True); s.lid(b[1])
    s.beam((.1, 0, 7.75), (2.9, 0, 8.05), .28, v0=.01, b2=.22); s.beam((.25, 0, 6.6), (1.7, 0, 7.82), .13, v0=.03)                  # one arm holds, the other sits lower and has snapped: never a cross
    s.beam((-.2, 0, 5.2), (-1.75, 0, 5.35), .28, v0=.01); s.beam((-1.62, .03, 5.42), (-2.15, .15, 3.75), .25, v0=.01, b2=.18); s.beam((0, -.12, 7.75), (0, -.62, 7.75), .42, .5, v0=.55)
    li = s.lamp((2.75, 0, 8.17)); w = s.warp
    s.warp = lambda p: p; q = w(V((0, .3, 6.5))); s.beam(q, (1.6, 5.2, -.3), .055, ends=False); q = w(V((-.3, 0, 6.5))); m = V((q.x-.75, q.y-.35, 3.1)); s.beam(q, m, .055, ends=False); s.beam(m, (m.x-.1, m.y-.1, 1.0), .055, ends=False)          # one stay still holds, one hangs loose
    n = len(s.F); drift(s, .55, 3); return s, w(li), n, [((0, 0, -1.3), .62, 6.6, .42), ((0, 0, 6.6), .40, 8.9, .34)], w
def look_b():
    """B: a lattice radio mast, bent over at the top, half its skin torn off, a broken dish still on it"""
    s = Shape(); s.warp = bend(6.9, -9, V((.3, 1, 0)), 6, V((-.3, -1, 0))); W = lambda z: .82-.052*max(z, 0); C = ((-1, -1), (1, -1), (1, 1), (-1, 1)); Z = [0, 1.7, 3.4, 5.1, 6.9, 8.4]; T = [10.0, 9.0, 8.55, 9.3]
    p = lambda i, z: V((C[i % 4][0]*W(z), C[i % 4][1]*W(z), z))
    for i in range(4):
        q = [-1.3]+Z[1:5]+[T[i]]
        for a, b in zip(q, q[1:]): s.beam(p(i, a), p(i, b), .19, v0=.01, ends=b == T[i])
        for k in range(5):
            a, b = Z[k], Z[k+1]; s.beam(p(i, b), p(i+1, b), .12, v0=.03, ends=False)
            if (i, k) not in ((2, 4), (1, 3)): s.beam(p(i+(k+i) % 2, a), p(i+1-(k+i) % 2, b), .10, v0=.03, ends=False)
    def skin(i, a, b, f0=0., f1=1., off=.10, cut=0.):                                     # a plate on side i from height a to b
        n = V((C[i][0]+C[(i+1) % 4][0], C[i][1]+C[(i+1) % 4][1], 0)).normalized()*off; g = lambda f, z, e: p(i, z).lerp(p(i+1, z), f)+n*e; o = [(f0, a), (f1, a), (f1, b-cut), (f0, b)]
        for e, r in ((1.35, 1), (1, -1)): s.face([g(*q, e) for q in o][::r], [((f+i)*1.4, z) for f, z in o][::r], PL)
        for j in range(4): k = (j+1) % 4; s.face([g(*o[j], 1), g(*o[k], 1), g(*o[k], 1.35), g(*o[j], 1.35)], [(0, .3), (1, .3), (1, .34), (0, .34)])
    skin(0, -.6, 1.7); skin(0, 1.74, 3.4, 0, 1, cut=.5); skin(3, -.6, 3.4, cut=.9); skin(1, -.6, 1.6, 0, .7, cut=.4); skin(3, 3.44, 5.1, .35, 1); skin(0, 5.1, 6.9, .0, .62, cut=.45); skin(2, .3, 1.7, .2, 1)
    # the dish: ten sides, two gone; a shallow bowl with a rim, facing out and a little down
    c = V((0, -W(8)-.55, 7.75)); N = 12; gone = (2, 3); R = Matrix.Rotation(math.radians(14), 3, "X"); f = lambda r, a, y: c+R @ V((r*math.cos(a), y, r*math.sin(a)))
    for i in range(N):
        if i in gone: continue
        a, b = 2*math.pi*i/N, 2*math.pi*(i+1)/N; k = 1.25 if i not in (1, 4) else 1.12
        for y, r in ((0, 1), (.07, -1)):
            for r0, r1, y0, y1 in ((.0, .55, .30, .22), (.55, k, .22, -.10)): q = [f(r0, a, y0+y), f(r1, a, y1+y), f(r1, b, y1+y), f(r0, b, y0+y)]; q = q if r0 else q[1:]; s.face(q[::r], [(t.x+1, t.z-6.2) for t in q][::r])
        s.face([f(k, a, -.10), f(k, a, -.03), f(k, b, -.03), f(k, b, -.10)], [(a, .3), (a, .35), (b, .35), (b, .3)])
    s.beam(c+V((0, .3, 0)), (0, -W(8)+.1, 7.9), .30, v0=.25); s.beam(c+V((0, .2, -.1)), (0, -W(7), 6.95), .12, v0=.03); s.beam(c+V((0, .22, 0)), c+V((0, -.62, -.16)), .07)
    a = p(0, 9.72); s.beam(a, a+V((-.62, 0, .10)), .12, v0=.03); li = s.lamp(a+V((-.5, 0, .15))); w = s.warp
    s.warp = lambda p: p; q = w(p(2, 6.9)); s.beam(q, (4.0, 4.4, -.3), .055, ends=False); q = w(p(1, 8.3)); m = V((q.x+.35, q.y-.2, 5.2)); s.beam(q, m, .055, ends=False); s.beam(m, (m.x+.05, m.y, 3.0), .055, ends=False)
    n = len(s.F); drift(s, .95, 8); return s, w(li), n, [((0, 0, -1.3), 1.25, 6.9, .72), ((0, 0, 6.9), .72, 9.0, .55)], w
LOOKS = dict(A=look_a, B=look_b)
def solid(boxes, warp):
    s = Shape(); s.warp = warp
    for (x, y, z), r0, z1, r1 in boxes: s.beam((x, y, z), (x, y, z1), r0*2, b2=r1*2)
    return s
def make(k, mats, link, name=None):
    """-> steel object, snow object, place of the light"""
    import bpy; s, li, n, boxes, w = LOOKS[k](); out = []
    for tag, r in (("", range(n)), ("_Snow", range(n, len(s.F)))):
        ix = {}; F = [[ix.setdefault(i, len(ix)) for i in s.F[f]] for f in r]; me = bpy.data.meshes.new(f"Crash_Mast_{k}{tag}"); me.from_pydata([s.v[i] for i in ix], [], F); a, b = me.uv_layers.new(name="tile"), me.uv_layers.new(name="macro"); use = sorted({s.mi[f] for f in r}); [me.materials.append(mats[m]) for m in use]
        for p, f in zip(me.polygons, r):
            p.material_index = use.index(s.mi[f]); p.use_smooth = s.mi[f] == SN
            for l, u in zip(p.loop_indices, s.uv[f]): c = me.vertices[me.loops[l].vertex_index].co; a.data[l].uv = u; b.data[l].uv = ((c.x+c.y*.7+3.3)/7.3, c.z/7.3)
        if tag: import bmesh; q = bmesh.new(); q.from_mesh(me); bmesh.ops.remove_doubles(q, verts=q.verts, dist=.001); bmesh.ops.recalc_face_normals(q, faces=q.faces); q.to_mesh(me); q.free()
        o = bpy.data.objects.new(me.name, me); link(o); out.append(o)
    return (*out, li, solid(boxes, w))
if __name__ == "__main__":
    import bpy, sys, os; O = sys.argv[sys.argv.index("--")+1]; os.makedirs(O, exist_ok=True); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader")]; L = bpy.context.scene.collection.objects.link
    for k in "AB":
        a, b, li, so = make(k, ms, L); me = bpy.data.meshes.new("COL"); me.from_pydata(so.v, [], so.F); c = bpy.data.objects.new("COL_"+a.name, me); L(c); e = bpy.data.objects.new("LIGHT_"+a.name, None); e.location = li; L(e); T = [a, b, c, e]; bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T]
        for o in T[:3]: o.data.calc_loop_triangles(); print("MAST", o.name, "tris", len(o.data.loop_triangles), "z %.2f to %.2f" % (min(v.co.z for v in o.data.vertices), max(v.co.z for v in o.data.vertices)), "size", [round(q, 2) for q in o.dimensions])
        print("LIGHT", k, [round(q, 2) for q in li]); bpy.ops.export_scene.fbx(filepath=f"{O}/Crash_Mast_{k}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
