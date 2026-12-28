# MOB-LOOK-1 (Lead 12-15) step 2 of 3: grade the tex15.py data maps (every body part, one atlas) into game maps. Same look as grade14.py (v11c look):
# same photo steel, same value steps, same washed-out compose, soot round/up from the grille door, ash under it, worn bright edges, back seams + rivets,
# rust in seams only. New for the whole body: oil at EVERY joint pivot (from the part origins), worn bright knuckles + hand edges + sole rims,
# and low grime on the shins and feet (snow melt + ash, cold grey-brown, low saturation).
# usage: python -I grade16.py <datadir> <texdir> <prefix> <decals16w.json>
# SLIM-1 copy of grade15.py + the decal pass (search SLIM-1)
import sys, os, json
import numpy as np
from PIL import Image
D, T = sys.argv[1], sys.argv[2]; PFX = sys.argv[3] if len(sys.argv) > 3 else "stoker_v15e"; os.makedirs(T, exist_ok=True)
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
door = pm("grille_door"); CC = centre("grille_door"); CC[0] = 0.0 if abs(CC[0]) < 0.03 else CC[0]
chest = pm("chest"); hipsh = pm("torso"); torso = chest | hipsh            # "torso" below = the whole shell (chest + hips), as in v11c
print("anchors door", CC.round(3))
# ---- base steel: photo, desaturated, normalised; shader detail as luminance ratio
pl = lum(phc); pl_m = pl[cover].mean(); pdet = pl / pl_m                  # photo grain around 1.0
prl = lum(proc); proc_ref = np.median(prl[cover]); sdet = np.clip(prl / max(proc_ref, 1e-4), 0.35, 1.8)   # dents, scratches, paint panels
hue = proc / np.maximum(prl[..., None], 1e-4); hue = 1 + (hue - 1) * 0.12    # keep a faint trace of the panel colours (paint vs iron)
pc = phc / np.maximum(pl[..., None], 1e-4); pc = 1 + (pc - 1) * 0.25         # photo tint, washed
nz = fbm(pos, 9.0, 3); nzf = fbm(pos, 40.0, 7)
# soot round the core rim (front) rising upward, and up the flue/vent
dxz = np.sqrt((x - CC[0]) ** 2 + (z - CC[2]) ** 2); front = sstep(-0.05, -0.35, nw[..., 1])
rim = (1 - sstep(0.17, 0.26, dxz)) ** 1.0 * front * chest                  # v11c: the door bezel covers dxz < ~0.16, so the soot ring sits just outside it
rise = np.clip((z - CC[2]) / 0.2, -1, 1)
soot = sstep(0.15, 0.55, rim * (0.75 + 0.6 * rise) * (0.7 + 0.8 * nz))
plume = chest * front * sstep(CC[2] + 0.05, CC[2] + 0.12, z) * (1 - sstep(0.05, 0.09, np.abs(x - CC[0]) - (z - CC[2] - 0.08) * 0.5))   # smoke from the door rises and fans
soot = np.clip(np.maximum(soot, sstep(0.2, 0.6, plume * (0.6 + 0.6 * nz))), 0, 1)
dsoot = door * (1 - sstep(0.05, 0.11, dxz)) * (0.55 + 0.6 * nz)              # the door's own centre (spokes, dome) sooted from the fire behind it
soot = np.clip(np.maximum(soot, sstep(0.25, 0.7, dsoot)), 0, 1)
heat = (1 - sstep(0.20, 0.24, dxz)) * sstep(0.16, 0.19, dxz) * front * chest   # thin temper band just outside the door
# pale ash streaks below the core door (front) and below the ash hatch (back)
def streaks(src, facing, width, drop, seed):
    xs = np.abs(x - src[0]); dz = src[2] - z
    band = (1 - sstep(width * 0.6, width, xs)) * sstep(0.0, 0.03, dz) * (1 - sstep(drop * 0.4, drop, dz)) * facing
    s = noise(np.stack([x * 1.0, np.zeros_like(x), np.zeros_like(x)], -1), 70.0, seed)  # vertical runs: noise in x only
    s = sstep(0.36, 0.58, s) * (0.6 + 0.4 * noise(pos, 25.0, seed + 5))
    return band * s
