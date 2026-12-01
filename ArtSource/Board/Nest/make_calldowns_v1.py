# Draws calldowns_v1.html: call-down rarity over the whole game + crater fuel unlock options. Render with Edge headless.
import sys, math
W, H = 1200, 930
o = []; A = o.append
A(f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:40px;font-weight:700;}} .h{{font-size:24px;font-weight:700;}} .b{{font-size:20px;}} .s{{font-size:17px;fill:#b9b4aa;}} .k{{font-size:17px;font-weight:700;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<rect width="{W}" height="{H}" fill="#1d1f24"/>
<text x="40" y="60" class="t">The strike: precious at first, constant at the end</text>
<text x="40" y="94" class="s">play hours, a first-time player · the curve = strikes you can call per raid · icons = when each call-down arrives</text>''')
X0, X1 = 90, 1160
def X(h): return X0 + (X1 - X0) * h / 20
tiers = [(0, 0.67, '0'), (0.67, 2.25, '1'), (2.25, 4.75, '2'), (4.75, 8, '3'), (8, 11.5, '4'), (11.5, 15.5, '5'), (15.5, 20, '6')]
cols = ['#2a2d35', '#262931']
GY0, GY1 = 300, 620
for i, (a, b, n) in enumerate(tiers):
    A(f'<rect x="{X(a):.0f}" y="{GY0}" width="{X(b)-X(a):.0f}" height="{GY1-GY0}" fill="{cols[i%2]}"/>')
    A(f'<text x="{(X(a)+X(b))/2:.0f}" y="{GY1+28}" class="k" text-anchor="middle">tier {n}</text>')
# M1 box
A(f'<rect x="{X(0):.0f}" y="{GY0-6}" width="{X(2.25)-X(0):.0f}" height="{GY1-GY0+12}" fill="none" stroke="#7fe08a" stroke-width="3" stroke-dasharray="8 6"/>')
A(f'<text x="{X(0)+6:.0f}" y="{GY0+24}" class="k" style="fill:#7fe08a">Milestone 1</text>')
for h in (0, 5, 10, 15, 20):
    A(f'<text x="{X(h):.0f}" y="{GY1+54}" class="s" text-anchor="middle">{h} h</text>')
# curve: strikes per raid
def Y(v): return GY1 - v / 8 * (GY1 - GY0 - 40)
pts = [(0.83, 0), (0.85, 0.4), (2.25, 0.6), (4.75, 1.2), (8, 2), (11.5, 3.5), (15.5, 5.5), (20, 8)]
d = 'M' + ' L'.join(f'{X(h):.1f},{Y(v):.1f}' for h, v in pts)
A(f'<path d="{d}" fill="none" stroke="#f0c24a" stroke-width="5"/>')
A(f'<line x1="{X(0):.0f}" y1="{Y(0):.0f}" x2="{X(0.83):.0f}" y2="{Y(0):.0f}" stroke="#6a6a6a" stroke-width="4" stroke-dasharray="4 6"/>')
for v in (0, 2, 4, 6, 8):
    A(f'<text x="{X0-12}" y="{Y(v)+6:.0f}" class="s" text-anchor="end">{v}</text>')
A(f'<text x="{X(0.9):.0f}" y="{Y(0)-60:.0f}" class="k" style="fill:#f0c24a">first nest: the first strike</text>')
A(f'<circle cx="{X(0.85):.0f}" cy="{Y(0.4):.0f}" r="9" fill="#f0c24a"/>')
A(f'<text x="{X(2.6):.0f}" y="{Y(0.6)-90:.0f}" class="s">precious: save it for the nest</text>')
A(f'<text x="{X(15.3):.0f}" y="{Y(7.2):.0f}" class="s" text-anchor="end">constant: the Backdraught, strikes all the time</text>')
# roster icons row
RY = 200
A(f'<text x="40" y="{RY-52}" class="h">Call-downs (GM draft names)</text>')
roster = [(0.85, 'Power Stroke', '#f0c24a'), (4.2, 'Service Crate', '#4f9fe0'), (5.0, 'Magneto', '#4f9fe0'), (5.5, 'Gasket Ring', '#4f9fe0'), (9, 'Firing Order', '#4f9fe0'), (12, 'Long Stroke', '#4f9fe0'), (16, 'Waking Stroke', '#e07f4f')]
for i, (h, name, c) in enumerate(roster):
    x = X(h); y = RY + (0 if i % 2 == 0 else 46)
    A(f'<line x1="{x:.0f}" y1="{y+12}" x2="{x:.0f}" y2="{GY0}" stroke="{c}" stroke-width="2" opacity="0.6"/>')
    A(f'<rect x="{x-11:.0f}" y="{y-11}" width="22" height="22" rx="4" fill="{c}" transform="rotate(45 {x:.0f} {y})"/>')
    left = name in ('Service Crate',)
    tx, anc = (x - 18, 'end') if left else (x + 18, 'start')
    A(f'<text x="{tx:.0f}" y="{y+6}" class="k" text-anchor="{anc}">{name}</text>')
A(f'<text x="40" y="122" class="s">gold = charged by ships · blue = made in the factory · orange = from the Awakening burn</text>')
# crater fuel options
FY = 800
A(f'<text x="40" y="{FY-66}" class="h">When does crater fuel unlock? (your pick)</text>')
A(f'<line x1="{X(0):.0f}" y1="{FY+20}" x2="{X(20):.0f}" y2="{FY+20}" stroke="#3a3e48" stroke-width="3"/>')
A(f'<circle cx="{X(0.85):.0f}" cy="{FY+20}" r="10" fill="#d0603a"/><text x="{X(0.85):.0f}" y="{FY+58}" class="s" text-anchor="middle">nest killed:</text><text x="{X(0.85):.0f}" y="{FY+78}" class="s" text-anchor="middle">warm crater</text>')
opts = [(4.4, 'A. late tier 2', True), (6.7, 'B. tier 3', False), (9.7, 'C. tier 4', False)]
for h, lab, rec in opts:
    c = '#f0c24a' if rec else '#8a8f99'
    A(f'<circle cx="{X(h):.0f}" cy="{FY+20}" r="{13 if rec else 9}" fill="{c}"/>')
    A(f'<text x="{X(h):.0f}" y="{FY+58}" class="k" text-anchor="middle" style="fill:{c}">{lab}</text>')
A(f'<text x="{X(4.4):.0f}" y="{FY+80}" class="s" text-anchor="middle">(recommended)</text>')
A(f'<path d="M{X(0.85)+14:.0f},{FY+4} Q{(X(0.85)+X(4.4))/2:.0f},{FY-40} {X(4.4)-16:.0f},{FY+4}" fill="none" stroke="#f0c24a" stroke-width="3" stroke-dasharray="7 6"/>')
A(f'<text x="{(X(0.85)+X(4.4))/2:.0f}" y="{FY-40}" class="s" text-anchor="middle">go back to your first nest</text>')
A(f'<text x="{X(12.5):.0f}" y="{FY+26}" class="s">crater fuel: burns 4x coal, +25% per ship</text>')
A(f'<text x="{X(12.5):.0f}" y="{FY+50}" class="s">bigger ships = bigger raids</text>')
A('</svg></body></html>')
open(sys.argv[1], 'w', encoding='utf-8').write('\n'.join(o))
