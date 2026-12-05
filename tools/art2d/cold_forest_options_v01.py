# Cold "forest" options that hide the engine until you're close (Lead, 5 Dec, ideation sketch)
import sys, random
OUT = sys.argv[1]
W, H = 1400, 700
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">',
     f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>']
INK = "#2C2C2A"
def t(x, y, s, sz=15, c=INK, b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s}</text>')
t(20, 34, "Something to hide the engine in the deep cold: 4 options (rough sketches, ideation, not locked)", 22, b=True)
t(20, 58, "In each one you walk in from the left. Behind the cover, the engine's dark shape is only half seen until you get close.", 15, "#5F5E5A")
PW, PH, Y0 = 335, 400, 76
def engine(x0):
    # a dark gigantic silhouette in the haze: two stacks + a long block
    o.append(f'<g opacity="0.55" fill="#4A4F57">'
             f'<rect x="{x0+150}" y="{Y0+70}" width="60" height="230"/><rect x="{x0+225}" y="{Y0+40}" width="70" height="260"/>'
             f'<rect x="{x0+120}" y="{Y0+200}" width="215" height="100"/><rect x="{x0+140}" y="{Y0+60}" width="80" height="14"/><rect x="{x0+215}" y="{Y0+30}" width="90" height="14"/></g>'
             f'<rect x="{x0}" y="{Y0}" width="{PW}" height="{PH}" fill="#DDE4EA" opacity="0.35"/>')
def ground(x0):
    o.append(f'<path d="M{x0} {Y0+300} Q{x0+120} {Y0+285} {x0+PW} {Y0+305} L{x0+PW} {Y0+PH} L{x0} {Y0+PH} Z" fill="#F4F6F8"/>')
def panel(i, name, real, lines, draw):
    x0 = 20 + i * (PW + 10)
    o.append(f'<clipPath id="c{i}"><rect x="{x0}" y="{Y0}" width="{PW}" height="{PH}" rx="8"/></clipPath>')
    o.append(f'<g clip-path="url(#c{i})"><rect x="{x0}" y="{Y0}" width="{PW}" height="{PH}" fill="#C9D3DC"/>')
    engine(x0); ground(x0); draw(x0)
    o.append('</g>')
    o.append(f'<circle cx="{x0+20}" cy="{Y0+20}" r="14" fill="{INK}"/>'); t(x0+20, Y0+26, "ABCD"[i], 15, "#FFFFFF", True, "middle")
    t(x0, Y0+PH+28, name, 17, b=True)
    t(x0, Y0+PH+50, real, 13, "#0F6E56", True)
    for j, l in enumerate(lines): t(x0, Y0+PH+74+j*19, l, 14)
random.seed(4)
def spruce_rime(x0):
    for k in range(20):
        x = x0 + random.uniform(0, PW); hh = random.uniform(120, 230); base = Y0 + 300 + random.uniform(0, 80)
        w = hh * 0.28
        o.append(f'<path d="M{x} {base-hh} Q{x+w*0.7} {base-hh*0.55} {x+w} {base} L{x-w} {base} Q{x-w*0.7} {base-hh*0.55} {x} {base-hh} Z" fill="#FBFCFD" stroke="#AEB9C3" stroke-width="1.2"/>')
        for b in range(3):
            yy = base - hh * (0.25 + b*0.22)
            o.append(f'<ellipse cx="{x + random.uniform(-w*0.3, w*0.3)}" cy="{yy}" rx="{w*0.55}" ry="{w*0.18}" fill="#FFFFFF" stroke="#C3CCD4" stroke-width="0.8"/>')
def larch(x0):
    for k in range(26):
        x = x0 + random.uniform(0, PW); hh = random.uniform(150, 280); base = Y0 + 300 + random.uniform(0, 80)
        o.append(f'<line x1="{x}" y1="{base}" x2="{x}" y2="{base-hh}" stroke="#3A3631" stroke-width="3"/>')
        for b in range(9):
            yy = base - hh * (0.3 + b*0.075); ln = (1 - b/10) * 22
            o.append(f'<line x1="{x}" y1="{yy}" x2="{x-ln}" y2="{yy+6}" stroke="#4A453F" stroke-width="1.2"/><line x1="{x}" y1="{yy}" x2="{x+ln}" y2="{yy+6}" stroke="#4A453F" stroke-width="1.2"/>')
def stems(x0):
    for k in range(18):
        x = x0 + random.uniform(0, PW); hh = random.uniform(150, 300); base = Y0 + 300 + random.uniform(0, 80); r = random.uniform(16, 30)
        tilt = random.uniform(-8, 8)
        o.append(f'<g transform="rotate({tilt} {x} {base})"><rect x="{x-4}" y="{base-hh}" width="8" height="{hh}" fill="#5A5650"/>'
                 f'<path d="M{x-r} {base-hh} Q{x} {base-hh-r*0.7} {x+r} {base-hh} Z" fill="#6A655E"/>'
                 f'<path d="M{x-r} {base-hh} Q{x} {base-hh-r*0.7} {x+r} {base-hh} Q{x} {base-hh-r*0.45} {x-r} {base-hh} Z" fill="#FFFFFF"/>'
                 f'<rect x="{x-4}" y="{base-hh*0.6}" width="8" height="{hh*0.08}" fill="#FFFFFF" opacity="0.8"/></g>')
def pillars(x0):
    for k in range(13):
        x = x0 + random.uniform(0, PW); hh = random.uniform(180, 330); base = Y0 + 305 + random.uniform(0, 70); w = random.uniform(16, 34)
        o.append(f'<path d="M{x-w/2} {base} C{x-w*0.9} {base-hh*0.4} {x-w*0.2} {base-hh*0.7} {x-w*0.35} {base-hh} L{x+w*0.35} {base-hh} C{x+w*0.3} {base-hh*0.6} {x+w} {base-hh*0.35} {x+w/2} {base} Z" fill="#F7FAFC" stroke="#B8C6D1" stroke-width="1.3"/>')
        o.append(f'<ellipse cx="{x}" cy="{base-hh}" rx="{w*0.6}" ry="{w*0.25}" fill="#FFFFFF" stroke="#B8C6D1"/>')
panel(0, "Snow-ghost spruce", "Real: rime-frozen spruce, Lapland / Siberia",
      ["Spruce trees buried in thick rime ice", "until they look like white ghosts.", "Thick cover, very quiet, very cold.", "Easy to read as 'forest'."], spruce_rime)
panel(1, "Winter larch taiga", "Real: larch lives at -60 °C (Yakutia)",
      ["Larch drops its needles in winter:", "a bare, dark, thin forest. Hides the", "engine in layers, like bars of a cage.", "Bleak and dead-looking."], larch)
panel(2, "The Stems (engine word)", "Our idea: no real trees",
      ["A field of old valve stems and rods", "the engine once used, stuck upright,", "capped in snow. Looks like a forest", "from afar, metal up close."], stems)
panel(3, "Frost pillars (engine word)", "Our idea: frozen steam",
      ["Old vents breathed steam that froze", "into tall white pillars. A white maze", "you walk through. Can mix with any", "of the others."], pillars)
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
