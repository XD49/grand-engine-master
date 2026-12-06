# Board card picture: what a Siphon can take (A = ore tray too, B = belts and drills only). python this <out.jpg>
import sys
from PIL import Image, ImageDraw, ImageFont
W, H = 1600, 900
im = Image.new("RGB", (W, H), (22, 24, 28)); d = ImageDraw.Draw(im)
def F(s, b=True):
    try: return ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
    except Exception: return ImageFont.load_default()
SAFE, TAKE, INK, DIM = (70, 120, 90), (220, 60, 45), (236, 228, 206), (150, 150, 150)
def box(x, y, w, h, col, title, sub, fill=None):
    d.rounded_rectangle((x, y, x + w, y + h), 10, outline=col, width=5, fill=fill or (34, 37, 44))
    d.text((x + 14, y + 10), title, font=F(24), fill=INK); d.text((x + 14, y + 42), sub, font=F(19, False), fill=DIM)
def panel(x0, name, tray_take, loss):
    d.text((x0, 70), name, font=F(34), fill=INK)
    # the Engine face
    d.rectangle((x0, 140, x0 + 700, 300), fill=(60, 62, 68)); d.text((x0 + 16, 150), "THE ENGINE (face)", font=F(22), fill=DIM)
    box(x0 + 40, 190, 290, 96, SAFE, "Fuel chamber  12 coal", "SAFE  (keeps the fire)")
    box(x0 + 370, 190, 290, 96, TAKE if tray_take else SAFE, "Ore tray  24 ore", "TAKEN" if tray_take else "SAFE", (70, 30, 26) if tray_take else None)
    box(x0 + 40, 340, 290, 96, SAFE, "Your pack  up to 2,000", "SAFE  (they never hunt you)")
    box(x0 + 370, 340, 290, 96, TAKE, "Loose heaps, chests", "TAKEN  (a tidy yard has none)", (70, 30, 26))
    box(x0 + 40, 470, 290, 96, TAKE, "Drill buffer  ~5", "TAKEN", (70, 30, 26))
    box(x0 + 370, 470, 290, 96, TAKE, "Loaded belts  0-50", "TAKEN  (only if backed up)", (70, 30, 26))
    d.text((x0, 610), "Raid 1 costs (24 Siphons):", font=F(26), fill=INK)
    for i, l in enumerate(loss): d.text((x0, 650 + i * 38), l, font=F(24, False), fill=INK)
d.text((40, 16), "What can a Siphon take?", font=F(40), fill=(242, 178, 38))
panel(60, "A  Ore tray too (recommended)", True, ["Tidy player who ignores the face: ~24 ore + the belt", "First-timer: ~45 ore and coal (about 5 clips' worth)", "Best player: 0, by holding the Engine face"])
panel(840, "B  Belts and drills only", False, ["Tidy player: ~5. The thieves leave empty", "First-timer: 5-60, only if his belt backed up", "Raid 1 is then a 2-Kindler fight only"])
d.line((800, 70, 800, 860), fill=(70, 70, 76), width=2)
d.rectangle((60, 820, 90, 850), outline=TAKE, width=5); d.text((100, 822), "red = a Siphon can take it", font=F(22, False), fill=INK)
d.rectangle((420, 820, 450, 850), outline=SAFE, width=5); d.text((460, 822), "green = safe", font=F(22, False), fill=INK)
im.save(sys.argv[1], quality=90)