ash = np.clip(streaks(CC - np.array([0, 0, 0.13]), front, 0.10, 0.30, 11) * torso, 0, 1)
# worn bright edges
EW = {"grille_door": 0.9, "chest": 0.25, "torso": 0.22, "hand_L": 0.55, "foot_L": 0.5, "finger_a1_L": 0.6, "finger_a2_L": 0.6, "finger_b1_L": 0.6, "finger_b2_L": 0.6, "thumb1_L": 0.6, "thumb2_L": 0.6, "basket": 0.15}
ew = np.full(part.shape, 0.3, np.float32)
for n, w in list(EW.items()) + [(k[:-2] + "_R", v) for k, v in EW.items()]:
    if n in PI: ew[part == PI[n]] = w
knee = np.zeros_like(x)
for sx in (0.189, -0.184): knee = np.maximum(knee, 0.8 * (1 - sstep(0.03, 0.07, np.sqrt((x - sx) ** 2 + (z - 0.803) ** 2 + (y + 0.011) ** 2))))   # rubbed round the shoulder knuckles
ew = np.maximum(ew, knee)
wear = np.clip(sstep(0.08, 0.35, edge) * ew * (0.5 + 0.9 * nzf), 0, 1)
# ---- back detail (v11c): seams with weld beads and rivet rows on the torso back, as height (mm) -> tangent normal
back = (chest * sstep(0.15, 0.45, nw[..., 1])).astype(np.float32)
PXMM = 1000.0 / (INFO["per_part_texels_per_m_at_1024"]["chest"] * N / 1024)       # mm per data pixel on the shell
def seam(d):
    a = np.abs(d) * 1000
    return -1.2 * (1 - sstep(0.0, 1.6, a)), 0.6 * sstep(1.6, 2.4, a) * (1 - sstep(3.4, 4.6, a))
HS, VS = [0.60, 0.72, 0.84], [-0.095, 0.095]
Hm = np.zeros_like(x); bead = np.zeros_like(x)
for zz in HS: g_, b_ = seam(z - zz); Hm += g_ * back; bead = np.maximum(bead, b_ * back)
for xx in VS: g_, b_ = seam(x - xx); m_ = back * sstep(0.52, 0.56, z); Hm += g_ * m_; bead = np.maximum(bead, b_ * m_)
riv = np.zeros_like(x); P = 0.026
for zz in HS:
    for off in (-0.011, 0.011): riv = np.maximum(riv, 1 - sstep(0.0025 ** 2, 0.0042 ** 2, (np.mod(x + 1, P) - P / 2) ** 2 + (z - zz - off) ** 2))
for xx in VS:
    for off in (-0.011, 0.011): riv = np.maximum(riv, (1 - sstep(0.0025 ** 2, 0.0042 ** 2, (x - xx - off) ** 2 + (np.mod(z + 1, P) - P / 2) ** 2)) * sstep(0.52, 0.56, z))
