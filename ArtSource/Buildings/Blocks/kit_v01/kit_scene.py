# blender -b --factory-startup -P kit_scene.py -- <out dir> <shots,comma> [save]: everything drawn from the pieces of kit.py. holes = the ray test, no picture
import os, sys; K_ = os.path.dirname(os.path.abspath(__file__)); sys.dont_write_bytecode = True; sys.path.insert(0, K_); S2 = K_+"/../v02/scene.py"; src = open(S2, encoding="utf8").read(); cut = src.index("V_ = {")
exec(compile(src[:cut].replace("os.path.abspath(__file__)", "S2"), "scene.py", "exec")); import kit
class FromKit:
    def __init__(s, G): s.G = G
    def run(s): return kit.build(s.G, FAR[0])
FIT = cam.data.sensor_fit; FAR = [False]; OLD = bk.Mesh; bk.Mesh = FromKit
def put(name, x, y, snow=0.):                                            # one piece as its own object; the origin at the middle of the cell's floor
    F = kit.PIECES[name]; U = sorted({m for _, m, _ in F}); vs, fs, uvs = [], [], []
    for p, m, _ in F: i = len(vs); vs += p; fs.append(tuple(range(i, i+len(p)))); uvs.append(uv([add(q, (.5, .5, 0)) for q in p], m, nrm(p)))
    o = mesh(vs, fs, uvs, [mt(m, snow) for m in U], [U.index(m) for _, m, _ in F], name=name); o.location = (x, y, 0); return o
add = bk.add
SHEET = dict(mass=[["Block"], ["Cast"], ["Half"], ["Slope", "CastSlope", "Slot"], ["Pipe", "Stair"]], metal=[["Channel"], ["Grate_hot"], ["Grate_dark"], ["Basin_hot"], ["Basin_cold"]], bolted=[["Sheet", "Cloth", "Slit"], ["Post", "Panel", "Bags"], ["Rubble"], ["FAR"]])
def sheet(n):
    y = 0
    for row in SHEET[n]:
        N = [k for t in row for k in kit.PIECES if (kit.SET[k] == "far" if t == "FAR" else k.startswith(t+"_") or k == t) and (t == "FAR" or kit.SET[k] != "far")]
        for i in range(0, len(N), 12):
            for j, k in enumerate(N[i:i+12]): put(k, j*2.2, y); LAB.append((f"{k}|{sum(len(f[0])-2 for f in kit.PIECES[k])}", (j*2.2, y-.92, 0)))
            y -= 3.1
    body(-1.75, .2, .5); w = 28.5; c = V((11.2, (y+3.1)/2+.1, .3)); cam.data.type = "ORTHO"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.ortho_scale = w; e = math.radians(52); look(tuple(c+V((0, -math.cos(e), math.sin(e)))*60), tuple(c), 30)
    cam.data.type = "ORTHO"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.ortho_scale = w; sc.render.resolution_y = int(1920*(abs(y+3.1)*math.sin(e)+3.4)/w)//2*2; sc.render.resolution_percentage = 150; [setattr(q.inputs[1], "default_value", -.0008) for q, _ in FOG]
def holes():                                                             # rays from every place he can stand, at eye height, and from outside. A first hit on the back of a face = he sees through a hole
    from mathutils.bvhtree import BVHTree; R = random.Random(4)
    for nm, G, spots in [(f"{a} at {p}", (md.A if a == "A" else md.B)(12, p).G, None) for a in "AB" for p in (10, 8)]+[("machine wall", md.machine_wall().G, None), ("rebel post", md.rebel_post().G, None)]:
        for who, F in (("kit", kit.build(G)), ("drawn before", OLD(G).run())):
            vs, fs = [], []
            for f in F: i = len(vs); vs += f[0]; fs.append(tuple(range(i, i+len(f[0]))))
            t = BVHTree.FromPolygons(vs, fs); N = [V(nrm(f[0])) for f in F]; P = [V((k[0]+.5+R.uniform(-.3, .3), k[1]+.5+R.uniform(-.3, .3), k[2]+z)) for k in G for z in (1.65, 2.6) if all((k[0], k[1], k[2]+i) not in G for i in (1, 2, 3)) and k[2] < 1]
            xs, ys = [k[0] for k in G], [k[1] for k in G]; P += [V((x, y, 1.6)) for x in range(min(xs)-6, max(xs)+7, 2) for y in range(min(ys)-6, max(ys)+7, 2) if not (min(xs)-2 < x < max(xs)+3 and min(ys)-2 < y < max(ys)+3)]; bad = {}; n = 0
            for p in P:
                for _ in range(60):
                    d = V((R.gauss(0, 1), R.gauss(0, 1), R.gauss(0, .7))).normalized(); q, _n, i, _d = t.ray_cast(p, d)
                    if i is None: continue
                    n += 1
                    if N[i].dot(d) > 1e-3: bad[F[i][3]] = bad.get(F[i][3], 0)+1
            print("HOLES", nm, who, "| rays that hit", n, "| hit a back", sum(bad.values()), bad)
def names(p):
    from bpy_extras.object_utils import world_to_camera_view as wv; bpy.context.view_layer.update(); json.dump([(t, *(lambda q: (q.x, 1-q.y))(wv(sc, cam, V(q)))) for t, q in LAB], open(p, "w"))
SHOTS = {"sheet_mass": "mass", "sheet_metal": "metal", "sheet_bolted": "bolted"}
for n in WANT.split(","):
    if n == "holes": holes(); continue
    clear(); LAB.clear(); OVER.clear(); FAR[0] = "far" in n
    if n in SHOTS: ground(); sheet(SHOTS[n]); t = "day"
    else: cam.data.type = "PERSP"; cam.data.sensor_fit = FIT; sc.render.resolution_y = 1080; sc.render.resolution_percentage = 100; w_, t = n.replace("far", "").rsplit("_", 1); world(w_); ground(w_); look(*SHOT[w_])
    light(t, 0); n in SHOTS and [setattr(q.inputs[1], "default_value", -.0008) for q, _ in FOG]
    if t == "day": [setattr(o.data, "energy", o.data.energy*.45) for o in OBJ if o.type == "LIGHT"]
    if "save" in sys.argv and n in SHOTS: bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=f"{K_}/Kit_{dict(mass='Poured_Mass', metal='Poured_Metal', bolted='Bolted')[SHOTS[n]]}_v01.blend", relative_remap=True, copy=True)
    if n in SHOTS: [setattr(o, "rotation_euler", (0, 0, math.radians(-28))) for o in OBJ if o.name.split(".")[0] in kit.PIECES]   # turned for the picture only, after the save
    MATS.get("Glow") and setattr(MATS["Glow"].node_tree.nodes["Principled BSDF"].inputs["Emission Strength"], "default_value", 1.15 if t == "day" else 1.7); shoot(f"{OUT_}/k_{n}.png"); LAB and names(f"{OUT_}/k_{n}.json")
