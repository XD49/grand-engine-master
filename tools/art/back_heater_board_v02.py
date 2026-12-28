# BACK-2 v02 board: warmth-only round heater on the back. Lead notes: the radial reads (1 coil ring, 3 burn-away dial)
# drawn strongest; life = thin on-screen bar (settled pick) drawn properly, (b)/(c) as thumbnails; bare pack + broken first
# version get a proper frame each; one line per design on how it would show charging at a fire (rule not decided).
# Run (repo root): python -I -X utf8 tools/art/back_heater_board_v02.py
import random
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageFont
src = open("tools/art/back_readout_board_v03.py", encoding="utf-8").read().split("IW, IH, CW")[0]
g = {}; exec(src, g); glow, blizzard = g["glow"], g["blizzard"]; random.seed(5)
D = "ArtSource/Board/Cold/back_heater_v02"; R = D + "/renders"
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
OPT = [
 ("1", "1. Coil ring: 12 heater segments that go dark one by one, clockwise from the top (radial)",
  "Amount: count the lit segments (here 6 of 12) against the grey dark ones; steel webs split them, so the count holds in a blizzard. Bad: one red segment at the top.",
  "Charging at a fire: the segments light again one by one, clockwise from the top, a visible step each.",
  "Con: steps of 1/12 only (about 8 % each); the grey dark segments are the brightest unlit shape on the back."),
 ("3", "3. Burn-away dial: an amber arc that burns away round a faintly lit track (radial)",
  "Amount: arc length against the full grey circle (here 45 %); a hot ember tip marks where it is burning. Bad: a red stub and its tip at the top of an empty grey ring.",
  "Charging at a fire: the arc grows back round the ring, the ember tip running clockwise ahead of it.",
  "Con: the cleanest read and the closest to a UI ring, now bolted into a steel bezel; the least 'machine' of the four."),
 ("2", "2. Rotor behind a round grille",
  "Amount: only the glow, amber to dull red; blurred blades = working, still blades = cold. Bad: dull red disc, blades still.",
  "Charging at a fire: the rotor spins up and the glow climbs from red to amber.",
  "Con: no countable amount, read by feel; not radial."),
 ("4", "4. Furnace window: an ember bed levels down inside a faint rim",
  "Amount: the ember level in the round glass, like a tank. Bad: a thin red line at the bottom of the rim.",
  "Charging at a fire: the ember bed rises in the glass like a tank filling.",
  "Con: a fill level, not the radial read he asked for; kept as the alternative."),
]
IW, IH, CW, PAD, GP = 560, 315, 270, 30, 14
W = PAD * 2 + IW * 3 + CW * 2 + GP * 4
sheet = Image.new("RGB", (W, 7000), (24, 26, 30)); d = ImageDraw.Draw(sheet)
d.text((PAD, 24), "BACK-2 v02: the back carries WARMTH only, as a round heater bolted to the pack", fill=(240, 240, 240), font=fT)
d.text((PAD, 82), "Radial reads first (1 and 3, drawn strongest).  Normal: warmth 45 %, stamina 30 % (breath).  Bad: warmth 5 %, stamina 0, night.  Amber only; track/rim = faint neutral grey.", fill=(170, 176, 186), font=fS)
d.text((PAD, 116), "Camera = the game's follow camera (boom 1.85 m, pivot 1.8 m up + 0.4 m right, FOV 70, pitch 12).  Night: only the device's own light + a faint moon; blizzard painted on.", fill=(130, 136, 146), font=fK)
d.text((PAD, 142), "Grey Body A in Blender Eevee, not Unity; housing 22 cm across on the pack's centre panel; no body frost; not in motion.  Columns: day | night | BAD night | close night | close BAD.", fill=(130, 136, 146), font=fK)
def lab(x, y, t): d.rectangle([x, y, x + 10 + 10 * len(t), y + 24], fill=(0, 0, 0)); d.text((x + 5, y + 2), t, fill=(210, 210, 210), font=fK)
ld = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
y = 190; page = []
for key, title, how, chg, con in OPT:
    radial = key in "13"
    ims = [(glow(ld(f"{key}_game_day").resize((IW, IH), Image.LANCZOS), 0.6, 4), "day"),
           (blizzard(ld(f"{key}_game_night").resize((IW, IH), Image.LANCZOS)), "night, blizzard"),
           (blizzard(ld(f"{key}_bad_game_night").resize((IW, IH), Image.LANCZOS)), "BAD, night, blizzard"),
           (glow(ld(f"{key}_close_night"), 1.0, 6).resize((CW, IH)), "close, night"),
           (glow(ld(f"{key}_bad_close_night"), 1.0, 6).resize((CW, IH)), "close, BAD")]
    x = PAD; names = []
    for k, (im, lb) in enumerate(ims):
        sheet.paste(im, (x, y)); lab(x, y, lb); nm = f"h{key}_{k}.jpg"; im.save(f"{D}/{nm}", quality=88); names.append(nm); x += im.width + GP
    col = (236, 150, 44) if radial else (200, 202, 206)
    if radial: d.rectangle([PAD - 6, y - 6, W - PAD + 6, y + IH + 6], outline=col, width=3)
    d.text((PAD, y + IH + 12), title, fill=col, font=fH); d.text((PAD, y + IH + 52), how, fill=(222, 224, 228), font=fS)
    d.text((PAD, y + IH + 82), chg, fill=(236, 190, 120), font=fS); d.text((PAD, y + IH + 112), con, fill=(150, 156, 166), font=fS)
    page.append((title, how, chg, con, names)); y += IH + 175
