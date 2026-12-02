import random
import mock
from mock import *
from wb9 import FONTS, BR, BONE, HI, LO, WH, GLYPH, gsvg, trayplate, gauge

# Card of-ui-hud-hand REVISE: H2 v2 with a realistic worn-steel texture (director: "more photorealistic texture").
# Everything is procedural (SVG turbulence filters + seeded scratches): no downloads, no GPU, no AI.
mock.OUT = os.path.normpath(os.path.join(HERE, "..", "..", "reports", "board", "img"))

PAINT = "#474C54"   # painted steel, a little cooler than steel_lo
BARE = "#A7AAB0"    # bare metal where paint is chipped

def defs(uid, wear):
    # wear: 0..1. Grain is always on; mottle, grime, chips and rust grow with wear.
    return f'''<defs>
<filter id="grain{uid}" x="0" y="0" width="100%" height="100%">
  <feTurbulence type="fractalNoise" baseFrequency="0.85" numOctaves="2" seed="3"/>
  <feColorMatrix values="0 0 0 0 0.9  0 0 0 0 0.9  0 0 0 0 0.92  0 0 0 {0.10 + 0.06*wear:.2f} -0.02"/>
</filter>
<filter id="mottle{uid}" x="0" y="0" width="100%" height="100%">
  <feTurbulence type="fractalNoise" baseFrequency="0.012 0.03" numOctaves="4" seed="11"/>
  <feColorMatrix values="0 0 0 0 0.16  0 0 0 0 0.12  0 0 0 0 0.08  {1.7*wear:.2f} 0 0 0 {-0.6*wear:.2f}"/>
</filter>
<filter id="chips{uid}" x="0" y="0" width="100%" height="100%">
  <feTurbulence type="fractalNoise" baseFrequency="0.05" numOctaves="3" seed="7"/>
  <feColorMatrix values="0 0 0 0 0.65  0 0 0 0 0.66  0 0 0 0 0.69  14 0 0 0 {-(9.6 - 1.8*wear):.2f}"/>
</filter>
<filter id="rust{uid}" x="0" y="0" width="100%" height="100%">
  <feTurbulence type="fractalNoise" baseFrequency="0.03" numOctaves="3" seed="21"/>
  <feColorMatrix values="0 0 0 0 0.42  0 0 0 0 0.2  0 0 0 0 0.1  12 0 0 0 {-(8.6 - 1.4*wear):.2f}"/>
</filter>
<filter id="rough{uid}" x="-5%" y="-30%" width="110%" height="160%">
  <feTurbulence type="fractalNoise" baseFrequency="0.9" numOctaves="1" seed="5" result="n"/>
  <feDisplacementMap in="SourceGraphic" in2="n" scale="{1.2 + 1.6*wear:.1f}" xChannelSelector="R" yChannelSelector="G"/>
</filter>
<filter id="spray{uid}" x="-10%" y="-60%" width="120%" height="220%">
  <feGaussianBlur stdDeviation="2.6"/>
  <feTurbulence type="fractalNoise" baseFrequency="1.6" numOctaves="1" seed="9" result="s"/>
  <feComposite in="SourceGraphic" in2="s" operator="in"/>
</filter>
<radialGradient id="edge{uid}" cx="50%" cy="50%" r="75%">
  <stop offset="55%" stop-color="#000" stop-opacity="0"/>
  <stop offset="100%" stop-color="#140F0A" stop-opacity="{0.35 + 0.4*wear:.2f}"/>
</radialGradient>
<radialGradient id="rivet{uid}" cx="38%" cy="35%" r="70%">
  <stop offset="0%" stop-color="#D5D7DB"/><stop offset="45%" stop-color="#8E9199"/><stop offset="100%" stop-color="#3A3D43"/>
</radialGradient>
<mask id="edgemask{uid}"><rect width="100%" height="100%" fill="url(#edgem{uid})"/></mask>
<radialGradient id="edgem{uid}" cx="50%" cy="50%" r="72%">
  <stop offset="62%" stop-color="#000"/><stop offset="100%" stop-color="#fff"/>
</radialGradient>
</defs>'''

