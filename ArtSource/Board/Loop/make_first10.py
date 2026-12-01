# First 10 minutes v1: today vs proposed timeline (first10_v1.html). Render with Edge headless at 1000x600.
import sys, os
OUT = sys.argv[1]
W, H = 1000, 600
X0, X1 = 60, 960
def tx(m): return X0 + (X1 - X0) * m / 10
s = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:28px;font-weight:700;}} .s{{font-size:16px;fill:#b9b4aa;}} .k{{font-size:15px;font-weight:700;}} .m{{font-size:13px;fill:#d8d2c6;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<rect width="{W}" height="{H}" fill="#2b2822"/>
<rect width="{W}" height="80" fill="#1d1f24"/><text x="24" y="38" class="t">The first 10 minutes: today vs proposed</text>
<text x="24" y="64" class="s">orange = the engine running. Today it dies fast; proposed, it runs long and teaches one thing a minute.</text>'''
# axis
for m in range(11):
    s += f'<line x1="{tx(m)}" y1="100" x2="{tx(m)}" y2="560" stroke="#3a362e"/><text x="{tx(m)}" y="580" class="m" text-anchor="middle">{m}:00</text>'
# TODAY lane
s += '<text x="24" y="118" class="k" style="fill:#e07a5f">TODAY</text>'
burns_today = [(0.9, 0.17), (2.6, 0.15), (4.3, 0.2), (6.0, 0.25), (7.6, 0.3), (9.0, 0.3)]
s += f'<rect x="{tx(0)}" y="130" width="{tx(10)-tx(0)}" height="34" fill="#3a3530"/>'
for a, d in burns_today:
    s += f'<rect x="{tx(a)}" y="130" width="{tx(a+d)-tx(a)}" height="34" fill="#e8823a"/>'
s += f'<text x="{tx(0.1)}" y="185" class="m">log: loads of 1-12 coal, 11 flameouts, 0 ships; first ship 20:41</text>'
s += f'<text x="{tx(5.2)}" y="185" class="m" style="fill:#e07a5f">"really bad": the engine is dead most of the time</text>'
# PROPOSED lane
s += '<text x="24" y="228" class="k" style="fill:#7fe08a">PROPOSED</text>'
s += f'<rect x="{tx(0)}" y="240" width="{tx(10)-tx(0)}" height="34" fill="#3a3530"/>'
burns_new = [(0.5, 1.0), (2.0, 0.67), (3.2, 0.5), (4.6, 5.4)]
for a, d in burns_new:
    s += f'<rect x="{tx(a)}" y="240" width="{tx(a+d)-tx(a)}" height="34" fill="#e8823a"/>'
s += f'<text x="{tx(0.55)}" y="262" class="m" style="fill:#1d1f24;font-weight:700">60 s safe</text>'
s += f'<text x="{tx(5.6)}" y="262" class="m" style="fill:#1d1f24;font-weight:700">belt-fed: chained hot burns</text>'
beats = [(0.0, 0.5, "Coal+ore", "load it"),
         (0.5, 1.5, "First ignition, 60 s", "learn rev + shift"),
         (1.5, 3.0, "Hand-mine in rhythm", "twins + surges by hand"),
         (3.0, 4.5, "Research: the drill", "ore rolls start"),
         (4.5, 6.5, "First belt (2–3 long)", "engine runs itself"),
         (6.5, 8.0, "Iron: first combo", "first upgrade"),
         (8.0, 10.0, "First raid (by 12 min)", "\"nooo, my ore!\"")]
cols = ["#4f6d8a", "#e8823a", "#c9a24a", "#7fbf86", "#6aa6c8", "#b98ad8", "#c8564a"]
for i, (a, b, t1, t2) in enumerate(beats):
    y = 300 + (i % 2) * 120
    s += f'<rect x="{tx(a)+2}" y="{y}" width="{tx(b)-tx(a)-4}" height="10" rx="3" fill="{cols[i]}"/>'
    s += f'<text x="{tx(a)+4}" y="{y+32}" class="k" style="fill:{cols[i]}">{t1}</text><text x="{tx(a)+4}" y="{y+52}" class="m">{t2}</text>'
s += '</svg></body></html>'
os.makedirs(OUT, exist_ok=True)
open(os.path.join(OUT, 'first10_v1.html'), 'w', encoding='utf-8').write(s)
print('first10_v1')