strips = []
for st, nmf in (("normal", "{k}_game_night"), ("BAD", "{k}_bad_game_night")):
    d.text((PAD, y), f"1:1 pixels of a 1080p screen, night, blizzard: {st} (warmth {'45' if st == 'normal' else '5'} %)   order 1, 3, 2, 4", fill=(236, 150, 44), font=fH)
    x = PAD
    for k in "1324":
        im = blizzard(ld(nmf.format(k=k)).resize((1920, 1080), Image.LANCZOS).crop((560, 520, 960, 1020)))
        sheet.paste(im, (x, y + 46)); lab(x, y + 46, k); nm = f"h{k}_{st.lower()}_1to1.jpg"; im.save(f"{D}/{nm}", quality=88); strips.append(nm); x += 400 + 22
    y += 560
# before the unlock, and the broken first version: one proper frame each (game view + 1:1)
d.text((PAD, y), "First stages: before the unlock (bare pack), then the broken first heater (glow only, no amount)", fill=(240, 240, 240), font=fH); y += 46
BW, BH = 720, 405; pre = []
for k, (nm, lb, txt) in enumerate([("bare_game_night", "bare pack, night, blizzard", "Before the unlock: nothing lit on the back. Warmth is read from the body only: shake, frost on the coat, breath, screen-edge frost. In a night blizzard that is close to nothing."),
                                   ("broken_game_night", "broken first heater, night, blizzard", "Broken first version: the same housing, a dim glow behind the grille. It says 'it is working', not 'how much'; repairing it gives the full device.")]):
    x0 = PAD + k * (BW + 324 + GP * 4)
    im = blizzard(ld(nm).resize((BW, BH), Image.LANCZOS)); sheet.paste(im, (x0, y)); lab(x0, y, lb); im.save(f"{D}/pre_{k}.jpg", quality=88)
    c11 = blizzard(ld(nm).resize((1920, 1080), Image.LANCZOS).crop((560, 520, 960, 1020))).resize((324, 405)); sheet.paste(c11, (x0 + BW + GP, y)); lab(x0 + BW + GP, y, "1:1"); c11.save(f"{D}/pre_{k}_1to1.jpg", quality=88)
    words = txt.split(); line = ""; ty = y + BH + 12
    for wd in words:
        if d.textlength(line + wd, font=fS) > BW + 320: d.text((x0, ty), line, fill=(222, 224, 228), font=fS); ty += 30; line = ""
        line += wd + " "
    d.text((x0, ty), line, fill=(222, 224, 228), font=fS); pre.append((f"pre_{k}.jpg", f"pre_{k}_1to1.jpg", txt))
