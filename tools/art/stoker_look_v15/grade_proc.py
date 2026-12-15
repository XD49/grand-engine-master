# TEX-PROC-1 (Lead 12-15): the generic procedural grade. One script for every rigid machine; everything model-specific is in a json.
# Same method as grade16.py (Stoker): masks built from baked data maps (tex15.py: AO, convex edges, world position, world normal, height,
# part id, photo steel), composed into albedo A/B/C/Dead + rough + metal + normal, 1024 + 128. With preset "current" the result equals grade16.
# New layers (strength 0 in "current"): cavity dirt, run-down streaks on side faces, soot up the chimney, frost / snow dust on up faces.
# Every layer has a strength per preset; several presets are written in one run (masks are computed once).
# usage: python -I grade_proc.py <datadir> <texdir> <model.json> <preset[,preset...]> [decals_w.json]
#   each preset writes <prefix>_<preset>_* (prefix from the json), plus mask_<layer>_512.png once.
# Layers: wear, cavity, grime, rust, oil, soot, chimney, ash, runoff, heat, frost (+ fixed: base steel, back seams, decals, wood, glow ring).
import sys, os, json
import numpy as np
from PIL import Image, ImageFilter
D, T, CFG, PRESETS = sys.argv[1], sys.argv[2], json.load(open(sys.argv[3])), sys.argv[4].split(","); os.makedirs(T, exist_ok=True)
DECF = sys.argv[5] if len(sys.argv) > 5 else None
PFX = CFG["prefix"]; A_ = CFG["anchors"]
LAYERS = ["wear", "cavity", "grime", "rust", "oil", "soot", "chimney", "ash", "runoff", "heat", "frost"]
ALLP = {"base": {k: 0.0 for k in LAYERS}}; ALLP.update(CFG["presets"])
ALLP["pbase"] = {**ALLP["base"], "pbr": True}
for k in LAYERS: ALLP["solo_" + k] = {**{j: 0.0 for j in LAYERS}, k: ALLP.get("pbr_rich", ALLP.get("rich", {})).get(k, 1.0) or 1.0, "pbr": True}
L = lambda k: np.load(f"{D}/{k}.npy").astype(np.float32)
proc, rough0, metal0, nrm, ao = L("proc"), L("rough")[..., 0], L("metal")[..., 0], L("normal"), L("ao")[..., 0]
pos = L("pos") * 2 - 1; nw = L("nrmw") * 2 - 1; edge = L("edge")[..., 0]; hgt = L("height")[..., 0]; phc = L("phc"); phr = L("phr")[..., 0]
part = np.rint(L("part")[..., 0] * 64).astype(int); INFO = json.load(open(f"{D}/bake_info.json")); PI = INFO["part_index"]
N = proc.shape[0]; cover = part > 0
ao = np.clip(ao / np.percentile(ao[cover], 90), 0, 1)
if CFG.get("sheen"):                                                     # SHEEN-1: the low AO is dark over whole faces (parts shade each other in the bind pose), so dirt and
    from PIL import ImageFilter as _IF                                   # shade landed on broad faces and the one open facet read as a pale band. Keep only the crease part:
    _r = CFG["sheen"].get("ao_crease_r_px", 10) * ao.shape[0] / 2048     # AO relative to its own neighbourhood (1 on broad faces, <1 in creases), a trace of the absolute AO
    _b = lambda a: np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).filter(_IF.GaussianBlur(_r))).astype(np.float32) / 255
    _cw = _b(cover.astype(np.float32)); _lo = np.where(_cw > 1e-3, _b(ao * cover) / np.maximum(_cw, 1e-3), 1)
    ao = np.clip(1 - np.maximum(_lo - ao, 0) * 2.5, 0, 1) * (0.88 + 0.12 * ao)
def lum(c): return (c * np.array([0.2126, 0.7152, 0.0722], np.float32)).sum(-1)
def sstep(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def pm(*names): return np.isin(part, [PI[n] for n in names if n in PI])
def noise(p, f, seed=0):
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
def blur(a, r): return np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(r))).astype(np.float32) / 255
x, y, z = pos[..., 0], pos[..., 1], pos[..., 2]
Z0 = np.zeros_like(x)
# ---- base steel (photo + shader detail), as grade16
pl = lum(phc); pdet = pl / pl[cover].mean()
prl = lum(proc); sdet = np.clip(prl / max(np.median(prl[cover]), 1e-4), 0.35, 1.8)
hue = proc / np.maximum(prl[..., None], 1e-4); hue = 1 + (hue - 1) * 0.12
pc = phc / np.maximum(pl[..., None], 1e-4); pc = 1 + (pc - 1) * 0.25
nz = fbm(pos, 9.0, 3); nzf = fbm(pos, 40.0, 7)
# ---- firebox anchor: soot ring rising up, door centre soot, heat temper band, ash streaks below
FB = A_.get("firebox"); soot = Z0.copy(); heat = Z0.copy(); ash = Z0.copy(); dxz = np.full_like(x, 9.0); CC = None
def streaks(src, facing, width, drop, seed):
    xs = np.abs(x - src[0]); dz = src[2] - z
    band = (1 - sstep(width * 0.6, width, xs)) * sstep(0.0, 0.03, dz) * (1 - sstep(drop * 0.4, drop, dz)) * facing
    s = noise(np.stack([x * 1.0, np.zeros_like(x), np.zeros_like(x)], -1), 70.0, seed)
    s = sstep(0.36, 0.58, s) * (0.6 + 0.4 * noise(pos, 25.0, seed + 5))
    return band * s
