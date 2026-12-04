"""Hour-3 HUD check: what the HUD shows when side 3 can open (second pry bar). PROPOSED. 2D only (Pillow), no GPU, no Codex.
Based on Systems' third-hour pacing sheet (R1 second pry bar, R2 hold to ~195). The third side's direction is not decided:
"north" is a sample only.
Top: the hint-slot line (1c). Bottom: two options for where the third seal shows (A map + world only, pick; B one compass pulse).
Output (exits if it exists): reports/board/img/UI Designer - Hour 3 side 3 opens v01.png
"""
import math
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wbps2 import PAL, font, text  # noqa: E402
from wbscreens import worldmap  # noqa: E402  (also adds frost, warm, master ... to PAL)

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
IMG = os.path.join(ROOT, "reports", "board", "img")
FRAME = os.path.join(IMG, "UI Designer - H2 PS2 P2 960x540 at 1080p v02.png")
OUT = os.path.join(IMG, "UI Designer - Hour 3 side 3 opens v02.png")
LINE = "A second pry bar. The north seal will give."


def band(h):
    b = Image.open(FRAME).convert("RGB").resize((960, 540), Image.NEAREST).crop((0, 0, 960, h))
    d = ImageDraw.Draw(b)
    d.fontmode = "1"
    return b, d


def seal(d, x, y, state, vertical=False):
    """A seal glyph: two posts and a bar. open = brass gap, can open = white-heat bar, closed = steel bar."""
    col = {"open": "brass", "can": "white", "closed": "hi"}[state]
    if vertical:
        d.rectangle([x - 2, y - 8, x + 2, y - 5], fill=PAL[col]); d.rectangle([x - 2, y + 5, x + 2, y + 8], fill=PAL[col])
        if state != "open":
            d.rectangle([x - 1, y - 4, x + 1, y + 4], fill=PAL[col])
    else:
        d.rectangle([x - 8, y - 2, x - 5, y + 2], fill=PAL[col]); d.rectangle([x + 5, y - 2, x + 8, y + 2], fill=PAL[col])
        if state != "open":
            d.rectangle([x - 4, y - 1, x + 4, y + 1], fill=PAL[col])
    d.rectangle([x - 9, y - 9, x + 9, y + 9], outline=PAL["ink"])


def option_a():
    m = worldmap()
    d = ImageDraw.Draw(m); d.fontmode = "1"
    cx, cy = 370, 290
    seal(d, cx + 22, cy, "open", vertical=True)        # east: opened in hour 2
    seal(d, cx, cy - 22, "can")                        # north: the new one (sample direction)
    seal(d, cx - 22, cy, "closed", vertical=True)      # west: still shut
    text(d, (cx + 14, cy - 34), "north seal", font("bcs", 12), col="white")
    d.rectangle([712, 272, 900, 322], fill=PAL["paint"])          # hour 3: no stage number on this sample
    text(d, (716, 275), "The engine:", font("bcs", 15), col="bone_d")
    text(d, (716, 295), "2:10 until cold", font("bc", 18))
    # legend rows added under the old ones (PROPOSED)
    lx, y = 716, 372
    for lab, st in (("seal, open", "open"), ("seal, can open", "can"), ("seal, shut", "closed")):
        seal(d, lx + 14, y + 6, st)
        text(d, (lx + 32, y - 1), lab, font("bcs", 15))
        y += 26
    return m


def option_b():
    b, d = band(120)
    text(d, (36, 40), LINE, font("bcs", 13))
    # one compass pulse, top centre, the same strip as the Blow-by compass, shown ~4 s then gone
    x0, x1, y = 320, 640, 18
    d.rectangle([x0, y, x1, y + 1], fill=PAL["bone_d"])
    for i, t in enumerate(["W", "", "N", "", "E"]):
        x = x0 + i * 80
        d.rectangle([x, y - 4, x + 1, y + 5], fill=PAL["bone_d"])
        if t:
            text(d, (x + 1, y + 8), t, font("stencil", 13), col="bone_d", anchor="ma")
    seal(d, 480, y - 0, "can")                         # the new seal sits on N
    seal(d, 640, y - 0, "open")
    d.polygon([(480, 2), (476, 7), (484, 7)], fill=PAL["brass"])     # facing mark
    return b


def main():
    if os.path.exists(OUT):
        sys.exit("exists: " + OUT)
    S = Image.new("RGB", (1920, 1080), PAL["ink"])
    d = ImageDraw.Draw(S)
    fh, fs, fb = font("bc", 34), font("bcs", 20), font("bc", 26)
    d.text((24, 14), "Hour 3: the second pry bar and the third seal (A decided)", font=fh, fill=PAL["bone"])
    d.text((24, 54), "From Systems' third-hour sheet (R1, R2). Today's H2 look. Side 3 is the north (tier 3 \"Clinker and the north\", decided).",
           font=fs, fill=PAL["bone_d"])

    # top: the moment, in the hint slot, x2
    b, bd = band(110)
    text(bd, (36, 40), LINE, font("bcs", 13))
    S.paste(b.resize((1920, 220), Image.NEAREST), (0, 90))
    d.rectangle([12, 272, 1180, 302], fill=PAL["ink"])
    d.text((22, 274), "Both options: one line in the hint slot (1c), once, 9 words = 4.2 s. Never in a fight or a rev. No number, no timer.",
           font=fs, fill=PAL["brass"])

    # bottom left: option A, the big map (x1 to fit)
    S.paste(option_a(), (0, 330))
    d.rectangle([0, 870, 960, 1080], fill=PAL["ink"])
    d.text((24, 878), "A  Map and world only (DECIDED)", font=fb, fill=PAL["brass"])
    for k, s in enumerate(["The big map (M) marks each seal: open, can open, shut. The seal itself glows in the world.",
                           "The compass stays Blow-by only, as decided. Nothing new on the HUD.",
                           "Map shown x1 to fit; on screen it is x2 like every other screen."]):
        d.text((24, 914 + k * 28), s, font=fs, fill=PAL["bone"] if k < 2 else PAL["bone_d"])

    # bottom right: option B, one compass pulse (band x1)
    d.text((984, 336), "B  One compass pulse (x1 to fit)", font=fb, fill=PAL["bone"])
    S.paste(option_b().resize((960, 120), Image.NEAREST), (960, 376))
    for k, s in enumerate(["With the line, the compass shows for ~4 s with the new seal on N, then hides.",
                           "Points the way, but it breaks \"compass only in a Blow-by\" and",
                           "teaches the player to read the compass as a map."]):
        d.text((984, 506 + k * 28), s, font=fs, fill=PAL["bone"])

    # notes
    ny = 620
    d.text((984, ny), "Open (for Systems and the GM)", font=fb, fill=PAL["brass"])
    notes = ["1  R2 hold: show the line when the bar can be used (~195),",
             "   not when it is earned (~120). Then the HUD never shows",
             "   a bar that doesn't work, and needs no \"not yet\" prompt.",
             "2  At the seal the prompt stays the decided one:",
             "   \"Hold E  Pry open the north seal\".",
             "3  If Systems wants it earned early, the seal says",
             "   \"The seal won't give yet.\" in the prompt band (no timer).",
             "4  The win line copies the decided one: \"North side open.\""]
    for k, s in enumerate(notes):
        d.text((984, ny + 40 + k * 28), s, font=fs, fill=PAL["bone"])
    S.save(OUT)
    print("wrote", OUT)


if __name__ == "__main__":
    main()
