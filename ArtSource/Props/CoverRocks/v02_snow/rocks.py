# ART-ROCK-1b: same shapes and same picture layout as v01 (read from its .blend); only the SNOW picture is new: no white band at the foot.
# ART-ROCK-1: cover rocks. 5 big ones (hide a standing man) and 2 low ones (hide a crouching man). Frost-split layers, one closed mesh each.
#   blender -b --factory-startup -P rocks.py -- [shape|all]      shape = meshes only (.blend), all = also bakes the two pictures and exports
# Metres, Z up, pivot on the ground in the middle, 0.5 m of root under the ground for slopes. The windward (snowy) side is -Y in Blender = -Z in Unity.
import bpy, bmesh, math, random, os, sys, json
import numpy as np
from mathutils import Vector as V, Matrix, Euler
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree
H = os.path.dirname(os.path.abspath(__file__)); ROOT = -.5; PXM = 64; MODE = sys.argv[sys.argv.index("--")+1] if "--" in sys.argv else "all"
def slab(c, s, tilt, seed, cuts=7, bev=.06):
    """a box chipped by random planes at its corners and edges, edges worn"""
    R = random.Random(seed); b = bmesh.new(); bmesh.ops.create_cube(b, size=1)
    for v in b.verts: v.co = V((v.co.x*s[0]*R.uniform(.88, 1.08), v.co.y*s[1]*R.uniform(.88, 1.08), v.co.z*s[2]*R.uniform(.92, 1.06)))
    for i in range(cuts):
        a = i*2.399+R.uniform(-.5, .5); e = R.uniform(-.25, .95); n = V((math.cos(a)*math.cos(e), math.sin(a)*math.cos(e), math.sin(e))).normalized()
        n = V((n.x/s[0], n.y/s[1], n.z/s[2])).normalized(); far = max(v.co.dot(n) for v in b.verts); near = min(v.co.dot(n) for v in b.verts); d = far-(far-near)*R.uniform(.07, .19)
        g = bmesh.ops.bisect_plane(b, geom=b.verts[:]+b.edges[:]+b.faces[:], plane_co=n*d, plane_no=n, clear_outer=True); ed = [x for x in g["geom_cut"] if isinstance(x, bmesh.types.BMEdge)]
        if ed: bmesh.ops.contextual_create(b, geom=ed)
    bmesh.ops.remove_doubles(b, verts=b.verts, dist=.05); bmesh.ops.bevel(b, geom=[e for e in b.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > .45], offset=bev, segments=1, affect="EDGES", clamp_overlap=True)
    bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.transform(Matrix.Translation(V(c)) @ Euler([math.radians(t) for t in tilt]).to_matrix().to_4x4()); me = bpy.data.meshes.new("s"); b.to_mesh(me); b.free(); o = bpy.data.objects.new("s", me); bpy.context.scene.collection.objects.link(o); return o
def rock(name, parts):
    obs = [slab(*p) for p in parts]; a = obs[0]
    big = bpy.data.meshes.new("cut"); bb = bmesh.new(); bmesh.ops.create_cube(bb, size=40, matrix=Matrix.Translation((0, 0, 20+ROOT))); bb.to_mesh(big); cut = bpy.data.objects.new("cut", big); bpy.context.scene.collection.objects.link(cut)
    for o, op in [(o, "UNION") for o in obs[1:]]+[(cut, "INTERSECT")]:
        m = a.modifiers.new("b", "BOOLEAN"); m.object = o; m.operation = op; m.solver = "EXACT"; bpy.context.view_layer.objects.active = a; bpy.ops.object.modifier_apply(modifier="b"); bpy.data.objects.remove(o)
    b = bmesh.new(); b.from_mesh(a.data); bmesh.ops.remove_doubles(b, verts=b.verts, dist=.03); bmesh.ops.dissolve_limit(b, angle_limit=math.radians(4), verts=b.verts, edges=b.edges); bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.dissolve_degenerate(b, dist=.02, edges=b.edges); bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.recalc_face_normals(b, faces=b.faces)
    up = [v.co for v in b.verts if v.co.z > .05]; cx = (min(v.x for v in up)+max(v.x for v in up))/2; cy = (min(v.y for v in up)+max(v.y for v in up))/2; bmesh.ops.translate(b, verts=b.verts, vec=(-cx, -cy, 0)); b.to_mesh(a.data); a.name = a.data.name = name
    print("ROCK", name, "tris", len(b.faces), "open", sum(not e.is_manifold for e in b.edges), "area %.0f" % sum(f.calc_area() for f in b.faces), "size", [round(max(v[i] for v in up)-min(v[i] for v in up), 2) for i in range(3)], "high %.2f" % max(v.z for v in up)); b.free(); return a