riv *= back; Hm += bead + riv * 1.5
inner = back > 0
for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)): inner &= np.roll(chest, (dy, dx), (0, 1))
gy, gx = np.gradient(Hm); gx *= inner / PXMM; gy *= inner / PXMM
nv = nrm * 2 - 1; nv[..., 0] -= gx * 0.8; nv[..., 1] -= gy * 0.8; nv /= np.maximum(np.linalg.norm(nv, axis=-1, keepdims=True), 1e-4); nrm = (nv + 1) / 2
wear = np.clip(np.maximum(wear, (riv * 0.7 + bead * 0.5) * back * (0.5 + 0.8 * nzf)), 0, 1)
# ---- SLIM-1 (v16): the small hex nuts and pin heads left the mesh; paint them back here (raised 1.2 mm in the normal map, worn bright rim,
# dark contact ring; v16b: faces on either side of the axis) at their world spots from decals16w.json (part, centre, axis, radius, nut or pin; stand pose = the bake pose)
DEC = json.load(open(sys.argv[4])) if len(sys.argv) > 4 else []
TPM = INFO["per_part_texels_per_m_at_1024"]; dg_x = np.zeros_like(x); dg_y = np.zeros_like(x); dring = np.zeros_like(x); dtop = np.zeros_like(x); NDEC = 0
for d in DEC:
    if d["part"] not in PI: continue
    c = np.array(d["c_world"], np.float32); a = np.array(d["ax_world"], np.float32); r = float(d["r"])
    rel = pos - c; h = (rel * a).sum(-1); pl = rel - h[..., None] * a
    m = pm(d["part"]) & cover & (np.abs(h) < 0.006) & (np.abs((nw * a).sum(-1)) > 0.6) & ((pl ** 2).sum(-1) < (1.6 * r) ** 2)
    if not m.any(): continue
    NDEC += 1
    if d["kind"] == "nut":
        e1 = np.cross(a, [0, 0, 1] if abs(a[2]) < 0.9 else [1, 0, 0]); e1 /= np.linalg.norm(e1); e2 = np.cross(a, e1)
        u, v = (pl * e1).sum(-1), (pl * e2).sum(-1)
        rd = np.maximum.reduce([np.abs(u * np.cos(t) + v * np.sin(t)) for t in (0, np.pi / 3, 2 * np.pi / 3)]) / np.cos(np.pi / 6)
    else:
        rd = np.sqrt((pl ** 2).sum(-1))
    Hd = 1.2 * (1 - sstep(r * 0.82, r, rd)) * m                          # mm
    pxmm = 1000.0 / (TPM.get(d["part"], TPM["chest"]) * N / 1024)
    gy_, gx_ = np.gradient(Hd); dg_x += gx_ * m / pxmm; dg_y += gy_ * m / pxmm
    dring = np.maximum(dring, sstep(r * 1.45, r * 1.0, rd) * sstep(r * 0.9, r * 1.05, rd) * m)
    dtop = np.maximum(dtop, sstep(r * 0.95, r * 0.7, rd) * sstep(r * 0.3, r * 0.75, rd) * m)
nv = nrm * 2 - 1; nv[..., 0] -= dg_x * 0.8; nv[..., 1] -= dg_y * 0.8; nv /= np.maximum(np.linalg.norm(nv, axis=-1, keepdims=True), 1e-4); nrm = (nv + 1) / 2
ao = ao * (1 - 0.55 * dring); wear = np.clip(np.maximum(wear, dtop * 0.75), 0, 1)
print("decals painted", NDEC, "of", len(DEC))
print("back seams px", int((Hm < -0.5).sum()), "rivet px", int((riv > 0.5).sum()), "mm/px", round(PXMM, 3))
# rust: seam grooves + cavities + a short skirt under rivets (rivet = height bump; spread down by blurring in world z proxy)
from PIL import ImageFilter
def blur(a, r): return np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(r))).astype(np.float32) / 255
hl = hgt - blur(hgt, 6)                                                # local relief: seams are narrow dips, not whole low panels
groove = sstep(-0.006, -0.02, hl) * cover; bump = sstep(0.006, 0.02, hl) * cover
under = blur(bump, 3) * (1 - bump) * sstep(0.2, -0.3, nw[..., 2])        # side/down-facing skin round rivets
groove = np.maximum(groove, (Hm < -0.6) * back)                       # v11c: rust in seams only (shader seams + back seams), a thin skirt under rivets on the torso
rust = sstep(0.5, 0.85, (groove * 0.9 + under * 0.5 * torso) * (0.35 + 0.9 * fbm(pos, 30.0, 31))) * (1 - wear)
# oil at the joints
JOINTS = [(0.143, -0.091, 0.705), (0.143, -0.091, 0.62), (0.143, -0.091, 0.79)]                    # door hinge
BIG = ("upper_arm", "thigh", "chest", "hip")                                                        # shoulder, hip, waist, hip race
oil = np.zeros_like(x)
for n, o in INFO["origins"].items():                                                                # every joint pivot = the child part's origin
    if n in ("torso", "grille_door", "basket") or n.startswith(("finger", "thumb")): continue
    r0, r1 = (0.025, 0.07) if n.startswith(BIG) else (0.015, 0.045)
    oil = np.maximum(oil, 1 - sstep(r0, r1, np.linalg.norm(pos - np.array(o, np.float32), axis=-1)))
