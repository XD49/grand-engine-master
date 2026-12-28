# ART-BANK-1: the 17 grey snow banks of the crash site remade as wind drifts (same names, same places), plus six drift wedges at the ends of the hulls.
#   blender -b --factory-startup -P drifts.py       reads ../v02b_faces/CrashSite_v02.blend, writes CrashSite_v03.fbx (whole site), CrashDrifts_col.fbx (solid shapes) + CrashSite_v03.blend here
# The game lays every BERM_ part on the ground: z here = height over the snow. It cuts faces with an edge over 2 m and that breaks smooth shading, so no edge here is over 1.9 m.
# uv 0 = (1, 1): the snow shader draws full fresh snow. uv 1 x = bend: crest under 0 (catches light), steep lee face 0.25 (keeps the shader's bare rock off it).
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from keep_snow import mark
import bpy, bmesh, math, numpy as np; from mathutils import Vector as V
H = os.path.dirname(os.path.abspath(__file__)); bpy.ops.wm.open_mainfile(filepath=H+"/../v02b_faces/CrashSite_v02.blend"); D = bpy.data.objects; SINK = .25; STAT = {}
sm = lambda a, b, x: (lambda t: t*t*(3-2*t))(np.clip((np.asarray(x, float)-a)/(b-a), 0, 1))
# nothing may be buried: the model's points and the game's own fires, bodies and cases (CrashWatchSettings.cs)
KEEP = [tuple(o.matrix_world.translation)[:2] for o in D if o.type == "EMPTY" and o.name.startswith(("PT_Fire", "PT_Crew", "PT_Log", "PT_Axe", "PT_Bench"))]+[(2, -1.8), (13.5, -27.4), (25, -16.5), (19.02, -31.61), (15, 20), (24.24, 27.77), (4.2, -5.9), (13.5, 2), (16.5, 3), (19.5, 37.5), (22, 36.5), (31, -8), (8.3, -32.5), (17.5, 6.5), (15.6, -43.2)]
def clear(x, y): return min([1.]+[float(sm(.7, 2.2, math.hypot(x-a, y-b))) for a, b in KEEP])
def noise(x, y): return .5*math.sin(.61*x+.37*y+1)+.3*math.sin(1.13*x-.83*y+2)+.2*math.sin(1.9*x+1.7*y+.5)
def grid(P, bend): n, m = P.shape[:2]; return [tuple(p) for p in P.reshape(-1, 3)], [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1)], list(np.asarray(bend).reshape(-1))
def put(name, vs, F, bend, col):
    if name in D: bpy.data.objects.remove(D[name])
    me = bpy.data.meshes.new(name); me.from_pydata(vs, [], F); b = bmesh.new(); b.from_mesh(me); bmesh.ops.triangulate(b, faces=b.faces, quad_method="SHORT_EDGE"); bmesh.ops.recalc_face_normals(b, faces=b.faces)
    if not col and sum(f.normal.z*f.calc_area() for f in b.faces) < 0: bmesh.ops.reverse_faces(b, faces=b.faces)
    b.to_mesh(me); b.free(); me.polygons.foreach_set("use_smooth", [not col]*len(me.polygons))
    if not col:
        a, c = me.uv_layers.new(name="cover"), me.uv_layers.new(name="bend")
        for l in me.loops: a.data[l.index].uv = (1, 1); c.data[l.index].uv = (bend[l.vertex_index], 0)
        me.update(); mark(me, 1)
    me.materials.append(bpy.data.materials["M_dfe3e6"]); o = bpy.data.objects.new(name, me); (COL if col else bpy.data.collections["Geo"]).objects.link(o); return o
def solid(name, vs, F, zb=-.6):                                        # closed: the top, a bottom under the snow, sides all round
    used = sorted({i for f in F for i in f}); k = {i: n for n, i in enumerate(used)}; vs = [vs[i] for i in used]; F = [tuple(k[i] for i in f) for f in F]; n = len(vs); E = {}
    for f in F:
        for a, b in zip(f, f[1:]+f[:1]): E[(a, b)] = 1
    put("COL_"+name, vs+[(x, y, zb) for x, y, z in vs], F+[tuple(n+i for i in reversed(f)) for f in F]+[(b, a, n+a, n+b) for a, b in E if (b, a) not in E], [], True)