def scratches(w, h, n, seed):
    rnd = random.Random(seed)
    out = ""
    for _ in range(n):
        x, y = rnd.uniform(4, w - 4), rnd.uniform(4, h - 4)
        a = math.radians(rnd.choice([rnd.uniform(-25, 25), rnd.uniform(150, 210)]))
        L = rnd.uniform(6, 40)
        op = rnd.uniform(0.12, 0.38)
        out += (f'<line x1="{x:.1f}" y1="{y:.1f}" x2="{x + L*math.cos(a):.1f}" y2="{y + L*math.sin(a):.1f}" '
                f'stroke="#D9DCE0" stroke-opacity="{op:.2f}" stroke-width="{rnd.uniform(0.5, 1.1):.2f}" stroke-linecap="round"/>')
        out += (f'<line x1="{x:.1f}" y1="{y+1:.1f}" x2="{x + L*math.cos(a):.1f}" y2="{y+1 + L*math.sin(a):.1f}" '
                f'stroke="#0E0F11" stroke-opacity="{op*0.6:.2f}" stroke-width="0.6"/>')
    return out

def rivet(x, y, uid, wear, r=4.5):
    rust = f'<circle cx="{x}" cy="{y}" r="{r+2.6}" fill="#6B3A1E" fill-opacity="{0.55*wear:.2f}" filter="url(#mottle{uid})"/>' if wear > 0 else ""
    return (rust + f'<circle cx="{x}" cy="{y+1}" r="{r}" fill="#111" fill-opacity="0.5"/>'
            f'<circle cx="{x}" cy="{y}" r="{r}" fill="url(#rivet{uid})"/>')

def steel(w, h, uid, wear, seed, rivets=True, radius=5):
    body = (f'<svg width="{w}" height="{h}" style="position:absolute;left:0;top:0">{defs(uid, wear)}'
            f'<clipPath id="clip{uid}"><rect width="{w}" height="{h}" rx="{radius}"/></clipPath><g clip-path="url(#clip{uid})">'
            f'<rect width="{w}" height="{h}" fill="{PAINT}"/>'
            f'<rect width="{w}" height="{h}" filter="url(#mottle{uid})"/>'
            f'<rect width="{w}" height="{h}" filter="url(#grain{uid})"/>'
            + (f'<rect width="{w}" height="{h}" filter="url(#chips{uid})" mask="url(#edgemask{uid})"/>' if wear > 0 else "")
            + (f'<rect width="{w}" height="{h}" filter="url(#rust{uid})" mask="url(#edgemask{uid})" opacity="0.8"/>' if wear > 0.7 else "")
            + scratches(w, h, int(6 + 34 * wear), seed)
            + f'<rect width="{w}" height="{h}" fill="url(#edge{uid})"/>'
            + f'<rect x="1" y="1" width="{w-2}" height="{h-2}" rx="{radius}" fill="none" stroke="#C9CCD1" stroke-opacity="0.22" stroke-width="1.5"/>'
            + f'<rect x="0.5" y="0.5" width="{w-1}" height="{h-1}" rx="{radius}" fill="none" stroke="#0B0C0E" stroke-opacity="0.7"/>'
            + ((rivet(11, 11, uid, wear) + rivet(w - 11, 11, uid, wear)) if rivets else "")
            + '</g></svg>')
    return body

def stencil_text(x, y, word, uid, size=16, spacing=3.2, col=BONE, op=0.82):
    # paint through a stencil: soft overspray halo + slightly rough edge
    return (f'<text x="{x}" y="{y}" font-family="BC" font-weight="700" font-size="{size}" letter-spacing="{spacing}" fill="{col}" fill-opacity="{op*0.45:.2f}" filter="url(#spray{uid})">{word}</text>'
            f'<text x="{x}" y="{y}" font-family="BC" font-weight="700" font-size="{size}" letter-spacing="{spacing}" fill="{col}" fill-opacity="{op}" filter="url(#rough{uid})">{word}</text>')

def tray_v2(uid, wear, seed):
    w, h = 344, 132
    rows = [("FUEL", 0.62, "14 / 24"), ("ORE", 0.4, "10 / 24"), ("BARS", None, "38")]
    labels = "".join(stencil_text(18, 36 + 36 * i, c, uid) for i, (c, _, _) in enumerate(rows))
    svg = steel(w, h, uid, wear, seed).replace("</g></svg>", labels + "</g></svg>")
    out = ""
    for i, (c, k, val) in enumerate(rows):
        y = 23 + 36 * i
        if k is not None:
            out += (f'<div style="position:absolute;left:92px;top:{y+3}px;width:140px;height:12px;background:#24272C;box-shadow:inset 0 1px 2px #000">'
                    f'<div style="width:{int(140*k)}px;height:12px;background:linear-gradient(#E3B25C,{BR} 60%,#B5853A)"></div></div>')
        out += f'<div style="position:absolute;left:246px;top:{y-4}px;font:700 21px BC;color:{BONE};text-shadow:0 1px 1px #000">{val}</div>'
    return f'<div style="position:relative;width:{w}px;height:{h}px;box-shadow:0 3px 8px #0009">{svg}{out}</div>'

