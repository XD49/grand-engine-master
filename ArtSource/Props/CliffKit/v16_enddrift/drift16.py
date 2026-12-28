# ART-CLIFF-11: a lopsided drift with rock showing through, laid over the round bank at the end of a cliff wall. Three rows high (24 m).
# blender -b --factory-startup -P drift16.py -- <fbx folder>
# Local frame = the kit's: x along the wall (0 = the middle of the LAST column of row 1, the wall ends at x 4), y into the hill, z over the foot of row 1. Built for the right end, mirrored for the left.
# Rock: finished top-row walls and their snow caps, bent round a corner. Nothing new is modelled. S = the sheltered end (long bulge, low tail). W = the windy end (scoured, more rock).
import sys, os, math, random, numpy as np; H16 = os.path.dirname(os.path.abspath(__file__))
E0 = 4.; UP, CR, TOP, ST = 13.86, 16.86, 24., 1.05                    # the Level Designer's bank (test1.py): crest from 13.9 to 16.9 m past the wall's end, 24 m high, 46 degrees
ss = lambda a, b, x: (lambda t: t*t*(3-2*t))(np.clip((np.asarray(x, float)-a)/(b-a), 0, 1))
rad = math.radians
def bank(x, y): u = x-E0; d = np.hypot(np.maximum(np.maximum(0, UP-u), u-CR), np.maximum(-6-y, 0)); return TOP-ST*d
# buttress: centre angle round the crest (0 = straight out from the wall's end, 90 = to the front), radius of the bend, z of its rock top, metres of rock showing at the middle, wall pieces
RIBS = dict(S=[(122, 9.0, 17.5, 5.5, "ACB"), (66, 8.0, 9.5, 3.8, "DA")], W=[(128, 9.0, 19.5, 5.0, "BDA"), (88, 10.5, 13.5, 6.3, "CAB"), (40, 8.0, 7.5, 3.8, "EC")])
BULGE = dict(S=[(28, 30, 5.0)], W=[(70, 24, 2.2), (0, 14, 1.4)])      # angle, width, metres pushed out
TAIL = dict(S=[(33, 29, -20, 13, 4.6)], W=[(14, 31, 25, 8, 2.4)])                        # low drift at the foot: angle and distance from the crest, its heading, length, height
C0 = np.array((E0+15.4, -6.))
def ribs(k):
    R = []
    for a, rb, zt, h, w in RIBS[k]:
        d = np.array((math.cos(rad(a)), -math.sin(rad(a)))); s = (TOP-(zt-h))/ST+1.5*math.cos(rad(a)); R.append((C0+d*(s-rb), d, rb, zt, w))      # the face stands where the bank is zt-h high
    return R
def snow(k, x, y):
    x, y = np.asarray(x, float), np.asarray(y, float); r = np.hypot(x-C0[0], y-C0[1]); th = np.degrees(np.arctan2(-(y-C0[1]), x-C0[0])); n = .5*np.sin(.31*x+.17*y+1)+.35*np.sin(.53*x-.41*y+2)+.2*np.sin(.9*x+.8*y)
    z = bank(x, y)+.75+.35*n
    for a, w, s in BULGE[k]: z = z+ST*s*np.exp(-((th-a)/w)**2)*ss(3, 9, r)
    for (c, d, rb, zt, w), RR in zip(ribs(k), RIBS[k]):
        h16 = RR[3]/ST+1.2; px, py = x-c[0], y-c[1]; a = px*d[0]+py*d[1]; b = px*d[1]-py*d[0]; q = rb-np.hypot(np.maximum(a, 0), b)+np.maximum(-a, 0); z = np.maximum(z, np.where(q > 2.6, np.minimum(zt+.25+1.0*(q-2.6), bank(x-d[0]*h16, y-d[1]*h16)+.9)+.2*n, -99))
        foot = np.minimum(zt-RR[3]+.9+.25*n, bank(x, y)+.75+2.4*np.exp(-(np.minimum(q-1, 0)/3.2)**2)); z = np.where((q <= 2.6) & (a > 0), np.maximum(z, foot), z)          # snow banked at the rock's foot
    z = z+.9*np.sin(th/11.+(1 if k == "S" else 4))*ss(4, 14, r)*ss(-3, 3, y*-1.-4)          # shallow gullies down the slope
    crown = TOP+1.0+.35*n-.10*np.abs(r-3)+.05*np.maximum(y, 0); z = np.where(z > crown-1, np.minimum(z, crown-1+(1-np.exp(-np.clip(z-crown+1, 0, 50)))), z)          # a soft top, no point
    for a, dist, hd, L, h in TAIL[k]:
        q = C0+dist*np.array((math.cos(rad(a)), -math.sin(rad(a)))); d = np.array((math.cos(rad(hd)), -math.sin(rad(hd)))); p = (x-q[0])*d[0]+(y-q[1])*d[1]; b = -(x-q[0])*d[1]+(y-q[1])*d[0]+.03*p*p
        t = h*np.exp(-(p/L)**2)*np.where(b > 0, np.exp(-(b/6.5)**2), np.exp(-(b/3.2)**2)); z = np.where(z < t+4, np.logaddexp(np.maximum(z, -60)*1.2, (t*1.6-2.4-12*ss(1.5, .2, t))*1.2)/1.2, z)
    f = np.maximum(ss(3, 16, y), ss(10, 3, x-E0+9.+.0*y)*0)                                   # sinks into the hill behind and under the ground at its rim
    return z-4.5*f