# centre, size, tilt in degrees, seed, cuts, worn edge
SET = {
 "CoverRock_A": [((0, 0, .9), (5.0, 3.3, 3.2), (4, -6, 0), 3, 13, .10), ((-.5, .15, 2.75), (3.7, 2.7, 2.0), (6, -10, 14), 8, 11, .09), ((1.9, -.7, .7), (2.3, 2.5, 2.6), (-8, 10, 25), 21, 7, .08), ((-2.4, -.9, .1), (1.7, 1.5, 1.6), (12, -8, 40), 5, 6, .07)],
 "CoverRock_B": [((0, 0, .35), (3.9, 2.9, 1.9), (0, 5, 0), 12, 8, .09), ((.15, .05, 1.65), (3.4, 2.6, 1.15), (3, 7, 9), 14, 8, .08), ((-.15, 0, 2.55), (3.7, 2.5, 1.0), (-3, 6, -7), 17, 8, .08), ((.25, .1, 3.25), (2.4, 1.9, .75), (4, 10, 16), 19, 7, .07), ((-1.9, -1.0, .15), (1.5, 1.2, 1.2), (14, 4, 30), 2, 6, .06)],
 "CoverRock_C": [((-.9, 0, 1.0), (2.7, 2.1, 5.0), (5, 11, 8), 31, 11, .09), ((1.0, .15, .8), (2.5, 1.9, 4.3), (-6, 13, -12), 33, 10, .08), ((2.3, -.35, .35), (1.6, 1.7, 2.1), (4, 18, 20), 35, 7, .07), ((-.1, -1.35, .1), (1.6, 1.1, 1.3), (-15, 5, 12), 36, 6, .06)],
 "CoverRock_D": [((-1.5, 0, .75), (3.2, 1.6, 5.0), (6, 3, 5), 41, 11, .09), ((1.4, .1, .65), (3.3, 1.7, 4.6), (5, -4, -6), 44, 11, .08), ((3.0, -.3, .3), (1.7, 1.5, 2.7), (-6, 8, 22), 46, 7, .07), ((-.2, -1.1, .05), (1.8, 1.2, 1.2), (-12, 0, 15), 47, 6, .06)],
 "CoverRock_E": [((-.8, .1, .8), (3.1, 2.0, 4.3), (4, -9, 10), 51, 11, .09), ((1.4, -.2, .3), (2.6, 1.8, 3.4), (-5, 7, -18), 53, 10, .08), ((.4, -1.4, .0), (1.4, 1.1, 1.0), (10, 0, 40), 56, 6, .06)],
 "CoverRock_Low_A": [((-.5, 0, .3), (2.7, 1.25, 3.1), (4, 4, 4), 61, 11, .08), ((1.1, .1, .2), (2.0, 1.2, 2.7), (-4, -6, -14), 64, 9, .07)],
 "CoverRock_Low_B": [((0, 0, .3), (2.9, 1.4, 1.9), (4, -4, 0), 71, 10, .08), ((-.05, .05, 1.42), (2.6, 1.3, .75), (-4, 6, 12), 73, 7, .06), ((1.4, -.6, .05), (1.0, .9, .9), (10, 10, 30), 75, 5, .05)]}
def noise(p, f, oct=3, seed=0):
    out = 0; amp = 1; tot = 0
    for k in range(oct):
        q = p*f*2**k+seed*17.13+k*5.7; i = np.floor(q).astype(np.int64); t = q-i; t = t*t*(3-2*t); r = 0
        for dx in (0, 1):
            for dy in (0, 1):
                for dz in (0, 1): h = np.sin((i[:, 0]+dx)*127.1+(i[:, 1]+dy)*311.7+(i[:, 2]+dz)*74.7+seed)*43758.5453; h -= np.floor(h); r = r+h*np.where(dx, t[:, 0], 1-t[:, 0])*np.where(dy, t[:, 1], 1-t[:, 1])*np.where(dz, t[:, 2], 1-t[:, 2])
        out = out+amp*r; tot += amp; amp *= .55
    return out/tot
