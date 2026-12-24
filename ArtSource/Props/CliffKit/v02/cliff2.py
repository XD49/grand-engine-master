# ART-CLIFF-2: steep cliff pieces no bare hand can climb. blender -b --factory-startup -P cliff2.py -- [shape|all]
# Pivot: the ground at the middle of the piece's foot. Next piece 8 m along, next row 8 m up and 2 m back.
from mathutils.bvhtree import BVHTree
import sys, os; H0 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H0, H0+"/../../CoverRocks/v02_snow"]
import bpy, bmesh, math, random, numpy as np; from mathutils import Vector as V; import face as F; from face import sm, wave, SET
MODE = sys.argv[sys.argv.index("--")+1] if "--" in sys.argv else "all"; NX, NZ = 121, 131
def steep(x, z, s):
    y0 = F.shared(x, z)[0]; m = F.inner(x, z); h = z-wave(x); up = np.sin(np.pi*np.clip(h/8, 0, 1)); R = random.Random(s["seed"]); Q = s["seed"]
    a, b, c = R.uniform(.3, .5), R.uniform(0, 6), R.uniform(.5, .8); x0 = x; x = x+m*(a*np.sin(z*c+b)+.05*np.sin(z*2.3+2*b))        # inside the piece the cracks wander
    j, _ = F.cols(x, z); _, e = F.cols(x, z, s["cracks"]); jj = j+10*e; on = lambda k: F.rnd(k % 8, jj, Q) > .05                               # every column has its own stepping beds
    n, lo, hi = F.beds(x, z, on); hi = np.minimum(hi, lo+6); y = F.stepped(z, lo, hi, .30)+np.array([c[0] for c in F.COL])[j]*.6+.45*F.rnd(jj, Q, 5)+.16*F.rnd(jj, n, Q+9)
    cx = F.rnd(jj, Q, 7)*1.2+np.where(j == 0, -3.2, np.where(j == 3, 3.4, np.array(F.MID)[j])); y = y+(.45*F.rnd(jj, n, Q))*np.clip(x-cx, -1.3, 1.3)       # its face is turned left or right
    gx, gz, c = F.rnd(n, jj, Q+1), .08+.13*(1+F.rnd(n, jj, Q+2)), F.rnd(n, jj, Q+3); y = np.maximum(y, y+np.clip((np.abs(gx)*.7+.25)*np.sign(gx)*(x-cx)+gz*(z-hi)+.05+.25*c, 0, .6)*(hi < 90))      # a corner broken off its top
    for i, (p, d) in enumerate(list(F.CR)+list(s["cracks"])): c, w = R.uniform(1.5, 6.5), R.uniform(1.6, 3.4); live = 1-.85*m*np.clip(1.4-np.abs(h-c)/w*1.4, 0, 1)*(i % 3 != Q % 3); y = y+d*live*np.clip(1-np.abs(x-F.zig(p, z))/(.24 if i < 3 else .2), 0, 1)        # some cracks close for a stretch
    for cx, w, a in s["broad"]: y = y+a*up*np.clip(1.35-np.abs(x-cx-(z-4)*.12)/w, 0, 1)
    return F.legal(y0+(y-y0)*m*s.get("calm", 1), x0, z, F.G if "calm" not in s else .31)
def shelf(x, z, s):
    """a broken-out bay under a hard bed: floor 3 m deep, its outer metre in front of the face, a sloping roof"""
    y = steep(x, z, s); h = s["floor"]; c = s.get("mid", 0.); fl = h+.10*(x-c); a = np.abs(x-c-.1); lip = .95*sm(3.4, 2.7, a)*F.sm(.15, .9, 4-np.abs(x)); under = np.clip((z-(fl-s["taper"]))/s["taper"], 0, 1); y0 = y.copy()
    y = np.where(z <= fl, y-lip*under**1.2, y); face = h*SET/8
    w = 2.35+.06*np.sin(2.6*z+s["seed"])-.30*(x < c)*np.clip(z-fl, 0, 3)-.16*(x > c)*np.clip(z-fl, 0, 3); bay = 2.25*sm(w+.12, w-.12, a)       # its sides are broken, the left one leans in
    q = s["seed"] % 3; roof = fl+[1.75, 2.0, 1.85][q]+[.22, -.05, .16][q]*(x-c)-[.45, .3, .5][q]*(x < c+[-.7, .3, -.9][q]); roof = np.minimum(roof, 7.75+wave(x)); up, dn = np.clip((z-fl)/.30, 0, 1), np.clip((roof-z)/.6, 0, 1)
    ins = (z > fl) & (z < roof); return np.where(ins, np.maximum(y0, y0+(face+bay+.05-y0)*np.minimum(up, dn)*(bay > .05)*np.clip(bay/2.25, 0, 1)), y)
