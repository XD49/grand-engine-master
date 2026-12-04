"""World-book ch6 pictures v02 (GM fixes: no "pays out"; plate keeps only the marks) (16:9, 960 x 540 grid shown x2, today's H2 worn PS2 look). 2D only, no GPU, no Codex.
  card 4 "No casino words": a yes / no pair.
  card 8 "Codex only": a codex page mock, screen name PROPOSED "the Service Book".
Outputs (exit if they exist): reports/board/img/UI Designer - WB ch6 card 4 no casino words v02.png
                              reports/board/img/UI Designer - WB ch6 card 8 codex only v02.png
"""
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wbps2 import PAL, font, text, worn_plate  # noqa: E402
from wbscreens import base_scene, keyhint, wrap  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "reports", "board", "img")
ICONS = os.path.join(OUT, "rite-icons")
W, H = 960, 540


def new(dim=0.7):
    img = base_scene(dim)
    d = ImageDraw.Draw(img)
    d.fontmode = "1"
    return img, d


def card4(path):
    img, d = new(0.78)
    text(d, (W // 2, 34), "WORLD WORDS ONLY", font("stencil", 30), anchor="ma")
    text(d, (W // 2, 72), "Nothing from a gambling table.", font("bcs", 18), col="bone_d", anchor="ma")
    boxes = [(60, 116, 450, 470), (510, 116, 900, 470)]
    for i, b in enumerate(boxes):
        worn_plate(img, b, 40 + i, px=1)
        d.rectangle([b[0] + 10, b[1] + 10, b[2] - 11, b[3] - 11], fill=PAL["shadow"])
    # YES: a brass tick
    x0, y0 = boxes[0][0] + 30, boxes[0][1] + 28
    d.line([(x0, y0 + 14), (x0 + 9, y0 + 23), (x0 + 26, y0 + 2)], fill=PAL["brass"], width=4)
    text(d, (x0 + 40, y0 + 2), "ON SCREEN", font("stencil", 22), col="brass")
    for k, w in enumerate(["bars", "stage", "ship"]):
        text(d, (x0 + 10, y0 + 62 + k * 80), w, font("bc", 48))
    # NO: a steel cross, words struck through (no red: red is danger only)
    x1, y1 = boxes[1][0] + 30, boxes[1][1] + 28
    d.line([(x1 + 2, y1 + 2), (x1 + 24, y1 + 24)], fill=PAL["hi"], width=4)
    d.line([(x1 + 24, y1 + 2), (x1 + 2, y1 + 24)], fill=PAL["hi"], width=4)
    text(d, (x1 + 40, y1 + 2), "NEVER", font("stencil", 22), col="hi")
    f = font("bc", 40)
    for k, w in enumerate(["jackpot", "bounty", "odds", "payout"]):
        y = y1 + 56 + k * 64
        text(d, (x1 + 10, y), w, f, col="bone_d")
        tw = d.textlength(w, font=f)
        d.rectangle([x1 + 4, y + 22, x1 + 16 + tw, y + 25], fill=PAL["hi"])
        d.rectangle([x1 + 5, y + 26, x1 + 17 + tw, y + 26], fill=PAL["ink"])
    text(d, (W // 2, 494), "Locked rule (12-01). The engine gives heat and bars, never luck.", font("bcs", 15), col="bone_d", anchor="ma")
    img.resize((W * 2, H * 2), Image.NEAREST).save(path)


def card8(path):
    img, d = new(0.6)
    worn_plate(img, (40, 30, 920, 500), 81, px=1)
    d.rectangle([52, 80, 907, 470], fill=PAL["shadow"])
    text(d, (58, 42), "THE SERVICE BOOK", font("stencil", 26))
    text(d, (902, 50), "screen name PROPOSED", font("bcs", 13), col="bone_d", anchor="ra")
    x = 330
    for k, t in enumerate(["RAIDERS", "PLACES", "THE ENGINE", "GLYPHS"]):
        f = font("stencil", 15)
        w = d.textlength(t, font=f) + 16
        sel = t == "THE ENGINE"
        d.rectangle([x, 46, x + w, 68], fill=PAL["brass_d"] if sel else PAL["paint_d"], outline=PAL["brass"] if sel else PAL["lo"], width=2)
        text(d, (x + 8, 49), t, f, col="bone" if sel else "bone_d")
        x += w + 8
    # entry list (lore names)
    d.rectangle([62, 90, 262, 460], fill=PAL["ink"])
    for k, (t, sel) in enumerate([("The Intake Basins", True), ("The Lectern", False), ("The Pulpit", False),
                                   ("The Steps", False), ("The Crown", False), ("? ? ?", False)]):
        y = 100 + k * 30
        if sel:
            d.rectangle([66, y - 3, 258, y + 22], fill=PAL["paint"], outline=PAL["brass"], width=2)
        text(d, (76, y), t, font("bcs", 17), col="bone" if t != "? ? ?" else "lo")
    # the service plate: its stamped marks (the rite icons), then the Master's reading
    px0, py0 = 284, 92
    text(d, (px0, py0), "THE INTAKE BASINS", font("bc", 30))
    text(d, (px0, py0 + 36), "Lore name (PROPOSED). On the HUD it is only “tray”.", font("bcs", 15), col="bone_d")
    d.rectangle([px0, py0 + 64, px0 + 340, py0 + 158], fill=PAL["rust"], outline=PAL["brass_d"], width=2)   # bronze plate
    for k, n in enumerate(["feed", "shift", "rev", "stop"]):
        ic = Image.open(os.path.join(ICONS, "rite_%s_B_32.png" % n)).convert("RGB")
        img.paste(ic.resize((64, 64), Image.NEAREST), (px0 + 14 + k * 80, py0 + 78))
    # the Ancients' hand has no letters: the plate keeps only the marks; the book's reading goes under it
    text(d, (px0, py0 + 166), "The marks read: Feed. Turn. Listen. Stop at the mark.", font("bcs", 15), col="bone_d")
    text(d, (px0, py0 + 196), "THE MASTER READS IT", font("stencil", 15), col="brass")
    wrap(d, px0, py0 + 218, "Put fuel and ore in the trays. Climb to the Pulpit and wake it. Listen to it climb, and pull the lever before the needle reaches the red.",
         font("bcs", 17), 340)
    # the HUD inset: what the player sees on screen
    ix, iy = 650, 100
    text(d, (ix, iy - 4), "ON THE HUD", font("stencil", 15), col="hi")
    d.rectangle([ix, iy + 20, ix + 240, iy + 118], fill=PAL["paint"], outline=PAL["ink"], width=2)
    d.line([(ix + 2, iy + 22), (ix + 237, iy + 22)], fill=PAL["edge_l"])
    for k, (lab, val) in enumerate([("FUEL", "14/24"), ("ORE", "10/24")]):
        y = iy + 32 + k * 26
        text(d, (ix + 10, y), lab, font("stencil", 15))
        d.rectangle([ix + 62, y + 5, ix + 162, y + 11], fill=PAL["lo"])
        d.rectangle([ix + 62, y + 5, ix + 62 + (58 if k == 0 else 42), y + 11], fill=PAL["brass"])
        text(d, (ix + 230, y), val, font("bc", 16), anchor="ra")
    text(d, (ix + 10, iy + 88), "E  Pour 18 ore into the tray", font("bcs", 14))
    wrap(d, ix, iy + 136, "Lore names live here, in the book. The HUD stays plain: one word per thing, “tray”, not “hopper” or “basin”.",
         font("bcs", 15), 240, col="bone_d")
    xk = 62
    for key, w in [("Esc", "Close"), ("Q E", "Tab"), ("W S", "Entry")]:
        xk = keyhint(d, xk, 478, key, w)
    img.resize((W * 2, H * 2), Image.NEAREST).save(path)


if __name__ == "__main__":
    p4 = os.path.join(OUT, "UI Designer - WB ch6 card 4 no casino words v02.png")
    p8 = os.path.join(OUT, "UI Designer - WB ch6 card 8 codex only v02.png")
    for p in (p4, p8):
        if os.path.exists(p):
            sys.exit("exists: " + p)
    card4(p4); card8(p8)
    print("wrote", p4, p8)
