# World map detail v02 (Lead, 5 Dec, ideation, not locked)
# Same example seed as v01. Adds Side 3 and Side 4 biomes (Valheim-like: by distance from Home,
# placed by seed), the rail along the arms, and the 3 blast-origin types.
import math, random, sys
OUT = sys.argv[1]
S = 0.152; CX = 430; CY = 450
def P(x, y): return (CX + x * S, CY - y * S)
def pt(x, y):
    a, b = P(x, y); return f"{a:.1f},{b:.1f}"
OX, OY, RC = 0, 600, 1150
def rim_r(t): return RC * (1 + 0.04*math.sin(3*t+1.0) + 0.025*math.sin(5*t+2.0) + 0.015*math.sin(8*t))
rim = [(OX + rim_r(t)*math.cos(t), OY + rim_r(t)*math.sin(t)) for t in [i*2*math.pi/360 for i in range(360)]]
rimpts = " ".join(pt(x, y) for x, y in rim)
def blob(cx, cy, r, seed, n=40, amp=0.22):
    rnd = random.Random(seed); ph = [rnd.uniform(0, 6.28) for _ in range(3)]
    ps = []
    for i in range(n):
        t = 2*math.pi*i/n
        rr = r * (1 + amp*(0.5*math.sin(2*t+ph[0]) + 0.3*math.sin(3*t+ph[1]) + 0.2*math.sin(5*t+ph[2])))
        ps.append(pt(cx + rr*math.cos(t), cy + rr*math.sin(t)))
    return " ".join(ps)
def sector(r1, r2, t1, t2, n=40):
    ps = [pt(r2*math.cos(math.radians(t1+(t2-t1)*i/n)), r2*math.sin(math.radians(t1+(t2-t1)*i/n))) for i in range(n+1)]
    ps += [pt(r1*math.cos(math.radians(t2-(t2-t1)*i/n)), r1*math.sin(math.radians(t2-(t2-t1)*i/n))) for i in range(n+1)]
    return " ".join(ps)
C3, C4 = "#1D9E75", "#7F77DD"
W, H = 1400, 1080
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">',
     f'<defs><clipPath id="wd"><circle cx="{CX}" cy="{CY}" r="{2500*S}"/></clipPath><clipPath id="cr"><polygon points="{rimpts}"/></clipPath></defs>',
     f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>',
     '<text x="20" y="30" font-size="17" font-weight="bold" fill="#2C2C2A">World map v02: Sides 3 and 4 (same seed as v01, to scale; ideation, not locked) - Lead, 5 Dec</text>']
# world + smoke
o.append(f'<circle cx="{CX}" cy="{CY}" r="{2500*S}" fill="#E9E4D6"/>')
# Side 4: arm-end biomes (the four strokes) + Seized Lands between them
ENDS = [(90, "#CFE6F3", "#6FA8CC"), (270, "#D9CBB0", "#8A6B3A"), (180, "#E7C9A0", "#A8742A"), (0, "#6B6560", "#2C2C2A")]
for d, f, s in ENDS:
    o.append(f'<polygon points="{sector(1650, 2240, d-24, d+24)}" fill="{f}" stroke="{s}" stroke-width="0.8"/>')
for d in (45, 135, 225, 315):
    o.append(f'<polygon points="{sector(1880, 2240, d-21, d+21)}" fill="#C7CED6" stroke="#8C939C" stroke-width="0.6"/>')
# exhaust vents + intake frost marks
for d in (-14, -5, 6, 15):
    t = math.radians(d); a, b = P(2000*math.cos(t), 2000*math.sin(t))
    o.append(f'<circle cx="{a:.1f}" cy="{b:.1f}" r="3" fill="#E24B4A"/>')
# Side 3: Radiator marshes, Flywheel Hills, small burst craters
for i, (x, y, r) in enumerate([(1050, -1000, 300), (-1050, -1000, 280), (-1400, 1150, 230), (1450, 900, 200)]):
    o.append(f'<polygon points="{blob(x, y, r, i+1)}" fill="#A9D9CF" stroke="#0F6E56" stroke-width="0.8"/>')
    for k in range(-2, 3):
        a, b = P(x + k*r*0.28, y)
        o.append(f'<line x1="{a:.1f}" y1="{b-r*S*0.45:.1f}" x2="{a:.1f}" y2="{b+r*S*0.45:.1f}" stroke="#0F6E56" stroke-width="1.2"/>')