KIT = {
 "Cliff_Steep_A": dict(f=steep, seed=11, cracks=[([(1, .9), (4, .5), (4.4, 1.0), (7, .6)], .45)], broad=[(-.6, 1.5, -.8), (3.0, .9, .5)]),
 "Cliff_Steep_B": dict(f=steep, seed=23, cracks=[([(1, -.4), (5, -.9)], .4), ([(2, 1.3), (6, .9)], .3)], broad=[(.4, 1.1, 1.0), (2.6, 1.1, -.7)]),
 "Cliff_Steep_C": dict(f=steep, seed=37, cracks=[([(1, .3), (6, -.5)], .45)], broad=[(1.4, 1.7, -.9), (-1.7, 1.0, .7)]),
 "Cliff_Steep_Shelf_6": dict(f=shelf, seed=41, floor=5.75, taper=5.7, cracks=[], broad=[], back=5.0),
 "Cliff_Steep_Shelf_4": dict(f=shelf, seed=43, floor=3.9, taper=3.6, mid=-.2, cracks=[], broad=[], back=5.0),
 "Cliff_Steep_Shelf_2": dict(f=shelf, seed=47, floor=2.05, taper=1.9, mid=.2, cracks=[], broad=[], back=5.0),
 "Cliff_Steep_Out": dict(f=steep, seed=53, cracks=[], broad=[(0, .9, -.3)], bend=("corner", 45), cut=[0], calm=.5),
 "Cliff_Steep_In": dict(f=steep, seed=59, cracks=[([(1, -.8), (5, -1.1)], .3)], broad=[(0, .8, .25)], bend=("corner", -45), cut=[0]),
 "Cliff_Steep_End_R": dict(f=steep, seed=61, cracks=[([(1, 1.7), (5, 1.4)], .3)], broad=[(-.6, 1.2, -.3)], bend=("end", 1), cut=[-1.2, .2, 1.6, 2.8]),
 "Cliff_Steep_End_L": dict(f=steep, seed=67, cracks=[([(1, -.8), (5, -1.2)], .3)], broad=[(.6, 1.2, -.3)], bend=("end", -1), cut=[-2.8, -1.6, -.2, 1.2])}
def rdp(P, tol):
    if len(P) < 3: return [0, len(P)-1]
    a, b = P[0], P[-1]; d = b-a; t = np.clip(((P-a)@d)/(d@d), 0, 1); e = np.linalg.norm(P-a-t[:, None]*d, axis=1); i = int(e.argmax())
    if e[i] < tol: return [0, len(P)-1]
    l, r = rdp(P[:i+1], tol), rdp(P[i:], tol); return l+[i+q for q in r[1:]]
def grid(s):
    x = np.linspace(-4, 4, NX)[:, None]*np.ones((1, NZ)); z = np.linspace(0, 8, NZ)[None, :]+wave(x); b = F.legal(F.shared(x, z)[0], x, z); y = s["f"](x, z, s); w = sm(0, .3, 4-np.abs(x)); y = b+(y-b)*w; y[:, 0], y[:, -1] = b[:, 0], b[:, -1]; return x, y, z
