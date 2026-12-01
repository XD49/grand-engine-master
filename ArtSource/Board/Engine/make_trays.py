# Every mouth a tray (round 9): trays_layouts / trays_feed / trays_growth (.html). Render with Edge headless 1000x600.
import sys, os
OUT = sys.argv[1]
W, H = 1000, 600
HEAD = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:28px;font-weight:700;}} .s{{font-size:16px;fill:#b9b4aa;}} .k{{font-size:15px;font-weight:700;}} .m{{font-size:13px;fill:#d8d2c6;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<rect width="{W}" height="{H}" fill="#2b2822"/>'''
FOOT = '</svg></body></html>'
def title(t, sub): return f'<rect width="{W}" height="80" fill="#1d1f24"/><text x="24" y="38" class="t">{t}</text><text x="24" y="64" class="s">{sub}</text>'
def tx(x, y, t, col="#e9e6df", cls="m", a="start"): return f'<text x="{x}" y="{y}" class="{cls}" style="fill:{col}" text-anchor="{a}">{t}</text>'
FUEL, ORE, OUTC, BELT, LEV, SHUT = "#e8823a", "#6aa6c8", "#ffd36a", "#77736a", "#c95a5a", "#55504a"
sc = {}

def side(cx, ey, T, trays, label=""):
    """trays: (role, offset_left, width, depth, open)"""
    s = f'<rect x="{cx-16.5*T}" y="{ey}" width="{28*T}" height="{3*T}" fill="#3e3a33" stroke="#6a6050"/>'
    s += tx(cx - 16.3 * T, ey + 1.9 * T, "… engine face (part shown)", "#8a8070")
    for o in (-15, -8, 0, 8):
        s += tx(cx + o * T, ey + 3 * T + 4.8 * T, ("+" if o > 0 else "") + str(o).replace("-", "−"), "#8a8070", "m", "middle")
    ry = ey + 3 * T
    # pulpit (dashed, above centre) + stair in the face + apron
    s += f'<rect x="{cx-1.5*T}" y="{ry-2*T}" width="{3*T}" height="{2.6*T}" fill="none" stroke="{LEV}" stroke-dasharray="3 3"/>'
    s += f'<rect x="{cx-7.5*T}" y="{ry-1.1*T}" width="{6*T}" height="{T}" fill="#8a7a5a"/>'
    s += f'<rect x="{cx-8.5*T}" y="{ry}" width="{2*T}" height="{3*T}" fill="none" stroke="#e9e6df" stroke-dasharray="2 3" opacity="0.7"/>'
    for role, off, w, d, op in trays:
        col = {"fuel": FUEL, "ore": ORE, "out": OUTC}[role] if op else SHUT
        x = cx + (off - 0.5) * T
        s += f'<rect x="{x}" y="{ry}" width="{w*T}" height="{d*T}" fill="{col}" stroke="#1d1f24" stroke-width="1"/>'
        mid = x + w * T / 2
        if role == "out" and op: s += f'<rect x="{mid-T/2}" y="{ry+d*T}" width="{T}" height="{2*T}" fill="{OUTC}" opacity="0.5"/>'
        if role in ("fuel", "ore"): s += f'<rect x="{mid-T/2}" y="{ry+d*T}" width="{T}" height="{2*T}" fill="{BELT}" opacity="0.6"/>'
    if label: s += tx(cx, ey + 1.9 * T, label, "#8a8070", "m", "middle")
    return s

# 1. Three layouts
T = 15.0
s = title("Every mouth a tray: 3 layouts (one side shown)", "trays at the foot of the face; the engine pulls from the intake trays and drops bars into the output trays. Dashed red = the Pulpit above")
L = [("Y1: 3 trays (2 in, 1 out)", [("ore", -12, 2, 2, 1), ("out", -1, 3, 2, 1), ("fuel", 5, 2, 2, 1)], "simplest: in · out · in"),
     ("Y2: 5 trays (2 in, 3 out), pick", [("ore", -12, 2, 2, 1), ("out", -4, 2, 2, 1), ("out", -1, 3, 2, 1), ("out", 3, 2, 2, 1), ("fuel", 8, 2, 2, 1)], "most room; later each output takes one bar type"),
     ("Y3: troughs (2 long in, 1 out)", [("ore", -15, 6, 1, 1), ("out", -1, 3, 2, 1), ("fuel", 5, 6, 1, 1)], "a row of inserters: Factorio smelter look")]
for i, (n, trays, note) in enumerate(L):
    y0 = 96 + i * 166
    s += f'<rect x="24" y="{y0}" width="952" height="156" rx="8" fill="#33302a"/>'
    s += side(290, y0 + 14, T, trays)
    s += tx(640, y0 + 40, n, "#e9e6df", "k") + tx(640, y0 + 66, note, "#d8d2c6")
    s += tx(640, y0 + 92, ["in 6.6/s (inserters) · out 6.5 → 19.5/s", "in 6.6/s · out 6.5 → 19.5/s across 3 trays", "in 8.8/s · out 6.5 → 19.5/s"][i], "#7fe08a", "k")
    s += tx(640, y0 + 118, "late need: in 3/s, out 6/s → ✓ 2× or more", "#b9b4aa")
for j, (c, l) in enumerate([(FUEL, "fuel tray"), (ORE, "ore tray"), (OUTC, "bar tray"), ("#8a7a5a", "stair"), (LEV, "Pulpit (above)")]):
    s += f'<rect x="{470+j*102}" y="72" width="10" height="10" fill="{c}"/>' + tx(484 + j * 102, 82, l, "#b9b4aa")
sc['layouts'] = s

# 2. How an intake tray is fed
s = title("How an intake tray is filled: hand, belt or inserter, on any edge", "a typed tray: the ore tray takes ore only; a wrong item stops at the edge, so the engine never eats a mistake")
T = 34; cx, ry = 330, 200
s += f'<rect x="{cx-7*T}" y="{ry-2*T}" width="{14*T}" height="{2*T}" fill="#3e3a33" stroke="#6a6050"/>' + tx(cx, ry - 0.9 * T, "engine face", "#8a8070", "m", "middle")
s += f'<rect x="{cx-T}" y="{ry}" width="{2*T}" height="{2*T}" fill="{ORE}"/>' + tx(cx, ry + T + 5, "ore tray", "#1d1f24", "k", "middle")
for k in range(5): s += f'<circle cx="{cx-0.6*T+(k%3)*0.6*T}" cy="{ry+0.4*T+(k//3)*0.9*T}" r="5" fill="#2f4f66"/>'
# edge tiles
for (ex, ey) in [(-2, 0), (-2, 1), (1, 0), (1, 1), (-1, 2), (0, 2)]:
    s += f'<rect x="{cx+ex*T}" y="{ry+ey*T}" width="{T}" height="{T}" fill="none" stroke="#7fe08a" stroke-dasharray="4 3"/>'
# belt from below into bottom edge
s += f'<rect x="{cx-T}" y="{ry+2*T}" width="{T}" height="{3*T}" fill="{BELT}"/>' + tx(cx - 1.6 * T, ry + 4 * T, "belt", "#d8d2c6", "k", "end")
s += f'<path d="M{cx-0.5*T},{ry+2.9*T} l0,-0.6 M{cx-0.5*T-6},{ry+2.5*T} l6,-10 l6,10" stroke="#e9e6df" stroke-width="2" fill="none"/>'
# inserter on right edge
s += f'<rect x="{cx+T+4}" y="{ry+0.2*T}" width="{T-8}" height="{T-8}" fill="#9a8a6a"/>' + tx(cx + 2.2 * T, ry + 0.75 * T, "inserter", "#d8d2c6", "k")
# driver at left edge
s += f'<circle cx="{cx-1.5*T}" cy="{ry+0.5*T}" r="11" fill="#4f9fe0" stroke="#fff" stroke-width="2"/>' + tx(cx - 2.1 * T, ry + 0.6 * T, "you: hold E", "#4f9fe0", "k", "end")
# wrong item
s += f'<rect x="{cx}" y="{ry+2*T}" width="{T}" height="{2*T}" fill="{BELT}" opacity="0.6"/><rect x="{cx+0.3*T}" y="{ry+2.1*T}" width="{0.4*T}" height="{0.4*T}" fill="{FUEL}"/>'
s += tx(cx + 1.2 * T, ry + 2.6 * T, "coal on the ore belt: stops here", FUEL, "k")
s += tx(cx - 6.5 * T, ry + 5.6 * T, "green dashes = edge tiles: any of them works", "#7fe08a", "k")
rows = [("By hand", "stand at any edge, hold E: your whole carry of the right type pours in", "instant"),
        ("Belt", "a belt ending into any edge tile tips its items in", "6.5/s"),
        ("Inserter", "on any edge tile, dropping into the tray", "1.1/s each"),
        ("Full tray", "belts and inserters wait; you see the pile", "fuel 12 · ore 24+12/lvl")]
for j, (a, b, c) in enumerate(rows):
    y = 120 + j * 100
    s += f'<rect x="640" y="{y}" width="336" height="88" rx="6" fill="#33302a"/>' + tx(656, y + 28, a, "#e9e6df", "k") + tx(960, y + 28, c, "#7fe08a", "k", "end")
    words = b.split(" "); s += tx(656, y + 52, " ".join(words[:8])) + tx(656, y + 72, " ".join(words[8:]))
sc['feed'] = s

# 3. Y2 opens in steps
s = title("Y2 opens in steps: it starts as 3 trays, grows to 5", "the side bar trays sit under grates until their upgrade; later a sorting upgrade gives each bar tray one bar type")
T = 15.0
steps = [("Start (tutorial)", [("ore", -12, 2, 2, 1), ("out", -4, 2, 2, 0), ("out", -1, 3, 2, 1), ("out", 3, 2, 2, 0), ("fuel", 8, 2, 2, 1)], "out 6.5/s"),
         ("Side outputs 1 + 2", [("ore", -12, 2, 2, 1), ("out", -4, 2, 2, 1), ("out", -1, 3, 2, 1), ("out", 3, 2, 2, 1), ("fuel", 8, 2, 2, 1)], "out 19.5/s"),
         ("Sorting upgrade", [("ore", -12, 2, 2, 1), ("out", -4, 2, 2, 1), ("out", -1, 3, 2, 1), ("out", 3, 2, 2, 1), ("fuel", 8, 2, 2, 1)], "iron · any · copper")]
for i, (n, trays, cap) in enumerate(steps):
    y0 = 96 + i * 166
    s += f'<rect x="24" y="{y0}" width="952" height="156" rx="8" fill="#33302a"/>' + side(290, y0 + 14, T, trays)
    s += tx(640, y0 + 46, n, "#e9e6df", "k") + tx(640, y0 + 74, cap, "#7fe08a", "k")
    if i == 2:
        for off, lab in ((-3, "iron"), (0, "any"), (4, "copper")):
            s += tx(290 + (off + (0.5 if off != 0 else 0)) * T, y0 + 14 + 3 * T + 2 * T + 16, lab, "#1d1f24" if False else "#e9e6df", "m", "middle")
    s += tx(640, y0 + 102, ["grey = shut under a grate", "a reason to build around the engine", "the factory chooses: sort here, or on belts"][i], "#b9b4aa")
sc['growth'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in sc.items():
    open(os.path.join(OUT, f'trays_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(sc))
