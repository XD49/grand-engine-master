# Art, 2026-12-03: the ENGINE GREY BOX v05 sheet: the flywheel (L12) at 1.0x, 1.25x, 1.5x (director: "a bit bigger?").
# Run after tools/blender/make_art_engine_greybox_v05.py:
#   python tools/art2d/compose_engine_greybox_v05.py
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "art", "engine_greybox", "engine_greybox_v05_flywheel.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
FLY = json.load(open(os.path.join(RD, "ART_EngineGreyBox_labels_v05.json")))
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)
PAD, HEAD, CW, CH, PW = 24, 170, 1120, 700, 860
KEYS = [("100", "1.0x  (v04, now)", ""), ("125", "1.25x", "ART PICK"), ("150", "1.5x", "")]
VIEWS = [("thirdp", "Ground, third person, eye height"), ("pulpit", "From the Pulpit, eye height over the deck"), ("front", "Front, straight on (scale)")]
W = PAD + 3 * (CW + PAD) + PW + PAD
H = HEAD + 44 + 3 * (CH + PAD) + 70
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE GREY BOX v05: the flywheel at 1.0x, 1.25x and 1.5x", font=F(54, True), fill=AMB)
d.text((PAD, 92), "Director on v04: \"can the fly wheel at the front be a bit bigger?\" The half-round flywheel (L12) grows in its own plane about its hub "
       "(4.5 m up); the hub, shaft and thickness stay. Everything else is v04 (crown E, Lectern moved back).", font=F(27), fill=TXT)
d.text((PAD, 128), "Blender Eevee grey box, full-rev state, daylight. Art, 2026-12-03. PROPOSAL.", font=F(27, True), fill=TXT)
for i, (k, name, tag) in enumerate(KEYS):
    x = PAD + i * (CW + PAD); f = FLY[k]
    d.text((x, HEAD), "%s:  %.1f m across, top %.2f m" % (name, f["dia"], f["top"]), font=F(32, True), fill=AMB)
    if tag:
        tw = d.textlength(tag, font=F(26, True)) + 20
        d.rectangle((x + CW - tw, HEAD + 2, x + CW, HEAD + 40), fill=AMB); d.text((x + CW - tw + 10, HEAD + 7), tag, font=F(26, True), fill=(20, 20, 20))
    for j, (v, vt) in enumerate(VIEWS):
        y = HEAD + 44 + j * (CH + PAD)
        im = Image.open(os.path.join(RD, "ART_EngineGreyBox_fly%s_%s_v05.png" % (k, v))).convert("RGB")
        if v == "front": im = im.crop((int(im.width * 0.25), int(im.height * 0.34), int(im.width * 0.75), int(im.height * 0.84)))
        sheet.paste(im.resize((CW, CH), Image.LANCZOS), (x, y))
        tw = d.textlength(vt, font=F(24, True)) + 16
        d.rectangle((x + 8, y + 8, x + 8 + tw, y + 44), fill=(20, 20, 20)); d.text((x + 16, y + 12), vt, font=F(24, True), fill=TXT)
x = PAD + 3 * (CW + PAD); y = HEAD
d.rectangle((x - 10, y - 6, x + PW, H - 80), fill=(42, 42, 45))
B = [("SIZES (m)", AMB, True, 32),
     ("Scale   across   top     side reach", TXT, True, 24),
     ("1.0x      %.1f      %.2f    +/-%.2f\n1.25x    %.1f      %.2f    +/-%.2f\n1.5x      %.1f    %.2f    +/-%.2f" % tuple(
         v for k in ("100", "125", "150") for v in (FLY[k]["dia"], FLY[k]["top"], FLY[k]["x"][1])), TXT, False, 24),
     ("Hub at 4.5 m, so it stays a half-round sitting\non the 4.4 m step. Thickness 0.8 m (y 15.6-16.4).", DIM, False, 22),
     ("CLEARANCE CHECK", AMB, True, 32),
     ("Stairs (y 21.1-24.1): 4.7 m in front of the wheel.\nCLEAR at every size.", TXT, False, 24),
     ("Trays and bar shelf (y 23.5+): CLEAR.", TXT, False, 24),
     ("Casting Wheel (y 17.55-21.05): 1.15 m in front.\nCLEAR at every size.", TXT, False, 24),
     ("Corner towers and plinths (y up to 10.6):\nCLEAR.", TXT, False, 24),
     ("Pulpit's view: 1.25x cuts off only the feet of\nthe two cylinders. 1.5x hides the lower half of\nboth cylinders and fills the middle of the view.", TXT, True, 24),
     ("ART PICK: 1.25x (8.5 m)", AMB, True, 32),
     ("It reads clearly bigger from the ground and\nabove the Pulpit rail, and it keeps the cylinders\nand crown in the Pulpit's view. 1.5x is the\nhero shot from the ground but walls off the\nengine from the deck.", TXT, False, 24),
     ("For LD: only the wheel grows. If 1.25x or 1.5x is\npicked, widen the L12 pocket to the new reach.", DIM, False, 22)]
for t, c, b, s in B:
    d.multiline_text((x, y), t, font=F(s, b), fill=c, spacing=7); y += (t.count("\n") + 1) * (s + 9) + (8 if b and s >= 30 else 16)
d.text((PAD, H - 60), "Model: tools/blender/make_art_engine_greybox_v05.py (FLY_MAIN = 1.25x in the saved .blend). Built on v04 (f1b1686).", font=F(24), fill=DIM)
sheet.save(OUT); print("SHEET", OUT, sheet.size)
