"""python picture.py <out.json from bodies.py> <out.html>"""
import sys,json,os,math,random
sys.dont_write_bytecode=True; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from bodies import RAIDS,ceiling,many
J=json.load(open(sys.argv[1])); o=[]; TX="#b9c5cc"; WH="#fff"; BG="#1d2429"; GO="#8fd694"; MID="#ffd27a"; BAD="#ff8d7a"; SM="#9fb4c0"; BI="#5f8fb0"; CH="#ff9d4a"
def R(x,y,w,h,f,s="none",e=""): o.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{max(0,w):.1f}" height="{h:.1f}" fill="{f}" stroke="{s}" {e}/>')
def T(x,y,t,c=TX,z=16,a="start",b=400): o.append(f'<text x="{x:.1f}" y="{y:.1f}" fill="{c}" font-size="{z}" text-anchor="{a}" font-weight="{b}">{t}</text>')
def L(x,y,a,b,c,w=2,d=""): o.append(f'<line x1="{x:.1f}" y1="{y:.1f}" x2="{a:.1f}" y2="{b:.1f}" stroke="{c}" stroke-width="{w}" stroke-dasharray="{d}"/>')
def PL(p,c,w=3,d=""): o.append('<polyline points="'+" ".join(f"{x:.1f},{y:.1f}" for x,y in p)+f'" fill="none" stroke="{c}" stroke-width="{w}" stroke-dasharray="{d}"/>')
def P(x,y,w,h,t): R(x,y,w,h,BG,"#33404a",'rx="8"'); T(x+16,y+30,t,WH,20,b=600)
T(25,40,"SYS-BODIES-1: how many bodies lie on the ground. All numbers are stand-ins and counted, nothing was run in the game",WH,24,b=600)
# 1 a minute
P(25,62,600,450,"1. Bodies a minute, by level")
x0=130;k=3.35
for i,p in enumerate(J["per"]):
    y=116+i*66; T(41,y+22,"Level %d"%p["level"],WH,17,b=600); a=x0
    for v,c in ((p["s"],SM),(p["b"],BI),(p["c1"],CH)): R(a,y,v*k,20,c); a+=v*k
    T(a+8,y+16,"%.0f sent"%p["all"],WH,16,b=600); R(x0,y+25,p["k25"]*k,12,GO); T(x0+p["k25"]*k+8,y+36,"%.0f killed"%p["k25"],GO,15)
for i,(c,t) in enumerate(((SM,"small"),(BI,"big, one in six"),(CH,"charger"),(GO,"killed by one person who hits 1 shot in 4"))): X=(41,115,255,41)[i]; Y=(462,462,462,490)[i]; R(X,Y-11,13,13,c); T(X+19,Y,t,TX,15)
# 2 one raid
P(645,62,600,450,"2. What one raid leaves (bodies)")
rows=[("Short, found while exploring, 1 min","short","h25b"),("Siege, tier 1, 2 min 10","siege1","h25b"),("Siege, tier 2, 2 min 10","siege2","h25b"),("Running daughter, 3 min, 7 magazines","daughter","h25g"),("Long stand, 10 min, 17 magazines","long","h25b")]
for i,(n,key,h) in enumerate(rows):
    y=112+i*70; r=J["raids"][key]; a,b,c=r[h]["n"],r[h.replace("25","50")]["n"],r["ceil"]["n"]; m=.42; T(661,y+8,n,WH,16); R(661,y+16,min(c,1060)*m,12,"#46525b"); R(661,y+16,b*m,12,MID); R(661,y+16,a*m,12,GO); T(1229,y+8,(f"{a:.0f} to {b:.0f}" if b-a>1 else f"{a:.0f}")+f", at most {c}",WH,16,"end",600)
