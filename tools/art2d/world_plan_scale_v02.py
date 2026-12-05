import math
s=0.104; Hx=290-825*s; Hy=330
def P(x,y): return (Hx+x*s, Hy-y*s)
C=(825,0); Rc=1500; Rw=2500
def pc(r,a,c=C): a=math.radians(a); return P(c[0]+r*math.cos(a), c[1]+r*math.sin(a))
o=[]
def add(t): o.append(t)
def f(v): return f"{v:.1f}"
W=P(*C)
add('<svg xmlns="http://www.w3.org/2000/svg" width="1800" height="1440" viewBox="0 0 900 720" font-family="Arial, Helvetica, sans-serif">')
add('<defs><clipPath id="ib"><rect x="590" y="55" width="290" height="280"/></clipPath>')
for n,c in (("aC","#D85A30"),("aT","#1D9E75"),("aR","#E24B4A")):
    add(f'<marker id="{n}" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6" markerHeight="6" orient="auto"><path d="M2 1L8 5L2 9" fill="none" stroke="{c}" stroke-width="1.5"/></marker>')
add('</defs><rect width="900" height="720" fill="#FFFFFF"/>')
add('<text x="20" y="30" font-size="15" font-weight="bold" fill="#2C2C2A">World plan C, to scale: Grand Engine at (0,0) (ideation, not locked) - Lead, 5 Dec</text>')
# world + band
add(f'<circle cx="{f(W[0])}" cy="{f(W[1])}" r="{f(Rw*s)}" fill="#F7F6F2" stroke="#B4B2A9" stroke-width="8"/>')
add(f'<circle cx="{f(W[0])}" cy="{f(W[1])}" r="{f(Rc*s)}" fill="#EFEDE6"/>')
add(f'<circle cx="{f(W[0])}" cy="{f(W[1])}" r="{f(350*s)}" fill="#FAECE7" stroke="#F0997B" stroke-width="0.6"/>')
# outskirts edge
add(f'<circle cx="{f(Hx)}" cy="{f(Hy)}" r="{f(600*s)}" fill="none" stroke="#888780" stroke-width="0.8" stroke-dasharray="2 3"/>')
# forest band
add(f'<circle cx="{f(Hx)}" cy="{f(Hy)}" r="{f(225*s)}" fill="none" stroke="#97C459" stroke-width="{f(150*s)}" opacity="0.8"/>')
# rivers
for a in (30,-40,110,-120):
    p1=pc(Rc,a); p2=pc(360,a)
    add(f'<line x1="{f(p1[0])}" y1="{f(p1[1])}" x2="{f(p2[0])}" y2="{f(p2[1])}" stroke="#378ADD" stroke-width="2" stroke-linecap="round"/>')
# trail
t1=pc(1800,100); t2=pc(1800,255)
add(f'<path d="M{f(t1[0])} {f(t1[1])} A{f(1800*s)} {f(1800*s)} 0 0 0 {f(t2[0])} {f(t2[1])}" fill="none" stroke="#888780" stroke-width="1.5" stroke-dasharray="3 4"/>')
# arms
aw=60*s
add(f'<rect x="{f(Hx-825*s)}" y="{f(Hy-aw/2)}" width="{f(1650*s)}" height="{f(aw)}" fill="none" stroke="#888780" stroke-width="0.8" stroke-dasharray="3 2"/>')
add(f'<rect x="{f(Hx-aw/2)}" y="{f(Hy-825*s)}" width="{f(aw)}" height="{f(1650*s)}" fill="none" stroke="#888780" stroke-width="0.8" stroke-dasharray="3 2"/>')
add(f'<rect x="{f(Hx-aw/2)}" y="{f(Hy+75*s)}" width="{f(aw)}" height="{f(750*s)}" fill="#9FE1CB" stroke="#0F6E56" stroke-width="0.5"/>')
add(f'<rect x="{f(Hx-825*s)}" y="{f(Hy-aw/2)}" width="{f(750*s)}" height="{f(aw)}" fill="#CECBF6" stroke="#534AB7" stroke-width="0.5"/>')
# rim
add(f'<circle cx="{f(W[0])}" cy="{f(W[1])}" r="{f(Rc*s)}" fill="none" stroke="#BA7517" stroke-width="2.5"/>')
# heads, towers
g=[]
hs=50*s
for d in (165,330,495,660):
    for (x,y) in ((d,0),(-d,0),(0,d),(0,-d)):
        p=P(x,y); g.append(f'<rect x="{f(p[0]-hs/2)}" y="{f(p[1]-hs/2)}" width="{f(hs)}" height="{f(hs)}"/>')
