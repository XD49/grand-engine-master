"""Explore sketch: heat carry-over on screen (UI). Output -> reports/explore/img/."""
import os, shutil, math
import mock
from mock import arc
from wb9 import FONTS

BONE, BR, HI, LO = "#E6DDC8", "#D8A24A", "#8E9199", "#4C4F57"
WH, COLD, RED = "#FFD98A", "#9CC8F0", "#E8553C"
A0, A1 = -135, 135          # gauge sweep
BASE = 0.45                 # base heat mark (share of the sweep)
OVER = 0.80                 # back-to-back overheat mark


def ang(k):
    return A0 + (A1 - A0) * k


def tick(cx, cy, r0, r1, k, col, w):
    a = math.radians(ang(k))
    return (f'<line x1="{cx + r0*math.sin(a):.1f}" y1="{cy - r0*math.cos(a):.1f}" '
            f'x2="{cx + r1*math.sin(a):.1f}" y2="{cy - r1*math.cos(a):.1f}" stroke="{col}" stroke-width="{w}" stroke-linecap="round"/>')


def heat_gauge(k, big, small, risk=False, cold=False):
    """Option A: the engine gauge arc = heat. Brass up to base, white-heat above base (the bonus), cold blue below."""
    cx = cy = 100; r = 74
    g = f'<svg width="200" height="200"><circle cx="{cx}" cy="{cy}" r="{r+18}" fill="#3A3F46e6" stroke="{HI}77" stroke-width="2"/>'
    g += f'<path d="{arc(cx, cy, r, A0, A1)}" stroke="{LO}" stroke-width="12" fill="none"/>'
    if k > 0:
        if k <= BASE * 0.6:
            g += f'<path d="{arc(cx, cy, r, A0, ang(k))}" stroke="{COLD}" stroke-width="12" fill="none"/>'
        else:
            g += f'<path d="{arc(cx, cy, r, A0, ang(min(k, BASE)))}" stroke="{BR}" stroke-width="12" fill="none"/>'
        if k > BASE:
            g += f'<path d="{arc(cx, cy, r, ang(BASE), ang(k))}" stroke="{WH}" stroke-width="12" fill="none" style="filter:drop-shadow(0 0 6px {WH})"/>'
    g += tick(cx, cy, r - 10, r + 10, BASE, BONE, 3)            # base mark, always shown
    if risk:                                                   # overheat zone only while a re-ignite could overheat
        g += f'<path d="{arc(cx, cy, r + 13, ang(OVER), A1)}" stroke="{RED}" stroke-width="4" fill="none"/>'
    g += f'<path d="{arc(cx, cy, r + 18, -150, 150)}" stroke="{HI}44" stroke-width="5" stroke-dasharray="3 7" fill="none"/>'  # Noise ring (locked, faint)
    g += '</svg>'
    col = COLD if cold else BONE
    g += (f'<div style="position:absolute;left:0;top:68px;width:200px;text-align:center;font:700 40px BC;color:{col}">{big}</div>'
          f'<div style="position:absolute;left:0;top:116px;width:200px;text-align:center;font:400 17px BC;color:{col}cc">{small}</div>')
    return f'<div style="position:relative;width:200px;height:200px">{g}</div>'


def strip(hot, base, cool, used, w=180):
    """Time-left strip under the gauge: segments sized by time (hot / base / going cold), drained from the left.
    hot/base/cool in seconds, used = seconds already gone since the ship."""
    tot = hot + base + cool
    segs, x, out = ((hot, WH), (base, BR), (cool, COLD)), 0.0, ""
    for d, col in segs:
        sw = w * d / tot
        out += f'<rect x="{x:.1f}" y="4" width="{sw - 2:.1f}" height="8" fill="{col}"/>'
        x += sw
    cut = w * min(used, tot) / tot
    out += f'<rect x="0" y="4" width="{cut:.1f}" height="8" fill="{LO}"/>'
    if used < tot:
        out += f'<rect x="{cut - 1:.1f}" y="0" width="3" height="16" fill="{BONE}"/>'
    return f'<svg width="{w}" height="16" style="display:block;margin:8px auto 0">{out}</svg>'


def timed_gauge(k, big, used, cold=False, risk=False, word="until cold"):
    g = heat_gauge(k, big, word if not cold else "", risk=risk, cold=cold)
    if word == "cooling":
        g = g.replace('color:#E6DDC8cc">cooling', f'color:{COLD}">cooling')
    return f'<div style="width:200px">{g}{strip(60, 120, 20, used)}</div>'


