from mock import *
from scene import P
import math

def badge(n, x, y):
    return f'<div class="badge" style="left:{x}px;top:{y}px">{n}</div>'

def dial_svg(w=560, rev=0.585, win=(0.55, 0.70), perf=(0.605, 0.64), red=0.82):
    cx, cy, r = w / 2, 300, 250
    A0, A1 = -105, 105
    ang = lambda k: A0 + (A1 - A0) * k
    o = [f'<svg width="{w}" height="330">',
         f'<path d="{arc(cx,cy,r+18,A0-4,A1+4)}" stroke="#2E3238" stroke-width="62" fill="none" opacity=".93"/>',
         f'<path d="{arc(cx,cy,r,A0,A1)}" stroke="#E6DDC8" stroke-width="22" fill="none" opacity=".18"/>',
         f'<path d="{arc(cx,cy,r,ang(red),A1)}" stroke="#C8402C" stroke-width="22" fill="none"/>',
         f'<path d="{arc(cx,cy,r,ang(win[0]),ang(win[1]))}" stroke="#FF7A26" stroke-width="22" fill="none"/>',
         f'<path d="{arc(cx,cy,r,ang(perf[0]),ang(perf[1]))}" stroke="#FFD98A" stroke-width="30" fill="none"/>']
    for i in range(41):
        a = math.radians(ang(i / 40)); big = i % 5 == 0
        r0, r1 = r - (34 if big else 24), r - 14
        o.append(f'<line x1="{cx+r0*math.sin(a):.1f}" y1="{cy-r0*math.cos(a):.1f}" x2="{cx+r1*math.sin(a):.1f}" y2="{cy-r1*math.cos(a):.1f}" stroke="#E6DDC8" stroke-width="{3 if big else 1.5}" opacity=".8"/>')
    # firing-order dots 1-3-4-2 on the big ticks
    for j, k in enumerate([0.0, .25, .5, .75, 1.0]):
        a = math.radians(ang(k))
        o.append(f'<circle cx="{cx+(r-50)*math.sin(a):.1f}" cy="{cy-(r-50)*math.cos(a):.1f}" r="4" fill="#A39784"/>')
    a = math.radians(ang(rev))
    o.append(f'<line x1="{cx}" y1="{cy}" x2="{cx+(r+8)*math.sin(a):.1f}" y2="{cy-(r+8)*math.cos(a):.1f}" stroke="#D8A24A" stroke-width="7" stroke-linecap="round"/>')
    o.append(f'<circle cx="{cx}" cy="{cy}" r="22" fill="#D8A24A"/><circle cx="{cx}" cy="{cy}" r="9" fill="#2E3238"/>')
    # gold burst ring (perfect shift moment)
    a = math.radians(ang(.62))
    o.append(f'<circle cx="{cx+r*math.sin(a):.1f}" cy="{cy-r*math.cos(a):.1f}" r="34" fill="none" stroke="#FFD98A" stroke-width="5" opacity=".9"/>')
    o.append(f'<circle cx="{cx+r*math.sin(a):.1f}" cy="{cy-r*math.cos(a):.1f}" r="52" fill="none" stroke="#FFD98A" stroke-width="2" opacity=".5"/>')
    o.append('</svg>')
    return "".join(o)

