# BACK-1 v02 board: game follow camera (FollowCamera: boom 1.85 m, pivot 1.8 up + 0.4 right, vertical FOV 70, pitch 12),
# night lit only by the read-out lights + faint moon, painted blizzard; B and D get a second stamina cue; one bad-moment row for B.
# Run (repo root): python -I -X utf8 tools/art/back_readout_board_v02.py
import os, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageFont
D = "ArtSource/Board/Cold/back_readout_v02"; R = D + "/renders"; random.seed(11)
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
OPT = [
 ("A", "", "A. Three sight glasses in one steel plate",
  "Wide amber glass = warmth, thin white glass = life with a dim top for food refilling, thin plain glass = stamina.",
  "Con: reads like a HUD meter; at night the plain stamina glass is unlit, so stamina vanishes in the dark."),
 ("B", "", "B. Machine signs: heater window, heartbeat lamp, valve rings + steam",
  "Amber heater window = warmth (dims and reddens like an ember), white collar lamp beating = life (dim halo = food), lit grey rings on the tank valves + steam = stamina; sound: valve hiss, panting.",
  "Con: no exact amount; in a blizzard the steam is gone, so the two small grey rings carry stamina alone and read only as on/off."),
 ("C", "", "C. A halo ring behind the shoulders",
  "Outer amber arc = warmth, middle white arc = life with a dim run-on for food, inner plain arc = stamina.",
  "Con: a round UI gauge made of metal and the least 'real device'; the unlit stamina arc vanishes at night like A."),
 ("D", "", "D. The gear itself: tank coils, strap lamps, lit pack fan + breath",
  "Heater coils on the tanks light from the bottom up = warmth, two white strap lamps = life (dim ring = food), the pack fan glows grey and spins = stamina, breath on top; sound: fan whine, panting.",
  "Con: from this camera the coils on the tank sides are half hidden; the fan disc low on the pack is the clearer stamina read."),
 ("B", "_bad", "B, the bad moment: stamina 0, warmth 5 %, life 20 %, night",
  "Window down to a dull red ember, valve rings dark, no steam, and the life lamp racing: the shot is taken on a beat, between beats it is dark.",
  "Con: two of the three signals speak by going dark; the racing lamp and the sound (panting, heartbeat) have to carry the alarm. Frost on the body (always on) is not drawn here."),
]
def glow(im, k=1.0, r=6):
    hsv = im.convert("HSV"); h, s, v = hsv.split()
    m = ImageChops.multiply(v.point(lambda x: 255 if x > 110 else 0), ImageChops.lighter(s.point(lambda x: 255 if x > 120 else 0), v.point(lambda x: 255 if x > 200 else 0)))
    g = Image.composite(im, Image.new("RGB", im.size), m).filter(ImageFilter.GaussianBlur(r))
    return ImageChops.screen(im, g.point(lambda x: int(x * k * 0.7)))
def blizzard(im):
    W, H = im.size; im = glow(im, 1.3, 14); im = glow(im, 0.6, 4)
    im = Image.blend(im, Image.new("RGB", im.size, (30, 35, 44)), 0.30)
    o = Image.new("L", im.size, 0); d = ImageDraw.Draw(o)
    for _ in range(int(W * H / 700)):
        x, y = random.uniform(0, W), random.uniform(0, H); L = random.uniform(6, 30); a = random.randint(40, 170)
        d.line([(x, y), (x - L * 0.9, y + L * 0.45)], fill=a, width=random.choice((1, 1, 2, 3)))
    return Image.composite(Image.new("RGB", im.size, (190, 198, 210)), im, o.filter(ImageFilter.GaussianBlur(0.9)))
