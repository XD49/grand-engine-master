# ART-CLOTH-1 (b): the clothes he makes from the coat and three pieces of cloth, on the player's body, with the pack.   three directions
#   blender -b --factory-startup -P made_clothes.py      -> MadeClothes_v01.blend, stats.json
#   0 only the coat     1 "Bound": strips round arms, shins and face     2 "Mantle": a hooded shoulder cape under the pack     3 "Blanket": a blanket wound round the hips, below the pack
import bpy, sys, os, math, json, random; from math import sin, cos, pi, radians; from mathutils import Vector as V, Matrix as M; from mathutils.bvhtree import BVHTree; from mathutils.interpolate import poly_3d_calc
HM = os.path.dirname(os.path.abspath(__file__)); CH = HM+"/../../../Characters"
W_COAT, W_SLV, W_STRAP, W_ROPE, W_FLEECE = (0, 139), (144, 199), (204, 219), (222, 229), (232, 255); O_BIG, O_S1, O_S2, O_PLAIN = (0, 111), (116, 139), (144, 167), (172, 239)
class G:
    """one garment part: tubes and strips, u = metres round (2 m repeats), v = a row of the sheet"""
    def __init__(s, name, sheet, mode="near"): s.name, s.sheet, s.mode = name, sheet, mode; s.v, s.f, s.uv = [], [], []
    def loft(s, R, rows, u0=0., vs=None, closed=True, flip=False, skip=None):
        n = len(R[0]); L = sum((V(R[len(R)//2][(j+1) % n])-V(R[len(R)//2][j])).length for j in range(n if closed else n-1)); acc = [0.]; mid = max(R, key=lambda q: sum((V(q[(j+1) % n])-V(q[j])).length for j in range(n if closed else n-1)))
        for j in range(n if closed else n-1): acc.append(acc[-1]+(V(mid[(j+1) % n])-V(mid[j])).length)
        L = acc[-1]; b = len(s.v); s.v += [tuple(p) for q in R for p in q]
        if vs is None:                                                   # length along the loft, true to scale, from the top row on
            d = [0.]; [d.append(d[-1]+sum((V(q[j])-V(p[j])).length for j in range(n))/n) for p, q in zip(R, R[1:])]; k = min(128., (rows[1]-rows[0])/max(d[-1], 1e-6)) if rows not in (W_COAT, O_BIG) else (rows[1]-rows[0])/d[-1]; vs = [rows[0]+x*k for x in d]
        for i in range(len(R)-1):
            for j in range(n if closed else n-1):
                if skip and skip(i, j): continue
                q = [(i, j), (i, j+1), (i+1, j+1), (i+1, j)]; q = q[::-1] if flip else q; s.f.append([b+a*n+c % n for a, c in q]); s.uv.append([((u0+acc[c]/2.) , 1-(vs[a]+.5)/256) for a, c in q])
        return s
    def tube(s, P, r, rows, n=8, up=(0, 0, 1), u0=0., vs=None):
        P = [V(p) for p in P]; R = []
        for i, p in enumerate(P):
            d = (P[min(i+1, len(P)-1)]-P[max(i-1, 0)]).normalized(); a = V(up).cross(d).normalized(); c = d.cross(a); x, y = r[i] if isinstance(r[i], tuple) else (r[i], r[i]); R.append([p+a*x*cos(2*pi*(j+.5)/n)+c*y*sin(2*pi*(j+.5)/n) for j in range(n)])
        return s.loft(R, rows, u0, vs)
    def strip(s, P, wide, nor, rows, u0=0., t=0.):
        """a flat strip along points; nor(i) = the way it faces"""
        P = [V(p) for p in P]; b = len(s.v); u = u0
        for i, p in enumerate(P):
            d = (P[min(i+1, len(P)-1)]-P[max(i-1, 0)]).normalized(); q = d.cross(V(nor[i])).normalized()*wide/2; s.v += [tuple(p-q), tuple(p+q)]
            if i: l = (p-P[i-1]).length/2; s.f.append([b+2*i-2, b+2*i, b+2*i+1, b+2*i-1]); s.uv.append([(u, 1-(rows[0]+.5)/256), (u+l, 1-(rows[0]+.5)/256), (u+l, 1-(rows[1]+.5)/256), (u, 1-(rows[1]+.5)/256)]); u += l
        return s
    def wind(s, a, b_, ra, rb, turns, wide, rows, n=9, u0=0., up=(0, 0, 1), jit=.006, seed=1):
        """wound round a limb from a to b: each turn lies half over the last, never quite even"""
        rd = random.Random(seed); a, b_ = V(a), V(b_); d = (b_-a).normalized(); x = V(up).cross(d).normalized(); y = d.cross(x); P, Nn = [], []; k = int(turns*n)
        jt = [rd.uniform(-jit, jit) for _ in range(k+1)]
        for i in range(k+1): t = i/k; an = 2*pi*i/n; r = ra+(rb-ra)*t+.004+abs(jt[i])*.7; q = x*cos(an)+y*sin(an); P.append(a.lerp(b_, t)+q*r+d*(jt[i]*1.6+.010*sin(an+i*.3))); Nn.append(q)
        base = len(s.v); s.strip(P, wide, Nn, rows, u0)
        for i in range(k+1):                                             # the trailing edge lies on the last turn, the other one dips under
            for e, h in ((0, -.004), (1, .007)): p = V(s.v[base+2*i+e])+Nn[i]*h; s.v[base+2*i+e] = tuple(p)
        return s
E_ = lambda z, a, b, y=0., n=12, x=0.: [(x+a*cos(2*pi*(j+.5)/n)*1.04, y+b*sin(2*pi*(j+.5)/n)*1.04, z) for j in range(n)]
def rough(R, amp, seed): r = random.Random(seed); return [[(p[0]*(1+r.uniform(-amp, amp)), p[1]*(1+r.uniform(-amp, amp)) if abs(p[1]) > .01 else p[1], p[2]+r.uniform(-amp, amp)*.12) for p in q] for q in R]
def hem(q, k, s=.02, seed=1): r = random.Random(seed); return [(x*(1+(k if j % 2 else -k*.6)), y*(1+(k if j % 2 else -k*.6)), z+r.uniform(-s, s)) for j, (x, y, z) in enumerate(q)]          # the edge swings in and out
def coat(low, wide=1.):
    s = G("Coat", "Wool", "skirt"); k = wide
    top_ = [E_(1.505, .125, .100, .0), E_(1.455, .205, .138, .004), E_(1.40, .226, .158, .000), E_(1.28, .222, .168, -.014), E_(1.16, .204, .160, -.030), E_(1.085, .196, .154, -.034)]; body = [E_(1.02, .208*k, .166*k, -.034), E_(.90, .226*k, .182*k, -.034)]
    z = .90
    while z-.13 > low+.02: z -= .13; f = (.90-z); body.append(hem(E_(z, (.226+.09*f)*k, (.182+.10*f)*k, -.030), .012+.05*f, .0, int(z*99)))
    f = .90-low; body.append(hem(E_(low, (.226+.10*f)*k, (.182+.11*f)*k, -.028), .015+.07*f, .012, 3)); s.loft(rough(top_, .012, 2)+body, W_COAT)
    y = lambda z: -.198 if z > 1.2 else -.200                              # the front edge lies over, held by two toggles
    P = [(.035, -.140, 1.47), (.040, -.172, 1.38), (.045, -.194, 1.26), (.045, -.206, 1.12)]+[(.050, -.034-(.182+.11*(.90-z))*k*1.04-.012, z) for z in ((.96, low+(.96-low)*.45, low+.03) if low < .85 else ())]; s.strip(P, .085, [(0, -1, 0)]*len(P), (30, 41), .3)
    for q in (-1, 1):
        s.tube([(q*.110, .0, 1.440), (q*.215, -.004, 1.446), (q*.330, -.004, 1.428), (q*.415, -.004, 1.416), (q*.458, -.004, 1.410), (q*.500, -.008, 1.405), (q*.610, -.024, 1.395), (q*.735, -.043, 1.381)], [(.092, .080), (.098, .092), (.088, .086), (.080, .080), (.083, .083), (.080, .080), (.076, .074), (.070, .066)], W_SLV, 9, u0=.2+.4*(q > 0))
        s.tube([(q*.705, -.039, 1.385), (q*.745, -.044, 1.380), (q*.750, -.044, 1.380)], [(.076, .072), (.080, .075), (.058, .054)], W_FLEECE, 9)
    c = G("Collar", "Wool"); c.loft(rough([E_(1.462, .150, .122, .0), E_(1.515, .172, .152, -.004), E_(1.575, .156, .144, -.010), E_(1.560, .108, .105, -.010)], .02, 4), W_FLEECE); return [s, c]
def legs(cut=0):
    """cut: under a long hem the trousers begin at the mid thigh, so that a lifted thigh has nothing to push through the cloth"""
    s = G("Trousers", "Wool", "legs")
    for q in (-1, 1): s.tube(([(q*.092, -.030, .945), (q*.100, -.026, .80)] if not cut else [(q*.105, -.020, .74), (q*.107, -.018, .70)])+[(q*.110, -.014, .655), (q*.117, -.004, .555), (q*.122, .0, .493), (q*.127, .006, .435), (q*.142, .025, .315), (q*.158, .046, .150)], ([(.098, .122), (.110, .120)] if not cut else [(.098, .102), (.099, .103)])+[(.100, .104), (.090, .092), (.094, .096), (.090, .092), (.092, .094), (.082, .084)], W_SLV, 9, (1, 0, 0), vs=[144+x*55/7 for x in range(8)])
    return [s]
def feet():
    """rags round the feet, bulky, tied with rope: the boots of a man who has none"""
    s = G("FootRags", "Ochre", "feet"); t = G("FootTies", "Wool", "feet"); rd = random.Random(8)
    for q in (-1, 1):
        cx = lambda y: q*(.150+(.052-y)*-.10); r = lambda y, w, h, lo=.0: [(cx(y)+w*cos(a)*1.02, y, lo+max(0, (h-lo)*(.42+.60*sin(a)))) for a in [2*pi*(j+.5)/9 for j in range(9)]]
        s.loft([[(q*.142, .134, .05)]*9, r(.128, .040, .10), r(.105, .062, .16), r(.040, .074, .185), r(-.045, .078, .150), r(-.115, .076, .122), r(-.165, .066, .102), r(-.182, .046, .078), [(q*.127, -.190, .040)]*9], O_PLAIN, .13+.4*(q > 0), flip=q > 0); s.wind((q*.163, .050, .10), (q*.150, .038, .275), .082, .092, 2.6, .10, O_S1, 9, seed=5+q)
        for y, w, h in ((-.06, .080, .152), (-.012, .080, .172)): R = r(y, w, h); t.tube(R+R[:1], [.008]*10, W_ROPE, 4, (0, 1, 0))
        t.wind((q*.161, .048, .150), (q*.158, .046, .185), .098, .100, 1.5, .020, W_ROPE, 8)
    return [s, t]
def rope(z=1.075, a=.204, b=.162, y=-.034, two=True):
    s = G("Rope", "Wool"); 
    for k in range(2 if two else 1): R = E_(z-k*.026, a+.012, b+.012, y, 12); R = [(p[0], p[1], p[2]+.012*sin(j*1.3+k)) for j, p in enumerate(R)]; s.tube(R+R[:1], [.0115]*13, W_ROPE, 5)
    for x, l in ((.055, .20), (.080, .13)): s.tube([(x, y-(b+.02)*1.04, z-.01), (x+.012, y-(b+.035)*1.04, z-.05), (x+.02, y-(b+.03)*1.04, z-l)], [.011, .0105, .013], W_ROPE, 5, (0, 1, 0))
    return [s]
class Shell:
    """cloth laid over what is already there: rays from outside find the clothes and the body"""
    def __init__(s, obs):
        v, f = [], []; dg = bpy.context.evaluated_depsgraph_get()
        for o in obs: e = o.evaluated_get(dg); me = e.to_mesh(); b = len(v); v += [o.matrix_world @ q.co for q in me.vertices]; f += [[b+i for i in p.vertices] for p in me.polygons]; e.to_mesh_clear()
        s.t = BVHTree.FromPolygons(v, f)
    def r(s, c, a, off, lo=.03, far=.6):
        d = V((cos(a), sin(a), 0)); h = s.t.ray_cast(V(c)+d*far, -d, far)[0]; return max(lo, (h-V(c)).dot(d) if h else lo)+off
def wide(sh, c, a, off, lo=.03, far=.6, da=.26, dz=.028):
    """the farthest of a small patch of rays: nothing narrow, like a nose, can stand through between two columns"""
    return max(sh.r((c[0], c[1], c[2]+z), a+x, 0, lo, far) for x in (-da, -da/2, 0, da/2, da) for z in (-dz, 0, dz))+off
def headwrap(sh, s, zs, off, c=(0, -.05), n=12, rows=O_PLAIN, u0=0., seed=1, smooth=1, skip=None, top=None, ray=None):
    R = []; rd = random.Random(seed)
    for z in zs: q = [ray(sh, (c[0], c[1], z), 2*pi*(j+.5)/n, off, .05) if ray else sh.r((c[0], c[1], z), 2*pi*(j+.5)/n, off, .05) for j in range(n)]; [q.__setitem__(slice(None), [max(q[j], (q[j-1]+q[(j+1) % n])/2) for j in range(n)]) for _ in range(smooth)]; R.append([(c[0]+(x+rd.uniform(0, .006))*cos(2*pi*(j+.5)/n), c[1]+(x+rd.uniform(0, .006))*sin(2*pi*(j+.5)/n), z+.010*sin(j*1.1+z*40)) for j, x in enumerate(q)])
    if top: R.append([(c[0], c[1], top)]*n)
    s.loft(R[::-1] if zs[0] < zs[-1] else R, rows, u0, skip=skip); return R
# ---- the player
bpy.ops.wm.open_mainfile(filepath=CH+"/BaseMesh/v03_zones/Mannequin_v03_zoned.blend"); sc = bpy.context.scene; arm = next(o for o in sc.objects if o.type == "ARMATURE"); Z = {o.name: o for o in sc.objects if o.type == "MESH" and o.name.startswith("Body_")}; bone = {b.name for b in arm.data.bones}; mx = "mixamorig:"
def mat(name, img):
    m = bpy.data.materials.new(name); m.use_nodes = True; q = m.node_tree; pb = q.nodes["Principled BSDF"]; pb.inputs["Roughness"].default_value = .95; pb.inputs["Specular IOR Level"].default_value = .2; i = q.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(img, check_existing=True); q.links.new(i.outputs[0], pb.inputs["Base Color"])
    g = q.nodes.new("ShaderNodeMath"); g.operation = "GREATER_THAN"; g.inputs[1].default_value = .5; q.links.new(i.outputs[1], g.inputs[0]); q.links.new(g.outputs[0], pb.inputs["Alpha"]); m.surface_render_method = "DITHERED"; return m
MAT = {k: mat(k, f"{HM}/tex/{k}.png") for k in ("Wool", "Ochre")}
grey = bpy.data.materials.new("body"); grey.use_nodes = True; grey.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.15, .15, .15, 1); grey.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .95
for o in Z.values(): o.data.materials.clear(); o.data.materials.append(grey); o.data.polygons.foreach_set("material_index", [0]*len(o.data.polygons))
def play(c):
    old = set(bpy.data.objects); f = c.split("|"); bpy.ops.import_scene.fbx(filepath=f"{CH}/BaseMesh/v03/mixamo/{f[0]}/{f[1]}.fbx"); new = [o for o in bpy.data.objects if o not in old]; a = next(o for o in new if o.type == "ARMATURE").animation_data.action; a.use_fake_user = True; [bpy.data.objects.remove(o) for o in new]; return a
PK = "Rifle_Pack_49|"; CLIP = {"idle": (PK+"idle", .3), "run": (PK+"run forward", .1), "run2": (PK+"run forward", .6), "aim": (PK+"idle aiming", .5), "crouch": (PK+"walk crouching forward", .3)}; ACT = {k: play(c) for k, (c, _) in CLIP.items()}
def pose(k):
    arm.animation_data_create()
    if k is None: arm.animation_data.action = None; [setattr(b, "matrix_basis", M()) for b in arm.pose.bones]; sc.frame_set(0)
    else: a = ACT[k]; arm.animation_data.action = a; arm.animation_data.action_slot = a.slots[0]; r = a.frame_range; sc.frame_set(int(r[0]+(r[1]-r[0])*CLIP[k][1]))
    bpy.context.view_layer.update()
def skin():
    A = arm.matrix_world; Ai = A.inverted(); return {b.name: A @ arm.pose.bones[b.name].matrix @ b.matrix_local.inverted() @ Ai for b in arm.data.bones}
def surface():                                                       # the body's triangles with weights, as posed now
    dg = bpy.context.evaluated_depsgraph_get(); B = []; K = skin()
    for n, o in Z.items():
        nm = [g.name for g in o.vertex_groups]; W = [{nm[g.group]: g.weight for g in v.groups if nm[g.group] in bone} for v in o.data.vertices]; o.data.calc_loop_triangles(); P = [blend(w, K) @ (o.matrix_world @ v.co) for v, w in zip(o.data.vertices, W)]; B += [(n, [P[i] for i in t.vertices], [W[i] for i in t.vertices]) for t in o.data.loop_triangles]
    return B
def blend(w, K):
    m = M(((0,)*4,)*4); t = sum(w.values()) or 1
    for b, x in w.items(): m = m+K[b]*(x/t)
    return m
def tree(B, ok): T = [t for t in B if ok(t[0])]; return T, BVHTree.FromPolygons([p for t in T for p in t[1]], [(3*i, 3*i+1, 3*i+2) for i in range(len(T))])
def near(T, c):
    T, bv = T; q, _, i, _ = bv.find_nearest(c); w = {}
    for k, x in zip(poly_3d_calc(T[i][1], q), T[i][2]):
        for b, y in x.items(): w[b] = w.get(b, 0)+k*y
    return w
sm = lambda a, b, x: (lambda t: t*t*(3-2*t))(max(0, min(1, (x-a)/(b-a)))); limb_ = lambda n: any(k in n for k in ("Arm", "Hand"))
def trees(B): return {"L": tree(B, lambda n: n.endswith("L") or n in ("Body_Torso", "Body_Hips")), "R": tree(B, lambda n: n.endswith("R") or n in ("Body_Torso", "Body_Hips")), "core": tree(B, lambda n: n in ("Body_Torso", "Body_Hips", "Body_Head")), "armL": tree(B, lambda n: n.endswith("L") and limb_(n)), "armR": tree(B, lambda n: n.endswith("R") and limb_(n)), "legL": tree(B, lambda n: n.endswith("L") and not limb_(n)), "legR": tree(B, lambda n: n.endswith("R") and not limb_(n)), "head": tree(B, lambda n: n == "Body_Head"), "up": tree(B, lambda n: n in ("Body_Torso", "Body_UpperArm_L", "Body_UpperArm_R"))}
def weight(mode, c, T):
    s = "L" if c.x > 0 else "R"
    if mode == "head": return near(T["head"], c)
    if mode == "pack": return {mx+"Spine2": 1.}
    if mode == "cape":                                                # follows the back and, out to the sides, the upper arms
        w = near(T["up"], c); return {k: v for k, v in w.items() if v > .02}
    if mode in ("feet", "legs") : return near(T["leg"+s], c)
    if mode == "skirt" and c.z < 1.0 and abs(c.x) < .45:
        t = sm(1.0, .62, c.z)*.86 if c.z < 1.0 else 0; t = (1-sm(.62, 1.0, c.z))*.86; l = .5+.5*max(-1, min(1, c.x/.13)); l = sm(0, 1, l); return {mx+"Hips": 1-t, mx+"LeftUpLeg": t*l, mx+"RightUpLeg": t*(1-l)}
    if abs(c.x) > .27 and c.z > 1.25: return near(T["arm"+s], c)
    if c.z > 1.47 and abs(c.x) < .16: return near(T["core"], c)
    return near(T["L" if c.x > 0 else "R"] if c.z > .84 else T["leg"+s], c)
def build(g, T, posed=False):
    me = bpy.data.meshes.new(g.name); P = [V(p) for p in g.v]; K = skin() if posed else None; W = []
    for i, p in enumerate(P):
        w = weight(g.mode, p, T); w = dict(sorted(w.items(), key=lambda a: -a[1])[:4]); t = sum(w.values()); w = {k: x/t for k, x in w.items()}; W.append(w)
        if posed: P[i] = blend(w, K).inverted() @ p                   # drawn as it hangs in the standing pose, then taken back to the T pose
    me.from_pydata([tuple(p) for p in P], [], g.f); L = me.uv_layers.new(name="UVMap"); k = 0
    for uv in g.uv:
        for q in uv: L.data[k].uv = q; k += 1
    me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); me.materials.append(MAT[g.sheet]); o = bpy.data.objects.new(g.name, me); sc.collection.objects.link(o)
    for i, w in enumerate(W):
        for b, x in w.items(): (o.vertex_groups.get(b) or o.vertex_groups.new(name=b)).add([i], x, "REPLACE")
    m = o.modifiers.new("Armature", "ARMATURE"); m.object = arm; q = o.matrix_world.copy(); o.parent = arm; o.matrix_world = q; bpy.context.view_layer.update(); return o
pose(None); TT = trees(surface()); pose("idle"); TI = trees(surface()); SK = skin(); D = {}
# ---- the pack, as in ../../../Characters/Stoker/G/v15pack, on the same bone, moved out by the thickness of the clothes
with bpy.data.libraries.load(CH+"/Stoker/G/v15pack/pack15_HIGH3.blend") as (a, b): b.objects = [n for n in a.objects if n in ("chest", "grille_door", "basket", "fuel", "embers", "pk_board", "pk_rag", "Armature") or n.startswith(("pk_rope", "pk_tie"))]
for o in b.objects: sc.collection.objects.link(o)
pose(None); parm = next(o for o in b.objects if o.type == "ARMATURE"); parm.data.pose_position = "REST"; bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); PM = []; TX = CH+"/Stoker/G/tex_v15g/stoker_v15g_albedoB_128.png"; pmat = mat("Pack", TX); [pmat.node_tree.links.remove(l) for l in list(pmat.node_tree.links) if l.to_socket.name == "Alpha"]
def flatc(n, c): m = bpy.data.materials.new(n); m.use_nodes = True; q = m.node_tree.nodes["Principled BSDF"]; q.inputs["Base Color"].default_value = (*c, 1); q.inputs["Roughness"].default_value = .95; return m
FC = {"rope": flatc("PackRope", (.24, .21, .17)), "rag": flatc("PackRag", (.20, .185, .165)), "iron": flatc("PackIron", (.07, .066, .062)), "fire": flatc("PackFire", (.9, .30, .06))}
for o in b.objects:
    if o.type != "MESH" or min((o.matrix_world @ V(c)).y for c in o.bound_box) < .03: continue          # what was tied round the old body stays behind
    me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); me.transform(o.matrix_world); names = [m.name if m else "" for m in me.materials]; me.materials.clear()
    for n in names or [""]: me.materials.append(pmat if "atlas" in n else FC["fire"] if "embers" in n else FC["rope"] if "rope" in n else FC["rag"] if "rag" in n else FC["iron"])
    q = bpy.data.objects.new("P_"+o.name, me); sc.collection.objects.link(q); PM.append(q)
