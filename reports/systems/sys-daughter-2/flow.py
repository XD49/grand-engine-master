# Draws SYS-DAUGHTER-2_flow as an svg page; Edge turns it into png. python -B flow.py <out.html>
import sys
T=lambda x,y,s,c="#dfe5e8",z=17,a="start",w=400:f'<text x="{x}" y="{y}" fill="{c}" font-size="{z}" text-anchor="{a}" font-weight="{w}">{s}</text>'
HOT,PART,COAL,POW,MACH="#f08a3c","#6fb4d8","#a9a29a","#e8cf5a","#c9a2e0"
W,H=260,120; o=[]
S={1:("Loading yard","Crane, trains","Outdoors",150,230),2:("Breaking yard","Scrap and bodies cut up","Outdoors",480,230),4:("Melt house","The heart, the one stack","Hot, bright",810,230),5:("Casting hall","Open runners, moulds","Hot",1140,230),6:("Product hall","Makes her ONE part","Loud. Differs by type",1470,230),
3:("Power house","Burns coal","Warm, hums",150,550),9:("Waking house","A core goes in","Warm",810,550),8:("Joining hall","Parts on an overhead rail","Sparks",1140,550),7:("Parts store","One full set of parts","Dark, cold, quiet",1470,550),11:("Watch house","Lamps, heat eyes, ears","Sees over the wall",150,790),10:("Cold yard","Frozen in rows, no cores","Outdoors",1140,790)}
def line(pts,c,lab=None,at=None,dash="",anchor="middle"):
    o.append(f'<polyline points="{" ".join(f"{x},{y}" for x,y in pts)}" fill="none" stroke="{c}" stroke-width="5" {dash} marker-end="url(#m{c[1:]})"/>')
    if lab:
        w=len(lab)*8.3+12; x=at[0]-(w/2 if anchor=="middle" else 6)
        o.append(f'<rect x="{x:.0f}" y="{at[1]-16}" width="{w:.0f}" height="23" fill="#151a1e"/>'+T(at[0],at[1],lab,c,16,anchor,600))
o.append('<rect x="100" y="170" width="1670" height="780" fill="#1b2227" stroke="#8a9299" stroke-width="12"/>'+T(1750,940,"The outer wall. Crossing it starts the big raid","#b8c0c5",18,"end",600))
# openings
o.append('<rect x="90" y="250" width="20" height="80" fill="#151a1e"/><path d="M0 275H150M0 305H150" stroke="#9aa7af" stroke-width="4"/>'+"".join(f'<path d="M{x} 266V314" stroke="#6b5a48" stroke-width="6"/>' for x in range(8,146,18))+'<rect x="570" y="160" width="40" height="20" fill="#151a1e"/><rect x="890" y="940" width="110" height="20" fill="#151a1e"/>')
o.append(T(8,215,"RAIL GATE","#fff",17,"start",600)+T(8,236,"train / hauler","#9aa7af",15))
line([(590,125),(590,222)],MACH); o.append(T(610,140,"LOW FLAP: scavengers bring parts by day","#fff",17,"start",600))
line([(410,250),(472,250)],COAL); line([(410,325),(472,325)],MACH,None,None)
o.append(T(441,240,"scrap",COAL,16,"middle",600)+T(441,349,"bodies",MACH,16,"middle",600))
line([(740,290),(802,290)],COAL,"clean",(771,276)); line([(1070,290),(1132,290)],HOT,"hot",(1101,276)); line([(1400,290),(1462,290)],HOT,"cast",(1431,276))
line([(1520,350),(1520,420),(280,420),(280,358)],PART,"her part leaves by rail",(1000,426)); line([(350,350),(350,480),(1580,480),(1580,542)],PART,"crates: the seven parts the other daughters make",(1010,486)); line([(1680,350),(1680,542)],PART,"her part",(1680,450))
line([(200,350),(200,542)],COAL,"coal",(200,400)); line([(200,512),(620,512),(620,380),(860,380),(860,358)],COAL,"coal",(520,518))
line([(1470,610),(1408,610)],PART,"set",(1439,596)); line([(1140,610),(1078,610)],MACH,"cold",(1109,596)); line([(1500,550),(1500,515),(940,515),(940,542)],PART,"cores",(1220,521)); line([(1230,670),(1230,782)],MACH,"not needed now",(1230,730)); line([(1140,850),(1030,850),(1030,678)],MACH,"when needed",(1030,770))
line([(945,670),(945,1000)],MACH); o.append(T(965,995,"MAIN GATE: new machines walk out","#fff",17,"start",600))
line([(280,670),(280,782)],POW,"power",(280,730)); line([(410,640),(690,640)],POW,"power to every station",(545,646))
line([(410,850),(690,850)],POW,"to the wall: lamps, eyes, ears",(560,826))
for n,(a,b,c,x,y) in S.items():
    k=HOT if n in(4,5,6) else POW if n in(3,11) else PART if n in(7,) else MACH if n in(8,9,10) else COAL
    o.append(f'<rect x="{x}" y="{y}" width="{W}" height="{H}" fill="#2a343b" stroke="{k}" stroke-width="3"/>'+T(x+16,y+38,f"{n}. {a}","#fff",22,"start",600)+T(x+16,y+70,b,"#dfe5e8",17)+T(x+16,y+98,c,"#9aa7af",16))