def gauge_v2(uid, wear, seed):
    cx = cy = 100; r = 74
    rnd = scratches(200, 200, int(4 + 14 * wear), seed + 1)
    g = (f'<svg width="200" height="200">{defs(uid, wear)}'
         f'<clipPath id="gc{uid}"><circle cx="{cx}" cy="{cy}" r="{r+22}"/></clipPath><g clip-path="url(#gc{uid})">'
         f'<rect width="200" height="200" fill="{PAINT}"/><rect width="200" height="200" filter="url(#mottle{uid})"/><rect width="200" height="200" filter="url(#grain{uid})"/>'
         + (f'<rect width="200" height="200" filter="url(#chips{uid})" mask="url(#edgemask{uid})"/>' if wear > 0 else "")
         + rnd + f'<rect width="200" height="200" fill="url(#edge{uid})"/></g>'
         f'<circle cx="{cx}" cy="{cy}" r="{r+21}" fill="none" stroke="#0B0C0E" stroke-opacity="0.8" stroke-width="1.5"/>'
         f'<circle cx="{cx}" cy="{cy}" r="{r+19.5}" fill="none" stroke="#C9CCD1" stroke-opacity="0.25"/>'
         f'<circle cx="{cx}" cy="{cy}" r="{r-8}" fill="#2A2D33" fill-opacity="0.85"/>'
         f'<path d="{arc(cx, cy, r, -135, 135)}" stroke="#24272C" stroke-width="12" fill="none"/>'
         f'<path d="{arc(cx, cy, r, -135, 30)}" stroke="{BR}" stroke-width="12" fill="none"/>'
         + "".join(f'<line x1="{cx + (r+10)*math.sin(math.radians(a)):.1f}" y1="{cy - (r+10)*math.cos(math.radians(a)):.1f}" x2="{cx + (r+17)*math.sin(math.radians(a)):.1f}" y2="{cy - (r+17)*math.cos(math.radians(a)):.1f}" stroke="{BR}" stroke-opacity="0.85" stroke-width="{3 if a % 90 == 0 else 2}" filter="url(#rough{uid})"/>' for a in range(0, 360, 22))
         + '</svg>')
    g += (f'<div style="position:absolute;left:0;top:70px;width:200px;text-align:center;font:700 40px BC;color:{BONE};text-shadow:0 1px 2px #000">0:42</div>'
          f'<div style="position:absolute;left:0;top:118px;width:200px;text-align:center;font:400 17px BC;color:#E6DDC8cc">until cold</div>')
    return f'<div style="position:relative;width:200px;height:200px;filter:drop-shadow(0 3px 6px #0009)">{g}</div>'

def keytag(uid, wear, seed, key="E"):
    svg = steel(30, 32, uid, wear, seed, rivets=False, radius=4)
    return (f'<span style="position:relative;display:inline-block;width:30px;height:32px;vertical-align:-6px;margin-right:12px">{svg}'
            f'<span style="position:absolute;left:0;top:1px;width:30px;text-align:center;font:700 22px BC;color:{WH}">{key}</span></span>')

def backdrop(inner, h=470):
    # a stand-in for the game world behind the HUD: warm ground, frost to the right
    return (f'<div style="position:relative;width:580px;height:{h}px;border-radius:8px;overflow:hidden;'
            'background:radial-gradient(120% 90% at 20% 30%,#7A6E5C,#5E5749 55%,#3E3B36);box-shadow:inset 0 0 0 2px #8E919944">'
            f'{inner}</div>')