if FB:
    door = pm(FB["part"]); CC = centre(FB["part"]) if "c" not in FB else np.array(FB["c"], np.float32)
    if abs(CC[0]) < 0.03: CC[0] = 0.0
    shell = pm(*FB["shell"]); allshell = pm(*FB.get("ash_parts", FB["shell"]))
    dxz = np.sqrt((x - CC[0]) ** 2 + (z - CC[2]) ** 2); front = sstep(-0.05, -0.35, nw[..., 1] * FB.get("facing_sign", 1))
    r0, r1 = FB["soot_r"]; rim = (1 - sstep(r0, r1, dxz)) * front * shell
    rise = np.clip((z - CC[2]) / 0.2, -1, 1)
    soot = sstep(0.15, 0.55, rim * (0.75 + 0.6 * rise) * (0.7 + 0.8 * nz))
    plume = shell * front * sstep(CC[2] + 0.05, CC[2] + 0.12, z) * (1 - sstep(0.05, 0.09, np.abs(x - CC[0]) - (z - CC[2] - 0.08) * 0.5))
    soot = np.clip(np.maximum(soot, sstep(0.2, 0.6, plume * (0.6 + 0.6 * nz))), 0, 1)
    d0, d1 = FB["door_soot_r"]; soot = np.clip(np.maximum(soot, sstep(0.25, 0.7, door * (1 - sstep(d0, d1, dxz)) * (0.55 + 0.6 * nz))), 0, 1)
    h0, h1, h2, h3 = FB["heat_r"]; heat = (1 - sstep(h2, h3, dxz)) * sstep(h0, h1, dxz) * front * shell
    a_ = FB["ash"]; ash = np.clip(streaks(CC - np.array([0, 0, a_["below"]]), front, a_["width"], a_["drop"], 11) * allshell, 0, 1)
# ---- NEW chimney soot: black round the mouth, running down the stack and fanning onto the faces just below
CH = A_.get("chimney"); chim = Z0.copy()
if CH:
    cc = np.array(CH["c"], np.float32); rr_ = np.sqrt((x - cc[0]) ** 2 + (y - cc[1]) ** 2); dz = cc[2] - z
    mouth = 1 - sstep(0.01, 0.07, np.linalg.norm(pos - cc, axis=-1))
    stack = (1 - sstep(CH["r"] + 0.004, CH["r"] + 0.02, rr_)) * sstep(-0.01, 0.0, dz) * (1 - sstep(CH["down"] * 0.3, CH["down"], dz))
    fan = (1 - sstep(CH["r"] + 0.02, CH["r"] + 0.13, rr_)) * sstep(0.0, 0.02, dz) * (1 - sstep(0.02, CH["down"] * 0.8, dz)) * sstep(0.2, 0.7, nw[..., 2])
    chim = np.clip(np.maximum(mouth, np.maximum(stack * (0.4 + 0.8 * fbm(pos * np.array([1, 1, 0.2], np.float32), 30.0, 91)), fan * 0.7)) * (0.6 + 0.6 * nz), 0, 1) * cover
# ---- worn bright edges
EW = A_["edge_wear"]; ew = np.full(part.shape, EW["default"], np.float32)
items = list(EW["parts"].items())
if EW.get("mirror_LR"): items += [(k[:-2] + "_R", v) for k, v in EW["parts"].items() if k.endswith("_L")]
for n, w in items:
    if n in PI: ew[part == PI[n]] = w
for px, py_, pz, s_ in EW.get("rub_points", []):
    ew = np.maximum(ew, s_ * (1 - sstep(0.03, 0.07, np.sqrt((x - px) ** 2 + (z - pz) ** 2 + (y - py_) ** 2))))
