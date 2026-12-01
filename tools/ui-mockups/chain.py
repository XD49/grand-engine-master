from mock import *
from burn import dial_svg

# shifts at these times (s) with grades; 0-3.2 s window
SH = [(0.0, "PERFECT", "#FFD98A"), (0.9, "PERFECT", "#FFD98A"), (1.75, "CLEAN", "#E6DDC8"), (2.55, "SHORT", "#8E9199")]
T0, T1, X0, X1 = -0.2, 3.3, 330, 1860
tx = lambda t: X0 + (t - T0) / (T1 - T0) * (X1 - X0)

def bar(t0, t1, col, label="", op=1.0, cut=False, dashed=False):
    x0, x1 = tx(t0), tx(t1)
    st = f"border:2px dashed {col};background:transparent" if dashed else f"background:{col}"
    end = '<div style="position:absolute;right:-3px;top:-6px;width:4px;height:44px;background:#E8553C"></div>' if cut else ""
    return (f'<div class="abs" style="left:{x0:.0f}px;width:{x1-x0:.0f}px;top:4px;height:32px;{st};opacity:{op};border-radius:4px;'
            f'font:700 15px Bahnschrift;color:#1C1E22;padding:7px 8px;white-space:nowrap;overflow:hidden">{label}{end}</div>')

def lane(name, note, inner, h=40):
    return (f'<div style="position:relative;height:{h+16}px;border-top:1px solid #8E919933">'
            f'<div class="abs" style="left:34px;top:6px;width:280px"><div style="font:700 19px Bahnschrift;color:#E6DDC8">{name}</div>'
            f'<div style="font:400 15px Bahnschrift;color:#C9CBD1">{note}</div></div>'
            f'<div class="abs" style="left:0;top:6px;width:1920px;height:{h}px">{inner}</div></div>')

def frame(rev, tag, tcol, dots, ratio, ring, label):
    d = dial_svg(rev=rev)
    if not ring:  # drop the gold burst rings (last two circles)
        i = d.rfind('<circle cx="'); i = d.rfind('<circle cx="', 0, i); d = d[:i] + '</svg>'
    dd = "".join(f'<div style="width:22px;height:22px;border-radius:50%;background:{c};border:2px solid #111;opacity:{1 if c != "#4C4F57" else .7}"></div>' for c in dots)
    return (f'<div style="width:420px">'
            f'<div style="position:relative;width:420px;height:300px;background:#2B2E33;border:2px solid #8E919955;border-radius:6px;overflow:hidden">'
            f'<div class="abs" style="left:0;top:14px;width:420px;text-align:center;font:700 34px Bahnschrift;color:{tcol};text-shadow:0 0 12px #FF7A2688;height:40px">{tag}</div>'
            f'<div class="abs" style="left:0;top:58px;width:420px;display:flex;justify-content:center;gap:10px">{dd}</div>'
            f'<div class="abs" style="left:-70px;top:70px;transform:scale(.75);transform-origin:280px 0">{d}</div>'
            f'<div class="abs" style="left:14px;top:226px;font:700 46px Bahnschrift;color:#FFD98A;text-shadow:0 0 10px #FF7A2688">{ratio}</div>'
            f'<div class="abs" style="left:16px;top:208px" class="lab"><span class="lab">Ratio</span></div></div>'
            f'<div style="font:600 18px Bahnschrift;color:#D8A24A;margin-top:8px">{label}</div></div>')

