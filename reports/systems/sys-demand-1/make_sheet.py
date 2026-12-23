import sys
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
WOOD=(186,140,92); WD=(130,94,60); CO=(92,100,110); OIL=(214,150,60)
def log(x,y,s=1): R(x+8*s,y+12*s,x+58*s,y+38*s,WOOD,12*s); E(x,y+12*s,x+20*s,y+38*s,(222,184,138)); E(x+6*s,y+20*s,x+14*s,y+30*s,WD)
def coal(x,y,s=1): R(x,y+16*s,x+58*s,y+42*s,WD,3*s); [G([((x+a*s),y+17*s),((x+(a+5)*s),y+3*s),((x+(a+15)*s),y+1*s),((x+(a+20)*s),y+17*s)],CO) for a in (2,19,36)]; L([(x,y+29*s),(x+58*s,y+29*s)],2,TILE)
def can(x,y,s=1): R(x+10*s,y+8*s,x+48*s,y+44*s,OIL,5*s); R(x+14*s,y,x+26*s,y+9*s,OIL,2); L([(x+16*s,y+16*s),(x+42*s,y+38*s)],3,TILE); L([(x+42*s,y+16*s),(x+16*s,y+38*s)],3,TILE)
def turret(x,y): L([(x+30,y+40),(x+10,y+76)],6,GREY); L([(x+30,y+40),(x+50,y+76)],6,GREY); R(x+12,y+18,x+48,y+44,INK,5); R(x+46,y+25,x+86,y+33,INK,2)
def crawl(x,y): R(x,y+48,x+104,y+76,GREY,13); [E(x+k,y+53,x+k+18,y+71,TILE) for k in (8,32,56,80)]; R(x+4,y+24,x+66,y+48,INK,4); R(x+62,y+2,x+100,y+48,INK,5); R(x+72,y+9,x+94,y+25,TILE,2)
def bug(x,y,c=RED): E(x-13,y-20,x+13,y-6,c); [L([(x+k*7,y-12),(x+k*13,y)],3,c) for k in (-1,0,1)]
def H1(t,c=WARM):
    global y; T(40,y,t,38,c,True); y+=56
T(40,26,"Always create demand",50,INK,True)
y=P(40,96,"Each fuel works, then falls short on purpose, so he goes for the next.",29,1000,DIM); y=P(40,y,"Decided: wood is too weak for the turret, and poor in engines. All numbers are proposals.",27,1000,WARM)+14
R(30,y,1050,y+232,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
for t in ("Coal cannot be mined yet. Until it can, weak wood only punishes.","Oil as the third fuel is my choice. You said \"coal or better\".","At home wood is nearly enough. The push must come from outside.","Oil is only found, so it can run out."):
    E(61,y+13,71,y+23,RED); T(86,y,t,27); y+=40
y+=30
for fn,n,runs,short,see,find,keep,c in (
(log,"Wood",("Fires: yes, two feedings a night","Turret: half its own speed, 4 logs a night","Sled: 2 km a log, weak uphill"),"The turret cannot hold the night.","He sees a weak flame and slow turning.","coal, in dark bands of rock, farther and higher","It still lights every fire and builds the walls.",WOOD),
(coal,"Coal",("Home fire: 5 lumps keep it alive a night","Turret: its full speed, 1 crate a night","Sled: 4 km a crate, full pull"),"The far trip eats the cargo.","He sees a rack full of fuel and no room for loot.","oil, in cans in wrecks and dead machines","It still runs the turrets at home.",(176,186,196)),
(can,"Oil",("Turret: its full speed, 15 min a can","Sled: 6 km a can, starts in 5 s","Also a fire weapon"),"It burns when hit, and the cans run out.","He sees fire on the tank, and few cans.","a steady source, with automation","It still opens the edge of the land.",OIL)):
    h=374; R(30,y,1050,y+h,TILE); fn(58,y+28,1.7); T(200,y+34,n,42,c,True)
    for i,t in enumerate(runs): T(440,y+18+i*38,t,27)
    T(56,y+146,"Falls short:",28,RED,True); T(240,y+146,short,28,INK,True); T(240,y+186,see,26,DIM)
    T(56,y+242,"He goes for:",28,COLD,True); T(240,y+242,find,28,INK,True)
    T(56,y+306,"Its job stays:",28,GREY,True); T(260,y+306,keep,27,DIM); y+=h
    if n!="Oil": G([(516,y+4),(564,y+4),(540,y+34)],WARM); y+=40
y+=34; H1("Wood to coal: one turret, one night")
for fn,n,k,b,t in ((log,"Logs",4,2,"1 refill in the fight"),(coal,"Coal",1,4,"no refill")):
    R(30,y,1050,y+122,TILE); turret(48,y+22); T(160,y+16,n,32,INK,True); T(160,y+62,t,25,DIM)
    for i in range(k): fn(430+i*68,y+38,.95)
    for i in range(b): bug(760+i*38,y+62)
    T(738,y+74,f"kills {b} before a bite",25,DIM); y+=132
y=P(40,y,"Counted without misses and slow turning. In play both are lower.",26,1000,DIM)
y+=26; H1("Coal to oil: a crawler to the edge and back")
y=P(40,y,"4 km out, one night, 4 km back. It has room for 12 loads. The night's fuel is a guess.",28,1000)+12
for fn,n,u,c,t in ((log,"Logs",12,WOOD,"needs 24 loads: cannot go"),(coal,"Coal",12,CO,"no room for loot"),(can,"Oil",8,OIL,"room for 4 loads of loot")):
    R(30,y,1050,y+124,TILE); crawl(48,y+24); T(176,y+42,n,32,INK,True)
    for i in range(12): R(300+i*58,y+20,350+i*58,y+66,c if i<u else BG,6)
    T(300,y+76,t,27,WARM if n=="Oil" else DIM,n=="Oil"); y+=134
y+=26; H1("To decide")
for q,a in (("1. Is oil the material after coal?","My answer: yes. You already wanted it as a fire weapon."),("2. Coal falls short on distance, not at home?","My answer: yes. At home it is only a comfort. The push points outward."),("3. The first turret waits until coal can be mined?","My answer: yes. Else a weak turret only feels broken.")):
    y=P(40,y,q,30,1000,INK,True); y=P(40,y,a,28,1000,WARM)+16
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("SYS-DEMAND-1_sheet.png"); print(im.size)
if len(sys.argv)>1:
    for i in range(0,im.size[1],1400): im.crop((0,i,W,min(i+1400,im.size[1]))).save(f"{sys.argv[1]}/dem_{i//1400}.png")