for x, y in ((-1330, -330), (330, -1330), (1330, 330), (-1430, 330)):
    a, b = P(x, y); r = 120*S
    o.append(f'<circle cx="{a:.1f}" cy="{b:.1f}" r="{r:.1f}" fill="#D9BE94" stroke="#8A6B3A" stroke-width="2.5" stroke-dasharray="2 2"/>'
             f'<polygon points="{a-5:.1f},{b+4:.1f} {a:.1f},{b-5:.1f} {a+5:.1f},{b+4:.1f}" fill="{C3}" stroke="#085041" stroke-width="0.6"/>')
for x, y, r in ((-650, -1250, 130), (1550, -1480, 150), (-1550, 1500, 140)):
    a, b = P(x, y)
    o.append(f'<circle cx="{a:.1f}" cy="{b:.1f}" r="{r*S:.1f}" fill="#BFB7A6" stroke="#BA7517" stroke-width="2"/><circle cx="{a:.1f}" cy="{b:.1f}" r="3.5" fill="#3F3E3A" stroke="#D85A30"/>')
# Slag Fields
random.seed(3); g = []
for _ in range(220):
    t = math.radians(90 + random.gauss(0, 28)); d = rim_r(t) + 30 + random.uniform(0, 1)**1.6 * 480
    x, y = OX + d*math.cos(t), OY + d*math.sin(t)
    if math.hypot(x, y) > 2200: continue
    a, b = P(x, y); s = random.uniform(1.2, 3)
    g.append(f'<rect x="{a-s/2:.1f}" y="{b-s/2:.1f}" width="{s:.1f}" height="{s*0.7:.1f}"/>')
o.append('<g fill="#7A7468">' + "".join(g) + '</g>')
# smoke on top of the outer edge
o.append(f'<circle cx="{CX}" cy="{CY}" r="{2370*S}" fill="none" stroke="#B9BEC5" stroke-width="{260*S}" opacity="0.92"/>')
# ring lines
o.append(f'<circle cx="{CX}" cy="{CY}" r="{1600*S}" fill="none" stroke="{C4}" stroke-width="1.6" stroke-dasharray="7 4"/>')
o.append(f'<circle cx="{CX}" cy="{CY}" r="{2240*S}" fill="none" stroke="#8C939C" stroke-width="1" stroke-dasharray="3 3"/>')
# crater (Sides 1-2) simplified
o.append(f'<polygon points="{rimpts}" fill="#D7E3CF" stroke="#BA7517" stroke-width="4"/>')
fw = [(OX + rim_r(math.radians(d))*math.cos(math.radians(d)), OY + rim_r(math.radians(d))*math.sin(math.radians(d))) for d in range(45, 136)]
o.append(f'<polyline points="{" ".join(pt(*p) for p in fw)}" fill="none" stroke="#7A4A0E" stroke-width="8" stroke-linecap="round"/>')
a, b = P(OX, OY)
o.append(f'<circle cx="{a}" cy="{b}" r="{330*S}" fill="#86BDE6"/><circle cx="{a}" cy="{b}" r="{190*S}" fill="#E8C9B4"/>')
random.seed(7); tr = []
for _ in range(2600):
    x, y = random.uniform(-1200, 1200), random.uniform(-600, 1700)
    t = math.atan2(y-OY, x-OX)
    if math.hypot(x-OX, y-OY) > rim_r(t) - 50 or math.hypot(x-OX, y-OY) < 360 or math.hypot(x, y) < 150 or abs(x) < 80 or abs(y) < 80: continue
    if random.random() < (0.5 if math.hypot(x, y) < 560 else 0.12):
        a2, b2 = P(x, y); tr.append(f'<circle cx="{a2:.1f}" cy="{b2:.1f}" r="1.6"/>')
o.append('<g fill="#3B6D11" opacity="0.6">' + "".join(tr) + '</g>')
# arms (buried roads outside, bare inside) + rail
AW = 60
o.append(f'<g clip-path="url(#wd)" fill="#CFCABB" stroke="#8A867B" stroke-width="0.7" stroke-dasharray="5 3" opacity="0.9">'
         f'<rect x="{CX-2500*S}" y="{CY-AW*S}" width="{5000*S}" height="{2*AW*S}"/><rect x="{CX-AW*S}" y="{CY-2500*S}" width="{2*AW*S}" height="{5000*S}"/></g>')
