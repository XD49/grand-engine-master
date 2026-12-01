# Engine layout v2 (round 8 revise): layout_output / layout_mouthset / layout_lever / layout_test2 (.html). Render with Edge headless 1000x600.
# layout_ore stays from make_layout.py.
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
FUEL, ORE, OUTC, BELT, LEV = "#e8823a", "#6aa6c8", "#ffd36a", "#77736a", "#c95a5a"
GOOD, MID, BAD = "#7fe08a", "#e8c84a", "#e07a5f"
sc = {}

def engine(cx, ey, T, label=True):
    s = f'<rect x="{cx-23.5*T}" y="{ey}" width="{47*T}" height="60" fill="#3e3a33" stroke="#6a6050" stroke-width="2"/>'
    if label: s += tx(cx, ey + 36, "the Grand Engine (one side, 47 tiles)", "#8a8070", "m", "middle")
    return s
def tile(x, y, T, col, op=1.0): return f'<rect x="{x-T/2}" y="{y}" width="{T}" height="{T}" fill="{col}" opacity="{op}"/>'
def belt_down(x, y, T, h, col=BELT, op=1.0): return f'<rect x="{x-T/2}" y="{y}" width="{T}" height="{h}" fill="{col}" opacity="{op}"/>'

# 1. Output options T1-T4
T = 5.4
s = title("Output that grows: the engine is never the bottleneck", "late game each side makes 3–6 bars/s; one belt carries 6.5/s, one inserter 1.1/s. Rule: output capacity ≥ 2× the bars")
opts = [("T1: One tile", "1 belt 6.5/s · inserters 3.3/s", "✗ the one-line limit", BAD),
        ("T2: 2×3 tray (pick)", "1 face → 3 faces: 6.5 → 19.5/s", "✓ always 2× ahead", GOOD),
        ("T3: 3 trays by type", "3 belts: 19.5/s", "✓ but sorts for you", MID),
        ("T4: More tiles later", "1 → 3 tiles: 6.5 → 19.5/s", "~ outputs mix with inputs", MID)]
for i, (n, cap, verdict, vc) in enumerate(opts):
    x0 = 24 + i * 243; cx = x0 + 116; ey = 104
    s += f'<rect x="{x0}" y="96" width="235" height="490" rx="8" fill="#33302a"/>'
    s += f'<rect x="{x0+6}" y="{ey}" width="223" height="56" fill="#3e3a33" stroke="#6a6050"/>' + tx(cx, ey + 34, "engine", "#8a8070", "m", "middle")
    ty = ey + 58
    for k in (-6, 6): s += tile(cx + k * T, ty, T, FUEL if k < 0 else ORE) + belt_down(cx + k * T, ty + T, T, 200, BELT, 0.5)
    if i == 0:
        s += tile(cx, ty, T, OUTC) + belt_down(cx, ty + T, T, 260, OUTC, 0.6)
    if i == 1:
        s += f'<rect x="{cx-1.5*T}" y="{ty}" width="{3*T}" height="{2*T}" fill="{OUTC}"/>'
        s += belt_down(cx, ty + 2 * T, T, 260, OUTC, 0.6)
        for side in (-1, 1):
            s += f'<rect x="{min(cx+side*1.5*T, cx+side*4*T)}" y="{ty+T/2}" width="{2.5*T}" height="{T}" fill="{OUTC}" opacity="0.35"/>'
            s += belt_down(cx + side * 4.5 * T, ty + T / 2, T, 250, OUTC, 0.35)
        s += tx(cx, ty + 290, "dim = faces that open with upgrades", "#b9b4aa", "m", "middle")
    if i == 2:
        for k, c in zip((-3, 0, 3), ("#c9c4ba", "#d0884a", "#b98ad8")):
            s += f'<rect x="{cx+k*T-T/2}" y="{ty}" width="{T}" height="{2*T}" fill="{c}"/>' + belt_down(cx + k * T, ty + 2 * T, T, 260, c, 0.6)
        s += tx(cx, ty + 290, "iron · copper · other", "#b9b4aa", "m", "middle")
    if i == 3:
        s += tile(cx, ty, T, OUTC) + belt_down(cx, ty + T, T, 260, OUTC, 0.6)
        for k in (-12, 12): s += tile(cx + k * T, ty, T, OUTC, 0.4) + belt_down(cx + k * T, ty + T, T, 250, OUTC, 0.3)
        s += tx(cx, ty + 290, "dim = open with upgrades", "#b9b4aa", "m", "middle")
    s += tx(x0 + 12, 496, n, "#e9e6df", "k") + tx(x0 + 12, 520, cap, "#d8d2c6") + tx(x0 + 12, 548, verdict, vc, "k")
