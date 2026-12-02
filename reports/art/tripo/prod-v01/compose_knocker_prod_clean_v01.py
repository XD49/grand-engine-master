"""Knocker A production v01, clean-up check: 4 s1 views beside the 1.8 m Master + the 1024 PS2 atlas + stats.
Run: python reports/art/tripo/prod-v01/compose_knocker_prod_clean_v01.py  (Pillow only, no GPU)
Reads renders/KnA_prod_clean_v01r_*.png, T_KnockerA_prod_v01.png, stats_prod_clean_v01.json.
Writes art-knocker-a-prod-clean-v01.png (refuses to overwrite).
"""
import os, sys, json
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "art-knocker-a-prod-clean-v01.png")
if os.path.exists(OUT): sys.exit("exists: bump the version " + OUT)
st = json.load(open(os.path.join(HERE, "stats_prod_clean_v01.json")))
F = "C:/Windows/Fonts/"
title = ImageFont.truetype(F + "arialbd.ttf", 32); sub = ImageFont.truetype(F + "arial.ttf", 18)
lab = ImageFont.truetype(F + "arialbd.ttf", 20); body = ImageFont.truetype(F + "arial.ttf", 18)
BG, ORA, TXT, DIM, FRAME = (34, 34, 34), (240, 164, 64), (230, 230, 230), (160, 160, 160), (80, 80, 80)
T = 520; PAD = 40; GAP = 14
VIEWS = [("front", "Front"), ("side", "Left side (claw side)"), ("back", "Back"), ("threeq", "3/4 front, hammer side")]
W = PAD * 2 + 4 * T + 3 * GAP
im = Image.new("RGB", (W, 1500), BG); d = ImageDraw.Draw(im)
d.text((PAD, 26), "Knocker A production v01, step 1 clean-up: the director's Tripo Studio model, cleaned by hand in Blender (no credits)", font=title, fill=ORA)
d.text((PAD, 72), "Same s1 cameras and light as the compare sheets, Master 1.8 m. Scaled to 5.3 m (s1 v02 size), feet at the origin. "
       "Repainted to a 16-colour palette, 1024 atlas, point filtered. Eevee.", font=sub, fill=DIM)
y = 128
for i, (k, cap) in enumerate(VIEWS):
    x = PAD + i * (T + GAP)
    d.text((x, y - 26 + 20), cap, font=lab, fill=ORA)
for i, (k, cap) in enumerate(VIEWS):
    x = PAD + i * (T + GAP)
    im.paste(Image.open(os.path.join(HERE, "renders", "KnA_prod_clean_v01r_%s.png" % k)).convert("RGB").resize((T, T), Image.LANCZOS), (x, y + 22))
    d.rectangle((x - 1, y + 21, x + T, y + 22 + T), outline=FRAME)
y += T + 50
A = 420
im.paste(Image.open(os.path.join(HERE, "T_KnockerA_prod_v01.png")).convert("RGB").resize((A, A), Image.NEAREST), (PAD, y + 30))
d.text((PAD, y), "PS2 atlas 1024 (shown at 420)", font=lab, fill=ORA)
lg = st["log"]; f = lambda n: format(n, ",")
lines = [
    "Triangles: %s -> %s (budget about 5k); verts %s" % (f(st["raw_tris"]), f(st["tris"]), f(st["verts"])),
    "Parts kept: %d of %d (one vertex group each; hammer column, bracket, head, claw stay their own parts)" % (st["parts"], lg["parts_in"]),
    "Dropped: %d parts and %d loose bits under 10 cm; welded %s duplicate verts inside parts (never across)" % (lg["parts_dropped"], lg["bits_dropped"], f(lg["welded_verts"])),
    "Holes: %d small holes filled of %d open loops; open edges 1,290 -> %d, non-manifold 1,332 -> %d" % (lg["holes_filled"], lg["holes_found"], st["open_edges"], st["non_manifold"]),
    "Normals recalculated per part, smooth by angle 35 deg; one shared decimate ratio %.2f (UV seams kept)" % lg["decimate_ratio"],
    "Size %.2f x %.2f x %.2f m (W x D x H); feet at the origin" % tuple(st["size_m"]),
    "Facing: front = Blender -Y (project rule, as make_creatures_s0.py). FBX -Z fwd / Y up -> Unity +Z forward",
    "Texture: %dx%d, UV fill %.2f -> %.0f px/m (stage 1 target 64); 16 colours, Closest filter" % (st["texture"][0], st["texture"][1], st["uv_fill"], st["texel_px_per_m"]),
    "Palette: no albedo under #404040 (hood dark lifted #2A1A1A -> #4A2622); slit #FF3B2E emissive by mask",
    "Script run 0.16 min + re-render; about 0.4 h of work for step 1",
]
ly = y + 30
for ln in lines: d.text((PAD + A + 30, ly), ln, font=body, fill=TXT); ly += 30
ly += 10
d.text((PAD + A + 30, ly), "Known left: 228 tiny parts (rivets, spikes, chain links) to group under bones; 335 open edges on thin plates (single-sided);", font=body, fill=DIM); ly += 28
d.text((PAD + A + 30, ly), "back reads darker (hide_dark covers most texels); a few stray slit-red texels on the hammer head.", font=body, fill=DIM)
y = max(y + 30 + A, ly) + 40
d.text((PAD, y), "Scripts: reports/art/tripo/prod-v01/knocker_prod_cleanup_v01.py, knocker_prod_render4_v01.py, compose_knocker_prod_clean_v01.py", font=sub, fill=DIM)
im = im.crop((0, 0, W, y + 44)); im.save(OUT); print("WROTE", OUT, im.size)
