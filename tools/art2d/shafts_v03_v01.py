# Systems fuel v03: shaft kinds, warm strip, COLD timer ladder (Lead, 6 Dec, draft not locked)
import sys
OUT = sys.argv[1]
W, H = 1400, 860
INK, GREY, SH, WARM = "#2C2C2A", "#5F5E5A", "#7A5A3A", "#F6D7B8"
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">', f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>']
def t(x, y, s, sz=15, c=INK, b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s.replace("&","&amp;")}</text>')
def man(x, y):
    o.append(f'<circle cx="{x}" cy="{y-34}" r="7" fill="#378ADD"/><line x1="{x}" y1="{y-27}" x2="{x}" y2="{y-10}" stroke="#378ADD" stroke-width="4"/><line x1="{x}" y1="{y-10}" x2="{x-7}" y2="{y}" stroke="#378ADD" stroke-width="3"/><line x1="{x}" y1="{y-10}" x2="{x+7}" y2="{y}" stroke="#378ADD" stroke-width="3"/>')
t(20, 36, "Shafts v03: three ways to run a shaft, the warm strip, and the COLD timer (Systems draft, not locked)", 21, b=True)
t(20, 60, "Side views. Shafts run in straight lines on the grid; a Bevel Box turns them 90 degrees or splits them.", 15, GREY)
P = [("1. Ground Shaft (~0:45 h)", "Low, 0.6 m. You hop over it (0.5 s). Free to cross.", "Belts can't cross it (draft)."),
     ("2. Shaft Tunnel (~2:00 h)", "Dips 6 m under for a crossing.", "4 iron bar + 2 gear per pair."),
     ("3. Overhead Shaft (~3:00 h)", "On gantries, 3 m clear, 30-45 m spans.", "Walk under. Warms only half as wide.")]
for i, (a, b, c) in enumerate(P):
    x0 = 20 + i * 455; y0 = 80
    o.append(f'<rect x="{x0}" y="{y0}" width="440" height="300" rx="10" fill="#EEF3F7"/>')
    g = y0 + 210
    o.append(f'<rect x="{x0}" y="{g}" width="440" height="90" fill="#E7E1D6"/>')
    if i == 0:
        o.append(f'<rect x="{x0+40}" y="{g-34}" width="360" height="34" fill="{WARM}" opacity="0.8"/>')
        o.append(f'<rect x="{x0+40}" y="{g-14}" width="360" height="14" rx="3" fill="{SH}"/>')
        man(x0+220, g-30); o.append(f'<path d="M{x0+160} {g-6} Q{x0+220} {g-80} {x0+280} {g-6}" fill="none" stroke="#378ADD" stroke-width="2" stroke-dasharray="5 4"/>')
    elif i == 1:
        o.append(f'<path d="M{x0+30} {g-10} L{x0+140} {g-10} L{x0+170} {g+60} L{x0+270} {g+60} L{x0+300} {g-10} L{x0+410} {g-10}" fill="none" stroke="{SH}" stroke-width="12"/>')
        o.append(f'<rect x="{x0+135}" y="{g-34}" width="22" height="34" fill="#5A5650"/><rect x="{x0+283}" y="{g-34}" width="22" height="34" fill="#5A5650"/>')
        man(x0+220, g)
    else:
        for gx in (60, 380):
            o.append(f'<rect x="{x0+gx}" y="{g-130}" width="12" height="130" fill="#6A655E"/>')
        o.append(f'<rect x="{x0+40}" y="{g-124}" width="370" height="10" rx="3" fill="{SH}"/>')
        o.append(f'<rect x="{x0+40}" y="{g-20}" width="370" height="20" fill="{WARM}" opacity="0.8"/>')
        man(x0+220, g); t(x0+300, g-90, "3 m clear", 13, GREY, True)
    t(x0+16, y0+28, a, 16, b=True); t(x0+16, y0+52, b, 14); t(x0+16, y0+74, c, 14, GREY)
# warm strip
y = 420
t(20, y, "THE WARM STRIP ALONG A SHAFT (top view, width by fuel)", 17, "#854F0B", True)
rows = [("Coal", 3), ("Pressed coal", 3), ("Pitch", 5), ("Spirit", 7), ("Primer", 9)]
for i, (nm, wm) in enumerate(rows):
    yy = y + 30 + i * 42
    t(20, yy + 18, nm, 14, b=True)
    o.append(f'<rect x="150" y="{yy + 13 - wm*2.2}" width="500" height="{wm*4.4}" fill="{WARM}"/>')
    o.append(f'<rect x="150" y="{yy+10}" width="500" height="6" fill="{SH}"/>'); t(665, yy + 18, f"{wm} m wide", 14)
t(20, y + 250, "A building that touches the strip is covered and gets its warm room.", 14)
t(20, y + 272, "Raiders walk over shafts, so shafts never work as cheap walls.", 14, GREY)
# timer ladder
x0 = 790
t(x0, y, "THE COLD TIMER (time before the engine goes COLD)", 17, "#3C6E91", True)
L = [("Start", 360, "6 min: one raid OR one short trip"), ("Flywheel ~1:30 h", 600, "10 min: a Pitch trip + a raid"),
     ("Heavy Flywheel ~4:00 h", 900, "15 min: Spirit-era outposts"), ("Great Flywheel ~6:30 h", 1200, "20 min: late outposts")]
for i, (nm, s, d) in enumerate(L):
    yy = y + 30 + i * 52
    t(x0, yy + 16, nm, 14, b=True)
    o.append(f'<rect x="{x0+190}" y="{yy}" width="{s*0.32}" height="22" rx="4" fill="#9FC1DC"/>')
    t(x0+190, yy + 42, d, 13, GREY)
t(x0, y + 252, "During a raid the timer runs at half speed (not paused).", 14)
t(x0, y + 274, "The PC1 bot measures the gaps between ships to set the start value.", 14, GREY)
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