SH = CFG.get("sheen")                                                    # SHEEN-1 (opt-in): every light area explains itself -- no soft pale clouds
if SH:                                                                   # wear only on crisp edges + rub points, broken by a hard noise threshold, no cloudy fade
    we0, we1 = SH.get("wear_edge", [0.5, 0.72])
    wear = np.clip(sstep(we0, we1, edge) * np.minimum(ew * 2.2, 1) * sstep(0.42, 0.5, nzf), 0, 1)
else:
    wear = np.clip(sstep(0.08, 0.35, edge) * ew * (0.5 + 0.9 * nzf), 0, 1)
# ---- back seams + rivets (optional)
BS = A_.get("back_seams"); Hm = Z0.copy(); riv = Z0.copy(); bead = Z0.copy(); back = Z0.copy()
if BS:
    bp = pm(BS["part"]); back = (bp * sstep(0.15, 0.45, nw[..., 1])).astype(np.float32)
    PXMM = 1000.0 / (INFO["per_part_texels_per_m_at_1024"][BS["part"]] * N / 1024)
    def seam(d):
        a = np.abs(d) * 1000
        return -1.2 * (1 - sstep(0.0, 1.6, a)), 0.6 * sstep(1.6, 2.4, a) * (1 - sstep(3.4, 4.6, a))
    zlo = BS["v_from_z"]
    for zz in BS["h"]: g_, b_ = seam(z - zz); Hm += g_ * back; bead = np.maximum(bead, b_ * back)
    for xx in BS["v"]: g_, b_ = seam(x - xx); m_ = back * sstep(zlo, zlo + 0.04, z); Hm += g_ * m_; bead = np.maximum(bead, b_ * m_)
    P = 0.026
    for zz in BS["h"]:
        for off in (-0.011, 0.011): riv = np.maximum(riv, 1 - sstep(0.0025 ** 2, 0.0042 ** 2, (np.mod(x + 1, P) - P / 2) ** 2 + (z - zz - off) ** 2))
    for xx in BS["v"]:
        for off in (-0.011, 0.011): riv = np.maximum(riv, (1 - sstep(0.0025 ** 2, 0.0042 ** 2, (x - xx - off) ** 2 + (np.mod(z + 1, P) - P / 2) ** 2)) * sstep(zlo, zlo + 0.04, z))
    riv *= back; Hm += bead + riv * 1.5
    inner = back > 0
    for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)): inner &= np.roll(bp, (dy, dx), (0, 1))
    gy, gx = np.gradient(Hm); gx *= inner / PXMM; gy *= inner / PXMM
    nv = nrm * 2 - 1; nv[..., 0] -= gx * 0.8; nv[..., 1] -= gy * 0.8; nv /= np.maximum(np.linalg.norm(nv, axis=-1, keepdims=True), 1e-4); nrm = (nv + 1) / 2
    wear = np.clip(np.maximum(wear, (riv * 0.7 + bead * 0.5) * back * (0.5 + 0.8 * nzf)), 0, 1)
# ---- painted nuts and pins (decals)
DEC = json.load(open(DECF)) if DECF else []
TPM = INFO["per_part_texels_per_m_at_1024"]; dg_x = Z0.copy(); dg_y = Z0.copy(); dring = Z0.copy(); dtop = Z0.copy(); NDEC = 0
for d in DEC:
    if d["part"] not in PI: continue
    c = np.array(d["c_world"], np.float32); a = np.array(d["ax_world"], np.float32); r = float(d["r"])
    rel = pos - c; h = (rel * a).sum(-1); pl_ = rel - h[..., None] * a
    m = pm(d["part"]) & cover & (np.abs(h) < 0.006) & (np.abs((nw * a).sum(-1)) > 0.6) & ((pl_ ** 2).sum(-1) < (1.6 * r) ** 2)
    if not m.any(): continue
    NDEC += 1
    if d["kind"] == "nut":
        e1 = np.cross(a, [0, 0, 1] if abs(a[2]) < 0.9 else [1, 0, 0]); e1 /= np.linalg.norm(e1); e2 = np.cross(a, e1)
        u, v = (pl_ * e1).sum(-1), (pl_ * e2).sum(-1)
        rd = np.maximum.reduce([np.abs(u * np.cos(t) + v * np.sin(t)) for t in (0, np.pi / 3, 2 * np.pi / 3)]) / np.cos(np.pi / 6)
    else: rd = np.sqrt((pl_ ** 2).sum(-1))
    Hd = 1.2 * (1 - sstep(r * 0.82, r, rd)) * m
    pxmm = 1000.0 / (TPM.get(d["part"], list(TPM.values())[0]) * N / 1024)
    gy_, gx_ = np.gradient(Hd); dg_x += gx_ * m / pxmm; dg_y += gy_ * m / pxmm
    dring = np.maximum(dring, sstep(r * 1.45, r * 1.0, rd) * sstep(r * 0.9, r * 1.05, rd) * m)
    dtop = np.maximum(dtop, sstep(r * 0.95, r * 0.7, rd) * sstep(r * 0.3, r * 0.75, rd) * m)