[bpy.data.objects.remove(o) for o in list(b.objects)]; bpy.ops.object.select_all(action="DESELECT"); [q.select_set(True) for q in PM]; bpy.context.view_layer.objects.active = PM[0]; bpy.ops.object.join(); PACK = bpy.context.object; PACK.name = "Pack"; print("PACK", [(round(min(v.co[i] for v in PACK.data.vertices), 3), round(max(v.co[i] for v in PACK.data.vertices), 3)) for i in range(3)], sum(len(p.vertices)-2 for p in PACK.data.polygons))
def pack(obs):
    pose(None); sh = Shell(obs); back = max(sh.r((x, .0, z), pi/2, 0, .05) for x in (-.12, -.06, .06, .12) for z in (1.14, 1.22, 1.30, 1.38)); me = PACK.data.copy(); me.transform(M.Translation((0, back+.004-.140, 0))); o = bpy.data.objects.new("Pack", me); sc.collection.objects.link(o); print("back at", round(back, 3))
    o.vertex_groups.new(name=mx+"Spine2").add(list(range(len(me.vertices))), 1, "REPLACE"); m = o.modifiers.new("Armature", "ARMATURE"); m.object = arm; q = o.matrix_world.copy(); o.parent = arm; o.matrix_world = q; bpy.context.view_layer.update(); return o
