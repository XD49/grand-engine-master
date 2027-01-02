# FINGERS65-1: how five fingers lie on a held thing. Reads the test body, where the game puts the wrists on the thing, and the rows of hand_grips.csv;
# measures how deep the skin is in the thing, draws it, and (fit) closes each finger until its skin touches. The angles are HandGrips.cs's own.
#   blender -b --factory-startup -P grip_fit.py -- <body65.fbx> <items.json> <hand_grips.csv> <out folder> [fit=item_hand_finger,...] [only=item+item] [roll=item+item] [asis=1]
# items.json: {item: {"boxes": [[name, centre, size, tilt about x deg, or a turn xyzw]...], "left"/"right": {"p": wrist in the thing, "q": xyzw}}} in Unity's axes, m
import bpy, sys, json, csv, math, random, os
from mathutils import Vector, Matrix, Quaternion
BODY, ITEMS, TABLE, OUT, *opt = sys.argv[sys.argv.index("--") + 1:]; opt = dict(o.split("=", 1) for o in opt)
F = ("thumb", "index", "middle", "ring", "little"); MIX = dict(zip(F, ("Thumb", "Index", "Middle", "Ring", "Pinky"))); COL = ("bend_1", "bend_2", "bend_3", "side", "over", "twist"); PLACE = ("x_mm", "y_mm", "z_mm", "turn_x", "turn_y", "turn_z")
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=BODY)
arm = next(o for o in bpy.data.objects if o.type == "ARMATURE"); skin = next(o for o in bpy.data.objects if o.name.startswith("PL_BareHands")); W = arm.matrix_world
U = lambda v: Vector((-v.x, v.z, -v.y))                            # Blender's world to Unity's
FL = Matrix.Diagonal((-1, 1, 1))
def rot(ax, deg): return Quaternion(ax, math.radians(deg))         # as Quaternion.AngleAxis, all in Unity's numbers
def eul(x, y, z): return rot((0, 1, 0), y) @ rot((1, 0, 0), x) @ rot((0, 0, 1), z)
class Hand: pass
H = {}
for hn, side in (("left", "Left"), ("right", "Right")):
    h = H[hn] = Hand(); b = lambda n: arm.data.bones["mixamorig:" + side + "Hand" + n]; P = lambda n: U((W @ b(n).matrix_local).to_translation()); w = P("")
    M = (W @ b("").matrix_local).to_3x3().normalized(); C = Matrix(((-1, 0, 0), (0, 0, 1), (0, -1, 0))); h.R = C @ M @ FL; RI = h.R.transposed()
    loc = lambda v: RI @ (v - w)                                    # into the wrist's own axes in Unity
    ix, lt = P("Index1"), P("Pinky1"); mid = (ix + lt) / 2 - w; th = (ix - lt); th = (th - th.project(mid)).normalized(); palm = mid.normalized().cross(th)
    if hn == "left": palm = -palm
    h.j = {}; h.ax = {}; h.palm = RI @ palm; h.th = RI @ th; h.mid = RI @ mid.normalized()
    for f in F:
        pts = [P(MIX[f] + str(i)) for i in (1, 2, 3, 4)]; close = (-th + palm * .5).normalized() if f == "thumb" else palm; h.j[f] = [loc(p) for p in pts]; ax = []
        for i in range(3):
            d = (pts[i + 1] - pts[i]).normalized(); ax.append(RI @ d.cross(close).normalized())
            if i == 0: more = (RI @ d.cross(th).normalized(), RI @ d.cross(palm).normalized(), RI @ d)
        h.ax[f] = (ax, more)
    gn = {g.index: g.name for g in skin.vertex_groups}; h.v = []; ids = {}
    for v in skin.data.vertices:
        c = U(skin.matrix_world @ v.co)
        if (c.x < 0) != (hn == "left"): continue
        ids[v.index] = len(h.v); h.v.append((loc(c), [(gn[g.group].split("Hand")[-1] if "Hand" in gn[g.group] else "", g.weight) for g in v.groups]))
    h.f = [[ids[i] for i in p.vertices] for p in skin.data.polygons if p.vertices[0] in ids]
    h.of = {f: [i for i, (c, g) in enumerate(h.v) if sum(w for n, w in g if n.startswith(MIX[f])) > .6] for f in F}
print("GRIP left index root in the wrist, mm (Unity said -8.0 89.6 5.0):", [round(x * 1000, 1) for x in H["left"].j["index"][0]], "right (27.9 74.3 7.0 is the knuckles' mean)", [round(x * 1000, 1) for x in H["right"].j["index"][0]])