COL = bpy.data.collections.new("Collision"); bpy.context.scene.collection.children.link(COL)
def drift(path, h, ww, wl, seed, nw, k=1.):
    """a drift along a line: the wind comes from -x, so its long rounded side is there; the crest is a sharp edge, the lee side is short and steep"""
    P = [V(p) for p in path]; cum = np.concatenate([[0], np.cumsum([(b-a).length for a, b in zip(P, P[1:])])]); L = cum[-1]; e = 1.1; n = max(4, math.ceil((L+2*e)/(.95*k)))+1; S = np.linspace(-e, L+e, n); rows, bend = [], []
    W = [(t, 0) for t in np.linspace(0, 1, nw)]+[(1, t) for t in (.06, .42, 1.)]
    for s in S:
        x = np.interp(s, cum, [p.x for p in P]); y = np.interp(s, cum, [p.y for p in P])+min(s, 0)+max(s-L, 0); f = (s+e)/(L+2*e); a = math.sin(math.pi*min(max(f, 0), 1))**.62; hh = h*a*(.86+.22*noise(y*.8+seed, seed)); c = x+.45*noise(seed, y*.7)+.9*(1-a)*.6; r, bd = [], []; g = .35+.65*a
        for t, u in W:
            X = c-ww*g*(1-t) if u == 0 else c+wl*g*u; z = hh*(.62*t**1.25+.38*float(sm(0, 1, t))) if u == 0 else hh*(.93 if u < .1 else (1-u)**1.9)
            if 0 < t < 1 and u == 0: z += .05*a*noise(X*1.7, y*1.3+seed)
            z = z*clear(X, y); edge = (t == 0) or u == 1 or s in (S[0], S[-1]); r.append((X, y, -.15 if edge else max(z, -.15))); bd.append(0 if edge else -.35 if (t == 1 and u < .1) else .25 if u else 0)
        rows.append(r); bend.append(bd)
    return grid(np.array(rows), bend)
old = {}
for o in [o for o in D if o.name.startswith("BERM_")]: v = [o.matrix_world @ q.co for q in o.data.vertices]; old[o.name] = [(p.x, p.y, p.z) for p in v]
for i, (n, v) in enumerate(sorted(old.items())):
    if n == "BERM_NoseBank": a = ([(33.6, 28.2), (33.9, 30.4), (34, 32.6), (33.6, 34.8), (33, 36)], 1.95, 5.8, 1.9, 3.3)     # the fight spot: 1.9 m, he walks up its long side
    else: c = v[1::3]; east = "_E_" in n; h = max(p[2] for p in c); a = ([(p[0]+(.5 if east else -.2), p[1]) for p in c], 1.02*h, 2.7, 1.25, i*1.7)
    put(n, *drift(*a, 9 if "Nose" in n else 5, .68 if "Nose" in n else 1.), False); vs, F, _ = drift(*a, 4 if "Nose" in n else 3, 2.1); solid(n, vs, F)
def mouth(name, hull, x0, out, side, H=1.55, sill=.42):
    """drift blown in at an open end: high against one wall, a low sill of snow across the rest, so he can always walk in"""
    M = D[hull].matrix_world
    def g(du, dv):
        U = np.arange(-3.2, 3.41, du); T = np.arange(-3.6, 5.01, dv); P = np.zeros((len(U), len(T), 3)); B = np.zeros((len(U), len(T)))
        for i, u in enumerate(U):
            for j, t in enumerate(T):
                q = M @ V((x0+out*u, side*t, 0)); w = .25*noise(q.x*1.3, q.y*1.3); hi = float(sm(-.3, 1.5+w, t)*sm(4.6, 2.3, t)); reach = 1.3+1.6*hi+w; win = float(sm(-3.0, -.6-w, u)*sm(reach+.5, .1, u)); lo = float(sm(-3.3, -1.9, t))
                z = (sill*lo*(1-hi)+H*hi)*win*(1+.12*noise(q.y, q.x)); z *= clear(q.x, q.y); e = i in (0, len(U)-1) or j in (0, len(T)-1); P[i, j] = (q.x, q.y, -.15 if e or z < .03 else z); B[i, j] = .25 if .15 < hi < .85 else -.3 if hi >= .85 and z > .8 else 0
        vs, F, bd = grid(P, B); F = [f for f in F if max(vs[k][2] for k in f) > -.14]; return vs, F, bd
    vs, F, bd = g(.6, .55); u = sorted({i for f in F for i in f}); k = {i: n for n, i in enumerate(u)}; put(name, [vs[i] for i in u], [tuple(k[i] for i in f) for f in F], [bd[i] for i in u], False); vs, F, _ = g(1.1, .955); solid(name, vs, F)