def straps(obs):
    """two pack straps laid over whatever he wears, in the standing pose"""
    pose("idle"); sh = Shell(obs); K = SK[mx+"Spine2"]; s = G("PackStraps", "Wool", "cape")
    for q in (-1, 1):
        P, Nn = [], []
        for i in range(13):
            a = radians(150-(i/12)*215); c = K @ V((q*(.112+.02*sin(pi*i/12)), .0, 1.33)); d = K.to_3x3() @ V((0, cos(a), sin(a))); h = None
            for far in (.40, .33, .27): h = h or sh.t.ray_cast(c+d*far, -d, far)[0]
            l = (h-c).length if h else .16; P.append(c+d*(l+.012)); Nn.append(d)
        s.strip(P, .046, Nn, W_STRAP, .1+.5*(q > 0))
    return build(s, TI, True)
def clothes(k):
    pose(None); parts = coat({0: .80, 1: .74, 2: .60, 3: .86}[k], 1.0)+(rope() if k != 3 else [])
    if k: parts += legs(k > 1)+(feet() if k != 2 else [])          # 2 is the approved one: his feet stay bare until he finds boots
   
    if k == 1:
        s = G("Bound", "Ochre"); s2 = G("BoundLegs", "Ochre", "legs")
        for q in (-1, 1):
            s.wind((q*.485, -.006, 1.407), (q*.715, -.040, 1.383), .092, .082, 4.2, .105, O_S1 if q > 0 else O_S2, 9, seed=3+q, u0=.3*q); s2.wind((q*.158, .046, .200), (q*.128, .008, .430), .098, .108, 4.0, .115, O_S2 if q > 0 else O_S1, 9, seed=9+q, u0=.2*q, up=(1, 0, 0))
        parts += [s, s2]
    if k == 3:
        s = G("Blanket", "Ochre", "skirt"); R = [E_(1.105, .206, .164, -.034), E_(1.075, .222, .178, -.034), E_(1.03, .220, .176, -.034), E_(.95, .236, .190, -.034), hem(E_(.84, .254, .206, -.032), .02, .0, 4), hem(E_(.73, .266, .218, -.030), .035, .0, 4), hem(E_(.62, .274, .226, -.030), .05, .0, 4), hem(E_(.54, .280, .232, -.030), .06, .015, 5)]
        s.loft(R, O_BIG, .1, vs=[24, 28, 34, 44, 60, 76, 94, 111]); P = [(-.12, -.034-.178*.96, 1.08), (-.125, -.034-.196, .95), (-.14, -.030-.216, .82), (-.15, -.030-.234, .69), (-.155, -.03-.240, .57)]; s.strip(P, .10, [(-.25, -1, 0)]*5, O_S1, .6)
        e = G("Elbows", "Ochre"); [e.wind((q*.420, -.004, 1.416), (q*.500, -.010, 1.404), .090, .090, 1.7, .15, (176, 195), 9, seed=12+q, u0=.3*q) for q in (-1, 1)]; r_ = rope(1.055, .222, .178, -.034); parts += [s, e]+r_
    O = [build(g, TT) for g in parts]; pose(None); hs = Shell([Z["Body_Head"], Z["Body_Torso"]]+[o for o in O if o.name.startswith("Collar")])
    if k == 1:
        s = G("FaceWrap", "Ochre", "head"); headwrap(hs, s, (1.500, 1.545, 1.60, 1.656, 1.700, 1.735, 1.772, 1.792), .015, seed=1, rows=O_PLAIN, top=1.815, skip=lambda i, j: i == 4 and abs((2*pi*(j+1)/12) % (2*pi)-1.5*pi) < .9); s.wind((0, -.062, 1.545), (0, -.075, 1.640), .108, .108, 2.0, .062, O_S2, 12, seed=4); s.wind((0, -.060, 1.725), (0, -.066, 1.760), .112, .104, 1.6, .055, O_S1, 12, seed=6)
        P = [(.085, .035, 1.53), (.100, .075, 1.47), (.118, .110, 1.40), (.120, .150, 1.33)]; s.strip(P, .085, [(0, 1, .3)]*4, O_S2, .2); O.append(build(s, TT))
    if k == 2:
        # the face cloth: one closed piece from the collar to under the eyes, over the nose
        s = G("FaceCloth", "Ochre", "head"); headwrap(hs, s, (1.535, 1.57, 1.605, 1.645, 1.680, 1.716), .010, n=16, rows=(174, 236), u0=.95, seed=3, smooth=0, ray=lambda q, c, a, off, lo: q.r(c, a, .007, lo) if c[2] > 1.70 else wide(q, c, a, off, lo)); O.append(build(s, TT))
        s = G("Hood", "Ochre", "head"); n = 14; op = lambda i, j: abs((2*pi*(j+1)/n) % (2*pi)-1.5*pi) < .70 and 3 <= i <= 4
        zs = (1.835, 1.815, 1.760, 1.690, 1.620, 1.560, 1.500); R = []
        for z, off in zip(zs, (0, .012, .030, .042, .044, .048, .060)):
            R.append([(lambda a, x: (x*cos(a), -.045+x*sin(a), z+(.012 if sin(a) < -.5 else 0)))(2*pi*(j+.5)/n, (hs.r((0, -.045, min(z, 1.78)), 2*pi*(j+.5)/n, off, .06) if i else .058)) for j in range(n)]) if (i := len(R)) or True else 0
        s.loft([[(0, -.04, 1.842)]*n]+R, O_PLAIN, .35, skip=op); O.append(build(s, TT))
        pose("idle"); sh = Shell([o for o in O if not o.name.startswith(("Hood", "Face", "Rope"))]+[Z["Body_Torso"]]); c = SK[mx+"Spine2"] @ V((0, -.010, 1.40)); F = SK[mx+"Spine2"].to_3x3() @ V((0, -1, 0)); f0 = math.atan2(F.y, F.x); n = 18; m = 9; Q = [[0]*n for _ in range(m)]; s = G("Mantle", "Ochre", "cape")
        for j in range(n):
            a = 2*pi*(j+.5)/n; fr = cos(a); low = 1.10+.10*max(0, fr)**2-.04*max(0, -fr); r0 = .085
            for i in range(m):
                z = 1.555+(low-1.555)*(i/(m-1)); h = wide(sh, (c.x, c.y, z), a+f0, .020, .05, .42, .17, .03); r1 = max(r0+.004, min(h, r0+(.115 if i < 4 else .040))); Q[i][j] = [r1, z]; r0 = r1
        for i in range(m):
            for _ in range(2): q = [x[0] for x in Q[i]]; [Q[i][j].__setitem__(0, max(q[j], (q[j-1]+q[(j+1) % n])/2)) for j in range(n)]
        s.loft([[(c.x+(x+(.012 if j % 2 else -.006)*i/m*1.6)*cos(2*pi*(j+.5)/n+f0), c.y+(x+(.012 if j % 2 else -.006)*i/m*1.6)*sin(2*pi*(j+.5)/n+f0), z+(.015*sin(j*2.1) if i == m-1 else 0)) for j, (x, z) in enumerate(q)] for i, q in enumerate(Q)], O_BIG, .0, vs=[4, 14, 26, 40, 54, 68, 82, 96, 111]); O.append(build(s, TI, True))
    if k == 3:
        s = G("NeckStrip", "Ochre", "head"); s.wind((0, -.055, 1.560), (0, -.075, 1.640), .104, .108, 2.4, .085, O_S1, 12, seed=14); O.append(build(s, TT)); s = G("NeckEnd", "Ochre"); P = [(-.05, -.165, 1.545), (-.06, -.172, 1.47), (-.065, -.180, 1.38), (-.055, -.194, 1.27)]; s.strip(P, .10, [(0, -1, 0)]*4, O_S2, .3); O.append(build(s, TT))
        s = G("Cap", "Wool", "head"); headwrap(hs, s, (1.700, 1.735, 1.772, 1.792), .016, rows=(16, 60), seed=5, top=1.818); headwrap(hs, s, (1.690, 1.735), .028, rows=W_FLEECE, seed=6); O.append(build(s, TT))
    p = pack([o for o in O if not o.name.startswith(("Rope", "Face", "Hood", "Neck", "Cap"))]); st_ = straps([o for o in O if not o.name.startswith(("Rope", "Face", "Hood", "Neck", "Cap"))]); O += [st_, p]; D[k] = O; [setattr(o, "name", f"W{k}_{o.name.split('.')[0]}") for o in O]
