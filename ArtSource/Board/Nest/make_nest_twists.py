# Draws 4 top-down mockups of the nest twists (nest_<id>.html). Render each to PNG with Edge headless.
import math, sys, os
OUT = sys.argv[1]
W, H = 900, 560
HEAD = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:34px;font-weight:700;}} .b{{font-size:21px;}} .s{{font-size:18px;fill:#b9b4aa;}} .k{{font-size:17px;font-weight:700;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<defs><marker id="ar" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0,0 L10,5 L0,10 z" fill="#e9e6df"/></marker>
<marker id="arr" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0,0 L10,5 L0,10 z" fill="#f0926c"/></marker>
<radialGradient id="glow"><stop offset="0" stop-color="#f0c24a" stop-opacity="0.8"/><stop offset="1" stop-color="#f0c24a" stop-opacity="0"/></radialGradient></defs>
<rect x="0" y="0" width="{W}" height="{H}" fill="#2a2620"/>'''
FOOT = '</svg></body></html>'


def ground():
    s = ''
    for i in range(40):
        x = (i * 137) % W; y = 120 + (i * 89) % (H - 160)
        s += f'<circle cx="{x}" cy="{y}" r="{3 + i % 4}" fill="#3a342a"/>'
    return s


def nest(cx, cy, r=70, fill="#5b3a2a"):
    s = f'<ellipse cx="{cx}" cy="{cy}" rx="{r}" ry="{r*0.8}" fill="{fill}" stroke="#2a1a12" stroke-width="4"/>'
    for k in range(7):
        a = k * 2 * math.pi / 7
        s += f'<ellipse cx="{cx + math.cos(a)*r*0.55:.0f}" cy="{cy + math.sin(a)*r*0.45:.0f}" rx="{r*0.22:.0f}" ry="{r*0.16:.0f}" fill="#3d261b"/>'
    s += f'<ellipse cx="{cx}" cy="{cy}" rx="{r*0.3:.0f}" ry="{r*0.24:.0f}" fill="#140c08"/>'
    return s


def siphon(x, y, sack=None):
    s = f'<circle cx="{x}" cy="{y}" r="9" fill="#9a6a4a" stroke="#1d1f24" stroke-width="2"/>'
    if sack: s += f'<circle cx="{x+9}" cy="{y-7}" r="6" fill="{sack}"/>'
    return s


def driver(x, y):
    return f'<circle cx="{x}" cy="{y}" r="13" fill="#4f9fe0" stroke="#e9e6df" stroke-width="3"/><text x="{x}" y="{y+36}" class="s" text-anchor="middle">you</text>'


def base(x0):
    s = f'<rect x="{x0}" y="100" width="{W-x0}" height="{H-100}" fill="#2c3440"/>'
    s += f'<text x="{x0+20}" y="135" class="s">your base</text>'
    for k in range(3):
        s += f'<rect x="{x0+30}" y="{170+k*110}" width="46" height="46" fill="#596474" stroke="#8a95a5" stroke-width="2"/>'
        s += f'<rect x="{x0+76}" y="{188+k*110}" width="{W-x0-90}" height="10" fill="#6b5a3a"/>'
    return s


def title(t, sub):
    return f'<rect x="0" y="0" width="{W}" height="96" fill="#1d1f24"/><text x="28" y="44" class="t">{t}</text><text x="28" y="78" class="s">{sub}</text>'


def tag(x, y, text, col="#f0c24a", anchor="middle"):
    return f'<text x="{x}" y="{y}" class="k" text-anchor="{anchor}" style="fill:{col}">{text}</text>'


scenes = {}
# 1 hoard
s = ground() + base(640)
s += nest(300, 330, 95)
ore = ["#c47a4a", "#8a8f99", "#c47a4a", "#3a3a3a", "#8a8f99", "#c47a4a", "#8a8f99"]
for k in range(26):
    a = k * 0.9; rr = 18 + (k % 5) * 9
    s += f'<rect x="{300 + math.cos(a)*rr - 6:.0f}" y="{318 + math.sin(a)*rr*0.6 - 6:.0f}" width="12" height="12" fill="{ore[k%7]}" transform="rotate({k*17} {300 + math.cos(a)*rr:.0f} {318 + math.sin(a)*rr*0.6:.0f})"/>'
s += '<circle cx="300" cy="320" r="120" fill="url(#glow)" opacity="0.45"/>'
for y in (200, 300, 420):
    s += siphon(560, y, "#c47a4a")
    s += f'<path d="M545,{y} Q470,{(y+330)/2} 400,330" fill="none" stroke="#f0926c" stroke-width="2" stroke-dasharray="6 5" marker-end="url(#arr)"/>'
s += tag(300, 470, "everything they stole piles up here")
s += tag(300, 494, "break it: it all spills back, plus extra", "#e9e6df")
s += driver(150, 330)
scenes["hoard"] = title("The Hoard", "the nest keeps what the Siphons stole from you") + s

# 2 mock engine
s = ground() + base(700)
s += nest(330, 330, 100, "#4a3a30")
for k in range(4):
    a = k * math.pi / 2 + 0.4
    x = 330 + math.cos(a) * 60; y = 330 + math.sin(a) * 45
    s += f'<rect x="{x-12:.0f}" y="{y-26:.0f}" width="24" height="52" rx="4" fill="#7a6a5a" stroke="#2a1a12" stroke-width="3"/>'
s += '<circle cx="330" cy="330" r="135" fill="none" stroke="#f0c24a" stroke-width="3" stroke-dasharray="4 10"/>'
s += '<circle cx="330" cy="330" r="155" fill="none" stroke="#f0c24a" stroke-width="2" stroke-dasharray="4 14" opacity="0.6"/>'
s += tag(330, 165, "thump · thump · thump: it beats like your engine")
s += driver(110, 420)
s += '<path d="M125,410 Q200,330 230,330" fill="none" stroke="#f0c24a" stroke-width="4" marker-end="url(#ar)"/>'
# rhythm bar
s += '<rect x="80" y="490" width="520" height="26" rx="6" fill="#262931" stroke="#3a3e48"/>'
for k in range(6):
    s += f'<rect x="{110+k*85}" y="490" width="14" height="26" fill="#f0c24a"/>'
s += '<rect x="360" y="484" width="34" height="38" fill="none" stroke="#7fe08a" stroke-width="3"/>'
s += tag(620, 510, "Power Stroke on the beat cracks it", "#7fe08a", "start")
scenes["mock"] = title("The Mock Engine", "a crude copy of your engine; only a revved stroke on its beat breaks it") + s

# 3 feeds on noise
s = ground() + base(640)
for r, op in ((40, 0.35), (70, 0.55), (100, 1)):
    s += f'<ellipse cx="300" cy="330" rx="{r}" ry="{r*0.8}" fill="none" stroke="#9a6a4a" stroke-width="3" opacity="{op}"/>'
s += nest(300, 330, 100)
s += '<path d="M640,250 Q500,200 420,280" fill="none" stroke="#f0c24a" stroke-width="4" stroke-dasharray="10 7" marker-end="url(#ar)"/>'
s += tag(520, 200, "every ship you make feeds it")
# meter
s += '<rect x="80" y="470" width="440" height="30" rx="6" fill="#262931" stroke="#3a3e48"/><rect x="80" y="470" width="330" height="30" rx="6" fill="#d0603a"/>'
s += '<text x="300" y="492" class="k" text-anchor="middle">nest size 75%</text>'
s += tag(540, 492, "full: it sends the next raid", "#f0926c", "start")
s += driver(130, 300)
scenes["noise"] = title("It Feeds on Your Noise", "the nest swells with your shipping; it is the raid clock you can see and attack") + s

# 4 alarm
s = ground() + base(620)
s += nest(260, 330, 90)
s += driver(150, 410)
for k in range(3):
    s += f'<path d="M{330+k*30},{250-k*10} q 20,-30 40,0" fill="none" stroke="#f0926c" stroke-width="4"/>'
s += tag(260, 205, "hit it and it screams", "#f0926c")
for y in (190, 300, 400, 470):
    s += siphon(720, y)
s += '<path d="M600,330 L700,330" fill="none" stroke="#f0926c" stroke-width="5" marker-end="url(#arr)"/>'
s += tag(770, 254, "a raid hits your base at once", "#f0926c")
s += '<rect x="80" y="500" width="440" height="26" rx="6" fill="#262931" stroke="#3a3e48"/><rect x="80" y="500" width="170" height="26" rx="6" fill="#f0c24a"/>'
s += tag(540, 520, "kill the nest before the base falls", "#f0c24a", "start")
scenes["alarm"] = title("The Alarm", "attacking the nest calls a raid on your base: a race on two fronts") + s

# 5 warm crater (GM lore: nests sit on burst cylinders that leak the god's heat)
def crater(cx, cy, r):
    s = f'<circle cx="{cx}" cy="{cy}" r="{r*1.6}" fill="url(#glow)" opacity="0.55"/>'
    s += f'<ellipse cx="{cx}" cy="{cy}" rx="{r*1.25}" ry="{r}" fill="#3a2a22" stroke="#6a4a32" stroke-width="5"/>'
    s += f'<ellipse cx="{cx}" cy="{cy}" rx="{r*0.9}" ry="{r*0.7}" fill="#5a2c18"/>'
    s += f'<ellipse cx="{cx}" cy="{cy}" rx="{r*0.45}" ry="{r*0.35}" fill="#d0603a"/>'
    for k in range(3):
        s += f'<path d="M{cx-20+k*20},{cy-r*0.4} q -10,-25 0,-50 q 10,-25 0,-50" fill="none" stroke="#9a948a" stroke-width="5" opacity="0.5"/>'
    return s
s = ground()
s += '<line x1="450" y1="110" x2="450" y2="540" stroke="#4a4438" stroke-width="2" stroke-dasharray="8 8"/>'
s += tag(225, 135, "before: a nest on a warm crater", "#e9e6df")
s += crater(225, 330, 85)
s += nest(225, 330, 70, "#5b3a2a")
s += driver(80, 440)
s += tag(675, 135, "after: the crater is yours", "#e9e6df")
s += crater(675, 330, 85)
s += '<rect x="640" y="290" width="70" height="70" fill="#596474" stroke="#f0c24a" stroke-width="3"/><circle cx="675" cy="325" r="14" fill="#f0c24a"/>'
s += '<rect x="710" y="318" width="190" height="14" fill="#c47a4a"/>'
s += tag(800, 305, "heat to the engine", "#f0c24a")
s += tag(675, 470, "a heat tap: hotter engine, bigger ships", "#f0c24a")
s += tag(675, 494, "bigger ships make more Noise", "#f0926c")
s += '<path d="M330,330 L560,330" fill="none" stroke="#e9e6df" stroke-width="4" marker-end="url(#ar)"/>'
s += tag(445, 318, "break it", "#e9e6df")
scenes["crater"] = title("The Warm Crater", "nests sit on burst cylinders that still leak the god's heat; take the crater back") + s

os.makedirs(OUT, exist_ok=True)
for k, v in scenes.items():
    open(os.path.join(OUT, f'nest_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(scenes))
