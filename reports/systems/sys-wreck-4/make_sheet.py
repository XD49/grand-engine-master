import more as M, os; from nights import *
os.chdir(O); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
ROCK=(92,100,110); SNOW=(214,222,230); GREEN=(120,176,140); AMB=(214,168,84); CC=CASES
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
T(40,26,"The suit is the ticket",52,INK,True); y=P(40,96,"A light wind, made clothes and the flight suit. A proposal. Nothing is decided and nothing is built.",29,1000,DIM)+14
bad=("The numbers 1.5 and 2.5 alone do not make the suit the ticket.","So the wind above the cliff must be stronger. That is a new rule too.","The day wind must change. Today it is always 1.2 m/s.","The step is sharp: 2 m/s by day is safe, 2.5 kills on two seeds.","All of this is counted, not played.")
y0=y; y+=62
hh=62+len(bad)*42+20; R(30,y0,1050,y0+hh,TILE); T(56,y0+12,"The weak points",32,RED,True)
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+6
y=y0+hh+36; H1("The rule")
R(30,y,1050,y+560,TILE); b=y+500; e=y+230
G([(52,b),(430,b-10),(520,e),(1028,e-26),(1028,y+540),(52,y+540)],ROCK); L([(52,b),(430,b-10)],10,SNOW); L([(520,e),(1028,e-26)],10,SNOW)
def man(x,yb,c,h=84): E(x-10,yb-h,x+10,yb-h+20,INK); L([(x,yb-h+22),(x,yb-32)],18,c); L([(x-1,yb-34),(x-10,yb)],8,INK); L([(x+1,yb-34),(x+10,yb)],8,INK)
def arrows(x,yy,n,l,w):
    for i in range(n): L([(x,yy+i*26),(x+l,yy+i*26)],w,COLD); G([(x+l,yy-10+i*26),(x+l+18,yy+i*26),(x+l,yy+10+i*26)],COLD)
man(330,b-8,(150,140,120)); man(700,e-8,WARM)
arrows(70,b-90,2,60,4); T(70,b-150,"Wind 1.2 m/s",27,COLD,True)
arrows(800,e-120,3,130,7); T(800,e-168,"Wind 3 m/s",27,COLD,True)
T(52,y+18,"Made clothes",30,INK,True); T(52,y+58,"keep out 2 m/s",27,INK); T(52,y+94,"Safe on low ground",25,GREEN)
T(400,y+18,"Flight suit",30,WARM,True); T(400,y+58,"keeps out 4 m/s",27,INK); T(400,y+94,"Safe above the cliff",25,GREEN)
T(560,b-150,"Above the cliff the wind is",27,INK); T(560,b-112,"1.6 m/s stronger.",27,INK); T(560,b-60,"Today it is only 0.2 stronger.",25,INK)
y+=596; H1("He dies or he lives")
y=P(40,y,"Each square is one walk from the crash to the wreck. The suit is at the top.",27,1000,DIM)+14
def grid(x0,y0,fn):
    for j,q in enumerate((1,.85,.7)):
        for i,v in enumerate((1.2,1.4,1.7,2.)):
            z=fn(1/q,v); ok=z.dead is None; c=RED if not ok else GREEN if z.lowh>=99 else AMB; a,b=x0+i*62,y0+j*56; R(a,b,a+56,b+50,c,6)
            if not ok: L([(a+18,b+15),(a+38,b+35)],5,BG); L([(a+38,b+15),(a+18,b+35)],5,BG)
rows=(("1.5 and 2.5, wind as today: in the suit",lambda s,x,v:walk(s,x,v,keep(1.5,1),keep(2.5,1))),("1.5 and 2.5, wind as today: he walks past the suit",lambda s,x,v:walk(s,x,v,keep(1.5,1),keep(2.5,1),got=False)),("My pick: in the suit",lambda s,x,v:trip(s,x,v)),("My pick: he walks past the suit",lambda s,x,v:trip(s,x,v,got=False)))
for n,fn in rows:
    T(40,y,n,31,INK,True); y+=46
    for q,s in enumerate('123'):
        X=196+q*290; T(X,y,"Seed "+s,25,DIM,True); grid(X,y+36,lambda x,v,s=s:fn(s,x,v))
        for i,v in enumerate(("1.2","1.4","1.7","2.0")): T(X+i*62+9,y+208,v,22,DIM)
    for j,t in enumerate(("Normal","15% slower","30% slower")): T(40,y+46+j*56,t,25,INK)
    T(40,y+208,"Wind, m/s",22,DIM); y+=262
