"""Tech tree, tier 3 column "Clinker and the north" (PROPOSED names by GM; costs and links from Systems' Tier 3 spec §6).
960 x 540 grid shown x2, today's H2 PS2 look, current accent (re-run after the director's HUD accent pick).
Part icons are placeholders: tempered steel (steel bar, hot edge) and heat core (lens shape, ember), plus stand-ins for the old parts.
2D only, no GPU, no Codex. Output (exits if it exists): reports/board/img/UI Designer - Tier 3 tech column v01.png
"""
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wbps2 import PAL, font, text, worn_plate  # noqa: E402
from wbscreens import base_scene, keyhint, wrap  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "reports", "board", "img", "UI Designer - Tier 3 tech column v01.png")
W, H = 960, 540
EMBER = (0xFF, 0x7A, 0x26)
STEEL = (0x9A, 0xA4, 0xAE)

# id: (name, col, row, prereqs, cost, embers, seconds, what it does)
TECH = {
    "steelcast": ("Hot casting", 3, 0, [], [("steelbar", None)], 6, 400, ""),
    "refining3": ("Refining III", 4, 1, [], [], 0, 0, ""),
    "chargeforge": ("Charge forge", 5, 2, [], [], 0, 0, ""),
    "tolerance3": ("Engine tolerance III", 5, 3, [], [], 0, 0, ""),
    "clinkerburn": ("Clinker firing", 6, 0, ["steelcast"], [("steelbar", 20), ("circuit", 20), ("lens", 4)], 10, 300,
                    "The chamber takes clinker. A clinker burn ships hotter."),
    "plating": ("Steel plate", 6, 1, ["steelcast"], [("steelbar", 20), ("circuit", 20), ("lens", 4)], 10, 300,
                "Steel plate: 2 steel bar + 1 gear."),
    "refining4": ("Refining IV", 6, 2, ["refining3"], [("steelbar", 20), ("circuit", 20), ("lens", 4)], 10, 300,
                  "More bars from each ore."),
    "heatcore": ("Heat cores", 7, 0, ["clinkerburn", "plating"], [("tempered", 10), ("plate", 6)], 12, 400,
                 "Heat core: 1 tempered steel + 1 steel plate + 1 lens."),
    "plated": ("Bolted plating", 7, 1, ["plating"], [("tempered", 10), ("plate", 6)], 12, 400,
               "Buildings fed a steel plate take a quarter less raid damage."),
    "warmreach": ("Steam lines", 7, 2, ["clinkerburn"], [("tempered", 10), ("plate", 6)], 12, 400,
                  "The warm ground grows."),
    "greatforge": ("Heavy charges", 8, 0, ["heatcore", "chargeforge"], [("heatcore", 3), ("lens", 6)], 15, 300,
                   "The forge makes a great charge, worth two."),
    "tolerance4": ("Engine tolerance IV", 8, 2, ["tolerance3"], [("heatcore", 3), ("lens", 6)], 15, 300,
                   "The red zone moves up again."),
}
DONE = {"steelcast", "refining3", "chargeforge", "tolerance3", "clinkerburn", "plating"}
SEL = "heatcore"
COLX = {"prev": 34, 6: 236, 7: 456, 8: 676}
NW, NH = 196, 58
ROWY = [112, 186, 260, 334]


def part(d, x, y, kind, u=1):
    """12 x 12 placeholder part glyphs (u = pixel scale)."""
    r = lambda a, b, c, e, col: d.rectangle([x + a * u, y + b * u, x + c * u - 1, y + e * u - 1], fill=col)
    if kind == "steelbar":
        r(1, 4, 11, 9, STEEL); r(1, 4, 11, 5, PAL["bone"]); r(1, 8, 11, 9, PAL["paint_d"])
    elif kind == "tempered":                         # NEW: the steel bar with a hot edge
        r(1, 4, 11, 9, STEEL); r(1, 4, 11, 5, PAL["bone"]); r(1, 7, 11, 9, EMBER); r(9, 4, 11, 9, PAL["white"])
    elif kind == "plate":
        r(1, 2, 11, 10, STEEL); r(1, 2, 11, 3, PAL["bone"]); r(2, 4, 3, 5, PAL["paint_d"]); r(9, 4, 10, 5, PAL["paint_d"])
        r(2, 8, 3, 9, PAL["paint_d"]); r(9, 8, 10, 9, PAL["paint_d"])
    elif kind == "heatcore":                         # NEW: the lens shape in ember
        r(3, 1, 9, 11, EMBER); r(1, 3, 11, 9, EMBER); r(4, 3, 8, 9, PAL["white"]); r(5, 2, 7, 3, PAL["white"])
    elif kind == "lens":
        r(3, 1, 9, 11, PAL["cold"]); r(1, 3, 11, 9, PAL["cold"]); r(4, 3, 6, 6, PAL["bone"])
    elif kind == "circuit":
        r(1, 2, 11, 10, (60, 110, 70)); [r(i, 0, i + 1, 2, PAL["hi"]) for i in (3, 6, 9)]; r(4, 5, 8, 8, PAL["ink"])
    elif kind == "gear":
        r(3, 1, 9, 11, PAL["hi"]); r(1, 3, 11, 9, PAL["hi"]); r(5, 5, 7, 7, PAL["ink"])