def sm(a, b, x): t = np.clip((x-a)/(b-a), 0, 1); return t*t*(3-2*t)
def photo():
    im = bpy.data.images.load(H+"/../../../_PhotoSource/ambientCG/Rock051/Rock051_1K-JPG_Color.jpg"); w, h = im.size; a = np.empty(w*h*4, np.float32); im.pixels.foreach_get(a); g = a.reshape(h, w, 4)[..., :3].mean(-1).reshape(256, 4, 256, 4).mean((1, 3)); d = g.copy()   # 4 m = 256 px: 64 px per metre
    for ax in (0, 1): d = sum(np.roll(d, s, ax) for s in range(-24, 25, 4))/13
    return np.clip(1+(g-d)/d.mean()*1.5, .35, 1.8)                    # detail only, no big light or dark areas of the photo
def pack(obs, T, hidden=lambda o, f: max(o.data.vertices[i].co.z for i in f.vertices) < ROOT+.01):
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.smart_project(angle_limit=math.radians(40), island_margin=0, correct_aspect=False); bpy.ops.uv.average_islands_scale(); bpy.ops.object.mode_set(mode="OBJECT"); r = []
    for o in obs:
        o.data.calc_loop_triangles(); uv = np.array([l.uv[:] for l in o.data.uv_layers.active.data])
        for t in o.data.loop_triangles: a, b, c = (uv[i] for i in t.loops); r.append((abs((b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0]))/2, t.area))
    k = PXM/T/math.sqrt(sum(x[0] for x in r)/sum(x[1] for x in r))
    for o in obs:
        d = o.data.uv_layers.active.data
        for l in d: l.uv = l.uv*k
        for f in o.data.polygons:                                      # the flat underside is never seen: next to no picture for it
            if hidden(o, f):
                for i in f.loop_indices: d[i].uv = d[i].uv*.02
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.select_all(action="SELECT"); bpy.ops.uv.pack_islands(scale=False, rotate=True, margin_method="ADD", margin=1.5/T, shape_method="CONCAVE"); bpy.ops.object.mode_set(mode="OBJECT"); bpy.ops.object.select_all(action="DESELECT")
    u = np.concatenate([[l.uv[:] for l in o.data.uv_layers.active.data] for o in obs]); top = max(1, u.max()/.998)
    if top > 1:                                                        # a little too big for the sheet: shrink all to fit
        for o in obs:
            for l in o.data.uv_layers.active.data: l.uv = l.uv/top
        u = u/top
    print("PXM", round(PXM/top, 1)); print("PACK", [o.name[10:] for o in obs], "from", u.min(0).round(3), "to", u.max(0).round(3)); return u.min() >= -.001 and u.max() <= 1.001