for k in range(4): clothes(k)
HIDE = {0: ("Torso", "Hips", "UpperArm", "ForeArm"), 1: ("Torso", "Hips", "UpperArm", "ForeArm", "UpperLeg", "LowerLeg", "Foot")}; HIDE[2] = HIDE[1][:-1]; HIDE[3] = HIDE[1]; hidden = lambda k, n: any(h in n for h in HIDE[k])
def show(k): [setattr(o, "hide_render", hidden(k, n)) for n, o in Z.items()]; [setattr(o, "hide_render", q != k) for q in D for o in D[q]]
PACK.hide_render = True; tris = {k: {o.name[3:]: sum(len(p.vertices)-2 for p in o.data.polygons) for o in D[k]} for k in D}; json.dump(tris, open(HM+"/stats.json", "w"), indent=1); print("TRIS", {k: sum(v for n, v in t.items() if n != "Pack") for k, t in tris.items()})
if __name__ == "__main__":
    # posed copies for the fog pictures
    keep = []; YAW = {}
    for ps in ("idle", "run"):
        pose(ps); F_ = skin()[mx+"Spine2"].to_3x3() @ V((0, -1, 0)); YAW[ps] = [math.atan2(F_.x, -F_.y)]+[round(x, 4) for x in arm.matrix_world @ arm.pose.bones[mx+"Hips"].head]; dg = bpy.context.evaluated_depsgraph_get()
        for k in D:
            parts = [(o, 0) for o in D[k]]+[(o, 1) for n, o in Z.items() if not hidden(k, n)]
            for o, b in parts: me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); me.transform(o.matrix_world); q = bpy.data.objects.new(f"POSE_{ps}_{k}_{o.name}", me); keep.append(q)
    json.dump(YAW, open(HM+"/pose.json", "w")); bpy.data.libraries.write(HM+"/Wear_posed.blend", set(keep), compress=True); [bpy.data.objects.remove(q) for q in keep]
    bpy.data.objects.remove(PACK); pose(None); bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=HM+"/MadeClothes_v01.blend", compress=True, relative_remap=True)
    if "--" in sys.argv:
        A_ = sys.argv[sys.argv.index("--")+1:]; OUT = A_[0]; os.makedirs(OUT, exist_ok=True); ps_ = A_[1].split(","); ks = [int(x) for x in A_[2]]; AZ = [int(x) for x in A_[3].split(",")]
        sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "Standard"; w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.46, .465, .48, 1); bpy.ops.mesh.primitive_plane_add(size=30); g = bpy.context.object; g.data.materials.append(flatc("floor", (.50, .505, .52)))
        l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.5; l.data.angle = .6; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l); cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 85; sc.render.resolution_x, sc.render.resolution_y = 560, 800
        for ps in ps_:
            pose(None if ps == "t" else ps); h = arm.matrix_world @ arm.pose.bones[mx+"Hips"].head; F_ = skin()[mx+"Spine2"].to_3x3() @ V((0, -1, 0)); yaw = math.atan2(F_.x, -F_.y)
            for k in ks:
                show(k)
                for az in AZ: a = radians(az)+yaw; d = V((sin(a), -cos(a), .16)).normalized(); t = V((h.x, h.y, .93)); cam.location = t+d*6.4; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); sc.render.filepath = f"{OUT}/{ps}_{k}_{az}.png"; bpy.ops.render.render(write_still=True)
