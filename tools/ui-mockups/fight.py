from mock import *
import random

def badge(n, x, y):
    return f'<div class="badge" style="left:{x}px;top:{y}px">{n}</div>'

def tp_scene(smoke=0.5):
    random.seed(3)
    o = ['<svg xmlns="http://www.w3.org/2000/svg" width="1920" height="1080">',
         '<defs><linearGradient id="sk" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#48556E"/><stop offset="1" stop-color="#A97B63"/></linearGradient>'
         '<linearGradient id="gr" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#6E6862"/><stop offset="1" stop-color="#4E4945"/></linearGradient>'
         '<filter id="bl"><feGaussianBlur stdDeviation="22"/></filter><filter id="bl2"><feGaussianBlur stdDeviation="6"/></filter>'
         '<linearGradient id="sm" x1="1" y1="0" x2="0" y2="0"><stop offset="0" stop-color="#7C6E62" stop-opacity=".85"/><stop offset="1" stop-color="#7C6E62" stop-opacity="0"/></linearGradient></defs>',
         '<rect width="1920" height="470" fill="url(#sk)"/><rect y="440" width="1920" height="640" fill="url(#gr)"/>']
    # engine pyramid far left
    o.append('<polygon points="40,450 230,300 520,300 720,450" fill="#5A5D66"/><polygon points="160,330 260,240 490,240 600,330" fill="#6B6E78"/>'
             '<polygon points="260,250 320,190 430,190 490,250" fill="#7A7D86"/><rect x="110" y="250" width="34" height="200" fill="#5A5D66"/><rect x="600" y="250" width="34" height="200" fill="#5A5D66"/>'
             '<ellipse cx="380" cy="420" rx="60" ry="22" fill="#FF7A26" opacity=".55" filter="url(#bl2)"/>')
    # perspective lines
    for i in range(-12, 13):
        o.append(f'<line x1="{960+i*60}" y1="450" x2="{960+i*420}" y2="1080" stroke="#00000018" stroke-width="2"/>')
    for k in range(1, 9):
        y = 450 + (k ** 1.9) * 9
        o.append(f'<line x1="0" y1="{y:.0f}" x2="1920" y2="{y:.0f}" stroke="#00000014" stroke-width="2"/>')
    # knee-high Gasket wall stub
    o.append('<polygon points="1000,470 1500,470 1520,500 990,500" fill="#7A6C5A"/><polygon points="990,500 1520,500 1520,520 990,520" fill="#5F5A54"/>')
    # smoke bank on the right horizon (Blow-by)
    for i in range(30):
        cx = 1250 + random.random() * 700; cy = 380 + random.random() * 140
        o.append(f'<circle cx="{cx:.0f}" cy="{cy:.0f}" r="{70+random.random()*80:.0f}" fill="#8A7C70" opacity="{.35*smoke+.1:.2f}" filter="url(#bl)"/>')
    o.append(f'<rect x="1500" width="420" height="1080" fill="url(#sm)" opacity="{smoke:.2f}"/>')
    # enemies (Siphons, Glowplugs) mid distance
    for (x, y, s) in [(1180, 560, 1), (1290, 540, .85), (1100, 600, 1.15), (1390, 575, .95), (1010, 545, .8)]:
        o.append(f'<ellipse cx="{x}" cy="{y}" rx="{34*s:.0f}" ry="{22*s:.0f}" fill="#6A2E28"/><ellipse cx="{x}" cy="{y+20*s:.0f}" rx="{30*s:.0f}" ry="6" fill="#0004"/>'
                 f'<circle cx="{x+14*s:.0f}" cy="{y-6*s:.0f}" r="{4*s:.1f}" fill="#F2F0E6"/><circle cx="{x+24*s:.0f}" cy="{y-4*s:.0f}" r="{3*s:.1f}" fill="#F2F0E6"/>')
    # a fleeing Siphon carrying ore (with its tank)
    o.append('<ellipse cx="760" cy="520" rx="26" ry="17" fill="#6A2E28"/><rect x="742" y="496" width="22" height="14" fill="#E0B070"/>')
    # kill burst (gusher pillar) near enemy
    o.append('<rect x="1225" y="250" width="26" height="310" fill="#FFD98A" opacity=".9" filter="url(#bl2)"/><rect x="1232" y="250" width="12" height="310" fill="#fff"/>')
    # player, over the shoulder
    o.append('<ellipse cx="700" cy="1010" rx="110" ry="24" fill="#0005"/><rect x="620" y="700" width="160" height="300" rx="50" fill="#C48A32"/>'
             '<circle cx="700" cy="660" r="56" fill="#E6DDC8"/><rect x="760" y="760" width="190" height="34" rx="8" fill="#4C4F57" transform="rotate(-12 760 760)"/>')
    o.append('</svg>')
    return "".join(o)

