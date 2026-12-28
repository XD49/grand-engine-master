# BACK-2 board: warmth-only heater on the back, 4 designs (normal 45 % / bad 5 %), 1:1 strips, bare pack, broken first version,
# and 3 rough life-off-the-back mockups. Game follow camera; night lit by the device only; blizzard painted on.
# Run (repo root): python -I -X utf8 tools/art/back_heater_board_v01.py
import os, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageFont
src = open("tools/art/back_readout_board_v03.py", encoding="utf-8").read().split("IW, IH, CW")[0]
g = {}; exec(src, g); glow, blizzard = g["glow"], g["blizzard"]; random.seed(5)
D = "ArtSource/Board/Cold/back_heater_v01"; R = D + "/renders"
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
OPT = [
 ("1", "1. Coil ring: 12 heater segments that go dark one by one",
  "Amount: count the lit segments (here 6 of 12); unlit segments keep a faint grey so the full ring shows. Bad: one red segment left at the top.",
  "Con: 12 small parts are the busiest shape; at 1:1 in a blizzard you count roughly, not exactly."),
 ("2", "2. Rotor behind a round grille",
  "Amount: only the glow, bright amber to dull red; spin (blurred blades) = how hard it works, stopped blades = cold. Bad: dull red disc, blades still.",
  "Con: no countable amount, read by feel; the strongest 'machine', the weakest gauge."),
 ("3", "3. Burn-away dial: amber arc round a faintly lit track",
  "Amount: arc length against the full grey circle (here 45 %). Bad: a red stub at the top of an empty grey ring.",
  "Con: closest to a UI ring (the hoop he liked, now bolted to the pack); clean but least 'machine'."),
 ("4", "4. Furnace window: an ember bed levels down inside a lit rim (my pick)",
  "Amount: the ember level in the round glass, like a tank; the bed is fire, so it reads as 'heat left', not a gauge. Bad: a thin red line at the bottom of the grey rim.",
  "Con: the bad state is a thin line; it reads at 1:1 but is the smallest lit shape of the four at the worst moment."),
]
IW, IH, CW, PAD, GP = 560, 315, 270, 30, 14
W = PAD * 2 + IW * 3 + CW * 2 + GP * 4
H = 200 + 4 * (IH + 165) + 2 * 560 + (IH + 200) + (IH + 220) + 80
sheet = Image.new("RGB", (W, H), (24, 26, 30)); d = ImageDraw.Draw(sheet)
d.text((PAD, 24), "BACK-2 v01: the back carries WARMTH only, as a round heater on the pack: 4 designs", fill=(240, 240, 240), font=fT)
d.text((PAD, 82), "Normal: warmth 45 %, stamina 30 % (breath).  Bad: warmth 5 %, stamina 0, night.  Amber only; the faint track/rim is neutral grey light.  Life is off the back (bottom rows).", fill=(170, 176, 186), font=fS)
d.text((PAD, 116), "Camera = the game's follow camera (FollowCamera: boom 1.85 m, pivot 1.8 m up + 0.4 m right, FOV 70, pitch 12).  Night: only the device's own light + a faint moon; blizzard painted on.", fill=(130, 136, 146), font=fK)
d.text((PAD, 142), "Grey Body A in Blender Eevee, not Unity; housing 22 cm across on the pack's centre panel; no body frost drawn; not in motion.  Columns: day | night | BAD night | close night | close BAD.", fill=(130, 136, 146), font=fK)
def lab(x, y, t): d.rectangle([x, y, x + 10 + 10 * len(t), y + 24], fill=(0, 0, 0)); d.text((x + 5, y + 2), t, fill=(210, 210, 210), font=fK)
ld = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
y = 190; page = []
for key, title, how, con in OPT:
    ims = [(glow(ld(f"{key}_game_day").resize((IW, IH), Image.LANCZOS), 0.6, 4), "day"),
           (blizzard(ld(f"{key}_game_night").resize((IW, IH), Image.LANCZOS)), "night, blizzard"),
           (blizzard(ld(f"{key}_bad_game_night").resize((IW, IH), Image.LANCZOS)), "BAD, night, blizzard"),
           (glow(ld(f"{key}_close_night"), 1.0, 6).resize((CW, IH)), "close, night"),
           (glow(ld(f"{key}_bad_close_night"), 1.0, 6).resize((CW, IH)), "close, BAD")]
    x = PAD; names = []
    for k, (im, lb) in enumerate(ims):
        sheet.paste(im, (x, y)); lab(x, y, lb); nm = f"h{key}_{k}.jpg"; im.save(f"{D}/{nm}", quality=88); names.append(nm); x += im.width + GP
    col = (236, 150, 44) if key == "4" else (240, 240, 240)
    if key == "4": d.rectangle([PAD - 6, y - 6, W - PAD + 6, y + IH + 6], outline=col, width=3)
    d.text((PAD, y + IH + 12), title, fill=col, font=fH); d.text((PAD, y + IH + 52), how, fill=(222, 224, 228), font=fS); d.text((PAD, y + IH + 84), con, fill=(150, 156, 166), font=fS)
    page.append((title, how, con, names)); y += IH + 165
