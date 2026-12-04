"""D1 filler lines in the HUD hint slot (piece 1c), one 16:9 picture, today's H2 PS2 look. 2D only, no Codex.
Three rows, each the top band of the P2 frame (960 grid, x2): Snatch at raid end, Cold Snap (strip drains faster), Hauler (Spill label).
Output (exits if it exists): reports/board/img/UI Designer - D1 filler lines in the hint slot v01.png
"""
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wbps2 import PAL, font, text  # noqa: E402
import wbscreens  # noqa: E402,F401  (adds frost, warm to PAL)

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
IMG = os.path.join(ROOT, "reports", "board", "img")
FRAME = os.path.join(IMG, "UI Designer - H2 PS2 P2 960x540 at 1080p v02.png")
OUT = os.path.join(IMG, "UI Designer - D1 filler lines in the hint slot v02.png")
BAND = 160                       # grid lines per row
HOT, RUN, COOL = 60, 120, 20     # Systems' A1 segments (s), the strip is PROPOSED


def strip(d, used, x=850, y=112, w=90, h=4):
    """Time-left strip under the gauge: hot / running / cooling by time, drains from the left (heat carry-over note)."""
    tot = HOT + RUN + COOL
    segs = [(HOT, "white"), (RUN, "brass"), (COOL, "cold")]
    cx = x
    for s, col in segs:
        sw = round(w * s / tot)
        d.rectangle([cx, y, cx + sw - 1, y + h - 1], fill=PAL[col])
        cx += sw
    uw = round(w * used / tot)
    d.rectangle([x, y, x + uw - 1, y + h - 1], fill=PAL["lo"])
    d.rectangle([x + uw, y - 2, x + uw + 1, y + h + 1], fill=PAL["bone"])     # "now" tick
    d.rectangle([x - 1, y - 1, x + w, y + h], outline=PAL["ink"])


def hint(d, s):
    text(d, (36, 40), s, font("bcs", 13))


def row(kind):
    base = Image.open(FRAME).convert("RGB").resize((960, 540), Image.NEAREST).crop((0, 0, 960, BAND))
    d = ImageDraw.Draw(base)
    d.fontmode = "1"
    if kind == "snatch":
        hint(d, "Siphons took bars. Their trail leads into the smoke.")
        note = "1  Snatch: when the raid ends (Fight.On false), if bars were dropped on the trail"
    elif kind == "snap":
        hint(d, "The cold bites. Keep it fed.")
        strip(d, used=HOT + RUN + COOL - 42)   # 0:42 left, matching the gauge
        # the strip drains ~2x: no new mark; the card note says so. Frost creeps in at the top edge (look only)
        note = "2  Cold Snap: at its start. The strip under the gauge drains about 2x faster; no new mark, no countdown"
    else:
        hint(d, "A spill, out in the frost. Gears and copper.")
        # world label "Spill" (Alt labels §8A) over the pile in the fog, plus the existing compass ping
        px, py = 612, 118
        d.polygon([(px - 10, py + 10), (px, py + 2), (px + 12, py + 10)], fill=PAL["warm"])
        d.rectangle([px - 3, py + 4, px + 1, py + 6], fill=PAL["brass"])
        text(d, (px + 1, py - 16), "Spill", font("bc", 14), anchor="ma")
        d.polygon([(480, 4), (485, 9), (480, 14), (475, 9)], outline=PAL["bone"])   # compass ping at the top edge
        note = "3  Hauler: when it spawns, with the groan and the compass ping. The world label stays “Spill”"
    return base, note


def main():
    if os.path.exists(OUT):
        sys.exit("exists: " + OUT)
    sheet = Image.new("RGB", (1920, 1080), PAL["ink"])
    d = ImageDraw.Draw(sheet)
    d.text((24, 14), "D1 filler lines in the hint slot (1c), shown once each, never in a fight or a rev  (PROPOSED)",
           font=font("bc", 34), fill=PAL["bone"])
    d.text((24, 54), "Today's H2 look, 960 x 540 grid shown x2. Top band of the screen only. The time-left strip is PROPOSED (heat carry-over).",
           font=font("bcs", 20), fill=PAL["bone_d"])
    for i, k in enumerate(["snatch", "snap", "hauler"]):
        band, note = row(k)
        y = 90 + i * 330
        sheet.paste(band.resize((1920, BAND * 2), Image.NEAREST), (0, y))
        d.rectangle([0, y + 320, 1920, y + 329], fill=PAL["ink"])
        f = font("bcs", 20)
        tw = d.textlength(note, font=f)
        d.rectangle([12, y + 280, 30 + tw, y + 312], fill=PAL["ink"])
        d.text((22, y + 284), note, font=f, fill=PAL["brass"])
    sheet.save(OUT)
    print("wrote", OUT)


if __name__ == "__main__":
    main()
