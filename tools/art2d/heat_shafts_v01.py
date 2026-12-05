# Systems Designer fuel tiers v02: heat + drive shafts, drawn (Lead, 5 Dec, draft not locked)
import sys
OUT = sys.argv[1]
W, H = 1400, 800
INK, GREY, SH = "#2C2C2A", "#5F5E5A", "#7A5A3A"
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">', f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>']
def t(x, y, s, sz=15, c=INK, b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s.replace("&","&amp;")}</text>')
t(20, 36, "Shafts: one network carries drive AND warmth, like Factorio power poles (Systems draft v02, not locked)", 21, b=True)
t(20, 60, "Left: the same shaft line on coal and on Spirit. Buildings on the line work outside the main melt area; better fuel = bigger warm room around each.", 15, GREY)
def scene(y0, title, R, bub, col):
    o.append(f'<rect x="20" y="{y0}" width="760" height="300" rx="10" fill="#EEF3F7"/>')
    t(36, y0 + 26, title, 16, b=True)
    ex, ey = 130, y0 + 170
    o.append(f'<circle cx="{ex}" cy="{ey}" r="{R}" fill="#FBE9CC" stroke="#C98B5A"/>')
    o.append(f'<rect x="{ex-20}" y="{ey-14}" width="40" height="28" rx="4" fill="#993C1D"/>'); t(ex, ey+5, "engine", 10, "#FFFFFF", True, "middle")
    o.append(f'<line x1="{ex+20}" y1="{ey}" x2="740" y2="{ey}" stroke="{SH}" stroke-width="4"/>')
    for px in range(260, 741, 120):
        o.append(f'<rect x="{px-5}" y="{ey-14}" width="10" height="28" fill="{SH}"/>')
    for bx, nm in ((330, "Press"), (500, "Still"), (670, "Drill")):
        by = ey - 60
        o.append(f'<rect x="{bx-22-bub}" y="{by-18-bub}" width="{44+2*bub}" height="{36+2*bub}" rx="8" fill="{col}" opacity="0.6"/>')
        o.append(f'<rect x="{bx-22}" y="{by-18}" width="44" height="36" rx="3" fill="#6A655E"/>'); t(bx, by+5, nm, 11, "#FFFFFF", True, "middle")
        o.append(f'<line x1="{bx}" y1="{by+18}" x2="{bx}" y2="{ey}" stroke="{SH}" stroke-width="2"/>')
    o.append(f'<rect x="250" y="{ey+40}" width="490" height="16" fill="#B8B2A6"/>'); t(495, ey+53, "belt along the shaft: covered + driven", 11, INK, True, "middle")
scene(80, "On coal: tiny warm room (0.5 m), network reaches 150 m", 55, 3, "#F3C9A3")
scene(400, "On Spirit: warm room 4 m, network reaches 1.2 km", 110, 26, "#F3C9A3")
x0 = 810
t(x0, 106, "THE PIECES", 17, "#854F0B", True)
t(x0, 132, "Bearing Post: 9 m links, warms 3 m around it. 2 iron bar + 1 gear, ~45 min.", 14)
t(x0, 156, "Long Shaft: 30 m spans (45 m later). Belts on it run. 4 steel + 2 gear, ~3 h.", 14)
t(x0, 196, "BY FUEL", 17, "#854F0B", True)
rows = [("Fuel", "warm room", "reach"), ("Wood", "none", "dead"), ("Coal", "0.5 m", "150 m"), ("Pressed coal", "1.5 m", "300 m"), ("Pitch", "2.5 m", "600 m"), ("Spirit", "4 m", "1.2 km"), ("Primer", "6 m", "2.5 km")]
for i, (a, b, c) in enumerate(rows):
    y = 222 + i * 28
    if i % 2 == 0: o.append(f'<rect x="{x0}" y="{y-19}" width="560" height="28" fill="#FAF6EE"/>')
    bb = i == 0
    t(x0+10, y, a, 14, b=bb); t(x0+200, y, b, 14, b=bb); t(x0+340, y, c, 14, b=bb)
t(x0, 446, "THE PRICE (make it hard, no chore)", 17, "#0F6E56", True)
t(x0, 472, "Each shafted building outside the main area slows the engine 0.25%.", 14)
t(x0, 494, "40 buildings = 10% slower. Enemies never attack shafts.", 14)
t(x0, 534, "WHEN FUEL DROPS", 17, "#3C6E91", True)
t(x0, 560, "45 s grace, then frost runs back along the shafts, far end first.", 14)
t(x0, 582, "Re-light: a warm pulse runs out along the shafts again.", 14)
t(x0, 604, "Ember Posts are dropped: shafts do the outpost job.", 14)
o.append(f'<rect x="{x0}" y="632" width="570" height="140" rx="10" fill="#FCEDE6" stroke="#D85A30"/>')
t(x0+16, 660, "ONE NEW QUESTION FOR YOU", 16, "#B03A2E", True)
t(x0+16, 686, "COLD now drops to the floor and kills the shaft network.", 14)
t(x0+16, 708, "Today BASE turns COLD after 300 s with no rev. That means", 14)
t(x0+16, 730, "5 min away from the engine freezes the outer factory.", 14)
t(x0+16, 756, "Keep 300 s, or give a longer time before COLD?", 14, b=True)
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
