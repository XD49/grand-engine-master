# World map detail v01 (Lead, 5 Dec, ideation, not locked)
# Director idea: Home on the God Engine hub at (0,0), 4 arms span 5 km, random crater per seed,
# round world edge. This draws ONE example seed (burst on the north arm's first Head), to scale.
import math, random, sys
OUT = sys.argv[1]
S = 0.152; CX = 430; CY = 450          # px per metre, map centre (Home)
def P(x, y): return (CX + x * S, CY - y * S)
def pt(x, y):
    a, b = P(x, y); return f"{a:.1f},{b:.1f}"
OX, OY, RC = 0, 600, 1150              # crater centre = the Blowout (north arm Head 1)
def rim_r(t): return RC * (1 + 0.04*math.sin(3*t+1.0) + 0.025*math.sin(5*t+2.0) + 0.015*math.sin(8*t))
TS = [i * 2*math.pi/360 for i in range(360)]
rim = [(OX + rim_r(t)*math.cos(t), OY + rim_r(t)*math.sin(t)) for t in TS]
dmin = min(math.hypot(x, y) for x, y in rim); dmax = max(math.hypot(x, y) for x, y in rim)
print("near rim", round(dmin), "far rim", round(dmax))
def inside(x, y):
    t = math.atan2(y-OY, x-OX); return math.hypot(x-OX, y-OY) < rim_r(t) - 40
