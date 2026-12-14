# BACK-1 v03 board: 5 options (A-D + E, the Lead's candidate), each with normal day, normal night, and the bad moment at night,
# game follow camera (FollowCamera: boom 1.85 m, pivot 1.8 up + 0.4 right, vertical FOV 70, pitch 12), blizzard painted on.
# Run (repo root): python -I -X utf8 tools/art/back_readout_board_v03.py
import os, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageFont
D = "ArtSource/Board/Cold/back_readout_v03"; R = D + "/renders"; random.seed(11)
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
OPT = [
 ("A", "A. Three sight glasses in one steel plate",
  "Wide amber glass = warmth, thin white glass = life (dim top = food), thin plain glass = stamina.",
  "Bad moment: warmth glass a sliver, life a short white stub; reads as an amount. Con: the unlit stamina glass is invisible at night."),
 ("B", "B. Machine signs: heater window, heartbeat lamp, valve rings + steam",
  "Amber window = warmth (dims and reddens), white collar lamp beating = life, lit grey valve rings + steam = stamina; sound: hiss, panting.",
  "Bad moment: speaks by going dark; only the racing lamp is left (shot on a beat). Weakest bad read."),
 ("C", "C. A halo ring behind the shoulders",
  "Outer amber arc = warmth, middle white arc = life (dim run-on = food), inner plain arc = stamina.",
  "Bad moment: two short arcs on a dark ring; reads as an amount. Con: a round UI gauge in metal; unlit stamina arc invisible at night."),
 ("D", "D. The gear itself: tank coils, strap lamps, lit pack fan + breath",
  "Tank coils lit from the bottom = warmth, two white strap lamps = life, glowing pack fan + breath = stamina; sound: fan whine, panting.",
  "Bad moment: one dim coil and two dim lamps; little to read. Coils are half hidden from this camera."),
 ("E", "E. Lead's candidate: two glasses (warmth + life), stamina by the body: lit pack fan + breath",
  "Wide amber glass = warmth, thin white glass = life (dim top = food); the grey-lit pack fan and breath = stamina; sound: fan whine, panting.",
  "Bad moment: amounts still read in the glasses, the fan goes dark = stamina empty. Con: empty stamina is shown by an absence (dark fan, no breath)."),
]
def glow(im, k=1.0, r=6):
    hsv = im.convert("HSV"); h, s, v = hsv.split()
    m = ImageChops.multiply(v.point(lambda x: 255 if x > 110 else 0), ImageChops.lighter(s.point(lambda x: 255 if x > 120 else 0), v.point(lambda x: 255 if x > 200 else 0)))
    g = Image.composite(im, Image.new("RGB", im.size), m).filter(ImageFilter.GaussianBlur(r))
    return ImageChops.screen(im, g.point(lambda x: int(x * k * 0.7)))
def blizzard(im):
    W, H = im.size; im = glow(im, 1.3, 10); im = glow(im, 0.6, 3)
    im = Image.blend(im, Image.new("RGB", im.size, (30, 35, 44)), 0.30)
    o = Image.new("L", im.size, 0); d = ImageDraw.Draw(o)
    for _ in range(int(W * H / 700)):
        x, y = random.uniform(0, W), random.uniform(0, H); L = random.uniform(5, 24); a = random.randint(40, 170)
        d.line([(x, y), (x - L * 0.9, y + L * 0.45)], fill=a, width=random.choice((1, 1, 2)))
    return Image.composite(Image.new("RGB", im.size, (190, 198, 210)), im, o.filter(ImageFilter.GaussianBlur(0.8)))
