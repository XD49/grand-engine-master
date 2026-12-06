"""Lean HUD build sheet v01 (6 Dec, roadmap M1-10; lock lead-hud-less-info + systems-cold-shrink / warm-ring-v01).
Real 6 Dec captures, the approved 'Normal HUD after v01' parts, plus: ring colour states (normal yellow / bonus red / cold ice),
the cold drain (warm ring shrinking) and the full-freeze state (ring at zero: coal 8 + crank + ship).
Writes reports/explore/ui/UI - Lean HUD build sheet v01*.png and textures to ArtSource/UI/HUD/.
Run: python hud_build_v01.py"""
import math, os
from PIL import Image, ImageDraw, ImageFilter
import audit_after_v01 as A
from audit_after_v01 import F, PANEL, TXT, DIM, AMBER, CAP, paint_out
from look_v04 import DST

W, H = A.W, A.H
TEX = os.path.join(A.ROOT, "ArtSource", "UI", "HUD")
YEL_ARC, YEL_TXT = (242, 178, 38), (240, 200, 120)
RED = (220, 60, 45)
ICE, ICE_W = (120, 180, 235), (240, 246, 255)
TRACK = (60, 52, 40)
RING_N = dict(cx=1930, cy=102, r=76)
RING_S = dict(cx=1966, cy=76, r=48)


def ring(img, cx, cy, r, state="normal", time=None, frac=0.0, alert=None):
    """state: normal (yellow hot time) / bonus (red time left) / cold (ice word + draining warm-area arc) / frozen (white, empty)."""
    d = ImageDraw.Draw(img, "RGBA")
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=PANEL)
    for i in range(24):
        a = math.radians(i * 15)
        x, y = cx + (r + 9) * math.cos(a), cy + (r + 9) * math.sin(a)
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(90, 94, 102, 220))
    box = [cx - r + 7, cy - r + 7, cx + r - 7, cy + r - 7]
    fs = int(r * 0.52)
    if state in ("normal", "bonus"):
        arc, txt = (YEL_ARC, YEL_TXT) if state == "normal" else (RED, RED)
        d.arc(box, 0, 360, fill=TRACK if state == "normal" else (60, 30, 28), width=6)
        d.arc(box, -90, -90 + 360 * frac, fill=arc, width=6)
        d.text((cx, cy), time, font=F(fs), fill=txt, anchor="mm")
    elif state == "cold":
        d.ellipse([cx - r, cy - r, cx + r, cy + r], outline=ICE_W + (230,), width=3)       # white frost rim
        d.arc(box, 0, 360, fill=(36, 50, 66), width=6)
        d.arc(box, -90, -90 + 360 * frac, fill=ICE, width=6)                               # warm area left, drains
        d.text((cx, cy), "COLD", font=F(int(r * 0.42)), fill=ICE, anchor="mm")
    else:                                                                                   # frozen: ring at zero
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(206, 222, 238, 235), outline=ICE_W, width=4)
        frost(d, cx, cy, r)
        snow(d, cx, cy, r * 0.42, (40, 70, 110), 5)
    if alert:
        A_alert(d, cx, cy, r, alert)


def frost(d, cx, cy, r):
    """frost spikes growing in from the rim (white on ice)."""
    for k in range(18):
        a = math.radians(k * 20 + 7)
        l = r * (0.18 + 0.12 * (k % 3))
        p0 = (cx + r * math.cos(a), cy + r * math.sin(a))
        p1 = (cx + (r - l) * math.cos(a), cy + (r - l) * math.sin(a))
        d.line([p0, p1], fill=(255, 255, 255, 230), width=3)


def snow(d, cx, cy, s, col, w):
    for k in range(3):
        a = math.radians(90 + k * 60)
        dx, dy = s * math.cos(a), s * math.sin(a)
        d.line([(cx - dx, cy - dy), (cx + dx, cy + dy)], fill=col, width=w)
        for sgn in (-1, 1):
            bx, by = cx + sgn * dx * 0.62, cy + sgn * dy * 0.62
            for t in (-35, 35):
                b = a + math.radians(t) + (0 if sgn > 0 else math.pi)
                d.line([(bx, by), (bx + s * 0.3 * math.cos(b), by + s * 0.3 * math.sin(b))], fill=col, width=w - 2)


