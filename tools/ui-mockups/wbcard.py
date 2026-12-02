import mock
from mock import *
from wb9 import FONTS, BR, BONE, HI, LO, WH, COLD

# Card of-ui-wb-hud-items: three World Book HUD items (ch 11 U1 + U2). Output goes to reports/board/img.
mock.OUT = os.path.normpath(os.path.join(HERE, "..", "..", "reports", "board", "img"))
DANGER = "#E8553C"

def star(size, col=DANGER, glow=False, scale=1.0):
    s = size * scale
    c = s / 2
    r1, r2 = c * 0.95, c * 0.3
    pts = []
    for i in range(8):
        a = math.radians(i * 45)
        r = r1 if i % 2 == 0 else r2
        pts.append(f"{c + r * math.sin(a):.1f},{c - r * math.cos(a):.1f}")
    halo = f'filter:drop-shadow(0 0 {8*scale:.0f}px {WH}) drop-shadow(0 0 {16*scale:.0f}px {WH}aa);' if glow else 'filter:drop-shadow(0 1px 2px #000);'
    edge = f'stroke="{WH}" stroke-width="3"' if glow else 'stroke="#1E2024" stroke-width="1.5"'
    return f'<svg width="{s:.0f}" height="{s:.0f}" style="{halo}"><polygon points="{" ".join(pts)}" fill="{col}" {edge}/></svg>'

def ground(w, h, edge_x, inner):
    # warm ground left of the frost line, frost to the right; soft edge with a mid-tone line (art-frozen-ground v04)
    return (f'<div style="position:relative;width:{w}px;height:{h}px;border-radius:6px;overflow:hidden;'
            f'background:linear-gradient(90deg,#6E6252 0,#6E6252 {edge_x-14}px,#9AA3A8 {edge_x}px,#C9D6DC {edge_x+18}px,#DCE6EA 100%)">'
            f'<div style="position:absolute;left:{edge_x-2}px;top:0;width:4px;height:100%;background:#A9B4B8"></div>{inner}</div>')

def ghost(x, y, w, h, kind):
    if kind == "ok":
        st = f"border:3px solid {BONE};background:{BONE}33;box-shadow:0 0 0 2px #2A2D33aa"
    elif kind == "cold":
        st = f"border:4px dashed {COLD};background:repeating-linear-gradient(45deg,{COLD}aa 0 6px,#2A2D3340 6px 14px);box-shadow:0 0 0 2px #2A2D33cc"
    else:  # grey
        st = f"border:4px dashed {LO};background:{HI}55;box-shadow:0 0 0 2px #2A2D33aa"
    return f'<div style="position:absolute;left:{x}px;top:{y}px;width:{w}px;height:{h}px;{st}"></div>'

def col(title, inner, note):
    return (f'<div style="width:580px"><div class="h2">{title}</div>{inner}'
            f'<div class="note" style="margin-top:12px">{note}</div></div>')

