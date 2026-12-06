"""Normal-play HUD after Lead call 15 (6 Dec): before/after pairs on the real 6 Dec captures, current FLAT look (no paint),
no rev gauge. Screens: 1 walking cold, 2 lit walking (as after Coder 1's Running fix), 3 raid, 4a stall, 4b crank.
Old HUD parts are painted out with a smooth fill (mockup step; smears there are the fill, not the game).
Run: python audit_after_v01.py -> reports/explore/ui/UI - Normal HUD after v01 - *.png"""
import math, os
from PIL import Image, ImageDraw, ImageFont
import rev_real_v01 as RR
import numpy as np


def paint_out(img, boxes):
    """RR.paint_out, then the grain taken back out on near-black sky (grain reads as a box there)."""
    res = RR.paint_out(img, boxes)
    a, r = np.asarray(img, np.float32), np.asarray(res, np.float32)
    dark = (a.max(2, keepdims=True) < 40)
    m = np.zeros(a.shape[:2] + (1,), bool)
    for x0, y0, x1, y1 in boxes:
        m[y0:y1, x0:x1] = True
    sky = np.median(a[~m[..., 0] & dark[..., 0]], 0)              # the plain sky colour of this capture
    filled_dark = r.max(2, keepdims=True) < 34                    # only where the smooth fill itself says "sky"
    out = np.where(m & filled_dark, sky, r)
    return Image.fromarray(np.clip(out, 0, 255).astype(np.uint8))
from look_v04 import DST

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), "..", ".."))
CAP = lambda s: os.path.join(ROOT, "reports", "playtest", f"2026-12-06_03-01_ui_{s}.png")
W, H = 2048, 960
F = lambda px, b=True: ImageFont.truetype(f"C:/Windows/Fonts/{'arialbd' if b else 'arial'}.ttf", px)
PANEL = (34, 37, 44, 215)
TXT = (236, 236, 236)
DIM = (170, 172, 178)
AMBER = (242, 178, 38)
LITC = (240, 200, 120)
COLDC = (120, 180, 235)
RED = (220, 60, 45)

# old HUD boxes on the 2048x960 captures
OBJ, TRAYS, PLUS, RING = (12, 28, 575, 74), (1528, 30, 1838, 160), (1450, 116, 1512, 152), (1846, 12, 2024, 194)
HINT, SMELT = (686, 812, 1364, 858), (646, 590, 1402, 628)
REVPANEL = (690, 572, 998, 882)
RAIDHINT, HEALTH = (26, 38, 424, 84), (18, 850, 292, 934)
FLASH, CARRYPOW = (700, 252, 1342, 308), (18, 866, 292, 954)


def ring(img, cx=1930, cy=102, r=76, word=None, time=None, frac=0.0, alert=None, pulse=1.0):
    """the engine ring, flat: one word when cold, the hot time (number + arc) when lit; Noise dots stay.
    alert: None / ('coal'|'ore', 'low'|'out'): one small icon on the ring that pulses; no words."""
    d = ImageDraw.Draw(img, "RGBA")
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=PANEL)
    for i in range(24):                                           # Noise dots (unchanged)
        a = math.radians(i * 15)
        x, y = cx + (r + 9) * math.cos(a), cy + (r + 9) * math.sin(a)
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(90, 94, 102, 220))
    if time:
        d.arc([cx - r + 7, cy - r + 7, cx + r - 7, cy + r - 7], 0, 360, fill=(60, 52, 40, 255), width=6)
        d.arc([cx - r + 7, cy - r + 7, cx + r - 7, cy + r - 7], -90, -90 + 360 * frac, fill=LITC, width=6)
        d.text((cx, cy), time, font=F(int(r * 0.52)), fill=LITC, anchor="mm")
    else:
        d.text((cx, cy), word, font=F(int(r * 0.5)), fill=COLDC, anchor="mm")
    if alert:
        kind, lvl = alert
        ax, ay = cx - r * 0.78, cy + r * 0.78
        col = AMBER if lvl == "low" else RED
        for k in range(3):
            rr = 22 + 7 * k * pulse
            d.ellipse([ax - rr, ay - rr, ax + rr, ay + rr], outline=col + (int(200 / (k + 1)),), width=3)
        d.ellipse([ax - 20, ay - 20, ax + 20, ay + 20], fill=(24, 26, 30, 240), outline=col, width=3)
        icon(d, ax, ay, kind)


def icon(d, x, y, kind):
    if kind == "coal":
        d.polygon([(x - 11, y + 3), (x - 6, y - 9), (x + 7, y - 10), (x + 12, y + 1), (x + 4, y + 10), (x - 8, y + 9)],
                  fill=(58, 58, 64), outline=(160, 164, 170))
    else:
        d.polygon([(x - 12, y + 6), (x - 4, y - 10), (x + 10, y - 6), (x + 12, y + 8)], fill=(176, 102, 52), outline=(230, 170, 110))
        d.line([(x - 4, y - 10), (x + 2, y + 8)], fill=(230, 170, 110), width=2)


