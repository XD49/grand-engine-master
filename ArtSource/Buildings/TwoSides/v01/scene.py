# blender -b --factory-startup -P scene.py -- <out dir> <shots,comma or all> [export]
import os, sys, math, json; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); sys.dont_write_bytecode = True; OUT_, WANT = sys.argv[sys.argv.index("--")+1:][:2]; R_ = H_+"/../../../Materials/MaterialMakerTrial/v4_density_trim/rig.py"
s = open(R_, encoding="utf8").read(); exec(compile(s.replace("__file__", "R_"), "rig.py", "exec")); TEX = H_+"/tex"; import kit; from mathutils import Matrix as M
P = {p.name: p for p in kit.ALL}; WM, WF, WD, WP, BW, BF, BD, BP = [p.name for p in kit.ALL]
def glow(n, c, s):
    if n in MATS: return MATS[n]
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (.02, .02, .02, 1); b.inputs["Emission Color"].default_value = (*c, 1); b.inputs["Emission Strength"].default_value = s; MATS[n] = fog(m, b); return m
def mt(n, snow): return {"Glow": lambda: glow("Glow", (1, .22, .03), 1.6), "GlowOff": lambda: flat("GlowOff", (.02, .02, .022)), "Lamp": lambda: glow("Lamp", (.80, .92, 1), 7)}.get(n, lambda: mat(n, snow=snow))()
KN = [0]
def put(n, x, y, z=0, yaw=0, lit=True, snow=1.):                         # every bolted piece in a scene slides its sheet and cloth pattern by half a metre steps, or they all look the same
    p = P[n]; T = M.Translation((x, y, z)) @ M.Rotation(math.radians(yaw), 4, "Z"); N = [("GlowOff" if q == "Glow" and not lit else q) for q in p.m]; U = sorted(set(N)); KN[0] += 1; k = (KN[0]*3) % 8 if n[0] == 'B' and EXP == 0 else 0; return mesh([tuple(T @ V(q)) for q in p.v], p.f, [[(u+k*.25, v+(k*3 % 4)*.25) if p.m[i] in ('SalvageSheet', 'Canvas') else (u, v) for u, v in kit.uvs(p, i)] for i in range(len(p.f))], [mt(u, snow) for u in U], [U.index(q) for q in N], name=n)
def drift(pts, seed=1, amp=.05):                                         # a snow bank: (x, y, half length, half width, height, turn)
    for k, (x, y, a, b, h, t) in enumerate(pts):
        n = 18; c, s_ = math.cos(math.radians(t)), math.sin(math.radians(t)); vs, F = [], []
        for i in range(n+1):
            for j in range(n+1): u, v = i/n*2-1, j/n*2-1; r = min(1, math.hypot(u, v)); q = (1-r*r)**2*(1+.25*math.sin(3*u+k+seed)*math.cos(2*v)); vs.append((x+u*a*c-v*b*s_, y+u*a*s_+v*b*c, h*q-.03))
        F = [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]; mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"]], smooth=True, name="snowbank")
LT = []
def lamp(p, c, e, r=.2, kind="POINT", aim=None, size=1): l = bpy.data.lights.new("l", kind); l.color = c; l.energy = e; o = bpy.data.objects.new("l", l); o.location = p; sc.collection.objects.link(o); OBJ.append(o); (setattr(l, "shadow_soft_size", r) if kind != "AREA" else setattr(l, "size", size)); o.rotation_euler = (V(aim)-V(p)).to_track_quat("-Z", "Y").to_euler() if aim else (0, 0, 0)
EXP = 0
WARM, COLD = (1, .36, .09), (.72, .88, 1)
def works(ox, oy, k=1., lit=True):                                       # the corner of a machine works; the corner pier stands at (ox, oy), the front runs to -x, the side to +y
    for i in range(1): put(WP, ox, oy)
    put(WM, ox-1.5, oy, lit=lit); put(WD, ox-4.5, oy); put(WM, ox-7.5, oy, lit=lit); put(WP, ox-9, oy); [put(WM, ox-10.5-2*i, oy, lit=lit) for i in range(3)]
    for i in range(3): put(WM, ox, oy+1.5+2*i, yaw=90, lit=lit and i != 1)
    put(WP, ox, oy+7); [put(WM, ox, oy+8.5+2*i, yaw=90, lit=False) for i in range(2)]
    for j in range(-2, 5): put(WF, ox-4.5, oy+2*j-1, .07, lit=lit, snow=0.)
    for j in range(1, 5): [put(WF, ox-4.5+2*i, oy+2*j-1, .07, lit=False, snow=0.) for i in (-2, -1, 1, 2)]; [put(WF, ox-4.5+2*i, oy+2*j-.5, 3.24, yaw=90, lit=False) for i in (-2, -1, 0, 1, 2)]
    [put(WM, ox-1.5-2*i, oy+8.5, yaw=180, lit=lit) for i in range(4)]; [put(WM, ox-9, oy+1.5+2*i, yaw=-90, lit=False) for i in range(4)]
    put(WP, ox-9, oy+8.5)                                                # closes the back corner, daylight came through
    if lit: [lamp((ox-4.5, oy+2.2+2.4*i, 1.6), WARM, k*(190 if i else 90), .5) for i in range(3)]; lamp((ox-4.5, oy-2.0, .35), WARM, k*20, .4)
    drift([(ox+.6, oy-.9, 2.6, 1.0, .55, 0), (ox-8.6, oy-1.0, 4.6, 1.2, .62, 3), (ox+1.0, oy+4, .8, 4.5, .4, 0), (ox-2.4, oy-1.6, 1.2, .8, .3, 20), (ox-3.35, oy-3.4, .75, 2.6, .3, 0), (ox-5.75, oy-4.2, .8, 2.4, .3, 0)])
