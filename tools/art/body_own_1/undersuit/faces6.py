# UNDER-6 face shapes: six male faces from MakeHuman's own CC0 targets (makehumancommunity/makehuman 3c701a8e5, data/targets/:
# macrodetails ethnic + age, head, chin, cheek, nose, eyebrows, eyes, forehead, mouth), put on OUR reduced head as shape keys.
# One topology, one UV set, one skinning: every skin fits every face and the head is reduced once (make_undersuit6.py).
# How: the fitted hm08 head is rebuilt exactly as make_undersuit6.head() does (same transform for every face, taken from the
# default face); per face the hm08 vertices move by the target mix; each of our vertices takes the move of its nearest point on
# the default hm08 surface (barycentric); eyeballs and the lid margin move with MakeHuman's eye helper. Below the collar top the
# move fades out, so the neck and collar are the same for all six.
#   blender -b <work>/UnderSuit_v06.blend -P faces6.py -- <work> <out folder>
import bpy, sys, os, json, math
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
from mathutils.geometry import barycentric_transform
W, OUT = sys.argv[sys.argv.index("--") + 1:][:2]; os.makedirs(OUT, exist_ok=True)
ROOT = "D:/Game Dev/Dopamine Factory"; sys.path[:0] = [ROOT + "/tools/art/body_2k_1", ROOT + "/tools/art/body_own_1"]
import mh_base, head_2k_c
TD = "D:/Game Dev/art-out/body-2k-1/src/makehuman_t/"                  # CC0 targets, fetched at 3c701a8e5 (every file carries the CC0 line)
ST = json.load(open(ROOT + "/tools/art/body_own_1/v03_numbers.json"))["st"]
BASE = [("macrodetails/universal-male-young-maxmuscle-averageweight", .5)]
LR = lambda n, w: [("cheek/l-" + n, w), ("cheek/r-" + n, w)] if n.startswith("cheek") else [("eyes/l-" + n, w), ("eyes/r-" + n, w)]
FACES = [   # name, label, skin texture folder, targets (detail sliders mostly at MakeHuman's full 1.0: the first try at ~.5 read as one face)
 ("broad", "Broad, heavy jaw", "tex", [("macrodetails/caucasian-male-young", 1)] + BASE + [("chin/chin-width-incr", 1), ("chin/chin-jaw-drop-incr", 1), ("chin/chin-prominent-incr", .8), ("chin/chin-height-incr", .3),
    ("head/head-square", 1), ("head/head-scale-horiz-incr", .7), ("head/head-fat-incr", .3), ("nose/nose-scale-horiz-incr", .6), ("eyebrows/eyebrows-trans-forward", .8), ("mouth/mouth-scale-horiz-incr", .3)] + LR("cheek-bones-incr", .5)),
 ("long", "Long, narrow", "tex_young_light", [("macrodetails/caucasian-male-young", 1)] + BASE + [("head/head-oval", .6), ("head/head-scale-horiz-decr", .5), ("head/head-scale-vert-incr", .3), ("chin/chin-height-incr", 1),
    ("chin/chin-width-decr", .8), ("nose/nose-scale-vert-incr", 1), ("nose/nose-hump-incr", .7), ("mouth/mouth-scale-horiz-decr", .3)] + LR("cheek-volume-decr", .6)),
 ("round", "Round, soft", "tex_young_dark", [("macrodetails/african-male-young", .8), ("macrodetails/caucasian-male-young", .2), ("macrodetails/universal-male-young-averagemuscle-maxweight", .8),
    ("head/head-round", 1), ("head/head-fat-incr", .6), ("chin/chin-prominent-decr", .7), ("chin/chin-bones-decr", .6), ("nose/nose-volume-incr", .6), ("nose/nose-point-width-incr", .8)] + LR("cheek-volume-incr", 1)),
 ("lean", "Sharp, lean", "tex_mid_dark", [("macrodetails/caucasian-male-young", 1), ("macrodetails/universal-male-young-maxmuscle-minweight", .8), ("head/head-invertedtriangular", 1), ("head/head-fat-decr", 1),
    ("chin/chin-prominent-incr", .7), ("chin/chin-width-decr", .6), ("nose/nose-scale-depth-incr", .6), ("nose/nose-point-width-decr", .5), ("eyebrows/eyebrows-trans-forward", .8), ("forehead/forehead-trans-backward", .5)]
    + LR("cheek-bones-incr", 1) + LR("cheek-volume-decr", 1)),
 ("old", "Older, gaunt", "tex_old_light", [("macrodetails/caucasian-male-old", 1), ("macrodetails/universal-male-old-averagemuscle-minweight", 1), ("head/head-age-incr", 1), ("head/head-fat-decr", 1),
    ("nose/nose-scale-vert-incr", .5)] + LR("cheek-volume-decr", 1) + LR("cheek-bones-incr", .6) + LR("eye-bag-incr", 1)),
 ("asian", "South-East Asian", "tex_young_asian", [("macrodetails/asian-male-young", 1)] + BASE + [("head/head-round", .3), ("head/head-scale-vert-decr", .2), ("nose/nose-scale-horiz-incr", .5), ("nose/nose-flaring-incr", .5),
    ("chin/chin-prominent-decr", .3)] + LR("cheek-bones-incr", .6)),
]
FACES = [f for f in FACES if not os.environ.get("ONLY") or f[0] in os.environ["ONLY"].split(",")]
sc = bpy.context.scene; col = sc.collection
# ---- the default face, fitted exactly as make_undersuit6.head()
RAW = [V((float(a), -float(c), float(b))) for a, b, c in (ln.split()[1:4] for ln in open(mh_base.SRC + "base.obj", encoding="utf8") if ln.startswith("v "))]
mh = mh_base.load(col, "MHdef"); rm = mh_base.load.remap; used = sorted(rm, key=rm.get); MV = mh.data.vertices; H = mh_base.load.helpers
def mixed(targets, flat=False):
    P = [c.copy() for c in RAW]
    for fn, w in targets:
        for ln in open((mh_base.SRC + fn) if flat else (TD + fn + ".target"), encoding="utf8"):
            if ln.startswith("#") or not ln.strip(): continue
            i, dx, dy, dz = ln.split(); i = int(i); P[i] += w * V((float(dx), -float(dz), float(dy)))
    return P