def node(img, d, tid):
    name, col, row, pre, cost, emb, sec, _ = TECH[tid]
    x = COLX["prev"] if col < 6 else COLX[col]
    y = STUBY[tid] if col < 6 else ROWY[row]
    done, sel = tid in DONE, tid == SEL
    avail = not done and all(p in DONE for p in pre)
    if col < 6:                                      # tier 2 stubs: a slim done tag
        d.rectangle([x, y + 14, x + 156, y + 40], fill=PAL["shadow"], outline=PAL["ink"])
        d.rectangle([x + 6, y + 23, x + 9, y + 32], fill=PAL["brass_d"])
        text(d, (x + 16, y + 19), name, font("bcs", 13), col="bone_d", shadow=False)
        return
    if done:
        d.rectangle([x, y, x + NW, y + NH], fill=PAL["shadow"], outline=PAL["ink"])
    else:
        worn_plate(img, (x, y, x + NW, y + NH), hash(tid) % 97, rivets=False)
        if not avail:                                # locked: haze over the plate, words still readable
            hz = Image.new("RGB", (NW, NH), PAL["ink"])
            img.paste(Image.blend(img.crop((x, y, x + NW, y + NH)), hz, 0.6), (x, y))
    if sel:
        d.rectangle([x - 2, y - 2, x + NW + 2, y + NH + 2], outline=PAL["brass"], width=2)
    tcol = "bone_d" if done else "bone"
    if done:
        d.line([(x + NW - 20, y + 12), (x + NW - 15, y + 17), (x + NW - 7, y + 7)], fill=PAL["brass"], width=2)
    text(d, (x + 8, y + 6), name, font("bc", 16), col=tcol)
    cx = x + 8
    for k, n in cost:
        part(d, cx, y + 34, k)
        text(d, (cx + 14, y + 32), str(n), font("bc", 13), col=tcol)
        cx += 14 + d.textlength(str(n), font=font("bc", 13)) + 8
    # embers + time, right aligned
    t = "%d:%02d" % (sec // 60, sec % 60)
    text(d, (x + NW - 8, y + 32), t, font("bc", 13), col="bone_d", anchor="ra")
    ex = x + NW - 14 - d.textlength(t, font=font("bc", 13)) - 22
    d.rectangle([ex, y + 36, ex + 5, y + 43], fill=EMBER); d.rectangle([ex + 1, y + 34, ex + 4, y + 35], fill=PAL["white"])
    text(d, (ex + 8, y + 32), str(emb), font("bc", 13), col=tcol)


STUBY = {"steelcast": 112, "refining3": 260, "chargeforge": 316, "tolerance3": 348}
LANE = {"heatcore": 8, "plated": 14, "warmreach": 20, "greatforge": 8, "tolerance4": 20,
        "clinkerburn": 8, "plating": 8, "refining4": 8}


def links(d):
    for tid, (_, col, row, pre, *_r) in TECH.items():
        for k, p in enumerate(pre):
            pc, pr = TECH[p][1], TECH[p][2]
            x0 = (COLX["prev"] + 156) if pc < 6 else COLX[pc] + NW
            y0 = (STUBY[p] + 27) if pc < 6 else ROWY[pr] + NH // 2
            x1, y1 = COLX[col], ROWY[row] + NH // 2
            mx = x1 - LANE[tid] - (6 if (tid == "greatforge" and p == "chargeforge") else 0)
            c = PAL["brass_d"] if p in DONE else PAL["lo"]
            d.line([(x0, y0), (mx, y0), (mx, y1), (x1, y1)], fill=c, width=2)


def main():
    if os.path.exists(OUT):
        sys.exit("exists: " + OUT)
    img = base_scene(0.5)
    d = ImageDraw.Draw(img); d.fontmode = "1"
    worn_plate(img, (16, 16, W - 16, H - 16), 63)
    d.rectangle([26, 60, W - 27, H - 52], fill=PAL["ink"])
    text(d, (30, 24), "RESEARCH", font("stencil", 24))
    text(d, (176, 30), "Tier 3: Clinker and the north", font("bc", 20), col="brass")
    text(d, (W - 30, 32), "names PROPOSED (GM)", font("bcs", 13), col="bone_d", anchor="ra")
    text(d, (COLX["prev"], 72), "TIER 2, DONE", font("stencil", 13), col="bone_d")
    for c in (6, 7, 8):
        text(d, (COLX[c], 72), "COLUMN %d" % (c - 5), font("stencil", 13), col="bone_d")
    d.rectangle([COLX[6] - 20, 70, COLX[6] - 19, 400], fill=PAL["lo"])
    links(d)
    for tid in TECH:
        node(img, d, tid)
    # detail strip for the selected node
    name, _, _, pre, cost, emb, sec, what = TECH[SEL]
    y = 412
    d.rectangle([34, y, W - 36, y + 72], fill=PAL["shadow"], outline=PAL["lo"])
    text(d, (44, y + 6), name, font("bc", 20))
    text(d, (44, y + 32), what, font("bcs", 15))
    text(d, (44, y + 52), "Needs: " + ", ".join(TECH[p][0] for p in pre), font("bcs", 14), col="bone_d")
    # the two new parts, larger, at the right of the strip (placeholders)
    px = 640
    text(d, (px, y + 6), "NEW PARTS (placeholder art)", font("stencil", 12), col="bone_d")
    for i, (k, lab) in enumerate([("tempered", "tempered steel"), ("heatcore", "heat core")]):
        part(d, px + i * 140, y + 26, k, u=3)
        text(d, (px + i * 140 + 42, y + 36), lab, font("bcs", 14))
    xk = 34
    for key, w in [("Esc", "Close"), ("Click", "Research"), ("Q E", "Tier")]:
        xk = keyhint(d, xk, H - 42, key, w)
    text(d, (W - 34, H - 40), "states: done = dim + tick · ready = plate · locked = haze", font("bcs", 13), col="bone_d", anchor="ra")
    img.resize((W * 2, H * 2), Image.NEAREST).save(OUT)
    print("wrote", OUT)


if __name__ == "__main__":
    main()
