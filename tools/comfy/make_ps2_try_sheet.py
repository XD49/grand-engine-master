# Board sheet for #32: the approved PS2 look (round 4) tried on the engine, the buildings and Home. Art, 2026-12-01.
# Run: python tools/comfy/make_ps2_try_sheet.py   (after tools/blender/make_ps2_tex_try.py)
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
C = os.path.join(ROOT, "ArtSource", "Concept", "T19_Calib")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG = (255, 176, 74), (240, 236, 228), (34, 32, 34)
def ld(p, w, h): return Image.open(p).convert("RGB").resize((w, h), Image.NEAREST)   # nearest: keep the PS2 pixels
def cap(d, xy, t, s=18, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
img = Image.new("RGB", (1600, 900), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "PS2 look (round 4) on other models and places: without dirt | with the baked dirt map", font=F(28), fill=ORANGE)
W, H = 500, 282
for r, (n, t) in enumerate((("engine", "Engine (P1 grey box), from the ground"), ("factory", "Buildings: drill, 2 smelters, walls"),
                            ("home", "Home from the factory camera (iso 35/45)"))):
    y = 56 + r * (H + 10)
    for c, tag in enumerate(("clean", "dirt")):
        img.paste(ld(os.path.join(C, "try", "T32_%s_%s_v12.png" % (n, tag)), W, H), (8 + c * (W + 8), y))
    cap(d, (16, y + 8), t); cap(d, (16 + W + 8, y + 8), "+ baked dirt", 18, ORANGE)
x0 = 1030
d.text((x0, 58), "Approved round 4 (towers)", font=F(20), fill=ORANGE)
img.paste(ld(os.path.join(C, "T19_P_ingame_v11.png"), 550, 310), (x0, 88))
for j, t in enumerate(("Same method, nothing new added:", "- 128 px photo tiles, wear, 16 colours,", "  point-filtered (no smoothing)",
                       "- one dirt map baked per model:", "  corners, ground splash, soot streaks,", "  lighter worn edges",
                       "- same cold dusk light and haze", "", "Each model keeps its own colour.", "Engine and buildings are still grey boxes,",
                       "so shapes are blocky; the look carries over.", "", "Seen here: big flat walls want 1 more", "dirt step (larger streaks) at 1.5x scale.")):
    d.text((x0, 420 + j * 31), t, font=F(20, False), fill=TXT)
img.save(os.path.join(IMG, "Art - PS2 look on other models.png")); print("sheet done")
