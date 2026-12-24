"""CLIFF-PG-1: writes on every still what is set by hand. Run once from the worktree's root after HudGate.CliffStills."""
import sys
from PIL import Image, ImageDraw, ImageFont, PngImagePlugin

DIR = "reports/climb/cliffpg1/"
SAME = ["- TEST WALL: stands here for the still only, it is not in the world", "- the hill behind and the end banks are stand-ins", "- place, hour and weather"]
STILLS = {
    "1_day_foot": ["White day, 14 m from the foot. SET BY HAND:"] + SAME,
    "2_day_120m": ["Calm day, about 120 m off (near pieces: the swap is at 210 m). SET BY HAND:"] + SAME,
    "4_night_foot": ["Dark night, 14 m from the foot. SET BY HAND:"] + SAME,
    "5_day_wayA_40m_along": ["Calm day, 25 m out, hand way A 40 m along the wall. SET BY HAND:"] + SAME + ["- the camera: not the player's view, 70 degrees wide as in Art's still"],
}
font = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 19)
bold = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 19)
for name, t in STILLS.items():
    p = DIR + name + ".png"
    im = Image.open(p)
    if im.info.get("label"):
        print("has its label:", name)
        continue
    im = im.convert("RGB")
    d = ImageDraw.Draw(im)
    w = max(d.textlength(s, font=bold) for s in t) + 24
    x, y = 1908 - w, 1068 - 25 * len(t) - 14
    d.rectangle((x, y, 1908, 1068), fill=(0, 0, 0))
    for i, s in enumerate(t):
        d.text((x + 12, y + 7 + 25 * i), s, font=font if i else bold, fill=(255, 255, 255))
    meta = PngImagePlugin.PngInfo()
    meta.add_text("label", " | ".join(t))
    im.save(p, pnginfo=meta)
    print("labelled:", name)
