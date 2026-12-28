import sys; sys.dont_write_bytecode=True
from sums import *
X=lambda h:110+h*37; Y=lambda v:640-v*4.6
def path(f,c,d=""):
    p=[(X(i/20),Y(f(i/20))) for i in range(0,421) if f(i/20)<=112]; return f'<polyline fill="none" stroke="{c}" stroke-width="4" {d} points="'+" ".join(f"{a:.1f},{b:.1f}" for a,b in p)+'"/>'
T=lambda x,y,s,c="#dfe6ea",z=19,w=400,a="start":f'<text x="{x}" y="{y}" fill="{c}" font-size="{z}" font-weight="{w}" text-anchor="{a}">{s}</text>'
R,O,B,G,GR="#ff8a7a","#ffcf6b","#8ec5ff","#8fd694","#8b98a1"
s=[T(40,48,"SYS-TUMBLE-1: what a tumble down a slope costs. Counted from the code, nothing was run",z=27,w=700),
 '<rect x="30" y="75" width="900" height="680" rx="10" fill="#1d252b"/>',T(50,112,"Health lost by height lost on the slope",z=22,w=700)]
for v in (0,25,50,75,100): s.append(f'<line x1="110" x2="890" y1="{Y(v)}" y2="{Y(v)}" stroke="{R if v==100 else "#36424a"}" stroke-width="{2 if v==100 else 1}"/>'+T(98,Y(v)+6,v,a="end"))
s.append(T(116,Y(100)-10,"dead from full health",R,17))
for h in (0,5,10,15,20): s.append(T(X(h),668,h,a="middle"))
s.append(T(890,694,"metres of height lost",GR,17,a="end"))
s+= [path(lambda h:0 if h<=20.6 else 999,GR),path(fall,R),path(lambda h:fall(h,1),R,'stroke-dasharray="9 7"'),path(lambda h:soft_slope(h,60),O),path(lambda h:soft_slope(h,50),B)]
for i,(c,t,d) in enumerate(((R,"2. Full fall rule, hard snow",""),(R,"2. The same, loose snow over 0.3 m",'stroke-dasharray="9 7"'),(O,"3. Softer rule, slope of 60 degrees",""),(B,"3. Softer rule, slope of 50 degrees",""),(GR,"1. The world today",""))):
    x,y=(60+(i%3)*285,718+(i//3)*24); s.append(f'<line x1="{x}" x2="{x+34}" y1="{y-6}" y2="{y-6}" stroke="{c}" stroke-width="4" {d}/>'+T(x+42,y,t,z=15))
s.append('<rect x="950" y="75" width="920" height="400" rx="10" fill="#1d252b"/>'+T(970,112,"The four ways",z=22,w=700))
for i,(c,a,b,d) in enumerate(((GR,"1. No cost, as now","Never kills","Goes against what he agreed on 23 December"),(R,"2. The full fall rule (my pick)","Kills from 11 m, or 21 m in loose snow","Fits his yes of 23 December. The playground has it"),(O,"3. Softer on gentler slopes","Kills from 15 m at 60 degrees, 21 m at 50","Fits his yes too. A second rule to learn"),(B,"4. Warmth in place of health","Never kills by itself, only the cold after it","By day at a fire it costs almost nothing"))):
    y=150+i*82; s.append(f'<rect x="970" y="{y-22}" width="6" height="68" fill="{c}"/>'+T(990,y,a,z=20,w=700)+T(990,y+25,b,z=17)+T(990,y+47,d,"#aab6bd",16))
s.append('<rect x="950" y="495" width="920" height="260" rx="10" fill="#1d252b"/>'+T(970,530,"Coder 6's hang places, seed 1 (draft): what he would lose",z=22,w=700))
for x,t in ((970,"Place"),(1180,"Way down"),(1440,"Today"),(1545,"Way 2"),(1660,"Way 3"),(1770,"Way 4")): s.append(T(x,564,t,GR,16))
for i,r in enumerate((("(20.2, -229.0)","tumble, 6 m, a guess","0","26 to 54","19 to 39","warmth"),("(20.2, -229.0)","free fall, 6.2 to 6.4 m","26 to 54","same","same","same"),("(134.8, -78.2)","tumble, 0.7 m","0","0","0","0"),("(19.9, -214.0)","free fall, 11.5 to 11.9 m","105 to 109","same","same","same"),("(20.1, -163.9)","free fall, 10.2 to 10.5 m","92 to 95","same","same","same"))):
    for x,t in zip((970,1180,1440,1545,1660,1770),r): s.append(T(x,596+i*29,t,R if t.startswith("10") else "#dfe6ea",17))
s.append(T(970,742,"The free falls come from left Ctrl. They cost health already, and one place kills from full health.",R,16))
open(sys.argv[1],"w",encoding="utf-8").write('<meta charset="utf-8"><body style="margin:0;background:#12181c"><svg width="1900" height="785" font-family="Segoe UI,Arial">'+"".join(s)+"</svg>")
