# Token (hoop) rail idea v01 (Lead, 5 Dec, ideation)
import sys
OUT = sys.argv[1]
W, H = 1400, 900
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">',
     f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>',
     '<text x="20" y="30" font-size="17" font-weight="bold" fill="#2C2C2A">The hoop (token) idea: one hoop per stretch of track, instead of signals (ideation, not locked) - Lead, 5 Dec</text>']
def t(x, y, s, sz=13, c="#2C2C2A", b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s}</text>')
def track(x1, y1, x2, y2, c="#2C2C2A"):
    o.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{c}" stroke-width="6"/><line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="#FFFFFF" stroke-width="2" stroke-dasharray="7 5"/>')
def hoop(x, y, c, r=11): o.append(f'<circle cx="{x}" cy="{y}" r="{r}" fill="none" stroke="{c}" stroke-width="4"/>')
def stn(x, y, nm):
    o.append(f'<rect x="{x-26}" y="{y-20}" width="52" height="40" rx="5" fill="#D3CFC2" stroke="#3F3E3A" stroke-width="1.5"/>'); t(x, y+38, nm, 12, b=True, a="middle")
def train(x, y, c="#993C1D", lab=""):
    o.append(f'<rect x="{x-30}" y="{y-9}" width="60" height="18" rx="4" fill="{c}"/>')
    if lab: t(x, y+4, lab, 11, "#FFFFFF", True, "middle")
# ---- 1: real life
t(20, 66, "1. REAL RAILWAYS (still used on some single-track lines)", 14, b=True)
o.append('<rect x="20" y="76" width="1360" height="200" rx="10" fill="#F4F2EC"/>')
track(160, 170, 1240, 170); stn(140, 170, "Station A"); stn(1260, 170, "Station B")
train(560, 170, lab="Train 1"); hoop(560, 140, "#D85A30"); o.append('<line x1="560" y1="151" x2="560" y2="161" stroke="#D85A30" stroke-width="2"/>')
train(60, 230, "#5F5E5A", "Train 2"); t(100, 234, "waits: no hoop, no go", 12, "#E24B4A", True)
t(600, 120, "Train 1 caught the only hoop for this stretch at Station A.", 13)
t(600, 140, "It hands it back at Station B. Only then can a train go the other way.", 13)
t(160, 262, "One stretch = one hoop. No hoop in your hand = you may not enter. That is all.", 13, "#5C3D0E", True)
# ---- 2: our game
t(20, 312, "2. OUR GAME: a hoop post at each station; every stretch between two posts has ONE hoop", 14, b=True)
o.append('<rect x="20" y="322" width="1360" height="330" rx="10" fill="#E9E4D6"/>')
track(140, 430, 560, 430); track(620, 430, 1040, 430); track(620, 440, 820, 548); track(1100, 430, 1300, 430)
stn(110, 430, "Home yard"); stn(590, 430, "Head 2 yard"); stn(1070, 430, "Head 3 yard"); stn(850, 560, "Radiator mine")
o.append('<rect x="1280" y="415" width="40" height="30" rx="4" fill="#1D9E75"/>'); t(1300, 470, "outpost", 12, b=True, a="middle")
# hoops per stretch
for x, y, c, nm in ((350, 395, "#D85A30", "red hoop"), (830, 395, "#378ADD", "blue hoop"), (700, 545, "#7F77DD", "purple hoop"), (1200, 395, "#1D9E75", "green hoop")):
    pass
train(330, 430, lab="ore train"); hoop(330, 400, "#D85A30")
hoop(830, 400, "#378ADD"); t(848, 405, "blue hoop waits at the post: stretch is free", 12, "#1F4E79")
train(730, 500, "#5F5E5A", "tram"); hoop(732, 470, "#7F77DD")
o.append(f'<rect x="1162" y="388" width="30" height="24" rx="3" fill="#FFFFFF" stroke="#2C2C2A"/>'); hoop(1177, 400, "#1D9E75", 8)
t(140, 360, "Red stretch: the ore train holds the red hoop, so nothing else may enter.", 13)
t(140, 380, "A train coming the other way stops at the Head 2 post and waits for the hoop to come back.", 13)
t(890, 530, "Branch = its own stretch, its own hoop", 12, "#3C3489", True)
t(1000, 512, "", 12)
t(140, 632, "The posts are the stations you build. Long stretch = one train at a time. Want more trains? Build a post in the middle (a passing loop).", 13, "#5C3D0E", True)
# ---- 3: why
o.append('<rect x="20" y="668" width="1360" height="220" rx="10" fill="#F3F1FC" stroke="#7F77DD"/>')
t(36, 694, "WHY IT FITS US", 14, "#3C3489", True)
L = [("Easy to see:", "you can SEE who holds the hoop (on the train, on the map). No hidden blocks, no wrong-side signals."),
     ("Few jams:", "a train can't enter without the hoop, and you see where every hoop is. One rule: each post needs room for two trains (a siding)."),
     ("Grows with you:", "start with one hoop per line (= one train). Add posts and passing loops to run more trains. Late upgrade: an"),
     ("", "automatic post, which is really a Factorio signal, for the players who want dense networks."),
     ("Cost:", "smaller than full signals: the stretch between two posts is the only block. Coder 1 to confirm."),
     ("Lore:", "the Ancients' hoop could be a carved ring (name later, engine words). The Master catches it from a post: a nice moment.")]
for i, (h, d) in enumerate(L):
    o.append(f'<text x="36" y="{722 + i*26}" font-size="13.5" fill="#2C2C2A"><tspan font-weight="bold">{h}</tspan> {d}</text>')
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
