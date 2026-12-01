# Engine layout options (step 2a): layout_mouths / layout_ore / layout_test (.html). Render with Edge headless 1000x600.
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
FUEL, ORE, OUT_, ANY, BELT = "#e8823a", "#6aa6c8", "#ffd36a", "#b98ad8", "#77736a"
sc = {}

# 1. Mouths: one side of the engine (47 tiles) seen from above, engine at the top
T = 6.3  # px per tile
opts = [("M1: Centre bay", "Systems' pick to start", [(-2, "fuel"), (0, "out"), (2, "ore")], "spine: feed + collect on one spot"),
        ("M2: Spread", "upgrades open the grey ±16 mouths", [(-8, "fuel"), (0, "out"), (8, "ore"), (-16, "up"), (16, "up")], "fork: inputs come from the flanks"),
        ("M3: Corners in, centre out", "two 'any' mouths near the corners", [(-20, "any"), (0, "out"), (20, "any")], "ring: one belt feeds 2 sides")]
s = title("Mouths per side: 3 settings to play (one side shown, 47 tiles)", "the output always owns the centre tile; hand, belt and inserter all use the same mouths (E)")
for i, (n, sub, ms, note) in enumerate(opts):
    x0 = 24 + i * 324; cx = x0 + 156; ey = 120
    s += f'<rect x="{x0}" y="96" width="312" height="490" rx="8" fill="#33302a"/>'
    s += f'<rect x="{cx-23.5*T}" y="{ey}" width="{47*T}" height="86" fill="#3e3a33" stroke="#6a6050" stroke-width="2"/>' + tx(cx, ey + 50, "the Grand Engine (47 tiles)", "#8a8070", "m", "middle")
    for k in range(-23, 24):
        s += f'<rect x="{cx+k*T-T/2}" y="{ey+92}" width="{T-0.6}" height="{T-0.6}" fill="#3a352d"/>'
    for off, role in ms:
        col = {"fuel": FUEL, "ore": ORE, "out": OUT_, "any": ANY, "up": "#6a655c"}[role]
        mx = cx + off * T
        s += f'<rect x="{mx-T/2}" y="{ey+84}" width="{T}" height="{T+8}" fill="{col}"/>'
        if role in ("fuel", "ore"):
            s += f'<rect x="{mx-T/2}" y="{ey+98}" width="{T}" height="230" fill="{BELT}"/><rect x="{mx-T}" y="{ey+328}" width="{T*2}" height="{T*2}" fill="{col}" opacity="0.8"/>'
        if role == "any":
            side = -1 if off < 0 else 1
            edge = cx + side * 24 * T
            s += f'<rect x="{min(mx, edge)-T/2}" y="{ey+98}" width="{abs(edge-mx)+T}" height="{T}" fill="{BELT}"/>'
        if role == "out": s += f'<rect x="{mx-T/2}" y="{ey+98}" width="{T}" height="250" fill="{OUT_}" opacity="0.55"/>'
    if i == 2:
        for side in (-1, 1):
            s += f'<rect x="{cx+side*24*T-T/2}" y="{ey+98}" width="{T}" height="250" fill="{BELT}"/>'
        s += tx(cx, ey + 300, "the ring belt carries on", "#b9b4aa", "m", "middle") + tx(cx, ey + 318, "round each corner", "#b9b4aa", "m", "middle")
    s += tx(x0 + 14, 486, n, "#e9e6df", "k") + tx(x0 + 14, 508, sub, "#b9b4aa") + tx(x0 + 14, 532, note, "#d8d2c6")
    s += tx(x0 + 14, 560, ["feed → bars: 2 m (best for the tutorial)", "feed → bars: 8 m", "feed → bars: 20 m (worst for the tutorial)"][i], ["#7fe08a", "#e8c84a", "#e07a5f"][i], "k")
for (c, l, lx) in [(FUEL, "fuel", 480), (ORE, "ore", 540), (ANY, "any", 595), (OUT_, "output (bars)", 650), ("#6a655c", "opens later", 770), (BELT, "belt", 880)]:
    s += f'<rect x="{lx}" y="72" width="10" height="10" fill="{c}"/>' + tx(lx + 14, 82, l, "#b9b4aa")
sc['mouths'] = s

