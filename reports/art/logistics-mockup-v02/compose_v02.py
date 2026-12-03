"""Logistics mock-up v02: one review sheet of the three options (third person at 0 s and 2.5 s, plus the build-mode iso at 0 s).
Run (ComfyUI venv python, Pillow) in this folder. Writes (refuses to overwrite): logistics_mockup_v02_sheet.png"""
import os, sys
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "logistics_mockup_v02_sheet.png")
if os.path.exists(OUT): sys.exit("exists: never overwrite")
LAB = {"A": "A  buckets on an overhead cable", "B": "B  carts on rails, tunnel portals", "C": "C  bin, pour chutes, wagon, yard crane"}
S = Image.new("RGB", (640 * 3, 22 + 360 * 2 + 400), (24, 22, 22)); d = ImageDraw.Draw(S)
for i, o in enumerate("ABC"):
    x = i * 640; d.text((x + 8, 5), LAB[o] + "   (third person 0 s / 2.5 s, iso build mode)", fill=(235, 220, 190))
    S.paste(Image.open(os.path.join(HERE, "frames_v02_%s" % o, "f000.png")).convert("RGB"), (x, 22))
    S.paste(Image.open(os.path.join(HERE, "frames_v02_%s" % o, "f037.png")).convert("RGB"), (x, 22 + 360))
    S.paste(Image.open(os.path.join(HERE, "iso_v02_%s.png" % o)).convert("RGB"), (x, 22 + 720))
S.save(OUT); print("WROTE", OUT, S.size)
