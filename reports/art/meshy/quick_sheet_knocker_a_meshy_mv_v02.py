"""Quick CPU-only look at the Meshy multi-view result (Knocker A, v02 views, remeshed to ~4,000 tris). No Blender, no GPU.
Reads the GLB by hand (numpy + Pillow), flat-shades each triangle with its texture colour at the triangle centre,
draws back to front in orthographic front / left side / back / 3/4 views. Faces the model front by the red eye slit.
Run: python reports/art/meshy/quick_sheet_knocker_a_meshy_mv_v02.py
Writes art-knocker-a-meshy-multiview-quick-v02.png (refuses to overwrite).
"""
import os, sys, json, struct, io, math
import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
JOB = os.path.join(HERE, "job3-multiview-v02")
GLB = os.path.join(JOB, "knocker_a_meshy_mv_v02_remesh4k.glb")
OUT = os.path.join(HERE, "art-knocker-a-meshy-multiview-quick-v02.png")
if os.path.exists(OUT): sys.exit("exists: " + OUT)

CT = {5120: np.int8, 5121: np.uint8, 5122: np.int16, 5123: np.uint16, 5125: np.uint32, 5126: np.float32}
NC = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4}


def load_glb(p):
    b = open(p, "rb").read()
    jl = struct.unpack_from("<I", b, 12)[0]
    js = json.loads(b[20:20 + jl]); bin_ = b[20 + jl + 8:]

    def acc(i):
        a = js["accessors"][i]; v = js["bufferViews"][a["bufferView"]]
        off = v.get("byteOffset", 0) + a.get("byteOffset", 0); n = NC[a["type"]]; dt = np.dtype(CT[a["componentType"]])
        stride = v.get("byteStride", 0)
        if stride and stride != n * dt.itemsize:
            raw = np.frombuffer(bin_, np.uint8, a["count"] * stride, off).reshape(a["count"], stride)
            return raw[:, :n * dt.itemsize].copy().view(dt).reshape(a["count"], n)
        return np.frombuffer(bin_, dt, a["count"] * n, off).reshape(a["count"], n)

    P, UV, IDX, TEX = [], [], [], None
    base = 0
    for m in js["meshes"]:
        for pr in m["primitives"]:
            pos = acc(pr["attributes"]["POSITION"]).astype(float); uv = acc(pr["attributes"]["TEXCOORD_0"]).astype(float)
            idx = acc(pr["indices"]).reshape(-1).astype(int) if "indices" in pr else np.arange(len(pos))
            P.append(pos); UV.append(uv); IDX.append(idx + base); base += len(pos)
            if TEX is None and "material" in pr:
                mat = js["materials"][pr["material"]]
                ti = mat.get("pbrMetallicRoughness", {}).get("baseColorTexture", {}).get("index")
                if ti is not None:
                    img = js["images"][js["textures"][ti]["source"]]; v = js["bufferViews"][img["bufferView"]]
                    o = v.get("byteOffset", 0); TEX = Image.open(io.BytesIO(bin_[o:o + v["byteLength"]])).convert("RGB")
    return np.vstack(P), np.vstack(UV), np.concatenate(IDX).reshape(-1, 3), TEX


P, UV, F, TEX = load_glb(GLB)
P = P[:, [0, 2, 1]] * np.array([1, -1, 1])          # glTF Y-up -> Z-up (x, -z, y), like the Blender importer
tex = np.asarray(TEX).astype(float) / 255.0; th, tw = tex.shape[:2]
cuv = UV[F].mean(axis=1)
col = tex[np.clip((cuv[:, 1] % 1) * th, 0, th - 1).astype(int), np.clip((cuv[:, 0] % 1) * tw, 0, tw - 1).astype(int)]
cen = P[F].mean(axis=1)
# face the model to +X using the red slit (bright red faces in the upper part), as in make_knocker_a_meshy_compare_v02.py
zmin, zmax = P[:, 2].min(), P[:, 2].max()
red = (col[:, 0] > 0.6) & (col[:, 1] < 0.25) & (col[:, 2] < 0.25) & (cen[:, 2] > zmin + 0.55 * (zmax - zmin))
mid = (P.min(0) + P.max(0)) / 2
d = cen[red].mean(0) - mid if red.any() else np.array([1.0, 0, 0])
rot = -round(math.degrees(math.atan2(d[1], d[0])) / 90) * 90
c, s = math.cos(math.radians(rot)), math.sin(math.radians(rot))
P = P @ np.array([[c, s, 0], [-s, c, 0], [0, 0, 1]])
P -= np.array([(P[:, 0].min() + P[:, 0].max()) / 2, (P[:, 1].min() + P[:, 1].max()) / 2, P[:, 2].min()])
P *= 5.0 / P[:, 2].max()                              # 5.0 m tall, feet at z = 0
TRIS = len(F)
print("tris", TRIS, "red faces", int(red.sum()), "rot", rot, "size", np.round(P.max(0) - P.min(0), 2))