# 2. Ore rings: map squares to scale (same scale in all panels)
s = title("Ore distance: 3 settings, each with its own map size", "rings measured from the engine edge; the map grows with the rings. Same scale in all three panels")
oo = [("O1: Close", 80, [(8, 14), (20, 26), (30, 38)], "160 × 160 m", "first belt 8–14 tiles; carrying barely hurts"),
      ("O2: A bit further (Systems' pick)", 112, [(14, 20), (30, 38), (45, 55)], "224 × 224 m", "carrying hurts, then the belt fixes it"),
      ("O3: Starter close, rest far", 128, [(30, 30), (40, 48), (60, 72)], "256 × 256 m", "one coal + iron pair at 10; then a main bus")]
sc_ = 140 / 128
for i, (n, half, rings, ms, note) in enumerate(oo):
    x0 = 24 + i * 324; cx, cy = x0 + 156, 300
    s += f'<rect x="{x0}" y="96" width="312" height="490" rx="8" fill="#33302a"/>'
    s += f'<rect x="{cx-half*sc_}" y="{cy-half*sc_}" width="{2*half*sc_}" height="{2*half*sc_}" fill="#3a352d" stroke="#8a8070" stroke-dasharray="5 4"/>'
    for k, (a, b) in enumerate(rings):
        col = ["#7fe08a", "#e8c84a", "#e07a5f"][k]
        r = (23.5 + (a + b) / 2) * sc_
        s += f'<path d="M{cx-r},{cy} A{r},{r} 0 0 0 {cx+r},{cy}" fill="none" stroke="{col}" stroke-width="{max(3,(b-a)*sc_)}" opacity="0.6"/>'
    if i == 2:
        y = cy + (23.5 + 10) * sc_
        s += f'<circle cx="{cx-7}" cy="{y}" r="4" fill="#7fe08a"/><circle cx="{cx+7}" cy="{y}" r="4" fill="#7fe08a"/>'
    s += f'<rect x="{cx-23.5*sc_}" y="{cy-23.5*sc_}" width="{47*sc_}" height="{47*sc_}" fill="#7a6a50"/>'
    s += tx(x0 + 14, 486, n, "#e9e6df", "k") + tx(x0 + 14, 508, "map " + ms, "#b9b4aa", "k")
    s += tx(x0 + 14, 532, "rings: " + " · ".join(f"{a}–{b}" if a != b else f"{a}" for a, b in rings) + " tiles out", "#d8d2c6")
    s += tx(x0 + 14, 556, note, "#d8d2c6")
s += tx(470, 88, "ring 0 starter", "#7fe08a", "k") + tx(590, 88, "ring 1 big", "#e8c84a", "k") + tx(690, 88, "ring 2 far", "#e07a5f", "k") + tx(790, 88, "- - map edge", "#8a8070", "k")
sc['ore'] = s

# 3. The test plan
s = title("Decide by play: 5 short sessions, then pick", "every option is a setting (mouth table, ore preset, map size): the Coder's test bed switches them")
rows = [("1", "M1 + O2", "centre bay"), ("2", "M2 + O2", "spread"), ("3", "M3 + O2", "corners"), ("4", "best M + O1", "close ore"), ("5", "best M + O3", "far ore")]
for i, (k, a, b) in enumerate(rows):
    y = 112 + i * 74; col = "#e8823a" if i < 3 else "#6aa6c8"
    s += f'<rect x="24" y="{y}" width="520" height="62" rx="6" fill="#33302a"/><rect x="24" y="{y}" width="6" height="62" fill="{col}"/>'
    s += tx(46, y + 38, f"Session {k}", col, "k") + tx(150, y + 38, a, "#e9e6df", "k") + tx(300, y + 38, b + " · 10 min, fresh save", "#b9b4aa")
s += f'<rect x="570" y="112" width="406" height="358" rx="6" fill="#33302a"/>' + tx(590, 144, "Write down each time:", "#e9e6df", "k")
for j, l in enumerate(["first ship (target by 2:00)", "first belt (target by 5:00)", "walking between feeding and bars", "did belts cross or jam?", "did the first attack reach a belt?", "how it felt: your word"]):
    s += tx(596, 180 + j * 34, "• " + l, "#d8d2c6")
s += tx(590, 420, "The bot also runs all 5 for 30 min.", "#b9b4aa")
s += tx(24, 520, "Sessions 1–3 pick the mouths; 4–5 pick the ore distance with those mouths. About 1 hour of play in all.", "#d8d2c6", "k")
s += tx(24, 548, "Then the GM and Art shape the 1.5× pyramid around the winning mouths (the shape comes after).", "#b9b4aa")
sc['test'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in sc.items():
    open(os.path.join(OUT, f'layout_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(sc))
