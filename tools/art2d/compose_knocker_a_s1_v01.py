"""Knocker A stage 1 v01 board sheet: the four Blender renders (Eevee + ray tracing) side by side with the Master. 2D only.
In: ArtSource/Creatures/Knocker/renders/s1A_v01/KnA_s1_{front,side,back,threeq}_v01.png
Out: reports/board/img/Art - Knocker A s1 v01.png (exits if it exists)."""
import os, sys
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Knocker A s1 v01.png")
if os.path.exists(OUT): sys.exit("exists: " + OUT)
RD = os.path.join(ROOT, "ArtSource", "Creatures", "Knocker", "renders", "s1A_v01")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)
S = 560
names = [("front", "Front: front plate, slit ~3.1 m"), ("side", "Left side: claw arm, sack"), ("back", "Back: bare frame = the weak side"), ("threeq", "3/4 front, hammer side")]
W, H = 40 + 4 * (S + 16) + 24, 120 + S + 60 + 260
img = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(img)
d.text((40, 20), "Knocker A stage 1 v01: one giant hammer arm, claw arm kept (Blender, DECIDED 12-03)", font=F(34, True), fill=AMBER)
d.text((40, 66), "Low-poly stage 1 from the Knocker A refined build guide. Eevee + ray tracing, ortho, size B, the Master 1.8 m beside it. Flat palette colours; one light only, the slit #FF3B2E.", font=F(18), fill=SUB)
for i, (n, cap) in enumerate(names):
    x = 40 + i * (S + 16)
    img.paste(Image.open(os.path.join(RD, "KnA_s1_%s_v01.png" % n)).convert("RGB").resize((S, S), Image.LANCZOS), (x, 110))
    d.rectangle([x, 110, x + S, 110 + S], outline=(70, 70, 74), width=2)
    d.text((x, 110 + S + 10), cap, font=F(19, True), fill=AMBER)
y = 110 + S + 50
NOTES = [
    "Size: 5.3 m to the shoulder spikes (Master 1.8 m); body ~3.4 m wide with both arms. Slit 3.07-3.15 m up, one thin bar.",
    "Hammer arm (its right): spiked shoulder cap, banded housing, piston shaft 0.8 m thick, 1.4 m spiked block resting on the ground.",
    "Claw arm (its left): thin, two pins, reaches the knee (kept, director 12-03). Front plate 1.4 m wide, riveted, torn lower edge.",
    "Back: no plate; open bar frame over a dark core, pipes, the sack + rods + a small wheel strapped high. Short thick banded legs.",
    "Mesh: %s. Colours: body #7A3A2E / #6A2E28, worn #8A4A3A, hood #2A1A1C, sack #6E5A44.",
    "Next (stage 2): textures at 64 px/m with the PS2 pass, rig (hammer swing, claw), the ram knock-down test. Not in GrandEngine/Assets yet.",
]
STATS = open(os.path.join(RD, "stats.txt"), encoding="utf-8").read().strip()
for i, t in enumerate(NOTES):
    d.text((40, y + i * 30), "- " + (t % STATS if "%s" in t else t), font=F(18), fill=TXT)
d.text((40, H - 40), "Scripts: tools/blender/make_knocker_a_s1_v01.py, tools/art2d/compose_knocker_a_s1_v01.py. Blend: ArtSource/Creatures/Knocker/PH_KnockerA_s1_v01.blend (+ .fbx).", font=F(15), fill=SUB)
img.save(OUT); print("wrote", OUT, img.size)
