import math, random
o=[]; add=o.append
def f(v): return f"{v:.1f}"
W,H=900,480
add(f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif"><rect width="{W}" height="{H}" fill="#FFFFFF"/>')
add('<text x="20" y="28" font-size="15" font-weight="bold" fill="#2C2C2A">Director idea: God Engine spans the map, random crater per seed (to scale, ideation) - Lead, 5 Dec</text>')
s=0.052
seeds=[("Seed A",0,1200,3,"burst on east arm, R 1.2 km"),("Seed B: REJECTED, re-roll",90,1050,7,"burst on north arm, R 1.05 km"),("Seed C",215,1200,11,"burst off-arm (SW), R 1.2 km")]
for i,(name,ang,R,sd,cap) in enumerate(seeds):
    cx=160+i*290; cy=230
    def P(x,y): return (cx+x*s, cy-y*s)
    add(f'<circle cx="{cx}" cy="{cy}" r="{f(2500*s)}" fill="#F7F6F2" stroke="#B4B2A9" stroke-width="6"/>')
    # crater centre: 600 m from Home along angle
    a=math.radians(ang); C=(600*math.cos(a),600*math.sin(a))
    rnd=random.Random(sd); pts=[]
    ph=[rnd.uniform(0,6.28) for _ in range(3)]
    for k in range(72):
        t=k/72*2*math.pi
        r=R*(1+0.06*math.sin(3*t+ph[0])+0.04*math.sin(5*t+ph[1])+0.03*math.sin(8*t+ph[2]))
        pts.append(P(C[0]+r*math.cos(t),C[1]+r*math.sin(t)))
    poly=" ".join(f"{f(x)},{f(y)}" for x,y in pts)
    add(f'<polygon points="{poly}" fill="#EFEDE6" stroke="#BA7517" stroke-width="2"/>')
    # arms full span, 120 m wide
    aw=120*s
    add(f'<rect x="{f(cx-2500*s)}" y="{f(cy-aw/2)}" width="{f(5000*s)}" height="{f(aw)}" fill="none" stroke="#888780" stroke-width="0.7" stroke-dasharray="3 2"/>')
    add(f'<rect x="{f(cx-aw/2)}" y="{f(cy-2500*s)}" width="{f(aw)}" height="{f(5000*s)}" fill="none" stroke="#888780" stroke-width="0.7" stroke-dasharray="3 2"/>')
    hs=220*s
    for d in (600,1100,1600,2100):
        for (x,y) in ((d,0),(-d,0),(0,d),(0,-d)):
            p=P(x,y); add(f'<rect x="{f(p[0]-hs/2)}" y="{f(p[1]-hs/2)}" width="{f(hs)}" height="{f(hs)}" fill="#D3D1C7" stroke="#5F5E5A" stroke-width="0.5"/>')
    # rule circles
    add(f'<circle cx="{cx}" cy="{cy}" r="{f(450*s)}" fill="none" stroke="#E24B4A" stroke-width="0.9" stroke-dasharray="3 2"/>')
    add(f'<circle cx="{cx}" cy="{cy}" r="{f(2000*s)}" fill="none" stroke="#E24B4A" stroke-width="0.9" stroke-dasharray="3 2"/>')
    b=P(*C); add(f'<circle cx="{f(b[0])}" cy="{f(b[1])}" r="{f(110*s)}" fill="#F0997B" stroke="#993C1D" stroke-width="0.8"/>')
    cs=147*s; add(f'<rect x="{f(cx-cs/2)}" y="{f(cy-cs/2)}" width="{f(cs)}" height="{f(cs)}" fill="#EF9F27" stroke="#854F0B" stroke-width="0.8"/>')
    near=min(math.hypot(*( (P(0,0)[0]-x)/s, (P(0,0)[1]-y)/s)) for x,y in pts)
    add(f'<text x="{cx}" y="{cy+2500*s+24}" font-size="13" font-weight="bold" fill="#2C2C2A" text-anchor="middle">{name}</text>')
    add(f'<text x="{cx}" y="{cy+2500*s+40}" font-size="11" fill="#5F5E5A" text-anchor="middle">{cap}; near rim {near:.0f} m</text>')
ly=432
items=[("#EF9F27","box","Grand Engine (0,0) on the hub"),("#D3D1C7","box","Cylinder heads ~220 m wide (600 m, then every 500 m)"),("#BA7517","line","Crater rim (random per seed)"),("#F0997B","box","Burst point"),("#E24B4A","dash","Rules: rim never inside 450 m / never past 2 km")]
x=20
for c,k,t in items:
    if k=="box": add(f'<rect x="{x}" y="{ly-6}" width="12" height="12" fill="{c}"/>')
    elif k=="line": add(f'<line x1="{x}" y1="{ly}" x2="{x+14}" y2="{ly}" stroke="{c}" stroke-width="2"/>')
    else: add(f'<line x1="{x}" y1="{ly}" x2="{x+14}" y2="{ly}" stroke="{c}" stroke-width="1.2" stroke-dasharray="3 2"/>')
    add(f'<text x="{x+20}" y="{ly+4}" font-size="11" fill="#2C2C2A">{t}</text>'); x+=20+len(t)*6.1+18
    if x>560: x=20; ly+=18
add(f'<text x="20" y="466" font-size="11" fill="#5F5E5A">World = circle R 2.5 km round the Grand Engine. Arms span 5 km, edge to edge, ends lost in the Cold Smoke.</text>')
add('</svg>')
open("reports/explore/Lead - World seeds idea v01.svg","w",encoding="utf-8").write("\n".join(o))
