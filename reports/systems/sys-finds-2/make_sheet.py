from wood2 import *
WAYS=W; os.chdir(os.path.dirname(os.path.abspath(__file__))); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
W=WAYS; ROCK=(92,100,110); SNOW=(214,222,230); GREEN=(120,176,140); AMB=(214,168,84); HULL=(70,82,94); WOOD=(170,122,78)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
T(40,26,"Wood in the small wreck",52,INK,True); y=P(40,96,"The night in the flight suit, with the stronger wind. A proposal. Counted, not played.",29,1000,DIM)+14
y0=y; y+=62; bad=("More wood does not save him if he lights it all on arrival. Ten fail on 12 of the 15 new worlds.","If he finds only the two loose pieces, he dies before midnight.","Nothing can make him wait. The wreck can only show him.","He must tend a new fire at 20:00.")
hh=62+len(bad)*42+48; R(30,y0,1050,y0+hh,TILE); T(56,y0+12,"The weak points",32,RED,True)
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+6
y=y0+hh+36; H1("When he lights it")
y=P(40,y,"Each square is one night on the bed. Left half: usual wind side. Right half: worst wind side. Seed 3 is the nearer wreck.",27,1000,DIM)+14
for i,t in enumerate(("On arrival","At 19:00","At 20:00")): T(250+i*270,y,t,28,INK,True)
y+=42
for i in range(3):
    for j,s in enumerate('123'): T(250+i*270+j*80+4,y,"Seed "+s,20,DIM)
y+=32
for n in(8,10,12):
    T(40,y+12,f"{n} pieces",30,INK,True)
    for i,Lt in enumerate((-99,0.,real(20))):
        for j,s in enumerate('123'):
            for q,sh in enumerate(SH):
                r=sim(s,n,Lt,sh); ok=r['dead'] is None; x0=250+i*270+j*80+q*36; R(x0,y,x0+33,y+58,RED if not ok else GREEN if r['lh']>=60 else AMB,5)
                if not ok: L([(x0+9,y+21),(x0+24,y+37)],4,BG); L([(x0+24,y+21),(x0+9,y+37)],4,BG)
    y+=70
y+=6; x=40
for c,t in((GREEN,"Lives"),(AMB,"Lives, under 60 health"),(RED,"Dead")): R(x,y+4,x+30,y+30,c,5); T(x+42,y,t,25,INK); x+=80+d.textlength(t,font=f(25,False))/S
y+=66; H1("By day the wreck needs no fire")
y=P(40,y,"How cold it feels on the bed, in the suit, no fire. Seed 1, the coldest.",27,1000,DIM)+16
h=ST['1'][1]
for i,Hh in enumerate((-1,0,1,2,3,4)):
    t=Hh*HOUR; a,v=(nair(t),nwind(t)) if Hh>=0 else (DAY,1.2); fe=SUITF(a-.06*h,(v*min(2,1+.0033*h)+1.7)*(1-.85*.89))+9; X=46+i*170; R(X,y,X+150,y+6+max(4,-fe*15),COLD if fe<-1 else GREEN,4); T(X,y+210,("Day" if Hh<0 else F.clock(t)),26,DIM); T(X+12,y+(16 if fe<-1 else 14),f"{round(fe)+0}°".replace("-","−"),32,BG if fe<-1 else INK,True)
y+=256; y=P(40,y,"By day he loses almost nothing. The cold comes after 20:00.",29,1000,COLD,True)+30
H1("So the wreck shows it: 2 loose, 8 tied")
R(30,y,1050,y+430,TILE); b=y+350
G([(70,b),(110,y+110),(230,y+60),(850,y+60),(970,y+110),(1010,b)],HULL); G([(130,b-14),(160,y+130),(250,y+92),(830,y+92),(920,y+130),(950,b-14)],BG); G([(52,b-14),(1028,b-14),(1028,b+16),(52,b+16)],SNOW)
def log(x,yy,l=74): R(x,yy,x+l,yy+16,WOOD,7); E(x+l-14,yy,x+l,yy+16,(214,176,130))
R(180,b-86,500,b-66,(120,128,120),4); R(190,b-66,202,b-14,GREY,2); R(478,b-66,490,b-14,GREY,2)
for r,k in((0,3),(1,3),(2,2)):
    for i in range(k): log(228+i*72+r*14*(r==2),b-32-r*16,70)
L([(290,b-64),(290,b-14)],4,INK); L([(384,b-64),(384,b-14)],4,INK)
log(650,b-32); log(668,b-48)
for k in range(9): a=k*math.pi*2/9; E(790+44*math.cos(a)-10,b-24+8*math.sin(a)-8,790+44*math.cos(a)+10,b-24+8*math.sin(a)+8,ROCK)
T(210,y+128,"8 tied, under the bed",28,INK,True); T(210,y+168,"For the night. A match and kindling inside",26,WARM); T(640,y+206,"2 loose, by old ashes",28,INK,True); T(640,y+244,"For now. One match",26,WARM)
P(56,b+26,"Untying the bundle takes a moment. It is a second choice, not a lock.",26,980,INK)
y+=462; H1("Ten pieces, two fires")
y=P(40,y,"Two on arrival, eight at 20:00. Seeds 1 to 3, both wind sides, on the bed or beside the fire.",27,1000,DIM)+10
rs=[sim(s,10,-99,sh,(2,real(20)),tab=tb) for s in '123' for tb in(SH,SPOT) for sh in SH]; ok=sum(r['dead'] is None for r in rs)
T(40,y,f"{ok} of {len(rs)} nights lived",44,GREEN,True); y+=66; y=P(40,y,"He also lives on all 15 new worlds, with full health.",29,1000,INK,True)+20
im=im.crop((0,0,1080*S,int(y+20)*S)).resize((1080,int(y+20)),Image.LANCZOS); im.save("SYS-FINDS-2_sheet.png"); print(im.size)
