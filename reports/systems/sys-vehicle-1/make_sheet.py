import math
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index("def tin(")].replace("H=3900","H=9400"))
def W2(x,y,r,c=GREY): E(x-r,y-r,x+r,y+r,c)
def logs(x,y,n,r=11):
    for i in range(n): row=0 if i<(n+1)//2 else 1; k=i if row==0 else i-(n+1)//2; cx=x+k*(2*r+2)+row*(r+1); cy=y-row*(2*r-2); W2(cx,cy,r,(150,108,72)); W2(cx,cy,r*.5,(205,164,120))
def sledge(x,y): L([(x,y+80),(x+150,y+80),(x+172,y+58)],7,INK); L([(x+20,y+80),(x+20,y+58)],5,INK); L([(x+130,y+80),(x+130,y+58)],5,INK); L([(x+5,y+58),(x+150,y+58)],8,INK); logs(x+28,y+42,4); L([(x+172,y+58),(x+215,y+32)],3,DIM)
def msled(x,y,c=INK,mods=()):
    R(x+10,y+62,x+128,y+92,GREY,14); W2(x+27,y+77,9,BG); W2(x+111,y+77,9,BG); L([(x+148,y+92),(x+206,y+92),(x+222,y+76)],7,c); L([(x+172,y+92),(x+160,y+62)],6,c)
    G([(x+6,y+62),(x+20,y+40),(x+110,y+40),(x+150,y+26),(x+192,y+46),(x+188,y+64)],c); L([(x+132,y+34),(x+120,y+10)],6,c)
def crawl(x,y): R(x,y+58,x+216,y+96,GREY,19); [W2(x+22+i*34,y+77,11,BG) for i in range(6)]; R(x+6,y+30,x+212,y+60,INK,5); R(x+132,y-6,x+206,y+36,INK,8); R(x+164,y+4,x+198,y+24,BG,3); logs(x+22,y+18,8,10)
def train(x,y): L([(x-4,y+96),(x+224,y+96)],5,DIM); R(x+88,y+26,x+212,y+72,INK,8); R(x+88,y-4,x+128,y+40,INK,5); R(x+182,y+2,x+196,y+30,INK,2); R(x,y+34,x+78,y+72,INK,5); [W2(x+k,y+81,12,GREY) for k in (18,60,108,150,192)]
T(40,26,"Vehicles",52,INK,True)
y=P(40,96,"A proposal. Built like the guns: a frame with slots. All numbers can change.",29,1000,DIM)+14
R(30,y,1050,y+196,TILE); T(56,y+12,"The limits first",32,RED,True)
yy=P(56,y+58,"Sleds and crawlers stop at 16-25°. He climbs to 60°.",28,960)
P(56,yy+6,"It comes late enough that he walked the road first. No module adds speed.",28,960); y+=222
T(40,y,"Four steps",38,WARM,True); y+=50
y=P(40,y,"Each one brings home the heavy part for the next.",28,1000,DIM)+10
for fn,n,part,job,a in ((sledge,"1. Sledge","Built today: 4 logs, 6 reeds","Brings logs home. He pulls it.",("4 logs","his walk","no fuel")),
(msled,"2. Motor sled","Needs: a track drive, found","The long road between two bases.",("4 logs","up to 10 m/s","4 km a coal crate")),
(crawl,"3. Crawler","Needs: a heavy engine, found","Big loads, and a night away from home.",("12 logs","4 m/s","1 km a coal crate")),
(train,"4. Train","Late. The design approved on 5 December.","Machines do not hunt it, only the wagon he rides.",())):
    h=212 if a else 160
    R(30,y,1050,y+h,TILE); fn(56,y+36); T(310,y+12,n,34,INK,True); T(310,y+58,part,28,COLD,True); T(310,y+100,job,28)
    for x,t in zip((310,480,740),a): T(x,y+152,t,28,WARM,True)
    y+=h+12