nv = nrm * 2 - 1; nv[..., 0] -= dg_x * 0.8; nv[..., 1] -= dg_y * 0.8; nv /= np.maximum(np.linalg.norm(nv, axis=-1, keepdims=True), 1e-4); nrm = (nv + 1) / 2
ao = ao * (1 - 0.55 * dring); wear = np.clip(np.maximum(wear, dtop * 0.75), 0, 1)
print("decals painted", NDEC, "of", len(DEC))
# ---- rust in seams
hl = hgt - blur(hgt, 6)
groove = sstep(-0.006, -0.02, hl) * cover; bump = sstep(0.006, 0.02, hl) * cover
under = blur(bump, 3) * (1 - bump) * sstep(0.2, -0.3, nw[..., 2])
groove = np.maximum(groove, (Hm < -0.6) * back)
rshell = pm(*A_.get("rust_skirt_parts", []))
rust = sstep(0.5, 0.85, (groove * 0.9 + under * 0.5 * rshell) * (0.35 + 0.9 * fbm(pos, 30.0, 31))) * (1 - wear)
# ---- oil at every joint pivot (child part origins) + extra points
OL = A_["oil"]; oil = Z0.copy()
for n, o in INFO["origins"].items():
    if n in OL["skip"] or n.startswith(tuple(OL["skip_prefix"])): continue
    r0, r1 = (0.025, 0.07) if n.startswith(tuple(OL["big_prefix"])) else (0.015, 0.045)
    oil = np.maximum(oil, 1 - sstep(r0, r1, np.linalg.norm(pos - np.array(o, np.float32), axis=-1)))
