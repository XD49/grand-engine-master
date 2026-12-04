"""Knocker A compare sheet v03: Tripo C_smart and C_quad after the Blender clean-up (fix_knocker_a_tripo_v03.py).
Same four s1 cameras, same lights, the Master 1.8 m, same layout as compose_knocker_a_tripo_vs_meshy_v02.py.
Run: python reports/art/tripo/compose_knocker_a_tripo_C_fixed_v03.py   (Pillow only, no GPU)
Reads renders/KnA_tripo_C_mv_{smart,quad}_fix_v03_*.png, renders/stats_C_mv_*_fix_v03.json, notes_knocker_a_tripo_C_fix_v03.json.
Writes art-knocker-a-tripo-C-fixed-v03.png (refuses to overwrite).
"""
import os, sys, json
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "art-knocker-a-tripo-C-fixed-v03.png")
if os.path.exists(OUT): sys.exit("exists: bump the version " + OUT)
R = os.path.join(HERE, "renders")
CS = os.path.join(R, "KnA_tripo_C_mv_smart_fix_v03_%s.png"); CQ = os.path.join(R, "KnA_tripo_C_mv_quad_fix_v03_%s.png")
scs = json.load(open(os.path.join(R, "stats_C_mv_smart_fix_v03.json"))); scq = json.load(open(os.path.join(R, "stats_C_mv_quad_fix_v03.json")))
nc = json.load(open(os.path.join(HERE, "notes_knocker_a_tripo_C_fix_v03.json"), encoding="utf-8")); ns_, nq = nc["smart"], nc["quad"]

F = "C:/Windows/Fonts/"
title = ImageFont.truetype(F + "arialbd.ttf", 34); sub = ImageFont.truetype(F + "arial.ttf", 18)
lab = ImageFont.truetype(F + "arialbd.ttf", 20); body = ImageFont.truetype(F + "arial.ttf", 19)
fs = ImageFont.truetype(F + "arial.ttf", 17); fsb = ImageFont.truetype(F + "arialbd.ttf", 17)
BG, ORA, TXT, DIM, FRAME = (34, 34, 34), (240, 164, 64), (230, 230, 230), (160, 160, 160), (80, 80, 80)
T = 520; PAD = 40; GAP = 14; LABW = 190
VIEWS = [("front", "Front"), ("side", "Left side (claw side)"), ("back", "Back (the weak side)"), ("threeq", "3/4 front, hammer side")]
W = PAD * 2 + LABW + 4 * T + 3 * GAP
im = Image.new("RGB", (W, 3000), BG); d = ImageDraw.Draw(im)
d.text((PAD, 28), "Knocker A: Tripo C_smart and C_quad after the Blender clean-up (v03). Same cameras, lights, Master 1.8 m as v02", font=title, fill=ORA)
d.text((PAD, 76), "Scaled to 5.0 m, origin at the feet, recoloured to our palette. Weld, loose bits out, small holes filled, quad decimated to 5k tris, "
       "normals split at 35 deg. Eevee + ray tracing, ortho, one light: the slit #FF3B2E. No credits spent.", font=sub, fill=DIM)
fmt = lambda n: format(n, ",")
y = 130
for r, (src, n_, st) in enumerate([(CS, ns_, scs), (CQ, nq, scq)]):
    note = "%s tris\n%s\n5.0 m" % (fmt(st["tris"]), "%s quads" % fmt(st["face_kinds"]["quad"]) if st["face_kinds"]["quad"] else "all tris")
    d.multiline_text((PAD, y + T // 2 - 80), n_["row_label"], font=lab, fill=ORA, spacing=4)
    d.multiline_text((PAD, y + T // 2 + 10), note, font=body, fill=TXT, spacing=6)
    for i, (k, cap) in enumerate(VIEWS):
        x = PAD + LABW + i * (T + GAP)
        im.paste(Image.open(src % k).convert("RGB").resize((T, T), Image.LANCZOS), (x, y))
        d.rectangle((x - 1, y - 1, x + T, y + T), outline=FRAME)
        if r == 0: d.text((x, y - 26), cap, font=lab, fill=ORA)
    y += T + 30
y += 10
d.text((PAD, y), "Before (v02 raw) -> after (v03 fixed)", font=lab, fill=ORA); y += 34
b_s, a_s, b_q, a_q = ns_["before"], ns_["after"], nq["before"], nq["after"]
ar = lambda a, b: "%s -> %s" % (fmt(a), fmt(b))
rows = [
    ("", "Tripo C_smart", "Tripo C_quad"),
    ("Triangles", ar(b_s["tris"], scs["tris"]), ar(b_q["tris"], scq["tris"]) + "  (quads %s -> %s)" % (fmt(b_q["quads"]), fmt(scq["face_kinds"]["quad"]))),
    ("Pieces (welded)", ar(b_s["shells"], scs["welded_parts"]), ar(b_q["shells"], scq["welded_parts"]) + "  (small: %d -> %d)" % (b_q["floaters"], scq["welded_small_parts_under_20v"])),
    ("Open edges", ar(b_s["open_edges"], scs["welded_open_edges"]), ar(b_q["open_edges"], scq["welded_open_edges"])),
    ("Non-manifold edges", ar(b_s["non_manifold"], scs["welded_non_manifold"]), ar(b_q["non_manifold"], scq["welded_non_manifold"])),
    ("Clean-up time", ns_["hours"], nq["hours"]),
    ("Still lacks", ns_["lacks"][0].split(":")[0], nq["lacks"][0].split(":")[0]),
    ("", ns_["lacks"][1].split(":")[0], nq["lacks"][1].split(":")[0]),
    ("", ns_["lacks"][2].split(":")[0], nq["lacks"][2].split(":")[0]),
]
cx = [PAD, PAD + 230, PAD + 230 + 900]
for i, row in enumerate(rows):
    for j, cell in enumerate(row):
        d.text((cx[j], y), cell, font=fsb if (i == 0 or j == 0) else fs, fill=ORA if i == 0 else (TXT if j else DIM))
    y += 30
y += 20
d.text((PAD, y), "Reading", font=lab, fill=ORA); y += 34
for line in nc["reading"]:
    d.text((PAD, y), line, font=body, fill=TXT); y += 30
y += 24
d.text((PAD, y), "Scripts: reports/art/tripo/fix_knocker_a_tripo_v03.py (clean-up), make_knocker_a_tripo_compare_v02.py (renders), "
       "compose_knocker_a_tripo_C_fixed_v03.py. Notes: notes_knocker_a_tripo_C_fix_v03.json. Not in GrandEngine/Assets.", font=sub, fill=DIM)
im = im.crop((0, 0, W, y + 50)); im.save(OUT); print("WROTE", OUT, im.size)
