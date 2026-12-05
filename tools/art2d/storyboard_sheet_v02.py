# Art (2026-12-06): rough storyboard tools. (1) cut a Codex 2x2 storyboard page into its 4 panels (found by the white gutters),
# (2) build contact sheets (3 x 2 frames, caption under each: item, beat, one line, tag).
# Usage: python tools/art2d/storyboard_sheet_v01.py cut <page.png> <out_prefix> <name1> <name2> <name3> <name4>
#        python tools/art2d/storyboard_sheet_v01.py sheet <frames.json> <out.png> <title>
#        frames.json = [{"file":..., "item":1, "beat":"P1", "cap":"...", "tag":"PLAYING"}, ...]
import sys, json, numpy as np
from PIL import Image, ImageDraw, ImageFont
def runs(mask):
    out, s = [], None
    for i, v in enumerate(list(mask) + [False]):
        if v and s is None: s = i
        if not v and s is not None:
            if i - s > 40: out.append((s, i))
            s = None
    return out
def cut(page, prefix, names):
    im = Image.open(page).convert("RGB"); a = np.asarray(im).astype(int).mean(-1)
    cols = runs((a < 235).mean(0) > 0.3); rows = runs((a < 235).mean(1) > 0.3)
    boxes = [(x0, y0, x1, y1) for (y0, y1) in rows for (x0, x1) in cols]
    assert len(boxes) == len(names), (rows, cols)
    for (x0, y0, x1, y1), n in zip(boxes, names):
        p = im.crop((x0 + 3, y0 + 3, x1 - 3, y1 - 3)); p.save("%s%s.png" % (prefix, n)); print(n, p.size)
def font(sz, bold=False):
    for f in (("arialbd.ttf" if bold else "arial.ttf"), "DejaVuSans.ttf"):
        try: return ImageFont.truetype(f, sz)
        except OSError: pass
    return ImageFont.load_default()
def sheet(js, out, title):
    fr = json.load(open(js, encoding="utf-8")); W, H, CAP, G, TOP = 640, 360, 64, 16, 56
    S = Image.new("RGB", (3 * W + 4 * G, TOP + 2 * (H + CAP) + 3 * G), (18, 18, 20)); d = ImageDraw.Draw(S)
    d.text((G, 16), title, fill=(225, 225, 225), font=font(24, True))
    TAGC = {"PLAYING": (120, 190, 120), "CUTSCENE": (220, 120, 110), "MIXED": (230, 190, 90)}
    for i, f in enumerate(fr):
        x = G + (i % 3) * (W + G); y = TOP + G + (i // 3) * (H + CAP + G)
        im = Image.open(f["file"]).convert("RGB"); r = max(W / im.width, H / im.height)
        im = im.resize((round(im.width * r), round(im.height * r)), Image.LANCZOS)
        im = im.crop(((im.width - W) // 2, (im.height - H) // 2, (im.width - W) // 2 + W, (im.height - H) // 2 + H)); S.paste(im, (x, y))
        d.text((x, y + H + 6), "%s   %s" % (f["item"], f["beat"]), fill=(240, 240, 240), font=font(20, True))
        tw = d.textlength(f["tag"], font=font(18, True)); d.text((x + W - tw, y + H + 7), f["tag"], fill=TAGC.get(f["tag"], (200, 200, 200)), font=font(18, True))
        d.text((x, y + H + 34), f["cap"], fill=(200, 200, 200), font=font(18))
    S.save(out); print("wrote", out, S.size)
if __name__ == "__main__":
    if sys.argv[1] == "cut": cut(sys.argv[2], sys.argv[3], sys.argv[4:])
    else: sheet(sys.argv[2], sys.argv[3], sys.argv[4])