y+=20
T(40,y,"Or a hanging monorail on top?",38,WARM,True); y+=52
y=P(40,y,"Not decided. It would replace the ground train approved on 5 December.",28,1000,DIM)+10
R(30,y,1050,y+330,TILE)
hill=[(50,y+300),(200,y+292),(330,y+270),(440,y+296),(560,y+270),(690,y+190),(800,y+110),(880,y+92),(1030,y+84),(1030,y+312),(50,y+312)]; G(hill,GREY)
G([(372,y+284),(440,y+298),(500,y+286),(500,y+296),(372,y+296)],COLD)
top=[(110,y+206),(330,y+188),(560,y+186),(690,y+106),(800,y+30),(960,y+24)]; base=[y+298,y+270,y+270,y+190,y+110,y+90]
for (px,py),b in zip(top,base): L([(px,py-6),(px,b)],9,INK); L([(px-14,py),(px+14,py)],7,INK)
L(top,6,WARM)
cx,cy=445,y+187; L([(cx-24,cy),(cx-24,cy+20)],5,INK); L([(cx+24,cy),(cx+24,cy+20)],5,INK); R(cx-48,cy+18,cx+48,cy+62,INK,8); R(cx+14,cy+28,cx+38,cy+44,WARM,3); R(cx-36,cy+28,cx-12,cy+44,BG,3)
T(56,y+16,"Up to 40°, over snow and rivers",28,INK,True); y+=342
for h,c,ls in (("Cons",RED,("A pylon each 30 m: about 74 for 2.2 km.","Heavy loads need a hoist or a platform.","Machines cannot reach him, so it may be too safe.","One broken pylon stops the line.","It cannot run over enemies, as a train can.","Slower on steep ground: 5 m/s, not 8.","No reason to climb the same way twice.")),("Gains",COLD,("600 m up in about 3 min; on foot at least 17.","He climbs once to build it, then rides.","Keeps the approved automatic signals."))):
    R(30,y,1050,y+66+len(ls)*42,TILE); T(56,y+12,h,32,c,True)
    for i,t in enumerate(ls): W2(66,y+80+i*42,5,c); T(86,y+60+i*42,t,28)
    y+=78+len(ls)*42
y+=18
T(40,y,"One rule for every tier",38,WARM,True); y+=52
y=P(40,y,"Decided: the early material works, but falls short on purpose. So he wants the next one.",28,1000,DIM)+10
R(30,y,1050,y+126,TILE); T(56,y+12,"The danger",32,RED,True); P(56,y+62,"If coal is not within reach by then, weak logs only punish him.",28,960); y+=138
R(30,y,1050,y+58+6*46,TILE)
for x,t in ((56,"What"),(250,"Early"),(650,"Falls short, so he wants")): T(x,y+12,t,26,DIM)
for i,(a,b,c) in enumerate((("Turret","Logs: half strength","Coal"),("Engine","Logs: half as far","Coal"),("Walls","Wood: a breaker gets in","Stone, then steel"),("Home heat","Wood: feed it twice a night","Coal heater"),("Hauling","Arms: 1 log a trip","Sledge, then motor sled"),("Clothes","A dead man's coat","Made clothes"))): T(56,y+54+i*46,a,28,INK,True); T(250,y+54+i*46,b,28); T(650,y+54+i*46,c,28,WARM,True)
y+=58+6*46+12; y=P(40,y,"Walls and home heat are my proposals. Never for matches, the first night or small loot.",26,1000,DIM)+24
T(40,y,"Fuel",38,WARM,True); y+=52
y=P(40,y,"Decided: logs work, but coal or better is the real fuel. The numbers are proposals. One load is one place on the rack.",28,1000,DIM)+10
def crate(x,y): R(x,y+34,x+130,y+92,(120,92,64),4); [W2(x+20+i*22,y+30-(i%2)*8,14,(70,74,80)) for i in range(5)]; L([(x+4,y+62),(x+126,y+62)],3,(80,60,42))
def can(x,y): R(x+20,y+18,x+100,y+98,RED,8); R(x+30,y+4,x+66,y+20,RED,4); L([(x+34,y+36),(x+86,y+84)],5,BG); L([(x+86,y+36),(x+34,y+84)],5,BG)
for fn,n,a,b,c in ((lambda x,y: logs(x+20,y+70,5,20),"Logs: poor",("2 km","weak pull"),"With a load on a 10° hill, the swarm catches him.",RED),(crate,"Coal: what engines are made for",("4 km","full pull"),"Mined with the stone, hauled home in crates.",WARM),(can,"Oil: better, later",("6 km","full pull, starts at once"),"Found in wrecks. It burns if the tank is hit.",COLD)):
    R(30,y,1050,y+152,TILE); fn(80,y+26); T(310,y+12,n,32,c,True); T(310,y+56,a[0],28,INK,True); T(430,y+56,a[1],28,INK,True); T(310,y+98,b,27,DIM); y+=164