def fight():
    hud = []
    # crosshair + hit marker
    cx, cy = 1180, 548
    hud.append(f'<svg class="abs" style="left:{cx-40}px;top:{cy-40}px" width="80" height="80">'
               '<g stroke="#ffffffdd" stroke-width="3"><line x1="40" y1="20" x2="40" y2="32"/><line x1="40" y1="48" x2="40" y2="60"/><line x1="20" y1="40" x2="32" y2="40"/><line x1="48" y1="40" x2="60" y2="40"/></g>'
               '<g stroke="#FF6A4A" stroke-width="4"><line x1="22" y1="22" x2="29" y2="29"/><line x1="58" y1="22" x2="51" y2="29"/><line x1="22" y1="58" x2="29" y2="51"/><line x1="58" y1="58" x2="51" y2="51"/></g></svg>')
    # L0 moment
    hud.append('<div class="abs L0" style="left:0;top:190px;width:1920px;text-align:center;font-size:104px">GUSHER!</div>')
    # objective, dimmed
    hud.append('<div class="abs" style="left:40px;top:36px;opacity:.55"><div class="L1" style="font-size:26px"><span class="tick"></span>Drive them off the ore field</div></div>')
    # compass strip (Blow-by only)
    comp = '<svg width="640" height="56">'
    comp += '<defs><filter id="cb"><feGaussianBlur stdDeviation="7"/></filter></defs>'
    comp += '<rect x="0" y="26" width="640" height="2" fill="#E6DDC855"/>'
    for i, t in enumerate(["S", "", "W", "", "N", "", "E", "", "S"]):
        x = i * 80
        comp += f'<rect x="{x-1}" y="20" width="2" height="14" fill="#E6DDC888"/>'
        if t: comp += f'<text x="{x}" y="52" fill="#E6DDC8bb" font-family="Bahnschrift" font-size="17" text-anchor="middle">{t}</text>'
    comp += '<ellipse cx="520" cy="26" rx="70" ry="16" fill="#9A8A7C" opacity=".9" filter="url(#cb)"/><ellipse cx="520" cy="26" rx="40" ry="9" fill="#B8A898" opacity=".8" filter="url(#cb)"/>'
    comp += '<polygon points="320,4 312,16 328,16" fill="#D8A24A"/></svg>'
    hud.append(f'<div class="abs" style="left:640px;top:18px">{comp}</div>')
    # engine mini (only when the engine is bitten)
    hud.append(f'<svg class="abs" style="left:1790px;top:26px" width="96" height="96"><circle cx="48" cy="48" r="40" fill="#2E3238e6"/>'
               f'<path d="{arc(48,48,34,-135,135)}" stroke="#4C4F57" stroke-width="7" fill="none"/><path d="{arc(48,48,34,-135,-135+270*.78)}" stroke="#E8553C" stroke-width="7" fill="none"/>'
               '<polygon points="30,62 48,26 66,62" fill="#8E9199"/><polygon points="40,62 48,44 56,62" fill="#6B6E78"/></svg>')
    # Siphon thief marker over the fleeing one
    hud.append('<div class="abs" style="left:742px;top:452px;width:36px;height:36px;transform:rotate(45deg);border:3px solid #FFB04A;background:#2A2723cc"></div>'
               '<div class="abs" style="left:742px;top:458px;width:36px;text-align:center;font:700 19px Bahnschrift;color:#FFD98A">3</div>')
    # off-screen Glowplug markers (left edge)
    for (y, c) in [(380, "#E8553C"), (520, "#FFB060"), (700, "#E8553C")]:
        hud.append(f'<div class="abs" style="left:14px;top:{y}px;width:22px;height:22px;transform:rotate(45deg);background:{c};border:3px solid #1d1d1d"></div>')
    # health + dash (bottom left)
    segs = "".join(f'<div style="width:30px;height:16px;background:{"#7FC86A" if i < 7 else "#2A2D33"};border:1px solid #0008"></div>' for i in range(10))
    hud.append(f'<div class="abs" style="left:40px;top:960px"><div style="display:flex;gap:4px">{segs}</div>'
               '<div style="display:flex;gap:10px;margin-top:12px"><div style="width:44px;height:10px;background:#E6DDC8"></div><div style="width:44px;height:10px;background:#E6DDC855;border:1px solid #E6DDC8"></div></div></div>')
    # ammo + Power Stroke (bottom right)
    pips = "".join(f'<div style="width:26px;height:26px;transform:rotate(45deg);background:{"#D8A24A" if i < 2 else "transparent"};border:3px solid #D8A24A"></div>' for i in range(3))
    hud.append('<div class="abs" style="left:1600px;top:930px;width:280px;text-align:right">'
               '<span style="font:700 64px Bahnschrift;color:#E6DDC8;text-shadow:0 2px 4px #000">24</span><span style="font:500 26px Bahnschrift;color:#E6DDC8aa"> / 96</span>'
               f'<div style="display:flex;gap:16px;justify-content:flex-end;margin:6px 6px 0 0">{pips}</div></div>')
    hud += [badge(1, cx + 40, cy - 70), badge(2, 1160, 196), badge(3, 10, 30), badge(4, 1290, 18), badge(5, 1748, 30), badge(6, 790, 440), badge(7, 44, 340),
            badge(8, 40, 905), badge(9, 1860, 880)]
    legend = ('<div class="legend"><div class="title">HUD v1, FIGHT MODE (third person): almost empty, so the swarm reads</div>'
              '<div><b>1</b>Crosshair; the hit marker blinks red on a hit, a bigger X on a kill.</div>'
              '<div><b>2</b>Flash word (level 0) for big moments only, one at a time, at most 2 words.</div>'
              '<div><b>3</b>The objective line stays, dimmed to 55%.</div>'
              '<div><b>4</b>Blow-by: the compass appears only while a smoke bank builds. The smudge shows where. No text.</div>'
              '<div><b>5</b>Engine mini-gauge: shows only while the engine is being bitten.</div>'
              '<div><b>6</b>A thief: an amber diamond with what it carries (replaces "!").</div>'
              '<div><b>7</b>Glowplugs off screen: red diamonds on the edge, orange when one pounces.</div>'
              '<div><b>8, 9</b>Health in segments, dash pips; ammo (draft: if Systems adds it) and Power Stroke charges.</div></div>')
    body = f'<div class="frame">{tp_scene()}{"".join(hud)}</div>{legend}'
    render("HUD v1 fight mode", page(body))

if __name__ == "__main__":
    fight()