def light_and_edges(o, T, look=None):
    """texels of o on its sheet: pixel, place, normal, open light, distance to outer and inner edges (look: another mesh to take light and edges from)"""
    me = o.data; uv = me.uv_layers.active.data; me.calc_loop_triangles(); X, Y, P, N = [], [], [], []
    for t in me.loop_triangles:
        a, b, c = (np.array(uv[i].uv)*T for i in t.loops); A, B, C = (np.array(me.vertices[i].co) for i in t.vertices); x0, y0 = np.floor(np.minimum(np.minimum(a, b), c)-1).astype(int); x1, y1 = np.ceil(np.maximum(np.maximum(a, b), c)+1).astype(int)
        gx, gy = np.meshgrid(np.arange(max(x0, 0), min(x1, T)), np.arange(max(y0, 0), min(y1, T))); gx, gy = gx.ravel(), gy.ravel(); q = np.stack([gx+.5, gy+.5], 1); D = (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])
        if abs(D) < 1e-6: continue
        v = ((q[:, 0]-a[0])*(c[1]-a[1])-(q[:, 1]-a[1])*(c[0]-a[0]))/D; w = ((b[0]-a[0])*(q[:, 1]-a[1])-(b[1]-a[1])*(q[:, 0]-a[0]))/D; k = (v > -.001) & (w > -.001) & (v+w < 1.001); X.append(gx[k]); Y.append(gy[k]); P.append(A+v[k, None]*(B-A)+w[k, None]*(C-A)); N.append(np.repeat(np.array(t.normal)[None], k.sum(), 0))
    X, Y, P, N = map(np.concatenate, (X, Y, P, N)); n = len(X); print("TEXELS", o.name, n); bm = bmesh.new(); bm.from_mesh(look or me); g = [bm.verts.new(p) for p in ((-30, -30, 0), (30, -30, 0), (30, 30, 0), (-30, 30, 0))]; bm.normal_update()
    cv, cc = [], []
    for e in bm.edges:
        if len(e.link_faces) == 2 and e.calc_face_angle(0) > .30: (cv if e.is_convex else cc).append((e.verts[0].co[:], e.verts[1].co[:]))
    bm.faces.new(g); bv = BVHTree.FromBMesh(bm); bm.free()
    def edge(E):
        d = np.full(n, 9.)
        for a, b in E: a, b = np.array(a), np.array(b); t = np.clip(((P-a)@(b-a))/((b-a)@(b-a)), 0, 1); d = np.minimum(d, np.linalg.norm(P-a-t[:, None]*(b-a), axis=1))
        return d
    dv, dc = edge(cv), edge(cc)
    pick = np.where((X % 4 == 0) & (Y % 4 == 0) & (P[:, 2] > -.05))[0]; kd = KDTree(len(pick)); ao = np.zeros(len(pick)); R = np.random.default_rng(1); S = R.normal(size=(20, 3)); S /= np.linalg.norm(S, axis=1)[:, None]
    for j, i in enumerate(pick):
        p, nn = V(P[i]), V(N[i]); kd.insert(p+nn*.05, j); q = p+nn*.02; h = 0
        for s in S: d = (nn+V(s)*.98).normalized(); hit = bv.ray_cast(q, d, 2.2)[3]; h += 0 if hit is None else 1-hit/2.2*.6
        ao[j] = 1-h/len(S)
    kd.balance(); AO = np.empty(n)
    for i in range(n): f = kd.find_n(V(P[i]+N[i]*.05), 4); AO[i] = sum(ao[x[1]]/(x[2]+.03) for x in f)/sum(1/(x[2]+.03) for x in f)
    return X, Y, P, N, AO, dv, dc
def stone(P, N, AO, dv, dc, ph, no):
    """bare stone, frosted stone, how much snow lies there, noise for the snow colour"""
    w = np.abs(N)**5; w /= w.sum(1)[:, None]; off = no*1.37; ix = lambda a, b: ph[((b+off)*64).astype(int) % 256, ((a+off*2)*64).astype(int) % 256]; L = w[:, 0]*ix(P[:, 1], P[:, 2])+w[:, 1]*ix(P[:, 0], P[:, 2])+w[:, 2]*ix(P[:, 0], P[:, 1])
    big, mid, fine = noise(P, .55, 3, no+1), noise(P, 2.3, 3, no+9), noise(P, 14., 2, no+5); lay = noise(P*np.array([.25, .25, 3.2])+big[:, None]*.6, 1., 3, no+3)          # flat layers in the stone
    v = .37*L*(.72+.56*big)*(.80+.40*lay); v *= .42+.58*AO; v *= 1-.45*np.exp(-(dc/.10)**2)*(.5+mid); v += .13*np.exp(-(dv/.035)**2)*sm(.42, .62, mid)*L; v *= 1-.35*sm(.35, .0, P[:, 2]+.25*mid)
    stain = sm(.55, .72, noise(P*np.array([2.2, 2.2, .35]), 1., 3, no+20))*(1-np.abs(N[:, 2])); v *= 1-.25*stain; warm = sm(.5, .8, noise(P, .9, 2, no+30)); c = np.stack([v*(1.0+.05*warm), v*(.995+.01*warm), v*(1.035-.07*warm)], 1); bare = c
    frost = sm(.60, .80, fine*.5+mid*.5+.12*big)*sm(-.3, .3, N[:, 2]-N[:, 1]*.7); c = c+(np.array([.62, .66, .71])-c)*(.45*frost)[:, None]                                # frost specks, thicker on the windward side
    wind = np.clip(-N[:, 1], 0, 1)*sm(-.35, .1, N[:, 2]); s = 1.25*N[:, 2]+.62*wind*(.35+1.1*noise(P, .8, 2, no+40))-.55+.55*(mid-.5)+.42*(fine-.5)+.40*(big-.5)+.22*np.exp(-(dc/.14)**2)*sm(-.1, .3, N[:, 2])-.10*np.exp(-(dv/.05)**2)-.35*sm(.45, .1, AO)
    # the foot: snow climbs 0 to about 0.9 m in uneven tongues, higher in corners and to windward, thin and patchy on steep faces; caught on small ledges in the stone and in cracks
    steep = 1-sm(.25, .60, N[:, 2]); low = noise(P*np.array([1., 1., .15]), .75, 3, no+50); fing = noise(P*np.array([1., 1., .3]), 3.1, 2, no+60); crack = np.exp(-(dc/.16)**2)
    top = -.02+1.05*sm(.42, .66, low)*(.6+.4*wind)+.75*(fing-.45)+.55*crack*sm(.3, .55, mid); foot = (top-P[:, 2])*(1.0-.35*steep)+.65*(mid-.5)+.5*(fine-.5)+.03
    shelf = sm(.58, .66, lay)*sm(.60, .52, noise(P*np.array([.25, .25, 3.2])+np.array([0, 0, .035])+big[:, None]*.6, 1., 3, no+3)); s = np.maximum(s, foot); s = np.maximum(s, (.34*shelf*sm(.40, .55, mid)+.36*np.exp(-(dc/.09)**2)*sm(.35, .55, fing)-.12)*sm(-.25, .0, N[:, 2]))
    return bare, c, s, mid, fine, big
