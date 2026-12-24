# ART-CLIFF-5: a far twin of every rock and cap of the game kit, plus one merged 48 m block. blender -b --factory-startup -P far.py
# Same zero point, same outline, same side ends as the near piece, front only (no backs). All far rock shares one picture, 1024 x 512, baked from the near pieces' own pictures.
# How: the front of a piece is one height picture y(x, z). Points are added where the simple shape is most wrong until the triangle count is reached.
import sys, os; HF = os.path.dirname(os.path.abspath(__file__)); K0 = HF+"/.."; sys.path[:0] = [K0+"/"+f for f in ("v02", "v03_hand", "v04_ledge", "v05_way", "v06_top", "v07_read", "v09_rest", "v13_notch")]
import bpy, bmesh, math, numpy as np; from mathutils import Vector as V, geometry as GE; from mathutils.bvhtree import BVHTree
import cliff2 as C, face as F, ledge as LG, top as TP; S0 = dict(C.KIT); import way13 as W; from cliff2 import rdp, wave, SET
bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.context.preferences.filepaths.save_version = 0; FBX = os.environ.get("OUTF", HF+"/fbx"); os.makedirs(FBX, exist_ok=True)
with bpy.data.libraries.load(K0+"/v08_game/CliffGame_v08.blend") as (s, d): names = [n for n in s.objects if not n.startswith("COL_")]; d.objects = names[:]
NEAR = dict(zip(names, d.objects)); ALL = {**S0, **LG.KIT, **TP.KIT, **W.KIT}; N1 = int(os.environ.get("TRIS", 46)); NB = int(os.environ.get("BLOCK", 520))
def spec(n):
    row = int(n[-1])-1 if "_Row" in n else 0; return ALL[n.split("_Row")[0]], row
def bend(s, row):
    """flat place (x, y, z) -> place in the bent piece, the same rule as cliff2.bent"""
    if "bend" not in s: return lambda x, y, z: V((x, y, z))
    kind, a = s["bend"]
    def f(x, y, z):
        if kind == "corner":
            t = math.radians(a); y = y+row*SET; d, n = (V((1, 0, 0)), V((0, 1, 0))) if x <= 0 else (V((math.cos(t), math.sin(t), 0)), V((-math.sin(t), math.cos(t), 0))); p = d*x+n*y+d*(-1 if x <= 0 else 1)*y*math.tan(t/2)*(1-abs(x)/4); return V((p.x, p.y-row*SET, z))
        u = x*a+1.2
        if u <= 0: return V((x, y, z))
        r = 5.2/math.radians(70); t = u/r; return V((a*(-1.2+r*math.sin(t)), y+r*(1-math.cos(t)), z))
    return f
def fit(X, Y, Z, fixed, lines, tris):
    """greedy: fixed grid points and lines, then the worst point again and again. The shape is flat between points, as the game draws it"""
    n, m = X.shape; pts = list(fixed); idx = {p: i for i, p in enumerate(pts)}; key = lambda p: V((X[p], Z[p]))
    while True:
        r = GE.delaunay_2d_cdt([key(p) for p in pts], [(idx[a], idx[b]) for a, b in lines], [], 1, 1e-5); vs, fs, ov = r[0], r[2], r[3]; vp = [pts[o[0]] for o in ov]; fs = [f for f in fs if abs((vs[f[1]]-vs[f[0]]).cross(vs[f[2]]-vs[f[0]])) > 1e-4]
        if len(fs) >= tris: break
        E = np.zeros((n, m))
        for f in fs:
            a, b, c = (vp[i] for i in f); xa, xb, xc = (X[p] for p in (a, b, c)); za, zb, zc = (Z[p] for p in (a, b, c)); D = (zb-zc)*(xa-xc)+(xc-xb)*(za-zc); i0, i1 = min(p[0] for p in (a, b, c)), max(p[0] for p in (a, b, c))+1
            u = ((zb-zc)*(X[i0:i1]-xc)+(xc-xb)*(Z[i0:i1]-zc))/D; w = ((zc-za)*(X[i0:i1]-xc)+(xa-xc)*(Z[i0:i1]-zc))/D; k = 1-u-w; ins = (u > -1e-6) & (w > -1e-6) & (k > -1e-6); e = np.abs(u*Y[a]+w*Y[b]+k*Y[c]-Y[i0:i1]); E[i0:i1] = np.where(ins, np.maximum(E[i0:i1], e), E[i0:i1])
        for p in pts: E[max(0, p[0]-3):p[0]+4, max(0, p[1]-3):p[1]+4] = 0
        E[:2] = E[-2:] = 0; E[:, :2] = E[:, -2:] = 0; p = np.unravel_index(int(E.argmax()), E.shape); idx[p] = len(pts); pts.append(p)
    return vp, fs, float(E.max()) if len(pts) > len(fixed) else 0.