for i,(c,t) in enumerate(((GO,"hits 1 in 4"),(MID,"hits 1 in 2"),("#46525b","every machine sent dies (turrets, co-op)"))): X=(661,775,889)[i]; R(X,479,13,13,c); T(X+19,490,t,TX,15)
# 3 breaks
P(1265,62,610,450,"3. One raid that does not end: when it is too many"); X0,Y0,W,H=1330,455,520,325; tx=lambda s:X0+s/1440*W; ty=lambda w:Y0-w/1000*H
for m in range(0,25,4): L(tx(m*60),Y0,tx(m*60),Y0+5,TX,1); T(tx(m*60),Y0+22,str(m),TX,14,"middle")
T(X0+W,Y0+42,"minutes of raid",TX,15,"end"); L(X0,Y0,X0+W,Y0,"#7a8790",1)
for v,t in ((800,"800, grey boxes"),(400,"400, final models")): L(X0,ty(v),X0+W,ty(v),BAD,2,"7 6"); T(X0-6,ty(v)+5,str(v),BAD,15,"end",600); T(X0+4,ty(v)-7,t.split(", ")[1],BAD,14)
_,s,r,_,ring,core=RAIDS["siege1"]; _,ln=ceiling(s,r,1440,ring); p=[(tx(t),ty(w)) for t,w,_ in ln if w<=1000]; PL(p,"#dfe6ea"); T(p[-1][0]-6,p[-1][1]+10,"all that are sent","#dfe6ea",15,"end")
for h,c,t in ((.5,MID,"1 in 2"),(.25,GO,"1 in 4")):
    q=many(h,"siege1",secs=1440,n=3)["line"]; p=[(tx(i*10),ty(w)) for i,w in enumerate(q) if w<=1000]; PL(p,c); T(*( (p[-1][0]-8,p[-1][1]+44) if h==.25 else (p[int(len(p)*.8)][0]-12,p[int(len(p)*.8)][1]-14)),t,c,15,"end",600)
T(1345,490,"Counted in small machines. Rounds are without end here.",TX,14)
# 4 between two visits
P(25,530,910,480,"4. Between two visits of the hauler (30 minutes)")
sx=lambda w:475+w*.285
for i,(n,q) in enumerate(J["day"]):
    y=580+i*46; T(41,y+14,n[0].upper()+n[1:],WH,15.5)
    if len(q)>2: R(475,y,sx(q[2][1])-475,18,"#46525b")
    R(475,y,sx(q[1][1])-475,18,MID); R(475,y,sx(q[0][1])-475,18,GO); 
    T(465,y+14,f"{q[0][1]:.0f} / {q[1][1]:.0f}"+(f" / {q[2][1]:.0f}" if len(q)>2 else ""),WH,14,"end")
for v in (400,800): L(sx(v),570,sx(v),950,BAD,2,"7 6"); T(sx(v),966,str(v),BAD,15,"middle",600)
T(41,966,"Counted in small machines: a big one and a charger are 2",TX,14.5); T(700,992,"1 in 4 / 1 in 2 / all sent",WH,14.5); T(41,992,"Three sieges lie at three places. They count together only if all three are inside 200 m.",TX,14.5)
# 5 nights
P(955,530,430,480,"5. One place, day after day"); X0,Y0,W,H=1010,900,350,300; tx=lambda d:X0+(d-1)/19*W; ty=lambda b:Y0-min(b,800)/800*H
L(X0,Y0,X0+W,Y0,"#7a8790",1); [T(tx(d),Y0+20,str(d),TX,14,"middle") for d in (1,5,10,15,20)]; T(X0+W,Y0+40,"day",TX,14,"end")
for v,t in ((686,"686"),(343,"343")): L(X0,ty(v),X0+W,ty(v),BAD,2,"7 6"); T(X0-5,ty(v)+5,t,BAD,14,"end",600)
for d,c in (("90",GO),("160",GO),("200",MID),("250",BAD)):
    p=[(tx(i+1),ty(b)) for i,b in enumerate(J["nights"][d][2][:20]) if b<=800]; PL(p,c); T(p[-1][0]-4,p[-1][1]+(20 if c==GO else -8 if d=="250" else 95),d+" a day",c,15,"end" if d!="200" else "middle",600)
T(971,960,"The hauler takes 160 a night, from one place.",WH,15.5); T(971,984,"More than that a day, and the pile grows.",WH,15.5)
# 6 options
P(1405,530,470,480,"6. If it is too many, least harm first")
for i,(a,b,c) in enumerate((("1. Far bodies cheap or not drawn","No rule changes. My pick",GO),("2. The hauler takes more","Less time to fetch loot. My pick, second",GO),("3. Merge only looted bodies","Nobody loots them again. Not measured",MID),("4. Merge whole heaps","A hitch each time he loots one, much memory",MID),("5. Looted bodies sink","Bends the rule that bodies stay",BAD),("Oldest first","Saves fresh loot, takes away no body more",TX))):
    y=592+i*68; R(1421,y-15,5,44,c); T(1436,y,a,WH,17,b=600); T(1436,y+22,b,"#dfe6ea",15)
open(sys.argv[2],"w",encoding="utf-8").write('<html><body style="margin:0;background:#12171b"><svg xmlns="http://www.w3.org/2000/svg" width="1900" height="1034" font-family="Segoe UI">'+"".join(o)+'</svg></body></html>')