V = P[F]; nrm = np.cross(V[:, 1] - V[:, 0], V[:, 2] - V[:, 0]); nrm /= np.linalg.norm(nrm, axis=1, keepdims=True) + 1e-9
L = np.array([0.6, 0.3, 0.75]); L /= np.linalg.norm(L)


def render(az_deg, S=760):
    """Orthographic view; camera at azimuth az (0 = in front on +X), looking at the model."""
    a = math.radians(az_deg); cd = np.array([math.cos(a), math.sin(a), 0.0])   # direction to camera
    right = np.array([-math.sin(a), math.cos(a), 0.0])                       # screen right (camera faces -cd, up +Z)
    Lr = np.array([L[0] * math.cos(a) - L[1] * math.sin(a), L[0] * math.sin(a) + L[1] * math.cos(a), L[2]])
    sx = V @ right; sy = V[:, :, 2]; depth = (V @ cd).mean(1)
    sc = S * 0.86 / 5.0; ox, oy = S / 2, S * 0.95
    im = Image.new("RGB", (S, S), (217, 217, 217)); dr = ImageDraw.Draw(im)
    for i in np.argsort(depth):
        n = nrm[i]; facing = n @ cd
        sh = 0.45 + 0.55 * abs(n @ Lr)
        cc = col[i] * (sh if facing > 0 else 0.35 * sh)
        if red[i]: cc = np.array([1.0, 0.23, 0.18])
        pts = [(ox + sx[i, k] * sc, oy - sy[i, k] * sc) for k in range(3)]
        dr.polygon(pts, fill=tuple(int(min(1, x) * 255) for x in cc))
    return im


VIEWS = [(0, "Front"), (90, "Left side (claw side)"), (180, "Back (the weak side)"), (-45, "3/4 front, hammer side")]
rs = [render(a) for a, _ in VIEWS]
FNT = "C:/Windows/Fonts/"
title = ImageFont.truetype(FNT + "arialbd.ttf", 32); sub = ImageFont.truetype(FNT + "arial.ttf", 18)
lab = ImageFont.truetype(FNT + "arialbd.ttf", 20); body = ImageFont.truetype(FNT + "arial.ttf", 19)
BG, ORA, TXT, DIM = (34, 34, 34), (240, 164, 64), (230, 230, 230), (160, 160, 160)
T = 500; PAD = 40; GAP = 14; LABW = 170
W = PAD * 2 + LABW + 4 * T + 3 * GAP
sheet = Image.new("RGB", (W, 1500), BG); dd = ImageDraw.Draw(sheet)
dd.text((PAD, 26), "Knocker A: Meshy multi-view result (v02 views), quick look. No Blender, no GPU", font=title, fill=ORA)
dd.text((PAD, 72), "Top: what went in (Codex v02 front, left side, back; the 3/4 stayed out). Bottom: the remeshed model, flat-shaded on the CPU "
        "with Meshy's own texture colours, orthographic, 5.0 m. Not the real render: that is the Blender pass, after a GPU window.", font=sub, fill=DIM)
y = 140
MV = os.path.join(HERE, "multiview", "codex_knocker_a_mv_%s_v02.png")
rows = [("Input views\n(Codex v02)", [MV % "front", MV % "side", MV % "back", None]),
        ("Meshy\nmulti-view\n+ remesh", rs)]
for r, (name, ims) in enumerate(rows):
    dd.multiline_text((PAD, y + T // 2 - 40), name, font=lab, fill=ORA, spacing=4)
    for i, src in enumerate(ims):
        x = PAD + LABW + i * (T + GAP)
        if r == 0: dd.text((x, y - 28), VIEWS[i][1], font=lab, fill=ORA)
        if src is None:
            dd.text((x + 150, y + T // 2 - 10), "(not sent)", font=lab, fill=DIM); continue
        im = Image.open(src).convert("RGB") if isinstance(src, str) else src
        sheet.paste(im.resize((T, T), Image.LANCZOS), (x, y))
    y += T + 30
for line in ["%s triangles after the remesh (target 4,000). The raw multi-view model was %s triangles." % (format(TRIS, ","), "2,295,772"),
             "Cost: 1 multi-image job (30 credits) + 1 remesh (5 credits) = 35 credits. Balance 2,518 -> 2,483. Not refused this time.",
             "Files: reports/art/meshy/job3-multiview-v02/ (GLBs and meta stay out of git). Script: quick_sheet_knocker_a_meshy_mv_v02.py."]:
    dd.text((PAD, y), line, font=body, fill=TXT); y += 30
sheet = sheet.crop((0, 0, W, y + 30)); sheet.save(OUT); print("WROTE", OUT, sheet.size)
