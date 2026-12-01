# Side-view mockups of wall options for third-person fights (wall_<id>.html). Render with Edge headless.
# Camera facts from IsoCamera.FightView: shoulder pivot 1.6 m up + 1.0 m right, 3.8 m back (2.2 aiming), pitch 15 deg, FOV 60.
import math, sys, os
OUT = sys.argv[1]
W, H = 900, 520
S = 70            # px per metre
GX, GY = 60, 430  # ground origin
def P(x, y): return GX + x * S, GY - y * S
HEAD = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:32px;font-weight:700;}} .s{{font-size:17px;fill:#b9b4aa;}} .k{{font-size:17px;font-weight:700;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<rect width="{W}" height="{H}" fill="#262420"/>'''
FOOT = '</svg></body></html>'

def title(t, sub):
    return f'<rect width="{W}" height="92" fill="#1d1f24"/><text x="24" y="42" class="t">{t}</text><text x="24" y="74" class="s">{sub}</text>'

def ground():
    x0, y0 = P(-1, 0); return f'<rect x="0" y="{y0}" width="{W}" height="{H-y0}" fill="#3a342a"/>'

def driver(x, y=0, ghost=False):
    bx, by = P(x, y)
    op = '0.5' if ghost else '1'
    return (f'<g opacity="{op}"><rect x="{bx-10}" y="{by-1.8*S}" width="20" height="{1.8*S-14}" rx="8" fill="#4f9fe0"/>'
            f'<circle cx="{bx}" cy="{by-1.8*S-2}" r="11" fill="#4f9fe0"/>'
            f'<rect x="{bx}" y="{by-1.35*S}" width="34" height="7" fill="#c9c4ba"/></g>')

def siphon(x, y=0):
    bx, by = P(x, y)
    return f'<ellipse cx="{bx}" cy="{by-0.45*S}" rx="{0.45*S}" ry="{0.42*S}" fill="#9a6a4a" stroke="#1d1f24" stroke-width="2"/>'

def camera(x, y):
    cx, cy = P(x, y)
    return f'<rect x="{cx-16}" y="{cy-11}" width="32" height="22" rx="4" fill="#e9e6df"/><polygon points="{cx+16},{cy-6} {cx+28},{cy-12} {cx+28},{cy+12} {cx+16},{cy+6}" fill="#e9e6df"/><text x="{cx}" y="{cy-20}" class="s" text-anchor="middle">camera</text>'

def wall(x, h, fill="#6a6f78", w=0.9, extra=''):
    x0, y0 = P(x, h); return f'<rect x="{x0}" y="{y0}" width="{w*S}" height="{h*S}" fill="{fill}" stroke="#2a2d33" stroke-width="3" {extra}/>'

def ray(a, b, col, dash=False):
    (x1, y1), (x2, y2) = P(*a), P(*b)
    d = ' stroke-dasharray="8 6"' if dash else ''
    return f'<line x1="{x1:.0f}" y1="{y1:.0f}" x2="{x2:.0f}" y2="{y2:.0f}" stroke="{col}" stroke-width="3"{d}/>'

def tag(x, y, t, col="#f0c24a", anchor="start"):
    return f'<text x="{x}" y="{y}" class="k" text-anchor="{anchor}" style="fill:{col}">{t}</text>'

CAM = (0.6, 2.6)   # 3.8 m behind a Driver standing at 4.3 m, pitched 15 deg -> about 2.6 m up
scenes = {}

# today
s = ground() + camera(*CAM) + driver(4.3) + wall(5.0, 1.5) + siphon(7.5) + siphon(9.0)
s += ray((4.6, 1.35), (7.5, 0.5), '#f0926c', True) + ray(CAM, (9.0, 0.6), '#f0926c', True)
s += tag(470, 140, "today: a 1.5 m wall, your gun at 1.35 m", "#f0926c")
s += tag(470, 164, "shots hit the wall; Siphons hide behind it", "#e9e6df")
s += tag(470, 188, "the camera snaps in when a wall is behind you", "#e9e6df")
scenes['today'] = title("Today's wall", "why it hurts the fight (camera facts from the game)") + s

# A low wall
s = ground() + camera(*CAM) + driver(4.3) + wall(5.0, 0.9) + siphon(7.5) + siphon(9.0)
s += ray((4.6, 1.35), (7.5, 0.5), '#7fe08a') + ray((4.6, 1.35), (9.0, 0.5), '#7fe08a')
s += tag(470, 140, "A. Low wall, 0.9 m: shoot over it", "#7fe08a")
s += tag(470, 164, "Siphons climb it slowly (1.5 s): a slow-down line", "#e9e6df")
s += tag(470, 188, "Knockers smash straight through it", "#e9e6df")
scenes['low'] = title("A. Low walls", "chest-high: you see and shoot over, they are slowed, not stopped") + s

# B rampart
s = ground() + camera(2.0, 4.2) + wall(4.6, 1.5, w=1.8) + driver(5.2, 1.5)
x0, y0 = P(3.0, 0); x1, y1 = P(4.6, 1.5)
s += f'<polygon points="{x0},{y0} {x1},{y1} {x1},{y0}" fill="#5a5f68" stroke="#2a2d33" stroke-width="3"/>'
s += siphon(8.0) + siphon(9.5)
s += ray((5.5, 2.85), (8.0, 0.5), '#7fe08a') + ray((5.5, 2.85), (9.5, 0.5), '#7fe08a')
s += tag(470, 140, "B. Walk up a ramp, fight from the top", "#7fe08a")
s += tag(470, 164, "high ground: you see the whole swarm", "#e9e6df")
s += tag(470, 188, "a Knocker's charge knocks you off", "#e9e6df")
scenes['rampart'] = title("B. Ramparts", "tall walls with a walkable top: the base becomes a fort") + s

# C gate
s = ground() + camera(*CAM) + driver(4.3) + wall(5.0, 1.5) + wall(7.2, 1.5)
gx, gy = P(5.9, 1.5)
s += f'<rect x="{gx}" y="{gy}" width="{1.3*S}" height="{1.5*S}" fill="none" stroke="#f0c24a" stroke-width="3" stroke-dasharray="6 5"/>'
s += f'<rect x="{gx}" y="{gy}" width="{1.3*S}" height="14" fill="#c47a4a"/>'
s += siphon(10.0)
s += f'<path d="M{P(4.6,0.9)[0]},{P(4.6,0.9)[1]} L{P(8.6,0.9)[0]},{P(8.6,0.9)[1]}" stroke="#4f9fe0" stroke-width="4" marker-end="url(#a)"/>'
s += '<defs><marker id="a" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M0,0 L10,5 L0,10 z" fill="#4f9fe0"/></marker></defs>'
s += tag(470, 140, "C. Gate: opens for you, shut to them", "#f0c24a")
s += tag(470, 164, "walk out to fight or reach a nest", "#e9e6df")
s += tag(470, 188, "weaker than wall: raiders bash gates first", "#e9e6df")
scenes['gate'] = title("C. Gates", "a wall tile with a door, so a walled base still has a way out") + s

# D grate
s = ground() + camera(*CAM) + driver(4.3)
x0, y0 = P(5.0, 1.5)
s += f'<rect x="{x0}" y="{y0}" width="{0.9*S}" height="{1.5*S}" fill="none" stroke="#8a95a5" stroke-width="3"/>'
for k in range(6):
    s += f'<line x1="{x0+8+k*10}" y1="{y0}" x2="{x0+8+k*10}" y2="{GY}" stroke="#8a95a5" stroke-width="3"/>'
s += siphon(7.5) + siphon(9.0)
s += ray((4.6, 1.35), (7.5, 0.5), '#7fe08a') + ray((4.6, 1.35), (9.0, 0.5), '#7fe08a')
s += tag(470, 140, "D. Grate: bars you see and shoot through", "#7fe08a")
s += tag(470, 164, "stops raiders like a wall", "#e9e6df")
s += tag(470, 188, "less health; Siphons can reach through to bite", "#e9e6df")
scenes['grate'] = title("D. Grates", "full height, but see-through: bullets pass, raiders don't") + s

# E fade
s = ground() + camera(0.2, 2.6) + wall(2.2, 1.5, fill="#6a6f78", extra='opacity="0.25" stroke-dasharray="6 5"') + driver(4.3) + siphon(7.5)
s += ray((0.2, 2.6), (4.3, 1.5), '#7fe08a') + ray((4.6, 1.35), (7.5, 0.5), '#7fe08a')
s += tag(470, 140, "E. Fade: a wall between camera and you", "#7fe08a")
s += tag(470, 164, "turns see-through (like the engine x-ray)", "#e9e6df")
s += tag(470, 188, "and the camera stops snapping in on walls", "#e9e6df")
scenes['fade'] = title("E. Camera fade (a rule for any wall)", "walls behind you never block your view") + s

os.makedirs(OUT, exist_ok=True)
for k, v in scenes.items():
    open(os.path.join(OUT, f'wall_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(scenes))
