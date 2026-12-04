"""Knocker director reference v01: finish the picked Codex images into the two named outputs (refuses to overwrite).
  knocker_director_hires_v01.png   <- _codex/kdref_hires_a_v01.png, 2x Lanczos (1024x1536 -> 2048x3072), + AI label strip
  knocker_director_3view_v01.png   <- _codex/kdref_3view_b_v01.png, 2x Lanczos (1536x1024 -> 3072x2048), + view labels, height lines, AI label
The upscale adds no new detail: Codex output tops out at 1536 px on the long side.
Run with the ComfyUI venv python (Pillow) from this folder.
"""
import os, sys
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); CX = os.path.join(HERE, "..", "..", "..", "_codex")
OUT_H, OUT_3 = os.path.join(HERE, "knocker_director_hires_v01.png"), os.path.join(HERE, "knocker_director_3view_v01.png")
for p in (OUT_H, OUT_3):
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
F = ImageFont.load_default(size=40); FS = ImageFont.load_default(size=30)
AI = "AI image (Codex image gen) redrawn from the director's Knocker A concept. Reference only; upscaled 2x, no added detail."
def strip(im, txt, dark=True):
    d = ImageDraw.Draw(im); h = 56; d.rectangle((0, im.height - h, im.width, im.height), fill=(20, 20, 24) if dark else (60, 60, 64))
    d.text((20, im.height - h + 12), txt, fill=(235, 230, 215), font=FS); return im
# hi-res
im = Image.open(os.path.join(CX, "kdref_hires_a_v01.png")).convert("RGB"); im = im.resize((im.width * 2, im.height * 2), Image.LANCZOS)
strip(im, AI).save(OUT_H); print("WROTE", OUT_H, im.size)
# 3-view
im = Image.open(os.path.join(CX, "kdref_3view_b_v01.png")).convert("RGB"); im = im.resize((im.width * 2, im.height * 2), Image.LANCZOS)
d = ImageDraw.Draw(im); G = 1556; TOP = 370; MAN = 1166                        # ground line, spike tips, man's head (2x px, measured on the image)
for x, lab in ((330, "FRONT"), (1250, "SIDE (hammer-arm side)"), (2060, "BACK")): d.text((x, 150), lab, fill=(30, 30, 34), font=F)
for y, lab in ((TOP, "spike tips  ~%.1f m" % (1.8 * (G - TOP) / (G - MAN))), (MAN, "1.8 m"), (G, "ground 0")):
    d.line((40, y, im.width - 40, y), fill=(120, 120, 128), width=2); d.text((im.width - 330, y + (8 if y == G else -40)), lab, fill=(60, 60, 66), font=FS)
d.text((40, 1700), "Same scale and height in every view. Pose: relaxed, arms hanging as in the director's image. A wide A-pose try was dropped: it came out at the wrong scale (3.6x the man).", fill=(40, 40, 44), font=FS)
strip(im, AI, dark=False).save(OUT_3); print("WROTE", OUT_3, im.size)