o.append(f'<g clip-path="url(#cr)" fill="#9C9A92"><rect x="{CX-2500*S}" y="{CY-AW*S}" width="{5000*S}" height="{2*AW*S}"/><rect x="{CX-AW*S}" y="{CY-2500*S}" width="{2*AW*S}" height="{5000*S}"/></g>')
for x2, y2 in ((2150, 0), (-2150, 0), (0, 2150), (0, -2150)):
    o.append(f'<line x1="{CX}" y1="{CY}" x2="{P(x2,y2)[0]:.1f}" y2="{P(x2,y2)[1]:.1f}" stroke="#2C2C2A" stroke-width="2.6"/>'
             f'<line x1="{CX}" y1="{CY}" x2="{P(x2,y2)[0]:.1f}" y2="{P(x2,y2)[1]:.1f}" stroke="#FFFFFF" stroke-width="1.2" stroke-dasharray="4 4"/>')
def inside(x, y):
    t = math.atan2(y-OY, x-OX); return math.hypot(x-OX, y-OY) < rim_r(t)
for k in (600, 1100, 1600, 2100):
    for x, y in ((k, 0), (-k, 0), (0, k), (0, -k)):
        if (x, y) == (OX, OY): continue
        a, b = P(x, y)
        fill = "#7E7C75" if inside(x, y) else "#D3CFC2"
        o.append(f'<circle cx="{a:.1f}" cy="{b:.1f}" r="{110*S:.1f}" fill="{fill}" stroke="#3F3E3A" stroke-width="0.9"/>'
                 f'<rect x="{a-3.5:.1f}" y="{b-3.5:.1f}" width="7" height="7" fill="#FFFFFF" stroke="#2C2C2A" stroke-width="1"/>')
a, b = P(OX, OY); star = []
for i in range(16):
    rr = (130 if i % 2 == 0 else 60) * S; tt = math.radians(i*22.5 + 8)
    star.append(f"{a + rr*math.cos(tt):.1f},{b + rr*math.sin(tt):.1f}")
o.append(f'<polygon points="{" ".join(star)}" fill="#3F3E3A" stroke="#D85A30" stroke-width="1.2"/>')
a, b = P(0, 0)
o.append(f'<rect x="{a-11}" y="{b-11}" width="22" height="22" fill="#EF9F27" stroke="#854F0B" stroke-width="1"/>')
# plug vaults (one per arm end, off the rail) + uncle's hold
for x, y in ((260, 1980), (-1960, -300), (300, -1950), (1980, 280)):
    a, b = P(x, y); sp = []
    for i in range(10):
        rr = 8 if i % 2 == 0 else 3.5; tt = math.radians(i*36 - 90)
        sp.append(f"{a + rr*math.cos(tt):.1f},{b + rr*math.sin(tt):.1f}")
    o.append(f'<polygon points="{" ".join(sp)}" fill="#FAC775" stroke="#854F0B" stroke-width="1"/>')
a, b = P(-280, 2020)
o.append(f'<polygon points="{a-8},{b+6} {a-8},{b-3} {a},{b-9} {a+8},{b-3} {a+8},{b+6}" fill="{C4}" stroke="#3C3489" stroke-width="1"/>')
# labels on the map
def lab(x, y, t, c="#2C2C2A", sz=11, bold=True, anchor="middle"):
    a, b = P(x, y); fw = 'font-weight="bold"' if bold else ""
    o.append(f'<text x="{a:.1f}" y="{b:.1f}" font-size="{sz}" text-anchor="{anchor}" fill="{c}" {fw} paint-order="stroke" stroke="#FFFFFF" stroke-width="3" stroke-linejoin="round">{t}</text>')
