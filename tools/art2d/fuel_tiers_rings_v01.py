# Systems Designer fuel tiers + freeze rule v01, drawn (Lead, 5 Dec, draft not locked)
import sys
OUT = sys.argv[1]
W, H = 1400, 820
INK, GREY = "#2C2C2A", "#5F5E5A"
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">', f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>']
def t(x, y, s, sz=15, c=INK, b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s.replace("&","&amp;")}</text>')
t(20, 36, "Fuel tiers and the melt line: the Systems Designer's draft v01, drawn (not locked)", 22, b=True)
t(20, 60, "The better the fuel burning in the engine, the farther the snow melts, and only melted ground can be built on.", 15, GREY)
# rings, 1 m = 1.75 px; R 250 -> 437 px too big, use scale 1.55
cx, cy, s = 360, 445, 1.28
o.append(f'<rect x="20" y="80" width="680" height="720" rx="10" fill="#EEF3F7"/>')
o.append(f'<circle cx="{cx}" cy="{cy}" r="{250*s}" fill="none" stroke="#9FB6C8" stroke-width="2" stroke-dasharray="6 6"/>')
t(cx, cy-250*s+20, "opening Primer roar: 250 m, then pulls back in ~90 s", 13, "#5A7A92", True, "middle")
TIERS = [(170, "#F6D7C2", "Primer ×4"), (130, "#F8E0C0", "Spirit ×2.5"), (105, "#FBE9CC", "Pitch ×1.75"), (85, "#FDF1DA", "Pressed coal ×1.5"), (65, "#FFF8EA", "Coal ×1 (start)"), (50, "#FFFFFF", "Kindling ×0.5")]
for r, c, lab in TIERS:
    o.append(f'<circle cx="{cx}" cy="{cy}" r="{r*s}" fill="{c}" stroke="#C98B5A" stroke-width="1.5"/>')
for r, c, lab in TIERS:
    t(cx + 6, cy - r*s + 16, f"{lab}  R {r} m", 12.5, "#8A4A1E", True, "start")
o.append(f'<circle cx="{cx-28}" cy="{cy+30}" r="11" fill="#3F3E3A"/>'); t(cx-28, cy+58, "first coal (38-50 m)", 12, INK, True, "middle")
o.append(f'<rect x="{cx-22}" y="{cy-14}" width="44" height="28" rx="4" fill="#993C1D"/>'); t(cx, cy+5, "engine", 11, "#FFFFFF", True, "middle")
t(40, 790, "Coal ring never freezes below 50 m: the first coal can always be dug by hand.", 13, GREY, True)
# right: table
x0 = 730
t(x0, 106, "THE LADDER", 17, "#854F0B", True)
ROWS = [("Coal", "start", "the start pile + coal next to the engine"), ("Pressed coal", "~1.5-2 h", "6 coal -> 1 in a Press"),
        ("Pitch", "~3.5-4.5 h", "a 2nd resource from far tar seeps (250-500 m)"), ("Spirit", "~6-7 h", "4 Pitch + 1 pressed coal in a Still"),
        ("Primer", "~9-11 h", "2 Spirit + 2 pressed + a Flask; burns 3 min")]
for i, (a, b, c) in enumerate(ROWS):
    y = 132 + i * 40
    if i % 2 == 0: o.append(f'<rect x="{x0}" y="{y-22}" width="650" height="40" fill="#FAF6EE"/>')
    t(x0+10, y+3, a, 15, b=True); t(x0+150, y+3, b, 14, GREY); t(x0+250, y+3, c, 14)
t(x0, 345, "WHEN THE FUEL RUNS OUT (the freeze rule)", 17, "#3C6E91", True)
steps = [("45 s grace", "nothing happens yet: time to refill"), ("then 1 m/s", "the melt line creeps in to the next fuel down"),
         ("frozen", "buildings stay with their items, stop, frost shell; no new building"), ("re-light", "the thaw rolls out at 2 m/s; each building restarts 3 s after")]
for i, (a, b) in enumerate(steps):
    y = 372 + i * 52
    o.append(f'<rect x="{x0}" y="{y-20}" width="120" height="36" rx="18" fill="#DCE8F2"/>'); t(x0+60, y+3, a, 14, "#2F5C7C", True, "middle")
    t(x0+135, y+3, b, 14)
t(x0, 600, "FAIRNESS RULE", 17, "#0F6E56", True)
t(x0, 626, "Each fuel's own chain must fit inside the ring of the fuel below it.", 14)
t(x0, 648, "So a drop never freezes the machines you need to climb back.", 14)
t(x0, 690, "RAIDS", 17, "#B03A2E", True)
t(x0, 716, "Siphons go for the fuel feed: cut it -> drop -> freeze.", 14)
t(x0, 738, "Frozen buildings take 1.5x damage.", 14)
t(x0, 778, "Names (Pitch, Spirit, Press, Still, Ember Post) are GM drafts.", 13, GREY)
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
