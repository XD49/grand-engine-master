"""GM review round 1 (2026-12-04): smash + punch APPROVED, walk NOT approved -> mark the walk as "no usable result" on the sheets.
Run (ComfyUI venv python, Pillow): python mark_gm_round1_v03.py
Reads compare_v03/compare_contact_v03.png and compare_walk_v03s.gif. Writes new files (refuses to overwrite):
  compare_v03/compare_contact_v03_gm1.png  Wan 14B smash/punch rows tagged APPROVED pick (GM r1), other smash/punch rows 'test only', walk rows crossed and tagged NO USABLE RESULT
  compare_v03/compare_walk_v03s_gm1.gif    the walk GIF with a NO USABLE RESULT banner on every frame
"""
import os, sys
from PIL import Image, ImageDraw, ImageFont, ImageSequence
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), "compare_v03")
SHEET, GIF = os.path.join(D, "compare_contact_v03_gm1.png"), os.path.join(D, "compare_walk_v03s_gm1.gif")
for p in (SHEET, GIF):
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=22); FS = ImageFont.load_default(size=14)
except TypeError: F = FS = ImageFont.load_default()
NO = "WALK: NO USABLE RESULT (GM r1) - every model turns to / walks at the camera"
im = Image.open(os.path.join(D, "compare_contact_v03.png")).convert("RGB"); dr = ImageDraw.Draw(im, "RGBA"); T = 150
for r in range(im.height // T):
    y = r * T
    if r >= 6:   # rows 6-8 are the walk clips (rows: smash x3, punch x3, walk x3)
        dr.rectangle((0, y, im.width, y + T), fill=(120, 20, 20, 110))
        dr.line((0, y, im.width, y + T), fill=(230, 60, 60, 220), width=4); dr.line((0, y + T, im.width, y), fill=(230, 60, 60, 220), width=4)
    else:
        pick = r in (1, 4)   # Wan 2.2 14B rows: the model GM agreed is the pick
        tag, col = ("APPROVED: Wan 14B pick (GM r1)", (20, 90, 40, 230)) if pick else ("test only, not the pick", (60, 60, 66, 220))
        dr.rectangle((im.width - 230, y + T - 22, im.width, y + T), fill=col); dr.text((im.width - 224, y + T - 19), tag, fill=(235, 245, 235), font=FS)
dr.rectangle((0, 6 * T + T // 2 - 18, im.width, 6 * T + T // 2 + 18), fill=(15, 15, 18, 235)); dr.text((12, 6 * T + T // 2 - 13), NO, fill=(255, 120, 110), font=F)
im.save(SHEET); print("WROTE", SHEET)
g = Image.open(os.path.join(D, "compare_walk_v03s.gif")); fr, du = [], []
for f in ImageSequence.Iterator(g):
    c = f.convert("RGB"); d = ImageDraw.Draw(c); h = c.height
    d.rectangle((0, h - 26, c.width, h), fill=(15, 15, 18)); d.text((8, h - 22), "NO USABLE RESULT (GM r1): walk not approved", fill=(255, 120, 110), font=FS)
    fr.append(c); du.append(f.info.get("duration", 80))
fr[0].save(GIF, save_all=True, append_images=fr[1:], duration=du, loop=0); print("WROTE", GIF)
