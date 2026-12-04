"""HUD accent card picture: (a) keep #D8A24A as the Master's paint vs (b) move the HUD accent to the Master's yellow #F2B226.
Same P2 frame (wbps2.frame, 960 x 540 grid), only the accent changes. Both use the dark bronze tick ring (#6E5236, Art 12-03).
2D only, no GPU, no Codex. Output (exits if it exists): reports/board/img/UI Designer - HUD accent a vs b v01.png
"""
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import wbps2  # noqa: E402
from wbps2 import PAL, font  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "reports", "board", "img", "UI Designer - HUD accent a vs b v01.png")
BRONZE = (0x6E, 0x52, 0x36)
ACC = {"a": (0xD8, 0xA2, 0x4A), "b": (0xF2, 0xB2, 0x26)}


def hud(opt):
    keep = dict(PAL)
    PAL["brass"] = ACC[opt]
    PAL["brass_d"] = BRONZE                 # the gauge's 16-tick ring is the only brass_d use in frame(): now dark bronze
    img = wbps2.frame(960, 540, "P2")
    PAL.clear(); PAL.update(keep)
    return img


def main():
    if os.path.exists(OUT):
        sys.exit("exists: " + OUT)
    S = Image.new("RGB", (1920, 1080), PAL["ink"])
    d = ImageDraw.Draw(S)
    d.text((24, 12), "HUD accent: (a) keep #D8A24A as paint, or (b) the Master's yellow #F2B226", font=font("bc", 34), fill=PAL["bone"])
    d.text((24, 52), "Same P2 frame, only the accent changes (objective tick, heat arc, tray bars). Tick ring in dark bronze #6E5236 in both.",
           font=font("bcs", 20), fill=PAL["bone_d"])
    for i, (opt, lab) in enumerate([("a", "(a)  #D8A24A, called paint"), ("b", "(b)  #F2B226, the Master's yellow (pick, Art)")]):
        img = hud(opt)
        x = i * 960
        S.paste(img, (x, 120))                                   # x1 to fit two side by side
        d.rectangle([x, 88, x + 959, 118], fill=PAL["ink"])
        d.text((x + 24, 90), lab, font=font("bc", 24), fill=ACC[opt])
        for (bx, by, bw, bh), (zx, zy), cap in [((660, 10, 290, 102), (x + 20, 690), "gauge and tray"),
                                                ((310, 495, 120, 45), (x + 640, 690), "hotbar selection"),
                                                ((15, 15, 150, 22), (x + 640, 830), "objective tick")]:
            z = img.crop((bx, by, bx + bw, by + bh)).resize((bw * 2, bh * 2), Image.NEAREST)
            S.paste(z, (zx, zy))
            d.rectangle([zx - 1, zy - 1, zx + bw * 2, zy + bh * 2], outline=PAL["lo"])
            d.text((zx, zy + bh * 2 + 6), cap, font=font("bcs", 18), fill=PAL["bone_d"])
    d.rectangle([0, 660, 1920, 688], fill=PAL["ink"])
    d.text((24, 662), "Close-ups at x2 (true screen size)", font=font("bcs", 20), fill=PAL["bone_d"])
    d.rectangle([959, 88, 960, 1080], fill=PAL["lo"])
    notes = [("(a) keeps every HUD picture as it is; one line says the HUD's brass is paint, not the Ancients' metal.", "a"),
             ("(b) Art: one colour, one job. #F2B226 already means \"yours\" (the Master); the HUD is his tool.", "b"),
             ("    Brass-like amber reads as the Ancients' metal. Cost: every HUD picture is re-run (script value only).", "b")]
    for k, (t, o) in enumerate(notes):
        d.text((24, 960 + k * 32), t, font=font("bcs", 22), fill=PAL["bone"])
    S.save(OUT)
    print("wrote", OUT)


if __name__ == "__main__":
    main()
