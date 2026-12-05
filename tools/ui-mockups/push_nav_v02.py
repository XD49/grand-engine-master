"""Final push HUD + navigation v02 (Lead review, 6 Dec): map A pulled colder (style C: grey survey paper, frozen
lakes with cracks, Stems instead of trees); the hold ring checked on bright snow (thicker arc, solid back-plate);
the stall band shows beats landed (pips, no seconds).
Run: python push_nav_v02.py  ->  reports/explore/ui/*v02.png"""
import push_nav_v01 as V1
from push_nav_v01 import *

RING = dict(w=14, plate=245)            # v02 ring: 14 px arc on a near-solid dark disc


def snow_bg():
    im = bg(*WALL)
    return Image.blend(im, Image.new("RGB", im.size, (236, 238, 240)), 0.62)      # a bright snow field stand-in


def wall_check():
    """same frame on bright snow: v01 ring (left) vs v02 ring (right)."""
    out = []
    for v2 in (False, True):
        img = snow_bg()
        d = ImageDraw.Draw(img, "RGBA")
        swarm(d, 60, 3, (560, 470, 1500, 640))
        push_plate(img, 0.58, "2:47 to go", 101, 4, None)
        if v2:
            hold_ring(img, 0.16, "0:07", low=True, **RING)
        else:
            hold_ring(img, 0.16, "0:07", low=True)
        crosshair(d); ammo(img); health(img, 0.7)
        verbs(d, W // 2, 967, "Pistol", [("LMB", "Shoot"), ("RMB", "Aim"), ("R", "Reload")])
        hotbar(img, 1004, HOT, 0)
        out.append(img)
    return out


def moment_wall2():
    img = bg(*WALL, tint=(60, 40, 30))
    d = ImageDraw.Draw(img, "RGBA")
    swarm(d, 60, 3, (560, 470, 1500, 640))
    push_plate(img, 0.58, "2:47 to go", 101, 4, None)
    hold_ring(img, 0.16, "0:07", low=True, **RING)
    crosshair(d); ammo(img); health(img, 0.7)
    verbs(d, W // 2, 967, "Pistol", [("LMB", "Shoot"), ("RMB", "Aim"), ("R", "Reload")])
    hotbar(img, 1004, HOT, 0)
    return tag(img, "Final push v02  2. out on the wall, hold ring low (0:07): thicker arc on a solid back-plate")


def moment_stall2(landed=3, need=10):
    img = bg(*LEVER, tint=(40, 60, 80), dim=0.8)
    d = ImageDraw.Draw(img, "RGBA")
    push_plate(img, 0.44, "3:40 to go", 61, 0, 0)
    hold_ring(img, 0.0, "0:00", **RING)
    y = 470
    worn_plate(img, (W // 2 - 300, y, W // 2 + 300, y + 128), 71, 2)
    text(d, (W // 2, y + 30), "STALL", font("stencil", 44), col="white", anchor="mm")
    text(d, (W // 2, y + 66), "The engine coasts down. Crank it back on the beat.", font("bcs", 20), anchor="mm")
    pw, g = 36, 8                                         # one pip per crank landed on the beat
    x0 = W // 2 - (need * pw + (need - 1) * g) // 2
    for i in range(need):
        x = x0 + i * (pw + g)
        d.rectangle([x, y + 92, x + pw, y + 110], fill=AMBER if i < landed else (52, 55, 61), outline=PAL["ink"])
    worn_plate(img, (24, H - 140, 420, H - 92), 24, 2, rivets=False)
    text(d, (40, H - 116), "West face scarred: -5% for this push", font("bcs", 19), anchor="lm")
    health(img, 0.9)
    verbs(d, W // 2, 967, "Crank", [("E", "Crank on the beat"), ("Esc", "Let go")])
    hotbar(img, 1004, HOT, None)
    return tag(img, "Final push v02  3. a stall: beats landed as pips (3 of 10), no seconds shown")


def map_c():
    V1.tag = lambda img, s: img                           # v01's label names styles A/B only; label it here
    img = map_screen("C")
    V1.tag = tag
    return tag(img, "Navigation v02  map A, colder: grey survey sheet, frozen lakes, Stems. Explored only, your pins, Home always.")


if __name__ == "__main__":
    a, b = wall_check()
    options_sheet(a, b, "v01 ring (10 px arc, see-through disc)", "v02 ring (14 px arc, solid back-plate)",
                  "Hold ring on bright snow, 0:07 left", pick_a=False).save(os.path.join(DST, "UI - Final push ring on snow check v02.png"))
    moment_wall2().save(os.path.join(DST, "UI - Final push HUD 2 wall v02.png"))
    moment_stall2().save(os.path.join(DST, "UI - Final push HUD 3 stall v02.png"))
    map_c().save(os.path.join(DST, "UI - Navigation map A v02.png"))
    print("ok")