def panel_flat():
    obj = f'<span style="margin-right:10px;vertical-align:-6px">{gsvg(GLYPH["the Throw (four-stroke)"], 26)}</span>Wake the next stage'
    inner = (f'<div style="position:absolute;left:22px;top:20px;font:600 27px BC;color:{BONE};text-shadow:0 2px 3px #000c">{obj}</div>'
             f'<div style="position:absolute;left:18px;top:96px">{trayplate("stencil")}</div>'
             f'<div style="position:absolute;right:16px;top:84px">{gauge(ticks=True)}</div>'
             f'<div style="position:absolute;left:0;right:0;bottom:30px;text-align:center"><span class="cap">E</span><span style="font:600 26px BC;color:{BONE};text-shadow:0 1px 3px #000">Pour 18 ore into the tray</span></div>')
    return backdrop(inner)

def panel_v2(uid, wear, seed):
    obj = f'<span style="margin-right:10px;vertical-align:-6px">{gsvg(GLYPH["the Throw (four-stroke)"], 26)}</span>Wake the next stage'
    inner = (f'<div style="position:absolute;left:22px;top:20px;font:600 27px BC;color:{BONE};text-shadow:0 2px 3px #000c">{obj}</div>'
             f'<div style="position:absolute;left:14px;top:96px">{tray_v2(uid + "t", wear, seed)}</div>'
             f'<div style="position:absolute;right:12px;top:84px">{gauge_v2(uid + "g", wear, seed)}</div>'
             f'<div style="position:absolute;left:0;right:0;bottom:30px;text-align:center">{keytag(uid + "k", wear, seed)}<span style="font:600 26px BC;color:{BONE};text-shadow:0 1px 3px #000">Pour 18 ore into the tray</span></div>')
    return backdrop(inner)

def col(title, pick, panel, note):
    star = ' <span style="color:#FFD98A">(my pick)</span>' if pick else ""
    return f'<div style="width:580px"><div class="h2">{title}{star}</div>{panel}<div class="note" style="margin-top:10px">{note}</div></div>'

def sheet():
    zoom = (f'<div style="transform:scale(2);transform-origin:0 0;width:344px;height:132px">{tray_v2("zz", 0.45, 4)}</div>')
    body = (FONTS + '<div style="padding:30px 44px;background:#22252A">'
            '<div class="h1">H2 v2: the Master\'s stencils on worn steel (card of-ui-hud-hand, revise)</div>'
            '<div class="sub">The director picked H2 and asked for a more photorealistic texture. Same layout, words and colours as H2; only the plates change: painted steel, stencil overspray, scratches, grime. Made procedurally (no downloads, no AI).</div>'
            '<div style="display:flex;gap:40px;margin-top:24px">'
            + col("H2 v1: flat (as on the card)", False, panel_flat(), "Clean vector plates. Reads fastest, but feels like a menu laid over the world.")
            + col("H2 v2a: worn", True, panel_v2("a", 0.45, 4), "Painted steel with grain, edge grime, chipped corners, a few scratches and sprayed stencil labels. Numbers, bars and the prompt stay crisp: <b>wear never touches what you read</b>.")
            + col("H2 v2b: heavy wear", False, panel_v2("b", 1.0, 8), "Rust at the rivets and edges, deep grime, many scratches. The most mood, but the plates get busy and fight the world for attention in a fight.")
            + '</div>'
            '<div style="display:flex;gap:40px;margin-top:26px;align-items:flex-start">'
            f'<div style="width:760px;height:280px"><div class="h2">Close-up of v2a at 2×</div>{zoom}</div>'
            '<div style="width:1000px"><div class="h2">Rules for the textured HUD</div><div class="note" style="font-size:20px;line-height:1.5">'
            '1. Wear lives on the plate, never on numbers, bars, key letters or hints.<br>'
            '2. Stencil labels (FUEL, ORE, BARS) are sprayed paint: soft overspray, slightly rough edges, about 80% strength.<br>'
            '3. Rivets on the big plates only; never on hotbar slots (they stay flat steel, Locked A).<br>'
            '4. Worn edges and chips, not holes or dents: the plate shape stays a clean box.<br>'
            '5. The RevGauge keeps the Lab look (Locked exception); this texture is for the build-mode plates.<br>'
            '6. In the game this becomes one 9-slice steel texture plus a stencil font (Art, later). Ask first: <b>Big Shoulders Stencil</b> (OFL, same family) would give real stencil bridges.</div></div></div></div>')
    render("H2 v2 worn steel", page(body, h=1080), h=1080)

if __name__ == "__main__":
    sheet()
    p = os.path.join(HERE, "H2 v2 worn steel.html")
    if os.path.exists(p):
        os.remove(p)
