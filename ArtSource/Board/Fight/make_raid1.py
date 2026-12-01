# First raid as a real fight (#36): raid1_roles / raid1_pounce / raid1_timeline (.html). Render with Edge headless 1000x600.
# Silhouettes are placeholders: Art draws the hunter, GM names it.
import sys, os
OUT = sys.argv[1]
W, H = 1000, 600
HEAD = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:28px;font-weight:700;}} .s{{font-size:16px;fill:#b9b4aa;}} .k{{font-size:16px;font-weight:700;}} .m{{font-size:14px;fill:#d8d2c6;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<rect width="{W}" height="{H}" fill="#2b2822"/>'''
FOOT = '</svg></body></html>'
def title(t, sub): return f'<rect width="{W}" height="80" fill="#1d1f24"/><text x="24" y="38" class="t">{t}</text><text x="24" y="64" class="s">{sub}</text>'
def tx(x, y, t, col="#e9e6df", cls="m", a="start"): return f'<text x="{x}" y="{y}" class="{cls}" style="fill:{col}" text-anchor="{a}">{t}</text>'
S = 90; GY = 420
def driver(x):  # 1.8 m
    return (f'<rect x="{x-11}" y="{GY-1.8*S}" width="22" height="{1.8*S-14}" rx="9" fill="#4f9fe0"/><circle cx="{x}" cy="{GY-1.8*S-4}" r="13" fill="#4f9fe0"/>'
            f'<rect x="{x}" y="{GY-1.35*S}" width="38" height="8" fill="#c9c4ba"/>')
def siphon(x):  # 1.3 m hunched, sack
    return (f'<ellipse cx="{x}" cy="{GY-0.75*S}" rx="{0.42*S}" ry="{0.55*S}" fill="#b84a3e"/><circle cx="{x+0.35*S}" cy="{GY-1.1*S}" r="{0.2*S}" fill="#b84a3e"/>'
            f'<circle cx="{x-0.25*S}" cy="{GY-1.05*S}" r="{0.28*S}" fill="#c9a24a" stroke="#1d1f24" stroke-width="2"/>'
            + ''.join(f'<line x1="{x-20+k*20}" y1="{GY-0.3*S}" x2="{x-26+k*20}" y2="{GY}" stroke="#b84a3e" stroke-width="5"/>' for k in range(3)))
def hunter(x, crouch=False, glow=False):  # 1.8 m long, 0.9 m high
    h = 0.6 if crouch else 0.9
    s = f'<ellipse cx="{x}" cy="{GY-h*0.55*S}" rx="{0.8*S}" ry="{h*0.45*S}" fill="#5a2a3a"/>'
    s += f'<path d="M{x+0.6*S},{GY-h*0.75*S} l{0.45*S},{0.12*S} l{-0.1*S},{0.3*S} z" fill="#3a1a26"/>'
    s += f'<circle cx="{x+0.85*S}" cy="{GY-h*0.62*S}" r="6" fill="{"#ff3a2a" if True else "#000"}"/>'
    if glow: s += f'<circle cx="{x+0.85*S}" cy="{GY-h*0.62*S}" r="18" fill="#ff3a2a" opacity="0.35"/>'
    for k in range(4):
        lx = x - 0.6 * S + k * 0.4 * S
        s += f'<path d="M{lx},{GY-h*0.3*S} l{-14 if crouch else -8},{h*0.3*S+2}" stroke="#5a2a3a" stroke-width="6" fill="none"/>'
    return s
sc = {}

# 1. Roles side by side
s = title("Two enemies, two jobs: one steals, one hunts you", "every raid becomes a choice: save your ore, or save yourself (shapes are placeholders: Art draws, GM names)")
s += f'<rect x="0" y="{GY}" width="{W}" height="{H-GY}" fill="#3a342a"/>'
s += driver(160) + tx(160, GY + 30, "Driver 1.8 m · 100 hp", "#4f9fe0", "k", "middle")
s += siphon(420) + tx(420, GY + 30, "Siphon ~1.3 m · 5 hp", "#e07a5f", "k", "middle")
s += tx(420, GY + 54, "wants your ORE · never attacks you", "#d8d2c6", "m", "middle")
s += tx(420, GY + 76, "5 m/s · carries a sack", "#d8d2c6", "m", "middle")
s += hunter(760, glow=True) + tx(760, GY + 30, "Hunter (working name) ~1.8 m long · 8 hp", "#ff7a6a", "k", "middle")
s += tx(760, GY + 54, "wants YOU · never touches ore", "#d8d2c6", "m", "middle")
s += tx(760, GY + 76, "6 m/s (your sprint 6.75) · pounce 12, bite 6/s", "#d8d2c6", "m", "middle")
s += tx(760, GY + 98, "packs of 2–3, flank and circle", "#d8d2c6", "m", "middle")
s += tx(24, 120, "Today: 1 Siphon in 7 nibbles you for 5/s, no tell → no threat.", "#b9b4aa")
sc['roles'] = s

# 2. Pounce tell + dodge (top-down 4 panels)
s = title("The pounce: readable, dodgeable, punishable", "crouch + red glow + hiss (0.5 s) → straight 4 m leap → sidestep → it's stuck 1.5 s: shoot it")
panels = [("1. Circle", "a pack circles at 6–8 m;\none at a time comes in"), ("2. Tell, 0.5 s", "crouch, eyes glow,\nhiss: GET READY"),
          ("3. Leap 4 m", "a straight line:\nsidestep or dash"), ("4. Stuck 1.5 s", "it missed: shoot it\n(8 hp ≈ 2.5 s of fire)")]
for i, (a, b) in enumerate(panels):
    x0 = 24 + i * 244; cx, cy = x0 + 118, 300
    s += f'<rect x="{x0}" y="100" width="232" height="440" rx="8" fill="#33302a"/>' + tx(x0 + 14, 130, a, "#e9e6df", "k")
    for j, line in enumerate(b.split("\n")): s += tx(x0 + 14, 480 + j * 22, line)
    s += f'<circle cx="{cx}" cy="{cy+90}" r="14" fill="#4f9fe0" stroke="#fff" stroke-width="2"/>'  # driver
    if i == 0:
        s += f'<circle cx="{cx}" cy="{cy+90}" r="80" fill="none" stroke="#5a2a3a" stroke-dasharray="6 6" stroke-width="2"/>'
        for (dx, dy) in [(-70, 50), (60, 40), (0, 10)]: s += f'<ellipse cx="{cx+dx}" cy="{cy+dy}" rx="18" ry="9" fill="#7a3a4a"/>'
    if i == 1:
        s += f'<ellipse cx="{cx}" cy="{cy-10}" rx="20" ry="9" fill="#7a3a4a"/><circle cx="{cx}" cy="{cy-10}" r="26" fill="#ff3a2a" opacity="0.35"/>'
        s += tx(cx + 30, cy - 20, "hiss!", "#ff7a6a", "k")
    if i == 2:
        s += f'<line x1="{cx}" y1="{cy-10}" x2="{cx}" y2="{cy+100}" stroke="#ff3a2a" stroke-width="4" stroke-dasharray="8 5"/><ellipse cx="{cx}" cy="{cy+40}" rx="20" ry="9" fill="#7a3a4a"/>'
        s += f'<circle cx="{cx+50}" cy="{cy+90}" r="14" fill="#4f9fe0" opacity="0.5"/><line x1="{cx+14}" y1="{cy+90}" x2="{cx+36}" y2="{cy+90}" stroke="#4f9fe0" stroke-width="3"/>'
    if i == 3:
        s += f'<ellipse cx="{cx}" cy="{cy+110}" rx="20" ry="9" fill="#7a3a4a"/>' + tx(cx - 30, cy + 140, "stuck", "#c9a24a", "k")
        s += f'<line x1="{cx+50}" y1="{cy+90}" x2="{cx+8}" y2="{cy+108}" stroke="#7fe08a" stroke-width="3"/><circle cx="{cx+50}" cy="{cy+90}" r="14" fill="#4f9fe0"/>'
s = s.replace('<circle cx="142" cy="390" r="14" fill="#4f9fe0" stroke="#fff" stroke-width="2"/>', '<circle cx="142" cy="390" r="14" fill="#4f9fe0" stroke="#fff" stroke-width="2"/>')
sc['pounce'] = s

# 3. First raid timeline + Strain
s = title("The first raid is the fight lesson (about 8–10 min into the game)", "10 Siphons + 3 hunters in 3 waves; hunter damage ×0.75 this once: dodge and you never go down")
X0, X1 = 80, 940
def t2x(sec): return X0 + (X1 - X0) * sec / 75
waves = [(-6, 0, "Tell 6 s", "rumble: 'Raiders from the south'", "#8a8070"),
         (0, 15, "Wave 1: 6 Siphons", "shoot the thieves; they don't hurt you", "#b84a3e"),
         (15, 30, "Wave 2: 2 hunters", "shriek from the side: dodge, then shoot", "#ff5a4a"),
         (30, 60, "Wave 3: 4 Siphons + 1 hunter", "the choice: you or your ore", "#c9a24a"),
         (60, 75, "Report", "ore lost, hunters killed", "#7fbf86")]
for i, (a, b, n, d, c) in enumerate(waves):
    x = t2x(max(a, -6) + 6 if a < 0 else a + 6) if False else t2x(a + 6) if a >= 0 else t2x(0)
    xa, xb = t2x(a + 6), t2x(b + 6) if b < 69 else X1
    y = 110 + (i % 2) * 78
    s += f'<rect x="{xa}" y="{y}" width="{xb-xa-4}" height="14" rx="4" fill="{c}"/>' + tx(xa, y + 36, n, c, "k") + tx(xa, y + 58, d)
# strain curve
s += tx(X0, 300, "Strain (hidden pressure): the band is 20–80", "#b9b4aa", "k")
by0, by1 = 520, 320
def sy(v): return by0 - (by0 - by1) * v / 100
s += f'<rect x="{X0}" y="{sy(80)}" width="{X1-X0}" height="{sy(20)-sy(80)}" fill="#7fe08a" opacity="0.10"/>'
pts = [(0, 0), (6, 5), (10, 25), (18, 38), (21, 62), (26, 74), (32, 55), (38, 66), (44, 70), (52, 58), (60, 40), (66, 22), (72, 8), (75, 3)]
s += '<polyline fill="none" stroke="#e8823a" stroke-width="4" points="' + " ".join(f"{t2x(t)},{sy(v)}" for t, v in pts) + '"/>'
s += f'<line x1="{X0}" y1="{by0}" x2="{X1}" y2="{by0}" stroke="#55504a"/>'
for sec in range(0, 76, 15): s += tx(t2x(sec), by0 + 22, f"{sec} s", "#b9b4aa", "m", "middle")
s += tx(t2x(23), sy(80) - 8, "hunters arrive: peak", "#ff7a6a", "k")
sc['timeline'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in sc.items():
    open(os.path.join(OUT, f'raid1_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(sc))