def helpers(P):
    out = {}
    for ln_g in ("joint-l-eye", "joint-r-eye"): out[ln_g] = sum((P[i] for i in HIX[ln_g]), V()) / len(HIX[ln_g])
    return out
HIX, grp = {}, None
for ln in open(mh_base.SRC + "base.obj", encoding="utf8"):
    if ln.startswith("g "): grp = ln.split()[1]
    elif ln.startswith("f ") and grp in ("joint-l-eye", "joint-r-eye"): HIX.setdefault(grp, set()).update(int(p.split("/")[0]) - 1 for p in ln.split()[1:])
D0 = mixed(mh_base.TARGETS, flat=True); R0 = [D0[i] for i in used]
mh_base.fit(mh, 1.811, 1.578); R1 = [v.co.copy() for v in MV]
ia, ib = max(range(len(R0)), key=lambda i: R0[i].z), min(range(len(R0)), key=lambda i: R0[i].z)
S = (R1[ia].z - R1[ib].z) / (R0[ia].z - R0[ib].z); DZ = R1[ia].z - R0[ia].z * S
print("FIT S", S, "DZ", DZ, "check", max((R0[i] * S + V((0, 0, DZ)) - R1[i]).length for i in range(0, len(R0), 97)))
ears = {sd: {rm[i] for i in head_2k_c.ear_idx(sd) if i in rm} for sd in (1, -1)}; xm = max(abs(MV[i].co.x) for i in ears[1]); ears[1] = {i for i in ears[1] if abs(MV[i].co.x) > xm - .013}
L = head_2k_c.landmarks(mh.data, ears[1]); k = (1.811 - 1.578) / (1.811 - L["chinb"].z)
f1 = lambda c: (c - V((0, 0, 1.811))) * k + V((0, 0, 1.811))
F1 = [f1(c) for c in R1]
neck = [c for c in F1 if 1.55 < c.z < 1.565 and abs(c.x) < .06]; dy0 = -.0243 - sum(c.y for c in neck) / len(neck)
def f15(c): return V((c.x * 1.08, c.y + dy0, c.z))
F2 = [f15(c) for c in F1]
E = ST["head_eye"]; top = ST["head"]["top"]
ez = [c for c in F2 if abs(c.z - E["zmin"]) < .008 and c.z > 1.5]; dy = E["ymin"] - min(c.y for c in ez); zt = max(c.z for c in F2); kz = (top - 1.55) / (zt - 1.55)
def f2(c): return V((c.x, c.y + dy, 1.55 + (c.z - 1.55) * kz if c.z > 1.55 else c.z))
T = lambda c: f2(f15(f1(c * S + V((0, 0, DZ)))))
FD = [T(c) for c in R0]; HD = {g: T(c) for g, c in helpers(D0).items()}
tris = []
for p in mh.data.polygons:
    vs = list(p.vertices)
    for j in range(1, len(vs) - 1): tris.append((vs[0], vs[j], vs[j + 1]))