def A_alert(d, cx, cy, r, alert):
    kind, lvl = alert
    ax, ay = cx - r * 0.78, cy + r * 0.78
    col = AMBER if lvl == "low" else RED
    for k in range(3):
        rr = 22 + 7 * k
        d.ellipse([ax - rr, ay - rr, ax + rr, ay + rr], outline=col + (int(200 / (k + 1)),), width=3)
    d.ellipse([ax - 20, ay - 20, ax + 20, ay + 20], fill=(24, 26, 30, 240), outline=col, width=3)
    A.icon(d, ax, ay, kind)


# ---- freeze steps: coal 8 / crank / ship, as three icon cells under the ring ----
STEPS = (1760, 198, 2036, 276)


def ic_crank(d, x, y, col, k=2.3):
    d.ellipse([x - 7 * k, y - 7 * k + 6, x + 7 * k - 6, y + 7 * k - 6 + 6], outline=col, width=4)
    cx, cy = x - 3, y + 3
    d.line([(cx, cy), (cx + 12 * k, cy - 10 * k)], fill=col, width=5)
    d.line([(cx + 12 * k, cy - 10 * k), (cx + 12 * k, cy + 2 * k)], fill=col, width=6)


def ic_ship(d, x, y, col, k=1.5):
    d.rectangle([x - 12 * k, y + 4 * k, x + 12 * k, y + 11 * k], fill=col)                     # a bar
    d.polygon([(x, y - 14 * k), (x - 9 * k, y - 4 * k), (x + 9 * k, y - 4 * k)], fill=col)     # going out (up)
    d.line([(x, y - 4 * k), (x, y + 2 * k)], fill=col, width=int(5 * k))


def freeze_steps(img, coal=3, cranked=False, shipped=False):
    d = ImageDraw.Draw(img, "RGBA")
    x0, y0, x1, y1 = STEPS
    d.rounded_rectangle(STEPS, 8, fill=PANEL)
    cw = (x1 - x0) / 3
    for i in range(3):
        cx, cy = x0 + cw * (i + 0.5), (y0 + y1) / 2 - 4
        done = (coal >= 8, cranked, shipped)[i]
        now = i == [coal >= 8, cranked, shipped].index(False) if False in (coal >= 8, cranked, shipped) else False
        col = ICE_W if (done or now) else (110, 116, 126)
        if i == 0:
            d.ellipse([cx - 20, cy - 20, cx + 20, cy + 20], outline=col, width=2)
            A.icon(d, cx, cy, "coal")
            for k in range(8):                                                  # 8 pips = coal in the chamber
                px = cx - 38 + k * 10
                d.rectangle([px, y1 - 12, px + 6, y1 - 6], fill=ICE_W if k < coal else (70, 74, 82))
        elif i == 1:
            ic_crank(d, cx - 4, cy, col)
        else:
            ic_ship(d, cx, cy, col)
        if now:
            d.rounded_rectangle([cx - cw / 2 + 4, y0 + 4, cx + cw / 2 - 4, y1 - 4], 6, outline=ICE + (255,), width=2)
        if done:
            d.line([(cx + 18, cy - 12), (cx + 22, cy - 8), (cx + 30, cy - 18)], fill=ICE_W, width=3)


def flash(img, s, col=ICE):
    d = ImageDraw.Draw(img, "RGBA")
    d.text((1027, 285), s, font=F(52), fill=(0, 0, 0, 140), anchor="mm")
    d.text((1024, 282), s, font=F(52), fill=col, anchor="mm")