strips = []
for st, nmf in (("normal", "{k}_game_night"), ("BAD", "{k}_bad_game_night")):
    d.text((PAD, y), f"1:1 pixels of a 1080p screen, night, blizzard: {st} (warmth {'45' if st == 'normal' else '5'} %)", fill=(236, 150, 44), font=fH)
    x = PAD
    for k in "1234":
        im = blizzard(ld(nmf.format(k=k)).resize((1920, 1080), Image.LANCZOS).crop((560, 520, 960, 1020)))
        sheet.paste(im, (x, y + 46)); lab(x, y + 46, k); nm = f"h{k}_{st.lower()}_1to1.jpg"; im.save(f"{D}/{nm}", quality=88); strips.append(nm); x += 400 + 22
    y += 560
# before the unlock + broken first version
d.text((PAD, y), "Before the unlock, and a broken first version", fill=(240, 240, 240), font=fH); y += 44
ims = [(glow(ld("bare_game_day").resize((IW, IH), Image.LANCZOS), 0.6, 4), "bare pack, day"), (blizzard(ld("bare_game_night").resize((IW, IH), Image.LANCZOS)), "bare pack, night, blizzard"),
       (blizzard(ld("broken_game_night").resize((IW, IH), Image.LANCZOS)), "broken first heater, night"), (glow(ld("broken_close_night"), 1.0, 6).resize((CW, IH)), "broken, close")]
x = PAD; small = []
for k, (im, lb) in enumerate(ims):
    sheet.paste(im, (x, y)); lab(x, y, lb); nm = f"pre_{k}.jpg"; im.save(f"{D}/{nm}", quality=88); small.append(nm); x += im.width + GP