lab(0, 350, "Sides 1-2", "#2C2C2A", 12); lab(0, 250, "(the crater)", "#5F5E5A", 10, False)
lab(0, 1930, "INTAKE", "#1F4E79", 12); lab(-2000, 120, "POWER", "#5C3D0E", 12); lab(-2000, 20, "(Drive End)", "#5C3D0E", 10, False)
lab(0, -2050, "SQUEEZE", "#5C3D0E", 12); lab(2000, 120, "EXHAUST", "#FFFFFF", 12)
o[-1] = o[-1].replace('stroke="#FFFFFF"', 'stroke="#2C2C2A"')
lab(1050, -1050, "Radiator", "#0F6E56", 11); lab(-1050, -1050, "Radiator", "#0F6E56", 11)
lab(-1400, 1100, "Radiator", "#0F6E56", 10); lab(1450, 850, "Radiator", "#0F6E56", 10)
lab(-1330, -560, "Flywheel Hill", "#5C3D0E", 10); lab(560, -1360, "Flywheel Hill", "#5C3D0E", 10, anchor="start")
lab(1330, 560, "Flywheel Hill", "#5C3D0E", 10); lab(-1430, 560, "Flywheel Hill", "#5C3D0E", 10)
lab(-650, -1450, "burst crater", "#854F0B", 10); lab(1550, -1700, "burst crater", "#854F0B", 10); lab(-1550, 1290, "burst crater", "#854F0B", 10)
lab(1500, 1500, "Seized Lands", "#4A5058", 10); lab(-1500, -1560, "Seized Lands", "#4A5058", 10)
lab(-560, 1900, "Uncle's hold", "#3C3489", 10); lab(600, 1950, "Slag Fields", "#5F5E5A", 10, anchor="start")
lab(1130, -640, "SIDE 3 RING", C3, 12); lab(1130, -740, "rim to 1.6 km", C3, 10, False)
lab(1350, -1900, "SIDE 4 RING", C4, 12); lab(1350, -2000, "1.6 to 2.2 km", C4, 10, False)
# compass + scale
o.append(f'<g font-size="11" fill="#2C2C2A"><text x="800" y="84" text-anchor="middle" font-weight="bold">N</text><path d="M800 88 l-5 14 l5 -4 l5 4 z"/>'
         f'<line x1="40" y1="842" x2="{40+1000*S}" y2="842" stroke="#2C2C2A" stroke-width="2"/><text x="40" y="832">0</text><text x="{40+1000*S}" y="832" text-anchor="middle">1 km</text></g>')
# map legend (small)
LG = [("#2C2C2A", "line", "Rail along the arms; white squares = stations at the Heads"),
      ("#FAC775", "star", "Plug vault: one per arm end, off the rail (4 keys to wake the engine)")]
for i, (c, k, t) in enumerate(LG):
    y = 868 + i * 18
    if k == "line": o.append(f'<line x1="40" y1="{y-4}" x2="62" y2="{y-4}" stroke="#2C2C2A" stroke-width="2.6"/><line x1="40" y1="{y-4}" x2="62" y2="{y-4}" stroke="#FFFFFF" stroke-width="1.2" stroke-dasharray="4 4"/>')
    else: o.append(f'<circle cx="51" cy="{y-4}" r="5" fill="{c}" stroke="#854F0B"/>')
    o.append(f'<text x="70" y="{y}" font-size="12" fill="#2C2C2A">{t}</text>')
# right panel: biome cards
kx = 840
o.append(f'<text x="{kx}" y="60" font-size="14" font-weight="bold" fill="{C3}">SIDE 3: the middle ring (rim to 1.6 km). Rail to Heads 2-3.</text>')
B3 = [("The Flats", "from: the earth the blast threw out", "thrown bolts standing like stones; nomad camps on the arm roads"),
      ("The Radiator", "from: buried radiator cores that still leak coolant", "fins tall as trees, like a frozen reed forest; springs, ice pools"),
      ("Flywheel Hills", "from: the God Engine's half-buried flywheels and pulleys", "round hills ringed with teeth; gear-towns live inside the wheels"),
      ("Burst craters", "from: other cylinders that burst in the Great Burnout", "a pit with a split cylinder; a hidden way down (like a dungeon)"),
      ("Firewall + Slag Fields", "from: this seed's blast (falls in Side 3 or 4)", "where it lands depends on the seed: here north, on the way out")]
y = 84
for nm, org, lm in B3:
    o.append(f'<text x="{kx}" y="{y}" font-size="12.5" fill="#2C2C2A"><tspan font-weight="bold">{nm}</tspan> <tspan fill="#5F5E5A">({org})</tspan></text>')
    o.append(f'<text x="{kx+12}" y="{y+16}" font-size="12" fill="#2C2C2A">{lm}</text>'); y += 40
y += 8
o.append(f'<text x="{kx}" y="{y}" font-size="14" font-weight="bold" fill="{C4}">SIDE 4: the outer ring (1.6 to 2.2 km). Rail to Head 4.</text>')
o.append(f'<text x="{kx}" y="{y+17}" font-size="12" fill="#5F5E5A">Each arm end is one stroke of the four-stroke glyph (world book ch2).</text>'); y += 41
B4 = [("Intake (north)", "from: the arm still breathes in the Cold Smoke", "cliff-sized grilles, wind always blowing in, the deepest frost"),
      ("Squeeze (south)", "from: the squeeze stroke crushed the land", "folded rock canyons, crushed piston walls, tight passes"),
      ("Power (west = the Drive End)", "from: the crank, where the power came out", "the giant shaft rising from the ground, gear canyons, bronze"),
      ("Exhaust (east)", "from: exhaust ports still breathe heat", "black ash, burning vents, pipe stacks: the one warm land outside"),
      ("Seized Lands", "from: the Cold Smoke creeping in", "between the arm ends: dead engines frozen solid")]