for j in OL.get("extra", []): oil = np.maximum(oil, 1 - sstep(0.025, 0.07, np.linalg.norm(pos - np.array(j, np.float32), axis=-1)))
oil = np.clip(oil * sstep(0.85, 0.45, ao) * 1.4 * (0.5 + 0.8 * nz), 0, 1) * (1 - wear * 0.7)
# ---- low grime (snow melt + ash splashed up)
GR = A_["grime_low"]; grime = np.clip(sstep(GR["top"], 0.03, z) * pm(*GR["parts"]) * (0.55 + 0.6 * fbm(pos, 14.0, 41)), 0, 1)
# ---- NEW cavity dirt: grey-brown grime packed in every crease (low AO), broken by noise
CV = A_.get("cavity", {})
cavity = np.clip(sstep(CV.get("ao_hi", 0.82), CV.get("ao_lo", 0.42), ao) * (0.45 + 0.9 * fbm(pos, 18.0, 71)) * cover * (1 - wear), 0, 1)
# ---- NEW run-down streaks: thin vertical runs on side-facing faces, longer and denser below ledges (up faces just above)
side = 1 - sstep(0.35, 0.75, np.abs(nw[..., 2]))
vrun = noise(np.stack([x, y, z * 0.05], -1), 80.0, 83) * 0.6 + noise(np.stack([x, y, z * 0.08], -1), 190.0, 84) * 0.4
ledge = blur(sstep(0.5, 0.9, nw[..., 2]) * cover, 10)                      # near an up-facing ledge (in texture space; a rough proxy)
runoff = np.clip(sstep(0.52, 0.72, vrun) * side * cover * (0.35 + 0.65 * fbm(pos, 7.0, 85)) * (0.6 + 0.8 * ledge), 0, 1) * (1 - wear * 0.6)
# ---- NEW frost / snow dust on up-facing, open faces; melted near the fire and the chimney
FR = A_.get("frost", {}); up = sstep(0.35, 0.85, nw[..., 2]); open_ = sstep(0.45, 0.9, ao)
warm = Z0.copy()
if CC is not None: warm = np.maximum(warm, 1 - sstep(FR.get("melt_r", 0.22), FR.get("melt_r", 0.22) + 0.08, np.linalg.norm(pos - CC, axis=-1)))
if CH: warm = np.maximum(warm, 1 - sstep(0.05, 0.14, np.linalg.norm(pos - np.array(CH["c"], np.float32), axis=-1)))
frost = np.clip(up * open_ * sstep(0.38, 0.62, fbm(pos, 22.0, 97) * 0.7 + 0.3 * up) * (1 - warm) * cover, 0, 1)
wood = pm(*A_.get("wood", {}).get("parts", [])); fuelm = pm(*A_.get("wood", {}).get("charred", []))
wgrain = fbm(pos * np.array([3.0, 0.4, 3.0], np.float32), 30.0, 51)
frost = frost * (1 - wood * 0.5)
frost_dirt = (FR.get("dirt_lo", 1.0) + (1 - FR.get("dirt_lo", 1.0)) * fbm(pos, 35.0, 131))[..., None]   # v16c: grey, dirty rime (1 = clean)
# ---- PBR slots (TEX-PROC-1 PBR route): real CC0 scan sets box-projected in world space, chosen per texel by the masks above
PB = CFG.get("pbr"); SL = {}
def srgb2lin(c): return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
if PB and any(ALLP[q].get("pbr") for q in PRESETS):
    ax = np.argmax(np.abs(nw), -1); tile = PB.get("tile_m", 0.625)
    if PB.get("project") == "uv":                                  # v16c: proper UVs at one texel density -> the scans run through the UV, no box seams
        Hh, Ww = pos.shape[:2]; pm = float(np.median(list(INFO["per_part_texels_per_m_at_1024"].values())))
        mpu = 1024.0 / pm                                          # metres per UV unit
        U = ((np.arange(Ww) + 0.5) / Ww)[None, :].repeat(Hh, 0) * mpu / tile; V_ = (1 - (np.arange(Hh) + 0.5) / Hh)[:, None].repeat(Ww, 1) * mpu / tile
        print("PBR through the UV:", round(mpu, 3), "m per UV unit")
    else:
        U = np.where(ax == 0, y, x) / tile; V_ = np.where(ax == 2, y, z) / tile
    def samp(path, nch):
        im = np.asarray(Image.open(path).convert("RGB" if nch == 3 else "L")).astype(np.float32) / 255; hh, ww = im.shape[:2]
        iu = (np.mod(U, 1) * ww).astype(int) % ww; iv = (np.mod(-V_, 1) * hh).astype(int) % hh
        return im[iv, iu]
    for slot, sid in PB["slots"].items():
        base = f"{PB['root']}/{sid}/{sid}_1K-JPG_"
        col = srgb2lin(samp(base + "Color.jpg", 3)); rgh = samp(base + "Roughness.jpg", 1)
        met_ = samp(base + "Metalness.jpg", 1) if os.path.exists(base + "Metalness.jpg") else np.zeros_like(rgh)
        dsp = samp(base + "Displacement.jpg", 1) if os.path.exists(base + "Displacement.jpg") else np.full_like(rgh, 0.5)
        SL[slot] = {"col": col, "rough": rgh, "metal": met_, "disp": dsp - np.median(dsp[cover]), "lum": float(lum(col)[cover].mean())}
        print("PBR slot", slot, sid, "mean lin lum", round(SL[slot]["lum"], 3))
    def wash(c, k): cl = lum(c)[..., None]; return cl + (c - cl) * k
    rsat = SL["rust"]["col"].max(-1) - SL["rust"]["col"].min(-1); rustness = sstep(0.04, 0.16, rsat)
    rust_lum = float(lum(SL["rust"]["col"])[cover & (rustness > 0.5)].mean()) if (cover & (rustness > 0.5)).any() else SL["rust"]["lum"]
FLAT = None
if SH and PB:                                                            # flatten the low-frequency tone of the base steel (scan clouds, per-facet AO steps) per texel:
    R_ = SH.get("flatten_r_px", 40) * N / 2048; k_ = SH.get("flatten", 0.85)   # normalised convolution so empty atlas space does not darken the island borders
    aot = 0.52 + 0.30 * sstep(0.15, 0.6, ao)
    b0 = lum(wash(SL["steel"]["col"] / SL["steel"]["lum"], 0.45) * hue * (0.7 + 0.3 * sdet[..., None])) * aot * cover
    sc_ = 4.0 / max(float(b0[cover].max()), 1e-4); bl = blur(b0 * sc_ / 4, R_) * 4 / sc_; cw = blur(cover.astype(np.float32), R_)
    lo_ = np.where(cw > 1e-3, bl / np.maximum(cw, 1e-3), 1); mean_ = float(b0[cover].mean())
    FLAT = np.where(cover, (mean_ / np.maximum(lo_, 1e-4)) ** k_, 1.0).astype(np.float32)
    rs = SL["steel"]["rough"]; rbl = blur(rs * cover, R_) / np.maximum(cw, 1e-3); RDET = np.where(cover, rs - rbl, 0.0)
if SH:                                                                   # SHEEN-1: the ash streaks were the pale soft band on the waist drum (ash 0.42, rough, metal 0,
    ash = sstep(0.35, 0.55, ash * sstep(0.45, 0.75, nw[..., 2]))         # smeared down vertical faces). Ash only lies where it can land: up-facing ledges, crisp edge
    runoff = runoff * SH.get("runoff_k", 0.6)                            # and the vertical runs under them a little weaker