def edgekeys(X, Y, Z, top, cuts=(), tol=.13, crest=.16):
    """the outline: the same few points on every piece, so far pieces meet; a top row piece keeps the corners of its own top line"""
    n, m = X.shape; P = np.stack([X, Y, Z], 2); kz = rdp(P[0], tol); kb = rdp(P[:, 0], tol); kt = rdp(P[:, -1], crest) if top else kb; ci = [int(np.argmin(np.abs(X[:, 0]-c))) for c in cuts]; kb, kt = (sorted(set(k) | set(ci)) for k in (kb, kt)); L = []
    side = lambda i, K: [(i, j) for j in K]; loops = [side(0, kz), side(n-1, kz), [(i, 0) for i in kb], [(i, m-1) for i in kt]]+[side(i, sorted({0, m-1} | set(rdp(P[i], .3)))) for i in ci]
    fixed = list(dict.fromkeys(p for q in loops for p in q)); return fixed, [(a, b) for q in loops for a, b in zip(q, q[1:])]
IMG = {}; RIM = {}
def ROCK(n): k = n.split("Cap_")[1]; return "Cliff_Steep_A" if k == "Plain" else f"Cliff_{k}3" if "Hand" in k else f"Cliff_Steep_{k}_Row3" if k in ("In", "Out") else "Cliff_Steep_Top_"+k
def pixels(im):
    if im.name not in IMG: w, h = im.size; a = np.empty(w*h*4, np.float32); im.pixels.foreach_get(a); IMG[im.name] = a.reshape(h, w, 4)[..., :3]
    return IMG[im.name]
def catch(items):
    """all near pieces in one tree, with their pictures"""
    v, f, src = [], [], []
    for o, off in items:
        me = o.data; me.calc_loop_triangles(); b = len(v); v += [q.co+V(off) for q in me.vertices]; im = None
        if "Snow" not in o.name: im = next(n.image for n in me.materials[0].node_tree.nodes if n.type == "TEX_IMAGE"); uv = me.uv_layers[0].data
        for t in me.loop_triangles: f.append([i+b for i in t.vertices]); src.append((im, [tuple(uv[l].uv) for l in t.loops] if im else None))
    return BVHTree.FromPolygons(v, f), v, f, src
SNOW = np.array([.74, .75, .77]); s2l = lambda c: np.where(c <= .04045, c/12.92, ((c+.055)/1.055)**2.4); l2s = lambda c: np.where(c <= .0031308, c*12.92, 1.055*np.clip(c, 0, None)**(1/2.4)-.055)
def look(T, o, d):
    """linear colour of the near rock where this ray meets it"""
    t, v, f, src = T; h = t.ray_cast(o, d)
    if h[0] is None: return None
    im, uv = src[h[2]]
    if im is None: return SNOW
    a, b, c = (v[i] for i in f[h[2]]); q = GE.barycentric_transform(h[0], a, b, c, V((*uv[0], 0)), V((*uv[1], 0)), V((*uv[2], 0))); p = pixels(im); return s2l(p[min(max(int(q.y*p.shape[0]), 0), p.shape[0]-1), min(max(int(q.x*p.shape[1]), 0), p.shape[1]-1)])