o.append('<path d="M1500 164V112M1484 122H1516M1488 134H1512" stroke="#9aa7af" stroke-width="4"/>'+T(1530,140,"MASTS: the line to the mother","#fff",17,"start",600))
cards=[("Before the wall",["Lamps, heat eyes and ears look for him.","Seen: a lamp turns, a patrol walks out.","He can blind them, or cut their power."]),("He crosses it",["One long horn. The raid starts at once.","Senses work: it comes straight at him.","Blind: it runs to where he crossed."]),("Inside, while she runs",["Start level 4 on the one raid curve.","Stopped stations take away sides,","not machines. He must get out."]),("Her boss is dead",["Heart, smoke, lamps and horn go out.","The gates fall open, the rail is his.","The raid goes on until he escapes."])]
for i,(a,L) in enumerate(cards):
    x=40+i*435; k="#e2665c" if i==1 else "#53656f"
    o.append(f'<rect x="{x}" y="1080" width="415" height="150" fill="#222b32"/><rect x="{x}" y="1080" width="415" height="5" fill="{k}"/>'+T(x+18,1118,a,"#fff",22,"start",600)+"".join(T(x+18,1150+j*27,t,"#dfe5e8",18) for j,t in enumerate(L)))
mk="".join(f'<marker id="m{c[1:]}" viewBox="0 0 10 10" refX="7" refY="5" markerWidth="4" markerHeight="4" orient="auto-start-reverse"><path d="M0 0L10 5L0 10z" fill="{c}"/></marker>' for c in(HOT,PART,COAL,POW,MACH))
leg="".join(f'<rect x="{820+i*180}" y="58" width="26" height="8" fill="{c}"/>'+T(854+i*180,68,t,c,17,"start",600) for i,(c,t) in enumerate(((COAL,"scrap, coal"),(HOT,"hot metal"),(PART,"parts"),(MACH,"machines"),(POW,"power"))))
open(sys.argv[1],"w",encoding="utf-8").write(f'<meta charset="utf-8"><body style="margin:0;background:#151a1e"><svg xmlns="http://www.w3.org/2000/svg" width="1800" height="1260" font-family="Segoe UI,Arial"><defs>{mk}</defs>'+T(40,48,"The working foundry inside the wall","#fff",32,"start",600)+T(40,80,"A proposal, not in the game. The order of work, not a map: the seed places the buildings.","#9aa7af",18)+leg+"".join(o)+T(40,1062,"The wall's security, step by step","#fff",24,"start",600)+"</svg></body>")
