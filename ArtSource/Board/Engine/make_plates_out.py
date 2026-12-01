# Bar plates out of the outline too? (director 2026-12-02 after picking trays A): plates_options / plates_detail / plates_rate (.html). Edge headless 1000x600.
import sys, os
OUT = sys.argv[1]
W, H = 1000, 600
HEAD = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:28px;font-weight:700;}} .s{{font-size:16px;fill:#b9b4aa;}} .k{{font-size:15px;font-weight:700;}} .m{{font-size:13px;fill:#d8d2c6;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<defs><marker id="ar" markerWidth="6" markerHeight="6" refX="5" refY="3" orient="auto"><path d="M0,0 L6,3 L0,6 z" fill="#ffd36a"/></marker></defs>
<rect width="{W}" height="{H}" fill="#2b2822"/>'''
FOOT = '</svg></body></html>'
FUEL, ORE, OUTC, BELT, LEV, STAIR, BOT, PICK = "#e8823a", "#6aa6c8", "#ffd36a", "#77736a", "#c95a5a", "#8a7a5a", "#b27fe0", "#ffd36a"
def title(t, sub): return f'<rect width="{W}" height="80" fill="#1d1f24"/><text x="24" y="38" class="t">{t}</text><text x="24" y="64" class="s">{sub}</text>'
def tx(x, y, t, col="#e9e6df", cls="m", a="start"): return f'<text x="{x}" y="{y}" class="{cls}" style="fill:{col}" text-anchor="{a}">{t}</text>'

def plates(name):
    """(x0, x1, o0, o1) plate rects and pick tiles (x, row, dir) dir = arrow away from the plate: 's' out, 'e' +x, 'w' -x"""
    P, K = [], []
    if name == "P1":   # three plates out, 2x2 / 3x2 / 2x2, rows 0-1
        P = [(-5.5, -3.5, 0, 2), (-1.5, 1.5, 0, 2), (3.5, 5.5, 0, 2)]
        K = [(x, 2, 's') for x in (-5, -4, -1, 0, 1, 4, 5)] + [(sx * 2, r, 'e' if sx > 0 else 'w') for sx in (-1, 1) for r in (0, 1)] + [(sx * 6, r, 'e' if sx > 0 else 'w') for sx in (-1, 1) for r in (0, 1)]
    if name == "P2":   # one long bar shelf 9x2
        P = [(-4.5, 4.5, 0, 2)]
        K = [(x, 2, 's') for x in range(-4, 5)] + [(sx * 5, r, 'e' if sx > 0 else 'w') for sx in (-1, 1) for r in (0, 1)]
    if name == "P3":   # stay in the recess (today)
        P = [(-4.5, -2.5, -2, 0), (-1.5, 1.5, -2, 0), (2.5, 4.5, -2, 0)]
        K = [(x, 0, 's') for x in (-4, -3, -1, 0, 1, 3, 4)]
    return P, K

def face(cx, ey, U, name, detail=False):
    X = lambda x: cx + x * U
    Y = lambda o: ey + o * U
    s = f'<rect x="{X(-16.5)}" y="{Y(-3)}" width="{33*U}" height="{3*U}" fill="#3e3a33" stroke="#6a6050"/>'
    s += f'<rect x="{X(-16.5)}" y="{Y(0)}" width="{33*U}" height="{6*U}" fill="#26241f"/>'
    if name == "P3": s += f'<rect x="{X(-5)}" y="{Y(-2)}" width="{10*U}" height="{2*U}" fill="#2b2822" stroke="#6a6050" stroke-dasharray="3 2"/>'
    # locked intakes (A): fuel ±11..12, ore ±13..14 rows 0-1
    for sg in (-1, 1):
        for a, b, c in ((10.5, 12.5, FUEL), (12.5, 14.5, ORE)):
            x0, x1 = (a, b) if sg > 0 else (-b, -a)
            s += f'<rect x="{X(x0)}" y="{Y(0)}" width="{(x1-x0)*U}" height="{2*U}" fill="{c}" opacity="0.55"/>'
    P, K = plates(name)
    for x0, x1, o0, o1 in P:
        s += f'<rect x="{X(x0)}" y="{Y(o0)}" width="{(x1-x0)*U}" height="{(o1-o0)*U}" fill="{OUTC}" stroke="#fff3c0" stroke-width="2"/>'
    for x, r, d in K:
        s += f'<rect x="{X(x-0.5)+1}" y="{Y(r)+1}" width="{U-2}" height="{U-2}" fill="none" stroke="{PICK}" stroke-width="2" stroke-dasharray="3 2"/>'
        cxx, cyy = X(x), Y(r + 0.5)
        if d == 's': s += f'<line x1="{cxx}" y1="{cyy-U*0.3}" x2="{cxx}" y2="{cyy+U*0.45}" stroke="{OUTC}" stroke-width="2.5" marker-end="url(#ar)"/>'
        elif d in ('e', 'w'):
            dx = 1 if d == 'e' else -1
            s += f'<line x1="{cxx-dx*U*0.3}" y1="{cyy}" x2="{cxx+dx*U*0.45}" y2="{cyy}" stroke="{OUTC}" stroke-width="2.5" marker-end="url(#ar)"/>'
        else:
            s += f'<line x1="{cxx}" y1="{cyy-U*0.3}" x2="{cxx}" y2="{cyy+U*0.45}" stroke="{OUTC}" stroke-width="2.5" marker-end="url(#ar)"/>'
    # stairs (o 0.45..1.65, ±3.18..8.5) drawn translucent over, Pulpit deck x ±2 o -0.6..1.65
    for sg in (-1, 1):
        a, b = sorted((sg * 3.18, sg * 8.5))
        s += f'<rect x="{X(a)}" y="{Y(0.45)}" width="{(b-a)*U}" height="{1.2*U}" fill="{STAIR}" opacity="0.45"/>'
        a, b = sorted((sg * 7.5, sg * 8.5))
        s += f'<rect x="{X(a)}" y="{Y(0)}" width="{(b-a)*U}" height="{3*U}" fill="none" stroke="#e9e6df" stroke-dasharray="2 3" opacity="0.6"/>'
    s += f'<rect x="{X(-2)}" y="{Y(-0.6)}" width="{4*U}" height="{2.25*U}" fill="none" stroke="{LEV}" stroke-width="2"/>'
    if detail:
        for p in ((-9, 2.5), (9, 2.5), (-16, 2.5), (16, 2.5), (-2, 3.5), (2, 3.5)):
            s += f'<circle cx="{X(p[0])}" cy="{Y(p[1])}" r="{0.35*U}" fill="{BOT}"/>'
        s += f'<rect x="{X(-7.5)}" y="{Y(0)}" width="{15*U}" height="{5*U}" fill="none" stroke="{OUTC}" stroke-dasharray="1 3" opacity="0.6"/>'
        s += tx(X(0), Y(5.6), "low bay ±7.5, rows 0-4: belts / inserters / splitters / chests only", OUTC, "m", "middle")
    s += f'<line x1="{X(-16.5)}" y1="{Y(0)}" x2="{X(16.5)}" y2="{Y(0)}" stroke="#e9e6df" stroke-width="2"/>'
    return s

def legend(x, y):
    s = ''
    for j, (c, l) in enumerate([(OUTC, "bar plate"), (PICK, "pick tile (arrow = drops to)"), (FUEL, "fuel tray"), (ORE, "ore tray"), (STAIR, "stair (above)"), (LEV, "Pulpit"), (BOT, "bot spot")]):
        w = 190 if j == 1 else 92
        xx = x + sum(190 if k == 1 else 92 for k in range(j))
        s += f'<rect x="{xx}" y="{y-10}" width="10" height="10" fill="{c}"/>' + tx(xx + 14, y, l, "#b9b4aa")
    return s

s = title("Bar plates: out of the engine too? 3 ways", "one face (all 4 the same). The fuel and ore trays (locked A) are shown faded. Dashed yellow = where an inserter picks bars")
rows = [("P1: three plates out (recommended)", "P1", ["2×2, 3×2, 2×2 plates, 2 m out, under the Pulpit and the flights", "15 pick tiles → 16.5 bars/s (needs 12)", "keeps the sorting upgrade (iron · any · copper)"]),
        ("P2: one long bar shelf", "P2", ["one 9×2 brass shelf, 2 m out", "13 pick tiles → 14.3 bars/s", "simplest read; sorting would need marked zones"]),
        ("P3: stay in (today)", "P3", ["plates in the centre recess, picked from the front only", "7 pick tiles → 7.7 bars/s: below 2× late", "needs a faster bar inserter later to pass"])]
for i, (n, k, notes) in enumerate(rows):
    y0 = 92 + i * 166
    s += f'<rect x="24" y="{y0}" width="952" height="158" rx="8" fill="#33302a"/>' + face(225, y0 + 44, 11.5, k)
    s += tx(445, y0 + 32, n, "#e9e6df", "k")
    for j, t in enumerate(notes): s += tx(445, y0 + 58 + j * 24, t, "#7fe08a" if j == 1 else ("#e8823a" if (k == "P3" and j == 1) else "#b9b4aa"))
s += legend(250, 86)
sc = {'options': s}

s = title("P1 in detail: three plates out, under the Pulpit", "plates rows 0-1 (o 0..2), under the Pulpit deck (3.9 m) and the stair flights (2.6-3.6 m over the plates)")
s += face(500, 170, 27, "P1", detail=True)
s += tx(500, 400, "plates: x −5..−4, −1..+1, +4..+5 · picks: front row 2 (7), centre plate sides ±2 (4, drop on ±3), outer sides ±6 (4) · the gutter feeds the back edges", "#e9e6df", "m", "middle")
s += tx(500, 426, "under the flights only low parts (≤ 1 m): the ±6 picks drop onto ±7 · the stair-foot no-build shrinks to the last tread, ±7.5..8.5", "#e9e6df", "m", "middle")
s += tx(500, 452, "bar bot spots move to (±2, o 3.5), off the front lanes · fuel/ore bot spots unchanged", "#b9b4aa", "m", "middle")
s += legend(150, 500)
sc['detail'] = s

# rate chart: bars out possible vs needed
s = title("Output must never be the bottleneck: at least 2× what a side makes", "late game a side makes about 3–6 bars/s, so the plates must give 12/s. One inserter picks 1.1 bars/s (0.9 s a swing)")
bx, by, bw = 300, 470, 560
mx = 18
def bar(y, v, col, lab):
    return f'<rect x="{bx}" y="{y}" width="{bw*v/mx}" height="34" fill="{col}"/>' + tx(bx - 12, y + 23, lab, "#e9e6df", "k", "end") + tx(bx + bw * v / mx + 8, y + 23, f"{v:.1f}/s", "#e9e6df", "k")
s += bar(140, 16.5, OUTC, "P1: three plates out (15 picks)") + bar(210, 14.3, OUTC, "P2: one shelf (13 picks)") + bar(280, 7.7, "#e8823a", "P3: stay in (7 picks)")
x12 = bx + bw * 12 / mx; x6 = bx + bw * 6 / mx
s += f'<line x1="{x12}" y1="120" x2="{x12}" y2="340" stroke="#7fe08a" stroke-width="3" stroke-dasharray="6 4"/>' + tx(x12, 362, "needed: 12/s (2 × 6)", "#7fe08a", "k", "middle")
s += f'<line x1="{x6}" y1="120" x2="{x6}" y2="340" stroke="#b9b4aa" stroke-width="2" stroke-dasharray="2 4"/>' + tx(x6, 386, "a side late: 6/s", "#b9b4aa", "m", "middle")
s += tx(60, 440, "Bars leave a plate only by inserter (a belt can't take them), so pick tiles are the output rate.", "#e9e6df", "m")
s += tx(60, 464, "Today's 7 front picks pass 2× only while a side makes under 3.9 bars/s.", "#b9b4aa", "m")
sc['rate'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in sc.items():
    open(os.path.join(OUT, f'plates_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(sc))