s += tx(24, 92, "", "#b9b4aa")
sc['output'] = s

# 2. Mouth settings: a settings panel + the side it makes
s = title("Input mouths become settings: how many of each, and where", "change them live in the test bed; each side is the same layout, rotated; the stair side (blue = stair foot) keeps its lane clear")
rows = [("mouth_fuel_count", "1", "1–4"), ("mouth_ore_count", "2", "1–6"), ("mouth_any_count", "0", "0–4"),
        ("mouth_range_min / max", "5 / 15", "stair side starts at 10"), ("mouth_order", "fuel_inner", "ore_inner · alternate"), ("mouths_grow", "1", "start 1+1, upgrades open the rest")]
s += f'<rect x="24" y="96" width="420" height="490" rx="8" fill="#33302a"/>' + tx(40, 126, "Test-bed settings (defaults)", "#e9e6df", "k")
for j, (k, v, r) in enumerate(rows):
    y = 150 + j * 62
    s += f'<rect x="40" y="{y}" width="388" height="52" rx="5" fill="#2b2822"/>' + tx(52, y + 22, k, "#ffd36a", "k") + tx(52, y + 42, r, "#b9b4aa") + tx(416, y + 32, v, "#e9e6df", "k", "end")
T = 10.5; cx = 712; ey = 110
s += f'<rect x="456" y="96" width="520" height="490" rx="8" fill="#33302a"/>'
s += f'<rect x="{cx-23.5*T}" y="{ey}" width="{47*T}" height="50" fill="#3e3a33" stroke="#6a6050"/>' + tx(cx, ey + 30, "one side of the engine (47 tiles shown)", "#8a8070", "m", "middle")
ty = ey + 52
s += f'<rect x="{cx-15*T}" y="{ty+T+4}" width="{5*T}" height="6" fill="#ffd36a" opacity="0.5"/><rect x="{cx-9*T}" y="{ty-10}" width="{2*T}" height="{T+10}" fill="#4f9fe0" opacity="0.5"/>'
s += f'<rect x="{cx+5*T}" y="{ty+T+4}" width="{10*T}" height="6" fill="#ffd36a" opacity="0.5"/>'
s += tx(cx - 12.5 * T, ty + T + 26, "10–15", "#ffd36a", "m", "middle") + tx(cx + 10 * T, ty + T + 26, "range 5–15", "#ffd36a", "m", "middle")
for k, c, op in [(5, FUEL, 1), (10, ORE, 1), (-11, ORE, 1), (-15, ORE, 0.35), (15, ORE, 0.35)]:
    s += tile(cx + k * T, ty, T, c, op) + belt_down(cx + k * T, ty + T + 40, T, 230, BELT, 0.5 * op)
s += f'<rect x="{cx-1.5*T}" y="{ty}" width="{3*T}" height="{2*T}" fill="{OUTC}"/>' + belt_down(cx, ty + 2 * T, T, 270, OUTC, 0.6)
s += tx(cx, ty + 310, "tray (output)", OUTC, "k", "middle")
s += tx(476, 500, "fuel +5, ore +10 / −11 (the stair side starts at −10); dim ±15 = upgrades", "#d8d2c6")
s += tx(476, 524, "Late side: 3 items/s in = 1 belt into a mouth (6.5/s) or 3 inserters (3.3/s)", "#d8d2c6")
s += tx(476, 548, "mouths.csv stays as an override for hand-placed tests", "#b9b4aa")
sc['mouthset'] = s

