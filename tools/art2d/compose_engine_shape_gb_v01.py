# Art, 2026-12-03 (JOB 4 step 1): the 4-view sheet for the engine shape grey box v01.
# Run after tools/blender/make_art_engine_shape_gb_v03.py (renders v03; v01-v02 had a bug that dropped the rods):  python tools/art2d/compose_engine_shape_gb_v01.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Engine shape grey box v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
VIEWS = [("thirdp", "THIRD PERSON (the main view, locked 12-03): eye height, 2 players"), ("front", "FRONT (south face)"), ("side", "SIDE (west face, the Drive End; every face is the same, L02)"),
         ("threeq", "3/4 (from the south-west)"), ("top", "TOP (north up)")]
TW, TH, PAD, HEAD, FOOT = 1120, 800, 24, 150, 0
W, H = 3 * TW + 4 * PAD, HEAD + 2 * (TH + 44) + 3 * PAD
sheet = Image.new("RGB", (W, H), (32, 32, 34)); d = ImageDraw.Draw(sheet)
d.text((PAD, 22), "ENGINE SHAPE GREY BOX v01   (JOB 4, step 1: for the director's sign-off before silhouettes)", font=F(44, True), fill=(242, 178, 38))
d.text((PAD, 82), "Blender grey box, workbench render. Outline v13 + LD grey box v08 (4 faces) + GM cylinder crest (locked) + Art's proposals. "
       "Yellow figure = the Master, 1.8 m. Art, 2026-12-03.", font=F(26), fill=(225, 225, 225))
for i, (v, label) in enumerate(VIEWS):
    x = PAD + (i % 3) * (TW + PAD); y = HEAD + PAD + (i // 3) * (TH + 44 + PAD)
    d.text((x, y), label, font=F(30, True), fill=(240, 240, 240))
    sheet.paste(Image.open(os.path.join(RD, "ART_EngineShapeGB_%s_v03.png" % v)).convert("RGB").resize((TW, TH)), (x, y + 44))
x0 = PAD + 2 * (TW + PAD); y = HEAD + PAD + TH + 44 + PAD + 10
for col, name in (((153, 153, 156), "grey = locked (outline, trays, shelf, stairs, Pulpit, flywheel, Casting Wheel)"),
                  ((199, 186, 163), "warm grey = new: cylinder crest (locked numbers) + Art's proposals"),
                  ((140, 161, 189), "blue-grey = DRAFT (crown D3, corner towers, exhaust)")):
    d.rectangle((x0, y + 6, x0 + 30, y + 36), fill=col); d.text((x0 + 44, y + 4), name, font=F(22), fill=(230, 230, 230)); y += 46
notes = ["1  PISTON SHAFTS (Art's proposal): a tail rod per piston\n   up through the head, crossheads in a guide rail at ~17 m.\n   Shown at 1-3-4-2 (1 and 4 up). They move in play, so a\n   running face reads from eye height on the ground.",
         "2  PYRAMID TOP (Art's proposal): two more 2.2 m steps\n   between the arms, to 13.2 m, a dark beam mouth on top.",
         "3  Cylinders 4 per face, heads 13.05 m (GM crest A, L11).\n   Drive End crank exit (L28) not drawn: must clear the Pulpit.",
         "4  Third person (main view): from the ground by the shelf\n   the crest shows only above the steps (rails, rods, towers).\n   Front and west match: the 4 faces are mirrored."]
for n in notes: d.multiline_text((x0, y + 6), n, font=F(22), fill=(215, 215, 215), spacing=4); y += 30 * (n.count(chr(10)) + 1)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