MASKS = {"wear": wear, "cavity": cavity, "grime": grime, "rust": rust, "oil": oil, "soot": soot, "chimney": chim, "ash": ash, "runoff": runoff, "heat": heat, "frost": frost}
def lin2srgb(a): a = np.clip(a, 0, 1); return np.where(a <= 0.0031308, a * 12.92, 1.055 * np.power(a, 1 / 2.4) - 0.055)
def dilate(img, m, it=12):
    img = img.copy(); m = m.copy()
    for _ in range(it):
        acc = np.zeros_like(img); cnt = np.zeros(m.shape, np.float32)
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            sm = np.roll(m, (dy, dx), (0, 1)); acc += np.roll(img, (dy, dx), (0, 1)) * sm[..., None]; cnt += sm
        new = (~m) & (cnt > 0); img[new] = acc[new] / cnt[new][:, None]; m = m | new
    return img
def write(pfx, name, a, srgb=False):
    if a.ndim == 2: a = a[..., None].repeat(3, -1)
    a = dilate(a.astype(np.float32), cover)
    if srgb: a = lin2srgb(a)
    im = Image.fromarray((np.flipud(np.clip(a, 0, 1)) * 255 + 0.5).astype(np.uint8))
    for res in (1024, 128):
        out = im.resize((res, res), Image.BOX)
        if name == "normal":
            v = np.asarray(out).astype(np.float32) / 127.5 - 1; v /= np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-4); out = Image.fromarray(((v + 1) * 127.5 + 0.5).clip(0, 255).astype(np.uint8))
        out.save(f"{T}/{pfx}_{name}_{res}.png")
