# MOB-LOOK-8 v11b step 2: grade the tex11b.py data maps into game maps (numpy only, no Blender).
# Base = photo steel (ambientCG Metal063, CC0) box-mapped in the bake, desaturated, value set by step V; the v10b shader's dents/scratches ride on it as a luminance detail.
# Story wear (stand pose world space, front = -Y): soot + heat tint round the core rim and up the flue/vent, pale ash streaks under the core door and the back ash hatch,
# worn bright edges on fingers/thumbs/hands/knees/feet, dull rust in seams and under rivet rows, oil dark at the joints.
# Dead set: cold blue-grey shift, no warm tint (heat tint off), soot kept; frost on up faces is added at render time (the dead pose decides what is up).
# usage: python -I grade11b.py <datadir> <texdir>
import sys, os, json
import numpy as np
from PIL import Image
D, T = sys.argv[1], sys.argv[2]; os.makedirs(T, exist_ok=True)
L = lambda k: np.load(f"{D}/{k}.npy").astype(np.float32)
proc, rough0, metal0, nrm, ao = L("proc"), L("rough")[..., 0], L("metal")[..., 0], L("normal"), L("ao")[..., 0]
pos = L("pos") * 2 - 1; nw = L("nrmw") * 2 - 1; edge = L("edge")[..., 0]; hgt = L("height")[..., 0]; phc = L("phc"); phr = L("phr")[..., 0]
part = np.rint(L("part")[..., 0] * 64).astype(int); INFO = json.load(open(f"{D}/bake_info.json")); PI = INFO["part_index"]
N = proc.shape[0]; cover = part > 0
ao = np.clip(ao / np.percentile(ao[cover], 90), 0, 1)                 # the AO bake runs dark overall: normalise so open faces are 1
def lum(c): return (c * np.array([0.2126, 0.7152, 0.0722], np.float32)).sum(-1)
def sstep(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def pm(*names): return np.isin(part, [PI[n] for n in names if n in PI])
def noise(p, f, seed=0):                                                  # 3D value noise in world space
    q = p * f; i = np.floor(q).astype(np.int64); u = q - i; u = u * u * (3 - 2 * u)
    def h(a, b, c):
        x = (i[..., 0] + a) * 73856093 ^ (i[..., 1] + b) * 19349663 ^ (i[..., 2] + c) * 83492791 ^ seed * 2654435761
        return ((x * 1103515245 + 12345) & 0xFFFF) / 65535.0
    r = 0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1):
                w = (u[..., 0] if a else 1 - u[..., 0]) * (u[..., 1] if b else 1 - u[..., 1]) * (u[..., 2] if c else 1 - u[..., 2]); r = r + w * h(a, b, c)
    return r.astype(np.float32)
def fbm(p, f, seed): return (noise(p, f, seed) * 0.55 + noise(p, f * 2.3, seed + 1) * 0.3 + noise(p, f * 5.1, seed + 2) * 0.15)
def centre(name): m = pm(name) & cover; return pos[m].mean(0) if m.any() else None
x, y, z = pos[..., 0], pos[..., 1], pos[..., 2]
# ---- anchors from the baked positions (stand pose)
CC = centre("core_drum"); CC[0] = 0.0 if abs(CC[0]) < 0.03 else CC[0]
VENT = centre("vent"); HATCH = centre("hatch_ash")
torso = pm("torso"); vent = pm("vent"); hatch = pm("hatch_ash")
print("anchors core", CC.round(3), "vent", VENT.round(3), "hatch", HATCH.round(3))
# ---- base steel: photo, desaturated, normalised; shader detail as luminance ratio
pl = lum(phc); pl_m = pl[cover].mean(); pdet = pl / pl_m                  # photo grain around 1.0
prl = lum(proc); proc_ref = np.median(prl[cover]); sdet = np.clip(prl / max(proc_ref, 1e-4), 0.35, 1.8)   # dents, scratches, paint panels
hue = proc / np.maximum(prl[..., None], 1e-4); hue = 1 + (hue - 1) * 0.12    # keep a faint trace of the panel colours (paint vs iron)
pc = phc / np.maximum(pl[..., None], 1e-4); pc = 1 + (pc - 1) * 0.25         # photo tint, washed
nz = fbm(pos, 9.0, 3); nzf = fbm(pos, 40.0, 7)
# soot round the core rim (front) rising upward, and up the flue/vent
dxz = np.sqrt((x - CC[0]) ** 2 + (z - CC[2]) ** 2); front = sstep(-0.05, -0.35, nw[..., 1])
rim = (1 - sstep(0.125, 0.19, dxz)) ** 1.5 * front * torso
rise = np.clip((z - CC[2]) / 0.2, -1, 1)
soot = np.clip(rim * (0.75 + 0.6 * rise) * (0.7 + 0.8 * nz), 0, 1)
plume = torso * front * sstep(CC[2] + 0.05, CC[2] + 0.12, z) * (1 - sstep(0.04, 0.10, np.abs(x - CC[0]) - (z - CC[2]) * 0.25))   # smoke from the door rises and fans
soot = np.clip(np.maximum(soot, plume * (0.6 + 0.6 * nz)), 0, 1)
up = np.clip((z - (VENT[2] - 0.15)) / 0.3, 0, 1)
soot = np.maximum(soot, vent * np.clip(0.35 + 0.65 * up, 0, 1) * (0.7 + 0.6 * nz))
vb = torso * (1 - sstep(0.04, 0.12, np.sqrt((x - VENT[0]) ** 2 + (y - VENT[1]) ** 2))) * sstep(VENT[2] - 0.25, VENT[2] - 0.05, z)
soot = np.clip(np.maximum(soot, vb * 0.8 * (0.6 + 0.8 * nz)), 0, 1)
heat = (1 - sstep(0.13, 0.18, dxz)) * sstep(0.10, 0.13, dxz) * front * torso   # thin temper band just outside the door
# pale ash streaks below the core door (front) and below the ash hatch (back)
def streaks(src, facing, width, drop, seed):
    xs = np.abs(x - src[0]); dz = src[2] - z
    band = (1 - sstep(width * 0.6, width, xs)) * sstep(0.0, 0.03, dz) * (1 - sstep(drop * 0.4, drop, dz)) * facing
    s = noise(np.stack([x * 1.0, np.zeros_like(x), np.zeros_like(x)], -1), 70.0, seed)  # vertical runs: noise in x only
    s = sstep(0.42, 0.68, s) * (0.6 + 0.4 * noise(pos, 25.0, seed + 5))
    return band * s
