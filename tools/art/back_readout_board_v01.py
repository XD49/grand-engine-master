# BACK-1 board: composes the back_readout_v01 renders into one sheet (PNG) + one HTML page.
# Night play shots get a painted blizzard (veil + driven snow) and a light glow; nothing else is painted on.
# Run (repo root): python -I -X utf8 tools/art/back_readout_board_v01.py
import os, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageFont
D = "ArtSource/Board/Cold/back_readout_v01"; R = D + "/renders"; random.seed(11)
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
OPT = [
 ("A", "Three sight glasses in one steel plate",
  "Wide amber glass = warmth, thin white glass = life with a dim top for food refilling, thin plain glass = stamina.",
  "Con: three bars side by side read like a HUD meter; at night only the lit two show, stamina disappears."),
 ("B", "Machine signs: heater window, heartbeat lamp, steam",
  "The heater window glows amber as warm as you are, the collar lamp beats white with your life (dim halo = food), the tanks puff steam = stamina.",
  "Con: no exact amount: glow and beat are read by feel, so the last 20 % needs sound and the body frost to warn."),
 ("C", "A halo ring behind the shoulders",
  "Outer amber arc = warmth, middle white arc = life with a dim run-on for food, inner plain arc = stamina.",
  "Con: the strongest read, but it is a round UI gauge made of metal; it breaks the silhouette and is the least 'real device'."),
 ("D", "The gear itself: tank coils, strap lamps, breath",
  "Heater coils round the two tanks light from the bottom up = warmth, two white strap lamps = life (dim ring = food), breath clouds = stamina.",
  "Con: the coils sit on the tank sides, so straight from behind they thin to a few amber dots."),
]
def glow(im, k=1.0, r=6):
    hsv = im.convert("HSV"); h, s, v = hsv.split()
    m = ImageChops.multiply(v.point(lambda x: 255 if x > 150 else 0), ImageChops.lighter(s.point(lambda x: 255 if x > 120 else 0), v.point(lambda x: 255 if x > 235 else 0)))
    g = Image.composite(im, Image.new("RGB", im.size), m).filter(ImageFilter.GaussianBlur(r))
    return ImageChops.screen(im, g.point(lambda x: int(x * k * 0.7)))  # screen, not add: amber stays amber
def blizzard(im):
    W, H = im.size; im = glow(im, 1.2, 9); im = glow(im, 0.6, 3)
    im = Image.blend(im, Image.new("RGB", im.size, (34, 40, 50)), 0.28)
    o = Image.new("L", im.size, 0); d = ImageDraw.Draw(o)
    for _ in range(int(W * H / 900)):
        x, y = random.uniform(0, W), random.uniform(0, H); L = random.uniform(4, 22); a = random.randint(50, 190)
        d.line([(x, y), (x - L * 0.9, y + L * 0.45)], fill=a, width=random.choice((1, 1, 2, 3)))
    o = o.filter(ImageFilter.GaussianBlur(0.8))
    return Image.composite(Image.new("RGB", im.size, (205, 212, 222)), im, o)
def scaled(path, night):
    im = Image.open(path).convert("RGB").resize((802, 1080), Image.LANCZOS)   # 1080 high = a 1080p screen's height
    return blizzard(im) if night else glow(im, 0.7, 5)
W = 2110; PAD = 30; ROWH = 600
sheet = Image.new("RGB", (W, 170 + 4 * (ROWH + 190)), (24, 26, 30)); d = ImageDraw.Draw(sheet)
d.text((PAD, 24), "BACK-1: life, warmth and stamina on the back, 4 options (v01)", fill=(240, 240, 240), font=fT)
d.text((PAD, 82), "Same state in every shot: life 70 % with food refilling, warmth 45 %, stamina 30 %.  Warmth = amber (fire colour), life = white, stamina = no colour.", fill=(170, 176, 186), font=fS)
d.text((PAD, 116), "Each row: follow camera by day, by night in a blizzard, the night frame at 1:1 pixels of a 1080p screen, and a close-up.  Grey Body A, Eevee, blizzard painted on.", fill=(130, 136, 146), font=fK)
os.makedirs(D, exist_ok=True); cells = []
y = 170
for key, title, how, con in OPT:
    day = scaled(f"{R}/{key}_play_day.png", False); night = scaled(f"{R}/{key}_play_night.png", True)
    crop = night.crop((251, 380, 551, 680)).resize((600, 600), Image.NEAREST)        # 300 px of the 1080p frame, shown 2x
    close = glow(Image.open(f"{R}/{key}_close_night.png").convert("RGB"), 1.0, 6).resize((514, 600))
    closed = glow(Image.open(f"{R}/{key}_close_day.png").convert("RGB"), 0.6, 4).resize((514, 600))
    th = lambda im: im.resize((446, 600), Image.LANCZOS)
    x = PAD
    for im in (th(day), th(night), crop, closed if False else close):
        sheet.paste(im, (x, y)); x += im.width + 14
    sheet.paste(closed.resize((514 // 2 - 7, 300)), (x - 514 - 14 + 0, y)) if False else None
    d.text((PAD, y + ROWH + 14), f"{key}. {title}", fill=(240, 240, 240), font=fH)
    d.text((PAD, y + ROWH + 58), how, fill=(222, 224, 228), font=fS)
    d.text((PAD, y + ROWH + 94), con, fill=(150, 156, 166), font=fS)
    lbl = ["day", "night, blizzard", "night 1:1 (shown 2x)", "close-up, night"]
    for i, xx in enumerate((PAD, PAD + 460, PAD + 920, PAD + 1534)):
        d.rectangle([xx, y, xx + 8 + 11 * len(lbl[i]), y + 26], fill=(0, 0, 0)); d.text((xx + 5, y + 3), lbl[i], fill=(200, 200, 200), font=fK)
    for nm, im in (("day", day), ("night", night), ("close_day", closed), ("close_night", close)): im.save(f"{D}/{key}_{nm}.jpg", quality=88); cells.append((key, nm))
    y += ROWH + 190
sheet.save(f"{D}/back_readout_v01.png"); sheet.convert("RGB").save(f"{D}/back_readout_v01.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>BACK-1 back read-out v01</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.r{display:flex;gap:8px;flex-wrap:wrap}.r img{height:340px;max-width:100%}.c{color:#9aa0aa}</style>",
     "<h1>BACK-1: life, warmth and stamina on the back, 4 options</h1>",
     "<p class=c>Same state in every shot: life 70 % with food refilling, warmth 45 %, stamina 30 %. Warmth = amber, life = white, stamina = no colour. Follow camera day, night in a blizzard, and close-ups. Grey Body A in Blender Eevee; the blizzard is painted on.</p>"]
for key, title, how, con in OPT:
    h.append(f"<h2>{key}. {title}</h2><p>{how}</p><p class=c>{con}</p><div class=r>" + "".join(f"<img src='back_readout_v01/{key}_{n}.jpg'>" for n in ("day", "night", "close_day", "close_night")) + "</div>")
open("ArtSource/Board/Cold/back_readout_v01.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok")