def S(m, s): return np.clip(m * s, 0, 1) if s <= 1 else np.clip(1 - (1 - np.clip(m * s, 0, 1)) * (1 - m) ** (s - 1), 0, 1)   # >1 widens and deepens
STEPS = {"A": 0.16, "B": 0.10, "C": 0.065}
COL = CFG.get("colours", {})
def run(pname, st):
    M = {k: S(MASKS[k], float(st.get(k, 0.0))) for k in LAYERS}
    PBR = bool(st.get("pbr")) and bool(SL); W = PB.get("wash", 0.45) if PB else 0.45
    if PBR:
        ru = M["rust"] * (0.35 + 0.65 * rustness) if PB.get("rust_from_scan", True) else M["rust"]; M = dict(M, rust=np.clip(ru * st.get("rust_scan_boost", 1.0), 0, 1))
    so = np.maximum(M["soot"], M["chimney"])
    def compose(V, dead=False):
        if PBR:
            g = V * wash(SL["steel"]["col"] / SL["steel"]["lum"], W) * hue * (0.7 + 0.3 * sdet[..., None])
        else:
            g = V * pdet[..., None] * pc * hue * (0.55 + 0.45 * sdet[..., None])
        gl = lum(g)[..., None]; g = gl + (g - gl) * 0.45
        if FLAT is not None: g = g * (0.52 + 0.30 * sstep(0.15, 0.6, ao)[..., None]) * FLAT[..., None]   # SHEEN-1: AO only in real cavities, no clouds
        else: g = g * (0.6 + 0.4 * ao[..., None])
        if not dead:
            tint = np.array([0.10, 0.085, 0.078], np.float32); g = g * (1 - M["heat"][..., None] * 0.6) + tint * M["heat"][..., None] * 0.6 * (V / 0.1)
        rc = np.array([0.085, 0.066, 0.055], np.float32) * (V / 0.1) ** 0.5; rcl = lum(rc); rc = rcl + (rc - rcl) * 0.55
        if PBR: rc = wash(SL["rust"]["col"] * (0.085 * (V / 0.1) ** 0.5 / rust_lum), 0.55)
        g = g * (1 - M["rust"][..., None] * 0.6) + rc * M["rust"][..., None] * 0.6
        cv = np.array([0.040, 0.037, 0.033], np.float32) * (V / 0.1)                           # cavity dirt: cold grey-brown, darker than the steel
        g = g * (1 - M["cavity"][..., None] * 0.55) + cv * M["cavity"][..., None] * 0.55
        rn = np.array([0.050, 0.044, 0.039], np.float32) * (V / 0.1)                           # runs: grime + a trace of rust, washed
        g = g * (1 - M["runoff"][..., None] * 0.5) + rn * M["runoff"][..., None] * 0.5
        g = g * (1 - M["oil"][..., None] * 0.55) * np.where(M["oil"][..., None] > 0, [1.0, 0.97, 0.92], 1)
        sc_ = np.array([0.006, 0.0055, 0.005], np.float32) if not PBR else wash(SL["soot"]["col"] * (0.008 / SL["soot"]["lum"]), 0.5)
        g = g * (1 - so[..., None] * 0.95) + sc_ * so[..., None] * 0.95
        g = g * (1 - M["grime"][..., None] * 0.45) + np.array([0.055, 0.052, 0.050], np.float32) * (V / 0.1) * M["grime"][..., None] * 0.45
        g = g * (1 - M["ash"][..., None] * 0.85) + np.array([0.42, 0.415, 0.40], np.float32) * M["ash"][..., None] * 0.85
        bare = 0.30 * pdet[..., None] if not PBR else 0.30 * wash(SL["bare"]["col"] / SL["bare"]["lum"], W)
        g = g * (1 - M["wear"][..., None] * 0.85) + bare * M["wear"][..., None] * 0.85
        fr = M["frost"] * (1.4 if dead else 1.0); fr = np.clip(fr, 0, 1)[..., None]
        g = g * (1 - fr * 0.8) + np.array(COL.get("frost", [0.50, 0.52, 0.55]), np.float32) * frost_dirt * fr * 0.8    # rime: pale cold grey, a hair blue, under the snow's 0.62
        if dead: gl = lum(g)[..., None]; g = gl + (g - gl) * 0.5; g = g * np.array([0.93, 0.98, 1.08], np.float32)
        wd = proc * (0.7 + 0.6 * wgrain[..., None]); wl = lum(wd)[..., None]; wd = (wl + (wd - wl) * 0.5) * 0.75
        if PBR and "wood" in SL: wd = wash(SL["wood"]["col"] * (PB.get("wood_lum", 0.10) / SL["wood"]["lum"]), 0.3)    # weathered: grey, a trace of brown
        wd = np.where(fuelm[..., None], wd * 0.45, wd)
        if dead: wl = lum(wd)[..., None]; wd = wl + (wd - wl) * 0.5
        g = np.where(wood[..., None], wd * (1 - M["frost"][..., None] * 0.4) + 0.5 * M["frost"][..., None] * 0.4, g)
        return np.clip(g, 0.008, 0.9)
    if PBR:
        r = 0.4 + 0.55 * SL["steel"]["rough"]                                # cold dull steel: the scan's roughness lifted toward matte
        if SH: r = np.clip(SH.get("steel_rough", 0.8) + RDET * SH.get("steel_rough_detail", 0.6), 0.74, 0.88)   # SHEEN-1: matte forge scale, fine grain only
        r = r * (1 - M["wear"] * 0.6) + (0.2 + 0.5 * SL["bare"]["rough"]) * M["wear"] * 0.6
        r = r * (1 - so * 0.7) + np.clip(0.55 + 0.5 * SL["soot"]["rough"], 0, 0.97) * so * 0.7
        r = r * (1 - M["rust"] * 0.6) + np.clip(0.3 + 0.7 * SL["rust"]["rough"], 0, 0.97) * M["rust"] * 0.6 + 0.85 * M["ash"] * 0.5
    else:
        r = 0.55 * (0.35 + 0.65 * phr * 1.4) + 0.45 * rough0
        r = r * (1 - M["wear"] * 0.45) + 0.92 * so * 0.7 + 0.9 * M["rust"] * 0.6 + 0.85 * M["ash"] * 0.5
    r = r * (1 - M["oil"] * 0.6) + (SH.get("oil_rough", 0.7) if SH else 0.22) * M["oil"] * 0.6; r = r * (1 - M["grime"] * 0.4) + 0.9 * M["grime"] * 0.4
    r = r * (1 - M["cavity"] * 0.4) + 0.9 * M["cavity"] * 0.4; r = r * (1 - M["runoff"] * 0.3) + 0.85 * M["runoff"] * 0.3
    r = r * (1 - M["frost"] * 0.7) + 0.8 * M["frost"] * 0.7
    rough = np.clip(r, 0.25, 0.97)
    met0 = np.clip(metal0 * 0.85, 0, 0.75) if not PBR else np.clip(SL["steel"]["metal"] * 0.75, 0, 0.75)
    met = met0; met = met * (1 - so * 0.8) * (1 - M["rust"] * 0.9) * (1 - M["ash"]) * (1 - M["cavity"] * 0.6) * (1 - M["frost"])
    if SH: met = met * (SH.get("steel_metal", 0.45) / 0.75 if PBR else 1.0)       # SHEEN-1: scale reads dull; bare metal only where worn
    met = np.maximum(met, M["wear"] * 0.9 * cover)
    rough = np.where(wood, 0.8 + 0.12 * wgrain if not (PBR and "wood" in SL) else np.clip(0.55 + 0.4 * SL["wood"]["rough"], 0, 0.97), rough); met = np.where(wood, 0.0, met)
    nr = nrm
    if PBR:                                                                     # scan relief: blend the displacement maps by the same masks -> height (mm) -> tangent normal
        AMP = PB.get("relief_mm", {"steel": 0.35, "bare": 0.1, "rust": 0.6, "soot": 0.25, "wood": 0.8})
        Hp = SL["steel"]["disp"] * AMP["steel"]
        for k_, m_ in (("bare", M["wear"]), ("rust", M["rust"]), ("soot", so)): Hp = Hp * (1 - m_) + SL[k_]["disp"] * AMP[k_] * m_
        if "wood" in SL: Hp = np.where(wood, SL["wood"]["disp"] * AMP["wood"], Hp)
        inner_ = cover.copy()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)): inner_ &= np.roll(cover, (dy, dx), (0, 1)) & (np.roll(part, (dy, dx), (0, 1)) == part)
        pxmm_ = 1000.0 / (480.0 * N / 1024); gy_, gx_ = np.gradient(Hp * st.get("relief", 1.0)); gx_ *= inner_ / pxmm_; gy_ *= inner_ / pxmm_
        v_ = nrm * 2 - 1; v_[..., 0] -= gx_; v_[..., 1] -= gy_; v_ /= np.maximum(np.linalg.norm(v_, axis=-1, keepdims=True), 1e-4); nr = (v_ + 1) / 2
    rough_dead = np.clip(rough * 0.9 + 0.08, 0.3, 0.97)
    pf = f"{PFX}_{pname}"; stat = {}
    for k, V in STEPS.items():
        g = compose(V); write(pf, f"albedo{k}", g, True); stat[k] = round(float(lum(g)[cover].mean()), 4)
    write(pf, "albedoDead", compose(STEPS["B"], dead=True), True)
    write(pf, "rough", rough); write(pf, "roughDead", rough_dead); write(pf, "metal", met); write(pf, "normal", nr)
    return stat, {k: round(float(M[k][cover].mean()), 4) for k in LAYERS}