# 3. The walk-up lever (locked) with the stair path, top view + side cut
s = title("The lever: walk up into the engine (locked)", "the GM's Stroke Pulpit above the output; the walk (blue) never crosses a mouth or belt. Floor → lever about 15 m: 4 s walk, 2.7 s sprint")
T = 13; cx = 330; ey = 120
s += f'<rect x="24" y="96" width="612" height="490" rx="8" fill="#33302a"/>' + tx(40, 122, "Top view: one side, offsets in tiles from the centre", "#e9e6df", "k")
s += f'<rect x="{cx-23*T}" y="{ey+12}" width="{46*T}" height="{6*T}" fill="#3e3a33" stroke="#6a6050"/>' + tx(cx + 12 * T, ey + 12 + 2 * T, "engine face (step 1)", "#8a8070", "m", "middle")
ry = ey + 12 + 6 * T  # ring row (ground)
# pulpit (above, dashed) set 2 m in
s += f'<rect x="{cx-1.5*T}" y="{ry-2*T}" width="{3*T}" height="{3*T}" fill="{LEV}" opacity="0.35" stroke="{LEV}" stroke-dasharray="4 3"/>' + tx(cx + 2 * T, ry - 0.6 * T, "platform, 3.9 m up", LEV, "k")
s += f'<rect x="{cx-0.5*T}" y="{ry-2*T}" width="{T}" height="{0.6*T}" fill="{LEV}"/>'
# stair along the face, inside the footprint, from -1.5 to -7.5
s += f'<rect x="{cx-7.5*T}" y="{ry-1.3*T}" width="{6*T}" height="{1.2*T}" fill="#8a7a5a"/>'
for k in range(20): s += f'<line x1="{cx-7.5*T+k*0.3*T}" y1="{ry-1.3*T}" x2="{cx-7.5*T+k*0.3*T}" y2="{ry-0.1*T}" stroke="#5a4e3a" stroke-width="1"/>'
s += tx(cx - 7.5 * T, ry - 2.0 * T, "stair in the face, 20 steps, up →", "#d8c8a0", "k")
# tray + faces
s += f'<rect x="{cx-1.5*T}" y="{ry}" width="{3*T}" height="{2*T}" fill="{OUTC}"/>' + belt_down(cx, ry + 2 * T, T, 170, OUTC, 0.6)
for side in (-1, 1): s += belt_down(cx + side * 2 * T, ry + 0.5 * T, T, 190, OUTC, 0.3)
# apron (no build) at stair foot -7..-8, 3 tiles out
s += f'<rect x="{cx-8.5*T}" y="{ry}" width="{2*T}" height="{3*T}" fill="none" stroke="#e9e6df" stroke-dasharray="3 3"/>'
for k in range(6): s += f'<line x1="{cx-8.5*T}" y1="{ry+k*0.5*T}" x2="{cx-8.5*T+min(2*T, (3*T-k*0.5*T))}" y2="{ry+k*0.5*T+min(2*T,(3*T-k*0.5*T))}" stroke="#e9e6df" stroke-width="1" opacity="0.4"/>'
s += tx(cx - 7.5 * T, ry + 3.9 * T, "no-build", "#e9e6df", "m", "middle")
# mouths
for off, c, op in [(5, FUEL, 1), (10, ORE, 1), (-11, ORE, 1), (15, ORE, 0.35), (-15, ORE, 0.35)]:
    s += tile(cx + off * T, ry, T, c, op) + belt_down(cx + off * T, ry + T, T, 180, BELT, 0.55 * op)
# walk path
s += f'<polyline points="{cx-7.5*T},{ry+12*T} {cx-7.5*T},{ry+0.3*T} {cx-7.5*T},{ry-0.7*T} {cx-1.5*T},{ry-0.7*T} {cx},{ry-1.4*T}" fill="none" stroke="#4f9fe0" stroke-width="3" stroke-dasharray="7 5"/>'
s += f'<circle cx="{cx-7.5*T}" cy="{ry+12*T}" r="8" fill="#4f9fe0" stroke="#fff" stroke-width="2"/>' + tx(cx - 6.6 * T, ry + 12.3 * T, "you", "#4f9fe0", "k")
for (off, lab) in [(-11, "−11"), (-8, "−8"), (0, "0"), (5, "+5"), (10, "+10"), (15, "+15"), (-15, "−15")]:
    s += tx(cx + off * T, ry + 14.4 * T, lab, "#b9b4aa", "m", "middle")
