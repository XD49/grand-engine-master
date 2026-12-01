# Draws pressure_v1.html (render to PNG with Edge headless). Shapes are illustrative, not a simulation.
import math, random, sys
random.seed(3)
W, H = 1200, 1240
o = []
A = o.append
A(f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:42px;font-weight:700;}} .h{{font-size:28px;font-weight:700;}} .b{{font-size:21px;}} .s{{font-size:18px;fill:#b9b4aa;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<text x="40" y="62" class="t">How much pressure, and when?</text>
<text x="40" y="98" class="s">Strain = how swamped you feel (raiders, damage, losses) · 30 minutes · green band = "a little overwhelmed"</text>''')

X0, X1 = 110, 1160


def panel(y0, title, sub, f, raids, rec=False, low=35, high=65):
    ph = 230
    def Y(v): return y0 + ph - v / 100 * ph
    def X(m): return X0 + (X1 - X0) * m / 30
    A(f'<text x="40" y="{y0-40}" class="h" style="fill:{"#f0c24a" if rec else "#e9e6df"}">{title}</text>')
    A(f'<text x="40" y="{y0-12}" class="s">{sub}</text>')
    A(f'<rect x="{X0}" y="{y0}" width="{X1-X0}" height="{ph}" fill="#262931"/>')
    A(f'<rect x="{X0}" y="{Y(high)}" width="{X1-X0}" height="{Y(low)-Y(high)}" fill="#4a8a5a" opacity="0.35"/>')
    for m, lab in raids:
        A(f'<rect x="{X(m):.0f}" y="{y0}" width="{max(4,(X1-X0)/30*0.9):.0f}" height="{ph}" fill="#d0603a" opacity="0.18"/>')
    pts = []
    for i in range(0, 601):
        m = i / 20
        pts.append(f'{X(m):.1f},{Y(max(0,min(100,f(m)))):.1f}')
    A(f'<polyline points="{" ".join(pts)}" fill="none" stroke="#f0c24a" stroke-width="3"/>')
    for v in (0, 50, 100):
        A(f'<text x="{X0-12}" y="{Y(v)+6:.0f}" class="s" text-anchor="end">{v}</text>')
    for m in (0, 10, 20, 30):
        A(f'<text x="{X(m):.0f}" y="{y0+ph+24}" class="s" text-anchor="middle">{m} min</text>')


def bump(m, c, w, h):
    return h * math.exp(-((m - c) / w) ** 2)


raidsA = [(5.5, ''), (10.5, ''), (15.5, ''), (20.5, ''), (25.5, '')]
def fA(m):
    base = 20 + min(m, 3) * 6
    v = base + sum(bump(m, r + 0.6, 0.9, 30) - bump(m, r + 2.2, 0.7, 10) for r, _ in raidsA)
    return v + 4 * math.sin(m * 7)
raidsB = [(7, ''), (16, ''), (25, '')]
def fB(m):
    return 8 + sum(bump(m, r + 0.8, 0.8, 80) for r, _ in raidsB) + 3 * math.sin(m * 6)
raidsC = [(5, ''), (9, ''), (12.5, ''), (15.5, ''), (18, ''), (21, ''), (25, ''), (28, '')]
def fC(m):
    if m < 21.5: v = 15 + m * 2.6
    else: v = 12 + (m - 21.5) * 2.6 + 60 * math.exp(-(m - 21.5) * 2.5)
    big = bump(m, 21.6, 0.6, 22)
    return v + big + sum(bump(m, r + 0.5, 0.5, 14) for r, _ in raidsC if r != 21) + 3 * math.sin(m * 6)

panel(200, "A. Steady band (recommended)", "raids every ~5 min, strays keep you busy between them, a short rest after each raid", fA, raidsA, rec=True)
panel(560, "B. Surges and rests", "fewer, bigger raids with long calm between them: sharp peaks, real quiet", fB, raidsB)
panel(920, "C. Rising tide", "pressure climbs toward a big raid, then resets: a countdown to a boss fight", fC, raidsC)
A(f'<text x="40" y="1220" class="s">red stripes = raids · each option is a set of knob values in knobs.csv, tuned again after playtests</text>')
A('</svg></body></html>')
open(sys.argv[1], 'w', encoding='utf-8').write("\n".join(o))
