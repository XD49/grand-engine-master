# Free heavy rail + Factorio-style signals + ways out of the crater (Lead, 5 Dec, ideation)
import sys
OUT = sys.argv[1]
W, H = 1400, 960
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">',
     f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>',
     '<text x="20" y="30" font-size="17" font-weight="bold" fill="#2C2C2A">Heavy rail anywhere + signals, and how trains get out of the crater (ideation, not locked) - Lead, 5 Dec</text>']
def txt(x, y, s, sz=12.5, c="#2C2C2A", b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s}</text>')
def track(d, w=6):
    o.append(f'<path d="{d}" fill="none" stroke="#2C2C2A" stroke-width="{w}" stroke-linejoin="round"/><path d="{d}" fill="none" stroke="#FFFFFF" stroke-width="{w*0.35:.1f}" stroke-dasharray="7 5"/>')
def sig(x, y, c): o.append(f'<circle cx="{x}" cy="{y}" r="6" fill="{c}" stroke="#2C2C2A" stroke-width="1.2"/>')
def train(x, y, rot=0, c="#993C1D"):
    o.append(f'<rect x="{x-24}" y="{y-7}" width="48" height="14" rx="3" fill="{c}" transform="rotate({rot} {x} {y})"/>')
def num(x, y, n, c="#378ADD"):
    o.append(f'<circle cx="{x}" cy="{y}" r="11" fill="{c}"/><text x="{x}" y="{y+4.5}" font-size="12.5" font-weight="bold" fill="#FFFFFF" text-anchor="middle">{n}</text>')
# ---------- Panel 1: free network (plan view)
txt(20, 62, "1. PLAN: heavy track anywhere (one quarter of the map, not to scale)", 14, b=True)
o.append('<rect x="20" y="72" width="680" height="520" rx="10" fill="#E9E4D6"/>')
o.append('<path d="M20 72 L360 72 Q330 250 180 330 Q100 370 20 360 Z" fill="#D7E3CF" stroke="#BA7517" stroke-width="5"/>')
o.append('<rect x="20" y="128" width="680" height="28" fill="#CFCABB" stroke="#8A867B" stroke-dasharray="5 3"/>')
txt(560, 122, "arm (buried)", 11, "#5F5E5A")
for (cx, cy, nm) in ((500, 142, "Head 2"),):
    o.append(f'<circle cx="{cx}" cy="{cy}" r="26" fill="#D3CFC2" stroke="#3F3E3A"/>'); txt(cx, cy-32, nm, 11, b=True, a="middle")