def frost_vignette(img, amount=0.6):
    """screen-edge frost for the frozen state (edges only, never the centre)."""
    m = Image.new("L", (W, H), 0)
    ImageDraw.Draw(m).rectangle([0, 0, W, H], outline=255, width=60)
    m = m.filter(ImageFilter.GaussianBlur(40)).point(lambda v: int(v * amount))
    img.paste(Image.new("RGB", (W, H), ICE_W), (0, 0), m)


# ---------------- frames ----------------
def base_walk():
    b = Image.open(CAP("1_walk")).convert("RGB")
    return paint_out(b, [A.OBJ, A.TRAYS, A.RING, A.HINT])


def base_lit():
    b = Image.open(CAP("6_lit_walk_away")).convert("RGB")
    a = paint_out(b, [A.TRAYS, A.PLUS, A.RING, A.SMELT, A.REVPANEL])
    A.hotbar_from(Image.open(CAP("1_walk")).convert("RGB"), a)
    return a


def f_normal(alert=None):
    a = base_lit(); A.objective(a, frac=0.31); ring(a, **RING_N, state="normal", time="4:53", frac=0.81, alert=alert); return a


def f_bonus():
    a = base_lit(); A.objective(a, frac=0.31); ring(a, **RING_N, state="bonus", time="0:42", frac=0.7); return a


def f_cold():
    a = base_walk(); A.objective(a, frac=0.31); ring(a, **RING_N, state="cold", frac=0.55); return a


def f_frozen(coal=3):
    a = base_walk(); frost_vignette(a)
    A.objective(a, frac=0.31, quiet=True)
    ring(a, **RING_N, state="frozen")
    freeze_steps(a, coal=coal)
    return a


def f_frozen_flash():
    a = f_frozen(coal=0); flash(a, "ENGINE FROZEN"); return a


def f_raid():
    b = Image.open(CAP("8_raid_later")).convert("RGB")
    a = paint_out(b, [A.RAIDHINT, A.SMELT, A.RING, A.HEALTH])
    A.health_plate(a); ring(a, **RING_S, state="normal", time="4:39", frac=0.77); return a


def f_crank():
    b = Image.open(CAP("10_crank")).convert("RGB")
    a = paint_out(b, [A.OBJ, A.TRAYS, A.RING, A.SMELT, A.HINT, A.CARRYPOW])
    A.objective(a, frac=0.045); ring(a, **RING_N, state="cold", frac=0.2); A.spin_bar(a, 0.25, 2); A.prompt(a, "F", "Crank"); return a


# ---------------- annotation ----------------
Y = (255, 230, 60)


def note(d, r, lab, where="below", fs=22):
    x0, y0, x1, y1 = [int(v) for v in r]
    d.rectangle([x0, y0, x1, y1], outline=Y + (255,), width=2)
    f = F(fs)
    tw = d.textlength(lab, font=f)
    tx = min(max(x0, 8), W - tw - 8)
    ty = y1 + 6 if where == "below" else y0 - fs - 8
    d.text((tx, ty), lab, font=f, fill=Y, stroke_width=3, stroke_fill=(0, 0, 0))


def p(v, n):
    return f"{100 * v / n:.1f}%"


def annotate(img, items):
    a = img.copy(); d = ImageDraw.Draw(a, "RGBA")
    for r, lab, where in items:
        note(d, r, lab, where)
    return a


def ringbox(c):
    return (c["cx"] - c["r"] - 11, c["cy"] - c["r"] - 11, c["cx"] + c["r"] + 11, c["cy"] + c["r"] + 11)