def build(name, s, tris=640):
    x, y, z = grid(s); P = np.stack([x, y, z], 2); kz, kx = rdp(P[0], .035), rdp(P[:, 0], .045); kt = rdp(P[:, -1], .06) if s.get("crisp") else kx; snap = lambda i, L: min(L, key=lambda q: abs(q-i))
    me = bpy.data.meshes.new(name); idx = lambda i, j: i*NZ+j; me.from_pydata([tuple(p) for p in P.reshape(-1, 3)], [], [(idx(i, j), idx(i+1, j), idx(i+1, j+1), idx(i, j+1)) for i in range(NX-1) for j in range(NZ-1)]); b = bmesh.new(); b.from_mesh(me); b.verts.ensure_lookup_table(); tm = {}
    for i in range(NX):
        for j in range(NZ):
            if i in (0, NX-1) and j not in kz: tm[b.verts[idx(i, j)]] = b.verts[idx(i, snap(j, kz))]
            elif j in (0, NZ-1) and i not in (kt if j else kx): tm[b.verts[idx(i, j)]] = b.verts[idx(snap(i, kt if j else kx), j)]
    bmesh.ops.weld_verts(b, targetmap=tm); bmesh.ops.triangulate(b, faces=b.faces); b.to_mesh(me); b.free(); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    b = bmesh.new(); b.from_mesh(me); bd = [v.index for v in b.verts if v.is_boundary]; want = {tuple(round(c, 3) for c in b.verts[i].co) for i in bd} if not b.verts.ensure_lookup_table() else 0; b.free(); g = o.vertex_groups.new(name="in"); g.add([v.index for v in me.vertices if v.index not in set(bd)], 1, "REPLACE")
    n0 = len(me.polygons); m = o.modifiers.new("d", "DECIMATE"); m.ratio = tris/n0; m.vertex_group = "in"; m.vertex_group_factor = 1000; bpy.context.view_layer.objects.active = o; bpy.ops.object.modifier_apply(modifier="d"); o.vertex_groups.clear()
    b = bmesh.new(); b.from_mesh(me); 
    for c in s.get("cut", ()): bmesh.ops.bisect_plane(b, geom=b.verts[:]+b.edges[:]+b.faces[:], plane_co=(c, 0, 0), plane_no=(1, 0, 0), dist=1e-4)
    bmesh.ops.triangulate(b, faces=b.faces); have = {tuple(round(c, 3) for c in v.co) for v in b.verts if v.is_boundary}; print("BORDER lost", len(want-have), "of", len(want), "new", len(have-want))
    B = s.get("back", 3.6); eps = 1e-3; edge = [e for e in b.edges if e.is_boundary]; top, bot = [], []; rim = {}
    for e in edge:
        q = [v.co for v in e.verts]
        if all(abs(p.x+4) < eps for p in q) or all(abs(p.x-4) < eps for p in q): continue
        (top if (q[0].z+q[1].z)/2 > 2 else bot).append(e)
    def ext(E, f):
        N = {}
        for e in E:
            for v in e.verts:
                if v not in N: N[v] = b.verts.new(f(v.co))
        for e in E: b.faces.new((e.verts[0], e.verts[1], N[e.verts[1]], N[e.verts[0]]))
        return N, [b.edges.get((N[e.verts[0]], N[e.verts[1]])) for e in E]
    T0, t0 = ext(top, lambda p: V((p.x, max(p.y+.3, 2.7), p.z-.03))); T1, te = ext(t0, lambda p: V((p.x, B, p.z+.02))); R1, re_ = ext(bot, lambda p: V((p.x, p.y+.25, p.z-.9))); R2, r2 = ext(re_, lambda p: V((p.x, B, p.z)))
    tb = sorted(T1.values(), key=lambda v: v.co.x); rb = sorted(R2.values(), key=lambda v: v.co.x); b.faces.new(tb+rb[::-1]); bmesh.ops.holes_fill(b, edges=[e for e in b.edges if e.is_boundary], sides=0); bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.recalc_face_normals(b, faces=b.faces); L = b.faces.layers.int.new("hid")
    for f in b.faces: f[L] = int(all(abs(v.co.x+4) < eps for v in f.verts) or all(abs(v.co.x-4) < eps for v in f.verts) or all(v.co.y > B-eps for v in f.verts) or all(v.co.z < -.5 for v in f.verts) and abs(f.normal.y) < .5 or all(v.co.y > 2.69 and v.co.z > 7.4 for v in f.verts))
    b.to_mesh(me); b.free(); return o