IW, IH, CW, PAD, G = 560, 315, 270, 30, 14
W = PAD * 2 + IW * 3 + CW * 2 + G * 4
sheet = Image.new("RGB", (W, 190 + len(OPT) * (IH + 165) + 560), (24, 26, 30)); d = ImageDraw.Draw(sheet)
d.text((PAD, 24), "BACK-1 v03: life, warmth, stamina on the back: 5 options, normal and the bad moment", fill=(240, 240, 240), font=fT)
d.text((PAD, 82), "Normal: life 70 % + food refilling, warmth 45 %, stamina 30 %.   Bad moment: life 20 %, warmth 5 %, stamina 0, night.   Warmth = amber, life = white, stamina = no colour.", fill=(170, 176, 186), font=fS)
d.text((PAD, 116), "Camera = the game's follow camera (FollowCamera: boom 1.85 m, pivot 1.8 m up + 0.4 m right, FOV 70, pitch 12).  Night: only the read-out lights + a faint moon; blizzard painted on.", fill=(130, 136, 146), font=fK)
d.text((PAD, 142), "Grey Body A in Blender Eevee, not Unity. Body frost (always on in game) is not drawn. Columns: day | night | BAD night | close night | close BAD.", fill=(130, 136, 146), font=fK)
y = 190; os.makedirs(D, exist_ok=True); page = []
for key, title, how, con in OPT:
    ld = lambda n: Image.open(f"{R}/{key}_{n}.png").convert("RGB")
    ims = [(glow(ld("game_day").resize((IW, IH), Image.LANCZOS), 0.6, 4), "day"),
           (blizzard(ld("game_night").resize((IW, IH), Image.LANCZOS)), "night, blizzard"),
           (blizzard(ld("game_bad_night").resize((IW, IH), Image.LANCZOS)), "BAD, night, blizzard"),
           (glow(ld("close_night"), 1.0, 6).resize((CW, IH)), "close, night"),
           (glow(ld("close_bad_night"), 1.0, 6).resize((CW, IH)), "close, BAD")]
    x = PAD; names = []
    for k, (im, lb) in enumerate(ims):
        sheet.paste(im, (x, y)); d.rectangle([x, y, x + 10 + 10 * len(lb), y + 24], fill=(0, 0, 0)); d.text((x + 5, y + 2), lb, fill=(205, 205, 205), font=fK)
        nm = f"{key}_{k}.jpg"; im.save(f"{D}/{nm}", quality=88); names.append(nm); x += im.width + G
    col = (236, 150, 44) if key == "E" else (240, 240, 240)
    if key == "E": d.rectangle([PAD - 6, y - 6, W - PAD + 6, y + IH + 6], outline=col, width=3)
    d.text((PAD, y + IH + 12), title, fill=col, font=fH)
    d.text((PAD, y + IH + 52), how, fill=(222, 224, 228), font=fS)
    d.text((PAD, y + IH + 84), con, fill=(150, 156, 166), font=fS)
    page.append((title, how, con, names)); y += IH + 165
# last row: the bad moment at 1:1 pixels of a 1080p screen (the rows above show the frame at about 30 %), blizzard on
d.text((PAD, y), "The bad moment at 1:1 pixels of a 1080p screen, night, blizzard (the frames above are shown at about 30 %)", fill=(236, 150, 44), font=fH)
x = PAD
for key, *_ in OPT:
    im = Image.open(f"{R}/{key}_game_bad_night.png").convert("RGB").resize((1920, 1080), Image.LANCZOS).crop((560, 520, 960, 1020))
    im = blizzard(im).resize((430, 500)) if False else blizzard(im)
    sheet.paste(im, (x, y + 46)); d.rectangle([x, y + 46, x + 40, y + 72], fill=(0, 0, 0)); d.text((x + 8, y + 49), key, fill=(230, 230, 230), font=fK)
    im.save(f"{D}/{key}_bad_1to1.jpg", quality=88); x += 400 + 22
sheet.save(f"{D}/back_readout_v03.png"); sheet.save(f"{D}/back_readout_v03.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>BACK-1 back read-out v03</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.r{display:flex;gap:8px;flex-wrap:wrap}.r img{max-height:240px;max-width:100%}.c{color:#9aa0aa}</style>",
     "<h1>BACK-1 v03: life, warmth and stamina on the back</h1>",
     "<p class=c>Normal: life 70 % + food, warmth 45 %, stamina 30 %. Bad moment: life 20 %, warmth 5 %, stamina 0, night. Pictures: day, night, BAD night, close night, close BAD. Game follow camera; night lit only by the read-out; blizzard painted on; grey Body A in Blender Eevee; body frost not drawn.</p>"]
for title, how, con, names in page:
    h.append(f"<h2>{title}</h2><p>{how}</p><p class=c>{con}</p><div class=r>" + "".join(f"<img src='back_readout_v03/{n}'>" for n in names) + "</div>")
h.append("<h2>The bad moment at 1:1 pixels of a 1080p screen, night, blizzard</h2><div class=r>" + "".join(f"<img src='back_readout_v03/{k}_bad_1to1.jpg'>" for k in "ABCDE") + "</div>")
open("ArtSource/Board/Cold/back_readout_v03.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok", W)
