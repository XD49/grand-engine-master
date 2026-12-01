# Board sheets for #31 Grand Engine design v1 (stages, side layout, 2x check). Art, 2026-12-01.
# Run: python tools/comfy/make_engine_v1_sheets.py   (after tools/blender/make_engine_v1.py; PIX values come from its log)
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Relic", "EngineV1", "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, CYAN = (255, 176, 74), (240, 236, 228), (34, 32, 34), (90, 220, 255)
def im(n): return Image.open(os.path.join(RD, "EV1_%s_v01.png" % n)).convert("RGB")
def cap(d, xy, t, s=18, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
def new(title):
    img = Image.new("RGB", (1600, 900), BG); d = ImageDraw.Draw(img); d.text((16, 10), title, font=F(28), fill=ORANGE); return img, d
def lead(d, p, off, t, s=17):
    lx, ly = p[0] + off[0], p[1] + off[1]
    d.line([p, (lx, ly)], fill=ORANGE, width=3); d.ellipse([p[0] - 4, p[1] - 4, p[0] + 4, p[1] + 4], fill=ORANGE); cap(d, (lx - 4, ly - 10), t, s)
def dim(d, a, b, t, s=17, vertical=False):
    d.line([a, b], fill=CYAN, width=3)
    for p in (a, b):
        if vertical: d.line([(p[0] - 8, p[1]), (p[0] + 8, p[1])], fill=CYAN, width=3)
        else: d.line([(p[0], p[1] - 8), (p[0], p[1] + 8)], fill=CYAN, width=3)
    m = ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2); cap(d, (m[0] - 26, m[1] + 12), t, s, CYAN)

# 1. stages
img, d = new("Grand Engine v1 (P1 stepped pyramid, 1.5x = 44 m base): from ruin to whole")
TT = ("0. Ruin", "1. First fire (south)", "2. East rebuilt", "4. Whole")
TX = (("Broken steps, rubble, frost; top step gone,", "the core shows. 3 towers are stubs, the", "south one cracked. Cap pieces lie north."),
      ("South arm runs: its quarter is clean,", "its tower stands and is lit (one big", "exhaust per side). The rest is ruin."),
      ("East quarter rebuilt: clean steps,", "tower whole and lit, faint script on", "the step edges (gold lines)."),
      ("All four quarters; the apex cap is", "back on and lit; the beam fires.", "Full pyramid silhouette."))
for i, n in enumerate((0, 1, 2, 4)):
    x = 4 + i * 399
    img.paste(im("stage%d_iso" % n).resize((395, 296), Image.LANCZOS), (x, 52))
    img.paste(im("stage%d_side" % n).crop((0, 300, 1200, 860)).resize((395, 184), Image.LANCZOS), (x, 352))
    cap(d, (x + 10, 60), TT[i], 19, ORANGE)
    for j, t in enumerate(TX[i]): d.text((x + 6, 548 + j * 26), t, font=F(17, False), fill=TXT)
d.text((16, 642), "Top row: iso from the south-east (sees the south and east faces). Middle row: far side view of the south face.", font=F(19, False), fill=TXT)
for j, t in enumerate(("Each side rebuilds as one short moment when it opens (stones lift into place, the tower lights).",
                       "Stage 3 (north) is the same as stage 2 for the north quarter, and clears the fallen cap pieces.",
                       "Every side: hopper left, flywheel in its own bay (open notch with a pit), Casting Wheel right.",
                       "The arms' small stacks are gone: each corner tower is its side's one great exhaust.",
                       "Grey box (no glow): orange = lit caps and exhaust fire, gold lines = script on the step edges.")):
    d.text((16, 684 + j * 38), t, font=F(21, False), fill=TXT)
img.save(os.path.join(IMG, "Art - Engine v1 stages.png"))

