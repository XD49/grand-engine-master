"""v02 comparison sheet: Knocker A, three rows: Blender s1 v02, Meshy job 2 (one front view), Meshy multi-view (Codex 3/4-view set).
Same four cameras, same lights, the Master 1.8 m. Built on compose_knocker_a_meshy_vs_s1_v01.py.
Run: python reports/art/meshy/compose_knocker_a_meshy_vs_s1_v02.py <mv_tag> [notes.json]   (Pillow only, no GPU)
  reads renders/KnA_meshy_<mv_tag>_{view}.png + renders/stats_<mv_tag>.json (written by make_knocker_a_meshy_compare_v02.py).
  notes.json (optional): {"label", "credits", "hammer", "back", "colour", "rig", "reading": [lines]} for the hand-checked cells;
  missing cells print "(to check)". If the multi-view renders are missing, the row shows "pending".
Writes art-knocker-a-meshy-vs-s1-v02.png (refuses to overwrite).
"""
import os, sys, json
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
S1 = os.path.join(ROOT, "ArtSource", "Creatures", "Knocker", "renders", "s1A_v02", "KnA_s1_%s_v02.png")
MY = os.path.join(HERE, "renders", "KnA_meshy_%s_v01.png")
OUT = os.path.join(HERE, "art-knocker-a-meshy-vs-s1-v02.png")
if os.path.exists(OUT): sys.exit("exists: bump the version " + OUT)
TAG = sys.argv[1] if len(sys.argv) > 1 else "mv_v01"
MV = os.path.join(HERE, "renders", "KnA_meshy_" + TAG + "_%s.png")
st = json.load(open(os.path.join(HERE, "renders", "stats.json")))
p2 = os.path.join(HERE, "renders", "stats_%s.json" % TAG)
st2 = json.load(open(p2)) if os.path.exists(p2) else None
nt = json.load(open(sys.argv[2], encoding="utf-8")) if len(sys.argv) > 2 else {}
TC = "(to check)"
MVLAB = nt.get("label", "Meshy multi-view")

F = "C:/Windows/Fonts/"
title = ImageFont.truetype(F + "arialbd.ttf", 34); sub = ImageFont.truetype(F + "arial.ttf", 18)
lab = ImageFont.truetype(F + "arialbd.ttf", 20); body = ImageFont.truetype(F + "arial.ttf", 19); bodyb = ImageFont.truetype(F + "arialbd.ttf", 19)
BG, ORA, TXT, DIM, FRAME = (34, 34, 34), (240, 164, 64), (230, 230, 230), (160, 160, 160), (80, 80, 80)

T = 520; PAD = 40; GAP = 14; LABW = 170
VIEWS = [("front", "Front"), ("side", "Left side (claw side)"), ("back", "Back (the weak side)"), ("threeq", "3/4 front, hammer side")]
W = PAD * 2 + LABW + 4 * T + 3 * GAP
im = Image.new("RGB", (W, 3400), BG); d = ImageDraw.Draw(im)
d.text((PAD, 28), "Knocker A: Meshy one view, Meshy multi-view and our Blender s1 (v02). Same cameras, same lights, the Master 1.8 m", font=title, fill=ORA)
d.text((PAD, 76), "Top: Blender s1 v02 (by script). Middle: Meshy from the refined sheet's front view. Bottom: Meshy from the new multi-view set. "
       "Meshy rows scaled to 5.0 m, origin at the feet, recoloured to our palette. Eevee + ray tracing, ortho, one light: the slit #FF3B2E.", font=sub, fill=DIM)

fmt = lambda n: format(n, ",")
mv_note = ("%s tris\n5.0 m" % fmt(st2["tris"])) if st2 else "pending"
y = 130
for r, (src, name, note) in enumerate([(S1, "Blender s1 v02", "4,192 tris\n5.3 m"),
                                       (MY, "Meshy job 2\n(one view)", "%s tris\n5.0 m" % fmt(st["tris"])),
                                       (MV, nt.get("row_label", MVLAB.replace(" multi", "\nmulti")), mv_note)]):
    d.multiline_text((PAD, y + T // 2 - 60), name, font=lab, fill=ORA, spacing=4)
    d.multiline_text((PAD, y + T // 2 + 2), note, font=body, fill=TXT, spacing=6)
    for i, (k, cap) in enumerate(VIEWS):
        x = PAD + LABW + i * (T + GAP)
        if os.path.exists(src % k):
            im.paste(Image.open(src % k).convert("RGB").resize((T, T), Image.LANCZOS), (x, y))
        else:
            d.text((x + T // 2 - 40, y + T // 2 - 10), "pending", font=lab, fill=DIM)
        d.rectangle((x - 1, y - 1, x + T, y + T), outline=FRAME)
        if r == 0: d.text((x, y - 26), cap, font=lab, fill=ORA)
    y += T + 30

y += 10
d.text((PAD, y), "Side by side", font=lab, fill=ORA); y += 34
if st2:
    mv_tris = "%s (target was 4,000)" % fmt(st2["tris"])
    np2 = st2["welded_parts"]
    mv_parts = "one mesh: %d piece%s after welding; %d tiny floaters" % (np2, "" if np2 == 1 else "s", st2["welded_small_parts_under_20v"])
    mv_holes = "%d open edges after welding" % st2["welded_open_edges"]
else:
    mv_tris = mv_parts = mv_holes = "pending"
rows = [
    ("", "Blender s1 v02", "Meshy job 2 (one view)", MVLAB),
    ("Triangles", "4,192", "%s (target was 4,000)" % fmt(st["tris"]), mv_tris),
    ("Height", "5.3 m to the spikes", "5.0 m (scaled)", "5.0 m (scaled)"),
    ("Time / cost", "a script session by hand", "about 3 minutes, 15 credits", nt.get("credits", TC)),
    ("Parts", "named parts (hammer, claw, plate...)", "one mesh: %d pieces after welding; %d tiny floaters" % (st["welded_parts"], st["welded_small_parts_under_20v"]), mv_parts),
    ("Holes", "none", "%d open edges after welding" % st["welded_open_edges"], mv_holes),
    ("Hammer arm reads?", "yes, clear of the body (v02 fix)", "yes, but close to the body", nt.get("hammer", TC)),
    ("Back (weak side)", "open frame, pipes", "closed body: open frame missing", nt.get("back", TC)),
    ("Colour", "flat palette + PS2 noise", "patchy, lower body too dark", nt.get("colour", TC)),
    ("Ready to rig?", "yes, parts are split", "no: cut the arm, clean floaters", nt.get("rig", TC)),
]
cx = [PAD, PAD + 250, PAD + 250 + 480, PAD + 250 + 480 + 640]
for i, row in enumerate(rows):
    for j, cell in enumerate(row):
        d.text((cx[j], y), cell, font=bodyb if (i == 0 or j == 0) else body, fill=ORA if i == 0 else (TXT if j else DIM))
    y += 32
y += 20
d.text((PAD, y), "Reading", font=lab, fill=ORA); y += 34
for line in nt.get("reading", ["- " + TC]):
    d.text((PAD, y), line, font=body, fill=TXT); y += 30
y += 24
d.text((PAD, y), "Scripts: reports/art/meshy/make_knocker_a_meshy_compare_v02.py (Blender), compose_knocker_a_meshy_vs_s1_v02.py. "
       "Multi-view input: reports/art/meshy/multiview/. Not in GrandEngine/Assets.", font=sub, fill=DIM)
im = im.crop((0, 0, W, y + 50)); im.save(OUT); print("WROTE", OUT, im.size)
