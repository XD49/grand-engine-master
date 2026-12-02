# Systems: bar shoot-out landing options (director 2026-12-02: "the ore shoots further than the tray"). Renders bar_landing.html.
# Side view at x = 0: o = metres out from the south face (+ = out), y = height. Gravity 9.81 (Unity default, DynamicsManager).
# Render: "C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless --disable-gpu --hide-scrollbars
#         --window-size=1100,860 --screenshot=<abs>bar_landing.png file:///<abs>/bar_landing.html (absolute paths)
import math
G = 9.81
SHELF = (0.0, 2.0, 0.5)  # o from, o to, top y (P2 shelf rows 0-1, top 0.5)
S = 24                   # px per metre
O0, O1, Y1 = -4.0, 14.0, 12.0

def fly(o, y, vo, vy, hood=None, lip=None, ground=0.0, dt=0.005):
    """Ballistic path. hood: list of (o,y) polyline the bar knocks off. lip: (o, top) backstop at the shelf's outer edge."""
    pts = [(o, y)]; hit = None; on_shelf = False
    for _ in range(4000):
        if on_shelf:
            if abs(vo) < 0.05: break
            dec = 6.0 * dt; vo = vo - math.copysign(min(dec, abs(vo)), vo); o += vo * dt
            if lip and o >= lip[0]: o = lip[0]; vo = -0.3 * vo; hit = (o, y + 0.15)
            pts.append((o, y)); continue
        vy -= G * dt; o += vo * dt; y += vy * dt
        if hood and hit is None:
            for (a, b), (c, d) in zip(hood, hood[1:]):
                if min(a, c) <= o <= max(a, c):
                    hy = b + (d - b) * (o - a) / (c - a + 1e-9)
                    if y >= hy - 0.05 and vo > 0: hit = (o, hy); vo = -0.4; vy = min(vy, 0) * 0.3 - 0.5; y = hy - 0.06
                    break
        if lip and o >= lip[0] and y < lip[1] and vo > 0: hit = (o, y); vo = -0.3 * vo
        top = SHELF[2] if SHELF[0] <= o <= SHELF[1] else ground
        if y <= top and vy < 0:
            y = top; pts.append((o, y))
            if top == SHELF[2] and lip is not None: on_shelf = True; vy = 0; continue
            break
        pts.append((o, y))
    return pts, hit

def panel(ox, oy, title, sub, arcs, extra='', verdict='', good=True):
    X = lambda o: ox + (o - O0) * S
    Y = lambda y: oy + (Y1 - y) * S
    g = [f'<text x="{ox}" y="{oy-26}" font-size="19" font-weight="700" fill="#222">{title}</text>',
         f'<text x="{ox}" y="{oy-8}" font-size="13" fill="#444">{sub}</text>',
         f'<rect x="{X(O0)}" y="{Y(Y1)}" width="{(O1-O0)*S}" height="{Y1*S}" fill="#fbfaf6" stroke="#ccc"/>',
         f'<rect x="{X(O0)}" y="{Y(0)}" width="{(O1-O0)*S}" height="4" fill="#776"/>']
    # engine body (o < 0) and the deck D-in (o -2..0, top 3.9)
    g.append(f'<rect x="{X(O0)}" y="{Y(9.0)}" width="{(0-O0)*S}" height="{9.0*S}" fill="#9a958c" opacity="0.55"/>')
    g.append(f'<text x="{X(-3.9)}" y="{Y(8.3)}" font-size="12" fill="#333">engine</text>')
    g.append(f'<rect x="{X(-2.0)}" y="{Y(3.9)}" width="{2.0*S}" height="{0.25*S}" fill="#555"/>')
    g.append(f'<text x="{X(-3.9)}" y="{Y(4.3)}" font-size="11" fill="#333">deck 3.9</text>')
    # the shelf
    g.append(f'<rect x="{X(0)}" y="{Y(0.5)}" width="{2*S}" height="{0.5*S}" fill="#c9a227" stroke="#7a5c00"/>')
    g.append(f'<text x="{X(0)}" y="{Y(0)+16}" font-size="12" fill="#7a5c00">shelf 0–2 m</text>')
    # metre ticks
    for m in range(0, 15, 2):
        g.append(f'<line x1="{X(m)}" y1="{Y(0)}" x2="{X(m)}" y2="{Y(0)+5}" stroke="#776"/><text x="{X(m)-4}" y="{Y(0)+30}" font-size="11" fill="#777">{m}</text>')
    g.append(extra_fmt(extra, X, Y))
    for pts, hit, col in arcs:
        d = 'M' + ' L'.join(f'{X(a):.1f},{Y(b):.1f}' for a, b in pts[::4] + [pts[-1]])
        g.append(f'<path d="{d}" fill="none" stroke="{col}" stroke-width="2.4" opacity="0.9"/>')
        a, b = pts[-1]
        g.append(f'<rect x="{X(a)-6}" y="{Y(b)-5}" width="12" height="5" fill="{col}"/>')
        if hit: g.append(f'<circle cx="{X(hit[0])}" cy="{Y(hit[1])}" r="5" fill="#ff9d00" stroke="#a33"/>')
    g.append(f'<text x="{ox}" y="{Y(0)+50}" font-size="13" font-weight="600" fill="{"#1d5e3a" if good else "#8b1a1a"}">{verdict}</text>')
    return '\n'.join(g)

