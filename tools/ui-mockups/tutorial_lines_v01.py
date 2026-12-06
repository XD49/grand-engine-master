"""Tutorial lines build sheet v01 (6 Dec): where the COLD tutorial steps (Systems - Tutorial COLD step v01, C1-C4) and the
one-time hints sit on the lean HUD. Real 6 Dec captures. Slots: TITLE (centre, shares the flash slot), OBJECTIVE (top-left,
replaces 'Stage N' while a step runs), HINT (bottom centre, above the prompt row). Run: python tutorial_lines_v01.py"""
import os
from PIL import Image, ImageDraw
import audit_after_v01 as A
import hud_build_v01 as HB
from audit_after_v01 import F, PANEL, TXT, DIM, AMBER, W, H, CAP, paint_out
from look_v04 import DST

BONE = (236, 228, 206)
TITLE_C = (1024, 282)
HINT_Y = 772


def title(img, s, col=HB.ICE):
    d = ImageDraw.Draw(img, "RGBA")
    d.text((TITLE_C[0] + 3, TITLE_C[1] + 3), s, font=F(48), fill=(0, 0, 0, 140), anchor="mm")
    d.text(TITLE_C, s, font=F(48), fill=col, anchor="mm")


def step_objective(img, s):
    """the tutorial objective takes the objective slot: tick + one line, no bar, no number."""
    d = ImageDraw.Draw(img, "RGBA")
    d.rectangle([20, 40, 24, 62], fill=AMBER)
    d.text((36, 51), s, font=F(26), fill=TXT, anchor="lm")


def hint(img, s):
    d = ImageDraw.Draw(img, "RGBA")
    tw = d.textlength(s, font=F(24, False))
    d.rounded_rectangle([1024 - tw / 2 - 18, HINT_Y - 20, 1024 + tw / 2 + 18, HINT_Y + 20], 8, fill=PANEL)
    d.text((1024, HINT_Y), s, font=F(24, False), fill=BONE, anchor="mm")


def walk_base():
    b = Image.open(CAP("1_walk")).convert("RGB")
    return paint_out(b, [A.OBJ, A.TRAYS, A.RING, A.HINT]).convert("RGBA")


def f_c1():
    b = Image.open(CAP("9_stall")).convert("RGB")
    a = paint_out(b, [A.OBJ, A.TRAYS, A.RING, A.FLASH, A.SMELT, A.HINT, A.CARRYPOW]).convert("RGBA")
    HB.ring(a, **HB.RING_N, state="cold", frac=0.98)
    title(a, "The fire is out")                       # replaces the ENGINE STALLED flash the first time
    step_objective(a, "Crank the Engine awake")
    return a


def f_c2():
    a = walk_base()
    HB.ring(a, **HB.RING_N, state="cold", frac=0.6)
    step_objective(a, "Crank the Engine awake")
    hint(a, "Get inside the warmth")
    return a


def f_c4():
    a = HB.f_frozen(coal=0).convert("RGBA")
    p = paint_out(a.convert("RGB"), [(12, 28, 575, 74)]).convert("RGBA")  # the quiet Stage line goes; the step takes the slot
    title(p, "Everything froze", HB.ICE_W)            # replaces the ENGINE FROZEN flash the first time
    step_objective(p, "Bring coal to the fire")       # no count: the freeze steps' 8 pips count it
    return p


def f_raid():
    a = HB.f_raid().convert("RGBA")                   # C1 due but a raider is within 20 m: title + objective wait (max 10 s)
    d = ImageDraw.Draw(a, "RGBA")
    d.rounded_rectangle([TITLE_C[0] - 300, TITLE_C[1] - 36, TITLE_C[0] + 300, TITLE_C[1] + 36], 8, outline=(255, 230, 60, 200), width=2)
    d.text(TITLE_C, "(title waits: raider within 20 m, max 10 s)", font=F(20), fill=(255, 230, 60), anchor="mm", stroke_width=3, stroke_fill=(0, 0, 0))
    return a


