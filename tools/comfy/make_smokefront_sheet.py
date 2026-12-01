# Board card: R3 smoke front ("the Blow-by") looks A / B / C, stage 0. Art, 2026-12-02.
# Run after tools/blender/make_smokefront_s0.py (v01).
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "SmokeFront", "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
def ld(n, w, h, box):
    return Image.open(os.path.join(RD, "SF_%s_v01.png" % n)).convert("RGB").crop(box).resize((w, h), Image.LANCZOS)
def cap(d, xy, t, s=16, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)

img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Raid smoke front (\"the Blow-by\"): three looks for the same 40 m front, stage 0", font=F(26), fill=ORANGE)
W = 520
LOOKS = (("A", "A. Rolling bank", ("One dense dark wall of billows, 8-10 m tall,", "rolling its lip forward as the raid starts.",
                                   "Reads as weather. Width is clear up close,", "less so from the far side of the court.")),
         ("B", "B. Ground crawl + end stacks  (my pick)", ("Low fog 2-3 m high with tongues reaching in;", "two tall dark stacks mark the front's ends.",
                                                          "The width reads at a glance from anywhere,", "and raiders step out of the low fog.")),
         ("C", "C. Stack curtain", ("A row of leaning smoke columns 18-25 m tall", "over a thin base: like the engine venting.",
                                    "Reads from everywhere, even over the engine,", "but it fills the sky on big raids (2 fronts).")))
for i, (k, title, lines) in enumerate(LOOKS):
    x = 8 + i * (W + 8)
    img.paste(ld(k + "_iso", W, 246, (500, 380, 1600, 900)), (x, 50))
    img.paste(ld(k + "_pulpit", W, 282, (300, 250, 1500, 900)), (x, 302))
    cap(d, (x + 10, 58), "Game camera", 14); cap(d, (x + 10, 310), "From the Pulpit (3.9 m up, engine south face)", 14)
    d.text((x + 4, 594), title, font=F(19), fill=ORANGE if k == "B" else TXT)
    for j, t in enumerate(lines): d.text((x + 4, 622 + j * 21), t, font=F(15, False), fill=TXT)
y = 718
d.text((16, y), "Same for all three (Systems' R3 numbers)", font=F(18), fill=ORANGE)
for j, t in enumerate(("- Darker than the pale Cold Smoke all round the edge, so it reads from the court. Red blocks = raiders (scale only).",
                       "- Width 30 m on small raids, growing to 60 m late (30 + 1 m per 10 raid points); 10-15 m deep. Big raids: two 30 m fronts, at least 90 deg apart.",
                       "- Each surge it moves 30-60 deg along the edge (never the same spot twice). Tell: it forms and thickens, then rolls in; it thins at the warm ring.",
                       "- PS2 build: low-poly puffs with soft edges (no volumetric fog), so it is cheap on the target hardware.",
                       "- Why B: the end stacks tell you where to stand and which wall faces to cover. They also make the tell: they shoot up when",
                       "  the front forms, so you see the raid coming before the fog arrives.")):
    d.text((16, y + 30 + j * 23), t, font=F(15, False), fill=TXT)
d.text((16, 972), "Stage 0 (Eevee, grey boxes). Pick a look; colour, motion and the stack shape come next. Files: tools/blender/make_smokefront_s0.py, ArtSource/Environment/SmokeFront/.", font=F(14, False), fill=GREY)
p = os.path.join(IMG, "Art - Smoke front looks v0.png"); img.save(p); print("WROTE", p)