def extra_fmt(s, X, Y):
    out = []
    for kind, *v in s:
        if kind == 'poly': out.append(f'<polyline points="{" ".join(f"{X(a):.1f},{Y(b):.1f}" for a, b in v[0])}" fill="none" stroke="{v[1]}" stroke-width="{v[2]}"/>')
        if kind == 'text': out.append(f'<text x="{X(v[0])}" y="{Y(v[1])}" font-size="12" fill="{v[3] if len(v) > 3 else "#333"}">{v[2]}</text>')
        if kind == 'rect': out.append(f'<rect x="{X(v[0])}" y="{Y(v[3])}" width="{(v[2]-v[0])*S}" height="{(v[3]-v[1])*S}" fill="{v[4]}"/>')
    return '\n'.join(out)

COLS = ['#b5651d', '#5b7fa6', '#2e8b57', '#8a4fa0']
report = {}

# TODAY: EngineCore.BarFly, spawn (o -1, y 7), vo 3.5..6, vy 5..8, falls to the ground (the shelf plate has no collider)
today = [fly(-1, 7, vo, vy) + (c,) for (vo, vy), c in zip([(3.5, 5), (4.75, 6.5), (6, 8), (3.5, 8)], COLS)]
report['today'] = [round(a[0][-1][0], 1) for a in today]

# A: aimed fountain. Spawn (o -2.5, y 7), apex +2.5 m (vy 7.0, today's pop), flight solved to a shelf spot o 0.3..1.7
def aimed(o0, y0, apex, target):
    vy = math.sqrt(2 * G * apex); T = vy / G + math.sqrt(2 * (y0 + apex - SHELF[2]) / G)
    return fly(o0, y0, (target - o0) / T, vy), round((target - o0) / T, 2), round(T, 2)
A = []
for (apex, tgt), c in zip([(2.0, 0.3), (2.5, 1.0), (3.0, 1.7), (2.5, 0.6)], COLS):
    (p, h), vo, T = aimed(-2.5, 7, apex, tgt); A.append((p, h, c)); report.setdefault('A', []).append((apex, tgt, vo, T, round(p[-1][0], 2)))

# B: today's throw unchanged, a Bell Hood over the shelf knocks the bars down
hood = [(-0.6 + 2.6 * math.sin(math.radians(t)), 7.4 + 3.8 * math.cos(math.radians(t))) for t in range(0, 91, 10)]
B = [fly(-1, 7, vo, vy, hood=hood) + (c,) for (vo, vy), c in zip([(3.5, 5), (4.75, 6.5), (6, 8), (3.5, 8)], COLS)]
report['B'] = [(round(b[0][-1][0], 2), b[1] and tuple(round(x, 1) for x in b[1])) for b in B]

# C: low spit out of the Casting Wheel notch (o -0.5, y 1.6), skid on the shelf, a brass back-lip at o 2.0 (top 1.0)
C = [fly(-0.5, 1.6, vo, vy, lip=(2.0, 1.0)) + (c,) for (vo, vy), c in zip([(4.0, 1.0), (5.0, 1.5), (5.5, 0.5), (4.5, 2.0)], COLS)]
report['C'] = [(round(c[0][-1][0], 2), c[1] is not None) for c in C]

body = [
    panel(20, 110, 'Today', 'spawn 1 m inside the face at 7 m; out 3.5–6 m/s, up 5–8 m/s', today,
          [('text', 9.0, 6.0, 'lands 5–13 m out', '#8b1a1a')], 'Misses: the bars land 3–6× further out than the shelf.', False),
    panel(560, 110, 'A. Aimed fountain (pick)', 'same 2–3 m pop up; the arc is solved to land on the shelf, in the bar\'s zone', A,
          [('text', 3.0, 9.6, 'apex 9–10 m', '#1d5e3a'), ('text', 2.4, 1.4, 'small skip, then it settles', '#1d5e3a')],
          'Code only. Every bar lands; it looks like a fountain, not a throw.'),
    panel(20, 500, 'B. Bell Hood (deflector)', 'today\'s throw unchanged; a brass hood 7.5–11 m up over the shelf knocks it down', B,
          [('poly', hood, '#7a5c00', 6), ('text', 2.3, 10.4, 'Bell Hood (new model)', '#7a5c00')],
          'Biggest hit (clang + sparks), but a new 3 m hood hides the shelf from the camera.'),
    panel(560, 500, 'C. Low spit + back-lip', 'fast flat shot out of the Casting Wheel notch; skids, knocks the lip', C,
          [('rect', 2.0, 0.5, 2.15, 1.0, '#7a5c00'), ('text', 2.3, 1.4, 'back-lip 0.5 m', '#7a5c00')],
          'Fast and short, but the high fountain is gone; the lip sits by the pick row.', False),
]
html = f'''<html><body style="margin:0;background:#f4f1ea;font-family:Segoe UI,Arial"><svg width="1100" height="860" xmlns="http://www.w3.org/2000/svg">
<text x="20" y="32" font-size="22" font-weight="700">The bar shoot-out: land the bars on the P2 shelf (side view, south face)</text>
<text x="20" y="56" font-size="13" fill="#444">o = metres out from the face, y = height. Shelf: o 0–2, top 0.5. Deck D-in: o −2..0 at 3.9. Orange dot = a hit (hood or lip).</text>
{chr(10).join(body)}</svg></body></html>'''
open('bar_landing.html', 'w', encoding='utf-8').write(html)
for k, v in report.items(): print(k, v)