def state_gauge(big, small, word, pips, col):
    """Option B: today's gauge kept; a state row under it with a word and bonus pips."""
    cx = cy = 100; r = 74
    g = f'<svg width="200" height="200"><circle cx="{cx}" cy="{cy}" r="{r+18}" fill="#3A3F46e6" stroke="{HI}77" stroke-width="2"/>'
    g += f'<path d="{arc(cx, cy, r, A0, A1)}" stroke="{LO}" stroke-width="12" fill="none"/><path d="{arc(cx, cy, r, A0, 30)}" stroke="{BR}" stroke-width="12" fill="none"/></svg>'
    g += (f'<div style="position:absolute;left:0;top:68px;width:200px;text-align:center;font:700 40px BC;color:{BONE}">{big}</div>'
          f'<div style="position:absolute;left:0;top:116px;width:200px;text-align:center;font:400 17px BC;color:#E6DDC8cc">{small}</div>')
    p = "".join(f'<span style="display:inline-block;width:16px;height:8px;margin-left:4px;background:{WH if i < pips else LO}"></span>' for i in range(4))
    row = f'<div style="margin-top:6px;text-align:center;font:600 16px BC;letter-spacing:3px;color:{col}">{word}{p}</div>'
    return f'<div style="width:200px"><div style="position:relative;width:200px;height:200px">{g}</div>{row}</div>'


def cell(title, gauge, note, w=330):
    return (f'<div style="width:{w}px;display:inline-block;vertical-align:top;margin-right:24px">'
            f'<div style="font:700 22px BC;color:{BONE};margin-bottom:8px">{title}</div>'
            f'<div style="background:#20242a;border-radius:8px;padding:18px 0;display:flex;justify-content:center">{gauge}</div>'
            f'<div style="font:400 17px BC;color:#E6DDC8cc;margin-top:8px;line-height:1.3">{note}</div></div>')


def band(text, risk=False):
    cap, rest = text.split("  ", 1)
    under = f'<div style="height:3px;background:{RED};margin-top:4px;width:100%"></div>' if risk else ""
    return (f'<div style="display:inline-block;background:#3A3F46e6;border:2px solid {HI}55;border-radius:6px;padding:6px 18px">'
            f'<span style="display:inline-block;border:2px solid {BONE};border-radius:4px;padding:0 8px;font:700 22px BC;color:{BONE};margin-right:12px">{cap}</span>'
            f'<span style="font:600 26px BC;color:{BONE}">{rest}</span>{under}</div>')


def revstart(k, risk):
    """RevGauge (Lab look) opening with the needle where the heat already is."""
    cx, cy, r = 130, 120, 92
    a = math.radians(ang(k))
    g = f'<svg width="260" height="190"><rect x="0" y="0" width="260" height="190" rx="10" fill="#1C2026"/>'
    g += f'<path d="{arc(cx, cy, r, A0, A1)}" stroke="#2e343c" stroke-width="10" fill="none"/>'
    g += f'<path d="{arc(cx, cy, r, ang(0.86), A1)}" stroke="#c0392b" stroke-width="10" fill="none"/>'
    if risk:
        g += f'<path d="{arc(cx, cy, r - 14, ang(OVER), A1)}" stroke="{RED}" stroke-width="4" fill="none"/>'
    g += (f'<line x1="{cx}" y1="{cy}" x2="{cx + (r-6)*math.sin(a):.1f}" y2="{cy - (r-6)*math.cos(a):.1f}" stroke="#f2f2f2" stroke-width="4"/>'
          f'<circle cx="{cx}" cy="{cy}" r="7" fill="#f2f2f2"/></svg>')
    return g


