import sys; sys.dont_write_bytecode=True
import math
R,O,GN,GR,TX,W="#ff5a4d","#ff9a3c","#8fd694","#8b98a1","#dfe6ea","#fff"
s=[]
T=lambda x,y,t,c=TX,z=17,w=400,a="start":s.append(f'<text x="{x:.1f}" y="{y:.1f}" fill="{c}" font-size="{z}" font-weight="{w}" text-anchor="{a}">{t}</text>')
B=lambda x,y,w,h,f,e="":s.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" fill="{f}" {e}/>')
def P(x,y,w,h,t): B(x,y,w,h,"#1d252b",'rx="10"'); T(x+18,y+33,t,W,21,700)
L=lambda a,b,c,d,f,w=3,e="":s.append(f'<line x1="{a:.1f}" y1="{b:.1f}" x2="{c:.1f}" y2="{d:.1f}" stroke="{f}" stroke-width="{w}" {e}/>')
G=lambda p,f,e="":s.append(f'<polygon points="'+" ".join(f"{a:.1f},{b:.1f}" for a,b in p)+f'" fill="{f}" {e}/>')
C=lambda x,y,r,f:s.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{r}" fill="{f}"/>')
def man(x,g,c=W,low=0): C(x,g-(17 if low else 28),4.5,c); B(x-4,g-(12 if low else 23),8,12 if low else 23,c)
def bot(x,g,c="#0b0e10"): G([(x-13,g-6),(x-8,g-15),(x+9,g-15),(x+14,g-6)],c); [L(x+d,g-6,x+d*1.5,g,c,2) for d in (-9,-3,4,10)]; C(x+9,g-11,2.5,O)
def tower(x,g,h,rooms=1,w=62):   # a plain grey block: the look is not approved
    B(x-w/2,g-h,w,h,"#66727a")
    if rooms:
        f=h/3
        for i in range(3): B(x-w/2+6,g-h+i*f+5,w-12,f-9,"#2a333a")
    L(x-w/2-4,g-h,x+w/2+4,g-h,"#9aa7af",5)
T(30,46,"SYS-TOWER-2: the sniper tower. The tower is a plain grey block here, its look is not approved. Every number is a stand-in",W,25,700)
# 1 the scene
P(30,70,1150,440,"1. The laser shows him where it aims, then it shoots")
B(31,112,1148,397,"#141a1f"); g=452
G([(31,g),(1179,g),(1179,509),(31,509)],"#d0d9dd")
tower(150,g,210); T(150,g+36,"25 m high","#1d2429",16,400,"middle")
for i in range(3): bot(137,g-6-i*70); bot(166,g-6-i*70); B(124+0,g-14-i*70,9,8,O)
bot(150,g-212); B(176,g-238,6,26,"#9aa7af"); ex,ey=184,g-226
L(ex,ey,560,g-14,R,3); man(560,g); T(548,g+22,"It aims for 2 s,","#b3261c",16,600,"middle"); T(548,g+43,"then fires: 40 health","#b3261c",16,600,"middle")
G([(640,g),(668,g-52),(728,g-58),(765,g)],"#59656d"); man(785,g,GN,1); T(752,g+22,"Behind rock: safe.","#1c6b2a",16,600,"middle"); T(752,g+43,"It waits there 5 s","#1c6b2a",16,600,"middle")
L(ex,ey,676,g-54,R,1.5,'stroke-dasharray="3 7"')
man(905,g,"#ffcf6b"); [L(884-i*9,g-22+i*6,896-i*9,g-22+i*6,"#ffcf6b",2) for i in range(3)]
T(960,g+22,"Runs across when it","#7a5200",16,600,"middle"); T(960,g+43,"flashes: it misses","#7a5200",16,600,"middle")
bot(232,g); bot(268,g); bot(304,g); T(268,g+36,"patrol of 3","#1d2429",16,400,"middle")
s.append(f'<path d="M700 142 h460 v72 h-460 z" fill="#1d252b"/>'); T(716,170,"While it searches he sees only a thin line on the snow,",TX,17); T(716,196,"and a plate covers it. When it aims, the plate opens.",TX,17)
T(320,170,"The sniper, behind its plate",TX,17); L(312,164,190,g-222,GR,1.5); T(214,g-120,"2 machines and",TX,16); T(214,g-100,"loot on each floor",TX,16)
# 2 cycle
P(1200,70,670,440,"2. One shot, step by step")
x0,x1=1225,1845; u=(x1-x0)/10.; y=150
for a,b,c,t,q in ((0,2,"#5b6a75","finds","2 s"),(2,4,R,"aims","2 s"),(4,8,GN,"loads","4 s"),(8,10,R,"aims","2 s")):
    B(x0+a*u+1,y,(b-a)*u-2,44,c); T(x0+(a+b)/2*u,y+28,f"{t} {q}","#10161a",17,700,"middle")
