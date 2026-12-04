"""Knocker A refined v01: the build guide for the Blender stage 1 model (Codex base + Art pass). 2D only, no GPU.

Inputs: reports/art/codex/codex_knocker_a_turnaround_artpass_v02.png, codex_knocker_a_pose_artpass_v02.png
(made by tools/art2d/codex_artpass_v02.py from the raw Codex images in _codex/).
Measures are read off the turnaround, with the soldier = 1.8 m (about 92 px per metre in the raw 1536 px image).
Output: reports/board/img/Art - Knocker A refined v01.png (exits if it exists).
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Knocker A refined v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
ART = os.path.join(ROOT, "reports", "art", "codex")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)

turn = Image.open(os.path.join(ART, "codex_knocker_a_turnaround_artpass_v02.png")).convert("RGB")
pose = Image.open(os.path.join(ART, "codex_knocker_a_pose_artpass_v02.png")).convert("RGB")
turn = turn.crop((0, 200, 1536, 760))  # the four views and the ground line; drop the empty sky and floor

W = 2300
TW = W - 80
TH = int(turn.height * TW / turn.width)
PW = 1380
PH = int(PW * 1024 / 1536)
H = 120 + TH + 60 + PH + 120
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((40, 20), "Knocker A refined v01: one giant hammer arm (DECIDED 12-03). Build guide for the Blender stage 1 model", font=F(34, True), fill=AMBER)
d.text((40, 66), "Codex base + Art pass v02 (16 colours + held lights, 1 texel = 2 px). Ideas only: the shapes are built in Blender, the colours come from our palette. No GPU used.", font=F(18), fill=SUB)

y = 110
img.paste(turn.resize((TW, TH), Image.NEAREST), (40, y))
d.rectangle([40, y, 40 + TW, y + TH], outline=(70, 70, 74), width=2)
for i, t in enumerate(["Front (soldier 1.8 m)", "Left side (claw side)", "Back: bare frame, the weak side", "3/4 front"]):
    d.text((40 + 60 + i * TW // 4, y + TH - 34), t, font=F(18, True), fill=AMBER)
y += TH + 20
img.paste(pose.resize((PW, PH), Image.NEAREST), (40, y))
d.rectangle([40, y, 40 + PW, y + PH], outline=(70, 70, 74), width=2)
d.text((50, y + 8), "Hammer swing: wind-up, slit flares #FF8A70", font=F(18, True), fill=AMBER)
d.text((40 + int(PW * 0.64), y + 8), "Slit + front plate close-up", font=F(18, True), fill=AMBER)

x = 40 + PW + 40
d.text((x, y), "Build measures (read off the turnaround)", font=F(22, True), fill=AMBER)
NOTES = [
    "Height ~5.3 m to the shoulder spikes; the slit ~3.1 m up.",
    "Hammer arm on its RIGHT: as tall as the body; spiked",
    "  hammer block ~1.4 m cube at the end, piston shaft",
    "  ~0.8 m thick, held down to the ground at rest.",
    "Claw arm on its LEFT: thin, two-pin claw, reaches knee.",
    "Front plate: hangs from the head rim to the knees,",
    "  ~1.4 m wide, riveted, torn lower edge. Guards the front.",
    "Head: dark round hood; slit is one thin bar, #FF3B2E.",
    "Back: no plate. Open frame, pipes, sack straps = weak.",
    "Sack + junk (rods, a small wheel) strapped high on back.",
    "Legs: short, thick, banded plates; wide stance.",
    "",
    "Low poly at 4 verts/m (creature rate); 64 px/m textures.",
    "Body #6A2E28 to #7A3A2E, worn #8A4A3A, rust #A45A3C;",
    "  sack #6E5A44; piston shaft dark steel. One light only.",
    "",
    "Watch: Codex views do not match 100% (sack size, spikes).",
    "Model from the front + back; the side is a guide only.",
]
for i, t in enumerate(NOTES):
    d.text((x, y + 40 + i * 27), t, font=F(17), fill=TXT if not t.startswith("Watch") else SUB)

d.text((40, H - 46), "Script: tools/art2d/draw_knocker_a_refined_v01.py. Raw: codex_knocker_a_turnaround_v01, codex_knocker_a_pose_v01 (prompts KA1, KA2 in reports/Art - source log.md).",
       font=F(16), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size)