o.append('<rect x="44" y="120" width="40" height="40" fill="#EF9F27" stroke="#854F0B" stroke-width="1.5"/>'); txt(90, 176, "Home", 11, b=True)
# tracks
track("M84 142 L280 142")                      # inside crater to the arm tunnel mouth
o.append('<path d="M280 142 L500 142" fill="none" stroke="#2C2C2A" stroke-width="6" stroke-dasharray="3 3"/>')  # in the arm tunnel
track("M500 168 L500 250 Q500 290 540 310 L660 370")   # up the piston lift, out to the Radiator
track("M500 250 Q490 330 420 380 L300 470")            # branch south-west
track("M64 160 L64 300 Q70 360 150 380")               # ramp out at the low rim (Overflow gap)
track("M150 380 L300 470 L460 540 L640 560")           # junction + line to the burst crater
o.append('<ellipse cx="660" cy="360" rx="34" ry="24" fill="#A9D9CF" stroke="#0F6E56"/>'); txt(660, 400, "Radiator mine", 11, "#0F6E56", True, "middle")
o.append('<circle cx="650" cy="556" r="26" fill="#BFB7A6" stroke="#BA7517" stroke-width="2"/>'); txt(640, 525, "crater mine", 11, "#854F0B", True, "middle")
o.append('<circle cx="300" cy="470" r="16" fill="none" stroke="#7F77DD" stroke-width="2" stroke-dasharray="3 2"/>'); txt(205, 500, "junction", 11, "#3C3489", True)
# signals: chain (blue) into the junction, block (green/red) out
sig(258, 446, "#378ADD"); sig(206, 412, "#378ADD"); sig(340, 492, "#2E9D5A"); sig(412, 410, "#E24B4A")
train(360, 425, -37); train(170, 395, 25, "#5F5E5A")
txt(395, 410, "", 11)
num(280, 118, 1); num(526, 205, 2); num(46, 290, 3)
# legend
o.append('<g font-size="12" fill="#2C2C2A">')
sig(40, 612, "#2E9D5A"); txt(54, 616, "block signal: one train per block (green = free, red = taken)", 12)
sig(40, 634, "#378ADD"); txt(54, 638, "chain signal: wait before a junction until the way through is free", 12)
o.append('<line x1="30" y1="658" x2="52" y2="658" stroke="#2C2C2A" stroke-width="6" stroke-dasharray="3 3"/>'); txt(60, 662, "track inside the arm (a tunnel under the land)", 12)
o.append('</g>')
# ---------- Panel 2: section through the rim
txt(730, 62, "2. SIDE VIEW: the rim, cut through (heights are a first guess)", 14, b=True)
o.append('<rect x="730" y="72" width="650" height="400" rx="10" fill="#F4F2EC"/>')
o.append('<rect x="730" y="72" width="650" height="120" rx="10" fill="#EAF2F9"/>')
# ground: crater floor y=350 on the left, cliff, rim lip y=170, outside ground y=200 right
o.append('<path d="M730 350 L930 350 Q960 345 980 300 L1010 190 Q1030 162 1060 170 Q1090 200 1120 200 L1380 200 L1380 472 L730 472 Z" fill="#C9B79A" stroke="#7A6A50" stroke-width="1.5"/>')
o.append('<path d="M730 350 L930 350" stroke="#3B6D11" stroke-width="3"/>')
txt(780, 340, "crater floor", 11, "#3B6D11", True); txt(1250, 192, "outside ground", 11, "#5C3D0E", True)
txt(1062, 160, "rim", 11, "#854F0B", True, "middle")
o.append('<line x1="1395" y1="200" x2="1395" y2="350" stroke="#5F5E5A"/>'); txt(1392, 280, "~40 m", 10, "#5F5E5A", a="end")
# arm: level, open in the crater, buried outside
o.append('<rect x="730" y="350" width="650" height="44" fill="#9C9A92" stroke="#3F3E3A" stroke-width="1.2"/>')
o.append('<rect x="930" y="356" width="450" height="32" fill="#4A4945"/>')
track("M740 372 L1370 372", 5)
train(870, 372); train(1110, 372)
txt(745, 412, "arm casing: roof blown off inside the crater, whole under the land", 11, "#FFFFFF")
# piston lift in a Head
o.append('<rect x="1250" y="200" width="70" height="150" fill="#7E7C75" stroke="#3F3E3A" stroke-width="1.2"/><rect x="1262" y="200" width="46" height="150" fill="#5F5E5A"/>')
o.append('<rect x="1262" y="262" width="46" height="16" fill="#D85A30"/><rect x="1265" y="248" width="40" height="12" rx="2" fill="#993C1D"/>')
o.append('<rect x="1240" y="186" width="90" height="16" fill="#D3CFC2" stroke="#3F3E3A"/>')
txt(1285, 182, "Head", 11, b=True, a="middle")
o.append('<path d="M1322 280 l8 -10 l8 10" fill="none" stroke="#D85A30" stroke-width="2"/><path d="M1330 270 v34" stroke="#D85A30" stroke-width="2"/>')
# ramp in the rim wall (switchback) and a bored tunnel
o.append('<path d="M940 348 L985 290 L955 270 L1000 215 L1020 180" fill="none" stroke="#2C2C2A" stroke-width="3.5" stroke-dasharray="6 3"/>')
o.append('<path d="M1000 300 L1180 300 Q1200 300 1215 270 L1230 205" fill="none" stroke="#2C2C2A" stroke-width="4"/>')
o.append('<path d="M1000 300 L1180 300" fill="none" stroke="#7F77DD" stroke-width="10" opacity="0.35"/>')
num(860, 330, 1); num(1345, 240, 2); num(935, 255, 3); num(1100, 288, 4, "#7F77DD")
# ---------- text: exits
y = 500
txt(730, y, "HOW TRAINS GET OUT OF THE CRATER", 14, "#378ADD", True)
EX = [("1", "#378ADD", "Through the arm (the natural way).", "The arm is level. In the crater its roof is gone; outside it is a tunnel"),
      ("", "", "", "under the land. Track inside it runs out under the rim, no climbing."),
      ("2", "#378ADD", "Piston lifts at the Heads.", "A cylinder is a shaft: its piston lifts a wagon to the surface. This links"),
      ("", "", "", "the arm tunnel to your lines up top. Engine-powered, slow, high load."),
      ("3", "#378ADD", "Ramps cut in the rim wall.", "Build anywhere, but a train climbs slowly, so a ramp up ~40 m is long"),
      ("", "", "", "(switchbacks). Best at low spots like the Overflow gap."),
      ("4", "#7F77DD", "Bored tunnels (late tech).", "Short, straight, expensive. The pro way once you can afford it.")]
for i, (n, c, h, d) in enumerate(EX):
    yy = y + 24 + i * 19
    if n: num(742, yy - 4, n, c); txt(760, yy, h, 12.5, b=True)
    txt(760 if not n else 760, yy + (0 if not n else 0), "" if n else d, 12)
    if n: o[-1] = f'<text x="760" y="{yy}" font-size="12.5" fill="#2C2C2A"><tspan font-weight="bold">{h}</tspan> {d}</text>'
yy = y + 24 + len(EX) * 19 + 8
for i, l in enumerate(["The story gate stays: the arm tunnel mouth is sealed until you climb out",
                       "at the end of Side 2. After that, rail can follow."]):
    txt(730, yy + i*17, l, 12, "#5F5E5A")
# ---------- bottom: my view
o.append('<rect x="20" y="690" width="1360" height="255" rx="10" fill="#F3F1FC" stroke="#7F77DD"/>')
txt(36, 716, "MY VIEW: yes, it can work. What it costs:", 14, "#3C3489", True)
VIEW = [("Player:", "signals are the most loved and the most feared part of Factorio. Many players stop the game at their first train jam."),
        ("", "Our frame is a factory ~4x lighter, with fewer chores. Full signals pull the other way, so they need help:"),
        ("Help:", "a simple start (one train on one line needs no signals), a block-colour view, junctions that come with their signals placed,"),
        ("", "and a clear warning when a train is stuck. Then signals are depth for players who want it, not a wall for everyone."),
        ("Raids:", "a free network is long and open: raiders can cut it anywhere. Good for the fighting half, but the rail must be repairable fast."),
        ("Coder 1:", "the biggest system after the factory: route finding, blocks, jams, and co-op sync. Weeks of work, after Milestone 1."),
        ("Land:", "free track needs flat-ish ground. The crater, rim and Heads give natural bottlenecks, which is good: places worth fighting over."),
        ("Pick:", "heavy track anywhere + signals, with the helps above; the arm tunnels and piston lifts as the cheap, natural ways out.")]
for i, (h, d) in enumerate(VIEW):
    o.append(f'<text x="36" y="{744 + i*24}" font-size="13" fill="#2C2C2A"><tspan font-weight="bold">{h}</tspan> {d}</text>')
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