bvh = BVHTree.FromPolygons(FD, tris)
ZT6 = ((-.090, 1.564), (-.079, 1.575), (-.057, 1.598), (-.035, 1.620), (.070, 1.625))
def ZT(y):
    y = min(max(y, ZT6[0][0]), ZT6[-1][0])
    for (y0, z0), (y1, z1) in zip(ZT6, ZT6[1:]):
        if y <= y1: return z0 + (z1 - z0) * (y - y0) / (y1 - y0)
# ---- our head: nearest hm08 triangle per vertex, once
ho = bpy.data.objects["PL_UnderHead"]; mw = ho.matrix_world; mi = mw.inverted().to_3x3(); hv = ho.data.vertices
PW = [mw @ v.co for v in hv]
EYE = {}; BAR = []
for i, c in enumerate(PW):
    g = min(HD, key=lambda g_: (c - HD[g_]).length)
    if (c - HD[g]).length < .0126: EYE[i] = g; BAR.append(None); continue
    loc, nr, ti, dist = bvh.find_nearest(c); BAR.append((ti, loc))
print("EYE verts", len(EYE), "of", len(PW))
NB = [[] for _ in hv]
for e in ho.data.edges: a_, b_ = e.vertices; NB[a_].append(b_); NB[b_].append(a_)
NB = [n or [i] for i, n in enumerate(NB)]
if not ho.data.shape_keys: ho.shape_key_add(name="Basis", from_mix=False)
for name, label, tex, tg in FACES:
    P = mixed(tg); FV = [T(P[i]) for i in used]; HV = {g: T(c) for g, c in helpers(P).items()}
    dl = [FV[i] - FD[i] for i in range(len(FD))]
    nk = [dl[i] for i, c in enumerate(FD) if 1.53 < c.z < 1.57 and abs(c.x) < .06]; d0 = sum(nk, V()) / len(nk)   # the neck stays where it is
    kb = ho.shape_key_add(name="face_" + name, from_mix=False); mx = 0.; DL = [V()] * len(PW)
    for i, c in enumerate(PW):
        if i in EYE: d = HV[EYE[i]] - HD[EYE[i]] - d0
        else:
            ti, loc = BAR[i]; a, b, cc = tris[ti]
            ww = barycentric_transform(loc, FD[a], FD[b], FD[cc], V((1, 0, 0)), V((0, 1, 0)), V((0, 0, 1)))
            d = dl[a] * ww.x + dl[b] * ww.y + dl[cc] * ww.z - d0
        f = min(1., max(0., (c.z - ZT(c.y) + .004) / .026))
        cr = min(1., max(0., (c.z - 1.705) / .04)) * min(1., max(0., (c.y + .02) / .05) + max(0., (c.z - 1.745) / .02))   # cranium (above the brow, back of the head): 40%, so hair fits every face
        DL[i] = d * f * (1 - .6 * min(1., cr))
    for _ in range(3):                                                   # smooth the move (the sealed lips took the inner lip's move: white specks at the corners)
        DL = [DL[i] if i in EYE else DL[i] * .5 + sum((DL[j] for j in NB[i]), V()) / len(NB[i]) * .5 for i in range(len(DL))]
    for i in range(len(DL)): mx = max(mx, DL[i].length); kb.data[i].co = hv[i].co + mi @ DL[i]
    print("FACE", name, "max move mm", round(mx * 1000, 1))
bpy.data.objects.remove(mh)
bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=W + "/UnderSuit_v06_faces.blend", compress=True)
# ---- renders (fit_undersuit6's setup): skinned with the paired CC0 skin, then grey
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"; w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.36, .365, .38, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); col.objects.link(l); cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); col.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"
def shot(name, t, az, osz, rx, ry, el=.18):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
IMG = [(im, im.filepath.replace("\\", "/")) for im in bpy.data.images if "/tex/PL_UnderHead_" in im.filepath.replace("\\", "/")]
grey = bpy.data.materials.new("grey"); grey.use_nodes = True; grey.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.55, .55, .55, 1); grey.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .6
for name, label, tex, tg in FACES:
    for kb in ho.data.shape_keys.key_blocks[1:]: kb.value = 1. if kb.name == "face_" + name else 0.
    for im, f in IMG: im.filepath = f.replace("/tex/", f"/{tex}/"); im.reload()
    sc.view_layers[0].material_override = None
    shot(name + "_f", (0, -.07, 1.655), 0, .32, 640, 640, .02); shot(name + "_q", (0, -.07, 1.655), 35, .32, 640, 640, .05)
    sc.view_layers[0].material_override = grey
    shot(name + "_fg", (0, -.07, 1.655), 0, .32, 640, 640, .02); shot(name + "_qg", (0, -.07, 1.655), 35, .32, 640, 640, .05)
print("FACES DONE")
