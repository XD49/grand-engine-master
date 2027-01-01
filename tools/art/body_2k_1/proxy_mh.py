# BODY-2K-1 proxy test: MakeHuman's own CC0 low-poly proxies (official system asset pack, 2020 CC0 headers), placed
# the way MakeHuman places them: each proxy vertex = weighted sum of 3 base-mesh vertices + an offset scaled by the
# body's size. So a proxy follows whatever the MakeHuman body does: as is (uniform scale to v03 height) or fitted to
# the v03 joints (body_mh.fit_body).
import bpy, bmesh, math
from mathutils import Vector
import mh_base
PX = "D:/Game Dev/art-out/body-2k-1/src/mh_sysassets_cc0/proxymeshes/"

def read_proxy(name):
    ref, sc, mode = [], {}, None
    for ln in open(PX + name + "/" + name + ".proxy", encoding="utf8"):
        t = ln.split()
        if not t or t[0].startswith("#"): continue
        if t[0] in ("x_scale", "y_scale", "z_scale"): sc[t[0][0]] = (int(t[1]), int(t[2]), float(t[3])); continue
        if t[0] == "verts": mode = "v"; continue
        if mode == "v":
            if len(t) == 9 and t[0].isdigit(): ref.append(([int(x) for x in t[:3]], [float(x) for x in t[3:6]], [float(x) for x in t[6:9]]))
            elif len(t) == 1 and t[0].isdigit(): ref.append(([int(t[0])] * 3, [1.0, 0, 0], [0, 0, 0]))
            else: mode = None
    V, F = [], []
    for ln in open(PX + name + "/" + name + ".obj", encoding="utf8"):
        if ln.startswith("f "): F.append([int(x.split("/")[0]) - 1 for x in ln.split()[1:]])
        elif ln.startswith("v "): V.append(1)
    assert len(V) == len(ref), (len(V), len(ref))
    return ref, sc, F

def build(col, name, body, raw_vs, remap, k=1.0):
    """body: loaded MakeHuman object (world, z-up, faces -y), in its current shape. raw_vs: MH y-up coords of base
    verts (for helper verts missing from body). k: world metres per MH unit for the offsets."""
    ref, sc, F = read_proxy(name); miss = [0]
    def P(i):
        if i in remap: return body.data.vertices[remap[i]].co.copy()
        miss[0] += 1; p = raw_vs[i]; return Vector((p[0], -p[2], p[1])) * k
    def axis_scale(a):                                                   # MakeHuman: |v1 - v2| along the axis / reference
        i1, i2, den = sc[a]; p1, p2 = P(i1), P(i2)
        d = {"x": abs(p1.x - p2.x), "y": abs(p1.z - p2.z), "z": abs(p1.y - p2.y)}[a]      # MH y = world z, MH z = world -y
        return d / den
    sx, sy, sz = axis_scale("x"), axis_scale("y"), axis_scale("z")
    co = []
    for ix, w, d in ref:
        p = sum((P(i) * wi for i, wi in zip(ix, w)), Vector())
        co.append(p + Vector((d[0] * sx, -d[2] * sz, d[1] * sy)))
    me = bpy.data.meshes.new(name); me.from_pydata(co, [], F); me.update()
    ob = bpy.data.objects.new(name, me); col.objects.link(ob)
    for p in me.polygons: p.use_smooth = False
    build.refs = [[remap.get(i) for i in ix] for ix, w, d in ref]
    print("PROXY", name, "verts", len(co), "tris", sum(len(f) - 2 for f in F), "helper refs", miss[0], "scales", round(sx, 4), round(sy, 4), round(sz, 4))
    return ob

def to_height(ob, top=1.783):
    """As-is placement: uniform scale so the head top is at v03's head top, feet on the floor, centred on x."""
    zs = [v.co.z for v in ob.data.vertices]; z0, z1 = min(zs), max(zs); s = top / (z1 - z0)
    for v in ob.data.vertices: v.co = Vector((v.co.x * s, v.co.y * s, (v.co.z - z0) * s))
    ob.data.update(); return s

def cut_head(ob, z=1.50, r=0.10, cy=-0.01, refs=None, dom=None):
    """Remove the proxy's own head: every vertex MakeHuman's weights give mostly to the head (jaw, chin), then what is
    above the neck cut inside the neck radius (all above z + 0.035)."""
    bm = bmesh.new(); bm.from_mesh(ob.data); bm.verts.ensure_lookup_table()
    if refs and dom:
        hd = [bm.verts[k] for k, rr in enumerate(refs) if sum(1 for i in rr if dom.get(i) == "head") >= 2]
        bmesh.ops.delete(bm, geom=hd, context="VERTS"); print("proxy head verts removed by weight", len(hd))
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, z), plane_no=(0, 0, 1))
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z > z + 1e-5 and (math.hypot(v.co.x, v.co.y - cy) < r or v.co.z > z + 0.035)], context="VERTS")
    for f in bm.faces: f.smooth = False
    bm.to_mesh(ob.data); bm.free()