def chain(h, f, a):                                                # a finger's three joints: turn and place in the wrist
    ax, (sd, ov, lg) = h.ax[f]; q = Quaternion(); p = h.j[f][0].copy(); r = []
    for i in range(3):
        if i == 0: q = q @ rot(sd, a[3]) @ rot(ov, a[4])
        q = q @ rot(ax[i], a[i])
        if i == 0: q = q @ rot(lg, a[5])
        r.append((q.copy(), p.copy(), h.j[f][i])); 
        if i < 2: p = p + q @ (h.j[f][i + 1] - h.j[f][i])
    return r
def skinpts(h, pose, only=None):
    ch = {f: chain(h, f, a) for f, a in pose.items()}; out = []
    for i, (c, g) in enumerate(h.v) if only is None else ((i, h.v[i]) for i in only):
        s = Vector(); t = 0
        for n, w in g:
            f = next((f for f in F if n.startswith(MIX[f])), None); q = c
            if f in ch: r = ch[f][min(int(n[-1]), 3) - 1]; q = r[1] + r[0] @ (c - r[2])
            s += q * w; t += w
        out.append(s / t)
    return out
def sd(p, boxes):                                                   # how far a point is outside the thing, m (below 0: inside)
    best = 9
    for c, s, q in boxes:
        l = q.inverted() @ (p - c); d = Vector((abs(l.x) - s.x / 2, abs(l.y) - s.y / 2, abs(l.z) - s.z / 2)); o = Vector((max(d.x, 0), max(d.y, 0), max(d.z, 0))).length; best = min(best, o + min(max(d), 0))
    return best
items = json.load(open(ITEMS)); rows = {r["id"]: r for r in csv.DictReader(open(TABLE, encoding="utf8"))} if os.path.exists(TABLE) else {}
num = lambda r, k: float(r[k]) if r and r.get(k) not in (None, "") else 0.0
LIM = {f: ((-5, 90), (0, 105), (0, 70), (-12, 12), (0, 0), (0, 0)) for f in F}; LIM["thumb"] = ((-25, 45), (-5, 60), (-10, 70), (-25, 45), (-20, 60), (-40, 40))
def score(h, f, a, put, boxes, groups):
    c = 0; pts = skinpts(h, {f: a}, sum(groups, [])); k = 0
    for g in groups:
        ds = [sd(put(p), boxes) for p in pts[k:k + len(g)]]; k += len(g); m = min(ds); c += (max(m, 0) * 1000) ** 2 * .25 + sum((max(-d - .0005, 0) * 1000) ** 2 for d in ds) * 3
    if f != "thumb": c += .02 * (a[1] - a[0] * 1.15) ** 2 + .03 * (a[2] - a[1] * .6) ** 2 + .15 * a[3] ** 2
    else: c += .01 * sum(x * x for x in a) 
    return c
os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sc.display.shading.show_cavity = True; sc.display.shading.color_type = "OBJECT"; sc.render.resolution_x = 640; sc.render.resolution_y = 480
for o in list(bpy.data.objects): o.hide_render = True
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"; cam.data.ortho_scale = .3; cam.data.clip_start = .01
B = lambda v: Vector((-v.x, -v.z, v.y))                             # Unity's to Blender's
def mesh(n, vs, fs, col):
    m = bpy.data.meshes.new(n); m.from_pydata([B(v) for v in vs], [], fs); o = bpy.data.objects.new(n, m); o.color = col; sc.collection.objects.link(o); return o