def tip(name, hull, ST, x0, H, wide):
    """drift round a closed end: starts under the hull's skin, so no gap shows below it"""
    M = D[hull].matrix_world; L = ST[-1][0]
    def half(x): w = np.interp(x, [s[0] for s in ST], [s[1] for s in ST]); return w/2
    def g(k, C):
        R = [(x, -1) for x in np.arange(x0, L+.01, .85*k)]+[(L+.05, a) for a in ((-.5, 0, .5) if k == 1 else (0,))]+[(x, 1) for x in np.arange(x0, L+.01, .85*k)[::-1]]; P, B = [], []
        for i, (x, s) in enumerate(R):
            hw = half(x); z0 = np.interp(x, [q[0] for q in ST], [q[3] for q in ST]); y = s*(hw-.45) if abs(s) == 1 else s*hw*1.0; end = float(sm(0, 2.6, x-x0)); nx = .9*float(sm(L-2.5, L, x)) if abs(s) == 1 else 1.; ny = s*(1 if abs(s) == 1 else .8); d = V((nx, ny, 0)).normalized(); top = (M @ V((x, y, z0+.32))).z-SINK; top = max(top, H*(.8+.2*math.sin(i)))*end; r, b = [], []
            for c in C:
                q = M @ V((x, y, 0)); e = (M.to_3x3() @ d); w = wide*(.45+.55*end)*(1+.2*noise(i, 3)); X, Y = q.x+e.x*(c*w if c >= 0 else c), q.y+e.y*(c*w if c >= 0 else c); z = top*(1-.2*c-.8*float(sm(0, 1, c))) if c >= 0 else top-.35
                z *= clear(X, Y); edge = c == C[-1] or i in (0, len(R)-1); r.append((X, Y, -.15 if edge else z)); b.append(0)
            P.append(r); B.append(b)
        return grid(np.array(P), B)
    put(name, *g(1, (-.6, 0, .18, .4, .7, 1)), False); vs, F, _ = g(1.4, (-.6, 0, .4, .7, 1)); solid(name, vs, F)
mouth("BERM_Wedge_Mid_Rear", "HULL_Mid", 0, -1, 1); mouth("BERM_Wedge_Mid_Front", "HULL_Mid", 15, 1, -1); mouth("BERM_Wedge_Nose_Open", "HULL_Nose", 0, -1, 1); mouth("BERM_Wedge_Tail_Open", "HULL_Tail", 0, -1, -1)
tip("BERM_Wedge_Nose_Tip", "HULL_Nose", [(0, 4.4, 4.2, 0), (5.5, 4.4, 4.2, 0), (8, 3.8, 3.6, .25), (9.6, 3, 2.9, .55), (10.6, 1.4, 1.6, 1)], 6, .75, 2.2)
tip("BERM_Wedge_Tail_Tip", "HULL_Tail", [(0, 4.4, 4, 0), (5, 4.4, 4, 0), (8, 3.4, 3.4, .35), (11, 2.2, 2.8, .8)], 5.6, .7, 2.4)
def export(objs, f):
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs: o.hide_set(False); o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]; bpy.ops.export_scene.fbx(filepath=H+"/"+f, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True, add_leaf_bones=False, bake_anim=False)
export([o for c in ("Geo", "Points", "Markers") for o in bpy.data.collections[c].objects], "CrashSite_v03.fbx"); export(list(COL.objects), "CrashDrifts_col.fbx")
bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=H+"/CrashSite_v03.blend")