W, PAD, IW, IH, CW = 2110, 30, 800, 450, 386
sheet = Image.new("RGB", (W, 180 + len(OPT) * (IH + 180)), (24, 26, 30)); d = ImageDraw.Draw(sheet)
d.text((PAD, 24), "BACK-1 v02: life, warmth and stamina on the back, 4 options + the bad moment", fill=(240, 240, 240), font=fT)
d.text((PAD, 82), "Rows A-D: life 70 % with food refilling, warmth 45 %, stamina 30 %.  Warmth = amber (fire colour), life = white, stamina = no colour.", fill=(170, 176, 186), font=fS)
d.text((PAD, 116), "Camera = the game's follow camera (FollowCamera: boom 1.85 m, pivot 1.8 m up + 0.4 m right, FOV 70, pitch 12).  Night: no light but the read-out itself + a faint moon; blizzard painted on.", fill=(130, 136, 146), font=fK)
d.text((PAD, 142), "Grey Body A in Blender Eevee, not Unity. Columns: day, night in a blizzard, close-up at night.", fill=(130, 136, 146), font=fK)
y = 180; os.makedirs(D, exist_ok=True); rows = []
for key, st, title, how, con in OPT:
    imgs = []
    if st:
        night = blizzard(Image.open(f"{R}/{key}_game_bad_night.png").convert("RGB").resize((IW, IH), Image.LANCZOS))
        ref = blizzard(Image.open(f"{R}/{key}_game_night.png").convert("RGB").resize((IW, IH), Image.LANCZOS))
        close = glow(Image.open(f"{R}/{key}_close_bad_night.png").convert("RGB"), 1.0, 6).resize((CW, IH))
        imgs = [(ref, "same, normal state (for comparison)"), (night, "bad moment, night, blizzard"), (close, "close-up, bad, on a beat")]
    else:
        day = glow(Image.open(f"{R}/{key}_game_day.png").convert("RGB").resize((IW, IH), Image.LANCZOS), 0.6, 5)
        night = blizzard(Image.open(f"{R}/{key}_game_night.png").convert("RGB").resize((IW, IH), Image.LANCZOS))
        close = glow(Image.open(f"{R}/{key}_close_night.png").convert("RGB"), 1.0, 6).resize((CW, IH))
        imgs = [(day, "day, game camera"), (night, "night, blizzard, game camera"), (close, "close-up, night")]
    x = PAD
    for k, (im, lb) in enumerate(imgs):
        sheet.paste(im, (x, y)); d.rectangle([x, y, x + 10 + 10 * len(lb), y + 26], fill=(0, 0, 0)); d.text((x + 5, y + 3), lb, fill=(205, 205, 205), font=fK)
        nm = f"{key}{st}_{k}.jpg"; im.save(f"{D}/{nm}", quality=88); rows.append(nm); x += im.width + 14
    col = (236, 150, 44) if st else (240, 240, 240)
    if st: d.rectangle([PAD - 6, y - 6, W - PAD + 6, y + IH + 6], outline=col, width=3)
    d.text((PAD, y + IH + 14), title, fill=col, font=fH)
    d.text((PAD, y + IH + 56), how, fill=(222, 224, 228), font=fS)
    d.text((PAD, y + IH + 90), con, fill=(150, 156, 166), font=fS)
    y += IH + 180
sheet.save(f"{D}/back_readout_v02.png"); sheet.save(f"{D}/back_readout_v02.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>BACK-1 back read-out v02</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.r{display:flex;gap:8px;flex-wrap:wrap}.r img{max-height:300px;max-width:100%}.c{color:#9aa0aa}</style>",
     "<h1>BACK-1 v02: life, warmth and stamina on the back</h1>",
     "<p class=c>Rows A-D: life 70 % with food refilling, warmth 45 %, stamina 30 %. Warmth = amber, life = white, stamina = no colour. Camera = the game's follow camera. Night is lit only by the read-out and a faint moon; the blizzard is painted on. Grey Body A in Blender Eevee.</p>"]
for i, (key, st, title, how, con) in enumerate(OPT):
    h.append(f"<h2>{title}</h2><p>{how}</p><p class=c>{con}</p><div class=r>" + "".join(f"<img src='back_readout_v02/{key}{st}_{k}.jpg'>" for k in range(3)) + "</div>")
open("ArtSource/Board/Cold/back_readout_v02.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok")