AN_NORMAL = [
    ((16, 36, 470, 66), "OBJECTIVE 16,36 (0.8%,3.8%) h 30 | tick + 'Stage N' 26px + bar 160x8 + target", "below"),
    (ringbox(RING_N), "RING c(1930,102) r76 = (94.2%,10.6%) r 7.9%H", "below"),
    ((686, 886, 1362, 958), "HOTBAR 686,886-1362,958 (33.5-66.5% x, 92.3-99.8% y) unchanged", "above"),
]
AN_RAID = [
    ((22, 868, 330, 930), "FIGHT PLATE 22,868-330,930 (1.1-16.1% x, 90.4-96.9% y)", "above"),
    (ringbox(RING_S), "SMALL RING c(1966,76) r48", "below"),
]
AN_CRANK = [
    ((764, 582, 1284, 644), "SPIN BAR panel 764,582-1284,644 (37.3-62.7% x, 60.6-67.1% y), 6 pips", "above"),
    ((1024 - 110, 806, 1024 + 110, 866), "PROMPT key cap + verb, centre x 50%, y 812-860", "below"),
]
AN_FROZEN = [
    (STEPS, f"FREEZE STEPS {STEPS[0]},{STEPS[1]}-{STEPS[2]},{STEPS[3]} ({p(STEPS[0], W)}-{p(STEPS[2], W)} x, {p(STEPS[1], H)}-{p(STEPS[3], H)} y)", "below"),
    ((620, 248, 1428, 318), "FLASH 52px centre (1024,282) 2 words, 2.5 s", "below"),
]