for nm, org, lm in B4:
    o.append(f'<text x="{kx}" y="{y}" font-size="12.5" fill="#2C2C2A"><tspan font-weight="bold">{nm}</tspan> <tspan fill="#5F5E5A">({org})</tspan></text>')
    o.append(f'<text x="{kx+12}" y="{y+16}" font-size="12" fill="#2C2C2A">{lm}</text>'); y += 40
y += 6
NOTE = ["Like Valheim: the land gets harder the farther it is from Home, in EVERY",
        "direction. The seed places each patch; Side 3 kinds repeat 2-4 times. The",
        "rail runs only along the arms; the vaults, towns and craters sit between",
        "them, so you leave the train to explore. Side 4 = all four arm ends, not",
        "just the land behind the Firewall. The uncle's hold is at one of them."]
o.append(f'<rect x="{kx-6}" y="{y-14}" width="552" height="{len(NOTE)*16+12}" rx="6" fill="#F3F1FC" stroke="{C4}"/>')
for i, l in enumerate(NOTE):
    o.append(f'<text x="{kx+2}" y="{y+2+i*16}" font-size="12" fill="#3C3489">{l}</text>')
# bottom: blast origin types
o.append('<text x="20" y="926" font-size="13" font-weight="bold" fill="#2C2C2A">Where the blast can start (the seed picks one; Home is always inside the crater)</text>')
OT = [("A: a Head bursts", ["A split cylinder stands up in", "the middle; round lake around it.", "(v01 and this map)"]),
      ("B: the arm bursts between Heads", ["A thrown rod: a giant broken rod", "sticks up from a long trench;", "the crater is oval along the arm."]),
      ("C: a buried tank between arms", ["Off the arms: no peak, the deepest", "and roundest lake, with an island", "of tank plates. The arms still cross."])]
for i, (nm, ls) in enumerate(OT):
    x = 20 + i * 458; bw = 450
    o.append(f'<rect x="{x}" y="936" width="{bw}" height="132" rx="8" fill="#FFFFFF" stroke="#BA7517" stroke-width="1.5"/>')
    ix, iy = x + 66, 1002
    if i == 0:
        o.append(f'<circle cx="{ix}" cy="{iy}" r="52" fill="#D7E3CF" stroke="#BA7517" stroke-width="3"/><rect x="{ix-56}" y="{iy-5}" width="112" height="10" fill="#9C9A92"/><rect x="{ix-5}" y="{iy-56}" width="10" height="112" fill="#9C9A92"/>'
                 f'<circle cx="{ix}" cy="{iy}" r="24" fill="#86BDE6"/><circle cx="{ix}" cy="{iy}" r="13" fill="#3F3E3A" stroke="#D85A30" stroke-width="1.5"/>')
    elif i == 1:
        o.append(f'<ellipse cx="{ix}" cy="{iy}" rx="58" ry="40" fill="#D7E3CF" stroke="#BA7517" stroke-width="3"/><rect x="{ix-62}" y="{iy-5}" width="124" height="10" fill="#9C9A92"/>'
                 f'<ellipse cx="{ix}" cy="{iy}" rx="34" ry="14" fill="#86BDE6"/><line x1="{ix-20}" y1="{iy+8}" x2="{ix+16}" y2="{iy-18}" stroke="#3F3E3A" stroke-width="6" stroke-linecap="round"/><circle cx="{ix+16}" cy="{iy-18}" r="5" fill="#D85A30"/>')
    else:
        o.append(f'<circle cx="{ix}" cy="{iy}" r="52" fill="#D7E3CF" stroke="#BA7517" stroke-width="3"/><rect x="{ix-56}" y="{iy+20}" width="112" height="10" fill="#9C9A92"/><rect x="{ix-34}" y="{iy-56}" width="10" height="112" fill="#9C9A92"/>'
                 f'<circle cx="{ix+12}" cy="{iy-10}" r="30" fill="#86BDE6"/><rect x="{ix+6}" y="{iy-16}" width="12" height="10" fill="#7E7C75"/>')
    o.append(f'<text x="{x+136}" y="962" font-size="13" font-weight="bold" fill="#2C2C2A">{nm}</text>')
    for j, l in enumerate(ls):
        o.append(f'<text x="{x+136}" y="{986+j*20}" font-size="12.5" fill="#2C2C2A">{l}</text>')
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
