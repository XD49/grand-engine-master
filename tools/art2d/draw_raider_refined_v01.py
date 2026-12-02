"""Raider refined sheet v01 (Siphon A, Glowplug A, ...): turnaround + pose + build measures. Codex base + Art pass. 2D only, no GPU.

Run: python tools/art2d/draw_raider_refined_v01.py tools/art2d/raider_refined/siphon_a_v01.json
Same layout as draw_knocker_a_refined_v01.py, but the words come from the config:
  title, sub, turnaround, pose (Art pass v02 files in reports/art/codex/), crop [l, t, r, b] of the turnaround,
  view_labels (4) [+ label_x: raw px of each label], pose_labels [left, right] [+ pose_split: 0-1] [+ pose_crop], notes (lines; a line starting "Watch" is grey), raw, prompts, out.
Output: reports/board/img/<out> (exits if it exists).
"""
import json
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
C = json.load(open(sys.argv[1], encoding="utf-8"))
OUT = os.path.join(ROOT, "reports", "board", "img", C["out"])
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
ART = os.path.join(ROOT, "reports", "art", "codex")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)

turn = Image.open(os.path.join(ART, C["turnaround"])).convert("RGB").crop(tuple(C["crop"]))
pose = Image.open(os.path.join(ART, C["pose"])).convert("RGB")
if "pose_crop" in C:
    pose = pose.crop(tuple(C["pose_crop"]))

W = 2300
TW = W - 80
TH = int(turn.height * TW / turn.width)
PW = 1380
PH = int(PW * pose.height / pose.width)
NH = 40 + 27 * len(C["notes"])
H = 120 + TH + 20 + max(PH, NH) + 90
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((40, 20), C["title"], font=F(34, True), fill=AMBER)
d.text((40, 66), C["sub"], font=F(18), fill=SUB)

y = 110
img.paste(turn.resize((TW, TH), Image.NEAREST), (40, y))
d.rectangle([40, y, 40 + TW, y + TH], outline=(70, 70, 74), width=2)
sx = TW / turn.width
for i, t in enumerate(C["view_labels"]):
    lx = C["label_x"][i] - C["crop"][0] if "label_x" in C else 40 / sx + i * turn.width // 4
    d.text((40 + int(lx * sx), y + TH - 34), t, font=F(18, True), fill=AMBER)
y += TH + 20
img.paste(pose.resize((PW, PH), Image.NEAREST), (40, y))
d.rectangle([40, y, 40 + PW, y + PH], outline=(70, 70, 74), width=2)
d.text((50, y + 8), C["pose_labels"][0], font=F(18, True), fill=AMBER)
d.text((40 + int(PW * C.get("pose_split", 0.67)) + 10, y + 8), C["pose_labels"][1], font=F(18, True), fill=AMBER)

# optional "marks": [[panel "turn"|"pose", raw x, raw y, label], ...] -> numbered rings on the pictures (added for the Seizer v1 sheet)
for panel, mx, my, lab in C.get("marks", []):
    if panel == "turn":
        px, py = 40 + (mx - C["crop"][0]) * sx, 110 + (my - C["crop"][1]) * sx
    else:
        pc = C.get("pose_crop", [0, 0])
        ps = PW / pose.width
        px, py = 40 + (mx - pc[0]) * ps, y + (my - pc[1]) * ps
    r = 17
    d.ellipse((px - r - 3, py - r - 3, px + r + 3, py + r + 3), fill=(10, 10, 14))
    d.ellipse((px - r, py - r, px + r, py + r), fill=AMBER)
    tw = d.textlength(lab, font=F(20, True))
    d.text((px - tw / 2, py - 12), lab, font=F(20, True), fill=(10, 10, 14))

# optional "hidden": [[raw x, raw y, raw w, raw h, text], ...] on the turnaround -> dashed amber box where a part is hidden
# behind the body, with a short note under it (added for the Seizer v1 v02 sheet: the firebox door in the back view)
for hx, hy, hw, hh, txt in C.get("hidden", []):
    x0, y0 = 40 + (hx - C["crop"][0]) * sx, 110 + (hy - C["crop"][1]) * sx
    x1, y1 = x0 + hw * sx, y0 + hh * sx
    for (a, b, c, e) in ((x0, y0, x1, y0), (x1, y0, x1, y1), (x1, y1, x0, y1), (x0, y1, x0, y0)):
        n = max(1, int(max(abs(c - a), abs(e - b)) // 12))
        for k in range(0, n, 2):
            d.line((a + (c - a) * k / n, b + (e - b) * k / n, a + (c - a) * (k + 1) / n, b + (e - b) * (k + 1) / n), fill=AMBER, width=4)
    for j, line in enumerate(txt.split("\n")):
        tw = d.textlength(line, font=F(17, True))
        d.rectangle(((x0 + x1) / 2 - tw / 2 - 4, y1 + 8 + j * 22, (x0 + x1) / 2 + tw / 2 + 4, y1 + 30 + j * 22), fill=(10, 10, 14))
        d.text(((x0 + x1) / 2 - tw / 2, y1 + 9 + j * 22), line, font=F(17, True), fill=AMBER)

x = 40 + PW + 40
d.text((x, y), "Build measures (read off the turnaround)", font=F(22, True), fill=AMBER)
for i, t in enumerate(C["notes"]):
    d.text((x, y + 40 + i * 27), t, font=F(17), fill=SUB if t.startswith("Watch") else TXT)

d.text((40, H - 46), "Script: tools/art2d/draw_raider_refined_v01.py. Raw: %s (prompts %s in reports/Art - source log.md)." % (C["raw"], C["prompts"]),
       font=F(16), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size)