def objective(img, stage=2, frac=0.0, target="2,000", quiet=False):
    """short objective: tick + 'Stage 2' + thin bar + number."""
    d = ImageDraw.Draw(img, "RGBA")
    a = 150 if quiet else 235
    d.rectangle([20, 40, 24, 62], fill=AMBER + (a,))
    d.text((36, 51), f"Stage {stage}", font=F(26), fill=TXT + (a,), anchor="lm")
    x0 = 36 + d.textlength(f"Stage {stage}", font=F(26)) + 16
    d.rounded_rectangle([x0, 47, x0 + 160, 55], 3, fill=(20, 22, 26, a))
    d.rounded_rectangle([x0, 47, x0 + max(4, 160 * frac), 55], 3, fill=AMBER + (a,))
    d.text((x0 + 176, 51), target, font=F(24, False), fill=DIM + (a,), anchor="lm")


def health_plate(img, hp=10, ammo="45", carried="225"):
    """one plate: health cells + ammo; no words."""
    d = ImageDraw.Draw(img, "RGBA")
    d.rounded_rectangle([22, 868, 330, 930], 6, fill=PANEL)
    for i in range(10):
        x = 36 + i * 19
        d.rectangle([x, 884, x + 14, 914], fill=(236, 228, 206) if i < hp else (70, 72, 78))
        # cells only: 10 = full
    d.text((236, 899), ammo, font=F(32), fill=TXT, anchor="lm")
    d.text((236 + d.textlength(ammo, font=F(32)) + 6, 905), "/" + carried, font=F(20, False), fill=DIM, anchor="lm")


def spin_bar(img, frac, taps_done, taps=6):
    """crank: the one thing: a spin bar with one pip per tap/beat, no sentence."""
    d = ImageDraw.Draw(img, "RGBA")
    x0, x1, y = 774, 1274, 600
    d.rounded_rectangle([x0 - 10, y - 18, x1 + 10, y + 44], 8, fill=PANEL)
    d.rounded_rectangle([x0, y - 6, x1, y + 8], 5, fill=(20, 22, 26))
    d.rounded_rectangle([x0, y - 6, x0 + (x1 - x0) * frac, y + 8], 5, fill=COLDC)
    for i in range(taps):
        px = x0 + (x1 - x0) * (i + 0.5) / taps
        on = i < taps_done
        d.ellipse([px - 7, y + 20, px + 7, y + 34], fill=COLDC if on else (60, 64, 72), outline=(20, 22, 26))


def prompt(img, key, verb):
    """C4-style prompt: a key cap + one verb, bottom centre."""
    d = ImageDraw.Draw(img, "RGBA")
    tw = d.textlength(verb, font=F(28))
    w = 52 + 14 + tw
    x = 1024 - w / 2
    d.rounded_rectangle([x - 14, 812, x + w + 14, 860], 8, fill=PANEL)
    d.rounded_rectangle([x, 818, x + 44, 854], 6, fill=(236, 236, 236), outline=(90, 94, 102), width=2)
    d.text((x + 22, 836), key, font=F(26), fill=(30, 30, 34), anchor="mm")
    d.text((x + 58, 836), verb, font=F(28), fill=TXT, anchor="lm")


def flash(img, s):
    d = ImageDraw.Draw(img, "RGBA")
    d.text((1024 + 3, 282 + 3), s, font=F(52), fill=(0, 0, 0, 140), anchor="mm")
    d.text((1024, 282), s, font=F(52), fill=COLDC, anchor="mm")


def hotbar_from(src, img):
    """the hotbar copied 1:1 from ui_1_walk (same build, same place); it comes back while walking after the fix."""
    box = (686, 886, 1362, 958)
    img.paste(src.crop(box), box[:2])


# ---------------- the screens ----------------
def s_walk():
    b = Image.open(CAP("1_walk")).convert("RGB")
    a = paint_out(b, [OBJ, TRAYS, RING, HINT])
    objective(a, frac=0.0)
    ring(a, word="COLD")
    return b, a, "1. Walking, engine cold", ["KEEP: engine ring (one word), hotbar, short objective",
                                             "ON DEMAND: trays plate (Alt / engine window)", "once-hint faded (lab hint)"]


def s_litwalk(alert=None):
    b = Image.open(CAP("6_lit_walk_away")).convert("RGB")
    a = paint_out(b, [TRAYS, PLUS, RING, SMELT, REVPANEL])
    hotbar_from(Image.open(CAP("1_walk")).convert("RGB"), a)
    objective(a, frac=0.01, quiet=True)
    ring(a, time="4:53", frac=0.81, alert=alert)
    return b, a, "2. Lit, walking (as after the fix)", ["KEEP: ring = hot time (number + arc), hotbar", "QUIET: objective",
                                                         "CUT: SmeltLine, +30, rev gauge off the lever", "ADD: starving alert on the ring (not on here)"]