def burn():
    sv = scene(full_tray=False, ghost=False, burn=True)
    pul = P(0, 0, 2.6)
    zoom = (f'<div class="abs" style="left:0;top:0;width:1920px;height:1080px;transform:scale(1.75);transform-origin:{pul[0]:.0f}px {pul[1]+60:.0f}px">{sv}</div>')
    hud = []
    # fire-tier edge glow
    hud.append('<div class="abs" style="left:0;top:0;width:1920px;height:1080px;box-shadow:inset 0 0 140px 30px #FF7A2688"></div>')
    hud.append('<div class="abs" style="left:40px;top:36px;opacity:.55"><div class="L1" style="font-size:26px"><span class="tick"></span>Ship a burn with 3 clean shifts&nbsp;&nbsp;<span style="color:#FFD98A">2 / 3</span></div></div>')
    hud.append(engine_cluster(1340, 24, fuel_k=.4, time="0:06", sub="fuel left", trays=((9, 12), (12, 24), (6, 40)), heat=True))
    # the rev instrument
    hud.append(f'<div class="abs" style="left:680px;top:690px">{dial_svg()}</div>')
    lights = "".join(f'<div style="width:30px;height:30px;border-radius:50%;background:{c};box-shadow:{"0 0 14px "+c if on else "none"};opacity:{1 if on else .25};border:2px solid #111"></div>'
                     for c, on in [("#7FC86A", 1), ("#7FC86A", 1), ("#7FC86A", 1), ("#FFB04A", 1), ("#FFB04A", 0), ("#E8553C", 0), ("#E8553C", 0)])
    hud.append(f'<div class="abs" style="left:0;top:640px;width:1920px;display:flex;justify-content:center;gap:14px">{lights}</div>')
    hud.append('<div class="abs" style="left:0;top:560px;width:1920px;text-align:center;font:700 46px Bahnschrift;color:#FFD98A;text-shadow:0 0 16px #FF7A26,0 3px 0 #7A2E0E">PERFECT</div>')
    # left: ratio + shift log
    tags = "".join(f'<span style="display:inline-block;padding:2px 8px;margin:0 6px 6px 0;font:700 15px Bahnschrift;letter-spacing:1px;border:2px solid {c};color:{c}">{t}</span>'
                   for t, c in [("CLEAN", "#E6DDC8"), ("PERFECT", "#FFD98A"), ("PERFECT", "#FFD98A")])
    hud.append('<div class="abs" style="left:330px;top:780px;width:330px;text-align:right"><div class="lab">Ratio</div>'
               '<div style="font:700 92px Bahnschrift;line-height:1;color:#FFD98A;text-shadow:0 0 18px #FF7A2688,0 3px 4px #000">×2.75</div>'
               f'<div style="margin-top:10px">{tags}</div><div class="lab" style="margin-top:2px">Rhythm 3</div></div>')
    # right: bars if shipped
    hud.append('<div class="abs" style="left:1262px;top:780px;width:330px"><div class="lab">Bars if you ship now</div>'
               '<div style="font:700 92px Bahnschrift;line-height:1;color:#E6DDC8;text-shadow:0 3px 4px #000">18</div>'
               '<div class="L3" style="font-size:18px;margin-top:8px">from 12 ore</div></div>')
    # fuel strip under the dial
    segs = "".join(f'<div style="width:22px;height:14px;background:{"#FF7A26" if i < 9 else "#2A2D33"};border:1px solid #0008"></div>' for i in range(12))
    hud.append(f'<div class="abs" style="left:0;top:1006px;width:1920px;display:flex;justify-content:center;align-items:center;gap:4px"><span class="lab" style="margin-right:12px">Fuel</span>{segs}'
               '<span style="font:600 20px Bahnschrift;margin-left:14px;color:#E6DDC8cc">dry in 6 s</span></div>')
    # keys (first 3 burns only)
    hud.append('<div class="abs" style="left:0;top:1040px;width:1920px;text-align:center;opacity:.85"><span class="key">Q</span><span class="L3" style="margin-right:22px">rev</span>'
               '<span class="key">E</span><span class="L3" style="margin-right:22px">shift</span><span class="key">F</span><span class="L3">hold to ship</span></div>')
    hud += [badge(1, 1060, 560), badge(2, 1000, 640), badge(3, 920, 700), badge(4, 300, 780), badge(5, 1560, 780), badge(6, 680, 1000), badge(7, 1880, 18), badge(8, 50, 220)]
    legend = ('<div class="legend"><div class="title">HUD v1, THE BURN at the Stroke Pulpit: F glides the camera in, the hotbar leaves, one instrument takes the bottom</div>'
              '<div><b>1</b>Shift word (level 2 size, not level 0): CLEAN, PERFECT, SHORT, OVER-REV. 0.6 s, gold ring bursts on the dial.</div>'
              '<div><b>2</b>Shift lights: they fill with the revs and blink in the orange window. Read without looking at numbers.</div>'
              '<div><b>3</b>The rev dial (the same dial as the brass one on the Pulpit). Orange = shift window, gold = perfect, red = melt risk.</div>'
              '<div><b>4</b>Ratio (draft word for "multiplier") pops 1.15x on each push. The shift log and Rhythm (draft for "streak") sit under it.</div>'
              '<div><b>5</b>What you get if you ship now. These two numbers are the only ones to act on.</div>'
              '<div><b>6</b>Fuel as segments + seconds left, and the 3 keys (first 3 burns only).</div>'
              '<div><b>7</b>The engine gauge turns ember and counts fuel down.</div>'
              '<div><b>8</b>Screen edges glow with the fire tier. Cards, combo table and black box move off this screen (see report).</div></div>')
    body = f'<div class="frame">{zoom}{"".join(hud)}</div>{legend}'
    render("HUD v1 burn at the Pulpit", page(body))

if __name__ == "__main__":
    burn()
