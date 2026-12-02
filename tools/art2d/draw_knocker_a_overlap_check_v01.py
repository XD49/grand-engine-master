"""Knocker A s1 overlap check v01 (director 12-03: "can you check the overlap first"). 2D only (Pillow), no GPU, no Blender.

Left: the existing s1 v01 renders (front, 3/4) with the overlap marked.
Right: a front schematic (Y-Z, looking at the creature) drawn from the numbers in tools/blender/make_knocker_a_s1_v01.py:
right leg + foot, pelvis, frame hoops, yoke, hammer shoulder/housing/shaft/collar/block, now (ya = -1.18)
and the proposed fix (ya = -1.78, + a shoulder bracket from the yoke). Right of the creature = -Y = left of the picture.
Output: reports/board/img/Art - Knocker A overlap check v01.png (exits if it exists).
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Knocker A overlap check v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
R = os.path.join(ROOT, "ArtSource", "Creatures", "Knocker", "renders", "s1A_v01")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG, RED, GRN = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36), (255, 80, 70), (110, 220, 120)

W, H = 2300, 1280
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((40, 20), "Knocker A s1 v01 overlap check: the hammer arm sits inside the right leg", font=F(34, True), fill=AMBER)
d.text((40, 66), "Read off the existing renders and the build script numbers. No Blender opened, no GPU. Fix is PROPOSED until the director sees it.",
       font=F(18), fill=SUB)

# renders with marks (render px, 1200 x 1200, shown at 560)
S = 560 / 1200
for i, (name, label, boxes) in enumerate([
        ("KnA_s1_front_v01.png", "Front: block covers the right foot + shin",
         [(255, 775, 530, 1020), (300, 330, 440, 790)]),
        ("KnA_s1_threeq_v01.png", "3/4: block hides the right leg; shaft rubs the frame",
         [(270, 800, 590, 1035), (360, 560, 560, 800)])]):
    x0, y0 = 40 + i * 590, 120
    im = Image.open(os.path.join(R, name)).convert("RGB").resize((560, 560), Image.LANCZOS)
    img.paste(im, (x0, y0))
    for (a, b, c, e) in boxes:
        d.rectangle([x0 + a * S, y0 + b * S, x0 + c * S, y0 + e * S], outline=RED, width=4)
    d.text((x0, y0 + 570), label, font=F(18, True), fill=AMBER)

# schematic: Y-Z front view. scale 140 px/m.
PX = 140
def panel(ox, title, ya, fix):
    gy = 1080  # ground line
    cx = ox + 330  # Y = 0
    P = lambda y, z: (cx + y * PX, gy - z * PX)  # -Y (creature's right) to the LEFT of the picture
    def rect(y1, y2, z1, z2, col, fill=None, w=3):
        (a, b), (c, e) = P(min(y1, y2), max(z1, z2)), P(max(y1, y2), min(z1, z2))
        d.rectangle([a, b, c, e], outline=col, fill=fill, width=w)
    d.text((ox, 120), title, font=F(22, True), fill=AMBER)
    d.line([P(-2.6, 0), P(1.3, 0)], fill=(90, 90, 96), width=2)
    body = (150, 150, 156)
    # right leg (y=-0.55): foot, shin/thigh, bands; left leg (y=+0.55)
    for y in (-0.55, 0.55):
        rect(y - 0.38, y + 0.38, 0, 0.26, body)
        rect(y - 0.37, y + 0.37, 0.24, 1.12, body)
    rect(-0.75, 0.75, 1.05, 1.38, body)          # pelvis
    rect(-0.86, 0.86, 1.3, 3.0, body)            # frame hoops (outer)
    rect(-0.95, 0.95, 2.9, 3.3, body)            # yoke
    rect(-0.56, 0.56, 2.72, 3.62, body)          # hood
    arm = AMBER
    rect(ya - 0.52, ya + 0.52, 4.15, 4.7, arm)   # shoulder
    rect(ya - 0.42, ya + 0.42, 2.75, 4.15, arm)  # housing
    rect(ya - 0.4, ya + 0.4, 1.35, 2.8, arm)     # shaft
    rect(ya - 0.48, ya + 0.48, 1.38, 1.52, arm)  # collar
    rect(ya - 0.7, ya + 0.7, 0, 1.4, arm)        # hammer block
    if fix:
        rect(-1.38, -0.85, 3.0, 4.3, GRN, w=4)  # shoulder bracket
        d.text(P(-1.3, 4.55), "new shoulder bracket", font=F(16), fill=GRN)
    # overlaps
    leg_out, hoop_out = -0.93, -0.86
    blk_in, shaft_in, collar_in = ya + 0.7, ya + 0.4, ya + 0.48
    if blk_in > leg_out:
        rect(leg_out, blk_in, 0, 1.12, RED, w=5)
        d.text(P(-2.6, -0.12), "block in the leg: %.2f m deep" % (blk_in - leg_out), font=F(17, True), fill=RED)
    else:
        d.text(P(-2.6, -0.12), "block clears the leg by %.2f m" % (leg_out - blk_in), font=F(17, True), fill=GRN)
    if max(shaft_in, collar_in) > hoop_out:
        rect(hoop_out, max(shaft_in, collar_in), 1.35, 2.8, RED, w=5)
        d.text(P(-2.6, -0.32), "shaft/collar in the frame: %.2f m" % (max(shaft_in, collar_in) - hoop_out), font=F(17, True), fill=RED)
    else:
        d.text(P(-2.6, -0.32), "shaft clears the frame by %.2f m" % (hoop_out - max(shaft_in, collar_in)), font=F(17, True), fill=GRN)
    d.text(P(ya - 0.5, 5.05), "hammer arm (its right)", font=F(16), fill=AMBER)
    d.text(P(-2.6, -0.6), "front schematic, 1 m = %d px; its right is on the left" % PX, font=F(14), fill=SUB)

panel(1210, "Now (s1 v01): arm centre 1.18 m out", -1.18, False)
panel(1760, "Fix (s1 v02): arm centre 1.78 m out", -1.78, True)

NOTES = [
    "What I found: the 1.4 m hammer block reaches 0.45 m into the right leg (foot, shin, knee) at rest,",
    "and the piston shaft + collar sit 0.08 to 0.16 m inside the torso frame. The arm only reads as 'beside' the body in the",
    "front render because the block hides the foot. Front plate, hood and slit are clear of it.",
    "Fix: move the whole arm 0.6 m further out to its right (centre 1.18 m -> 1.78 m). Block then clears the leg by 0.15 m,",
    "the shaft and collar clear the frame by 0.44 m. A riveted shoulder bracket ties the shoulder to the yoke so it doesn't float.",
    "Width grows by 0.6 m (block outer edge 2.48 m right of centre, was 1.88 m). Height, slit, claw arm, sack: no change.",
]
for i, t in enumerate(NOTES):
    d.text((40, 760 + i * 30), t, font=F(18), fill=TXT)
d.text((40, H - 46), "Script: tools/art2d/draw_knocker_a_overlap_check_v01.py. Numbers from tools/blender/make_knocker_a_s1_v01.py; renders ArtSource/Creatures/Knocker/renders/s1A_v01/.",
       font=F(15), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size)
