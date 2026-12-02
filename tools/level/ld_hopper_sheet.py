# Level Designer 2026-12-02: board sheet for the intake hoppers (trays v06) vs the flat trays (v05c).
# Inputs: renders from tools/blender/make_ld_trays_z2_s0_v06.py (+ the v05c section, same camera).
# Run: python tools/level/ld_hopper_sheet.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "Trays", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Level Designer - Intake hoppers v06.png")
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, INK, DIM, GOLD = (28, 27, 26), (236, 232, 224), (170, 164, 154), (232, 192, 32)
PW, PH, G = 800, 450, 16
W = G * 3 + PW * 2
H = 96 + 2 * (PH + 44 + G) + 562 + 44 + G
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((G, 18), "Intake trays as hoppers (stage 0 grey box, trays v06)", font=F(34, True), fill=INK)
d.text((G, 60), "Same footprint and feed points as v05c: fuel 2x2 (inner) + ore 2x2 (outer) per side, rows 0-1, rim +0.10. "
                "Ore and fuel are thrown in and drop into the dark throat.", font=F(18), fill=DIM)


def panel(name, x, y, label, w=PW, h=PH, tag=None):
    im = Image.open(os.path.join(RD, name)).convert("RGB").resize((w, h), Image.LANCZOS)
    sheet.paste(im, (x, y))
    d.text((x, y + h + 8), label, font=F(19, True), fill=INK)
    if tag:
        tw = d.textlength(tag, font=F(18, True))
        d.rectangle((x + 10, y + 10, x + 26 + tw, y + 40), fill=GOLD if tag == "AFTER" else (90, 88, 84))
        d.text((x + 18, y + 13), tag, font=F(18, True), fill=(20, 20, 20) if tag == "AFTER" else INK)
    return im


y = 96
panel("LD_Trays_Z2_basin_v05c.png", G, y, "v05c: flat sunk tray (floor -0.45)", tag="BEFORE")
panel("LD_Trays_Z2_basin_v06.png", G * 2 + PW, y, "v06: twin funnels, 45 deg slopes into a dark throat", tag="AFTER")
y += PH + 44 + G
panel("LD_Trays_Z2_section_v05c.png", G, y, "Section through both cells (o 1.0), before", tag="BEFORE")
panel("LD_Trays_Z2_section_v06.png", G * 2 + PW, y, "Section, after: the throat leads into the ground", tag="AFTER")
# dimension marks on the after section (camera: ortho 7.2 m over 1600 px, centre x -12.5, z -0.6; panel at half scale)
ox, s = G * 2 + PW, 0.5 * 1600 / 7.2
px = lambda xm: ox + 400 + (xm + 12.5) * s
pz = lambda zm: y + 225 - (zm + 0.6) * s
for zm, t in ((0.10, "rim +0.10"), (-0.45, "throat -0.45"), (-2.4, "shaft end -2.4")):
    d.line((px(-10.45), pz(zm), px(-10.0), pz(zm)), fill=GOLD, width=2)
    d.text((px(-9.95), pz(zm) - 10), t, font=F(15, True), fill=GOLD)
d.text((px(-14.45), pz(0.55)), "ORE", font=F(16, True), fill=INK)
d.text((px(-12.25), pz(0.55)), "FUEL", font=F(16, True), fill=INK)
y += PH + 44 + G
panel("LD_Trays_Z2_iso_v06.png", G, y, "Factory camera (35 deg ortho): both hoppers on the south face, v06", w=1000, h=562, tag="AFTER")
tx = G * 2 + 1000; ty = y
notes = ["What changed", "",
         "- Each 2x2 cell is a square funnel: rim ring,", "  two-tone 45 deg slopes, iron collar, black shaft.",
         "- Fuel | ore split is a raised iron ridge;", "  a coloured band on the back rim says which.",
         "- Lit brass lip on the 3 open sides (as before).", "",
         "Feeds unchanged", "",
         "- Belts tip over the front lip (row 2).", "- Inserters on columns +-10 / +-15 and row 2",
         "  drop onto the slopes; chunks roll to the throat.", "",
         "For the Coder (later)", "",
         "- Empties HopperMouth_* and HopperThroat_*", "  per cell for the drop-in particles.",
         "- COL_Hopper_*: slopes + a floor at the throat.", "- Ground holes: same 4x2 footprints as v05c."]
for i, t in enumerate(notes):
    bold = t in ("What changed", "Feeds unchanged", "For the Coder (later)")
    d.text((tx, ty + i * 26), t, font=F(19 if bold else 17, bold), fill=GOLD if bold else INK)
sheet.save(OUT); print("WROTE", OUT, sheet.size)
