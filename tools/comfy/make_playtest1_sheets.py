# Board sheets for the Playtest 1 cards (scale, casting wheel, tank burst). Art, 2026-12-01.
# Run: python tools/comfy/make_playtest1_sheets.py   (after tools/blender/make_playtest1.py -- scale|wheel|burst)
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Concept", "Playtest1", "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG = (255, 176, 74), (240, 236, 228), (34, 32, 34)

def ld(n, w, h): return Image.open(os.path.join(RD, "PT1_%s_v01.png" % n)).convert("RGB").resize((w, h), Image.LANCZOS)

def cap(d, xy, t, s=20, fill=TXT, bold=True):
    x, y = xy; d.rectangle([x - 6, y - 4, x + d.textlength(t, font=F(s, bold)) + 6, y + s + 6], fill=(20, 18, 20))
    d.text((x, y), t, font=F(s, bold), fill=fill)

def new(title):
    img = Image.new("RGB", (1600, 900), BG); d = ImageDraw.Draw(img); d.text((16, 10), title, font=F(28), fill=ORANGE)
    return img, d

# 1. scale
img, d = new("Engine scale: the P2 iron-frame pyramid at 1x, 1.5x, 2x (same factory camera, same zoom)")
for i, (n, t) in enumerate((("1x", "1x: 29 m plinth"), ("1_5x", "1.5x: 44 m (GM pick)"), ("2x", "2x: 58 m"))):
    img.paste(ld("scale_factory_" + n, 528, 297), (2 + i * 533, 52)); cap(d, (14 + i * 533, 60), t, 22, ORANGE if i == 1 else TXT)
img.paste(ld("scale_third_1_5x", 790, 444), (2, 356)); cap(d, (14, 364), "1.5x from the 3rd-person camera (60 deg, 3.8 m behind)", 20)
img.paste(ld("scale_factory_gamezoom_1_5x", 790, 444), (806, 356)); cap(d, (818, 364), "1.5x at today's factory zoom (20 m tall view)", 20)
d.text((16, 868), "Yellow = the Driver (1.8 m). Next to it: a 2x2 drill and a 10 m belt line. The beam is cut off at the top.", font=F(18, False), fill=TXT)
img.save(os.path.join(IMG, "Art - P1 scale.png"))

# 2. casting wheel
img, d = new("Bar mechanism: M1 Casting Wheel (GM pick), turned by the flywheel")
m = ld("wheel_M1_manual", 1040, 585); img.paste(m, (2, 52))
k = 1040 / 1600
for t, (x, y), (ox, oy) in (("pour spout", (360, 348), (-10, 60)), ("mould tips at the top", (490, 183), (-40, -110)),
                            ("bar flips in an arc", (711, 180), (60, -90)), ("stone ramp", (1115, 643), (60, -150)),
                            ("tray", (1373, 743), (-40, 70)), ("drive belt from the flywheel", (520, 362), (-200, 160))):
    px, py = 2 + x * k, 52 + y * k; lx, ly = px + ox, py + oy
    d.line([(px, py), (lx, ly)], fill=ORANGE, width=3); d.ellipse([px - 5, py - 5, px + 5, py + 5], fill=ORANGE)
    cap(d, (lx - 4, ly - 12), t, 18)
img.paste(ld("wheel_M1_auto", 548, 308), (1050, 52)); cap(d, (1060, 60), "Automatic: tray -> chute -> inserter -> belt", 18)
img.paste(ld("wheel_M2_kicker", 548, 308), (1050, 370)); cap(d, (1060, 378), "M2 Kicker Press: drop hammer + kicker arm", 18)
img.paste(ld("wheel_M3_cannon", 515, 233), (2, 648)); cap(d, (12, 656), "M3 Bar Cannon: lobs bars onto a heap", 18)
for j, t in enumerate(("A 7 m wheel of 10 moulds on the south face.", "The spout fills each mould as it passes;",
                       "the bar cools as it rises, the top mould tips,", "the bar flips out onto the ramp and slides into the tray.",
                       "Later the tray feeds a chute, an inserter and a belt.")):
    d.text((540, 700 + j * 32), t, font=F(22, False), fill=TXT)
img.save(os.path.join(IMG, "Art - P1 casting wheel.png"))

# 3. tank burst
img, d = new("Kill reward: K1 Tank burst (no coins: ore nuggets)")
for i, (n, t) in enumerate((("burst_0_tank", "Siphon with a fuel tank"), ("burst_1_bursts", "1. The tank bursts"),
                            ("burst_2_pillar", "2. A flame pillar"), ("burst_3_spray", "3. Ore nuggets spray out"))):
    img.paste(ld(n, 396, 223), (2 + i * 400, 52)); cap(d, (12 + i * 400, 60), t, 18, ORANGE if i else TXT)
img.paste(ld("burst_4_gusher", 790, 444), (2, 290)); cap(d, (14, 298), "Rare: the Gusher (15 m pillar, a fountain of nuggets)", 20, ORANGE)
img.paste(ld("burst_5_knocker", 790, 444), (806, 290)); cap(d, (818, 298), "Knocker burst: bigger tank, wider pillar, more ore", 20, ORANGE)
img.paste(ld("burst_5b_knocker_tank", 240, 135), (1350, 590))
d.text((16, 750), "Nuggets use the ore colours (copper, iron, gold, green) and land round the body, ready to be picked up or swept in.",
       font=F(20, False), fill=TXT)
d.text((16, 790), "Grey box: in game the pillar and nuggets glow (emission + bloom), and the tank is the Siphon's readable weak spot.",
       font=F(20, False), fill=TXT)
img.save(os.path.join(IMG, "Art - P1 tank burst.png"))
print("sheets done")
