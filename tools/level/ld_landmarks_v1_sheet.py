# Landmarks v1 card sheet: the 8 third-person sight-line shots with labels (top-down is its own picture).
# Run: python tools/level/ld_landmarks_v1_sheet.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "Landmarks", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Level Designer - Landmarks v1 sight lines.png")
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, INK, DIM, GOLD = (28, 27, 26), (236, 232, 224), (170, 164, 154), (232, 192, 32)
SHOTS = [("beacon_from_Home_edge", "Home edge, 150 m: beacon, masts, the court"),
         ("beacon_from_Outskirts_edge", "Outskirts edge, 600 m: beacon clear over the wall"),
         ("beacon_from_Wilds_edge", "Wilds edge, 1.4 km: beacon above the smoke"),
         ("beacon_from_Deep_edge", "Deep edge, 2 km: beacon is thin, the Stack is near"),
         ("home_masts_ruin", "Home: corner ruin + south masts (where am I?)"),
         ("outskirts_pylon", "Outskirts: Pylon at 400 m, lamp in the face colour"),
         ("wilds_fallen_engine", "Wilds: Fallen Engine at 1 km (outpost site)"),
         ("deep_stack_from_wilds", "Deep: a Stack at 1.7 km, seen from the Wilds")]
PW, PH, G = 780, 439, 14
W = G * 3 + PW * 2; H = 110 + 4 * (PH + 40 + G)
im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
d.text((G, 16), "Landmarks v1: third-person sight lines (4 km test world, flat ground, Cold Smoke faked)", font=F(28, True), fill=INK)
d.text((G, 56), "Row 1-2 left: the home beacon from each ring's outer edge.  The rest: one distant landmark per ring.  "
                "Camera 4.5 m behind the Driver, 2.4 m up, 28 mm.  Smoke gets thicker each ring.", font=F(17), fill=DIM)
d.text((G, 80), "Numbers PROPOSED: rings Home 0-150, Outskirts 150-600, Wilds 600-1400, Deep 1400-2000 m; beacon 150 m tall.", font=F(17, True), fill=GOLD)
for i, (n, lab) in enumerate(SHOTS):
    x = G + (i % 2) * (PW + G); y = 110 + (i // 2) * (PH + 40 + G)
    im.paste(Image.open(os.path.join(RD, "LD_Landmarks_v1_%s.png" % n)).convert("RGB").resize((PW, PH), Image.LANCZOS), (x, y))
    d.text((x, y + PH + 8), lab, font=F(18, True), fill=INK)
im.save(OUT); print("WROTE", OUT)