def paint(o, no, ph, col, done, T):
    """paint in the flat piece's own place; near each border the place is counted from that border, so it goes on in the next piece and the next row"""
    b = bmesh.new()
    for i in (-1, 0, 1):
        for r in (-1, 0, 1):
            c = bmesh.new(); c.from_mesh(o.data); bmesh.ops.delete(c, geom=[f for f in c.faces if f[c.faces.layers.int["hid"]] or (r < 1 and f.normal.z > .5 and all(v.co.z > 7.4+wave(v.co.x) for v in f.verts))], context="FACES"); bmesh.ops.translate(c, verts=c.verts, vec=(8*i, SET*r, 8*r))
            if i or r: bmesh.ops.delete(c, geom=[f for f in c.faces if min(max(abs(v.co.x)-4, -v.co.z, v.co.z-8) for v in f.verts) > 1.6], context="FACES")
            t = bpy.data.meshes.new("t"); c.to_mesh(t); c.free(); b.from_mesh(t); bpy.data.meshes.remove(t)
    bmesh.ops.remove_doubles(b, verts=b.verts, dist=.002); w = bpy.data.meshes.new("w"); b.to_mesh(w); LIP = BVHTree.FromBMesh(b) if DRAPE else None; b.free(); fc = np.array([f.center[:] for f in w.polygons]); fn = np.array([f.normal[:] for f in w.polygons]); fa = np.array([f.area for f in w.polygons]); X, Y, P, N, AO, dv, dc = K.light_and_edges(o, T, w)
    c, back = np.unique(np.floor(P/.12).astype(int), axis=0, return_inverse=True); c = (c+.5)*.12; S = np.zeros(c.shape)       # soft normal: the mean over about half a metre, so snow and frost do not stop at a triangle's edge
    for i in range(0, len(c), 4000): q = c[i:i+4000]; g = np.exp(-((q[:, None]-fc[None])**2).sum(2)/(2*.38**2))*fa+1e-12; S[i:i+4000] = g@fn
    S /= np.linalg.norm(S, axis=1)[:, None]+1e-9; H = N; N = S[back.ravel()]*.7+N*.3; N /= np.linalg.norm(N, axis=1)[:, None]; h = P[:, 2]-wave(P[:, 0])
    top = (H[:, 2] > .9) & (h > 7.4); N = np.where((H[:, 2] > .8)[:, None], H, N); AO = np.where(top, .9, AO); l, r, d, u = 1-sm(.3, 1.5, P[:, 0]+4), 1-sm(.3, 1.5, 4-P[:, 0]), 1-sm(.3, 1.5, h), 1-sm(.3, 1.5, 8-h); mid = 1-np.maximum.reduce([l, r, d, u]); W = [mid, l*(1-d-u), r*(1-d-u), l*d, r*d, l*u, r*u, d*(1-l-r), u*(1-l-r)]; tot = sum(np.clip(q, 0, 1) for q in W)
    pl, pu = np.array([8, 0, 20.]), np.array([0, -SET, -8.]); C = [np.array([11.3*no+40, 0, 20]), pl, pl-[8, 0, 0], pl, pl-[8, 0, 0], pl+pu, pl-[8, 0, 0]+pu, pl, pl+pu]; out = None
    for q, off in zip(W, C):
        k = np.clip(q, 0, 1)/tot; R = K.stone(P+off, N, AO, dv, dc, ph, 0)[1:]; R = [v*(k[:, None] if v.ndim == 2 else k) for v in R]; out = R if out is None else [a+b for a, b in zip(out, R)]
    s, mid, fine, big = out[1:]; wall = 1-sm(.45, .80, N[:, 2]); line = np.full(len(P), -9.)
    for k in range(-1, 6):                                                    # thin broken lines of snow along the tilted beds, the same beds in every piece
        e = P[:, 2]-F.line(k, P[:, 0])-.10*(big-.5)-.05*(mid-.5); t = .24*sm(.40, .70, mid)*sm(.35, .6, big+.25*(fine-.5)); line = np.maximum(line, np.where((e > -.03) & (t > .035) & (N[:, 2] > -.05), 1-np.abs(e-t/2)/(t/2+.02), -9))
    s = np.minimum(s-(.22+.5*np.abs(mid-.5))*wall, .02+.10*(1-wall)*9+.10*(1-wall)); s = np.maximum(s, .30*line-.05+.35*(fine-.5)+.5*(mid-.52));
    if DRAPE:                                                                 # how far under a lip is this point? look down from a hand behind it
        under = np.full(len(P), 9.)
        for i in np.nonzero(H[:, 2] < .6)[0]:
            p = V(P[i]); q = LIP.ray_cast(p+V((0, .22, LOOK)), V((0, 0, -1)), LOOK)
            if q[0] is not None and q[1].z > .75: under[i] = q[0].z-p.z
        s = np.where(under < DRAPE*(.55+1.1*mid+.5*(fine-.5)), np.maximum(s, .75+.3*(fine-.5)), s)
    if STRIP: s = np.where(h > .3, np.maximum(s, STRIP(P, mid, fine, big)), s)
    if BAND: s = np.where((under > DRAPE*(.55+1.1*mid+.5*(fine-.5))) & (under < BAND*(.65+.7*mid)), np.minimum(s, -.15+.5*(big-.5)), s)      # bare dark rock right under a snowy lip, so the step shows
    out[1] = s        # walls stay dark rock with a little dust; white only on what a man could stand on and as thin lines where a bed meets the next
    col[Y, X] = K.snowed(*out, AO); done[Y, X] = True; bpy.data.meshes.remove(w)
