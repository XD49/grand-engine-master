# Board sheet: the old forecourt wall, stage-0 grey box (Level Designer request). Art, 2026-12-02.
# Run after tools/blender/make_forecourt_s0.py (v01).
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "Forecourt", "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY, CY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150), (120, 210, 255)
def ld(n, w, h, box=None):
    im = Image.open(os.path.join(RD, "FC_%s_v01.png" % n)).convert("RGB")
    if box: im = im.crop(box)
    return im.resize((w, h), Image.LANCZOS)
def cap(d, xy, t, s=17, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)

img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "The old forecourt wall, stage-0 grey box: a ruined knee-high foundation, the same on all four faces", font=F(26), fill=ORANGE)
# plan with dimensions (ortho 108 m over 1200 px -> shown at 620 px)
PS = 620; plan = ld("plan", PS, PS); pd = ImageDraw.Draw(plan)
k = PS / 108.0; P = lambda X, Y: (PS / 2 + X * k, PS / 2 - Y * k)
def dim(a, b, t, off=(0, 0)):
    pd.line([a, b], fill=CY, width=2)
    for q in (a, b): pd.ellipse([q[0] - 3, q[1] - 3, q[0] + 3, q[1] + 3], fill=CY)
    mx, my = (a[0] + b[0]) / 2 + off[0], (a[1] + b[1]) / 2 + off[1]
    w = pd.textlength(t, font=F(14)); pd.rectangle([mx - w / 2 - 4, my - 9, mx + w / 2 + 4, my + 10], fill=(20, 18, 20)); pd.text((mx - w / 2, my - 8), t, font=F(14), fill=CY)
dim(P(-48.5, 52), P(48.5, 52), "97 m (wall centre lines)", (0, 0))
dim(P(-4, -44), P(4, -44), "gate 8 m", (0, -14))
dim(P(45.5, -44), P(48.5, -44), "", (0, 0)); pd.text(P(36.5, -40.5), "corner 6 m", font=F(14), fill=CY)
dim(P(23.5, 0), P(48.5, 0), "25 m", (0, -14))
dim(P(4, -44), P(45.5, -44), "41.5 m piece", (0, 14))
img.paste(plan, (8, 50)); cap(d, (18, 50 + PS - 30), "Plan (north up). Engine 1.5x stand-in, 47 m", 16, ORANGE)
# right column: overview + gate + corner
RW = 1600 - PS - 24
OH = 330; img.paste(ld("overview_iso", RW, OH, (0, 165, 1600, 165 + int(1600 * OH / RW))), (PS + 16, 50)); cap(d, (PS + 26, 58), "Game camera, whole court", 16, ORANGE)
hw = (RW - 8) // 2; hh = int(hw * 9 / 16)
y2 = 50 + OH + 8
img.paste(ld("gate_iso", hw, hh), (PS + 16, y2)); cap(d, (PS + 26, y2 + 8), "South gate: player's 4 m wall on the tiles", 14, ORANGE)
img.paste(ld("corner_iso", hw, hh), (PS + 24 + hw, y2)); cap(d, (PS + 34 + hw, y2 + 8), "SE corner opening (6 m)", 14, ORANGE)
# bottom: eye view + notes
y3 = 50 + PS + 10; yN = max(y3, y2 + hh + 14)
img.paste(ld("eye", 520, 244, (0, 150, 1600, 900)), (8, y3)); cap(d, (18, y3 + 8), "Eye level, Driver 1.8 m for scale", 14, ORANGE)
x0 = 548
notes = ("Section: 1 m thick, 0.6 m high (knee height) on a 0.1 m footing. The camera and the gun see over it; it only stops walking.",
         "Modular: one block per 1 m tile with a thin joint, so each tile is a socket. The player's 4 m bolted-steel wall",
         "    sits on a tile (demo, 5 tiles by the south gate). Whole blocks keep a flat bed; walls on them cost half.",
         "Ruin: about 25% of blocks have broken sloped tops (0.38-0.58 m), about 10% fell out and left a low stub (0.2-0.3 m).",
         "    No new gaps: a stub still blocks walking. Fallen blocks and chips lie only OUTSIDE the court (1.2-3.5 m out);",
         "    inside, nothing sits within 1 m of the foundation, so flush ore (0.05 m) can go anywhere else in the court.",
         "Grime (later, PS2 pass): the same water-flow method as the engine; damp at the foot, rain off the broken tops.",
         "Next from the LD list: frozen crust on ore on the sealed sides (thaws when a side opens), R3 smoke fronts.")
for j, t in enumerate(notes): d.text((x0, yN + 4 + j * 24), t, font=F(15, False), fill=TXT if not t.startswith("    ") else TXT)
d.text((16, 972), "Grey box only (Workbench). Numbers from the Level Designer's start-area v2. Files: tools/blender/make_forecourt_s0.py, ArtSource/Environment/Forecourt/.", font=F(14, False), fill=GREY)
p = os.path.join(IMG, "Art - Forecourt wall v0.png"); img.save(p); print("WROTE", p)