for j in JOINTS: oil = np.maximum(oil, 1 - sstep(0.025, 0.07, np.linalg.norm(pos - np.array(j, np.float32), axis=-1)))
oil = np.clip(oil * sstep(0.85, 0.45, ao) * 1.4 * (0.5 + 0.8 * nz), 0, 1) * (1 - wear * 0.7)
legs = pm("shin_L", "shin_R", "foot_L", "foot_R", "ankle_L", "ankle_R", "heel_spring_L", "heel_spring_R")
grime = np.clip(sstep(0.30, 0.03, z) * legs * (0.55 + 0.6 * fbm(pos, 14.0, 41)), 0, 1)            # snow melt + ash splashed up the shins, heaviest at the soles
wood = pm("stick", "fuel"); fuelm = pm("fuel")                                                     # v15f: the stick and the fuel log share the atlas
wgrain = fbm(pos * np.array([3.0, 0.4, 3.0], np.float32), 30.0, 51)                                  # grain runs along the stick (world y, roughly)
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
    g = g * (1 - soot[..., None] * 0.95) + np.array([0.006, 0.0055, 0.005], np.float32) * soot[..., None] * 0.95
    g = g * (1 - grime[..., None] * 0.45) + np.array([0.055, 0.052, 0.050], np.float32) * (V / 0.1) * grime[..., None] * 0.45
    g = g * (1 - ash[..., None] * 0.85) + np.array([0.42, 0.415, 0.40], np.float32) * ash[..., None] * 0.85
    g = g * (1 - wear[..., None] * 0.85) + 0.30 * pdet[..., None] * wear[..., None] * 0.85   # bright worn steel (~0.30 linear)
    if dead:                                                               # cold: blue-grey shift, warm channels down
        gl = lum(g)[..., None]; g = gl + (g - gl) * 0.5; g = g * np.array([0.93, 0.98, 1.08], np.float32)
    wd = proc * (0.7 + 0.6 * wgrain[..., None]); wl = lum(wd)[..., None]; wd = (wl + (wd - wl) * 0.5) * 0.75   # weathered grey-brown wood
    wd = np.where(fuelm[..., None], wd * 0.45, wd)                                                    # the fuel log is charred
    if dead: wl = lum(wd)[..., None]; wd = wl + (wd - wl) * 0.5
    g = np.where(wood[..., None], wd, g)
    return np.clip(g, 0.008, 0.9)
r = 0.55 * (0.35 + 0.65 * phr * 1.4) + 0.45 * rough0
r = r * (1 - wear * 0.45) + 0.92 * soot * 0.7 + 0.9 * rust * 0.6 + 0.85 * ash * 0.5
r = r * (1 - oil * 0.6) + 0.22 * oil * 0.6; r = r * (1 - grime * 0.4) + 0.9 * grime * 0.4
rough = np.clip(r, 0.25, 0.97)
met = np.clip(metal0 * 0.85, 0, 0.75); met = met * (1 - soot * 0.8) * (1 - rust * 0.9) * (1 - ash) ; met = np.maximum(met, wear * 0.9 * cover)
rough = np.where(wood, 0.8 + 0.12 * wgrain, rough); met = np.where(wood, 0.0, met)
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
        out.save(f"{T}/{PFX}_{name}_{res}.png")
