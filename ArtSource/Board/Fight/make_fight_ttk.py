# Systems: fight numbers from the Helldivers research. Renders fight_ttk.html (Edge headless 1100x600, absolute file:/// path).
# Left: expected time to kill vs range, today (dashed) vs proposed (solid). Right: hits that down the Driver.
import math
RATE_T, RANGE_T = 5.0, 35.0                       # today: Fight.cs FireRate 5, GunRange 35, hitscan, no spread, no falloff
RATE_P, RANGE_P, F0, FLOOR, HALF = 10.0, 25.0, 12.0, 0.25, 2.0   # proposed
EN = [('Siphon', 3, 3, 0.35, '#257de0'), ('Glowplug hunter', 8, 6, 0.40, '#f47230'), ('Knocker', 12, 12, 0.60, '#00b894')]
def ttk_today(hp, r): return (hp - 1) / RATE_T if r <= RANGE_T else None
def ttk_prop(hp, a, r):
    if r > RANGE_P: return None
    dmg = 1.0 if r <= F0 else 1 - (1 - FLOOR) * (r - F0) / (RANGE_P - F0)
    s = max(1e-6, r * math.tan(math.radians(HALF))); p = min(1.0, (a / s) ** 2)
    return max(0.0, (hp / (dmg * p) - 1) / RATE_P)
W, H, L, T, PW, PH = 1100, 600, 70, 110, 620, 380
YMAX, XMAX = 3.0, 36
X = lambda r: L + r / XMAX * PW
Y = lambda t: T + PH - min(t, YMAX) / YMAX * PH
g = []
g.append(f'<rect x="{X(5)}" y="{T}" width="{X(15)-X(5)}" height="{PH}" fill="#eef4fc"/>')
g.append(f'<text x="{X(10)}" y="{T+16}" text-anchor="middle" font-size="12" fill="#666">target fight range 5–15 m</text>')
for t in [0, 0.5, 1, 1.5, 2, 2.5, 3]:
    g.append(f'<line x1="{L}" x2="{L+PW}" y1="{Y(t)}" y2="{Y(t)}" stroke="#e6e6e6"/><text x="{L-8}" y="{Y(t)+4}" text-anchor="end" font-size="12" fill="#666">{t:g}{"+" if t==3 else ""}</text>')
for r in range(0, 36, 5):
    g.append(f'<text x="{X(r)}" y="{T+PH+18}" text-anchor="middle" font-size="12" fill="#666">{r}</text>')
g.append(f'<line x1="{L}" x2="{L+PW}" y1="{T+PH}" y2="{T+PH}" stroke="#999"/>')
g.append(f'<text x="{L+PW/2}" y="{T+PH+40}" text-anchor="middle" font-size="13" fill="#191919">range to the enemy (m)</text>')
g.append(f'<text x="{L-50}" y="{T+PH/2}" font-size="13" fill="#191919" transform="rotate(-90 {L-50} {T+PH/2})" text-anchor="middle">time to kill, steady aim (s)</text>')
for name, hpT, hpP, a, col in EN:
    pts = [(r / 4, ttk_today(hpT, r / 4)) for r in range(0, 141)]
    pts = [(r, t) for r, t in pts if t is not None]
    g.append(f'<polyline points="{" ".join(f"{X(r):.1f},{Y(t):.1f}" for r, t in pts)}" fill="none" stroke="{col}" stroke-width="2" stroke-dasharray="6,5"/>')
    g.append(f'<line x1="{X(35)}" x2="{X(35)}" y1="{Y(pts[-1][1])-6}" y2="{Y(pts[-1][1])+6}" stroke="{col}" stroke-width="2"/>')
    pp = []
    for r in range(0, 101):
        t = ttk_prop(hpP, a, r / 4)
        if t is None: break
        pp.append((r / 4, t))
        if t >= YMAX: break
    g.append(f'<polyline points="{" ".join(f"{X(r):.1f},{Y(t):.1f}" for r, t in pp)}" fill="none" stroke="{col}" stroke-width="2.5"/>')
    end = pp[-1]
    g.append(f'<circle cx="{X(end[0]):.1f}" cy="{Y(end[1]):.1f}" r="4" fill="{col}" stroke="#fff" stroke-width="2"/>')
    print(name, 'today', round(ttk_today(hpT, 10), 2), 'prop@5/10/15', [round(ttk_prop(hpP, a, r), 2) for r in (5, 10, 15)], 'out of reach at', end[0])
# labels at the right of the today lines
for (name, hpT, *_r, col) in EN:
    g.append(f'<text x="{X(35)+8}" y="{Y(ttk_today(hpT,35))+4}" font-size="12" fill="#191919">{name}</text>')
# legend
g.append(f'<line x1="{L}" x2="{L+28}" y1="{T-42}" y2="{T-42}" stroke="#191919" stroke-width="2" stroke-dasharray="6,5"/><text x="{L+34}" y="{T-38}" font-size="12">today: 35 m hitscan, no spread or falloff</text>')
g.append(f'<line x1="{L+300}" x2="{L+328}" y1="{T-42}" y2="{T-42}" stroke="#191919" stroke-width="2.5"/><text x="{L+334}" y="{T-38}" font-size="12">proposed: 10 shots/s, 2° spread, falloff 12→25 m</text>')
for i, (name, *_r, col) in enumerate(EN):
    g.append(f'<rect x="{L+i*150}" y="{T-26}" width="12" height="12" rx="2" fill="{col}"/><text x="{L+i*150+18}" y="{T-16}" font-size="12">{name}</text>')
# right: hits to down the Driver (100 hp)
BX, BW = 790, 280
hits = [('Siphon bite', 20, 4), ('Hunter pounce', 9, 4), ('Knocker blow', 7, 3)]
g.append(f'<text x="{BX}" y="{T-24}" font-size="15" font-weight="700">Hits that down you (100 hp)</text>')
for i, (n, a, b) in enumerate(hits):
    y = T + 20 + i * 110
    g.append(f'<text x="{BX}" y="{y}" font-size="13" fill="#191919">{n}</text>')
    for j, (v, lab, fill) in enumerate([(a, 'today', '#bdbdbd'), (b, 'proposed', EN[i][4])]):
        yy = y + 10 + j * 30; w = v / 20 * (BW - 60)
        g.append(f'<rect x="{BX}" y="{yy}" width="{w:.1f}" height="20" rx="4" fill="{fill}"/><text x="{BX+w+6}" y="{yy+15}" font-size="12" fill="#191919">{v}  {lab}</text>')
g.append(f'<text x="{BX}" y="{T+PH}" font-size="12" fill="#666">Helldivers reference: 3–5 hits</text>')
html = f'''<html><body style="margin:0;background:#ffffff;font-family:Segoe UI,Arial;color:#191919"><svg width="{W}" height="{H}" xmlns="http://www.w3.org/2000/svg">
<text x="20" y="32" font-size="21" font-weight="700">Fight feel: kill fast up close, lose the long shot, and get hurt</text>
<text x="20" y="54" font-size="13" fill="#666">Expected time to kill with steady aim on the body. A line ends where the enemy is out of reach (falloff + spread, or the range cap).</text>
{chr(10).join(g)}</svg></body></html>'''
open('fight_ttk.html', 'w', encoding='utf-8').write(html)
