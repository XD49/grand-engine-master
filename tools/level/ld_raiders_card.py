# Caller + ranged raider stage-0 eye-shot card: each tile = a zoomed crop of the third-person 25 m shot, with the
# full frame as an inset (the true on-screen size). Run: python tools/level/ld_raiders_card.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
CR = os.path.join(ROOT, "ArtSource", "Creatures")
OUT = os.path.join(CR, "Caller", "LD - Caller and ranged raider s0 v01 card.png")
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, INK, DIM, GOLD = (28, 27, 26), (236, 232, 224), (170, 164, 154), (232, 192, 32)
# (file, caption, crop centre, crop width)
TILES = [("Caller/renders/LD_Caller_s0_walk_25m.png", "Caller (working name), walking, 25 m: horn laid back", (800, 440), 300),
         ("Ranged/renders/LD_Ranged_s0_walk_25m.png", "Ranged raider (working name), walking, 25 m: tube laid back", (800, 440), 300),
         ("Caller/renders/LD_Caller_s0_call_25m.png", "Caller CALLING, 25 m: tripod planted, horn up, rim + core glow, ground ring", (800, 440), 300),
         ("Ranged/renders/LD_Ranged_s0_plant_35m_tell.png", "Ranged PLANTED, 35 m (its range): tube up + muzzle, red shell ring 2.5 m", (680, 470), 560),
         ("Caller/renders/LD_Raiders_s0_pack_25m.png", "In a pack at 25 m: Caller (horn) + ranged (tube) among 8 Siphon stand-ins", (790, 455), 480),
         ("Caller/renders/LD_Raiders_s0_lineup.png", "Scale line-up: Master 1.8 | Siphon 1.3 | Caller 2.0 | Glowplug 3 | ranged 2.4 | Knocker 5", None, None)]
TW, TH, G = 780, 439, 14
W = G * 3 + TW * 2; H = 100 + 3 * (TH + 38 + G)
im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
d.text((G, 14), "Caller + ranged raider: stage-0 grey boxes, third-person read (working names)", font=F(27, True), fill=INK)
d.text((G, 52), "Camera 4.5 m behind the Master, 2.4 m up, 28 mm.  Big picture = zoomed crop; the inset = the real frame (true size on screen).", font=F(16), fill=DIM)
d.text((G, 74), "Sizes from the Systems E3 spec: Caller ~2 m, ranged ~2.5 m.  Colours are grey-box only; Art sets the look and the glow.", font=F(16, True), fill=GOLD)
for i, (f, cap, c, cw) in enumerate(TILES):
    x = G + (i % 2) * (TW + G); y = 100 + (i // 2) * (TH + 38 + G)
    src = Image.open(os.path.join(CR, f)).convert("RGB")
    if c is None:
        tile = src.resize((TW, TH), Image.LANCZOS)
    else:
        ch = cw * TH / TW
        tile = src.crop((int(c[0] - cw / 2), int(c[1] - ch / 2), int(c[0] + cw / 2), int(c[1] + ch / 2))).resize((TW, TH), Image.LANCZOS)
        ins = src.resize((240, 135), Image.LANCZOS); ImageDraw.Draw(ins).rectangle((0, 0, 239, 134), outline=INK, width=2)
        tile.paste(ins, (TW - 248, TH - 143))
    im.paste(tile, (x, y))
    d.text((x, y + TH + 8), cap, font=F(17, True), fill=INK)
im.save(OUT); print("WROTE", OUT)