def snowed(c, s, mid, fine, big, AO):
    a = sm(.0, .16, s); thin = sm(-.10, .05, s)*.35; a = np.maximum(a, thin); t = (.90+.16*(mid-.5)+.12*(fine-.5))*(.84+.16*AO); sn = np.stack([.93*t, .95*t, .98*t], 1); grit = (fine > .74)*sm(.45, .6, big); sn = sn*(1-.30*grit)[:, None]; sn = sn*(1-.12*(1-sm(.16, .5, s)))[:, None]
    return c*(1-a[:, None])+sn*a[:, None]
def save(im, done, name, T):
    k = done.copy()
    for _ in range(6):
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)): r = np.roll(k, (dy, dx), (0, 1)) & ~k; im[r] = np.roll(im, (dy, dx), (0, 1))[r]; k |= r
    i = bpy.data.images.new(name, T, T); q = np.ones((T, T, 4), np.float32); q[..., :3] = np.round(np.clip(im, 0, 1)*63)/63; i.pixels.foreach_set(q.ravel()); i.filepath_raw = name; i.file_format = "PNG"; i.save()
def bake(obs, T, ph, tag):
    col, done = np.zeros((T, T, 3)), np.zeros((T, T), bool)
    for no, o in enumerate(obs):
        X, Y, P, N, AO, dv, dc = light_and_edges(o, T); _, c, s, mid, fine, big = stone(P, N, AO, dv, dc, ph, no); col[Y, X] = snowed(c, s, mid, fine, big, AO); done[Y, X] = True
    save(col, done, f"{H}/CoverRocks_{tag}_Snow_{T}.png", T); print("ATLAS", tag, T, "used %.0f%%" % (done.mean()*100))
def material(tag, T, kind="Snow"):
    n = f"CoverRocks_{tag}"; m = bpy.data.materials.get(n) or bpy.data.materials.new(n); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; b.inputs["Roughness"].default_value = .95; b.inputs["Specular IOR Level"].default_value = .2
    if not b.inputs["Base Color"].links: i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(f"{H}/CoverRocks_{tag}_{kind}_{T}.png"); t.links.new(i.outputs[0], b.inputs["Base Color"])
    return m
ATLAS = dict(Big1=(["CoverRock_A", "CoverRock_D"], 1024), Big2=(["CoverRock_B", "CoverRock_C", "CoverRock_Low_A", "CoverRock_Low_B"], 1024), Small=(["CoverRock_E"], 512))
if __name__ == "__main__":
    ALL = [n for ns, _ in ATLAS.values() for n in ns]; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.context.preferences.filepaths.save_version = 0
    with bpy.data.libraries.load(H+"/../v01/CoverRocks_v01.blend") as (a, d): d.objects = list(ALL)
    O = {o.name: o for o in d.objects}; ph = photo()
    for o in O.values(): bpy.context.scene.collection.objects.link(o); o.data.materials.clear()
    for m in list(bpy.data.materials): bpy.data.materials.remove(m)
    for tag, (ns, T) in ATLAS.items():
        obs = [O[n] for n in ns]; bake(obs, T, ph, tag); m = material(tag, T); [o.data.materials.append(m) for o in obs]
    bpy.ops.wm.save_as_mainfile(filepath=H+"/CoverRocks_v02.blend")
