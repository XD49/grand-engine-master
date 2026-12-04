"""Knocker A compare sheet v01: Blender s1 v02 / Meshy multi-view v02 / Tripo Test A, plus a 4th row with the Tripo
segmentation in part colours. Same four cameras, same lights, the Master 1.8 m. Style of reports/art/meshy/compose_knocker_a_meshy_vs_s1_v02.py.
Run: python reports/art/tripo/compose_knocker_a_tripo_vs_meshy_v01.py   (Pillow only, no GPU)
Reads renders/KnA_tripo_A_p1_v01_*.png, renders/KnA_tripo_A_p1_v01_seg_parts_*.png, their stats, notes_knocker_a_tripo_A_v01.json,
and the Meshy mv_v02 renders/stats. Writes art-knocker-a-tripo-vs-meshy-v01.png (refuses to overwrite).
"""
import os, sys, json
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
MDIR = os.path.join(HERE, "..", "meshy", "renders")
S1 = os.path.join(ROOT, "ArtSource", "Creatures", "Knocker", "renders", "s1A_v02", "KnA_s1_%s_v02.png")
MV = os.path.join(MDIR, "KnA_meshy_mv_v02_%s.png")
TA = os.path.join(HERE, "renders", "KnA_tripo_A_p1_v01_%s.png")
TP = os.path.join(HERE, "renders", "KnA_tripo_A_p1_v01_seg_parts_%s.png")
OUT = os.path.join(HERE, "art-knocker-a-tripo-vs-meshy-v01.png")
if os.path.exists(OUT): sys.exit("exists: bump the version " + OUT)
smv = json.load(open(os.path.join(MDIR, "stats_mv_v02.json")))
sta = json.load(open(os.path.join(HERE, "renders", "stats_A_p1_v01.json")))
stp = json.load(open(os.path.join(HERE, "renders", "stats_A_p1_v01_seg_parts.json")))
nm = json.load(open(os.path.join(HERE, "..", "meshy", "notes_knocker_a_meshy_mv_v02.json"), encoding="utf-8"))
nt = json.load(open(os.path.join(HERE, "notes_knocker_a_tripo_A_v01.json"), encoding="utf-8"))

F = "C:/Windows/Fonts/"
title = ImageFont.truetype(F + "arialbd.ttf", 34); sub = ImageFont.truetype(F + "arial.ttf", 18)
lab = ImageFont.truetype(F + "arialbd.ttf", 20); body = ImageFont.truetype(F + "arial.ttf", 19); bodyb = ImageFont.truetype(F + "arialbd.ttf", 19)
BG, ORA, TXT, DIM, FRAME = (34, 34, 34), (240, 164, 64), (230, 230, 230), (160, 160, 160), (80, 80, 80)
T = 520; PAD = 40; GAP = 14; LABW = 170
VIEWS = [("front", "Front"), ("side", "Left side (claw side)"), ("back", "Back (the weak side)"), ("threeq", "3/4 front, hammer side")]
W = PAD * 2 + LABW + 4 * T + 3 * GAP
im = Image.new("RGB", (W, 4200), BG); d = ImageDraw.Draw(im)
d.text((PAD, 28), "Knocker A: our Blender s1, Meshy multi-view and Tripo (concept art). Same cameras, same lights, the Master 1.8 m", font=title, fill=ORA)
d.text((PAD, 76), "Rows 2-4 scaled to 5.0 m, origin at the feet, recoloured to our palette. Row 4: the Tripo segmentation, one flat colour per big part, "
       "grey = small bits. Eevee + ray tracing, ortho, one light: the slit #FF3B2E.", font=sub, fill=DIM)
fmt = lambda n: format(n, ",")
y = 130
for r, (src, name, note) in enumerate([
        (S1, "Blender s1 v02", "4,192 tris\n5.3 m"),
        (MV, nm["row_label"], "%s tris\n5.0 m" % fmt(smv["tris"])),
        (TA, nt["row_label"], "%s tris\n5.0 m to the\nraised hammer" % fmt(sta["tris"])),
        (TP, nt["parts_row"], "%d parts\n%d big" % (stp["glb_parts"], stp["glb_big_parts_150t"]))]):
    d.multiline_text((PAD, y + T // 2 - 80), name, font=lab, fill=ORA, spacing=4)
    d.multiline_text((PAD, y + T // 2 + 10), note, font=body, fill=TXT, spacing=6)
    for i, (k, cap) in enumerate(VIEWS):
        x = PAD + LABW + i * (T + GAP)
        im.paste(Image.open(src % k).convert("RGB").resize((T, T), Image.LANCZOS), (x, y))
        d.rectangle((x - 1, y - 1, x + T, y + T), outline=FRAME)
        if r == 0: d.text((x, y - 26), cap, font=lab, fill=ORA)
    y += T + 30
y += 10
d.text((PAD, y), "Side by side", font=lab, fill=ORA); y += 34
pl = lambda n: "%d piece%s" % (n, "" if n == 1 else "s")
rows = [
    ("", "Blender s1 v02", "Meshy multi-view v02", "Tripo A (P1, 4,000 faces)"),
    ("Triangles", "4,192", "%s (remeshed to 4,000)" % fmt(smv["tris"]), "%s (face limit 4,000)" % fmt(sta["tris"])),
    ("Height", "5.3 m to the spikes", "5.0 m (scaled)", "5.0 m to the raised hammer (scaled)"),
    ("Time / cost", "a script session by hand", nm["credits"], nt["credits"]),
    ("Parts", "named parts (hammer, claw, plate...)",
     "one mesh: %s after welding; %d tiny floaters" % (pl(smv["welded_parts"]), smv["welded_small_parts_under_20v"]),
     "%s after welding; %d tiny floaters; seg: %d parts" % (pl(sta["welded_parts"]), sta["welded_small_parts_under_20v"], stp["glb_parts"])),
    ("Holes", "none", "%d open edges after welding" % smv["welded_open_edges"], "%d open edges after welding" % sta["welded_open_edges"]),
    ("Hammer arm reads?", "yes, clear of the body (v02 fix)", nm["hammer"], nt["hammer"]),
    ("Back (weak side)", "open frame, pipes", nm["back"], nt["back"]),
    ("Colour", "flat palette + PS2 noise", nm["colour"], nt["colour"]),
    ("Ready to rig?", "yes, parts are split", nm["rig"], nt["rig"]),
]
cx = [PAD, PAD + 230, PAD + 230 + 440, PAD + 230 + 440 + 640]
for i, row in enumerate(rows):
    for j, cell in enumerate(row):
        d.text((cx[j], y), cell, font=bodyb if (i == 0 or j == 0) else body, fill=ORA if i == 0 else (TXT if j else DIM))
    y += 32
y += 20
d.text((PAD, y), "Reading", font=lab, fill=ORA); y += 34
for line in nt["reading"]:
    d.text((PAD, y), line, font=body, fill=TXT); y += 30
y += 24
d.text((PAD, y), "Scripts: reports/art/tripo/run_tripo_knocker_v01.py (Tripo jobs), make_knocker_a_tripo_compare_v01.py (Blender), "
       "compose_knocker_a_tripo_vs_meshy_v01.py. Input: reports/art/tripo/input/. Not in GrandEngine/Assets.", font=sub, fill=DIM)
im = im.crop((0, 0, W, y + 50)); im.save(OUT); print("WROTE", OUT, im.size)