y=P(40,y,"Distances are for the motor sled. The crawler goes a quarter as far.",25,1000,DIM)+24
T(40,y,"One sled, two builds",38,WARM,True); y+=52
y=P(40,y,"The engine and skis are always there. Three slots are free.",28,1000,DIM)+10
def build(x,nm,mods,rows,say):
    R(x,y,x+500,y+590,TILE); T(x+24,y+12,nm,36,INK,True); msled(x+134,y+66)
    for i,m in enumerate(mods): R(x+20+i*156,y+180,x+168+i*156,y+246,BG,10); w=d.textlength(m,font=f(24,True))/S; T(x+94+i*156-w/2,y+197,m,24,WARM,True)
    for i,(k,v,c) in enumerate(rows): T(x+24,y+266+i*44,k,26,DIM); T(x+222,y+264+i*44,v,28,c,True)
    P(x+24,y+494,say,27,460)
build(30,"Raider",("Gun mount","Plating","Light"),(("Speed","5.6 m/s",INK),("Cold","shivers at 690 m",RED),("Machines notice","from 40 m",INK),("Health","300",INK),("Fuel use","normal",INK)),"Short, fast strikes. He must stop to warm up.")
build(550,"Hauler",("Heater","Cargo rack","Winch"),(("Speed","4.1 m/s, loaded",INK),("Cold","never shivers",WARM),("Machines notice","from 60 m",RED),("Health","200",INK),("Fuel use","more",INK)),"Goes far and warm. Draws machines, cannot shoot back.")
y+=602
y=P(40,y,"Calm day, made clothes, on coal, 0.3 m of loose snow.",25,1000,DIM)+24
T(40,y,"The same rules as the guns?",38,WARM,True); y+=58
for h,c,ls in (("Same",COLD,("Levels 1-8 and five rarities.","Every module gives something and takes something.","Made plain at home; better ones found or raised.","If he dies, it stays where it is.")),
("Different",RED,("Level gives pulling power, not speed.","The price is weight, heat and light.","Modules are swapped only at home.","Machines never drop vehicles or modules."))):
    R(30,y,1050,y+66+len(ls)*42,TILE); T(56,y+12,h,32,c,True)
    for i,t in enumerate(ls): W2(66,y+80+i*42,5,c); T(86,y+60+i*42,t,28)
    y+=78+len(ls)*42
y+=18
def gun(x,y,c=WARM): R(x,y,x+64,y+13,c,3); R(x+60,y+3,x+104,y+9,c,2); L([(x+6,y+8),(x-14,y+18)],9,c); L([(x+34,y+12),(x+30,y+32)],8,c)
def man(x,y): W2(x+60,y+12,13,INK); L([(x+60,y+30),(x+58,y+66)],22,INK); L([(x+56,y+66),(x+44,y+104)],10,INK); L([(x+60,y+66),(x+74,y+104)],10,INK); gun(x+72,y+34)
def tur(x,y): L([(x+96,y+52),(x+96,y+82)],14,GREY); L([(x+96,y+78),(x+56,y+104)],9,GREY); L([(x+96,y+78),(x+136,y+104)],9,GREY); R(x+74,y+42,x+120,y+56,GREY,4); gun(x+66,y+28)
def vgun(x,y): msled(x,y+12); L([(x+70,y+52),(x+70,y+34)],8,GREY); gun(x+42,y+20)
T(40,y,"One gun, three places",38,WARM,True); y+=52
y=P(40,y,"Decided: the same gun moves between all three. Aim and recoil are proposals.",28,1000,DIM)+10
for fn,h,ls in ((man,"In his hands",("Full speed. Two guns at most.",)),
(tur,"Turret at home",("Held by a player: full speed, no kick.","By itself: a quarter speed, turns slowly, and runs on fuel loaded in it.","On logs it fights at half strength and stops after 5 of the 10 night minutes. One coal crate lasts the night.")),
(vgun,"On a vehicle",("The driver shoots straight ahead, a passenger all round.","It never fires by itself."))):
    e=80 if len(ls)>2 else 0; R(30,y,1050,y+186+e,TILE); fn(56,y+38); T(310,y+12,h,32,INK,True); q=y+58
    for t in ls: q=P(310,q,t,27,710)+4
    y+=198+e