AN = {
    "c1": [((TITLE_C[0] - 260, 250, TITLE_C[0] + 260, 314), "TITLE slot c(1024,282) 48px, 2.5 s hold", "below"),
           ((16, 36, 420, 66), "OBJECTIVE slot 20,40 tick + 26px line", "below")],
    "c2": [((1024 - 170, HINT_Y - 20, 1024 + 170, HINT_Y + 20), "HINT slot c(1024,772) 24px on a pill, h 40", "above")],
    "c4": [((TITLE_C[0] - 260, 250, TITLE_C[0] + 260, 314), "TITLE replaces ENGINE FROZEN (1st time)", "below"),
           (HB.STEPS, "the 8 coal pips count the step", "below")],
    "raid": [],
}


def timeline():
    """three lanes (TITLE / OBJECTIVE / HINT) over 0-30 s: what waits for what."""
    Wd, Hd = 2060, 420
    im = Image.new("RGB", (Wd, Hd), (22, 24, 27)); d = ImageDraw.Draw(im, "RGBA")
    d.text((30, 18), "What waits for what (seconds)", font=F(26), fill=TXT)
    x0, sx = 260, 58                                   # 0..30 s
    lanes = [("TITLE", 90), ("OBJECTIVE", 170), ("HINT", 250), ("RAID / FREEZE", 330)]
    for nm, y in lanes:
        d.text((30, y), nm, font=F(22), fill=DIM, anchor="lm")
        d.line([(x0, y), (x0 + 30 * sx, y)], fill=(50, 54, 62), width=1)
    for t in range(0, 31, 5):
        d.text((x0 + t * sx, 380), f"{t}", font=F(18), fill=DIM, anchor="mm")
    def seg(lane_y, t0, t1, col, lab):
        d.rounded_rectangle([x0 + t0 * sx, lane_y - 14, x0 + t1 * sx, lane_y + 14], 6, fill=col + (220,))
        d.text((x0 + t0 * sx + 8, lane_y), lab, font=F(17), fill=(20, 20, 24), anchor="lm")
    seg(330, 0, 6, (220, 60, 45), "raider within 20 m")
    seg(90, 6, 8.9, HB.ICE, "The fire is out")              # waits for the raid (here 6 s < 10 s cap)
    seg(170, 8.5, 30, BONE, "Crank the Engine awake (until done)")
    seg(250, 14, 22.5, BONE, "Get inside the warmth (C2, once)")
    d.text((x0 + 9 * sx, 120), "title: in 0.2 + hold 2.5 + out 0.4", font=F(16), fill=DIM, anchor="lm")
    d.text((x0 + 14.6 * sx, 304), "hint: waits for the title to finish; hides while a prompt is up; hold 8 s or until done, out 0.5", font=F(16), fill=DIM, anchor="lm")
    return im


if __name__ == "__main__":
    out = lambda s: os.path.join(DST, f"UI - Tutorial lines build sheet v01{s}.png")
    fr = {"c1": f_c1(), "c2": f_c2(), "c4": f_c4(), "raid": f_raid()}
    labels = {"c1": "C1 first COLD: title (flash slot) + objective", "c2": "C2 one-time hint (same slot as 'Make clips from bars')",
              "c4": "C4 first full freeze: title + objective, the pips count", "raid": "In a raid: C1/C4 wait (raider within 20 m, max 10 s)"}
    sh = HB.sheet([(HB.annotate(fr[k], AN[k]), labels[k]) for k in ("c1", "c2", "c4", "raid")],
                  "Tutorial lines build sheet v01: slots at 2048x960")
    tl = timeline()
    full = Image.new("RGB", (sh.width, sh.height + tl.height + 20), (22, 24, 27))
    full.paste(sh, (0, 0)); full.paste(tl, (0, sh.height + 10))
    full.save(out(""))
    for k, im in fr.items():
        im.convert("RGB").save(out(f" - {k}"))
    print("ok")
