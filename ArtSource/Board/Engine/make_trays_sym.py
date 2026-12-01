# Symmetric trays + stairs from both sides (sys-engine-trays revise): sym_layouts / sym_stairs / sym_growth (.html). Edge headless 1000x600.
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
FUEL, ORE, OUTC, BELT, LEV, SHUT, STAIR = "#e8823a", "#6aa6c8", "#ffd36a", "#77736a", "#c95a5a", "#55504a", "#8a7a5a"
sc = {}

def side(cx, ey, T, trays, port=True):
    """trays: (role, offset_left, width, depth, open); role fuel/ore/out/split (split = fuel inner column, ore outer)"""
    s = f'<rect x="{cx-15.5*T}" y="{ey}" width="{31*T}" height="{3*T}" fill="#3e3a33" stroke="#6a6050"/>'
    ry = ey + 3 * T
    for o in (-12, -8, 0, 8, 12):
        s += tx(cx + o * T, ry + 6.6 * T, ("+" if o > 0 else "") + str(o).replace("-", "−"), "#8a8070", "m", "middle")
    # pulpit + two stairs (in the face, climbing inward) + two aprons
    s += f'<rect x="{cx-1.5*T}" y="{ry-2*T}" width="{3*T}" height="{2.6*T}" fill="none" stroke="{LEV}" stroke-dasharray="3 3"/>'
    for sg in (-1, 1):
        x0 = cx + (-7.5 * T if sg < 0 else 1.5 * T)
        s += f'<rect x="{x0}" y="{ry-1.1*T}" width="{6*T}" height="{T}" fill="{STAIR}"/>'
        s += f'<rect x="{cx+(-8.5*T if sg<0 else 6.5*T)}" y="{ry}" width="{2*T}" height="{3*T}" fill="none" stroke="#e9e6df" stroke-dasharray="2 3" opacity="0.7"/>'
    if port:
        s += f'<line x1="{cx-12.5*T}" y1="{ry+5.4*T}" x2="{cx+12.5*T}" y2="{ry+5.4*T}" stroke="#b9b4aa" stroke-width="2" stroke-dasharray="6 4"/>'
        s += tx(cx, ry + 5.2 * T, "24 m port (Gasket wall, further out)", "#8a8070", "m", "middle")
    for role, off, w, d, op in trays:
        x = cx + (off - 0.5) * T
        if role == "split":
            inner_left = off < 0  # inner column faces the centre
            cf, co = (FUEL, ORE) if op else (SHUT, SHUT)
            xf = x + (T if inner_left else 0); xo = x + (0 if inner_left else T)
            s += f'<rect x="{xf}" y="{ry}" width="{T}" height="{d*T}" fill="{cf}" stroke="#1d1f24"/><rect x="{xo}" y="{ry}" width="{T}" height="{d*T}" fill="{co}" stroke="#1d1f24"/>'
            s += f'<line x1="{x+T}" y1="{ry}" x2="{x+T}" y2="{ry+d*T}" stroke="#e9e6df" stroke-width="2"/>'
            s += f'<rect x="{x}" y="{ry+d*T}" width="{2*T}" height="{2*T}" fill="{BELT}" opacity="0.6"/>'
            continue
        col = {"fuel": FUEL, "ore": ORE, "out": OUTC}[role] if op else SHUT
        s += f'<rect x="{x}" y="{ry}" width="{w*T}" height="{d*T}" fill="{col}" stroke="#1d1f24"/>'
        mid = x + w * T / 2
        if role == "out" and op: s += f'<rect x="{mid-T/2}" y="{ry+d*T}" width="{T}" height="{2*T}" fill="{OUTC}" opacity="0.5"/>'
        if role in ("fuel", "ore"): s += f'<rect x="{mid-T/2}" y="{ry+d*T}" width="{T}" height="{2*T}" fill="{BELT}" opacity="0.6"/>'
    return s

OUTS = [("out", -4, 2, 2, 1), ("out", -1, 3, 2, 1), ("out", 3, 2, 2, 1)]
Z1 = [("ore", -11, 2, 2, 1)] + OUTS + [("fuel", 10, 2, 2, 1)]
Z2 = [("split", -11, 2, 2, 1)] + OUTS + [("split", 10, 2, 2, 1)]
Z3 = [("ore", -11, 2, 2, 1), ("fuel", -9, 1, 2, 1)] + OUTS + [("fuel", 9, 1, 2, 1), ("ore", 10, 2, 2, 1)]

# 1. layouts
T = 13.0
s = title("Symmetric trays, stairs up from both sides: 3 ways", "one side of the engine shown (every side the same). Two stairs climb inside the face to the Pulpit; trays mirror left and right")
rows = [("Z1: mirrored shapes, typed", Z1, "ore basin left, fuel basin right: the shape is symmetric, the colours are not", "5 trays"),
        ("Z2: twin basins, pick", Z2, "each basin split in two: fuel half inside, ore half outside, on both sides", "5 trays, fully symmetric"),
        ("Z3: both on both sides", Z3, "a fuel basin and an ore basin on each side", "7 trays: more to read")]
