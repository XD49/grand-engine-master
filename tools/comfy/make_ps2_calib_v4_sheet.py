# Board sheet for art-ps2-calib round 4: how grime was put on (round 3) vs now (round 4). Art Director, 2026-12-01.
# Run: python tools/comfy/make_ps2_calib_v4_sheet.py   (after make_ps2_tex_grime4.py -- render)
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
CAL = os.path.join(ROOT, "ArtSource", "Concept", "T19_Calib")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - PS2 calib v4 how grime is put on.png")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
W, H = 1600, 900
img = Image.new("RGB", (W, H), (34, 32, 34)); d = ImageDraw.Draw(img)
crop = (150, 60, 350, 270)                                   # the near tower, PS2 pixels shown 2.5x
for i, (v, title, lines) in enumerate((
        ("v10", "Round 3: floating", ["Grime = a shader darkening by height", "plus big noise: it ignores the shape.",
                                      "Drips = separate quads 1.5 cm off", "the wall: they read as stickers."]),
        ("v11", "Round 4: baked in", ["One dirt map per model, baked from", "its own shape: corners, under ledges,",
                                     "the foot where it meets the ground,", "streaks down walls, worn outer edges."]))):
    x = 20 + i * 540
    im = Image.open(os.path.join(CAL, "T19_P_ingame_%s.png" % v)).convert("RGB").crop(crop).resize((500, 525), Image.NEAREST)
    img.paste(im, (x, 90)); d.rectangle([x - 3, 87, x + 503, 618], outline=(255, 176, 74) if i else (120, 116, 112), width=3)
    d.text((x, 30), title, font=F(32), fill=(255, 176, 74) if i else (240, 236, 228))
    for j, t in enumerate(lines): d.text((x, 640 + j * 32), t, font=F(22, False), fill=(240, 236, 228))
dm = Image.open(os.path.join(CAL, "tex", "v11", "DIRT_Dirt_0.png")).convert("RGB").resize((480, 480), Image.NEAREST)
img.paste(dm, (1100, 90)); d.text((1100, 30), "The tower's dirt map", font=F(32), fill=(240, 236, 228))
for j, t in enumerate(["512 px, 16 grey levels, point-filtered.", "Multiplied over the tiling texture,",
                       "like a PS2 lightmap or vertex colours.", "Rocks get 128 px. No decals any more."]):
    d.text((1100, 640 + j * 32), t, font=F(22, False), fill=(240, 236, 228))
d.text((20, H - 40), "Same camera, models and light as round 3. Only the grime method changed.", font=F(18, False), fill=(200, 196, 190))
img.save(OUT); print("WROTE", OUT)
