# Intake trays that stick OUT of the engine outline (director 2026-12-02): out_options / out_detail / out_section (.html). Edge headless 1000x600.
import sys, os
OUT = sys.argv[1]
W, H = 1000, 600
HEAD = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:28px;font-weight:700;}} .s{{font-size:16px;fill:#b9b4aa;}} .k{{font-size:15px;font-weight:700;}} .m{{font-size:13px;fill:#d8d2c6;}} .n{{font-size:11px;fill:#d8d2c6;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<defs><marker id="ar" markerWidth="6" markerHeight="6" refX="5" refY="3" orient="auto"><path d="M0,0 L6,3 L0,6 z" fill="#e9e6df"/></marker></defs>
<rect width="{W}" height="{H}" fill="#2b2822"/>'''
FOOT = '</svg></body></html>'
FUEL, ORE, OUTC, BELT, LEV, STAIR, BOT, NOB, FEED = "#e8823a", "#6aa6c8", "#ffd36a", "#77736a", "#c95a5a", "#8a7a5a", "#b27fe0", "#e9e6df", "#7fe08a"
def title(t, sub): return f'<rect width="{W}" height="80" fill="#1d1f24"/><text x="24" y="38" class="t">{t}</text><text x="24" y="64" class="s">{sub}</text>'
def tx(x, y, t, col="#e9e6df", cls="m", a="start"): return f'<text x="{x}" y="{y}" class="{cls}" style="fill:{col}" text-anchor="{a}">{t}</text>'

# tray specs, one face (south), mirrored: list of (x0, x1, o0, o1, kind); feeds: (tile x, row, kind, dir) dir: 'n' = into tray from the front, 'e'/'w' = from a side
def opt(name):
    T, F = [], []
    for sg in (-1, 1):
        def X(a, b):  # tile edges mirrored
            return (a, b) if sg > 0 else (-b, -a)
        if name == "A":   # twin 4x2: fuel tiles 11-12, ore 13-14, rows 0-1
            x0, x1 = X(10.5, 12.5); T.append((x0, x1, 0, 2, "fuel"))
            x0, x1 = X(12.5, 14.5); T.append((x0, x1, 0, 2, "ore"))
            for t in (11, 12): F.append((sg * t, 2, "fuel", "n"))
            for t in (13, 14): F.append((sg * t, 2, "ore", "n"))
            for r in (0, 1): F.append((sg * 10, r, "fuel", "in" if sg > 0 else "out")); F.append((sg * 15, r, "ore", "out" if sg > 0 else "in"))
        if name == "B":   # separate 2x2: fuel 11-12, gap 13, ore 14-15
            x0, x1 = X(10.5, 12.5); T.append((x0, x1, 0, 2, "fuel"))
            x0, x1 = X(13.5, 15.5); T.append((x0, x1, 0, 2, "ore"))
            for t in (11, 12): F.append((sg * t, 2, "fuel", "n"))
            for t in (14, 15): F.append((sg * t, 2, "ore", "n"))
            for r in (0, 1):
                F.append((sg * 10, r, "fuel", "in" if sg > 0 else "out")); F.append((sg * 16, r, "ore", "out" if sg > 0 else "in"))
                F.append((sg * 13, r, "both", "both"))
        if name == "C":   # half out: twin 4x2 at rows -1..0
            x0, x1 = X(10.5, 12.5); T.append((x0, x1, -1, 1, "fuel"))
            x0, x1 = X(12.5, 14.5); T.append((x0, x1, -1, 1, "ore"))
            for t in (11, 12): F.append((sg * t, 1, "fuel", "n"))
            for t in (13, 14): F.append((sg * t, 1, "ore", "n"))
            F.append((sg * 10, 0, "fuel", "in" if sg > 0 else "out")); F.append((sg * 15, 0, "ore", "out" if sg > 0 else "in"))
    return T, F

def face(cx, ey, U, name, detail=False):
    """plan of one face: x right, o (out) down. ey = y of the face line."""
    X = lambda x: cx + x * U
    Y = lambda o: ey + o * U
    s = f'<rect x="{X(-17.5)}" y="{Y(-3.2)}" width="{35*U}" height="{3.2*U}" fill="#3e3a33" stroke="#6a6050"/>'
    s += f'<rect x="{X(-17.5)}" y="{Y(0)}" width="{35*U}" height="{5.5*U}" fill="#26241f"/>'
    # centre recess for the bar plates (x ±5, o -2..0) + Casting Wheel slot
    s += f'<rect x="{X(-5)}" y="{Y(-2)}" width="{10*U}" height="{2*U}" fill="#2b2822" stroke="#6a6050" stroke-dasharray="3 2"/>'
    s += f'<rect x="{X(-1.2)}" y="{Y(-3.2)}" width="{2.4*U}" height="{1.2*U}" fill="#2b2822"/>'
    for a, b in ((-4.5, -2.5), (-1.5, 1.5), (2.5, 4.5)):
        s += f'<rect x="{X(a)}" y="{Y(-1.6)}" width="{(b-a)*U}" height="{1.4*U}" fill="{OUTC}" opacity="0.9"/>'
    # stairs (o 0.45..1.65 from x ±8.5 to ±3.18) + Pulpit
    for sg in (-1, 1):
        a, b = sorted((sg * 3.18, sg * 8.5))
        s += f'<rect x="{X(a)}" y="{Y(0.45)}" width="{(b-a)*U}" height="{1.2*U}" fill="{STAIR}" opacity="0.85"/>'
        a, b = sorted((sg * 6, sg * 8.5))
        s += f'<rect x="{X(a)}" y="{Y(0)}" width="{(b-a)*U}" height="{3*U}" fill="none" stroke="{NOB}" stroke-dasharray="2 3" opacity="0.6"/>'
    s += f'<rect x="{X(-2)}" y="{Y(-0.6)}" width="{4*U}" height="{2.25*U}" fill="none" stroke="{LEV}" stroke-width="2"/>'
    # low bay no-build ±5 rows 0-3 (belts/inserters only)
    s += f'<rect x="{X(-5)}" y="{Y(0)}" width="{10*U}" height="{3*U}" fill="none" stroke="{OUTC}" stroke-dasharray="1 3" opacity="0.5"/>'
    T, F = opt(name)
    for x0, x1, o0, o1, k in T:
        s += f'<rect x="{X(x0)}" y="{Y(o0)}" width="{(x1-x0)*U}" height="{(o1-o0)*U}" fill="{FUEL if k=="fuel" else ORE}" stroke="#ffe7a0" stroke-width="2"/>'
    for x, r, k, d in F:
        col = {"fuel": FUEL, "ore": ORE, "both": "#e9e6df"}[k]
        s += f'<rect x="{X(x-0.5)+1}" y="{Y(r)+1}" width="{U-2}" height="{U-2}" fill="none" stroke="{FEED}" stroke-width="2"/>'
        cxx, cyy = X(x), Y(r + 0.5)
        if d == "n": s += f'<line x1="{cxx}" y1="{cyy+U*0.3}" x2="{cxx}" y2="{cyy-U*0.45}" stroke="{col}" stroke-width="2.5" marker-end="url(#ar)"/>'
        elif d in ("in", "out"):
            sgx = 1 if x > 0 else -1
            dx = sgx if abs(x) <= 10 else -sgx
            s += f'<line x1="{cxx-dx*U*0.3}" y1="{cyy}" x2="{cxx+dx*U*0.45}" y2="{cyy}" stroke="{col}" stroke-width="2.5" marker-end="url(#ar)"/>'
        else:
            s += f'<line x1="{cxx}" y1="{cyy}" x2="{cxx-U*0.45}" y2="{cyy}" stroke="#e9e6df" stroke-width="2" marker-end="url(#ar)"/><line x1="{cxx}" y1="{cyy}" x2="{cxx+U*0.45}" y2="{cyy}" stroke="#e9e6df" stroke-width="2" marker-end="url(#ar)"/>'
    if detail:
        # bot spots
        for p in ((-9, 2.5), (9, 2.5), (-16, 2.5) if name != "B" else (-17, 2.5), (16, 2.5) if name != "B" else (17, 2.5), (-2, 2.5), (2, 2.5)):
            s += f'<circle cx="{X(p[0])}" cy="{Y(p[1])}" r="{0.35*U}" fill="{BOT}"/>'
        # belt lanes out from the front feeds
        for x, r, k, d in F:
            if d == "n": s += f'<rect x="{X(x-0.3)}" y="{Y(r+1)}" width="{0.6*U}" height="{(5.5-r-1)*U}" fill="{BELT}" opacity="0.55"/>'
    s += f'<line x1="{X(-17.5)}" y1="{Y(0)}" x2="{X(17.5)}" y2="{Y(0)}" stroke="#e9e6df" stroke-width="2"/>'
    return s

def legend(x, y):
    s = ''
    for j, (c, l) in enumerate([(FUEL, "fuel tray"), (ORE, "ore tray"), (OUTC, "bar plate"), (FEED, "feed tile"), (STAIR, "stair"), (LEV, "Pulpit"), (BOT, "bot spot")]):
        s += f'<rect x="{x+j*92}" y="{y-10}" width="10" height="10" fill="{c}"/>' + tx(x + 14 + j * 92, y, l, "#b9b4aa")
    return s

# 1. options overview
s = title("Intake trays that stick out of the engine: 3 ways", "one face shown (all 4 the same). Each half of a tray is at least 2 × 2 m. Green squares = where an inserter or a belt end feeds in")
rows = [("A: twin tray (recommended)", "A", ["one 4 × 2 tray per side: fuel 2 × 2 inside, ore 2 × 2 outside", "8 feed points per tray: 4 front + 2 per side", "keeps the locked Z2 idea (twin basins), just bigger and out"]),
        ("B: four separate trays", "B", ["a 2 × 2 fuel tray and a 2 × 2 ore tray per side, a 1 m feed lane between", "6 feed points each; the middle lane feeds either", "clearest read, widest (out to ±16)"]),
        ("C: half out", "C", ["the twin tray sits half in the face, half out", "6 feed points per tray: 4 front + 1 per side", "smallest change, but only 1 m sticks out"])]
for i, (n, k, notes) in enumerate(rows):
    y0 = 92 + i * 166
    s += f'<rect x="24" y="{y0}" width="952" height="158" rx="8" fill="#33302a"/>' + face(235, y0 + 48, 10.5, k)
    s += tx(445, y0 + 32, n, "#e9e6df", "k")
    for j, t in enumerate(notes): s += tx(445, y0 + 58 + j * 24, t, "#7fe08a" if j == 1 else "#b9b4aa")
s += legend(330, 86)
sc = {'options': s}

# 2. option A in detail
s = title("A in detail: twin trays out front, plates stay in the centre", "rows 0-1 out from the face; belts run straight out from the front, or along the face into a side")
s += face(500, 190, 26, "A", detail=True)
s += tx(500, 400, "stairs + Pulpit unchanged · stair apron no-build ±6..8.5 (column ±9 buildable) · low bay ±5 unchanged · bot spots off every lane", "#b9b4aa", "m", "middle")
s += tx(500, 426, "tiles: fuel ±11..12, ore ±13..14 · front feeds on row 2 · side feeds on columns ±10 and ±15", "#e9e6df", "m", "middle")
s += tx(500, 452, "the engine face behind each tray: the GM's mouth arch + a hopper hood (no recess needed for intakes)", "#e9e6df", "m", "middle")
s += legend(180, 500)
sc['detail'] = s

# 3. section through a tray (cut along o, at a fuel column)
s = title("Heights: a sunk tray with a 0.1 m lip, so belts and inserters both reach", "section through a tray, looking along the face. The face and arch on the left, the court on the right")
gx, gy, U = 300, 400, 70
s += f'<rect x="{gx-2.2*U}" y="{gy-4*U}" width="{2.2*U}" height="{4*U}" fill="#3e3a33" stroke="#6a6050"/>'          # engine face
s += f'<path d="M{gx-0.6*U},{gy-0.15*U} L{gx-0.6*U},{gy-1.0*U} A{0.8*U},{0.8*U} 0 0 1 {gx},{gy-1.0*U} L{gx},{gy-0.15*U} z" fill="#141310"/>'  # arch (side)
s += tx(gx - 1.1 * U, gy - 2.4 * U, "face + mouth arch", "#b9b4aa", "m", "middle")
s += f'<path d="M{gx},{gy-1.8*U} L{gx+0.7*U},{gy-0.25*U} L{gx},{gy-0.25*U} z" fill="#5a5040" opacity="0.8"/>' + tx(gx + 0.8 * U, gy - 1.5 * U, "hopper hood (look only)", "#b9b4aa")
s += f'<line x1="{gx-2.2*U}" y1="{gy}" x2="{gx+8*U}" y2="{gy}" stroke="#8a8070" stroke-width="2"/>'
s += f'<rect x="{gx}" y="{gy}" width="{2*U}" height="{0.45*U}" fill="{FUEL}" opacity="0.9"/>'                         # pit
s += f'<rect x="{gx+2*U-6}" y="{gy-0.1*U}" width="8" height="{0.1*U+0.45*U}" fill="#d8a84a"/>' + tx(gx + 2 * U, gy - 0.25 * U, "lit brass lip +0.10", "#d8a84a", "m", "middle")
s += tx(gx + U, gy + 0.75 * U, "tray floor −0.45 (2 m out)", FUEL, "m", "middle")
# belt from the front
s += f'<rect x="{gx+2*U+4}" y="{gy-0.12*U}" width="{3*U}" height="{0.12*U}" fill="{BELT}"/>' + tx(gx + 3.6 * U, gy + 0.4 * U, "ground belt 0.12: tips over the lip", "#e9e6df", "m", "middle")
# inserter on a feed tile (drawn behind, dashed): pivot 0.3, arm 0.7
ix = gx + 6 * U
s += f'<rect x="{ix-0.3*U}" y="{gy-0.2*U}" width="{0.6*U}" height="{0.2*U}" fill="#6a6a6a"/><line x1="{ix}" y1="{gy-0.3*U}" x2="{ix-0.6*U}" y2="{gy-0.65*U}" stroke="#e9e6df" stroke-width="4"/>'
s += tx(ix, gy - 0.9 * U, "inserter (side feed, seen from the side): drops ≤ 1.0 m", "#e9e6df", "m", "middle")
s += tx(60, 520, "Same rule as the locked pit fix: nothing over 1.0 m on a feed tile, the lip at +0.1, the floor at −0.45.", "#7fe08a", "k")
s += tx(60, 546, "The tray is a pit in a cast stone apron; what sticks out of the outline is the apron, the brass lip and the hood.", "#b9b4aa")
sc['section'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in sc.items():
    open(os.path.join(OUT, f'out_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(sc))
