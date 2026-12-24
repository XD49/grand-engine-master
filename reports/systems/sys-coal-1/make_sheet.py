import sys
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=4200"))
WOOD=(186,140,92)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def bl(items,c,z=28,x=40):
    global y
    for t in items: E(x+1,y+13,x+11,y+23,c); y=P(x+26,y,t,z,1010-x-26)+4
def fl(x,y,k=1.0,c=WARM): G([(x,y-70*k),(x+24*k,y-28*k),(x+18*k,y),(x-18*k,y),(x-24*k,y-28*k)],c); G([(x,y-34*k),(x+10*k,y-14*k),(x,y),(x-10*k,y-14*k)],INK)
def logs(x,y): [ (R(x+a,y+b,x+a+74,y+b+18,WOOD,8), E(x+a+58,y+b,x+a+76,y+b+18,(226,190,146))) for a,b in ((0,20),(14,2)) ]
def lumps(x,y,n=5): [G([(x+i*26+a,y+b) for a,b in ((0,12),(8,0),(20,2),(24,14),(14,22),(3,20))],(84,90,98)) for i in range(n)]
T(40,26,"Coal at home",52,INK,True)
y=P(40,96,"A proposal. Coal keeps the fire alive. Wood keeps him warm.",29,1000,DIM)+14
R(30,y,1050,y+376,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
bl(("The night feeding is already gone in the game: logs burn too long.","Coal only means something if logs burn shorter.","Shorter logs take back more than your wish of 17 December gave: 17 minutes before it, 50 now, 7 with my pick.","In the open night wind a log would last 3 minutes, not 20.","The card you approved showed a heater that burns until morning. This does less.","Without coal, one missed feeding costs almost half his health."),RED,27,60)
y+=28; H1("How long wood burns")
y=P(40,y,"In shelter. The blue line is one whole night, 10 minutes.",27,1000,DIM)+12
top=y
for n,a,b,c in (("Stick",3.7,"3.7 min",GREY),("Log, 16 Dec",17,"17 min",GREY),("Log, today",50,"50 min",RED),("Log, my pick",7,"7 min",WARM)):
    w=560*min(a,50)/50; T(40,y+4,n,29,INK,True); R(300,y+4,300+w,y+42,c,5); T(300+max(w,112)+16,y+4,b,28,INK,True); y+=60
xn=300+560*10/50; L([(xn,top-4),(xn,y-6)],4,COLD); T(xn+10,y-4,"dawn",24,COLD); y+=44
H1("The night, 10 minutes")
def night(title,seg,note,nc,sm):
    global y
    R(30,y,1050,y+196,TILE); T(56,y+12,title,31,INK,True); x0=56; w=960
    for a,b,c in seg: R(x0+w*a/10,y+82,x0+w*b/10-4,y+118,c,4)
    for t in sm:
        x=x0+w*t/10+ (16 if t==0 else 0); fl(x,y+80,.42)
    T(56,y+142,note,28,nc,True); y+=210
EMB=(126,66,52)
night("Wood, fed at dusk and once more",((0,7,WARM),(7,10,WARM)),"Warm all night",INK,(0,7))
night("Wood, second feeding missed",((0,7,WARM),(7,10,(60,68,78))),"45 health lost by dawn. With 6.5-minute logs: dead",RED,(0,))
night("Coal bed, second feeding missed",((0,7,WARM),(7,10,EMB)),"Warmth falls to 20. No health lost",COLD,(0,))
night("Coal bed, no wood at all",((0,4.6,EMB),(4.6,10,(60,68,78))),"Dead after 4.6 minutes. Without coal: 3.4",RED,())
for x,c,t in ((56,WARM,"good fire +29°"),(330,EMB,"coal bed +4°"),(580,(60,68,78),"no heat")): R(x,y+6,x+34,y+30,c,4); T(x+46,y,t,26,DIM)
y+=60; H1("The coal rule")
R(30,y,1050,y+262,TILE); lumps(62,y+38); T(56,y+76,"5 lumps",30,WARM,True); T(56,y+114,"one night,",26,DIM); T(56,y+146,"one pack place",26,DIM)
yy=y; y+=22
for t in ("It does not light by itself. He lays it on burning wood.","The bed gives only a little heat.","A log on the bed catches. No match needed.","No new building. More lumps do nothing.","Not on the crash night. There is no coal yet."):
    E(311,y+13,321,y+23,WARM); T(336,y,t,27); y+=44
y=yy+290
H1("Why not a heater that burns until morning?")
bl(("Anything with full heat for over 10 minutes ends the feeding.","On coal, the turret needs no refill at night.","So the fire is the last thing he must get up for.","Later, a machine at home may do the feeding."),COLD); y+=22
H1("To decide")
for q,a in (("1. Should a log burn 7 minutes, so he feeds the fire once in the night?","My pick: yes. A log flamed 17 minutes before your wish of 17 December, and 50 now. Sticks keep your three times longer. But without coal, one missed feeding then costs almost half his health. Today a load laid at dusk still burns the next night."),("2. Does coal only hold the fire, with wood still needed for warmth?","My pick: yes. It is less than the heater on the card you approved. It forgives one mistake and keeps the feeding. In the +9 flight suit he needs it much less.")):
    y=P(40,y,q,30,1000,INK,True)+2; y=P(40,y,a,28,1000,WARM)+16
y=P(40,y+4,"Sums from the game's own fire and cold rules, in a closed hut and made clothes. No wind or blizzard counted. Not played.",24,1000,DIM)+20
assert y<4200; im=im.crop((0,0,W*S,int(y)*S)).resize((W,int(y)),Image.LANCZOS); im.save("SYS-COAL-1_sheet.png"); print(im.size)
im.crop((0,0,1080,min(1900,int(y)))).save(sys.argv[1]+"/coal1.png"); im.crop((0,1850,1080,int(y))).save(sys.argv[1]+"/coal2.png")