def bake(T, f, x0, x1, bot, top, z0, z1, w, h, ss=3):
    """w x h pixels of the front; outside the outline the nearest rock is repeated"""
    out = np.zeros((h, w, 3)); last = np.array([.03, .03, .03])
    for i in range(w):
        for j in range(h):
            s = []
            for a in range(ss):
                x = min(max(x0+(x1-x0)*(i+(a+.5)/ss)/w, x0+.006), x1-.006); lo, hi = bot(x)+.02, top(x)-.03
                for b in range(ss):
                    z = min(max(z0+(z1-z0)*(j+(b+.5)/ss)/h, lo), hi); o = f(x, -12, z); d = (f(x, 1, z)-f(x, 0, z)).normalized(); c = look(T, o, d)
                    if c is not None: s.append(c)
            last = np.mean(s, 0) if s else last; out[j, i] = last
    return out
def rimline(T, f, x, z, back=False):
    """the near snow as seen from the front at this place: height of its top, and where its lip ends on the rock"""
    t, v, fc, src = T; hit = lambda h: t.ray_cast(f(x, -12, h), (f(x, 1, h)-f(x, 0, h)).normalized())[2]; zs = np.arange(z+1.3, z-1.2, -.04); top = next((h for h in zs if hit(h) is not None), z+.3)
    low = next((h for h in zs if h < top-.02 and (k := hit(h)) is not None and src[k][0] is not None), z-.25); return float(top), float(low)
Z0, Z1, TW, TH = -.55, 9.15, 128, 128; AT = np.zeros((512, 1024, 3)); OUT = []
def material(name, png):
    m = bpy.data.materials.new(name); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; b.inputs["Roughness"].default_value = .95; b.inputs["Specular IOR Level"].default_value = .2; i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(png); t.links.new(i.outputs[0], b.inputs["Base Color"]); return m
def save(a, png):
    h, w = a.shape[:2]; i = bpy.data.images.new("t", w, h); q = np.ones((h, w, 4), np.float32); q[..., :3] = np.clip(l2s(a), 0, 1); i.pixels.foreach_set(q.ravel()); i.filepath_raw = png; i.file_format = "PNG"; i.save(); bpy.data.images.remove(i)