s += tx(40, 572, "fuel +5 (side without the stair) · ore +10 / −11 · dim = upgrades · stair-side mouths start at −10", "#d8d2c6")
# side cut
x0 = 652
s += f'<rect x="{x0}" y="96" width="324" height="490" rx="8" fill="#33302a"/>' + tx(x0 + 16, 122, "Side cut: the climb", "#e9e6df", "k")
gy = 400; M = 20  # px per m
s += f'<rect x="{x0+10}" y="{gy}" width="304" height="4" fill="#6a6050"/>'
s += f'<rect x="{x0+180}" y="{gy-3.9*M-20}" width="134" height="{3.9*M+20}" fill="#3e3a33"/>'
s += f'<rect x="{x0+180}" y="{gy-3.9*M}" width="{3*M}" height="6" fill="{LEV}"/><rect x="{x0+180+2.6*M}" y="{gy-3.9*M-30}" width="10" height="30" fill="{LEV}"/>'
s += f'<line x1="{x0+180}" y1="{gy-3.9*M+2}" x2="{x0+180}" y2="{gy}" stroke="#8a8070" stroke-dasharray="3 3"/>' + tx(x0 + 176, gy - 30, "open below ≥ 3 m", "#b9b4aa", "m", "end")
s += f'<rect x="{x0+150}" y="{gy-12}" width="{1.5*M*2}" height="12" fill="{OUTC}"/>' + tx(x0 + 165, gy + 22, "tray", OUTC, "k", "middle")
s += f'<polyline points="{x0+30},{gy} {x0+60},{gy} {x0+60+6*M*0.6},{gy-3.9*M} {x0+180+2.4*M},{gy-3.9*M}" fill="none" stroke="#4f9fe0" stroke-width="3"/>'
s += tx(x0 + 98, gy - 2.6 * M, "stair 3.9 m up", "#d8c8a0", "k", "end")
legs = [("tray → stair foot", "8 m", "1.8 s / 1.2 s"), ("stair, 20 steps", "6 m", "1.9 s / 1.3 s"), ("platform → lever", "1.5 m", "0.3 s / 0.2 s"), ("floor → lever", "15 m", "4 s / 2.7 s")]
for j, (a, d, t) in enumerate(legs):
    y = 440 + j * 30; col = "#e9e6df" if j == 3 else "#d8d2c6"
    s += tx(x0 + 16, y, a, col, "k" if j == 3 else "m") + tx(x0 + 190, y, d, col, "m", "end") + tx(x0 + 310, y, t, col, "k" if j == 3 else "m", "end")
s += tx(x0 + 310, 426, "walk / sprint", "#b9b4aa", "m", "end")
sc['lever'] = s

# 4. Test plan v2
s = title("Decide by play: change the settings live, then pick", "the Coder builds the 1.5× outline + ore and map knobs now; the mouths and output wait for this card")
rows = [("1", "T2 tray, 1 fuel + 2 ore at 5–15, O2", "the default"), ("2", "T1 one tile, on a late save", "feel the one-line limit"),
        ("3", "T3 three trays", "sorting for you: too easy?"), ("4", "best output + O1", "close ore"), ("5", "best output + O3", "far ore")]
for i, (k, a, b) in enumerate(rows):
    y = 108 + i * 74; col = "#e8823a" if i < 3 else "#6aa6c8"
    s += f'<rect x="24" y="{y}" width="600" height="62" rx="6" fill="#33302a"/><rect x="24" y="{y}" width="6" height="62" fill="{col}"/>'
    s += tx(46, y + 38, f"Session {k}", col, "k") + tx(150, y + 38, a, "#e9e6df", "k") + tx(610, y + 38, b, "#b9b4aa", "m", "end")
s += f'<rect x="644" y="108" width="332" height="358" rx="6" fill="#33302a"/>' + tx(660, 140, "In the test-bed panel (F-key):", "#e9e6df", "k")
for j, l in enumerate(["mouth counts per type", "mouth range min / max", "mouth order", "output layout + open faces", "pulpit + stair side", "ore preset (new map)"]):
    s += tx(666, 176 + j * 32, "• " + l, "#d8d2c6")
s += tx(660, 420, "A late save (stage 3, 4 sides) shows", "#b9b4aa") + tx(660, 440, "the bottleneck without 2 hours of play.", "#b9b4aa")
s += tx(24, 520, "Write down: first ship, first belt, walking between feeding and bars, jams, and whether the output kept up.", "#d8d2c6", "k")
s += tx(24, 548, "Then the GM and Art shape the 1.5× pyramid around the winning layout.", "#b9b4aa")
sc['test2'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in sc.items():
    open(os.path.join(OUT, f'layout_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(sc))