y += BH + 110
d.text((PAD, y), "Stamina stays with the body in all of them: breath clouds (gone when empty) + panting; design 2 can also spin harder while you run.", fill=(150, 156, 166), font=fS); y += 60
# LIFE: settled pick = thin on-screen bar that fades out when full and still. Drawn properly at 1600x900.
d.text((PAD, y), "LIFE off the back: the thin bar bottom-left (the pick), drawn on the 1080p frame at true size", fill=(240, 240, 240), font=fH); y += 46
base = blizzard(ld("1_game_night"))      # 1600 x 900
def bar(im, life, food=0.0, alpha=1.0):
    im = im.copy(); ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); dd = ImageDraw.Draw(ov)
    x0, y0, L, T = 48, im.height - 52, 300, 6
    dd.rectangle([x0, y0, x0 + L, y0 + T], fill=(255, 255, 255, int(40 * alpha)))                       # track
    if food > 0: dd.rectangle([x0 + int(L * life), y0, x0 + int(L * min(1, life + food)), y0 + T], fill=(236, 240, 246, int(110 * alpha)))  # food refill coming
    dd.rectangle([x0, y0, x0 + int(L * life), y0 + T], fill=(236, 240, 246, int(235 * alpha)))       # life
    for q in (0.25, 0.5, 0.75): dd.line([x0 + int(L * q), y0 - 3, x0 + int(L * q), y0 - 1], fill=(255, 255, 255, int(70 * alpha)))
    return Image.alpha_composite(im.convert("RGBA"), ov).convert("RGB")
def edge(im, k=1.0):
    im = im.copy(); Wd, Hd = im.size; e = Image.new("L", im.size, 0); ed = ImageDraw.Draw(e)
    ed.rectangle([0, 0, Wd, Hd], fill=255); ed.ellipse([Wd * 0.04, -Hd * 0.02, Wd * 0.96, Hd * 1.02], fill=0); e = e.filter(ImageFilter.GaussianBlur(70))
    nz = Image.new("L", im.size, 0); nd = ImageDraw.Draw(nz)
    for _ in range(5000):
        ex, ey = random.uniform(0, Wd), random.uniform(0, Hd); r = random.uniform(2, 8); nd.ellipse([ex - r, ey - r, ex + r, ey + r], fill=random.randint(120, 255))
    nz = nz.filter(ImageFilter.GaussianBlur(1.5))
    fr = ImageChops.multiply(e, ImageChops.lighter(nz, e.point(lambda v: int(v * 0.5)))).point(lambda v: int(v * 0.6 * k))
    dk = Image.composite(Image.new("RGB", im.size, (4, 5, 7)), im, e.point(lambda v: int(v * 0.7 * k)))
    return Image.composite(Image.new("RGB", im.size, (215, 225, 235)), dk, fr)
LW, LH = 740, 416; life = []
for k, (im, lb) in enumerate([(bar(base, 0.55, 0.20), "hurt, eating: bar shows, a pale stretch = food refill coming"),
                              (bar(base, 1.0, 0, 0.0), "full and still: the bar has faded out, nothing on screen"),
                              (bar(edge(base, 0.8), 0.18), "low: bar + edge frost/vignette ((b) added near death)")]):
    x0 = PAD + k * (LW + GP); s2 = im.resize((LW, LH), Image.LANCZOS); sheet.paste(s2, (x0, y)); lab(x0, y, lb); s2.save(f"{D}/life_a{k}.jpg", quality=88); life.append(f"life_a{k}.jpg")