def sheet():
    h = FONTS + f'<body style="margin:0;background:#2A2E34;color:{BONE};font-family:BC;padding:40px 48px;width:1824px">'
    h += f'<div style="font:900 40px BSD;letter-spacing:2px">HEAT CARRY-OVER: HOW IT READS ON SCREEN</div>'
    h += f'<div style="font:400 20px BC;color:#E6DDC8bb;margin:4px 0 26px">UI explore sketch, 2026-12-03. Nothing locked. Top-right engine gauge (HUD v1 piece 2) at real size. No odds, no % and no bonus number on screen.</div>'

    h += f'<div style="font:700 28px BC;color:{BR};margin-bottom:12px">Option A (pick): the gauge ring is the heat</div>'
    h += cell("1 Hot, fading", heat_gauge(0.72, "0:35", "hot"),
              "White-heat above the base mark = the bonus. It shrinks back to the mark as it cools. The timer counts the hot part.")
    h += cell("2 Running (base)", heat_gauge(BASE, "2:10", "until cold"),
              "At the mark: no bonus, the engine still runs. The timer now counts to cold (today's words).")
    h += cell("3 Cooling", heat_gauge(0.18, "0:24", "until cold"),
              "Under base the arc turns cold blue. The frost line does not move (the warm edge never shrinks).")
    h += cell("4 Cold", heat_gauge(0.0, "cold", "", cold=True),
              "Empty ring, cold blue word. Pistons stopped, power cut: the world shows it (frost, dark lamps).", w=330)
    h += '<div style="height:30px"></div>'
    h += cell("5 Hot, re-ignite risk", heat_gauge(0.9, "0:50", "hot", risk=True),
              "A thin red arc past the overheat mark shows only while a re-ignite could overheat. Red = danger, so it is allowed.")

    h += f'<div style="display:inline-block;vertical-align:top;width:1100px">'
    h += f'<div style="font:700 22px BC;color:{BONE};margin-bottom:10px">6 Back at the Lectern to press F</div>'
    h += (f'<div style="display:flex;gap:26px;align-items:flex-start">'
          f'<div><div style="font:400 17px BC;color:#E6DDC8aa;margin-bottom:6px">prompt band, normal</div>{band("F  Ignite")}'
          f'<div style="font:400 17px BC;color:#E6DDC8aa;margin:18px 0 6px">prompt band, overheat risk</div>{band("F  Ignite · running hot", risk=True)}</div>'
          f'<div><div style="font:400 17px BC;color:#E6DDC8aa;margin-bottom:6px">RevGauge opens at the carried heat</div>{revstart(0.62, True)}</div>'
          f'<div style="font:400 17px BC;color:#E6DDC8cc;width:300px;line-height:1.3">The world shows it first: the Lectern needle is heat (locked) and the pistons are already moving. The HUD only echoes it.<br><br>On F the RevGauge needle starts where the heat is, not at 0. The thin red arc stays on the Lab gauge too.</div></div>')
    h += '</div>'

    h += f'<div style="font:700 28px BC;color:{BR};margin:36px 0 12px">Point 8 (pick, add to A): the time-left strip, one number</div>'
    h += cell("Just shipped", timed_gauge(0.9, "3:20", 0),
              "Systems' times: Hot 60 s, Running 2 min, Cooling 20 s = 3:20. The strip is sized by time; the number is always the total until cold.")
    h += cell("Hot ending", timed_gauge(0.55, "2:30", 50),
              "The strip drains from the left; the bone tick is now. You see how much hot is left and how long the engine runs after it.")
    h += cell("Running", timed_gauge(BASE, "1:20", 120),
              "While Running the ring sits still on its mark. The strip still moves. During a raid it holds still (cooling pauses).")
    h += cell("Cooling", timed_gauge(0.18, "0:15", 185, word="cooling"),
              "Cooling (the 20 s warning): the word under the number turns to &ldquo;cooling&rdquo; in cold blue. The world does the rest: the mouths go dark one by one, then the last breath.")
    h += f'<div style="font:700 28px BC;color:{HI};margin:36px 0 12px">Option B: today\'s gauge plus a state row</div>'
    h += cell("Hot", state_gauge("0:35", "hot", "HOT ", 3, WH), "A stencil word and 4 bonus pips under the gauge.")
    h += cell("Base", state_gauge("2:10", "until cold", "RUNNING ", 0, BONE), "")
    h += cell("Cold", state_gauge("cold", "", "COLD ", 0, COLD), "")
    h += (f'<div style="display:inline-block;vertical-align:top;width:620px;font:400 18px BC;color:#E6DDC8cc;line-height:1.35;margin-top:36px">'
          f'Clearer for a new player, but it adds a row and a word to a corner that HUD v1 keeps quiet. The pips read like a payout meter ("luck" made visible), which is close to the casino rule. Not the pick.</div>')
    h += '</body>'
    return h


if __name__ == "__main__":
    name = "Heat carry-over sketch"
    mock.render(name, sheet(), w=1920, h=1720)
    src = os.path.join(mock.OUT, f"UI Designer - {name}.png")
    dst_dir = os.path.normpath(os.path.join(mock.HERE, "..", "..", "reports", "explore", "img"))
    os.makedirs(dst_dir, exist_ok=True)
    shutil.move(src, os.path.join(dst_dir, os.path.basename(src)))
    print(os.path.join(dst_dir, os.path.basename(src)))