# 2. side layout (south face, stage 1)
img, d = new("One side (south, stage 1): input left, flywheel bay centre, output right")
k = 1000 / 1600; ox, oy = 4, 52
img.paste(im("south_front_stage1").resize((1000, 562), Image.LANCZOS), (ox, oy))
P = lambda x, y: (ox + x * k, oy + y * k)
lead(d, P(346, 610), (-20, 120), "hopper (input, belts end here)")
lead(d, P(657, 507), (-150, -190), "flywheel (10.5 m) in its bay")
lead(d, P(720, 650), (40, 110), "lever box + Driver (1.8 m)")
lead(d, P(983, 564), (40, -170), "Casting Wheel (7 m)")
lead(d, P(1160, 621), (30, -90), "ramp")
lead(d, P(1254, 656), (40, 60), "tray (output)")
lead(d, P(1210, 250), (60, -20), "south tower = exhaust")
cap(d, (ox + 10, oy + 8), "Front view (orthographic)", 18, ORANGE)
# top view
kt = 590 / 1600; tx, ty = 1006, 52
img.paste(im("south_top_stage1").resize((590, 332), Image.LANCZOS), (tx, ty))
T = lambda x, y: (tx + x * kt, ty + y * kt)
cap(d, (tx + 8, ty + 8), "Top view", 18, ORANGE)
dim(d, T(657, 291), T(657, 261), "", vertical=True); cap(d, (tx + 300, ty + 70), "1.05 m behind the wheel", 16, CYAN)
lead(d, T(657, 364), (120, 60), "pit under the wheel", 16)
lead(d, T(657, 399), (-160, 70), "drive pulley + belt", 16)
# zoomed inset of the bay from the front view
cx0, cy0, cx1, cy1 = 447, 330, 867, 700; s2 = 1.25
ins = im("south_front_stage1").crop((cx0, cy0, cx1, cy1)).resize((int((cx1 - cx0) * s2), int((cy1 - cy0) * s2)), Image.LANCZOS)
ix, iy = 1006, 400; img.paste(ins, (ix, iy))
I = lambda x, y: (ix + (x - cx0) * s2, iy + (y - cy0) * s2)
cap(d, (ix + 8, iy + 8), "Bay close-up: the wheel never touches a wall", 17, ORANGE)
dim(d, I(477, 470), I(507, 470), "1.05 m"); dim(d, I(807, 470), I(837, 470), "1.05 m")
d.line([I(477, 340), I(477, 690)], fill=CYAN, width=2); d.line([I(837, 340), I(837, 690)], fill=CYAN, width=2)
for j, t in enumerate(("The flywheel stands in a notch cut through the steps: wheel width + 1 m each side,",
                       "open to the sky, with a pit 1 m below the wheel's lowest point. Step walls stop at the bay edges.",
                       "The crank runs out to a pulley at the bay mouth; a belt drives the Casting Wheel on the right.",
                       "Bars flip off the wheel onto the ramp and slide into the tray. Same layout on all four sides.")):
    d.text((16, 640 + j * 32), t, font=F(19, False), fill=TXT)
img.save(os.path.join(IMG, "Art - Engine v1 side layout.png"))

# 3. 2x check
img, d = new("Grow rule at 2x (stage 4): the temple scales, the human parts don't")
img.paste(im("stage4_2x_iso").resize((1040, 585), Image.LANCZOS), (4, 52))
k = 1040 / 1600; P = lambda x, y: (4 + x * k, 52 + y * k)
lead(d, P(214, 320), (30, -100), "hopper (same size)")
lead(d, P(661, 522), (-180, 120), "lever box")
lead(d, P(687, 521), (60, 140), "Driver 1.8 m")
lead(d, P(1284, 738), (-60, 70), "tray")
lead(d, P(998, 552), (60, -200), "Casting Wheel 7 m")
img.paste(im("stage4_2x_full").resize((548, 308), Image.LANCZOS), (1048, 52)); cap(d, (1056, 60), "Whole engine at 2x (58 m base)", 17, ORANGE)
for j, t in enumerate(("At 2x the steps, towers, cap, flywheels and arms", "are one scale number for the Coder.",
                       "The hopper mouth, lever box, tray and the", "Casting Wheel keep their real size, so the",
                       "Driver can still read and use them.", "", "The flywheel bay and pit scale with the temple,",
                       "so the wheel still clears the walls at 2x.")):
    d.text((1056, 384 + j * 32), t, font=F(20, False), fill=TXT)
img.save(os.path.join(IMG, "Art - Engine v1 2x check.png"))
print("sheets done")