R(30,y,1050,y+190,TILE); T(56,y+12,"The price",32,RED,True)
q=P(56,y+58,"Decided: each mount costs a core, so turrets stay few.",28,960)
P(56,q+6,"If a mount is wrecked, the gun lies there unhurt.",28,960); y+=216
def bars(title,note,rows,full):
    global y
    T(40,y,title,34,INK,True); y+=48
    if note: y=P(40,y,note,26,1000,DIM)+6
    for nm,v,lab,c in rows:
        T(40,y,nm,27); R(400,y+5,400+max(5,420*v/full),y+33,c,4); T(412+max(5,420*v/full),y,lab,27,INK,True); y+=42
    y+=24
bars("The ride is colder than the walk","Moving makes its own wind. How a calm day feels, before clothes.",(("Standing",4,"-4°",GREY),("Riding at 4 m/s",9.2,"-9°",COLD),("Riding at 8 m/s",11.5,"-11.5°",COLD)),13)
bars("2.2 km, one way","",(("On foot",22,"22 min",GREY),("Sled on logs",9.3,"about 9.5 min",GREY),("Sled on coal",6.6,"about 6.5 min",WARM)),25)
T(40,y,"Where it stops",34,INK,True); y+=60
x0,y0=60,y+300
for deg,lab,c,ln in ((16,"16° sled, loose snow",WARM,640),(25,"25° crawler",COLD,560),(60,"60° climbing, bare hands",INK,330)):
    a=math.radians(deg); x1,y1=x0+ln*math.cos(a),y0-ln*math.sin(a); L([(x0,y0),(x1,y1)],8,c); T(x1+14,y1-22,lab,28,c,True)
L([(x0,y0),(1010,y0)],5,GREY); y=y0+26
y=P(40,y,"Also not: dense forest, or the storm at the edge. The crawler breaks through pond ice.",27,1000,DIM)+24
T(40,y,"Machines",38,WARM,True); y+=56
for h,t in (("A running engine counts as a fire.","They come for the heat. Switched off, it is hidden, but a cold engine needs 25 s to start."),("Safe on the flat, in danger uphill.","A loaded sled leaves the swarm behind on the flat. On logs, they catch it on a 10° hill."),("If it stops in the swarm, it lasts about 5 s.","Then it lies there, with its load, until he fetches it. It is never lost for good.")):
    R(30,y,1050,y+148,TILE); T(56,y+12,h,30,INK,True); P(56,y+58,t,27,960,DIM); y+=160
y+=18
T(40,y,"What must be ready first",38,WARM,True); y+=58
for h,t in (("Hauling","Today the sledge takes only logs. It must take any heavy thing, by weight."),("Inventory","Items that keep their own level and slots, and a storage box."),("Crafting","A found part opens a recipe. One slot screen for guns and vehicles.")):
    R(30,y,1050,y+106,TILE); T(56,y+32,h,32,COLD,True); P(250,y+18,t,27,780); y+=118
y=P(40,y+4,"Before all that: a plain grey sled to drive in the real world. Does the map feel right at that speed?",28,1000,INK,True)+24
T(40,y,"Decided",38,WARM,True); y+=56
for t in ("First engine vehicle after the second base.","Logs work, but coal or better is the real fuel.","Modules never add speed.","A broken vehicle waits where it stopped.","Sleep in the crawler, but no crafting in it.","A turret by itself: a quarter speed. Held: full speed.","No gun fires by itself on a vehicle.","A wrecked mount leaves the gun unhurt.","Each mount costs a core.","An automatic turret is loaded with fuel, and stops without it.","Logs are not enough on purpose. Coal is the answer."): W2(52,y+20,5,WARM); T(76,y,t,28); y+=44
y+=22
T(40,y,"Still to decide",38,WARM,True); y+=56
for q,a in (("1. A hanging monorail instead of the ground train?","Yes. Only it climbs the mountain."),("2. Each vehicle brings home the part for the next?","Yes. Each one has a job from its first day."),("3. Modules swapped only at home?","Yes. The choice belongs to planning the trip."),("4. A running engine draws machines, as a fire does?","Yes. Speed then has a price."),("5. Does home want coal too?","Yes, as a comfort. The wood fire stays as it is on trial now.")):
    y=P(40,y,q,30,1000,INK,True); y=P(40,y,"My answer: "+a[0].lower()+a[1:],28,1000,DIM)+14
y=P(40,y,"Every other rule here is still only a proposal. The page lists 23.",28,1000,DIM)+20
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("SYS-VEHICLE-1_sheet.png"); print(y,H)
