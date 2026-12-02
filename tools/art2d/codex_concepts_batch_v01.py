"""GM's concepts: Art pass (scene mode) + a contact sheet per batch. 2D only (Pillow), no GPU.

Run: python tools/art2d/codex_concepts_batch_v01.py <first> <last>      e.g. 1 10  (numbers are batch slots, see below)
     python tools/art2d/codex_concepts_batch_v01.py --nums 2 4 8 11 13 17 33 34 35 38 --tag starred

Input: raw Codex images _codex/codex_concept_NN_<slug>_v01.png (made from _codex/concepts-40-v01.json).
Art pass, scene mode: the creature palette of codex_artpass_v02.py has no frost-white or sky-grey, so scenes get
their OWN 16-colour palette (fast octree, which keeps brass gold, + the held lights; no dither), then the same steps as v02: box-shrink (1 texel = 3 px),
mode filter on the colour indices, dark edge lines, NEAREST upscale. Lights are held, only in the concepts that show them (13, 14, 15, 16, 31, 34, 38; 31 = the Glowplug tell #FF7040); far point lights (34) are found at full size first: texels close to the amber
lantern #FFB04A, the Knocker slit #FF3B2E, and the firebox violet #A86CFF snap to them (tight match).
Output: reports/art/codex/concepts/codex_concept_NN_<slug>_v01.png and
        reports/art/codex/concepts/codex_concepts_contact_<tag>_v01.png. Exits if an output exists.
"""
import glob
import json
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RAW = os.path.join(ROOT, "_codex")
OUTD = os.path.join(ROOT, "reports", "art", "codex", "concepts")
AMBER, SLIT, VIOLET, TELL = (0xFF, 0xB0, 0x4A), (0xFF, 0x3B, 0x2E), (0xA8, 0x6C, 0xFF), (0xFF, 0x70, 0x40)
# Lights are held ONLY in the concepts that show them (brass highlights sit close to amber); never the Master's yellow.
HELD_BY_CONCEPT = {13: [AMBER, VIOLET], 14: [AMBER], 15: [AMBER], 16: [AMBER], 31: [TELL], 34: [AMBER, SLIT], 38: [AMBER]}
# Point lights: lights only a few raw pixels big (far lanterns) vanish in the box-shrink, so they are found at full size
# and any texel holding one becomes that light. Only where asked (34: lanterns in the fog).
POINTS_BY_CONCEPT = {16: [AMBER], 34: [AMBER]}
SHRINK = 3
MODE = 3   # mode filter size on the colour indices; 1 = off (codex_scene_artpass_v01.py --nomode keeps small rivets)


