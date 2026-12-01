# Wall v2 (director: "walls very weak like Factorio, so almost every raid breaks in and we fight").
# Top-down mockups, wall2_<id>.html. Render each with Edge headless:
#   msedge --headless --disable-gpu --hide-scrollbars --window-size=900,560 --screenshot=wall2_x.png file:///.../wall2_x.html
import sys, os
OUT = sys.argv[1]
W, H = 900, 560
HEAD = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:30px;font-weight:700;}} .s{{font-size:17px;fill:#b9b4aa;}} .k{{font-size:16px;font-weight:700;}} .m{{font-size:14px;fill:#d8d2c6;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<rect width="{W}" height="{H}" fill="#2b2822"/>'''
FOOT = '</svg></body></html>'
C = dict(fence="#9a8a6e", gate="#d9a441", plate="#8d97a6", snag="#c86b4a", ramp="#6f7c8c", mend="#7fbf86",
         siphon="#b84a3e", knock="#7a2a22", driver="#4f9fe0", hole="#ff5a3c", ok="#7fe08a", base="#3d3a33")

def title(t, sub):
    return f'<rect width="{W}" height="86" fill="#1d1f24"/><text x="24" y="40" class="t">{t}</text><text x="24" y="70" class="s">{sub}</text>'
def tag(x, y, t, col="#e9e6df", cls="k"): return f'<text x="{x}" y="{y}" class="{cls}" style="fill:{col}">{t}</text>'
def siphon(x, y): return f'<circle cx="{x}" cy="{y}" r="6" fill="{C["siphon"]}"/>'
def knocker(x, y): return f'<circle cx="{x}" cy="{y}" r="11" fill="{C["knock"]}" stroke="#e0a090" stroke-width="2"/>'
def driver(x, y): return f'<circle cx="{x}" cy="{y}" r="10" fill="{C["driver"]}" stroke="#fff" stroke-width="2"/>'
def tiles(x, y, n, col, horiz=True, size=18, gap=2, hp=None):
    s = ''
    for i in range(n):
        tx, ty = (x + i * (size + gap), y) if horiz else (x, y + i * (size + gap))
        s += f'<rect x="{tx}" y="{ty}" width="{size}" height="{size}" fill="{col}" stroke="#1d1f24" stroke-width="1"/>'
    return s
def base(x, y, w, h, label="your factory"):
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" fill="{C["base"]}" rx="6"/><text x="{x+w/2}" y="{y+h/2+5}" class="m" text-anchor="middle">{label}</text>'
def arrow(x1, y1, x2, y2, col, w=3, dash=""):
    d = f' stroke-dasharray="{dash}"' if dash else ''
    return (f'<defs><marker id="a{col[1:]}" markerWidth="8" markerHeight="8" refX="6" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8 z" fill="{col}"/></marker></defs>'
            f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{col}" stroke-width="{w}"{d} marker-end="url(#a{col[1:]})"/>')

scenes = {}

# 1. Family by unlock tier (option A)
s = title("Wall v2: a family of weak walls, one new job per tier", "walls never stop a raid; they choose WHERE it breaks in")
rows = [("Tier 0 · ~0:08", "Scrap fence", C["fence"], "12 hp, 1 ore. A Siphon pack chews through in seconds.", "Job: tells you where they break in (alarm + marker)."),
        ("Tier 0 · ~0:20", "Gate", C["gate"], "8 hp, opens for you only. The weakest tile.", "Job: bait. Raiders go for it, so YOU pick the fight spot."),
        ("Tier 1 · ~0:45", "Plated wall", C["plate"], "40 hp, iron bars. Knockers still smash it.", "Job: hard sides. Holds a wave so they pile at your gate."),
        ("Tier 1 · ~1:20", "Snag line", C["snag"], "Low, never blocks. Raiders cross at half speed.", "Job: a kill zone in front of the gate, as Knockers arrive."),
        ("Tier 2", "Rampart", C["ramp"], "Walk on top; turrets behind it (tier 2).", "Job: the fort. Fight from above when raids get big."),
        ("Tier 3", "Mending wall", C["mend"], "Fed scrap by belt, regrows holes.", "Job: repair becomes part of the factory.")]
for i, (when, name, col, stat, job) in enumerate(rows):
    y = 110 + i * 74
    s += f'<rect x="20" y="{y}" width="860" height="64" rx="6" fill="#33302a"/>'
    s += tag(34, y + 26, when, "#b9b4aa", "m") + tag(34, y + 50, name, col)
    s += tiles(190, y + 14, 5, col, size=34, gap=3) if name != "Snag line" else ''.join(
        f'<path d="M{190+k*38},{y+48} l10,-30 l10,30" stroke="{col}" stroke-width="4" fill="none"/>' for k in range(5))
    s += tag(390, y + 27, stat, "#e9e6df", "m") + tag(390, y + 50, job, C["ok"], "m")
scenes['family'] = s

# 2. Break-in: weak fence breaks, the fight happens at the hole
s = title("Every raid breaks in, and the break-in is the fight", "you don't need to see them coming: the hole tells you where to stand")
s += base(330, 330, 240, 150)
s += tiles(150, 270, 21, C["fence"])
s += f'<rect x="430" y="266" width="40" height="26" fill="none" stroke="{C["hole"]}" stroke-width="4" stroke-dasharray="6 4"/>'
for (x, y) in [(400, 200), (420, 225), (445, 210), (465, 235), (430, 250), (455, 180), (480, 205), (410, 170), (500, 230), (390, 235)]:
    s += siphon(x, y)
for (x, y) in [(440, 300), (455, 312), (448, 325)]:
    s += siphon(x, y)
s += driver(452, 360) + arrow(452, 350, 452, 318, C["driver"], 2)
s += tag(600, 150, "1. They chew the fence (12 hp)", "#e9e6df") + tag(600, 176, "2. A hole opens: alarm + marker", C["hole"])
s += tag(600, 202, "3. You go there; the camera drops", "#e9e6df") + tag(600, 226, "   behind you at the hole", "#e9e6df")
s += tag(600, 252, "4. They come through one at a time:", C["ok"]) + tag(600, 276, "   a choke point for one gun", C["ok"])
s += tag(40, 520, "Then you patch the hole by hand (hold E, 1 ore) before the next raid.", "#b9b4aa", "m")
scenes['breakin'] = s

# 3. Bait gate + snag line kill zone (tier 1)
s = title("Tier 1: hard sides, a bait gate, and a kill zone", "plated walls hold; the gate is the weakest tile, so the swarm goes there")
s += base(330, 340, 240, 140)
s += tiles(230, 290, 10, C["plate"]) + tiles(450, 290, 6, C["plate"])
s += tiles(430, 290, 1, C["gate"])
s += ''.join(f'<path d="M{380+k*24},{262} l8,-20 l8,20" stroke="{C["snag"]}" stroke-width="4" fill="none"/>' for k in range(6))
for (x, y) in [(300, 150), (340, 170), (380, 140), (420, 160), (470, 150), (520, 170), (560, 140), (600, 160)]:
    s += siphon(x, y) + arrow(x, y + 8, 440 + (x - 440) * 0.25, 232, "#8a5048", 1.5, "4 4")
s += knocker(445, 205)
s += driver(440, 372) + arrow(440, 362, 440, 318, C["driver"], 2)
s += tag(620, 300, "Plated wall: 40 hp", C["plate"]) + tag(620, 326, "Gate: 8 hp (the bait)", C["gate"])
s += tag(620, 248, "Snag line: half speed", C["snag"]) + tag(620, 210, "Knocker: smashes plating", "#e0a090")
s += tag(40, 520, "You choose the fight spot by where you put the gate. Fewer chores: one hole to patch, not ten.", "#b9b4aa", "m")
scenes['killzone'] = s

# 4. Option B: Milestone 1 lite (fence + gate only)
s = title("Option B: Milestone 1 gets fence + gate only", "plating, snag line, rampart and mending come with later tiers")
s += base(330, 330, 240, 150)
s += tiles(250, 270, 9, C["fence"]) + tiles(430, 270, 1, C["gate"]) + tiles(450, 270, 11, C["fence"])
for (x, y) in [(380, 200), (420, 190), (440, 230), (470, 210), (500, 180), (520, 225)]:
    s += siphon(x, y)
s += driver(440, 360)
s += tag(600, 160, "Smallest build: 2 wall types", "#e9e6df") + tag(600, 186, "Still weak, still breaks in", C["ok"])
s += tag(600, 212, "Less to learn before the east breach", "#e9e6df") + tag(600, 238, "Risk: tier 1 has no new wall job", C["hole"])
scenes['m1lite'] = s

# 5. Option C: strong walls (today's rule)
s = title("Option C: strong walls (today: 30 hp, Siphons rarely get in)", "walls stop raids; you fight only when a Knocker opens one")
s += base(330, 330, 240, 150)
s += tiles(250, 270, 21, "#6a6f78")
for (x, y) in [(330, 220), (370, 230), (410, 215), (450, 235), (490, 220), (530, 230), (570, 215)]:
    s += siphon(x, y)
s += driver(440, 380)
s += tag(600, 140, "Raids bounce off the wall", "#e9e6df") + tag(600, 166, "Fights are rarer, the gun idles", C["hole"])
s += tag(600, 192, "Walls become a chore to spam", C["hole"]) + tag(600, 218, "Against the 'half the time fighting' frame", "#b9b4aa", "m")
scenes['strong'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in scenes.items():
    open(os.path.join(OUT, f'wall2_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(scenes))
