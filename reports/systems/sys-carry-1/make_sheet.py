src=open("../sys-vehicle-1/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Vehicles"')].replace("H=8200","H=6200"))
def crate(x,y,s=1): R(x,y,x+84*s,y+60*s,(120,92,64),4); L([(x+4,y+20*s),(x+84*s-4,y+20*s)],3,(80,60,42)); L([(x+4,y+40*s),(x+84*s-4,y+40*s)],3,(80,60,42))
def man(x,y,pack=False): E(x+30,y,x+58,y+28,INK); R(x+30,y+32,x+58,y+78,INK,6); L([(x+38,y+76),(x+32,y+118)],9,INK); L([(x+50,y+76),(x+58,y+118)],9,INK); pack and R(x+8,y+34,x+30,y+74,WARM,6)
T(40,26,"What he can carry",52,INK,True)
y=P(40,96,"Decided: stacks and a weight limit, but never a pack that frustrates him. All numbers here are proposals.",29,1000,DIM)+14
R(30,y,1050,y+292,TILE); T(56,y+12,"The problems first",32,RED,True)
yy=P(56,y+58,"A bigger pack makes the sledge matter less. At a wreck it now saves half the time, not three quarters.",28,960)
yy=P(56,yy+8,"For sticks he never needs the sledge. Logs, stone and metal must make him want one.",28,960)
P(56,yy+8,"What a wreck holds is my guess.",28,960); y+=318
T(40,y,"The pack",38,WARM,True); y+=52
R(30,y,1050,y+316,TILE); man(60,y+30,True)
bx,bw=210,800; u=bw/150
R(bx,y+70,bx+5*u,y+124,GREY,0); R(bx+5*u,y+70,bx+100*u,y+124,WARM,0); R(bx+100*u,y+70,bx+150*u,y+124,RED,0)
T(bx+38*u,y+80,"Free 95",28,BG,True); T(bx+100*u+54,y+80,"Too heavy",28,BG,True); T(bx-4,y+30,"Kit 5",26,DIM)
for v in (100,150): T(bx+v*u-24,y+30,str(v),28,INK,True)
yy=P(bx,y+140,"40 places: 10 on the bar, 30 in the pack.",28,810,INK,True)
yy=P(bx,yy+4,"Clothes, his two guns and his tool have no weight.",27,810)
P(bx,yy+4,"Up to 100: no cost at all. Over 100: slow walk, no run, jump, dodge or climb, and no stamina back. At 150 nothing more goes in.",27,810); y+=342
T(40,y,"Does he ever have to drop loot?",38,WARM,True); y+=54
R(30,y,1050,y+392,TILE)
for i,(n,v) in enumerate((("A typical first day",75),("The same day, and one wreck's small loot",98),("A long trip and one wreck's small loot",48),("The same trip, and a second wreck's",88))):
    yy=y+16+i*92; T(56,yy,n,27); T(800,yy,"%d of 100"%v,27,WARM,True); R(56,yy+42,1016,yy+62,BG,4); R(56,yy+42,56+9.6*v,yy+62,WARM,4)
y+=406; y=P(40,y,"Small loot: no, in these four examples. They leave out the wrecks' metal.",28,1000,INK,True)+14
R(30,y,1050,y+376,TILE); T(56,y+12,"Metal: he must leave some",32,RED,True); yy=y+62
for t in ("One wreck has 40 metal. It weighs 160, so it can never all fit.","He takes all the small loot and 17 metal. The pack shows 97 of 100.","The other 23 waits there. He fetches it on foot, or with the sledge and 3 crates.","Still a problem: if he takes the metal first, he may have to put 6 down for better finds.","My fix: holding F takes the small things first."): yy=P(56,yy,t,28,960)+8
y+=398
T(40,y,"What things weigh",38,WARM,True); y+=54
rows=(("Stone block",7,10),("Metal",4,20),("Core",5,1),("Spare rifle",4,1),("Tin of food",1,10),("Stick",.3,50),("Rifle magazine",.5,6),("Injector",.5,2),("Flare",.5,10),("Ration bar",.3,20),("Component",.3,50),("Powder",.2,50))
h=64+len(rows)*42; R(30,y,1050,y+h,TILE)
for x,t in ((56,"Item"),(400,"One weighs"),(640,"In one place"),(850,"Full place")): T(x,y+12,t,26,DIM)
for i,(n,w,s) in enumerate(rows):
    yy=y+52+i*42; c=RED if i<2 else INK; T(56,yy,n,28,c); T(400,yy,"%g"%w,28,c,True); T(640,yy,str(s),28); T(850,yy,"%g"%(w*s),28,WARM,True)
y+=h+10; y=P(40,y,"In red: too heavy to carry in number, on purpose. The page has all 39 items. Logs and crates never go in the pack.",26,1000,DIM)+22
T(40,y,"The answer: haul it",38,WARM,True); y+=52
y=P(40,y,"One load is 35: a log, a crate or an oil can. A crate holds 8 metal, 5 stone blocks or 116 sticks. The pack always comes along.",28,1000,DIM)+10
def arms(x,y): man(x+20,y-4); crate(x+84,y+36,.8)
def tow(x,y): msled(x-20,y-6); 
for fn,n,v,t in ((lambda x,y: man(x+50,y-6,True),"Pack",95,"free, after his kit"),(arms,"In his arms",35,"1 load, slow, no run"),(sledge,"Sledge",140,"4 loads"),(msled,"Motor sled with a rack",140,"4 loads, faster. 280 with the sledge in tow"),(crawl,"Crawler",420,"12 loads")):
    R(30,y,1050,y+146,TILE); fn(50,y+22); T(310,y+10,n,30,INK,True); R(310,y+56,310+v*1.45,y+86,WARM,4); T(322+v*1.45,y+52,str(v),28,WARM,True); T(310,y+98,t,26,DIM); y+=158
y+=20
T(40,y,"Three trips",38,WARM,True); y+=52
def trips(title,note,rows,full):
    global y
    h=100+len(rows)*76; R(30,y,1050,y+h,TILE); T(56,y+12,title,32,INK,True); T(56,y+56,note,26,DIM)
    for i,(n,k,m,c) in enumerate(rows):
        yy=y+98+i*76; T(56,yy,n,27); T(700,yy,"%d trip%s, %d min"%(k,"" if k==1 else "s",m),27,c,True); R(56,yy+38,56+960*m/full,yy+54,c,3)
    y+=h+12
trips("1. The first big tree","8 logs, 130 m away",(("On foot, a log in his arms",8,27,RED),("Sledge",2,7,WARM)),27)
trips("2. A wreck","All the small loot and 40 metal, 600 m away",(("Pack only",2,24,RED),("Sledge and pack",1,13,WARM)),24)
trips("3. Stone for a wall 10 m long","60 blocks, 300 m away",(("Pack only",5,30,RED),("Sledge and pack",2,14,WARM),("Motor sled and pack",2,5,COLD),("Crawler and pack",1,5,COLD)),30)
y=P(40,y,"Flat ground, 0.2 m of loose snow. Cutting, mining and rests not counted. A game day is 20 min.",25,1000,DIM)+8
y=P(40,y,"The first stone should lie near. From 800 m the same wall takes 35 min with the sledge.",28,1000)+22
T(40,y,"At home: a storage box",38,WARM,True); y+=54
R(30,y,1050,y+150,TILE); crate(66,y+34,1.5)
yy=P(240,y+16,"24 places, no weight limit.",28,780,INK,True); P(240,yy+4,"The bench and building use what is in boxes within 5 m. One key puts away what the box already holds.",27,780); y+=176
T(40,y,"To decide",38,WARM,True); y+=54
for q,a in (("1. Limit 100 and 40 places?","Yes. The small loot of two wrecks fits in one trip."),("2. No weight for clothes, his two guns and his tool?","Yes. Better gear should never shrink the pack."),("3. Only metal and stone are heavy on purpose?","Yes. They are what the sledge is for."),("4. Is the crate the next hauling thing to build?","Yes. Without it, the sledge carries only logs."),("5. Bench and building use boxes within 5 m?","Yes. It removes the dullest carrying.")):
    y=P(40,y,q,29,1000,INK,True); y=P(40,y,"My answer: "+a[0].lower()+a[1:],27,1000,DIM)+12
print(y); im.crop((0,0,W*S,int((y+30)*S))).resize((W,int(y+30)),Image.LANCZOS).save("SYS-CARRY-1_sheet.png")