for (x,y) in ((-825,0),(0,825),(0,-825)):
    p=P(x,y); g.append(f'<circle cx="{f(p[0])}" cy="{f(p[1])}" r="{f(45*s)}"/>')
for a in (40,48):
    p=pc(Rc,a); g.append(f'<polygon points="{f(p[0]-5)},{f(p[1]+4)} {f(p[0])},{f(p[1]-6)} {f(p[0]+5)},{f(p[1]+4)}"/>')
g.append('<ellipse cx="62" cy="96" rx="20" ry="8"/><ellipse cx="535" cy="600" rx="20" ry="8"/>')
add('<g fill="#D3D1C7" stroke="#5F5E5A" stroke-width="0.5">'+"".join(g)+'</g>')
add(f'<circle cx="{f(W[0])}" cy="{f(W[1])}" r="{f(80*s)}" fill="#F0997B" stroke="#993C1D" stroke-width="1"/>')
# home: court 147 m
cs=147*s
add(f'<rect x="{f(Hx-cs/2)}" y="{f(Hy-cs/2)}" width="{f(cs)}" height="{f(cs)}" fill="#EF9F27" stroke="#854F0B" stroke-width="0.8"/>')
# camps
add('<g fill="#5DCAA5" stroke="#0F6E56" stroke-width="0.5">'+"".join(f'<circle cx="{f(pc(2100,a)[0])}" cy="{f(pc(2100,a)[1])}" r="5"/>' for a in (145,215,20,290))+'</g>')
# arrows
a1=pc(1800,172); a2=pc(1505,172)
add(f'<line x1="{f(a1[0])}" y1="{f(a1[1])}" x2="{f(a2[0]-1)}" y2="{f(a2[1])}" stroke="#D85A30" stroke-width="1.5" marker-end="url(#aC)"/>')
b1=pc(1495,186); b2=pc(1760,186)
add(f'<line x1="{f(b1[0])}" y1="{f(b1[1])}" x2="{f(b2[0])}" y2="{f(b2[1])}" stroke="#1D9E75" stroke-width="1.5" marker-end="url(#aT)"/>')
r1=pc(2440,8); r2=pc(400,4)
add(f'<line x1="{f(r1[0])}" y1="{f(r1[1])}" x2="{f(r2[0])}" y2="{f(r2[1])}" stroke="#E24B4A" stroke-width="1.5" stroke-dasharray="5 4" marker-end="url(#aR)"/>')
def mk(n,x,y): return f'<circle cx="{f(x)}" cy="{f(y)}" r="8.5" fill="#FFFFFF" stroke="#5F5E5A" stroke-width="0.6"/><text x="{f(x)}" y="{f(y)}" font-size="10.5" fill="#2C2C2A" text-anchor="middle" dominant-baseline="central">{n}</text>'
M=[(1,P(260,260)),(2,pc(1590,62)),(3,pc(2500,95)),(4,P(200,700)),(5,pc(230,90)),(6,P(-250,250)),(7,P(-430,-430)),(8,pc(1650,163)),(9,P(200,-640)),(10,P(-450,-200)),(11,pc(1000,22)),(12,pc(1650,44)),(13,pc(2200,228)),(14,pc(2150,-6)),(15,(92,90))]
add("".join(mk(n,*p) for n,p in M))
# scale bar
add('<line x1="40" y1="628" x2="144" y2="628" stroke="#2C2C2A" stroke-width="2"/><line x1="40" y1="623" x2="40" y2="633" stroke="#2C2C2A"/><line x1="92" y1="625" x2="92" y2="631" stroke="#2C2C2A"/><line x1="144" y1="623" x2="144" y2="633" stroke="#2C2C2A"/>')
add('<text x="40" y="648" font-size="11" fill="#2C2C2A">0</text><text x="86" y="648" font-size="11" fill="#2C2C2A">500</text><text x="138" y="648" font-size="11" fill="#2C2C2A">1 km</text>')
for i,tx in enumerate(["Crater R 1.5 km, centre 825 m east of Home (0.55 R).","Cold Smoke R 2.5 km, same centre (Coder's circle test).","Home to west rim 675 m, to east rim 2.3 km.","Farthest point 3.3 km from Home (floats OK). World 5 km across."]):
    add(f'<text x="170" y="{626+i*15}" font-size="11" fill="#5F5E5A">{tx}</text>')