# ---- glow map for the ring (as grade16; same for every preset)
gcol = None
if "ring" in INFO and FB:
    RG = INFO["ring"]; rc = np.array(RG["c"], np.float32); rax = np.array(RG["axis"], np.float32)
    dv = pos - rc; along = dv @ rax; pr = dv - along[..., None] * rax; rr = np.linalg.norm(pr, axis=-1)
    upv = np.array([0, 0, 1], np.float32); upv = upv - rax * (upv @ rax); upv /= np.linalg.norm(upv); rt = np.cross(rax, upv)
    ang = np.degrees(np.arctan2(pr @ upv, pr @ rt)) % 360
    ring = door & (rr > RG["r_in"] - 0.004) & (rr < RG["r_out"] + 0.004)
    tr = np.clip((rr - RG["r_in"]) / (RG["r_out"] - RG["r_in"]), 0, 1)
    seg = np.floor(((ang + 3) % 360) / 15).astype(int); segv = np.random.default_rng(7).uniform(0.5, 1.0, 24)[seg % 24]
    low = 0.5 - 0.5 * np.sin(np.radians(ang))
    hf = np.clip((1 - 0.7 * tr) * (0.7 + 0.3 * low) * segv * (0.75 + 0.35 * fbm(pos, 120.0, 61)), 0, 1)
    RED, ORG = np.array([0.40, 0.012, 0.002], np.float32), np.array([1.0, 0.20, 0.025], np.float32)
    gcol = np.where(ring[..., None], (RED + (ORG - RED) * (hf ** 1.4)[..., None]) * (0.3 + 0.7 * hf)[..., None], 0.0)
    gim = Image.fromarray((np.flipud(lin2srgb(dilate(gcol.astype(np.float32), ring, 6))) * 255 + 0.5).astype(np.uint8))
for nme, m in MASKS.items():
    Image.fromarray((np.flipud(np.clip(m, 0, 1)) * 255).astype(np.uint8)).resize((512, 512), Image.BOX).save(f"{T}/mask_{nme}_512.png")
INFOUT = {"layers": LAYERS, "pbr": PB, "presets": {}, "mask_cover_at_1": {k: round(float(MASKS[k][cover].mean()), 4) for k in LAYERS}}
for p in PRESETS:
    st, cov = run(p, ALLP[p])
    if gcol is not None:
        for res in (1024, 128): gim.resize((res, res), Image.BOX).save(f"{T}/{PFX}_{p}_glow_{res}.png")
    INFOUT["presets"][p] = {"strengths": ALLP[p], "mean_linear_albedo": st, "cover": cov}; print("PRESET", p, st)
json.dump(INFOUT, open(f"{T}/{PFX}_proc_info.json", "w"), indent=1)