y += LH + 14
d.text((PAD, y), "1:1 crops of the bar corner (true pixels):", fill=(170, 176, 186), font=fS); y += 34
x = PAD
for k, (lf, fd) in enumerate([(0.55, 0.20), (0.18, 0)]):
    big = (bar(base, lf, fd) if k == 0 else bar(edge(base, 0.8), lf)).resize((1920, 1080), Image.LANCZOS).crop((0, 880, 560, 1080))
    sheet.paste(big, (x, y)); big.save(f"{D}/life_a_1to1_{k}.jpg", quality=88); life.append(f"life_a_1to1_{k}.jpg"); x += 560 + GP
d.text((x + 10, y + 10), "Thin white line, no numbers, no icon. Ticks at quarters.", fill=(222, 224, 228), font=fS)
d.text((x + 10, y + 44), "Shows on damage, eating or low life; fades out when full and still.", fill=(222, 224, 228), font=fS)
d.text((x + 10, y + 78), "Con: it is a plain HUD bar, the one HUD item left; bottom-left can", fill=(150, 156, 166), font=fS)
d.text((x + 10, y + 108), "clash with a later hotbar.", fill=(150, 156, 166), font=fS)
y += 220
d.text((PAD, y), "Not picked, kept small: (b) screen edge only, (c) white collar lamp", fill=(170, 176, 186), font=fS); y += 34
TW, TH = 400, 225
for k, im in enumerate([edge(base, 1.0), blizzard(ld("lamp_game_night"))]):
    t = im.resize((TW, TH), Image.LANCZOS); sheet.paste(t, (PAD + k * (TW + GP), y)); lab(PAD + k * (TW + GP), y, "(b)" if k == 0 else "(c)"); t.save(f"{D}/life_{'bc'[k]}.jpg", quality=88); life.append(f"life_{'bc'[k]}.jpg")
y += TH + 40
sheet = sheet.crop((0, 0, W, y)); sheet.save(f"{D}/back_heater_v02.png"); sheet.save(f"{D}/back_heater_v02.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>BACK-2 heater v02</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.r{display:flex;gap:8px;flex-wrap:wrap}.r img{max-height:240px;max-width:100%}.c{color:#9aa0aa}.g{color:#ecbe78}.big img{max-height:none;width:100%;max-width:800px}</style>",
     "<h1>BACK-2 v02: the back carries warmth only, as a round heater bolted to the pack</h1>",
     "<p class=c>Radial reads first (1 and 3). Normal warmth 45 %, bad 5 %, night. Pictures: day, night, BAD night, close night, close BAD. Game follow camera; night lit only by the device; blizzard painted on; grey Body A in Blender Eevee; no body frost, not in motion.</p>"]
for title, how, chg, con, names in page:
    h.append(f"<h2>{title}</h2><p>{how}</p><p class=g>{chg}</p><p class=c>{con}</p><div class=r>" + "".join(f"<img src='back_heater_v02/{n}'>" for n in names) + "</div>")
h.append("<h2>1:1 on a 1080p screen, night, blizzard: normal (top row) and BAD (bottom row), order 1, 3, 2, 4</h2><div class=r>" + "".join(f"<img src='back_heater_v02/{n}'>" for n in strips) + "</div>")
for a, b, txt in pre: h.append(f"<p>{txt}</p><div class='r big'><img src='back_heater_v02/{a}'></div><div class=r><img src='back_heater_v02/{b}'></div>")
h.append("<h2>Life: thin bar bottom-left (the pick)</h2><p>Hurt and eating (pale stretch = food refill coming); full and still (faded out, nothing on screen); low (bar + edge frost). Then 1:1 crops of the corner.</p><div class='r big'>" + "".join(f"<img src='back_heater_v02/{n}'>" for n in life[:3]) + "</div><div class=r>" + "".join(f"<img src='back_heater_v02/{n}'>" for n in life[3:5]) + "</div>")
h.append("<p class=c>Not picked, kept small: (b) screen edge only, (c) white collar lamp.</p><div class=r>" + "".join(f"<img src='back_heater_v02/{n}'>" for n in life[5:]) + "</div>")
open("ArtSource/Board/Cold/back_heater_v02.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok", sheet.size)