def bent(o, s, row=0):
    """the flat piece bent to a corner or an end. Corners differ from row to row, because every row stands 2 m further back"""
    kind, a = s["bend"]; me = o.data.copy(); q = bpy.data.objects.new(o.name+(f"_Row{row+1}" if kind == "corner" else ""), me); bpy.context.scene.collection.objects.link(q)
    for v in me.vertices:
        x, y, z = v.co
        if kind == "corner":
            t = math.radians(a); y += row*SET; d = V((1, 0, 0)) if x <= 0 else V((math.cos(t), math.sin(t), 0)); n = V((0, 1, 0)) if x <= 0 else V((-math.sin(t), math.cos(t), 0)); k = 1-abs(x)/4; p = d*x+n*y+d*(-1 if x <= 0 else 1)*y*math.tan(t/2)*k
            v.co = (p.x, p.y-row*SET, z)
        else:
            u = x*a+1.2                                                  # the last 5 m turn away into the hill on a bow, 70 degrees; every row the same, so they stack
            if u > 0: r = 5.2/math.radians(70); t = u/r; v.co = (a*(-1.2+r*math.sin(t)), y+r*(1-math.cos(t)), z)
    me.update(); q.name = me.name = o.name+(f"_Row{row+1}" if kind == "corner" else ""); return q
def info(o): b = bmesh.new(); b.from_mesh(o.data); c = [v.co for v in b.verts]; print("PIECE", o.name, "tris", len(b.faces), "open", sum(not e.is_manifold for e in b.edges), "size", [round(max(p[i] for p in c)-min(p[i] for p in c), 2) for i in range(3)], "volume %.0f" % b.calc_volume(signed=True)); b.free()
SHEETS = [("Walls", ["A", "B", "C", "Out", "In"]), ("Shelves", ["Shelf_6", "Shelf_4", "Shelf_2", "End_R", "End_L"])]
PRE, BLEND, TRIS, DRAPE = "CliffSteep", "CliffSteep_v02.blend", 640, 0                # DRAPE: snow hanging over the lip of a ledge, m (hand ways only)
STRIP, EXTRA, BAND, LOOK = None, None, 0, .75                                                           # ART-CLIFF-1c: snow patches in the hand way; loose pieces with their own paint (sheet name, {name: maker}, painter)
def main():
    global K
    import rocks as K
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.context.preferences.filepaths.save_version = 0; f0 = {n: build(n, s, TRIS) for n, s in KIT.items()}; ph = K.photo() if MODE == "all" else None; no = 0; sheets = list(SHEETS)
    if EXTRA: f0.update({n: f(n) for n, f in EXTRA[1].items()}); sheets.append((EXTRA[0], [n[6:] for n in EXTRA[1]]))
    for tag, ns in [q for q in sheets if os.environ.get("ONLY", q[0]) == q[0]] if MODE == "all" else []:
        obs = [f0[("Cliff_" if n[:4] == "Hand" else "Cliff_Steep_")+n] for n in ns]; T = 2048; hid = {o.name: [d.value for d in o.data.attributes["hid"].data] for o in obs}; print("FITS", tag, K.pack(obs, T, lambda o, f: hid[o.name][f.index])); col, done = np.zeros((T, T, 3)), np.zeros((T, T), bool)
        only = os.environ.get("PIECES"); os.environ.get("PIECES")
        for o in [o for o in obs if not only or o.name.split("_")[-1] in only.split(",")]: (EXTRA[2] if EXTRA and tag == EXTRA[0] else paint)(o, no, ph, col, done, T); no += 1
        png = f"{H0}/{PRE}_{tag}_{T}.png"; K.save(col, done, png, T); print("USED", tag, "%.0f%%" % (done.mean()*100)); m = bpy.data.materials.new(PRE+"_"+tag); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; b.inputs["Roughness"].default_value = .95; b.inputs["Specular IOR Level"].default_value = .2; i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(png); t.links.new(i.outputs[0], b.inputs["Base Color"])
        for o in obs: o.data.materials.clear(); o.data.materials.append(m)
    done = []
    for n, o in list(f0.items()):
        s = KIT.get(n, {})
        if "bend" not in s: done.append(o); continue
        q = [bent(o, s, r) for r in range(3 if s["bend"][0] == "corner" else 1)]; bpy.data.objects.remove(o); done += q
        if len(q) == 1: q[0].name = q[0].data.name = n
    for o in done:
        info(o); o.data.attributes.remove(o.data.attributes["hid"])
        if MODE == "all": bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=f"{H0}/{o.name}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    [bpy.data.meshes.remove(m) for m in list(bpy.data.meshes) if m.users == 0]; bpy.ops.wm.save_as_mainfile(filepath=H0+"/"+BLEND if MODE == "all" else sys.argv[-1])
if __name__ == "__main__": main()