def chain():
    G, W, S, O = "#FFD98A", "#E6DDC8", "#8E9199", "#4C4F57"
    frames = [
        frame(.62, "PERFECT", G, [G, O, O, O], "×2.25", True, "0.00 s  perfect lands: tag, 1st dot, gold ring"),
        frame(.40, "", G, [G, O, O, O], "×2.50", False, "0.40 s  tag gone, ratio done rolling, gas live"),
        frame(.63, "PERFECT", G, [G, G, O, O], "×2.75", True, "0.90 s  next perfect: everything restarts, no queue"),
        frame(.57, "CLEAN", W, [G, G, W, O], "×3.00", False, "1.75 s  clean: bone tag, 3rd dot, no ring"),
    ]
    top = '<div style="display:flex;gap:28px;padding:0 34px">' + "".join(frames) + '</div>'
    # timeline
    ticks = "".join(f'<div class="abs" style="left:{tx(t):.0f}px;top:0;height:100%;border-left:1px solid #8E919933"></div>'
                    f'<div class="abs" style="left:{tx(t)-14:.0f}px;top:-24px;font:500 14px Bahnschrift;color:#8E9199">{t:.1f} s</div>'
                    for t in [0, .5, 1, 1.5, 2, 2.5, 3])
    marks = "".join(f'<div class="abs" style="left:{tx(t):.0f}px;top:0;height:100%;border-left:3px solid {c}"></div>'
                    f'<div class="abs" style="left:{tx(t)+6:.0f}px;top:-48px;font:700 15px Bahnschrift;color:{c}">E {g.lower()}</div>' for t, g, c in SH)
    tag = "".join(bar(t, min(t + .45, SH[i + 1][0] if i + 1 < len(SH) else 9), c, g, cut=(i + 1 < len(SH) and t + .45 > SH[i + 1][0])) for i, (t, g, c) in enumerate(SH[:3]))
    tag += bar(2.55, 3.15, S, "RHYTHM BROKEN")
    ratio = "".join(bar(t, t + .25, "#D8A24A", "roll + 1.12x") for t, g, c in SH[:3])
    dots = "".join(bar(t, t + .15, c, "") for t, g, c in SH) + bar(2.7, 3.0, O, "row empties")
    ring = "".join(bar(t, t + .3, G, "gold ring") for t, g, c in SH[:2])
    shake = bar(0, .1, "#FF7A26", "") + bar(.9, 1.0, "#FF7A26", "") + bar(2.55, 3.2, "#E8553C", "MISS: big kick + red burst") + '<div class="abs" style="left:%dpx;top:8px;font:500 15px Bahnschrift;color:#C9CBD1">perfect 0.08, clean 0, capped 0.15/s</div>' % (tx(1.08))
    word = bar(.9, 1.9, "#FF7A26", "L0 RHYTHM tier word (only on a tier up)") + '<div class="abs" style="left:%dpx;top:8px;font:500 15px Bahnschrift;color:#C9CBD1">max one L0 word per 2 s</div>' % (tx(2.62))
    today = "".join(bar(t, t + 1.6, "#E8553C", "today: pop + sentence 1.6 s", op=.55) for t, g, c in SH[:2]) + bar(1.75, 3.3, "#E8553C", "piles up under the next one", op=.55)
    lanes = (lane("Grade tag", "fixed slot above the lights; 0.45 s", tag) + lane("Ratio", "rolls up 0.25 s, pops 1.12x", ratio)
             + lane("Firing-order dots", "1-3-4-2 row = the shift log", dots) + lane("Gold ring", "perfect only, 0.3 s, outside the arc", ring)
             + lane("Camera shake", "kick scale", shake) + lane("Moment word", "L0, rare", word) + lane("Today (for comparison)", "Hud pop + popSub", today))
    tl = (f'<div style="position:relative;margin:62px 0 0">'
          f'<div class="abs" style="left:0;top:0;width:1920px;height:100%">{ticks}{marks}</div>{lanes}</div>')
    body = ('<div style="padding:30px 0 20px">'
            '<div style="padding:0 34px;font:700 36px Bahnschrift;color:#E6DDC8">Chained shifts: every shift says its grade in under half a second</div>'
            '<div style="padding:6px 34px 20px;font:400 20px Bahnschrift;color:#C9CBD1">Locked: no pause after a shift, so a good player shifts about once a second. '
            'Each shift\'s feedback ends before the next one can land, a new shift cuts the old one (never queues), and nothing covers the needle or the window.</div>'
            + top + tl +
            '<div style="padding:18px 34px 0;font:400 19px Bahnschrift;color:#D9D3C4;line-height:1.45"><b style="color:#D8A24A">Rules.</b> '
            'The needle and the window are never covered: tags sit above the lights, the ring sits outside the arc. '
            'The shift lights always follow the live revs (no hold after a shift). '
            'The dot row lights in firing order 1-3-4-2, one dot per shift in its grade colour; after the 4th it empties and starts again, so you can feel the rhythm. '
            'A miss (short or over-rev) keeps the big kick and the red burst, outside the cap, so a bad shift always reads. Words above L2 only on a Rhythm tier up or RHYTHM BROKEN; the long "how it works" sentences become one-time hints. Sound for each grade is Sound\'s call.</div></div>')
    render("Chained shifts feedback", page(body, h=1080), h=1080)

if __name__ == "__main__":
    chain()
