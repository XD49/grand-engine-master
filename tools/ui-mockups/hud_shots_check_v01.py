"""HUD shots check v01 (6 Dec): marks the differences between Coder 1's real build shots (PC1, coder1/cold-tutorial 6a04fa82)
and the Lean HUD / Windows / Tutorial lines build sheets v01. Nothing is redrawn: boxes + labels on the real shots only.
Run: python hud_shots_check_v01.py <folder with the 2569-12-06_19-00_*.png shots>"""
import os, sys
from PIL import Image, ImageDraw
import hud_build_v01 as HB
from look_v04 import DST

SRC = sys.argv[1]
P = lambda n: os.path.join(SRC, f"2569-12-06_19-00_{n}.png")
FS = 34

MARKS = {
    "hud_cold": [((50, 96, 600, 128), "1 key hints row: cut (breaks 3-4 things)", "below"),
                 ((20, 906, 290, 954), "2 CARRY 0: hide at 0 (autohide)", "above")],
    "hud_crank": [((780, 250, 1270, 312), "3 says FROZEN while the ring is COLD: use ENGINE STALLED", "below"),
                  ((50, 98, 300, 126), "4 hint sentence, stays after the crank", "below")],
    "hud_frozen": [((1762, 198, 2036, 276), "5 step icons half size; no coal outline", "below")],
    "hud_lamp_dark": [((334, 866, 386, 930), "6 lamp icon too small, faint", "above")],
    "win_engine": [((1420, 380, 1446, 560), "7 row icons ~8px: rows unreadable", "below"),
                   ((1458, 424, 1620, 470), "8 tiles 40px, colour swatches not ore icons", "above")],
    "win_research_no_lab": [((326, 186, 528, 506), "9 'can start' = full amber fill", "below"),
                            ((800, 214, 860, 232), "10 red cost square", "above")],
}
LABELS = {
    "hud_cold": "hud_cold: ring PASS; extras top-left and bottom-left",
    "hud_crank": "hud_crank: spin bar + prompt PASS; wrong flash word",
    "hud_frozen": "hud_frozen: ring + edge frost PASS; steps too small",
    "hud_lamp_dark": "hud_lamp_dark: place PASS; icon too small",
    "win_engine": "win_engine: rect + rows PASS; icons missing",
    "win_research_no_lab": "win_research: rect, grid, BUILD A LAB PASS",
}


def mark(name):
    a = Image.open(P(name)).convert("RGB"); d = ImageDraw.Draw(a, "RGBA")
    for r, lab, where in MARKS[name]:
        HB.note(d, r, lab, where, fs=FS)
    return a


if __name__ == "__main__":
    fr = [(mark(n), LABELS[n]) for n in MARKS]
    sh = HB.sheet(fr, "HUD shots check v01: real build (6a04fa82) vs the build sheets; numbers = fix list")
    sh.save(os.path.join(DST, "UI - HUD shots check v01.png"))
    print("ok", sh.size)