def sheet(frames, title, cols=2, tw=1000):
    th = int(H * tw / W)
    rows = (len(frames) + cols - 1) // cols
    sh = Image.new("RGB", (cols * tw + (cols + 1) * 30, rows * (th + 50) + 80), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((30, 22), title, font=F(28), fill=TXT)
    for i, (im, lab) in enumerate(frames):
        x, y = 30 + (i % cols) * (tw + 30), 70 + (i // cols) * (th + 50)
        sh.paste(im.convert("RGB").resize((tw, th), Image.LANCZOS), (x, y))
        d.text((x, y + th + 8), lab, font=F(22), fill=TXT)
    return sh


def ring_strip():
    """the ring in every state, at 2x, on the real HUD corner."""
    bg = base_lit().crop((1760, 0, 2048, 270))
    states = [("normal", dict(state="normal", time="4:53", frac=0.81)), ("bonus", dict(state="bonus", time="0:42", frac=0.7)),
              ("cold", dict(state="cold", frac=0.55)), ("frozen", dict(state="frozen")),
              ("coal low", dict(state="normal", time="1:12", frac=0.2, alert=("coal", "low"))),
              ("coal out", dict(state="cold", frac=0.9, alert=("coal", "out")))]
    out = Image.new("RGB", (len(states) * 300 + 30, 340), (22, 24, 27))
    d = ImageDraw.Draw(out)
    for i, (lab, kw) in enumerate(states):
        t = bg.copy().convert("RGBA")
        ring(t, cx=170, cy=102, r=76, **kw)
        if kw["state"] == "frozen":
            pass
        out.paste(t.convert("RGB").crop((20, 0, 290, 230)).resize((270, 230)), (30 + i * 300, 30))
        d.text((30 + i * 300, 272), lab, font=F(24), fill=TXT)
    return out


# ---------------- textures ----------------
def export_textures():
    os.makedirs(TEX, exist_ok=True)
    def save(im, n): im.save(os.path.join(TEX, n))
    # ring plate 192 (r76 disc + noise dots at r85), drawn white-free: the arcs/text are code
    im = Image.new("RGBA", (192, 192), (0, 0, 0, 0)); ring_plate = ImageDraw.Draw(im, "RGBA")
    ring_plate.ellipse([20, 20, 172, 172], fill=PANEL)
    for i in range(24):
        a = math.radians(i * 15); x, y = 96 + 85 * math.cos(a), 96 + 85 * math.sin(a)
        ring_plate.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(90, 94, 102, 220))
    save(im, "hud_ring_plate_192.png")
    # frozen ring face 192 (ice disc + frost spikes + snowflake)
    im = Image.new("RGBA", (192, 192), (0, 0, 0, 0)); dd = ImageDraw.Draw(im, "RGBA")
    dd.ellipse([20, 20, 172, 172], fill=(206, 222, 238, 235), outline=ICE_W, width=4); frost(dd, 96, 96, 76); snow(dd, 96, 96, 32, (40, 70, 110), 5)
    save(im, "hud_ring_frozen_192.png")
    # frost rim overlay for the cold ring (white ring 3 px), 192
    im = Image.new("RGBA", (192, 192), (0, 0, 0, 0)); ImageDraw.Draw(im).ellipse([20, 20, 172, 172], outline=ICE_W + (230,), width=3)
    save(im, "hud_ring_frost_rim_192.png")
    # icons 64 (coal, ore, crank, ship) white-on-clear where tinted; coal/ore in their own colours
    for n, fn in (("coal", lambda d: A.icon(d, 32, 32, "coal")), ("ore", lambda d: A.icon(d, 32, 32, "ore")),
                  ("crank", lambda d: ic_crank(d, 26, 34, ICE_W)), ("ship", lambda d: ic_ship(d, 32, 34, ICE_W))):
        im = Image.new("RGBA", (64, 64), (0, 0, 0, 0)); d = ImageDraw.Draw(im, "RGBA")
        fn(d)
        im = im.resize((64, 64))
        save(im, f"hud_icon_{n}_64.png")
    # alert badge 64 (dark disc + white outline: tint amber/red in code)
    im = Image.new("RGBA", (64, 64), (0, 0, 0, 0)); ImageDraw.Draw(im).ellipse([12, 12, 52, 52], fill=(24, 26, 30, 240), outline=(255, 255, 255), width=3)
    save(im, "hud_alert_badge_64.png")
    # panel 9-slice 32 (radius 8), key cap 9-slice 48
    im = Image.new("RGBA", (32, 32), (0, 0, 0, 0)); ImageDraw.Draw(im).rounded_rectangle([0, 0, 31, 31], 8, fill=PANEL)
    save(im, "hud_panel_9slice_b10.png")
    im = Image.new("RGBA", (48, 48), (0, 0, 0, 0)); ImageDraw.Draw(im).rounded_rectangle([2, 2, 45, 45], 6, fill=(236, 236, 236), outline=(90, 94, 102), width=2)
    save(im, "hud_keycap_9slice_b10.png")
    # health cell 16x32 (white: tint full #ECE4CE / empty #46484E)
    save(Image.new("RGBA", (16, 32), (255, 255, 255, 255)), "hud_cell_16x32.png")
    # frost vignette 512x256 (stretched to screen)
    m = Image.new("L", (512, 256), 0); ImageDraw.Draw(m).rectangle([0, 0, 511, 255], outline=255, width=16)
    m = m.filter(ImageFilter.GaussianBlur(10))
    im = Image.new("RGBA", (512, 256), ICE_W + (0,)); im.putalpha(m); save(im, "hud_frost_vignette_512x256.png")


if __name__ == "__main__":
    out = lambda s: os.path.join(DST, f"UI - Lean HUD build sheet v01{s}.png")
    n, r, c, fz, ff, co, bo = f_normal(), f_raid(), f_crank(), f_frozen(), f_frozen_flash(), f_cold(), f_bonus()
    sheet([(annotate(n, AN_NORMAL), "A. Lit, walking: normal (yellow ring = hot time)"),
           (annotate(r, AN_RAID), "B. Raid: fight plate + small ring"),
           (annotate(c, AN_CRANK), "C. Cranking after a stall"),
           (annotate(fz, AN_FROZEN + [(ringbox(RING_N), "FROZEN RING", "above")]), "D. Full freeze (ring at zero): coal 3/8, crank, ship")],
          "Lean HUD build sheet v01: positions at 2048x960 (anchor = nearest corner/edge)").save(out(""))
    for im, s in ((n, "normal"), (bo, "bonus"), (co, "cold"), (fz, "full freeze"), (ff, "full freeze flash"), (r, "raid"), (c, "crank")):
        im.convert("RGB").save(out(f" - {s}"))
    ring_strip().save(out(" - ring states"))
    export_textures()
    print("ok")