ash = np.clip(streaks(CC - np.array([0, 0, 0.10]), front, 0.12, 0.30, 11) * torso + streaks(HATCH - np.array([0, 0, 0.03]), sstep(0.05, 0.35, nw[..., 1]), 0.07, 0.25, 21) * torso, 0, 1)
# worn bright edges
EW = {"finger_a1_L": 1, "finger_a2_L": 1, "finger_b1_L": 1, "finger_b2_L": 1, "thumb1_L": 1, "thumb2_L": 1, "hand_L": 0.8, "foot_L": 1, "shin_L": 0.6, "thigh_L": 0.5}
ew = np.full(part.shape, 0.3, np.float32)
for n, w in list(EW.items()) + [(k[:-2] + "_R", v) for k, v in EW.items()]:
    if n in PI: ew[part == PI[n]] = w
knee = np.zeros_like(x)
for sx in (0.116, -0.116): knee = np.maximum(knee, 1 - sstep(0.04, 0.08, np.sqrt((x - sx) ** 2 + (z - 0.28) ** 2 + (y + 0.02) ** 2)))
ew = np.maximum(ew, knee)
wear = np.clip(sstep(0.12, 0.5, edge) * ew * (0.5 + 0.9 * nzf), 0, 1)
# rust: seam grooves + cavities + a short skirt under rivets (rivet = height bump; spread down by blurring in world z proxy)
groove = sstep(0.485, 0.45, hgt) * cover; bump = sstep(0.52, 0.58, hgt) * cover
from PIL import ImageFilter
def blur(a, r): return np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(r))).astype(np.float32) / 255
under = blur(bump, 3) * (1 - bump) * sstep(0.2, -0.3, nw[..., 2])        # side/down-facing skin round rivets
rust = sstep(0.45, 0.9, (groove * 0.8 + under * 1.0 + sstep(0.45, 0.2, ao) * 0.35) * (0.3 + 1.0 * fbm(pos, 30.0, 31))) * (1 - wear)
# oil at the joints
JOINTS = [(s * 0.116, 0.003, 0.383) for s in (1, -1)] + [(s * 0.116, 0.0, 0.28) for s in (1, -1)] + [(s * 0.116, 0.002, 0.07) for s in (1, -1)] + \
         [(s * 0.199, 0.06, 0.72) for s in (1, -1)] + [(s * 0.186, -0.01, 0.90) for s in (1, -1)] + [(s * 0.22, 0.02, 0.44) for s in (1, -1)]