STEPS = {"A": 0.16, "B": 0.10, "C": 0.065}                                 # mean linear albedo of bare steel; snow in the scenes is 0.62
STAT = {}
for k, V in STEPS.items():
    g = compose(V); write(f"albedo{k}", g, True); STAT[k] = round(float(lum(g)[cover].mean()), 4)
gd = compose(STEPS["B"], dead=True); write("albedoDead", gd, True)
write("rough", rough); write("roughDead", rough_dead); write("metal", met); write("normal", nrm)
# ---- glow map for the ring (v15f, MOB-LOOK-1b): the colour the ring glows at full heat, per texel. Uneven like real hot iron:
# hottest (orange) at the inner edge next to the firebox opening, cooler (deep red, dimmer) toward the rim; the bottom (over the embers)
# hotter than the top; each of the 24 spans a little different; fine mottling. The game multiplies it by the heat strength (import note).
RG = INFO["ring"]; rc = np.array(RG["c"], np.float32); rax = np.array(RG["axis"], np.float32)
dv = pos - rc; along = dv @ rax; pr = dv - along[..., None] * rax; rr = np.linalg.norm(pr, axis=-1)
up = np.array([0, 0, 1], np.float32); up = up - rax * (up @ rax); up /= np.linalg.norm(up); rt = np.cross(rax, up)
ang = np.degrees(np.arctan2(pr @ up, pr @ rt)) % 360
ring = door & (rr > RG["r_in"] - 0.004) & (rr < RG["r_out"] + 0.004)
tr = np.clip((rr - RG["r_in"]) / (RG["r_out"] - RG["r_in"]), 0, 1)
seg = np.floor(((ang + 3) % 360) / 15).astype(int); rng = np.random.default_rng(7); segv = rng.uniform(0.5, 1.0, 24)[seg % 24]
low = 0.5 - 0.5 * np.sin(np.radians(ang))                                                            # 1 at the bottom, 0 at the top
hf = np.clip((1 - 0.7 * tr) * (0.7 + 0.3 * low) * segv * (0.75 + 0.35 * fbm(pos, 120.0, 61)), 0, 1)
RED, ORG = np.array([0.40, 0.012, 0.002], np.float32), np.array([1.0, 0.20, 0.025], np.float32)
gcol = (RED + (ORG - RED) * (hf ** 1.4)[..., None]) * (0.3 + 0.7 * hf)[..., None]
gcol = np.where(ring[..., None], gcol, 0.0)
im = Image.fromarray((np.flipud(lin2srgb(dilate(gcol.astype(np.float32), ring, 6))) * 255 + 0.5).astype(np.uint8))
for res in (1024, 128): im.resize((res, res), Image.BOX).save(f"{T}/{PFX}_glow_{res}.png")
print("GLOW map texels", int(ring.sum()), "hf range", round(float(hf[ring].min()), 2), round(float(hf[ring].max()), 2))
for nme, m in (("soot", soot), ("ash", ash), ("wear", wear), ("rust", rust), ("oil", oil), ("heat", heat), ("grime", grime)):
    Image.fromarray((np.flipud(np.clip(m, 0, 1)) * 255).astype(np.uint8)).resize((512, 512), Image.BOX).save(f"{T}/mask_{nme}_512.png")
json.dump({"steps_mean_linear_albedo": STAT, "anchors": {"door": CC.round(3).tolist()}, "parts": sorted(PI), "texels_per_m_at_1024": INFO["per_part_texels_per_m_at_1024"],
           "photo": "ambientCG Metal063 (CC0), 1K JPG, box-mapped at 1.6/m in the bake", "mask_cover": {n: round(float(m[cover].mean()), 4) for n, m in (("soot", soot), ("ash", ash), ("wear", wear), ("rust", rust), ("oil", oil), ("grime", grime))}},
          open(f"{T}/tex_{PFX[8:]}_info.json", "w"), indent=1)
print("GRADED", STAT)