for t in (4,10): L(x0+t*u,y-14,x0+t*u,y+58,W,3); T(x0+t*u,y+78,f"shot, {t} s",W,16,600,"middle" if t<10 else "end")
T(x0+6*u,y+78,"he runs 14 m",GN,16,600,"middle")
for i,(a,b,c) in enumerate((("Stands still in the open","shots at 4, 10 and 16 s: dead",R),("Runs straight at it from 150 m","dead at 94 m. His rifle reaches 90 m",R),("Runs across as the line flashes","he moves 0.87 m, it hits only within 0.6 m: missed",GN),("Looks out less than 2 s","it cannot fire. He has time for about 6 rounds, 6 hits kill it",GN),("Looks out again at the same edge","now it needs only 1 s, so he must move",O))):
    yy=272+i*46; T(1225,yy,a,W,17,600); T(1225,yy+20,b,c,16)
# 3 sight
P(30,530,560,440,"3. How far it sees"); cx,cy,k=225,800,1.18
F=lambda r:[(cx,cy)]+[(cx+r*k*math.cos(math.radians(a)),cy-r*k*math.sin(math.radians(a))) for a in range(30,151,3)]
for r,c in ((150,"#3c4852"),(100,"#4d5c67"),(60,"#667987"),(30,"#8299a8")): G(F(r),c)
a=math.radians(108); L(cx,cy,cx+150*k*math.cos(a),cy-150*k*math.sin(a),R,3); C(cx,cy,15*k,"#1d252b"); C(cx,cy,6,W)
for r,t in ((132,"150 clear"),(84,"100 dark"),(48,"60 fog"),(25,"30")): T(cx+26,cy-r*k,t,W,15,400,"middle")
T(cx,cy+52,"Behind it: never seen",GN,17,600,"middle"); T(cx,cy+76,"The foot is blind for 15 m",GN,17,400,"middle")
for i,t in enumerate(("Fog is his way in.","His own fire or torch","doubles the reach,","never over 150 m.","","After a shot it knows","where he stands, up to","150 m in any weather.","","Raises no attention.","Also not at a camp.")): T(412,625+i*25,t,GN if i>8 or i==0 else TX,16.5,600 if i in (0,9) else 400)
# 4 answers
P(610,530,760,440,"4. His answers")
def cell(i,name,l1,l2,c):
    x=630+i*184; B(x,580,170,372,"#141a1f",'rx="6"'); B(x,790,170,24,"#d0d9dd"); T(x+85,842,name,c,18,700,"middle")
    for j,t in enumerate(l1): T(x+85,868+j*20,t,TX,14.5,400,"middle")
    T(x+85,942,l2,O,14.5,600,"middle"); return x,790
x,q=cell(0,"Go round",("behind it, behind","land, or in fog"),"costs time",GN); tower(x+110,q,110,0,30); s.append(f'<path d="M{x+20} {q-6} Q {x+85} {q-190} {x+158} {q-10}" fill="none" stroke="{GN}" stroke-width="3" stroke-dasharray="7 6"/>'); man(x+20,q,GN)
x,q=cell(1,"Fight from far",("single aimed rounds","from 90 m or nearer"),"quiet until dawn",GN); tower(x+142,q,110,0,30); bot(x+142,q-112); G([(x+34,q),(x+42,q-18),(x+60,q-18),(x+66,q)],"#59656d"); man(x+24,q); L(x+32,q-20,x+126,q-118,"#ffe39a",2,'stroke-dasharray="8 5"')
x,q=cell(2,"Go up",("3 floors of enemies","and loot, a find on top"),"how he gets in: OPEN",GN); tower(x+85,q,165,1,62); [bot(x+98,q-6-i*55) for i in range(3)]; man(x+70,q-5); B(x+76,q-176,18,10,O); T(x+85,q-185,"top find",O,14,600,"middle")
x,q=cell(3,"Blow up the foot",("it falls full length.","Loot of the floors is lost"),"no explosive exists yet",GN)
s.append(f'<g transform="rotate(38 {x+60} {q})">'); tower(x+48,q,135,0,30); s.append("</g>"); [L(x+34,q-8,x+34+22*math.cos(a),q-8-22*math.sin(a),O,4) for a in (0.4,1.1,1.8,2.5)]; C(x+34,q-8,9,"#ffcf6b")
# 5 states
P(1390,530,480,440,"5. Three states")
for i,(a,b,c,d) in enumerate((("","Running","Crippled","Dead"),("Sniper","yes","slow, sees half","none"),("At the foot","3","nobody","nobody"),("Inside","6 machines","3","none"),("Loot","all","all","top find"))):
    yy=602+i*32
    for x,t,f in ((1408,a,GR),(1505,b,GN if not i else TX),(1615,c,O if not i else TX),(1755,d,"#ff8a7a" if not i else TX)): T(x,yy,t,f,16.5,700 if not i else 400)
for i,(t,c) in enumerate((("A lone one stays his once he stood on top.",TX),("On a running daughter a new sniper comes at dawn.",TX),("Loot never comes back.",TX),("",TX),("Weak: his rifle reaches 90 m, it sees 150 m.","#ff8a7a"),("Weak: towers have no rooms yet.","#ff8a7a"),("Weak: a loud fight can call the Watcher's light.","#ff8a7a"))): T(1408,778+i*27,t,c,16.5)
open(sys.argv[1],"w",encoding="utf-8").write('<meta charset="utf-8"><body style="margin:0;background:#12181c"><svg width="1900" height="1000" font-family="Segoe UI,Arial">'+"".join(s)+"</svg>")
