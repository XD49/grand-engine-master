"""Writes on every still of HudGate.Stills what is set by hand (qa/DECISIONS.md: anything forced is written on the still).
Run it from the worktree's root after HudGate.Stills. A still that has its label is left alone; a changed label is written over the old one.
The label stands between the item bar and the right edge, where these stills show no HUD."""
import glob, os, sys
from PIL import Image, ImageDraw, ImageFont, PngImagePlugin

DIR = "reports/hud1/stills/"
SKY = {"1": "White day", "2": "Blizzard by day", "3": "Dark night", "4": "Night, by a fire", "5": "Night, by a fire", "6": "Blizzard by day"}
HAND = "warmth 100 before the shot, stamina 60"


def lines(name):
    n = name[0]
    world = "place, hour and weather"
    if n in "45":
        world += ", the fire"
    out = [SKY[n] + ". SET BY HAND for this still:", "- " + world]
    if n == "3":
        out.insert(1, "OPEN FAULT: the near snow stays pale at night, cause not known")
    if n in "26":
        out.append("- the night script (NightScene) is off")
    if n == "5":
        return out + ["- stamina 0, out of breath; warmth 100 earlier", "Top: the game's own values"]
    if n == "6":
        return out + ["- warmth 100 before the storm, then 25 s of it", "Frost and HUD: the game's own"]
    out.append("- " + HAND)
    if name.endswith("_real"):
        return out + ["Top: the game's own values"]
    hurts = "burning" if n == "4" else "frostbite"
    out.append("- signs: too heavy, oiled, wet, " + hurts + ", fed")
    out.append("- wanted line 60 %" + ("" if n == "1" else ", its light (locked on)"))
    out.append("- behind the wanted line: " + ("STEEL GUTTER" if name.endswith("_gutter") else "DARK SHADE"))
    return out


font = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 19)
bold = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 19)
for p in sorted(glob.glob(DIR + "*.png")):
    im = Image.open(p)
    old = im.info.get("label", "")
    if im.size != (1920, 1080):
        sys.exit(p + ": not 1920 x 1080")
    im = im.convert("RGB")
    t = lines(os.path.splitext(os.path.basename(p))[0])
    if old == " | ".join(t):
        print("has its label:", os.path.basename(p))
        continue
    if len(old.split(" | ")) > len(t):
        sys.exit(p + ": its old label is higher than the new one, make the still again")
    d = ImageDraw.Draw(im)
    w = max(d.textlength(s, font=bold) for s in t) + 24
    x, y = 1908 - w, 1068 - 25 * len(t) - 14
    d.rectangle((x, y, 1908, 1068), fill=(0, 0, 0))
    for i, s in enumerate(t):
        d.text((x + 12, y + 7 + 25 * i), s, font=font if i else bold, fill=(255, 255, 255))
    meta = PngImagePlugin.PngInfo()
    meta.add_text("label", " | ".join(t))
    im.save(p, pnginfo=meta)
    print("labelled:", os.path.basename(p), "from x", int(x))