def scene_pass(im, held_cols=(), point_cols=()):
    im = im.convert("RGB")
    w, h = im.size
    small = im.resize((w // SHRINK, h // SHRINK), Image.BOX)
    a = np.array(small).astype(np.int16)
    held = np.zeros(a.shape[:2], bool)
    full = np.array(im).astype(np.int16)[: a.shape[0] * SHRINK, : a.shape[1] * SHRINK]
    for c in point_cols:
        m = np.abs(full - np.array(c)).sum(-1) < 120
        m = m.reshape(a.shape[0], SHRINK, a.shape[1], SHRINK).any(axis=(1, 3))
        a[m] = c
        held |= m
    for c in held_cols:
        m = np.abs(a - np.array(c)).sum(-1) < 40  # tight, so fire orange is not pulled to lantern amber
        a[m] = c
        held |= m
    small = Image.fromarray(a.astype(np.uint8))
    q = small.quantize(colors=16 - len(held_cols), method=Image.FASTOCTREE, dither=Image.NONE)
    pal = q.getpalette()[: 3 * (16 - len(held_cols))]
    pal += [v for c in held_cols for v in c]
    pimg = Image.new("P", (1, 1)); pimg.putpalette(pal + [0] * (768 - len(pal)))
    q = small.quantize(palette=pimg, dither=Image.NONE)
    if MODE > 1:
        q = q.filter(ImageFilter.ModeFilter(MODE))
    out = np.array(q.convert("RGB")).astype(np.int16)
    out[held] = a[held]  # lights stay exactly on their colour
    # lines only where flat colour areas meet with a big step in brightness (no grain streaks)
    lum = Image.fromarray(np.clip(out, 0, 255).astype(np.uint8)).convert("L").filter(ImageFilter.FIND_EDGES)
    edge = (np.array(lum) > 150) & ~held
    out[edge] = (out[edge] * 0.35).astype(np.int16)
    res = Image.fromarray(np.clip(out, 0, 255).astype(np.uint8))
    return res.resize((res.width * SHRINK, res.height * SHRINK), Image.NEAREST)


def main():
    args = sys.argv[1:]
    tag = None
    if "--tag" in args:
        i = args.index("--tag"); tag = args[i + 1]; del args[i:i + 2]
    if args and args[0] == "--nums":
        nums = [int(x) for x in args[1:]]
    else:
        nums = list(range(int(args[0]), int(args[1]) + 1))
    tag = tag or "%02d-%02d" % (nums[0], nums[-1])
    ideas = {c["n"]: c for c in json.load(open(os.path.join(RAW, "concepts-40-v01.json"), encoding="utf-8"))["ideas"]}
    os.makedirs(OUTD, exist_ok=True)
    sheet_out = os.path.join(OUTD, "codex_concepts_contact_%s_v01.png" % tag)
    if os.path.exists(sheet_out):
        sys.exit("exists: " + sheet_out)
    done = []
    for n in nums:
        raws = glob.glob(os.path.join(RAW, "codex_concept_%02d_*_v01.png" % n))
        if not raws:
            print("missing raw for", n); continue
        out = os.path.join(OUTD, os.path.basename(raws[0]))
        if os.path.exists(out):
            print("kept existing", os.path.basename(out))
        else:
            scene_pass(Image.open(raws[0]), HELD_BY_CONCEPT.get(n, []), POINTS_BY_CONCEPT.get(n, [])).save(out)
            print("wrote", os.path.basename(out))
        done.append((n, out))

    F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
    TW, TH, COLS = 600, 400, 5
    rows = (len(done) + COLS - 1) // COLS
    W, H = 40 + COLS * (TW + 20) + 20, 110 + rows * (TH + 90) + 50
    img = Image.new("RGB", (W, H), (34, 34, 36))
    d = ImageDraw.Draw(img)
    d.text((40, 20), "GM's 40 concepts, %s v01: one picture each (Codex base + Art pass)" % ("starred 10" if tag == "starred" else "the other 30, " + tag),
           font=F(34, True), fill=(242, 166, 70))
    d.text((40, 66), "Ideas only, PROPOSED. Scene Art pass: own 16 colours per picture, lights held, 1 texel = 3 px, chunky lines. Prompts in reports/Art - source log.md.",
           font=F(18), fill=(160, 160, 160))
    for k, (n, p) in enumerate(done):
        x, y = 40 + (k % COLS) * (TW + 20), 110 + (k // COLS) * (TH + 90)
        img.paste(Image.open(p).convert("RGB").resize((TW, TH), Image.NEAREST), (x, y))
        d.rectangle([x, y, x + TW, y + TH], outline=(70, 70, 74), width=2)
        c = ideas[n]
        d.text((x, y + TH + 8), "%02d  %s%s" % (n, c["name"], "  *" if c.get("star") else ""), font=F(20, True), fill=(242, 166, 70))
        d.text((x, y + TH + 36), "%s; feeds %s" % (c["category"], c["feeds"]), font=F(15), fill=(160, 160, 160))
        d.text((x, y + TH + 58), os.path.basename(p), font=F(13), fill=(130, 130, 130))
    d.text((40, H - 40), "Script: tools/art2d/codex_concepts_batch_v01.py. Source list: GM's concepts-40-v01. * = starred by GM.",
           font=F(15), fill=(160, 160, 160))
    img.save(sheet_out)
    print("wrote", sheet_out, img.size)


if __name__ == "__main__":
    main()