d.text((PAD, y + IH + 12), "Bare pack: nothing lit on the back; warmth is read from the body only: shake, frost creeping on the coat, breath, the screen-edge frost.  At night in a blizzard that is close to nothing.", fill=(222, 224, 228), font=fS)
d.text((PAD, y + IH + 46), "Broken first version: the same housing with a dim glow behind the grille, no amount; it tells you 'it is working', not 'how much'. A fair first step before the real heater.", fill=(222, 224, 228), font=fS)
d.text((PAD, y + IH + 80), "Stamina stays with the body in all of them: breath clouds (gone when empty) + panting; design 2 can also spin harder while you run.", fill=(150, 156, 166), font=fS)
y += IH + 156
# life off the back: 3 rough screen mockups over one night frame (design 3)
d.text((PAD, y), "LIFE off the back: 3 rough screen mockups (life 70 %), over the design-3 night frame", fill=(240, 240, 240), font=fH); y += 44
base = ld("3_game_night").resize((IW * 2 // 1, IH * 2 // 1), Image.LANCZOS); base = blizzard(base)
def a_bar(im):
    im = im.copy(); dd = ImageDraw.Draw(im, "RGBA"); x0, y0 = 40, im.height - 60; L = 300
    dd.rectangle([x0, y0, x0 + L, y0 + 8], fill=(255, 255, 255, 45)); dd.rectangle([x0, y0, x0 + int(L * 0.7), y0 + 8], fill=(236, 240, 246, 230)); return im
def b_edge(im):
    im = im.copy(); Wd, Hd = im.size; m = Image.new("L", im.size, 0); md = ImageDraw.Draw(m)
    md.rectangle([0, 0, Wd, Hd], fill=255); md.ellipse([-Wd * 0.05, -Hd * 0.1, Wd * 1.05, Hd * 1.1], fill=0); m = m.filter(ImageFilter.GaussianBlur(60))
    dark = Image.composite(Image.new("RGB", im.size, (4, 5, 7)), im, m.point(lambda v: int(v * 0.8)))
    edge = Image.new("L", im.size, 0); ed = ImageDraw.Draw(edge)   # soft frost creeping in from the corners, densest at the edge
    ed.rectangle([0, 0, Wd, Hd], fill=255); ed.ellipse([Wd * 0.04, -Hd * 0.02, Wd * 0.96, Hd * 1.02], fill=0); edge = edge.filter(ImageFilter.GaussianBlur(45))
    nz = Image.new("L", im.size, 0); nd = ImageDraw.Draw(nz)
    for _ in range(2500):
        ex, ey = random.uniform(0, Wd), random.uniform(0, Hd); r = random.uniform(2, 7); nd.ellipse([ex - r, ey - r, ex + r, ey + r], fill=random.randint(120, 255))
    nz = nz.filter(ImageFilter.GaussianBlur(1.5))
    fr = ImageChops.multiply(edge, ImageChops.lighter(nz, edge.point(lambda v: int(v * 0.5)))).point(lambda v: int(v * 0.6))
    return Image.composite(Image.new("RGB", im.size, (215, 225, 235)), dark, fr)
lamp = blizzard(ld("lamp_game_night").resize((IW * 2, IH * 2), Image.LANCZOS))
ims = [(a_bar(base), "(a) thin bar bottom-left, fades out when full and still"), (b_edge(base), "(b) no bar: screen edge frost + dark vignette (shown at about 30 % life)"), (lamp, "(c) white lamp on the collar front, seen past the shoulder")]
x = PAD; life = []
for k, (im, lb) in enumerate(ims):
    im = im.resize((IW + 120, IH + 68), Image.LANCZOS); sheet.paste(im, (x, y)); lab(x, y, lb); nm = f"life_{'abc'[k]}.jpg"; im.save(f"{D}/{nm}", quality=88); life.append(nm); x += im.width + GP
d.text((PAD, y + IH + 80), "(a) exact, plain HUD, gone most of the time.  (b) no HUD and the strongest mood, but no amount until it is late.  (c) on the body like today's tube, but", fill=(222, 224, 228), font=fS)
d.text((PAD, y + IH + 110), "    from behind it is a small white fleck by the hood; it fights the heater for attention and is hidden when the camera turns.  Lead's call; my lean is (a) with (b) added near death.", fill=(222, 224, 228), font=fS)
sheet = sheet.crop((0, 0, W, y + IH + 160)); sheet.save(f"{D}/back_heater_v01.png"); sheet.save(f"{D}/back_heater_v01.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>BACK-2 heater v01</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.r{display:flex;gap:8px;flex-wrap:wrap}.r img{max-height:240px;max-width:100%}.c{color:#9aa0aa}</style>",
     "<h1>BACK-2: the back carries warmth only, as a round heater</h1>",
     "<p class=c>Normal warmth 45 %, bad 5 %, night. Pictures: day, night, BAD night, close night, close BAD. Game follow camera; night lit only by the device; blizzard painted on; grey Body A in Blender Eevee; no body frost, not in motion.</p>"]
for title, how, con, names in page:
    h.append(f"<h2>{title}</h2><p>{how}</p><p class=c>{con}</p><div class=r>" + "".join(f"<img src='back_heater_v01/{n}'>" for n in names) + "</div>")
h.append("<h2>1:1 on a 1080p screen, night, blizzard: normal (top) and BAD (bottom), designs 1-4</h2><div class=r>" + "".join(f"<img src='back_heater_v01/{n}'>" for n in strips) + "</div>")
h.append("<h2>Before the unlock, and a broken first version</h2><p>Bare pack: warmth is read from the body only (shake, frost, breath, screen-edge frost). Broken version: dim glow, no amount.</p><div class=r>" + "".join(f"<img src='back_heater_v01/{n}'>" for n in small) + "</div>")
h.append("<h2>Life off the back: (a) thin bar, (b) screen edge only, (c) collar lamp</h2><div class=r>" + "".join(f"<img src='back_heater_v01/{n}'>" for n in life) + "</div>")
open("ArtSource/Board/Cold/back_heater_v01.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok", sheet.size)