def shelter(ox, oy, k=1., yaw=0):                                        # a rebel dugout, 4 x 3 cells, front to -y; snow thrown up against three sides
    T = M.Translation((ox, oy, 0)) @ M.Rotation(math.radians(yaw), 4, "Z"); q = lambda n, x, y, z=0, a=0, **kw: put(n, *(T @ V((x, y, z))), yaw=a+yaw, **kw); L = lambda *a: tuple(T @ V(a))
    q(BW, .5, 0); q(BD, 1.5, 0); q(BW, 2.5, 0); q(BW, 3.5, 0); [q(BW, 0, y+.5, 0, -90) for y in range(3)]; [q(BW, 4, y+.5, 0, 90) for y in range(3)]; [q(BW, x+.5, 3, 0, 180) for x in range(4)]
    [q(BP, x, y) for x, y in ((1.5, 1.5), (3, 1.5), (4.6, -1.0), (2.9, -1.0))]; [q(BF, x+.5, y+.5, 2.08) for x in range(4) for y in range(3) if (x, y) != (3, 2)]; [q(BF, x, -.5, 2.0) for x in (3.1, 4.1)]; [q(BF, x+.5, y+.5, .03, snow=0.) for x in range(4) for y in range(3)]
    lamp(L(1.5, -.55, 1.85), COLD, k*14, .1); lamp(L(1.8, 1.4, 1.7), COLD, k*46, .15); lamp(L(3.2, 1.6, 1.6), COLD, k*22, .15)
    for x, y, a, b, h, t in ((-1.5, 1.7, 1.9, 3.6, .8, 0), (2.0, 4.7, 4.2, 1.7, 1.5, 0), (5.3, 2.0, 1.3, 3.0, .9, 0), (-.3, -.9, 1.9, 1.0, .34, 0), (3.6, -.45, 1.3, .45, .18, 0)): w = L(x, y, 0); drift([(w[0], w[1], a, b, h, t+yaw)])
def far():                                                               # nothing but fog and the ground behind, a few low banks so that it does not lie flat
    drift([(-14, 16, 9, 4, 1.3, 10), (13, 18, 12, 5, 1.6, -8), (6, -4.5, 3, 1.2, .22, 14), (-3.5, -6, 3.5, 1.4, .2, -10), (1.5, 9, 4, 2.5, .8, 0)])
W = {}
def world(n): 
    if n in ("kitp", "kitb"):                                            # each side's four pieces in a row beside a man of 1.79 m
        x = 0
        for a, w in (((WM, 1.6), (WF, 1.6), (WD, 2.5), (WP, 1.3)) if n == "kitp" else ((BW, .9), (BF, .9), (BD, .9), (BP, .9))): x += w; put(a, x, 0, {WF: .32, BF: .5}.get(a, 0), yaw=18 if a in (WF, BF) else 0, snow=.3); x += w
        body(x+.5, 0); return
    if n == "works": works(4.5, 0); body(-1.6, -3.0, 2.6)
    if n == "shelter": shelter(0, 0); body(2.7, -2.0, 2.5)
    if n == "both": works(-.9, 1.5); shelter(1.7, .6, yaw=-10); body(.35, -2.7, 3.0)
    far()
NIGHT = dict(both=((.75, -7.0, 1.65), (.45, 2, 2.15), 61), works=((4.6, -6.6, 1.7), (.4, .8, 2.0), 62), shelter=((-.9, -4.7, 1.65), (2.1, .8, 1.2), 58), kitp=((7.4, -13.5, 3.2), (7.4, 0, 1.75), 38), kitb=((4.0, -7.5, 2.3), (4.0, 0, 1.05), 38))
V_ = {f"{a}_{t}": (a, *NIGHT[a], t) for a in NIGHT for t in ("day", "night")}; last = None
for n, (w, a, b, fv, t) in V_.items():
    if WANT != "all" and n not in WANT.split(","): continue
    clear(); world(w); look(a, b, fv); light(t, 0)
    if t == "day": [setattr(o.data, "energy", o.data.energy*.45) for o in OBJ if o.type == "LIGHT"]
    MATS.get("Glow") and setattr(MATS["Glow"].node_tree.nodes["Principled BSDF"].inputs["Emission Strength"], "default_value", 1.15 if t == "day" else 1.7); shoot(f"{OUT_}/{n}.png")
if "export" in sys.argv:
    EXP = 1; J = {p.name: dict(triangles=p.tris(), materials=sorted(set(p.m))) for p in kit.ALL}; json.dump(J, open(H_+"/stats.json", "w"), indent=1); clear(); [put(p.name, i*5, 0, snow=0.) for i, p in enumerate(kit.ALL)]; X = list(OBJ); [setattr(o.data.materials[0], "name", o.data.materials[0].name) for o in X]
    for i, o in enumerate(X): o.data.transform(M.Translation((-i*5, 0, 0))); o.name = kit.ALL[i].name; o.location = (i*5, 0, 0); a = o.data.uv_layers.get("macro"); a and o.data.uv_layers.remove(a)
    bpy.ops.wm.save_as_mainfile(filepath=H_+"/TwoSides_Kit_v01.blend", relative_remap=True); [setattr(o, "location", (0, 0, 0)) for o in X]; bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in X]; bpy.ops.export_scene.fbx(filepath=H_+"/TwoSides_Kit_v01.fbx", use_selection=True, bake_space_transform=True, mesh_smooth_type="FACE", add_leaf_bones=False); print("EXPORT", {k: v["triangles"] for k, v in J.items()})
