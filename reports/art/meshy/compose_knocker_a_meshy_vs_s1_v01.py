"""Comparison sheet: Knocker A, Meshy (job 2, front view) vs Blender s1 v02. Same four cameras, same lights, the Master 1.8 m.
Run: python reports/art/meshy/compose_knocker_a_meshy_vs_s1_v01.py   (Pillow only, no GPU)
"""
import os, json
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
S1 = os.path.join(ROOT, "ArtSource", "Creatures", "Knocker", "renders", "s1A_v02", "KnA_s1_%s_v02.png")
MY = os.path.join(HERE, "renders", "KnA_meshy_%s_v01.png")
OUT = os.path.join(HERE, "art-knocker-a-meshy-vs-s1-v01.png")
st = json.load(open(os.path.join(HERE, "renders", "stats.json")))

F = "C:/Windows/Fonts/"
title = ImageFont.truetype(F + "arialbd.ttf", 34); sub = ImageFont.truetype(F + "arial.ttf", 18)
lab = ImageFont.truetype(F + "arialbd.ttf", 20); body = ImageFont.truetype(F + "arial.ttf", 19); bodyb = ImageFont.truetype(F + "arialbd.ttf", 19)
BG, ORA, TXT, DIM, FRAME = (34, 34, 34), (240, 164, 64), (230, 230, 230), (160, 160, 160), (80, 80, 80)

T = 520; PAD = 40; GAP = 14; LABW = 150
VIEWS = [("front", "Front"), ("side", "Left side (claw side)"), ("back", "Back (the weak side)"), ("threeq", "3/4 front, hammer side")]
W = PAD * 2 + LABW + 4 * T + 3 * GAP
H = 2600
im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
d.text((PAD, 28), "Knocker A: Meshy vs our Blender s1 (v01). Same cameras, same lights, the Master 1.8 m beside it", font=title, fill=ORA)
d.text((PAD, 76), "Top: Blender s1 v02 (hand-built by script). Bottom: Meshy image-to-3D from the refined sheet's front view, scaled to 5.0 m, "
       "origin at the feet, recoloured to our palette. Eevee + ray tracing, ortho, one light only: the slit #FF3B2E.", font=sub, fill=DIM)

y = 130
for r, (src, name, note) in enumerate([(S1, "Blender s1 v02", "4,192 tris\n5.3 m"), (MY, "Meshy job 2", "%s tris\n5.0 m" % format(st["tris"], ","))]):
    d.text((PAD, y + T // 2 - 40), name, font=lab, fill=ORA)
    d.multiline_text((PAD, y + T // 2 - 8), note, font=body, fill=TXT, spacing=6)
    for i, (k, cap) in enumerate(VIEWS):
        x = PAD + LABW + i * (T + GAP)
        im.paste(Image.open(src % k).convert("RGB").resize((T, T), Image.LANCZOS), (x, y))
        d.rectangle((x - 1, y - 1, x + T, y + T), outline=FRAME)
        if r == 0: d.text((x, y - 26), cap, font=lab, fill=ORA)
    y += T + 30

# numbers table
y += 10
d.text((PAD, y), "Side by side", font=lab, fill=ORA); y += 34
rows = [
    ("", "Blender s1 v02", "Meshy job 2"),
    ("Triangles", "4,192", "%s (target was 4,000)" % format(st["tris"], ",")),
    ("Height", "5.3 m to the spikes", "5.0 m (scaled; the task asked for 5 m)"),
    ("Time to first model", "a script session by hand", "about 3 minutes, 15 credits"),
    ("Parts", "named parts (hammer, claw, plate...)", "one mesh: %d pieces after welding; %d are tiny floaters (chain links, rods)" % (st["welded_parts"], st["welded_small_parts_under_20v"])),
    ("Holes", "none", "%d open edges after welding (small gaps at the floaters)" % st["welded_open_edges"]),
    ("Hammer arm reads?", "yes, clear of the body (v02 fix)", "yes: shaft + spiked block on the ground; sits close to the body, as on the sheet"),
    ("Back (weak side)", "open frame, pipes: reads as weak", "closed body under the sack: the open frame is missing"),
    ("Colour", "flat palette + PS2 noise", "palette from Meshy's 2K painted texture: patchy, lower body too dark"),
    ("Ready to rig?", "yes, parts are split", "no: the hammer arm must be cut out and the floaters cleaned in Blender"),
]
cx = [PAD, PAD + 330, PAD + 330 + 560]
for i, row in enumerate(rows):
    f = bodyb if i == 0 else body
    for j, cell in enumerate(row):
        d.text((cx[j], y), cell, font=bodyb if j == 0 else f, fill=ORA if i == 0 else (TXT if j else DIM))
    y += 32
y += 20
d.text((PAD, y), "Reading", font=lab, fill=ORA); y += 34
for line in [
    "- Shape: Meshy is closer to the concept (round hood, sack, junk, chains, claw) at the same triangle count. s1 is blockier but tidy.",
    "- Clean: Meshy needs a Blender pass: weld, delete the small floaters, cut the hammer arm off for the swing, repaint for the PS2 pass.",
    "- Gameplay gap: Meshy guessed the back from the front picture, so the weak open-frame back is not there. Model or fix that part in Blender.",
    "- Cost: 2 Meshy jobs, 30 credits for this test (1 more refused by Meshy's filter, not charged). 3 jobs kept in reserve.",
]:
    d.text((PAD, y), line, font=body, fill=TXT); y += 30
y += 24
d.text((PAD, y), "Scripts: reports/art/meshy/make_knocker_a_meshy_compare_v01.py (Blender), compose_knocker_a_meshy_vs_s1_v01.py. "
       "Meshy model: reports/art/meshy/job2-front/. Not in GrandEngine/Assets.", font=sub, fill=DIM)
im = im.crop((0, 0, W, y + 50)); im.save(OUT); print("WROTE", OUT, im.size)
