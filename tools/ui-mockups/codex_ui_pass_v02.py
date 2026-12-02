"""UI pass v02 for the Codex mix (cast plate's grime level + field tags' details and palette, brass edge caps, no hanging tag).
Same pass as v01 (crop 16:9, box to 960 x 540, 32 colours octree no dither, hold red #E8553C, point-scale x2).
Input: _codex/ui_mix<1|2>_<frame>_v02.png (raw, not tracked).
Output: reports/board/img/UI Designer - Codex UI mix<1|2> <frame> v02.png, the card sheet
"UI Designer - Codex UI mix card v02.png" and the close-up "UI Designer - Codex UI mix edging close-up v02.png". Exits if the card exists.
"""
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from codex_ui_pass_v01 import OUT, RAW, FRAMES, font, ui_pass  # noqa: E402

MIX = [("mix1", "M1 Brass caps"), ("mix2", "M2 Copper caps (pick)")]
OLD = [("cast", "Was D1 Cast plate"), ("tag", "Was D2 Field tags")]
BG, BONE, DIM, PICK = (0x14, 0x16, 0x1C), (0xE8, 0xE0, 0xD0), (0xA8, 0xA0, 0x90), (0xF2, 0xB2, 0x26)


def main():
    card = os.path.join(OUT, "UI Designer - Codex UI mix card v02.png")
    if os.path.exists(card):
        sys.exit("exists: " + card)
    done = {}
    for m, _ in MIX:
        for f, _ in FRAMES:
            src = os.path.join(RAW, "ui_%s_%s_v02.png" % (m, f))
            out = os.path.join(OUT, "UI Designer - Codex UI %s %s v02.png" % (m, f))
            if not os.path.exists(src):
                print("missing", src); continue
            if not os.path.exists(out):
                ui_pass(Image.open(src)).save(out)
            done[(m, f)] = out
    for d, _ in OLD:
        for f, _ in FRAMES:
            done[(d, f)] = os.path.join(OUT, "UI Designer - Codex UI %s %s v01.png" % (d, f))
    tw, th, pad, lw, top = 640, 360, 16, 240, 120
    W = lw + 3 * (tw + pad) + pad
    H = top + 4 * (th + 40) + 60
    sheet = Image.new("RGB", (W, H), BG)
    dr = ImageDraw.Draw(sheet)
    fb, fs = font("BarlowCondensed-Bold", 34), font("BarlowCondensed-SemiBold", 22)
    dr.text((pad, 20), "UI art direction v02: the mix (Codex base + UI pass, PROPOSED)", font=fb, fill=BONE)
    dr.text((pad, 66), "Your note: D1's clean/grime level, D2's details and palette, keep the brass-like edge caps, no hanging tags. "
            "Two rows of v01 for reference, then two edge-cap colours (M2 = the pieces you liked). Codex letters are not final.", font=fs, fill=DIM)
    for r, (d, dl) in enumerate(OLD + MIX):
        y = top + r * (th + 40)
        col = PICK if d == "mix2" else (BONE if d.startswith("mix") else DIM)
        for k, line in enumerate(dl.replace(" (pick)", "\n(pick)").replace("Was ", "Was\n").split("\n")):
            dr.text((pad, y + th // 2 - 30 + k * 38), line, font=fb, fill=col)
        for c, (f, fl) in enumerate(FRAMES):
            x = lw + pad + c * (tw + pad)
            p = done.get((d, f))
            if p and os.path.exists(p):
                sheet.paste(Image.open(p).convert("RGB").resize((tw, th), Image.BOX), (x, y))
            dr.text((x, y + th + 6), fl + "  ·  Codex base + UI pass" + ("  ·  v01" if not d.startswith("mix") else ""), font=fs, fill=DIM)
    sheet.save(card)
    # close-up: the top-right HUD panel and gauge at true x2 size, M1 vs M2 vs the two v01 parents
    cu = os.path.join(OUT, "UI Designer - Codex UI mix edging close-up v02.png")
    box = (1140, 0, 1920, 240)
    bw, bh = box[2] - box[0], box[3] - box[1]
    S = Image.new("RGB", (2 * (bw + pad) + pad, 2 * (bh + 50) + 70), BG)
    ds = ImageDraw.Draw(S)
    ds.text((pad, 14), "Edge caps up close (true size, top-right HUD)", font=fb, fill=BONE)
    for i, (d, dl) in enumerate([("mix1", "M1 Brass caps"), ("mix2", "M2 Copper caps (pick)"), ("cast", "v01 D1 Cast plate"), ("tag", "v01 D2 Field tags")]):
        x, y = pad + (i % 2) * (bw + pad), 70 + (i // 2) * (bh + 50)
        p = done.get((d, "hud"))
        if p and os.path.exists(p):
            S.paste(Image.open(p).convert("RGB").crop(box), (x, y))
        ds.text((x, y + bh + 8), dl, font=fs, fill=PICK if d == "mix2" else DIM)
    S.save(cu)
    print("wrote", card, cu)


if __name__ == "__main__":
    main()
