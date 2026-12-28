"""Build ANIM-1 gate 3 contact sheets + GIFs from the frames anim_retarget.py rendered.
python tools/art/anim_g3_sheets.py <frames dir> <out dir> [names comma list] [file prefix]"""
import sys, glob, os
from PIL import Image, ImageDraw, ImageFont

FR, OUT = sys.argv[1], sys.argv[2]
F = ImageFont.truetype("arial.ttf", 20); FB = ImageFont.truetype("arial.ttf", 30)
NAMES = sys.argv[3].split(",") if len(sys.argv) > 3 else ["UAL mannequin (source)", "A  auto rig", "B  clean rig", "C2  closed rigid parts"]
PRE = sys.argv[4] if len(sys.argv) > 4 else "ANIM1_gate3_"
CW, CH = 1300, 520   # one rendered frame (lineup of 4)

def header(w, title):
    im = Image.new("RGB", (w, 90), (28, 28, 28)); d = ImageDraw.Draw(im)
    d.text((14, 8), title, fill=(255, 220, 120), font=FB)
    for v in range(w // CW):
        for i, n in enumerate(NAMES):
            d.text((v * CW + 540 + int((i - (len(NAMES) - 1) / 2) * 300), 58), n, fill=(230, 230, 230), font=F)
    return im

for clip in ("Idle_Loop", "Walk_Loop", "Jog_Fwd_Loop", "Sprint_Loop"):
    fr = sorted(glob.glob(f"{FR}/{clip}_front_*.png")); sd = sorted(glob.glob(f"{FR}/{clip}_side_*.png"))
    if not fr: continue
    n = len(fr); pick = [round(i * (n - 1) / 5) for i in range(6)]
    sheet = Image.new("RGB", (2 * CW, 90 + 6 * CH), (40, 40, 40))
    sheet.paste(header(2 * CW, f"ANIM-1 gate 3  {clip}  ({n} frames, in place)   left: front   right: side"), (0, 0))
    d = ImageDraw.Draw(sheet)
    for r, k in enumerate(pick):
        sheet.paste(Image.open(fr[k]).convert("RGB"), (0, 90 + r * CH)); sheet.paste(Image.open(sd[k]).convert("RGB"), (CW, 90 + r * CH))
        d.text((10, 90 + r * CH + 8), f"f{k + 1}", fill=(255, 220, 120), font=F)
    sheet.resize((sheet.width // 2, sheet.height // 2), Image.LANCZOS).save(f"{OUT}/{PRE}{clip}.jpg", quality=88)
    frames = []
    for a, b in zip(fr, sd):
        im = Image.new("RGB", (CW, CH // 2 + 45), (40, 40, 40))
        im.paste(header(CW, clip).resize((CW, 45)), (0, 0))
        im.paste(Image.open(a).convert("RGB").resize((CW // 2, CH // 2)), (0, 45)); im.paste(Image.open(b).convert("RGB").resize((CW // 2, CH // 2)), (CW // 2, 45))
        frames.append(im.convert("P", palette=Image.ADAPTIVE, colors=128))
    frames[0].save(f"{OUT}/{PRE}{clip}.gif", save_all=True, append_images=frames[1:], duration=33, loop=0, optimize=True)
    print(clip, n, "frames")
