src=open("../sys-vehicle-1/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Vehicles"')].replace("H=8200","H=6200"))
def crate(x,y,s=1): R(x,y,x+84*s,y+60*s,(120,92,64),4); L([(x+4,y+20*s),(x+84*s-4,y+20*s)],3,(80,60,42)); L([(x+4,y+40*s),(x+84*s-4,y+40*s)],3,(80,60,42))
def man(x,y,pack=False): E(x+30,y,x+58,y+28,INK); R(x+30,y+32,x+58,y+78,INK,6); L([(x+38,y+76),(x+32,y+118)],9,INK); L([(x+50,y+76),(x+58,y+118)],9,INK); pack and R(x+8,y+34,x+30,y+74,WARM,6)
T(40,26,"What he can carry",52,INK,True)
y=P(40,96,"Decided: stacks and a weight limit of about 500. Valheim has 300. Every other number here is a proposal.",29,1000,DIM)+14
R(30,y,1050,y+240,TILE); T(56,y+12,"The problems first",32,RED,True)
yy=P(56,y+58,"On the first day he hardly feels the limit. So the pack alone gives no reason to want a sledge.",28,960)
yy=P(56,yy+8,"Logs, stone and metal must make him want one.",28,960)
P(56,yy+8,"What a wreck holds is my guess.",28,960); y+=266
T(40,y,"The pack",38,WARM,True); y+=52
R(30,y,1050,y+316,TILE); man(60,y+30,True)
bx,bw=210,800; u=bw/600
R(bx,y+70,bx+9*u,y+124,GREY,0); R(bx+9*u,y+70,bx+500*u,y+124,WARM,0); R(bx+500*u,y+70,bx+600*u,y+124,RED,0)
T(bx+200*u,y+80,"Free 491",28,BG,True); T(bx+500*u+22,y+80,"Heavy",28,BG,True); T(bx-4,y+30,"Kit 9",26,DIM)
for v in (500,600): T(bx+v*u-24,y+30,str(v),28,INK,True)
yy=P(bx,y+140,"40 places (10 + 30)? Not answered yet. Agreed: 10 + 20.",28,810,INK,True)
yy=P(bx,yy+4,"Clothes, his two guns and his tool have no weight.",27,810)
P(bx,yy+4,"Up to 500: no cost at all. Over 500: slow walk, no run, jump, dodge or climb, and no stamina back. At 600 nothing more goes in.",27,810); y+=342
T(40,y,"Does he ever have to drop loot?",38,WARM,True); y+=54
R(30,y,1050,y+392,TILE)
for i,(n,v) in enumerate((("A typical first day",315),("The same day, and one wreck's small loot",370),("A long trip and one wreck's small loot",132),("The same trip, and a second wreck's",240))):
    yy=y+16+i*92; T(56,yy,n,27); T(800,yy,"%d of 500"%v,27,WARM,True); R(56,yy+42,1016,yy+62,BG,4); R(56,yy+42,56+1.92*v,yy+62,WARM,4)
y+=406; y=P(40,y,"Small loot: no, in these four examples. They leave out the wrecks' metal.",28,1000,INK,True)+14
R(30,y,1050,y+466,TILE); T(56,y+12,"Metal: he must leave some",32,RED,True); yy=y+62
for t in ("One wreck has 40 metal. It weighs 800, so it can never all fit.","Still a problem: if he takes the metal first, he may have to put 3 down for better finds.","My fix: holding F takes the small things first."): yy=P(56,yy,t,28,960)+8
for n,v in (("Straight from home",21),("At the end of a full first day",6)):
    T(56,yy,n,27); T(800,yy,"%d of 40"%v,27,WARM if v>9 else RED,True); R(56,yy+42,1016,yy+62,BG,4); R(56,yy+42,56+24*v,yy+62,WARM if v>9 else RED,4); yy+=84
P(56,yy+4,"The rest waits there. With the sledge and crates it all comes home in one trip.",28,960)
y+=488
T(40,y,"What things weigh",38,WARM,True); y+=54
rows=(("Stone block",20,20),("Metal",20,20),("Core",10,1),("Spare rifle",10,1),("Coal lump",10,5),("Stick",2,50),("Loose stone",2,50),("Tin of food",1,10),("Rifle magazine",1,6),("Injector",1,2),("Component",1,50),("Ration bar",.5,20),("Powder",.5,50))
h=64+len(rows)*42; R(30,y,1050,y+h,TILE)
for x,t in ((56,"Item"),(400,"One weighs"),(640,"In one place"),(850,"Full place")): T(x,y+12,t,26,DIM)
for i,(n,w,s) in enumerate(rows):
    yy=y+52+i*42; c=RED if i<2 else INK; T(56,yy,n,28,c); T(400,yy,"%g"%w,28,c,True); T(640,yy,str(s),28); T(850,yy,"%g"%(w*s),28,WARM,True)
y+=h+10; y=P(40,y,"In red: heavy on purpose, 24 fill the pack. In Valheim wood and stone weigh 2 as well. The page has all 39 items. Logs and crates never go in the pack. Coal: 5 lumps at most, real amounts go in a crate.",26,1000,DIM)+22
T(40,y,"The answer: haul it",38,WARM,True); y+=52
y=P(40,y,"One load is 200: a log, a crate or an oil can. A crate holds 10 metal, 10 stone blocks, 20 coal or 100 sticks. The pack always comes along.",28,1000,DIM)+10
def arms(x,y): man(x+20,y-4); crate(x+84,y+36,.8)
def tow(x,y): msled(x-20,y-6); 
for fn,n,v,t in ((lambda x,y: man(x+50,y-6,True),"Pack",491,"free, after his kit"),(arms,"In his arms",200,"1 load, slow, no run"),(sledge,"Sledge",800,"4 loads"),(msled,"Motor sled with a rack",800,"4 loads, faster. 1600 with the sledge in tow"),(crawl,"Crawler",2400,"12 loads")):
    R(30,y,1050,y+146,TILE); fn(50,y+22); T(310,y+10,n,30,INK,True); R(310,y+56,310+v*.25,y+86,WARM,4); T(322+v*.25,y+52,str(v),28,WARM,True); T(310,y+98,t,26,DIM); y+=158
y+=20
T(40,y,"Three trips",38,WARM,True); y+=52
def trips(title,note,rows,full):
    global y
    h=100+len(rows)*76; R(30,y,1050,y+h,TILE); T(56,y+12,title,32,INK,True); T(56,y+56,note,26,DIM)
    for i,(n,k,m,c) in enumerate(rows):
        yy=y+98+i*76; T(56,yy,n,27); T(700,yy,"%d trip%s, %g min"%(k,"" if k==1 else "s",m),27,c,True); R(56,yy+38,56+960*m/full,yy+54,c,3)
    y+=h+12
trips("1. The first big tree","8 logs, 130 m away",(("On foot, a log in his arms",8,27,RED),("Sledge",2,7,WARM)),27)
trips("2. A wreck","All the small loot and 40 metal, 600 m away",(("Pack only",2,24,RED),("Sledge and pack",1,12,WARM)),24)
trips("3. Stone for a wall 10 m long","60 blocks, 300 m away",(("Pack only",3,18,RED),("Sledge and pack",1,7,WARM),("Motor sled and pack",1,2.5,COLD),("Crawler and pack",1,4.5,COLD)),18)
y=P(40,y,"Flat ground, 0.2 m of loose snow. Cutting, mining and rests not counted. A day is 30 min: 20 light, 10 night.",25,1000,DIM)+8
y=P(40,y,"From 800 m the same wall takes 48 min on foot and 18 min with the sledge. Only the sledge fits in the 20 min of light.",28,1000)+22
T(40,y,"At home: a storage box",38,WARM,True); y+=54
R(30,y,1050,y+150,TILE); crate(66,y+34,1.5)
yy=P(240,y+16,"24 places, no weight limit.",28,780,INK,True); P(240,yy+4,"The bench and building use what is in boxes within 5 m. One key puts away what the box already holds.",27,780); y+=176
T(40,y,"To decide",38,WARM,True); y+=54
for q,a in (("1. Not answered yet: 40 places, instead of the 30 agreed on 16 December?","Yes. Two wrecks already use 29 of 30."),("2. Over 500: slow walk, no run, jump, dodge or climb, no stamina back, and a top at 600?","Yes. Without a low top, the sledge hardly matters."),("3. No weight for clothes, his two guns and his tool?","Yes. Better gear should never shrink the pack."),("4. What he leaves in a wreck stays until he comes back?","Yes. Then leaving metal is a plan, not a loss."),("5. Only metal and stone are heavy on purpose?","Yes. They are what the sledge is for.")):
    y=P(40,y,q,29,1000,INK,True); y=P(40,y,"My answer: "+a[0].lower()+a[1:],27,1000,DIM)+12
print(y); im.crop((0,0,W*S,int((y+30)*S))).resize((W,int(y+30)),Image.LANCZOS).save("SYS-CARRY-1_sheet.png")