oil = np.zeros_like(x)
for j in JOINTS: oil = np.maximum(oil, 1 - sstep(0.025, 0.07, np.linalg.norm(pos - np.array(j, np.float32), axis=-1)))
oil = np.clip(oil * sstep(0.85, 0.45, ao) * 1.4 * (0.5 + 0.8 * nz), 0, 1) * (1 - wear * 0.7) * ~torso
def compose(V, dead=False):
    g = V * pdet[..., None] * pc * hue * (0.55 + 0.45 * sdet[..., None])
    gl = lum(g)[..., None]; g = gl + (g - gl) * 0.45                       # washed out
    g = g * (0.6 + 0.4 * ao[..., None])
    if not dead:
        tint = np.array([0.10, 0.085, 0.078], np.float32)                   # heat: dull straw-brown temper, low saturation
        g = g * (1 - heat[..., None] * 0.6) + tint * heat[..., None] * 0.6 * (V / 0.1)
    rc = np.array([0.085, 0.066, 0.055], np.float32) * (V / 0.1) ** 0.5; rcl = lum(rc); rc = rcl + (rc - rcl) * 0.55
    g = g * (1 - rust[..., None] * 0.6) + rc * rust[..., None] * 0.6
    g = g * (1 - oil[..., None] * 0.55) * np.where(oil[..., None] > 0, [1.0, 0.97, 0.92], 1)
    g = g * (1 - soot[..., None] * 0.82) + np.array([0.012, 0.011, 0.010], np.float32) * soot[..., None] * 0.82
    g = g * (1 - ash[..., None] * 0.6) + np.array([0.30, 0.295, 0.285], np.float32) * ash[..., None] * 0.6
    g = g * (1 + wear[..., None] * (0.55 / max(V, 0.05) * 0.1 + 0.9))      # bright worn steel
    if dead:                                                               # cold: blue-grey shift, warm channels down
        gl = lum(g)[..., None]; g = gl + (g - gl) * 0.5; g = g * np.array([0.93, 0.98, 1.08], np.float32)
    return np.clip(g, 0.008, 0.9)
r = 0.55 * (0.35 + 0.65 * phr * 1.4) + 0.45 * rough0
r = r * (1 - wear * 0.45) + 0.92 * soot * 0.7 + 0.9 * rust * 0.6 + 0.85 * ash * 0.5
r = r * (1 - oil * 0.6) + 0.22 * oil * 0.6
rough = np.clip(r, 0.25, 0.97)
met = np.clip(metal0 * 0.85, 0, 0.75); met = met * (1 - soot * 0.8) * (1 - rust * 0.9) * (1 - ash) ; met = np.maximum(met, wear * 0.9 * cover)
rough_dead = np.clip(rough * 0.9 + 0.08, 0.3, 0.97)                       # dull, rimed
def lin2srgb(a): a = np.clip(a, 0, 1); return np.where(a <= 0.0031308, a * 12.92, 1.055 * np.power(a, 1 / 2.4) - 0.055)
def dilate(img, m, it=12):                                                 # bleed islands out so bilinear / mips do not grab black
    img = img.copy(); m = m.copy()
    for _ in range(it):
        acc = np.zeros_like(img); cnt = np.zeros(m.shape, np.float32)
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            sm = np.roll(m, (dy, dx), (0, 1)); acc += np.roll(img, (dy, dx), (0, 1)) * sm[..., None]; cnt += sm
        new = (~m) & (cnt > 0); img[new] = acc[new] / cnt[new][:, None]; m = m | new
    return img
def write(name, a, srgb=False):
    if a.ndim == 2: a = a[..., None].repeat(3, -1)
    a = dilate(a.astype(np.float32), cover)
    if srgb: a = lin2srgb(a)
    im = Image.fromarray((np.flipud(np.clip(a, 0, 1)) * 255 + 0.5).astype(np.uint8))
    for res in (1024, 128):
        out = im.resize((res, res), Image.BOX)
        if name == "normal":
            v = np.asarray(out).astype(np.float32) / 127.5 - 1; v /= np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-4); out = Image.fromarray(((v + 1) * 127.5 + 0.5).clip(0, 255).astype(np.uint8))
        out.save(f"{T}/stoker_v11b_{name}_{res}.png")
STEPS = {"A": 0.16, "B": 0.10, "C": 0.065}                                 # mean linear albedo of bare steel; snow in the scenes is 0.62
STAT = {}
for k, V in STEPS.items():
    g = compose(V); write(f"albedo{k}", g, True); STAT[k] = round(float(lum(g)[cover].mean()), 4)
gd = compose(STEPS["B"], dead=True); write("albedoDead", gd, True)
write("rough", rough); write("roughDead", rough_dead); write("metal", met); write("normal", nrm)
for nme, m in (("soot", soot), ("ash", ash), ("wear", wear), ("rust", rust), ("oil", oil), ("heat", heat)):
    Image.fromarray((np.flipud(np.clip(m, 0, 1)) * 255).astype(np.uint8)).resize((512, 512), Image.BOX).save(f"{T}/mask_{nme}_512.png")
json.dump({"steps_mean_linear_albedo": STAT, "anchors": {"core": CC.round(3).tolist(), "vent": VENT.round(3).tolist(), "hatch": HATCH.round(3).tolist()},
           "photo": "ambientCG Metal063 (CC0), 1K JPG, box-mapped at 1.6/m in the bake", "mask_cover": {n: round(float(m[cover].mean()), 4) for n, m in (("soot", soot), ("ash", ash), ("wear", wear), ("rust", rust), ("oil", oil))}},
          open(f"{T}/tex_v11b_info.json", "w"), indent=1)
print("GRADED", STAT)