# inset
ix,iy,k=735,195,0.85
def Q(x,y): return (ix+x*k, iy-y*k)
add('<text x="590" y="48" font-size="12" font-weight="bold" fill="#2C2C2A">Home close-up, to scale (340 m across)</text>')
add('<rect x="590" y="55" width="290" height="280" fill="#EFEDE6" stroke="#5F5E5A" stroke-width="0.6"/>')
add('<g clip-path="url(#ib)">')
add(f'<rect x="590" y="{f(iy-30*k)}" width="290" height="{f(60*k)}" fill="#E4E2DA"/><rect x="{f(ix-30*k)}" y="55" width="{f(60*k)}" height="280" fill="#E4E2DA"/>')
add(f'<rect x="{f(ix-30*k)}" y="{f(iy+75*k)}" width="{f(60*k)}" height="200" fill="#E1F5EE"/>')
add(f'<circle cx="{ix}" cy="{iy}" r="{f(225*k)}" fill="none" stroke="#97C459" stroke-width="{f(150*k)}" opacity="0.8"/>')
for r in (40,60,85): add(f'<circle cx="{ix}" cy="{iy}" r="{f(r*k)}" fill="none" stroke="#888780" stroke-width="0.8" stroke-dasharray="1.5 2.5"/>')
for r in (50,110): add(f'<circle cx="{ix}" cy="{iy}" r="{f(r*k)}" fill="none" stroke="#EF9F27" stroke-width="1.2" stroke-dasharray="5 3"/>')
h=73.5; gg=12.5; segs=[]
for sgn in (1,-1):
    segs+= [((-h,sgn*h),(-gg,sgn*h)),((gg,sgn*h),(h,sgn*h)),((sgn*h,-h),(sgn*h,-gg)),((sgn*h,gg),(sgn*h,h))]
for (a,b) in segs:
    p1=Q(*a); p2=Q(*b); add(f'<line x1="{f(p1[0])}" y1="{f(p1[1])}" x2="{f(p2[0])}" y2="{f(p2[1])}" stroke="#444441" stroke-width="2"/>')
e=24.5; p=Q(-e,e)
add(f'<rect x="{f(p[0])}" y="{f(p[1])}" width="{f(2*e*k)}" height="{f(2*e*k)}" fill="#EF9F27" stroke="#854F0B" stroke-width="1"/>')
p=Q(-e,-e); add(f'<line x1="{f(p[0])}" y1="{f(p[1])}" x2="{f(p[0]+2*e*k)}" y2="{f(p[1])}" stroke="#0F6E56" stroke-width="3"/>')
add('</g>')
keys=[('#444441','solid','Gasket wall 147 m, 25 m gates'),('#EF9F27','box','Grand Engine 49 m (south face open)'),('#EF9F27','dash','Heat R 50 m (stage 0) to R 110 m'),('#888780','dot','Ore rings 0 / 1 / 2 (~40 / 60 / 85 m)'),('#97C459','band','Forest band 150-300 m'),('#D3D1C7','band','Buried God Engine arms, 60 m wide')]
for i,(c,kind,t) in enumerate(keys):
    y=352+i*16
    if kind=='box': add(f'<rect x="592" y="{y-5}" width="18" height="10" fill="{c}"/>')
    elif kind=='band': add(f'<rect x="592" y="{y-4}" width="18" height="8" fill="{c}"/>')
    else:
        da={"dash":' stroke-dasharray="4 2"',"dot":' stroke-dasharray="1.5 2"'}.get(kind,"")
        add(f'<line x1="592" y1="{y}" x2="610" y2="{y}" stroke="{c}" stroke-width="2"{da}/>')
    add(f'<text x="618" y="{y}" font-size="11" fill="#2C2C2A" dominant-baseline="central">{t}</text>')
add('<text x="590" y="461" font-size="12" font-weight="bold" fill="#2C2C2A">Map key</text>')
L=["Grand Engine at (0,0) on the God Engine hub","Crater rim (the barrier?), R 1.5 km","Cold Smoke edge, R 2.5 km","God Engine arm 825 m, 4 cylinder heads","Burst cylinder = the Deep (crater centre)","Forest hides the pyramid","Outskirts to ~600 m, the Wilds beyond","West rim 675 m: fall in, climb out","Side 1: south arm","Side 2: west arm, the Drive End","Frozen coolant rivers to the Deep","Facing temples on the rim","Nomad trail + Side 3 camps (uncle, Side 4)","Raids from the east, out of the Deep","Far God Engines (R1) past the smoke"]
for i,t in enumerate(L):
    y=478+i*15.5
    add(mk(i+1,598,y)); add(f'<text x="612" y="{y}" font-size="11" fill="#2C2C2A" dominant-baseline="central">{t}</text>')
add('</svg>')
open(r"D:/Game Dev/Dopamine Factory/reports/explore/Lead - World plan C to scale v02.svg","w",encoding="utf-8").write("\n".join(o))