def build(k, src):
    """returns dict(snow=(v,f), rock=[(v,f,uv)], caps=[(v,f)]) in the right end's frame"""
    r = random.Random(3 if k == "S" else 8); xs = np.concatenate([np.arange(-12, 6, 1.5), np.arange(6, 53, 1.4), np.arange(54, 62, 2.)]); ys = np.concatenate([np.arange(-46, -36, 2.), np.arange(-36, 3, 1.4), np.arange(3, 17, 2.)]); X, Y = np.meshgrid(xs, ys, indexing="ij")
    J = np.array([[(r.uniform(-.28, .28), r.uniform(-.28, .28)) for _ in ys] for _ in xs]); J[0], J[-1], J[:, 0], J[:, -1] = 0, 0, 0, 0; X, Y = X+J[..., 0], Y+J[..., 1]; Z = snow(k, X, Y); n, m = X.shape
    F = [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1)]; z = Z.reshape(-1); base = np.maximum(-5.0, bank(X, Y).reshape(-1)-1.2); F = [f for f in F if any(z[i] > base[i] for i in f) and max(z[i] for i in f) > -4.5]
    out = dict(snow=(np.stack([X, Y, Z], 2).reshape(-1, 3), F), rock=[], caps=[])
    for c, d, rb, zt, w in ribs(k):
        W = 8.*len(w); a0 = math.atan2(d[1], d[0])
        def bend(V):
            t = a0+V[:, 0]/rb; q = rb-V[:, 1]+1.6; return np.stack([c[0]+q*np.cos(t), c[1]+q*np.sin(t), V[:, 2]-8+zt], 1)
        for i, l in enumerate(w):
            for kind in ("Steep_Top_", "Snow_Cap_"):
                v, f, uv = src["Cliff_"+kind+l]; V = v.copy(); V[:, 0] += 8*i-W/2+4; B = bend(V); g = snow(k, B[:, 0], B[:, 1])
                if kind[1] == "n": keep = [q for q in range(len(f)) if any(B[j, 2] > g[j]-.25 for j in f[q])]; out["caps"].append((B, [f[q] for q in keep], [uv[q] for q in keep]))
                else: keep = [q for q in range(len(f)) if any(B[j, 2] > g[j]-2.5 and V[j, 1] < 3.2 for j in f[q])]; out["rock"].append((B, [f[q] for q in keep], [uv[q] for q in keep]))
    return out
def load(bpy):
    n = [f"Cliff_{a}_{b}" for a in ("Steep_Top", "Snow_Cap") for b in "ABCDE"]
    with bpy.data.libraries.load(H16+"/../v08_game/CliffGame_v08.blend") as (a, b): b.objects = n[:]
    S = {}
    for q, o in zip(n, b.objects): u = o.data.uv_layers[0].data; S[q] = (np.array([v.co for v in o.data.vertices]), [tuple(p.vertices) for p in o.data.polygons], [[tuple(u[i].uv) for i in p.loop_indices] for p in o.data.polygons])
    return S, b.objects[0].data.materials[0]
def objects(bpy, k, side, S, rockmat, snowmat):
    """two meshes: rock, snow (field + caps). side = R or L"""
    B = build(k, S); m = -1 if side == "L" else 1; T = []
    for n, parts in (("Rock", B["rock"]), ("Snow", [(*B["snow"], None)]+B["caps"])):
        V, F, U = [], [], []
        for v, f, uv in parts:
            o = len(V); V += [(m*a, b, c) for a, b, c in v.tolist()]; g = [tuple(i+o for i in q) for q in f]; F += [q[::-1] if m < 0 else q for q in g]; U += [([(0, 0)]*len(q) if uv is None else (uv[i][::-1] if m < 0 else uv[i])) for i, q in enumerate(f)]
        me = bpy.data.meshes.new(f"Cliff_End_Drift_{k}_{side}_{n}"); me.from_pydata(V, [], F); me.uv_layers.new(name="UVMap").data.foreach_set("uv", [c for q in U for t in q for c in t]); me.materials.append(rockmat if n == "Rock" else snowmat); me.validate()
        import bmesh; b = bmesh.new(); b.from_mesh(me); bmesh.ops.delete(b, geom=[q for q in b.verts if not q.link_faces], context="VERTS"); b.to_mesh(me); me.polygons.foreach_set("use_smooth", [n == "Snow"]*len(me.polygons)); T.append(bpy.data.objects.new(me.name, me))
    return T
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); S, rm = load(bpy); sm = bpy.data.materials.new("Snow_GroundShader")
    for k in "SW":
        for side in "RL":
            T = objects(bpy, k, side, S, rm, sm)
            for o in T: bpy.context.scene.collection.objects.link(o); o.data.calc_loop_triangles()
            C = [bpy.data.objects.new("COL_"+o.name, o.data.copy()) for o in T]; [bpy.context.scene.collection.objects.link(o) for o in C]; bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T+C]; bpy.context.view_layer.objects.active = T[0]; print("END", k, side, [(o.name[-4:], len(o.data.loop_triangles), [round(q, 1) for q in o.dimensions]) for o in T])
            bpy.ops.export_scene.fbx(filepath=f"{O}/Cliff_End_Drift_{k}_{side}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
