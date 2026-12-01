# Tutorial series v1 pictures: tutorial_ladder / tutorial_line / tutorial_noline (.html). Render with Edge headless 1000x600.
import sys, os
OUT = sys.argv[1]
W, H = 1000, 600
HEAD = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:28px;font-weight:700;}} .s{{font-size:16px;fill:#b9b4aa;}} .k{{font-size:14px;font-weight:700;}} .m{{font-size:13px;fill:#d8d2c6;}} .b{{font-size:18px;font-weight:700;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<rect width="{W}" height="{H}" fill="#2b2822"/>'''
FOOT = '</svg></body></html>'
def title(t, sub): return f'<rect width="{W}" height="80" fill="#1d1f24"/><text x="24" y="38" class="t">{t}</text><text x="24" y="64" class="s">{sub}</text>'
def tx(x, y, t, col="#e9e6df", cls="m", a="start"): return f'<text x="{x}" y="{y}" class="{cls}" style="fill:{col}" text-anchor="{a}">{t}</text>'
sc = {}
ENG, FAC, FIG = "#e8823a", "#6aa6c8", "#e07a5f"
L = [("0:00", "Gather", ENG), ("0:20", "Feed", ENG), ("0:40", "Crank", ENG), ("1:00", "Rev+shift", ENG), ("1:40", "Ship", ENG),
     ("2:00", "Mine", FAC), ("2:40", "Keep hot", ENG), ("3:00", "Drill", FAC), ("4:00", "Belt", FAC), ("5:00", "Inserter", FAC),
     ("6:30", "Mix ores", FAC), ("7:30", "Research", "#b98ad8"), ("8–12", "Shoot", FIG), ("+0:30", "Dodge", FIG), ("after", "Rebuild", FIG)]
s = title("The tutorial: 15 lessons, one new thing each, in your real save", "do it by hand → it hurts a little → a machine takes over (Factorio's ladder). Times: first-time player targets")
for i, (t, n, c) in enumerate(L):
    x = 24 + i * 63; y = 440 - i * 20
    s += f'<rect x="{x}" y="{y}" width="58" height="{520-y}" rx="4" fill="{c}" opacity="0.9"/>'
    s += tx(x + 29, y - 10, str(i + 1), "#e9e6df", "k", "middle")
    s += f'<text x="{x+34}" y="{y+12}" class="k" style="fill:#1d1f24" transform="rotate(90 {x+34} {y+12})">{n}</text>'
    s += tx(x + 29, 538, t, "#b9b4aa", "m", "middle")
s += f'<rect x="24" y="552" width="14" height="14" fill="{ENG}"/>' + tx(44, 564, "the engine", ENG, "k")
s += f'<rect x="160" y="552" width="14" height="14" fill="{FAC}"/>' + tx(180, 564, "the factory", FAC, "k")
s += f'<rect x="300" y="552" width="14" height="14" fill="{FIG}"/>' + tx(320, 564, "the fight (no 'wave' words)", FIG, "k")
s += tx(24, 594, "Unlock by doing: ship → mine 20 by hand → carry 30 → belt 20 tiles → first combo → kill 10", "#b98ad8", "k")
s += tx(24, 112, "Rigged start: a spilled pile of coal + ore at the engine. Hints only on trouble, once, and they skip if you do it right.", "#d8d2c6", "m")
s += tx(24, 132, "After lesson 15 the game says nothing: the research list is your goal list. Never explained: ratios, the hidden ceiling, sockets.", "#d8d2c6", "m")
sc['ladder'] = s

def scene(objective):
    s = '<rect x="0" y="80" width="1000" height="520" fill="#4a4436"/>'
    s += '<rect x="560" y="200" width="300" height="300" fill="#3a3530" stroke="#6a6050" stroke-width="3"/>' + tx(710, 360, "the Grand Engine", "#b9b4aa", "k", "middle")
    for k in range(3): s += f'<rect x="554" y="{260+k*70}" width="10" height="30" fill="#e8823a"/>'
    s += '<rect x="200" y="380" width="60" height="60" fill="#5a5040" stroke="#c9a24a" stroke-width="2"/>' + tx(230, 460, "drill", "#c9a24a", "k", "middle")
    s += ''.join(f'<rect x="{262+k*30}" y="400" width="28" height="20" fill="#6a6a6a"/>' for k in range(9)) + '<rect x="532" y="400" width="20" height="20" fill="#ffd36a" opacity="0.6"/>' + tx(500, 390, "mouth", "#e8823a", "k")
    s += '<circle cx="420" cy="340" r="12" fill="#4f9fe0" stroke="#fff" stroke-width="2"/>'
    s += '<rect x="20" y="520" width="420" height="60" rx="6" fill="#1d1f24" opacity="0.85"/>'
    for k, (n, g) in enumerate([("drill", 0), ("belt", 0), ("inserter", 1), ("wall", 2)]):
        col = "#e9e6df" if g < 2 else "#55504a"
        s += f'<rect x="{30+k*100}" y="530" width="90" height="40" rx="4" fill="#33302a" stroke="{"#ffd36a" if g==1 else "#55504a"}" stroke-width="{3 if g==1 else 1}"/>' + tx(75 + k * 100, 556, n if g < 2 else "locked", col, "k", "middle")
    s += tx(345, 516, "new: glows", "#ffd36a", "k", "middle")
    if objective:
        s += '<rect x="20" y="96" width="470" height="44" rx="6" fill="#1d1f24" opacity="0.9"/><rect x="20" y="96" width="6" height="44" fill="#ffd36a"/>'
        s += tx(38, 124, "Put an inserter at the engine's mouth  (0/1)", "#ffd36a", "b")
    s += '<rect x="560" y="520" width="420" height="60" rx="6" fill="#1d1f24" opacity="0.85"/>' + tx(576, 546, "hint (only after a mistake):", "#b9b4aa", "m")
    s += tx(576, 568, "the mouth tiles light up when it's placed off a mouth", "#e9e6df", "k")
    return s
sc['line'] = title("Option A: one objective line, lessons 1–12 only (Systems' pick)", "Factorio's tutorial way: a verb and a counter, top left. Gone by minute 10; after that the game says nothing") + scene(True)
s = title("Option B: no objective line at all", "Factorio's freeplay way: the rigged start, glowing new items and hints on trouble only. Harder for a first-time player") + scene(False)
s += tx(30, 122, "(nothing here: you work out what to do from the pile, the glow and the hints)", "#b9b4aa", "m")
sc['noline'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in sc.items():
    open(os.path.join(OUT, f'tutorial_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(sc))
