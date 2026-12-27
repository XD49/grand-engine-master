import sys; sys.dont_write_bytecode=True
import math
from sums import *
R,O,B,GN,GR,TX="#ff8a7a","#ff9a3c","#8ec5ff","#8fd694","#8b98a1","#dfe6ea"
s=[]
T=lambda x,y,t,c=TX,z=18,w=400,a="start":s.append(f'<text x="{x:.1f}" y="{y:.1f}" fill="{c}" font-size="{z}" font-weight="{w}" text-anchor="{a}">{t}</text>')
P=lambda x,y,w,h,t:(s.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="10" fill="#1d252b"/>'),T(x+20,y+36,t,"#fff",22,700))
L=lambda p,c,w=4,e="":s.append(f'<polyline fill="none" stroke="{c}" stroke-width="{w}" {e} points="'+" ".join(f"{a:.1f},{b:.1f}" for a,b in p)+'"/>')
T(30,48,"SYS-TUMBLE-1: a drop hurts by its height, a tumble hurts by his speed. Sums, nothing was run","#fff",28,700)
# 1 the mountain
P(30,75,1840,430,"1. One mountain, many slopes. The colour is his speed, and the highest speed is what he pays")
def col(v): u=min(1,max(0,(v-5.4)/7)); return f"rgb({int(143+112*u)},{int(214-100*u)},{int(148-60*u)})"
parts=[(60,6),(45,10),(55,5)]; best,t,tr=run(parts)
z0=0; segs=[]
for deg,h in parts: segs.append((deg,h,z0,z0+h)); z0+=h
def at(z):
    for n,(d,h,a,b) in enumerate(segs):
        if z<=b+1e-6: return pts[n][0]+(z-a)*k/math.tan(math.radians(d)),pts[n][1]+(z-a)*k
    return pts[-1]
base=490; sc=(base-150)/(4+21); k=sc; x,y=250.,150+4*k
pts=[(x,y)]
for deg,h in parts: pts.append((pts[-1][0]+h*k/math.tan(math.radians(deg)),pts[-1][1]+h*k))
s.append(f'<polygon fill="#59656d" points="50,150 {x},150 {x},{y:.1f} '+" ".join(f"{a:.1f},{b:.1f}" for a,b in pts[1:])+f' 760,{pts[-1][1]:.1f} 760,{base+5} 50,{base+5}"/>')
L([(50,150),(x,150)],"#e8eef0",6); L([(x+9,152),(x+9,y-4)],R,5,'stroke-dasharray="8 6"')
q=[(z,v) for n,(z,v) in enumerate(tr) if n%25==0]
for (a,v),(b,_) in zip(q,q[1:]): p1,p2=at(a),at(b); L([(p1[0]+7,p1[1]-5),(p2[0]+7,p2[1]-5)],col(v),9)
L([pts[-1],(760,pts[-1][1])],"#e8eef0",6)
T(x+22,168,"Drops 4 m: costs 30",R,19,700)
vz=lambda z0:min(tr,key=lambda r:abs(r[0]-z0))[1]
for zz,txt in ((3,"60 degrees: fast"),(11,"45 degrees: he slows down to 8.8 m/s"),(18.5,"55 degrees: fast again")):
    a,b=at(zz); T(a+34,b,txt,TX,18)
T(at(20.9)[0]+34,at(20.9)[1]-6,f"Highest, {best:.1f} m/s: costs {tumble(best):.0f}",O,19,700)
T(790,150,"The two things he pays","#fff",21,700)
T(790,184,"A drop",R,20,700); T(960,184,"by its height, as today. 2 m takes 10, 6 m takes 50, 11 m kills.")
T(790,214,"A tumble",O,20,700); T(960,214,"by his highest speed down the slope. Paid once, when he stops.")
T(790,244,f"This picture",GR,20,700); T(960,244,f"30 for the drop and {tumble(best):.0f} for the tumble: {30+tumble(best):.0f} of his 100.")
T(790,292,"His highest speed","#fff",19,700); T(790,322,"Health lost","#fff",19,700)
for i,v in enumerate((5,6,7,8,10,12,14.7)): T(1010+i*110,292,f"{v} m/s",TX,18,400,"middle"); T(1010+i*110,322,"dead" if v>14.6 else f"{tumble(v):.0f}",R if v>14.6 else O,20,700,"middle")
T(790,370,"Loose snow over 0.3 m halves both. Deep water at the end: the tumble costs nothing.")
T(790,398,"Under 42 degrees he can walk, so no tumble starts.")
T(790,440,"The game cannot do this yet: today he gains speed the same way on every slope, up to 8 m/s.",R,18,600)
T(790,468,"The slope must set his speed first. That also changes how the tumble looks.",R,18)
# 2 chart
P(30,525,900,470,"2. What a tumble costs by height lost, hard snow")
X=lambda h:95+h*49; Y=lambda v:925-v*3.3
for v in (0,25,50,75,100): L([(95,Y(v)),(840,Y(v))],R if v==100 else "#36424a",2 if v==100 else 1); T(85,Y(v)+6,v,a="end")
T(105,Y(100)+22,"dead from full health",R,16)
for h in (0,2,4,6,8,11,15): T(X(h),950,h,a="middle")
T(840,978,"metres of height lost",GR,16,a="end")
s.append(f'<rect x="{X(6)-22}" y="{Y(35)}" width="44" height="{Y(25)-Y(35)}" fill="none" stroke="#fff" stroke-width="2"/>'); T(X(6)-30,Y(35)-8,"25 to 35, his pick","#fff",16,600,"end")
H=[i/10 for i in range(0,152)]
L([(X(h),Y(fall(h))) for h in H if h>=1.5 and fall(h)<=104],R,3,'stroke-dasharray="8 6"'); T(X(10.0)-12,Y(88),"a straight drop",R,17,600,"end")
for d,c in ((60,O),(50,"#ffcf6b"),(42,GN)): L([(X(h),Y(hurt(d,h))) for h in H],c); T(X(15.2)+6,Y(hurt(d,15))+6,f"{d} deg",c,17,700)
# 3 slope table
P(950,525,920,215,"3. The slope sets his speed (stand-ins)")
for i,t in enumerate(("Slope","He gains, each second","The most he reaches","The most it costs")): T((970,1100,1340,1590)[i],595,t,GR,17)
for j,d in enumerate((42,50,60,75)):
    m=tumble(top(d))
    for i,t in enumerate((f"{d} degrees",f"{gain(d):.1f} m/s",f"{top(d):.1f} m/s","dead" if m>=100 else f"{m:.0f}")): T((970,1100,1340,1590)[i],626+j*29,t,R if t=="dead" else TX,18)
P(950,760,920,235,"4. A drop onto a slope can kill him")
for j,(f,d,h) in enumerate(((4,45,6),(6,50,8),(6,60,8),(8,60,11))):
    a,b=fall(f),hurt(d,h); yy=824+j*40; T(970,yy,f"Drops {f} m, then {h} m down {d} degrees")
    s.append(f'<rect x="1370" y="{yy-18}" width="{a*2.7:.0f}" height="24" fill="{R}"/><rect x="{1370+a*2.7:.0f}" y="{yy-18}" width="{b*2.7:.0f}" height="24" fill="{O}"/>'); T((1650 if a+b==0 else 1370+(a+b)*2.7+10) if not 88<a+b<100 else 1652,yy,"dead" if a+b>=100 else f"{a+b:.0f}",R if a+b>=100 else "#fff",18,700)
L([(1640,800),(1640,955)],"#fff",2,'stroke-dasharray="5 5"'); T(1370,980,"drop",R,16,700); T(1420,980,"tumble",O,16,700); T(1640,980,"100 health","#fff",16,400,"middle")
open(sys.argv[1],"w",encoding="utf-8").write('<meta charset="utf-8"><body style="margin:0;background:#12181c"><svg width="1900" height="1020" font-family="Segoe UI,Arial">'+"".join(s)+"</svg>")
