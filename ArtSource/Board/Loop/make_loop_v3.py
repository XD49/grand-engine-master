import sys
OUT = sys.argv[1]
W, H = 1200, 1966
o = []
A = o.append
A(f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:44px;font-weight:700;}} .h{{font-size:28px;font-weight:700;}} .b{{font-size:22px;}} .s{{font-size:19px;fill:#b9b4aa;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<defs>
<marker id="ar" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0,0 L10,5 L0,10 z" fill="#e9e6df"/></marker>
<marker id="arr" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0,0 L10,5 L0,10 z" fill="#f0926c"/></marker>
<marker id="arp" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0,0 L10,5 L0,10 z" fill="#b98ae0"/></marker>
<marker id="arg" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0,0 L10,5 L0,10 z" fill="#f0c24a"/></marker>
</defs>
<text x="40" y="66" class="t">The first side (Loop v3, draft)</text>
<text x="40" y="102" class="s">Grand Engine Master · Milestone 1 = the south side, tier 0 + tier 1 · Systems · 2026-12-01</text>''')

cx, cy, r = 330, 450, 200
A(f'<circle cx="{cx}" cy="{cy}" r="{r}" fill="none" stroke="#3f7fbf" stroke-width="60" opacity="0.22"/>')
A(f'<text x="{cx}" y="{cy-12}" class="h" text-anchor="middle">THE FACTORY</text><text x="{cx}" y="{cy+20}" class="b" text-anchor="middle">always running</text><text x="{cx}" y="{cy+48}" class="s" text-anchor="middle">(from above)</text>')


def box(x, y, w, h, fill, stroke, t1, t2="", t3="", dash=False):
    d = ' stroke-dasharray="10 7"' if dash else ''
    s = f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="14" fill="{fill}" stroke="{stroke}" stroke-width="3"{d}/>'
    s += f'<text x="{x+w/2}" y="{y+34}" class="h" text-anchor="middle">{t1}</text>'
    if t2: s += f'<text x="{x+w/2}" y="{y+62}" class="s" text-anchor="middle">{t2}</text>'
    if t3: s += f'<text x="{x+w/2}" y="{y+86}" class="s" text-anchor="middle">{t3}</text>'
    return s


A(box(210, 200, 240, 76, "#2c4a6b", "#7fb6ea", "1 BUILD", "drills · belts · assemblers"))
A(box(430, 412, 200, 76, "#2c4a6b", "#7fb6ea", "2 TEST + FIX", "jams · ratios"))
A(box(190, 602, 280, 100, "#5a4a22", "#f0c24a", "3 FEED + BURN", "Q rev · E shift · ship", "→ bars · Power Stroke · Noise"))
A(box(30, 412, 200, 76, "#2c4a6b", "#7fb6ea", "4 RESEARCH", "parts → next tech"))
for d in ["M450,250 Q520,290 535,405", "M535,492 Q520,580 472,622", "M188,640 Q130,600 128,494", "M128,408 Q130,300 205,250"]:
    A(f'<path d="{d}" fill="none" stroke="#e9e6df" stroke-width="4" marker-end="url(#ar)"/>')

A(box(730, 160, 420, 100, "#3a2d4a", "#b98ae0", "GO OUT: clear a burrow", "your choice · tier 1 · card option", "less Noise + ore bounty", dash=True))
A(box(730, 345, 420, 100, "#5e3426", "#f0926c", "FIGHT in 3rd person", "gun for Siphons", "revved Power Stroke for Knockers"))
A(box(730, 560, 420, 100, "#2c4a6b", "#7fb6ea", "BACK TO A DAMAGED BASE", "raid report · wrecks marked", "walk past to mend"))
A('<path d="M632,445 Q680,420 724,400" fill="none" stroke="#f0926c" stroke-width="5" marker-end="url(#arr)"/>')
A('<text x="712" y="300" class="b" text-anchor="end" style="fill:#f0926c">RAID!</text><text x="712" y="326" class="s" text-anchor="end" style="fill:#f0926c">interrupts you</text><text x="712" y="350" class="s" text-anchor="end" style="fill:#f0926c">the tell, 5–8 s</text>')
A('<path d="M452,215 Q600,150 724,200" fill="none" stroke="#b98ae0" stroke-width="4" stroke-dasharray="10 7" marker-end="url(#arp)"/>')
A('<path d="M940,262 L940,340" fill="none" stroke="#b98ae0" stroke-width="4" stroke-dasharray="10 7" marker-end="url(#arp)"/>')
A('<path d="M940,447 L940,554" fill="none" stroke="#e9e6df" stroke-width="4" marker-end="url(#ar)"/>')
A('<text x="955" y="508" class="s">the factory keeps running</text>')
A('<path d="M726,620 Q620,620 560,500" fill="none" stroke="#e9e6df" stroke-width="4" marker-end="url(#ar)"/>')
A('<text x="800" y="545" class="s" text-anchor="middle">back to the loop</text>')
A('<path d="M470,690 Q650,770 860,664" fill="none" stroke="#f0c24a" stroke-width="3" stroke-dasharray="8 7" marker-end="url(#arg)"/>')
A('<text x="760" y="762" class="s" text-anchor="middle" style="fill:#f0c24a">a good ship arms you (Power Strokes) and calls them (Noise)</text>')

S = 1080 / 11.5
def X(h): return 80 + S * h
Y0 = 830
A(f'<text x="40" y="{Y0}" class="h">The whole game</text><text x="40" y="{Y0+30}" class="s">factory hours by tier; fighting comes on top: 16–24 h of play to wake the engine, then the open world</text>')
tiers = [(0, 0, .5, "#3f7fbf"), (1, .5, 1.75, "#4f8fb0"), (2, 1.75, 3.5, "#5a8a6a"), (3, 3.5, 5.5, "#7a7a4a"), (4, 5.5, 7.5, "#8a6a3a"), (5, 7.5, 9.5, "#8a4a4a"), (6, 9.5, 11.5, "#6a4a7a")]
by = Y0 + 52
for i, a, b, c in tiers:
    A(f'<rect x="{X(a):.0f}" y="{by}" width="{X(b)-X(a):.0f}" height="50" fill="{c}" stroke="#1d1f24" stroke-width="2"/>')
    A(f'<text x="{(X(a)+X(b))/2:.0f}" y="{by+33}" class="b" text-anchor="middle">{"0" if i == 0 else "tier "+str(i)}</text>')
A(f'<rect x="76" y="{by-6}" width="{X(1.75)-72:.0f}" height="62" fill="none" stroke="#f0c24a" stroke-width="4"/>')
for h, lab in [(1.75, "east breach"), (3.5, "west"), (5.5, "north"), (11.5, "Awakening ~11.5 h")]:
    A(f'<text x="{X(h):.0f}" y="{by+80}" class="s" text-anchor="{"end" if h == 11.5 else "middle"}" style="fill:#e8963a">{lab}</text>')
A(f'<text x="80" y="{by+112}" class="s" style="fill:#f0c24a">▲ Milestone 1 = the first side (tier 0 + 1, about 2:15 h of play, ~10% of the game)</text>')

T0 = 1100
A(f'<text x="40" y="{T0}" class="t">The first side, against time</text>')
A(f'<text x="40" y="{T0+34}" class="s">play time · bars = raids (height = size) · orange = with a Knocker · purple = a burrow you choose (card option)</text>')
px = 1080 / 140
def XM(m): return 80 + px * m
base = T0 + 440
axis = base + 16
A(f'<rect x="80" y="{base-40}" width="{XM(40)-80:.0f}" height="40" fill="#2c4a6b"/>')
A(f'<rect x="{XM(40):.0f}" y="{base-40}" width="{XM(133)-XM(40):.0f}" height="40" fill="#2f5a6e"/>')
raids = [(6, 10, 0), (10, 13, 0), (14, 17, 0), (18, 20, 0), (22.5, 23, 0), (27, 34, 1), (31, 30, 0), (35.5, 33, 0), (41, 36, 0), (47, 39, 0), (53, 42, 0), (59, 45, 1), (65, 48, 0), (71, 51, 1), (77, 54, 0), (83, 57, 1), (89, 60, 1), (95, 63, 1), (101, 66, 1), (107, 90, 2), (113, 72, 1), (119, 75, 1), (125, 78, 1)]
K = 2.9
for m, p, k in raids:
    hgt = p * K; w = 1.0 if m < 40 else 1.6
    col = "#e8963a" if k else "#d0603a"
    A(f'<rect x="{XM(m):.0f}" y="{base-hgt:.0f}" width="{px*w:.0f}" height="{hgt:.0f}" fill="{col}"/>')
for m, p in [(41, 36), (125, 78)]:
    A(f'<text x="{XM(m)+5:.0f}" y="{base-p*K-8:.0f}" class="s" text-anchor="middle" style="fill:#f0926c">{p}</text>')
for m in [50, 74, 98]:
    A(f'<rect x="{XM(m):.0f}" y="{base-100}" width="{px*2:.0f}" height="60" fill="none" stroke="#b98ae0" stroke-width="3" stroke-dasharray="6 4"/>')
A(f'<rect x="{XM(133):.0f}" y="{base-300}" width="{XM(140)-XM(133):.0f}" height="300" fill="#e8963a"/>')
A(f'<rect x="84" y="{base-36}" width="74" height="30" rx="6" fill="#1d1f24" opacity="0.85"/><text x="121" y="{base-13}" class="b" text-anchor="middle">tier 0</text><rect x="{XM(40)+4:.0f}" y="{base-36}" width="74" height="30" rx="6" fill="#1d1f24" opacity="0.85"/><text x="{XM(40)+41:.0f}" y="{base-13}" class="b" text-anchor="middle">tier 1</text>')
A(f'<text x="{XM(28):.0f}" y="{base-34*K-44:.0f}" class="b" text-anchor="middle" style="fill:#f0c24a">PEAK 1</text><text x="{XM(28):.0f}" y="{base-34*K-18:.0f}" class="s" text-anchor="middle" style="fill:#f0c24a">first Knocker</text>')
A(f'<text x="{XM(108):.0f}" y="{base-90*K-44:.0f}" class="b" text-anchor="middle" style="fill:#f0c24a">PEAK 2</text><text x="{XM(108):.0f}" y="{base-90*K-18:.0f}" class="s" text-anchor="middle" style="fill:#f0c24a">the big raid</text>')
A(f'<text x="1160" y="{base-344:.0f}" class="b" text-anchor="end" style="fill:#f0c24a">PEAK 3: EAST BREACH</text><text x="1160" y="{base-318:.0f}" class="s" text-anchor="end" style="fill:#f0c24a">the finish line</text>')
A(f'<line x1="80" y1="{T0+66}" x2="{XM(30):.0f}" y2="{T0+66}" stroke="#7fb6ea" stroke-width="4"/><text x="84" y="{T0+92}" class="s" style="fill:#7fb6ea">playtest 1: the first 30 min</text>')
A(f'<line x1="80" y1="{axis}" x2="1160" y2="{axis}" stroke="#8a857c" stroke-width="2"/>')
for m in range(0, 141, 20):
    A(f'<text x="{XM(m):.0f}" y="{axis+28}" class="s" text-anchor="middle">{m//60}:{m%60:02d}</text>')


def mk(m, low, c, l1, l2="", anchor="middle"):
    x = XM(m); y2 = axis + 120 if low else axis + 48; ty = axis + 146 if low else axis + 74
    tx = x + 8 if anchor == "start" else x
    s = f'<line x1="{x:.0f}" y1="{axis+36}" x2="{x:.0f}" y2="{y2}" stroke="{c}" stroke-width="2"/><text x="{tx:.0f}" y="{ty}" class="s" text-anchor="{anchor}" style="fill:{c}">{l1}</text>'
    if l2: s += f'<text x="{tx:.0f}" y="{ty+23}" class="s" text-anchor="{anchor}">{l2}</text>'
    return s


A(mk(5, False, "#7fb6ea", "first drill line", "0:05", "start"))
A(mk(40, True, "#7fb6ea", "Automation", "assemblers · 0:40"))
A(mk(50, False, "#7fb6ea", "Labs + Logistics", "0:50"))
A(mk(70, True, "#7fb6ea", "Deep drilling", "big drill · 1:10"))
A(mk(85, False, "#7fb6ea", "Electronics", "circuits · 1:25"))
A(mk(128, True, "#f0c24a", "tier 1 complete", "→ first pry bar · 2:08", "end"))
L = axis + 200
A(f'<rect x="40" y="{L}" width="1120" height="190" rx="14" fill="#262931" stroke="#3a3e48"/>')
for i, s in enumerate(["Raid size (draft): points = 3.7 × √(play minutes) × (1 + Noise/100); peaks × 1.3",
                       "Siphon = 1 point, Knocker = 6 · one herald Knocker at 0:27, more from 1:00",
                       "Raids every ~4 min in tier 0, ~6 min in tier 1 · 3 waves each · fight ≈ 20% → 30%",
                       "Numbers are first guesses; the bot runs (#10) tune them."]):
    A(f'<text x="66" y="{L+42+38*i}" class="{"b" if i < 3 else "s"}">{s}</text>')
A('</svg></body></html>')
open(OUT, 'w', encoding='utf-8').write("\n".join(o))
print("bottom", L + 190)
