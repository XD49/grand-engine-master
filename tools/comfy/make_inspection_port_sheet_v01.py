# Inspection Port v01 board sheet (Art, 2026-12-02): the grate from where the Master stands + the iso, both with the lever box v02 on it.
# For the director's card (a visible part of the face the director stands on). Refuses to overwrite.
import os, sys
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Props", "InspectionPort", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Inspection Port v01.png")
if os.path.exists(OUT): print("EXISTS, not overwriting:", OUT); sys.exit(0)
def font(sz, bold=False):
    for f in (("segoeuib.ttf" if bold else "segoeui.ttf"), "arial.ttf"):
        try: return ImageFont.truetype(f, sz)
        except OSError: pass
    return ImageFont.load_default()
W, H = 2400, 1180
bg, ink, dim, acc = (28, 30, 36), (236, 228, 210), (160, 160, 168), (240, 170, 70)
s = Image.new("RGB", (W, H), bg); d = ImageDraw.Draw(s)
d.text((40, 24), "Inspection Port v01: the bronze grate under the lever box", fill=acc, font=font(44, True))
d.text((40, 82), "Replaces the plain deck grate. Solid pad behind for the lever box; in front, slats with the four-stroke mark in a 16-tick ring.",
       fill=dim, font=font(26))
def put(path, box, label):
    im = Image.open(path).convert("RGB"); x0, y0, x1, y1 = box
    k = min((x1 - x0) / im.width, (y1 - y0 - 44) / im.height); im = im.resize((int(im.width * k), int(im.height * k)), Image.LANCZOS)
    s.paste(im, (x0, y0)); d.text((x0, y0 + im.height + 8), label, fill=ink, font=font(26)); return im.size
put(os.path.join(RD, "IP_card_master_v01.png"), (40, 140, 1180, 900), "A  From where the Master stands, looking down at the lever box.")
put(os.path.join(RD, "IP_card_iso_v01.png"), (1220, 140, 2360, 900), "B  The iso view: the grate fills the deck strip, the Casting Wheel shows through.")
y = 950
for line in ("The mark reads clockwise: breathe in (top-left), squeeze (top-right), POWER (bottom-right, solid, never cut open), breathe out (bottom-left).",
             "The tick toward the Engine God is the big one. Bronze like the lever box trim; the slats show the wheel turning below.",
             "Grey-box colours only (stage 0). Textures come at the detail stage."):
    d.text((40, y), line, fill=dim, font=font(26)); y += 42
os.makedirs(os.path.dirname(OUT), exist_ok=True); s.save(OUT); print("WROTE", OUT)