SIDE = {"P": "#888780", "1": "#EF9F27", "2": "#378ADD", "3": "#1D9E75", "4": "#7F77DD", "g": "#FFFFFF"}
o = []
W, H = 1400, 1010
o.append(f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">')
rimpts = " ".join(pt(x, y) for x, y in rim)
o.append(f'<defs><clipPath id="cr"><polygon points="{rimpts}"/></clipPath>'
         f'<clipPath id="wd"><circle cx="{CX}" cy="{CY}" r="{2500*S}"/></clipPath>'
         '<marker id="aR" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6" markerHeight="6" orient="auto"><path d="M2 1L8 5L2 9" fill="none" stroke="#D85A30" stroke-width="1.6"/></marker>'
         '<marker id="aG" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6" markerHeight="6" orient="auto"><path d="M2 1L8 5L2 9" fill="none" stroke="#1D9E75" stroke-width="1.6"/></marker></defs>')
o.append(f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>')
o.append('<text x="20" y="30" font-size="17" font-weight="bold" fill="#2C2C2A">World map v01: one example seed, to scale (ideation, not locked) - Lead, 5 Dec</text>')
# world disc + Cold Smoke
o.append(f'<circle cx="{CX}" cy="{CY}" r="{2500*S}" fill="#E9E4D6"/>')
o.append(f'<circle cx="{CX}" cy="{CY}" r="{2350*S}" fill="none" stroke="#B9BEC5" stroke-width="{300*S}" opacity="0.9"/>')
o.append(f'<circle cx="{CX}" cy="{CY}" r="{2200*S}" fill="none" stroke="#8C939C" stroke-width="0.8" stroke-dasharray="3 3"/>')
# rule circles
for r in (450, 2000):
    o.append(f'<circle cx="{CX}" cy="{CY}" r="{r*S}" fill="none" stroke="#E24B4A" stroke-width="0.7" stroke-dasharray="2 5" opacity="0.7"/>')
# Slag Fields: debris beyond the far rim
random.seed(3); g = []
for _ in range(260):
    t = math.radians(90 + random.gauss(0, 28)); r = random.uniform(0, 1)**1.6
    rr = rim_r(math.atan2(math.sin(t), math.cos(t)))
    d = rr + 30 + r * 520
    x, y = OX + d*math.cos(t), OY + d*math.sin(t)
    if math.hypot(x, y) > 2230: continue
    a, b = P(x, y); s = random.uniform(1.2, 3.2)
    g.append(f'<rect x="{a-s/2:.1f}" y="{b-s/2:.1f}" width="{s:.1f}" height="{s*0.7:.1f}" transform="rotate({random.randint(0,90)} {a:.1f} {b:.1f})"/>')
o.append('<g fill="#7A7468">' + "".join(g) + '</g>')
# outside frozen rivers (run away from the rim, to the smoke)
for path in [[(1600, 0), (1800, -200), (1950, -380), (2150, -520)],
             [(-1600, 0), (-1780, -230), (-1900, -420), (-2120, -600)],
             [(0, -1600), (-260, -1780), (-420, -1980), (-600, -2120)],
             [(-2150, 820), (-1800, 760), (-1500, 690), (-1250, 640), (-1130, 620)]]:
    o.append(f'<polyline points="{" ".join(pt(*p) for p in path)}" fill="none" stroke="#9EC4E0" stroke-width="2" stroke-linejoin="round"/>')
# crater floor
o.append(f'<polygon points="{rimpts}" fill="#D7E3CF"/>')
# arms: buried ridge roads outside (dashed), bare metal inside the crater
AW = 60
o.append(f'<g clip-path="url(#wd)" fill="#CFCABB" stroke="#8A867B" stroke-width="0.8" stroke-dasharray="5 3">'
         f'<rect x="{CX-2500*S}" y="{CY-AW*S}" width="{5000*S}" height="{2*AW*S}"/><rect x="{CX-AW*S}" y="{CY-2500*S}" width="{2*AW*S}" height="{5000*S}"/></g>')
# glass field + the Pan
a, b = P(OX, OY)
o.append(f'<circle cx="{a}" cy="{b}" r="{185*S}" fill="#E8C9B4"/>')
def ring_sector(cx, cy, r1, r2, t1, t2, n=60):
    ps = [(cx + r2*math.cos(math.radians(t1 + (t2-t1)*i/n)), cy + r2*math.sin(math.radians(t1 + (t2-t1)*i/n))) for i in range(n+1)]
    ps += [(cx + r1*math.cos(math.radians(t2 - (t2-t1)*i/n)), cy + r1*math.sin(math.radians(t2 - (t2-t1)*i/n))) for i in range(n+1)]
    return " ".join(pt(*p) for p in ps)
o.append(f'<polygon points="{ring_sector(OX, OY, 195, 340, 150, 390)}" fill="#86BDE6" stroke="#378ADD" stroke-width="0.6"/>')
o.append(f'<polygon points="{ring_sector(OX, OY, 195, 245, 150, 390)}" fill="#C4E1F4"/>')  # warm, steaming edge
# river from the Overflow to the Pan
river = [(-1130, 620), (-960, 590), (-820, 670), (-640, 600), (-500, 650), (-380, 590), (-320, 600)]
o.append(f'<polyline points="{" ".join(pt(*p) for p in river)}" fill="none" stroke="#378ADD" stroke-width="2.4" stroke-linejoin="round"/>')
# bare arms inside the crater
o.append(f'<g clip-path="url(#cr)" fill="#9C9A92" stroke="#5F5E5A" stroke-width="0.6">'
         f'<rect x="{CX-2500*S}" y="{CY-AW*S}" width="{5000*S}" height="{2*AW*S}"/><rect x="{CX-AW*S}" y="{CY-2500*S}" width="{2*AW*S}" height="{5000*S}"/></g>')
# forest
random.seed(7); tr = []
def near_river(x, y): return min(math.hypot(x-px, y-py) for px, py in river) < 110
for _ in range(5200):
    x, y = random.uniform(-1300, 1300), random.uniform(-700, 1800)
    if not inside(x, y): continue
    dh = math.hypot(x, y); do = math.hypot(x-OX, y-OY)
    if dh < 150 or do < 350 or abs(x) < 80 or abs(y) < 80: continue
    keep = (dh < 560 and random.random() < 0.55) or (near_river(x, y) and random.random() < 0.7) or (do < 520 and random.random() < 0.45) or random.random() < 0.05
    if y > 1350: keep = keep and random.random() < 0.15
    if keep:
        a, b = P(x, y); tr.append(f'<circle cx="{a:.1f}" cy="{b:.1f}" r="1.9"/>')
o.append('<g fill="#3B6D11" opacity="0.8">' + "".join(tr) + '</g>')
# rim: raised lip; Firewall thicker
o.append(f'<polygon points="{rimpts}" fill="none" stroke="#BA7517" stroke-width="4"/>')
fw = [(OX + rim_r(math.radians(d))*math.cos(math.radians(d)), OY + rim_r(math.radians(d))*math.sin(math.radians(d))) for d in range(45, 136)]
o.append(f'<polyline points="{" ".join(pt(*p) for p in fw)}" fill="none" stroke="#7A4A0E" stroke-width="9" stroke-linecap="round"/>')
# ice falls on the Firewall inner face
ic = []
for d in range(55, 126, 7):
    t = math.radians(d); r = rim_r(t)
    x1, y1 = OX + (r-20)*math.cos(t), OY + (r-20)*math.sin(t)
    x2, y2 = OX + (r-110)*math.cos(t), OY + (r-110)*math.sin(t)
    ic.append(f'<line x1="{P(x1,y1)[0]:.1f}" y1="{P(x1,y1)[1]:.1f}" x2="{P(x2,y2)[0]:.1f}" y2="{P(x2,y2)[1]:.1f}"/>')
o.append('<g stroke="#A8D8F0" stroke-width="2" stroke-linecap="round">' + "".join(ic) + '</g>')
# Overflow waterfall
t = math.pi; r = rim_r(t); a, b = P(OX + r*math.cos(t), OY + r*math.sin(t) + 20)
o.append(f'<rect x="{a-5}" y="{b-9}" width="10" height="18" rx="2" fill="#378ADD"/><path d="M{a-3} {b-6} v12 M{a} {b-6} v12 M{a+3} {b-6} v12" stroke="#FFFFFF" stroke-width="0.8"/>')
# Heads (giant cylinder heads, 220 m)
hd = []
for k in (600, 1100, 1600, 2100):
    for (x, y) in ((k, 0), (-k, 0), (0, k), (0, -k)):
        if (x, y) == (OX, OY): continue
        a, b = P(x, y)
        if inside(x, y): hd.append(f'<circle cx="{a:.1f}" cy="{b:.1f}" r="{110*S:.1f}" fill="#7E7C75" stroke="#3F3E3A" stroke-width="1"/><circle cx="{a:.1f}" cy="{b:.1f}" r="{55*S:.1f}" fill="#5F5E5A"/>')
        else: hd.append(f'<circle cx="{a:.1f}" cy="{b:.1f}" r="{110*S:.1f}" fill="#D3CFC2" stroke="#6E6B62" stroke-width="0.9" stroke-dasharray="3 2"/>')
o.append("".join(hd))
# the Blowout: split head
a, b = P(OX, OY); star = []
for i in range(16):
    rr = (130 if i % 2 == 0 else 60) * S; tt = math.radians(i * 22.5 + 8)
    star.append(f"{a + rr*math.cos(tt):.1f},{b + rr*math.sin(tt):.1f}")
o.append(f'<polygon points="{" ".join(star)}" fill="#3F3E3A" stroke="#D85A30" stroke-width="1.2"/><circle cx="{a}" cy="{b}" r="{30*S}" fill="#D85A30"/>')
o.append(f'<g fill="#FFFFFF" opacity="0.75"><circle cx="{a-14}" cy="{b+22}" r="3"/><circle cx="{a-20}" cy="{b+17}" r="2.2"/><circle cx="{a+18}" cy="{b+21}" r="2.6"/><circle cx="{a+24}" cy="{b+15}" r="1.8"/></g>')
# Home: heat ring, court, engine
a, b = P(0, 0)
o.append(f'<circle cx="{a}" cy="{b}" r="{110*S}" fill="#FAECE7" stroke="#E24B4A" stroke-width="0.7" stroke-dasharray="2 2"/>')
o.append(f'<rect x="{a-73.5*S:.1f}" y="{b-73.5*S:.1f}" width="{147*S:.1f}" height="{147*S:.1f}" fill="#EF9F27" stroke="#854F0B" stroke-width="1"/><circle cx="{a}" cy="{b}" r="3.2" fill="#993C1D"/>')
# facing temples (on the Firewall, facing the Blowout)
for x, y in ((-330, 1560), (0, 1470), (330, 1560)):
    a, b = P(x, y); o.append(f'<polygon points="{a-5:.1f},{b-4:.1f} {a+5:.1f},{b-4:.1f} {a+3:.1f},{b+4:.1f} {a-3:.1f},{b+4:.1f}" fill="#534AB7"/>')
# ancient towns in the Outskirts
for x, y in ((-360, 220), (330, -260), (-250, -380)):
    a, b = P(x, y); o.append(f'<rect x="{a-4:.1f}" y="{b-4:.1f}" width="8" height="8" fill="#FFFFFF" stroke="#5F5E5A" stroke-width="1"/>')
# nomad camps (Side 3) and the uncle's hold (Side 4)
for x, y in ((-1420, -230), (1420, -230), (190, -1150), (-200, -1660), (1300, 900), (-1250, -900)):
    a, b = P(x, y); o.append(f'<polygon points="{a-5:.1f},{b+4:.1f} {a:.1f},{b-5:.1f} {a+5:.1f},{b+4:.1f}" fill="#1D9E75" stroke="#085041" stroke-width="0.6"/>')
a, b = P(0, 2100)
o.append(f'<polygon points="{a-8},{b+6} {a-8},{b-3} {a},{b-9} {a+8},{b-3} {a+8},{b+6}" fill="#7F77DD" stroke="#3C3489" stroke-width="1"/>')
# coolant springs at outside Heads
for x, y in ((1600, 0), (-1600, 0), (0, -1600)):
    a, b = P(x, y); o.append(f'<circle cx="{a}" cy="{b}" r="3" fill="#378ADD" stroke="#FFFFFF" stroke-width="1"/>')
# Prologue trail, fall in, climb out
o.append(f'<polyline points="{" ".join(pt(*p) for p in [(-1750,-1550),(-1300,-1250),(-900,-1000),(-560,-800)])}" fill="none" stroke="#5F5E5A" stroke-width="1.5" stroke-dasharray="4 4"/>')
o.append(f'<line x1="{P(-560,-800)[0]}" y1="{P(-560,-800)[1]}" x2="{P(-330,-470)[0]}" y2="{P(-330,-470)[1]}" stroke="#D85A30" stroke-width="2" marker-end="url(#aR)"/>')
o.append(f'<line x1="{P(60,-430)[0]}" y1="{P(60,-430)[1]}" x2="{P(90,-860)[0]}" y2="{P(90,-860)[1]}" stroke="#1D9E75" stroke-width="2" marker-end="url(#aG)"/>')
# numbered markers
MK = [(1, (150, -120), "1"), (2, (-470, -200), "1"), (3, (-280, 420), "2"), (4, (210, 760), "2"), (5, (-200, 790), "2"),
      (6, (110, 330), "2"), (7, (-1290, 760), "2"), (8, (560, 1680), "4"), (9, (-420, 1420), "4"), (10, (740, 150), "g"),
      (11, (-520, -560), "P"), (12, (230, -730), "2"), (13, (-1470, -470), "3"), (14, (750, 1980), "4"), (15, (260, 2130), "4"),
      (16, (1780, 180), "3"), (17, (-1680, 1660), "g")]
for n, (x, y), sd in MK:
    a, b = P(x, y)
    o.append(f'<circle cx="{a:.1f}" cy="{b:.1f}" r="9" fill="{SIDE[sd]}" stroke="#2C2C2A" stroke-width="0.7"/>'
             f'<text x="{a:.1f}" y="{b+4:.1f}" font-size="11" font-weight="bold" text-anchor="middle" fill="{"#2C2C2A" if sd in "1g" else "#FFFFFF"}">{n}</text>')
# compass + scale
o.append(f'<g font-size="11" fill="#2C2C2A"><text x="790" y="84" text-anchor="middle" font-weight="bold">N</text><path d="M790 88 l-5 14 l5 -4 l5 4 z" fill="#2C2C2A"/>'
         f'<line x1="40" y1="822" x2="{40+1000*S}" y2="822" stroke="#2C2C2A" stroke-width="2"/><line x1="40" y1="817" x2="40" y2="827" stroke="#2C2C2A"/><line x1="{40+500*S}" y1="819" x2="{40+500*S}" y2="825" stroke="#2C2C2A"/><line x1="{40+1000*S}" y1="817" x2="{40+1000*S}" y2="827" stroke="#2C2C2A"/>'
         f'<text x="40" y="812">0</text><text x="{40+500*S}" y="812" text-anchor="middle">500 m</text><text x="{40+1000*S}" y="812" text-anchor="middle">1 km</text></g>')
# key
KEY = [("1", "1", "Home", "Grand Engine on the God Engine hub (raised plateau, stays dry)"),
       ("2", "1", "The Outskirts", "forest band 150-550 m, ancient towns (white squares)"),
       ("3", "2", "The Pan", "crater lake at the lowest ground; steams by the Blowout"),
       ("4", "2", "The Blowout", "origin of the explosion: split cylinder, glass, steam"),
       ("5", "2", "The Deep", "down inside the burst cylinder, into the God Engine"),
       ("6", "2", "Arm causeway", "bare arm = the bridge from Home over the Pan"),
       ("7", "2", "The Overflow", "rim gap: a river falls in as a waterfall"),
       ("8", "4", "The Firewall", "far wall, tallest cliffs (blast thrown this way), ice falls"),
       ("9", "4", "Facing temples", "tribe temples cut in the Firewall, facing the Blowout"),
       ("10", "g", "The Heads", "giant heads every 500 m: bare inside, mounds outside"),
       ("11", "P", "Fall-in", "the Prologue ends: you fall over the near rim"),
       ("12", "2", "Climb-out", "up the South Head, which pokes through the rim"),
       ("13", "3", "The Flats", "cold open steppe; nomad camps on the arm roads"),
       ("14", "4", "The Slag Fields", "blast debris thrown past the far rim"),
       ("15", "4", "Uncle's hold", "the tribe's seat on the last north Head"),
       ("16", "3", "Coolant springs", "rise at the Heads; outside rivers run to the smoke"),
       ("17", "g", "The Cold Smoke", "world edge; the arm ends vanish into it (R1?)")]
kx, ky = 838, 62
o.append(f'<text x="{kx}" y="{ky}" font-size="13" font-weight="bold" fill="#2C2C2A">Places (working names; marker colour = the Side you go there)</text>')
for i, (n, sd, nm, ds) in enumerate(KEY):
    y = ky + 24 + i * 22
    o.append(f'<circle cx="{kx+9}" cy="{y-4}" r="9" fill="{SIDE[sd]}" stroke="#2C2C2A" stroke-width="0.7"/>'
             f'<text x="{kx+9}" y="{y}" font-size="10.5" font-weight="bold" text-anchor="middle" fill="{"#2C2C2A" if sd in "1g" else "#FFFFFF"}">{n}</text>'
             f'<text x="{kx+24}" y="{y}" font-size="12" fill="#2C2C2A"><tspan font-weight="bold">{nm}</tspan> - {ds}</text>')
wy = ky + 24 + len(KEY) * 22 + 6
WATER = ["Water, kept realistic: water runs downhill. The raised rim sends outside",
         "rivers away from the crater, out to the smoke. Inside, all water drains to",
         "the lowest ground and makes the Pan, like real crater lakes. One river gets",
         "in where the rim fell down: the Overflow waterfall. The burst cylinder is",
         "still warm, so the Pan steams and never freezes; with the rim blocking the",
         "wind, that is why the crater has forest and the outside is bare steppe.",
         "Home stays cold (the frost rules do not change)."]
o.append(f'<rect x="{kx-6}" y="{wy-14}" width="552" height="{len(WATER)*16+12}" rx="6" fill="#EEF6FC" stroke="#9EC4E0"/>')
for i, l in enumerate(WATER):
    o.append(f'<text x="{kx+2}" y="{wy+2+i*16}" font-size="12" fill="#1F4E79">{l}</text>')
sy = wy + len(WATER)*16 + 22
SEED = [f"This seed: the blast hit the north arm's first Head. Near rim {dmin:.0f} m from Home",
        f"(rule: at least 450 m), far rim {dmax/1000:.1f} km (rule: at most 2 km). Red dashed rings",
        "= those two rules. Next seed, the crater lands somewhere else; the Heads,",
        "arms, Home and the world edge never move. Map = 5 km across."]
for i, l in enumerate(SEED):
    o.append(f'<text x="{kx}" y="{sy+i*16}" font-size="12" fill="#5F5E5A">{l}</text>')
# progression strip
STR = [("P", "Prologue", "~0.5 h", ["Nomad trail on the Flats.", "Ends: you fall into", "the crater (11)."]),
       ("1", "Side 1: Home", "~0-5 h", ["Home and the Outskirts,", "0-550 m. Build the factory,", "first raids."]),
       ("2", "Side 2: The crater floor", "~5-11 h", ["The Overflow, the Pan, the", "Blowout and the Deep. Ends:", "climb out up the South Head."]),
       ("3", "Side 3: Outside", "~11-17 h", ["The Flats: nomad camps,", "springs, arm roads and", "settlements."]),
       ("4", "Side 4: The far side", "~17-24 h", ["The Firewall temples, the", "Slag Fields, the uncle's", "hold. Wake the engine."])]
o.append('<text x="20" y="858" font-size="13" font-weight="bold" fill="#2C2C2A">How the map follows the story (hours are a first guess; total 16-24 h)</text>')
bw = 268
for i, (sd, nm, hr, ls) in enumerate(STR):
    x = 20 + i * (bw + 6)
    o.append(f'<rect x="{x}" y="868" width="{bw}" height="128" rx="8" fill="#FFFFFF" stroke="{SIDE[sd]}" stroke-width="2"/>'
             f'<rect x="{x}" y="868" width="{bw}" height="30" rx="8" fill="{SIDE[sd]}"/><rect x="{x}" y="888" width="{bw}" height="10" fill="{SIDE[sd]}"/>'
             f'<text x="{x+12}" y="888" font-size="13" font-weight="bold" fill="{"#2C2C2A" if sd == "1" else "#FFFFFF"}">{nm}</text>'
             f'<text x="{x+bw-12}" y="888" font-size="12" text-anchor="end" fill="{"#2C2C2A" if sd == "1" else "#FFFFFF"}">{hr}</text>')
    for j, l in enumerate(ls):
        o.append(f'<text x="{x+12}" y="{920+j*20}" font-size="13" fill="#2C2C2A">{l}</text>')
    if i < 4:
        o.append(f'<path d="M{x+bw-1} 932 l6 0" stroke="#5F5E5A" stroke-width="1.5"/>')
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