fit = [x for x in opt.get("fit", "").split(",") if x]
for it, d in items.items():
    if opt.get("only") and it not in opt["only"].split("+"): continue
    boxes = [(Vector(c), Vector(s), Quaternion((t[3], *t[:3])) if isinstance(t, list) else rot((1, 0, 0), t)) for _, c, s, t in d["boxes"]]; drawn = []
    for (c, s, q) in boxes: drawn.append(mesh("box", [c + q @ Vector((x * s.x / 2, y * s.y / 2, z * s.z / 2)) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], (.25, .28, .32, 1)))
    at = {}
    roll = [(c, s, q @ rot((0, 0, 1), 45)) for c, s, q in boxes if max(abs(s.x), abs(s.y)) < .06] if opt.get("roll") and it in opt["roll"].split("+") else []      # a shaft that lies in the hand at any roll
    for hn in ("left", "right"):
        if hn not in d: continue
        h = H[hn]; pr = None if "asis" in opt else rows.get(f"{it}_{hn}_place"); pl = [num(pr, k) for k in PLACE]; x, y, z, w = d[hn]["q"]; q = eul(*pl[3:]) @ Quaternion((w, x, y, z)); p = Vector(d[hn]["p"]) + Vector(pl[:3]) / 1000
        fi = None if "asis" in opt else rows.get(f"{it}_{hn}_fist")     # asis=1: the wrists are already where the rows put them (a dump of the game with rows)
        if fi:                                                      # HandGrips.Fist: the thing's long way (z) lies across the hand, through this point of it
            fv = [num(fi, k) for k in PLACE]; ax = eul(*fv[3:]) @ Vector((1, 0, 0)); t = (q @ ax).rotation_difference(Vector((0, 0, 1))); q = t @ q; p = Vector((0, 0, p.z)) - q @ Vector(fv[:3]) / 1000; p.z = Vector(d[hn]["p"]).z + pl[2] / 1000 - (q @ Vector(fv[:3])).z / 1000
            print(f"GRIP {it} {hn}: the hand is turned {math.degrees(t.angle):.0f} deg")
        put = lambda v, q=q, p=p: p + q @ v; pose = {f: [num(rows.get(f"{it}_{hn}_{f}"), k) for k in COL] for f in F}
        for f in F:
            nm = f"{it}_{hn}_{f}"
            if nm not in fit and f"{it}_{hn}" not in fit: continue
            random.seed(1); gr = [[i for i in h.of[f] if max(h.v[i][1], key=lambda g: g[1])[0] == MIX[f] + str(k)] for k in (1, 2, 3)]; gr = [g for g in gr if g]; best = None
            for start in range(6 if f != "thumb" else 14):
                a = [random.uniform(l + (u - l) * .15, l + (u - l) * .75) for l, u in LIM[f]] if start else list(pose[f]); s = score(h, f, a, put, boxes + roll, gr); st = 18
                while st > .7:
                    got = False
                    for k in range(6):
                        if LIM[f][k][0] == LIM[f][k][1]: continue
                        for sg in (1, -1):
                            b = list(a); b[k] = max(LIM[f][k][0], min(LIM[f][k][1], b[k] + sg * st)); t = score(h, f, b, put, boxes + roll, gr)
                            if t < s - 1e-6: a, s, got = b, t, True
                    if not got: st /= 2
                if best is None or s < best[0]: best = (s, a)
            pose[f] = [round(x) for x in best[1]]; r = rows.setdefault(nm, {"id": nm}); r.update({k: str(v) for k, v in zip(COL, pose[f]) if v or k in COL[:3]}); print(f"GRIP fit {nm}: {pose[f]} (score {best[0]:.1f})")
        vs = [put(v) for v in skinpts(h, pose)]; dd = [sd(v, boxes + roll) for v in vs]; rep = []
        for f in F: e = [dd[i] for i in h.of[f]]; tip = [dd[i] for i in h.of[f] if max(h.v[i][1], key=lambda g: g[1])[0] == MIX[f] + "3"]; rep.append(f"{f} {min(e) * 1000:.1f} (end {min(tip) * 1000:.1f})")
        rest = [i for i in range(len(vs)) if not any(i in h.of[f] for f in F)]; print(f"GRIP {it} {hn}: nearest skin to the thing, mm, below 0 = sunk in: " + "; ".join(rep) + f"; palm {min(dd[i] for i in rest) * 1000:.1f}")
        drawn.append(mesh(hn, vs, h.f, (.8, .55, .42, 1))); at[hn] = sum((vs[i] for i in h.of["index"] + h.of["middle"]), Vector()) / len(h.of["index"] + h.of["middle"])
    for hn, c in at.items():
        for k, v in (("out", (-1, .1, .2)), ("in", (1, .1, .2)), ("front", (.25, .1, 1)), ("under", (.15, -1, .15)), ("top", (.1, 1, -.1))):
            dr = B(Vector(v)).normalized(); cam.location = B(c) + dr * 2; cam.rotation_euler = dr.to_track_quat("Z", "Y").to_euler(); sc.render.filepath = f"{OUT}/{it}_{hn}_{k}.png"; bpy.ops.render.render(write_still=True)
    for o in drawn: bpy.data.objects.remove(o)
if fit:
    heads = ("id",) + COL + PLACE[:3] + ("roll",) + PLACE[3:] + ("note",)
    with open(TABLE, "w", encoding="utf8", newline="") as fo: w = csv.DictWriter(fo, heads, restval="", lineterminator="\n"); w.writeheader(); [w.writerow({k: r.get(k, "") or "" for k in heads}) for r in rows.values()]