def mesh(name, vs, fs, uv):
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(p) for p in vs], [], fs); u = me.uv_layers.new(name="UVMap")
    for l in me.loops: u.data[l.index].uv = uv[l.vertex_index]
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); OUT.append(o); return o
def front(fs, vs): return [f if (vs[f[1]]-vs[f[0]]).cross(vs[f[2]]-vs[f[0]]).y < 0 else f[::-1] for f in fs]
if __name__ == "__main__":
    rocks = sorted(n for n in NEAR if "Snow" not in n and "Cone" not in n); quick = os.environ.get("QUICK")
    for k, n in enumerate(rocks):
        s, row = spec(n); f = bend(s, row); X, Y, Z = C.grid(s); cuts = () if "bend" not in s else (0,) if s["bend"][0] == "corner" else tuple(np.array([-1.2, 1.0])*(1 if s["bend"][1] > 0 else -1)); fixed, lines = edgekeys(X, Y, Z, "top" in s, cuts); vp, fs, err = fit(X, Y, Z, fixed, lines, max(N1, len(fixed)+8, 110 if "End" in n or n.startswith("Cliff_Hand") and n[-1] == "3" else 0))        # the notch and the bent ends keep more of their outline; there are few on a map
        flat = [V((X[p], Y[p], Z[p])) for p in vp]; fs = front(fs, flat); cx, cy = (k % 8)*TW, (k//8)*TH; tu = lambda x, z: ((cx+2+(x+4)/8*(TW-4))/1024, (cy+2+(z-Z0)/(Z1-Z0)*(TH-4))/512); vs = [f(*p) for p in flat]; uv = [tu(p.x, p.z) for p in flat]
        RIM[n] = (f, [(float(X[p]), float(Y[p]), float(Z[p])) for p in sorted(q for q in fixed if q[1] == X.shape[1]-1)])
        i = len(vs); vs += [f(-4, float(Y[:, 0].max())+.15, -.9), f(4, float(Y[:, 0].max())+.15, -.9), f(4, float(Y[:, 0].max())+.15, .8), f(-4, float(Y[:, 0].max())+.15, .8)]; uv += [tu(-4, 0), tu(4, 0), tu(4, .8), tu(-4, .8)]; fs = fs+[(i, i+1, i+2), (i, i+2, i+3)]      # a plate behind the foot closes the gap under it
        o = mesh(n+"_Far", vs, fs, uv); print("FAR", n, "tris", len(fs), "worst error %.2f m" % err)
        if not quick: xs, tz = X[:, 0], Z[:, -1]; a = bake(catch([(NEAR[n], (0, 0, 0))]), f, -4-8*2/(TW-4), 4+8*2/(TW-4), lambda x: float(wave(x)), lambda x: float(np.interp(x, xs, tz)), Z0-(Z1-Z0)*2/(TH-4), Z1+(Z1-Z0)*2/(TH-4), TW, TH); AT[cy:cy+TH, cx:cx+TW] = a
    png = HF+"/CliffFar_1024x512.png"
    if not quick: save(AT, png)
    m = material("CliffFar", png); [o.data.materials.append(m) for o in OUT]
    for n in sorted(n for n in NEAR if "Cap" in n):                          # snow caps: a place for every corner of the rock's own far top line, so no rock pokes through; heights as the near snow is seen from the front
        (f, rim), T = RIM[ROCK(n)], catch([(NEAR[n], (0, 0, 0)), (NEAR[ROCK(n)], (0, 0, 0))]); vs, bd, fs = [], [], []; deep = .45 if n[-3:] in ("_In", "Out") else 1
        for x, y, z in rim:
            top, low = rimline(T, f, min(max(x, -3.98), 3.98), z); vs += [f(x, y-.15, min(low, z-.05)), f(x, y-.05, max(top, z+.10)), f(x, y+5.6*deep, 7.67+(min(0, z-8) if "Hand" in n else 0))]; bd += [.25, -.1, 0]
        for i in range(len(rim)-1):
            for j in range(2): a, c = i*3+j, i*3+j+3; fs += [(a, c, c+1), (a, c+1, a+1)]
        o = mesh(n+"_Far", vs, fs, [(1, 1)]*len(vs)); u = o.data.uv_layers.new(name="bend"); [u.data[l.index].__setattr__("uv", (bd[l.vertex_index], 0)) for l in o.data.loops]; o.data.uv_layers[0].name = "cover"
        o.data.polygons.foreach_set("use_smooth", [True]*len(fs)); o.data.materials.append(bpy.data.materials["Snow_GroundShader"]); print("FAR", n, "tris", len(fs))
    # the 48 m block: six columns in one mesh with one picture, the snow painted on
    BL = [["Steep_B", "Steep_C", "Steep_Ledge_6", "Steep_A", "Steep_C", "Steep_B"], ["Steep_C", "Steep_Ledge_4", "Steep_B", "Steep_A", "Steep_B", "Steep_A"], ["Steep_Top_D", "Steep_Top_B", "Steep_Top_E", "Steep_Top_A", "Steep_Top_C", "Steep_Top_D"]]; items = []; XX, YY, ZZ = [], [], []
    for c in range(6):
        G = [C.grid(ALL["Cliff_"+BL[r][c]]) for r in range(3)]; off = 8*c-20; XX.append(np.concatenate([G[r][0][:, (0 if r == 0 else 1):] for r in range(3)], 1)+off); YY.append(np.concatenate([G[r][1][:, (0 if r == 0 else 1):]+2*r for r in range(3)], 1)); ZZ.append(np.concatenate([G[r][2][:, (0 if r == 0 else 1):]+8*r for r in range(3)], 1))
        items += [(NEAR["Cliff_"+BL[r][c]], (off, 2*r, 8*r)) for r in range(3)]+[(NEAR["Cliff_Snow_Cap_"+BL[2][c][-1]], (off, 4, 16))]
    cat = lambda L: np.concatenate([q[(1 if i else 0):] for i, q in enumerate(L)], 0); X, Y, Z = cat(XX)[::2, ::2], cat(YY)[::2, ::2], cat(ZZ)[::2, ::2]; n, mm = X.shape
    P = np.stack([X, Y, Z], 2)
    kz = rdp(P[0], .13); kb = rdp(P[:, 0], .6); kt = rdp(P[:, -1], .30); L = [[(0, j) for j in kz], [(n-1, j) for j in kz], [(i, 0) for i in kb], [(i, mm-1) for i in kt]]; vp, fs, err = fit(X, Y, Z, list(dict.fromkeys(p for q in L for p in q)), [(a, b) for q in L for a, b in zip(q, q[1:])], NB-4*(len(kt)-1)-2)
    vs = [V((X[p], Y[p], Z[p])) for p in vp]; fs = front(fs, vs); BZ0, BZ1 = -.6, 25.8; tu = lambda x, z: ((x+24)/48*(1020/1024)+2/1024, (z-BZ0)/(BZ1-BZ0)*(500/512)+2/512); uv = [tu(p.x, p.z) for p in vs]; i = len(vs); y9 = float(Y[:, 0].max())+.15
    vs += [V((-24, y9, -.9)), V((24, y9, -.9)), V((24, y9, .8)), V((-24, y9, .8))]; uv += [tu(-24, 0), tu(24, 0), tu(24, .8), tu(-24, .8)]; fs += [(i, i+1, i+2), (i, i+2, i+3)]; i = len(vs); white = (.5, 510/512)
    TB = catch(items); f0 = lambda x, y, z: V((x, y, z))
    for q in kt: x, y, z = (float(A[q, -1]) for A in (X, Y, Z)); top, low = rimline(TB, f0, min(max(x, -23.98), 23.98), z); vs += [V((x, y-.15, min(low, z-.05))), V((x, y-.05, max(top, z+.10))), V((x, y+5.6, 23.67))]; uv += [white]*3
    for a in range(len(kt)-1):
        for j in range(2): p = i+a*3+j; fs += [(p, p+3, p+4), (p, p+4, p+1)]
    o = mesh("Cliff_Block48_Far", vs, fs, uv); print("BLOCK tris", len(fs), "worst error %.2f m" % err); png = HF+"/not_used/CliffFarBlock_1024x512.png"
    if not quick:
        xs, tz = X[:, 0], Z[:, -1]; a = bake(TB, lambda x, y, z: V((x, y, z)), -24-48*2/1020, 24+48*2/1020, lambda x: float(wave(((x+24) % 8)-4)), lambda x: float(np.interp(x, xs, tz)), BZ0-(BZ1-BZ0)*2/500, BZ1+(BZ1-BZ0)*10/500, 1024, 512, 2); a[505:] = SNOW; save(a, png)
    o.data.materials.append(material("CliffFarBlock", png))
    for o in OUT:
        if "Block" in o.name: continue                                          # dropped by the Lead on 24 Dec, it stays in the blend and in not_used/
        bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=f"{FBX}/{o.name}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    bpy.ops.wm.save_as_mainfile(filepath=HF+"/CliffFar_v10.blend")