for i, (n, trays, note, cnt) in enumerate(rows):
    y0 = 92 + i * 168
    s += f'<rect x="24" y="{y0}" width="952" height="160" rx="8" fill="#33302a"/>' + side(250, y0 + 8, T, trays, port=False)
    s += tx(500, y0 + 34, n, "#e9e6df", "k") + tx(500, y0 + 58, note) + tx(500, y0 + 84, cnt, "#7fe08a", "k")
    s += tx(500, y0 + 110, ["fuel always walks right, ore left", "coal and ore can come from either side", "more inserters, busier face"][i], "#b9b4aa")
for j, (c, l) in enumerate([(FUEL, "fuel"), (ORE, "ore"), (OUTC, "bar plate"), (STAIR, "stair"), (LEV, "Pulpit")]):
    s += f'<rect x="{560+j*86}" y="72" width="10" height="10" fill="{c}"/>' + tx(574 + j * 86, 82, l, "#b9b4aa")
sc['layouts'] = s

# 2. stairs elevation (front view of one face)
s = title("Two stairs, one Pulpit: the face seen from the front", "the stairs climb inward along the face from both ends and meet at the Pulpit; the plates sit under it; the gutter runs at 1 m")
gx, gy, U = 500, 470, 24  # ground line, metres
s += f'<rect x="{gx-15.5*U}" y="{gy-9*U}" width="{31*U}" height="{9*U}" fill="#3e3a33" stroke="#6a6050"/>'
s += f'<line x1="40" y1="{gy}" x2="960" y2="{gy}" stroke="#8a8070" stroke-width="2"/>'
# pulpit at 3.9 m
s += f'<rect x="{gx-1.5*U}" y="{gy-3.9*U-10}" width="{3*U}" height="10" fill="{LEV}"/><rect x="{gx-0.1*U}" y="{gy-3.9*U-1.2*U}" width="6" height="{1.2*U}" fill="#e9e6df"/>'
s += tx(gx, gy - 5.4 * U, "Pulpit + lever (3.9 m)", LEV, "k", "middle")
for sg in (-1, 1):
    pts = []
    for k in range(21):
        x = gx + sg * (7.5 - 6 * k / 20) * U; y = gy - 3.9 * U * k / 20
        pts.append(f"{x:.1f},{y:.1f}")
    s += f'<polyline points="{" ".join(pts)}" stroke="{STAIR}" stroke-width="7" fill="none"/>'
    s += tx(gx + sg * 9 * U, gy + 22, "stair foot", "#e9e6df", "m", "middle")
    s += f'<rect x="{gx+(-8.5*U if sg<0 else 6.5*U)}" y="{gy+2}" width="{2*U}" height="6" fill="#e9e6df" opacity="0.5"/>'
# gutter
s += f'<line x1="{gx-4.5*U}" y1="{gy-1*U}" x2="{gx+4.5*U}" y2="{gy-1*U}" stroke="#d8a84a" stroke-width="4"/>' + tx(gx + 5 * U, gy - 0.8 * U, "brass gutter 1 m", "#d8a84a", "m")
for off, w in ((-4, 2), (-1, 3), (3, 2)):
    s += f'<rect x="{gx+(off-0.5)*U}" y="{gy-0.5*U}" width="{w*U}" height="{0.5*U}" fill="{OUTC}"/>'
for off, c in ((-11, ORE), (-10, FUEL), (10, FUEL), (11, ORE)):
    s += f'<rect x="{gx+(off-0.5)*U}" y="{gy-4}" width="{U}" height="8" fill="{c}"/>'
s += tx(gx - 10.5 * U, gy + 44, "twin basin", "#e9e6df", "m", "middle") + tx(gx + 10.5 * U, gy + 44, "twin basin", "#e9e6df", "m", "middle")
s += tx(gx, gy + 44, "3 bar plates", OUTC, "m", "middle")
s += tx(60, 112, "From either stair foot: about 15 m, 4 s walk / 2.7 s sprint", "#7fe08a", "k")
s += tx(60, 136, "The stair feet sit inside the 24 m port, so no wall is in the way.", "#b9b4aa")
sc['stairs'] = s

# 3. growth (Z2)
T = 13.0
s = title("Z2 opens in steps: 3 trays at the start, 5 later", "the side plates sit under grates until their upgrade; the sorting upgrade gives each plate one bar type")
steps = [("Start (tutorial)", [Z2[0], ("out", -4, 2, 2, 0), ("out", -1, 3, 2, 1), ("out", 3, 2, 2, 0), Z2[-1]], "out 6.5/s · feed coal or ore at either end"),
         ("Side plates 1 + 2", Z2, "out 19.5/s"),
         ("Sorting upgrade", Z2, "iron · any · copper")]
for i, (n, trays, cap) in enumerate(steps):
    y0 = 92 + i * 168
    s += f'<rect x="24" y="{y0}" width="952" height="160" rx="8" fill="#33302a"/>' + side(250, y0 + 8, T, trays, port=False)
    s += tx(500, y0 + 40, n, "#e9e6df", "k") + tx(500, y0 + 68, cap, "#7fe08a", "k")
    s += tx(500, y0 + 96, ["grey = shut; both stairs open from the start", "both plates open together (symmetry)", "the factory chooses: sort here, or on belts"][i], "#b9b4aa")
sc['growth'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in sc.items():
    open(os.path.join(OUT, f'sym_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(sc))