def card():
    # 1. can't-build ghost
    g = lambda kind, lab: (f'<div style="margin-bottom:12px"><div class="note" style="margin-bottom:4px;color:{BONE}">{lab}</div>'
        + ground(580, 150, 300,
                 ghost(120, 40, 70, 70, "ok") + ghost(360, 40, 70, 70, kind)
                 + f'<div style="position:absolute;left:460px;top:20px;width:24px;height:110px;background:#8B8172;border-top:4px solid #6B6152"></div>'
                 + ghost(456, 14, 32, 122, "ok")
                 + f'<div style="position:absolute;left:300px;bottom:6px;font:600 15px BC;color:#2A2D33">frost line = build line</div>'
                 + f'<div style="position:absolute;left:432px;bottom:6px;font:600 15px BC;color:#2A2D33;text-align:right;width:140px">Gasket footing</div>')
        + '</div>')
    c1 = col("1. Can't build here",
             g("cold", "A. Cold blue, hatched (pick)") + g("grey", "B. Dim steel grey, dashed"),
             f"Left ghost: warm ground, buildable. Middle ghost: past the frost line, blocked. Right: a wall ghost on the Gasket footing stays <b>buildable</b> past the frost (Locked rule). <b>Red is never used</b>: red is danger only. A says \"frozen\" in the world's own colour; B is quieter but reads like \"disabled\".")
    # 2. first-sight hints (L4, under the objective)
    hud = (f'<div class="plateH" style="padding:14px 18px;width:540px">'
           f'<div style="font:600 26px BC;color:{BONE}"><span style="color:{BR};margin-right:10px">&#9670;</span>Wake the next stage</div>'
           f'<div style="font:400 20px BC;color:#D9D3C4;margin-top:10px">Glowplugs hunt you. When a head glows, dash aside <span class="cap" style="font-size:17px;line-height:22px;margin:0 0 0 4px">Space</span></div></div>'
           f'<div class="plateH" style="padding:14px 18px;width:540px;margin-top:14px">'
           f'<div style="font:600 26px BC;color:{BONE}"><span style="color:{BR};margin-right:10px">&#9670;</span>Hold the east seal</div>'
           f'<div style="font:400 20px BC;color:#D9D3C4;margin-top:10px">It\'s stuck. Shoot now.</div></div>')
    c2 = col("2. First-sight hints (L4)", hud,
             "Hint 1 shows once, after the first pounce hit; it stays 1.5 s + 0.3 s per word (at least 3 s). The key cap shows the player's real dash key (Space is a stand-in). "
             "Hint 2 is optional: it shows once, after the first pounce you dodge, and we keep it only if playtests show players miss the 1.5 s stuck window. Sentence case, no \"!\", in the tutorial slot under the objective (HUD v1 row 1c).")
    # 3. spike flare at the screen edge
    edge = lambda inner: f'<div style="position:relative;height:150px;border-radius:6px;background:linear-gradient(90deg,#3A3F46 0,#2A2D33 85%,#3A3F4688 100%);border-right:3px solid #8E919955">{inner}</div>'
    row = lambda lab, items: f'<div class="note" style="color:{BONE};margin:0 0 4px">{lab}</div>' + edge(items) + '<div style="height:12px"></div>'
    def at(x, y, s): return f'<div style="position:absolute;left:{x}px;top:{y}px">{s}</div>'
    c3 = col("3. Spike flare when it commits",
             row("A. Plain spike for every enemy (as locked today)", at(330, 50, star(44)) + at(420, 30, star(44)) + at(500, 70, star(44)))
             + row("B. Flare on the attack tell (pick)", at(330, 50, star(44)) + at(410, 20, star(44, glow=True, scale=1.3)) + at(500, 70, star(44))
                   + f'<div style="position:absolute;left:24px;top:18px;width:280px" class="note">The middle Glowplug is in its <b>0.5 s glow tell</b>: its spike flares white-heat and grows 1.3×. A Knocker flares the same way on its <b>charge wind-up</b>.</div>'),
             "One rule for every enemy: when it commits to an attack on you, its spike flares. That's nothing new to learn, it reads off-screen, it lands on the same beat as the hiss (Glowplug) or the three knocks (Knocker), and the spike stays danger red. Up to 2 Glowplugs pounce 0.35 s apart, so each spike flares on its own beat. The Knocker's charge tell is locked (0.6 s, three knocks) and fires an event for the flare.")
    body = (FONTS + '<div style="padding:40px 44px;background:#22252A;height:100%">'
            '<div class="h1">Card of-ui-wb-hud-items: World Book HUD items</div>'
            '<div class="sub">Three small HUD items the World Book asked for (ch 11 U1 + U2). Layout, sizes and colours stay as locked in HUD v1; these only add. All PROPOSED.</div>'
            f'<div style="display:flex;gap:40px;margin-top:28px">{c1}{c2}{c3}</div></div>')
    render("WB HUD items card", page(body, h=760), h=760)

if __name__ == "__main__":
    card()
    for f in ["WB HUD items card.html"]:
        p = os.path.join(HERE, f)
        if os.path.exists(p):
            os.remove(p)