def s_raid():
    b = Image.open(CAP("8_raid_later")).convert("RGB")
    a = paint_out(b, [RAIDHINT, SMELT, RING, HEALTH])
    health_plate(a)
    ring(a, cx=1966, cy=76, r=48, time="4:39", frac=0.77)
    return b, a, "3. Raid (no raider in view yet)", ["KEEP: crosshair, health cells + ammo on one plate", "QUIET: small ring (+ starving alert)",
                                                     "CUT: SmeltLine, key hint after the 1st raid, words on the plate"]


def s_stall():
    b = Image.open(CAP("9_stall")).convert("RGB")
    a = paint_out(b, [OBJ, TRAYS, RING, FLASH, SMELT, HINT, CARRYPOW])
    objective(a, frac=0.045)
    ring(a, word="COLD")
    flash(a, "ENGINE STALLED")
    spin_bar(a, 0.0, 0)
    prompt(a, "F", "Crank")
    return b, a, "4a. Stall (the moment it stalls)", ["KEEP: 2-word flash, spin bar + pips, 'F Crank'", "CUT: sentences, trays plate, POWER x0.5",
                                                      "(CARRY 0 auto-hides)"]


def s_crank():
    b = Image.open(CAP("10_crank")).convert("RGB")
    a = paint_out(b, [OBJ, TRAYS, RING, SMELT, HINT, CARRYPOW])
    objective(a, frac=0.045)
    ring(a, word="COLD")
    spin_bar(a, 0.25, 2)
    prompt(a, "F", "Crank")
    return b, a, "4b. Cranking (2 of 6 taps)", ["KEEP: spin bar with one pip per tap, 'F Crank'", "CUT: '(6 taps)' sentence, trays plate, POWER x0.5"]


def tag(img, s):
    d = ImageDraw.Draw(img, "RGBA")
    tw = d.textlength(s, font=F(20))
    d.rectangle([W - tw - 24, H - 34, W, H], fill=(0, 0, 0, 200))
    d.text((W - tw - 12, H - 17), s, font=F(20), fill=TXT, anchor="lm")
    return img


def pair(b, a, title, notes):
    tw, th = 980, int(H * 980 / W)
    pg = Image.new("RGB", (40 + 2 * (tw + 30), 150 + th + 40 + 32 * len(notes)), (22, 24, 27))
    d = ImageDraw.Draw(pg)
    d.text((40, 28), title, font=F(32), fill=TXT)
    for i, (im, lab) in enumerate(((b, "BEFORE: game capture 6 Dec"), (a, "AFTER: Lead call 15 (old HUD painted out, flat look)"))):
        x = 40 + i * (tw + 30)
        d.text((x, 84), lab, font=F(22, False), fill=AMBER if i else DIM)
        pg.paste(im.resize((tw, th), Image.LANCZOS), (x, 118))
    for k, n in enumerate(notes):
        d.text((40, 118 + th + 24 + 32 * k), n, font=F(22, False), fill=TXT)
    return pg


def alert_strip():
    """the starving alert, cropped 1:1 from the lit-walking after frame: normal / coal low / ore low / coal out."""
    states = [(None, "normal"), (("coal", "low"), "coal running low: amber, pulses"), (("ore", "low"), "ore running low: amber, pulses"),
              (("coal", "out"), "coal out: red (the engine goes cold), pulses")]
    st = Image.new("RGB", (40 + 4 * 470, 420), (22, 24, 27))
    d = ImageDraw.Draw(st)
    d.text((40, 24), "2+. The starving alert on the ring (Lead's add): one icon, no words, quiet until it matters", font=F(28), fill=TXT)
    for i, (al, lab) in enumerate(states):
        _, a, *_ = s_litwalk(alert=al)
        st.paste(a.crop((1660, 0, 2048, 260)), (40 + i * 470, 80))
        d.text((40 + i * 470, 360), lab, font=F(20, False), fill=AMBER if al else DIM)
    return st


if __name__ == "__main__":
    out = lambda s: os.path.join(DST, f"UI - Normal HUD after v01 - {s}.png")
    pairs = []
    for key, fn in (("1 walking", s_walk), ("2 lit walking", s_litwalk), ("3 raid", s_raid), ("4a stall", s_stall), ("4b crank", s_crank)):
        b, a, title, notes = fn()
        tag(a.copy(), "AFTER " + title.split(" (")[0] + " (6 Dec capture, flat)").save(out(f"{key} after"))
        pg = pair(b, a, title, notes)
        pg.save(out(f"{key} pair"))
        pairs.append(pg)
    al = alert_strip()
    al.save(out("2 starving alert"))
    sh = Image.new("RGB", (pairs[0].width, sum(p.height for p in pairs) + al.height + 120), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 30), "Normal-play HUD after v01 (Lead call 15): before / after on the real 6 Dec captures. Flat look; no rev gauge (waits on the board).",
           font=F(30), fill=TXT)
    y = 100
    for p in pairs[:2]:
        sh.paste(p, (0, y)); y += p.height
    sh.paste(al, (0, y)); y += al.height
    for p in pairs[2:]:
        sh.paste(p, (0, y)); y += p.height
    sh.save(out("sheet"))
    print("ok")