x=40
for c,t in ((GREEN,"Lives, not hurt"),(AMB,"Lives, hurt by the cold"),(RED,"Dead")): R(x,y+4,x+30,y+30,c,5); T(x+42,y,t,25,INK); x+=80+d.textlength(t,font=f(25,False))/S
y+=62; H1("Past the top without the suit")
y=P(40,y,"Normal day. He goes on for a while, then turns back to the top.",27,1000,DIM)+14
for sec in(30,60,90):
    T(40,y+4,f"{sec} seconds",27,INK,True)
    for q,s in enumerate('123'):
        z=turn(s,sec); X=230+q*275; ok=z.dead is None; h=0 if not ok else z.hp; R(X,y,X+210,y+38,GREY,5)
        if ok: R(X,y,X+max(12,2.1*h),y+38,GREEN if h>90 else AMB if h>=25 else RED,5)
        T(X+10,y+3,"dead" if not ok else f"health {h:.0f}",25,BG if ok and h>90 else INK,True)
    y+=52
for q,s in enumerate('123'): T(230+q*275,y,"Seed "+s,23,DIM)
y+=56; H1("How he reads the wind")
y=P(40,y,"Before he leaves he looks at the cliff edge. At home the wind never passes 2 m/s by day.",27,1000,DIM)+14
import math as m
for i,(v,t1,t2,dx,c) in enumerate((("Normal day","Go up","Smoke leans a little. The edge is clean. Almost quiet.",50,GREEN),("Windy day","Go up, waste no time","Smoke leans over. A thin veil at the edge. A low, broken whistle.",130,AMB),("Bad day","Stay home","Smoke as on a windy day. A long white flag at the edge. A steady howl.",130,RED))):
    X=30+i*344; R(X,y,X+332,y+500,TILE); T(X+20,y+14,v,34,INK,True); T(X+20,y+60,t1,27,c,True)
    b=y+340; G([(X+16,b),(X+316,b),(X+316,b+14),(X+16,b+14)],SNOW); G([(X+16,y+190),(X+80,y+190),(X+104,b),(X+16,b)],ROCK); L([(X+16,y+190),(X+80,y+190)],8,SNOW)
    for k in range((0,3,9)[i]): L([(X+82,y+184-k%5*7),(X+82+(0,60,56+k*18)[i],y+192-k%5*7+k)],3,SNOW)
    fx=X+(150,130,130)[i]; G([(fx-16,b),(fx,b-36),(fx+16,b)],WARM); hy=(118,80,80)[i]
    for k in range(12): u=k/11; r=6+u*11; cx=fx+dx*u**(1.2,1.0,1.0)[i]; cy=b-44-hy*u; E(cx-r,cy-r,cx+r,cy+r,(118,126,134))
    T(X+20,y+96,('Home 1.2, up there 3 m/s','Home 2, up there 4 m/s','Home 2, up there 5 m/s')[i],24,DIM); P(X+20,y+376,t2,25,296)
y+=536; H1("Nights")
y=P(40,y,"Minutes alive after 19:00. The night is 10 minutes. In the suit, with my pick.",27,1000,DIM)+14
for n,v in (("Crash wreck and a fed fire",10),("Crash wreck, no fire",4.3),("A fire, no wreck",7.3),("Small wreck and a fed fire",10),("Small wreck, worst wind, fed fire",10),("Small wreck, no fire",3.4),("A fire by the small wreck",5.5)):
    T(40,y+4,n,26,INK); R(470,y,1040,y+38,GREY,5); R(470,y,470+57*v,y+38,GREEN if v==10 else RED,5); T(484,y+3,"lives" if v==10 else f"dead at {v}",25,BG,True); y+=50
y=P(40,y+6,"Small wreck: the worst of the three seeds.",24,1000,DIM)
im=im.crop((0,0,im.width,int(y+30)*S)).resize((1080,int(y+30)),Image.LANCZOS); im.save("SYS-WRECK-4_sheet.png"); print(im.size)
