src=open("../sys-vehicle-1/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Vehicles"')].replace("H=8200","H=6200"))
def crate(x,y,s=1): R(x,y,x+84*s,y+60*s,(120,92,64),4); L([(x+4,y+20*s),(x+84*s-4,y+20*s)],3,(80,60,42)); L([(x+4,y+40*s),(x+84*s-4,y+40*s)],3,(80,60,42))
def man(x,y,pack=False): E(x+30,y,x+58,y+28,INK); R(x+30,y+32,x+58,y+78,INK,6); L([(x+38,y+76),(x+32,y+118)],9,INK); L([(x+50,y+76),(x+58,y+118)],9,INK); pack and R(x+8,y+34,x+30,y+74,WARM,6)
T(40,26,"What he can carry",52,INK,True)
y=P(40,96,"Decided: stacks and a weight limit, like Valheim. The pack is small, and hauling solves it. All numbers here are proposals.",29,1000,DIM)+14
R(30,y,1050,y+306,TILE); T(56,y+12,"The problems first",32,RED,True)
yy=P(56,y+58,"Today's sledge takes only logs: 4 logs make 32 sticks. His pack has room for 68. So the sledge needs crates.",28,960)
yy=P(56,yy+8,"On the crash night the limit changes nothing. That wood is carried one piece at a time.",28,960)
P(56,yy+8,"If pulling the sledge is dull, the limit will only annoy.",28,960); y+=332
T(40,y,"The pack",38,WARM,True); y+=52
R(30,y,1050,y+270,TILE); man(60,y+30,True)
bx,bw=210,800; u=bw/75
R(bx,y+70,bx+16*u,y+124,GREY,0); R(bx+16*u,y+70,bx+50*u,y+124,WARM,0); R(bx+50*u,y+70,bx+75*u,y+124,RED,0)
T(bx+8,y+82,"His kit 16",25,BG,True); T(bx+16*u+90,y+80,"Free 34",28,BG,True); T(bx+50*u+44,y+80,"Too heavy",28,BG,True)
for v in (50,75): T(bx+v*u-16,y+30,str(v),28,INK,True)
P(bx,y+146,"Up to 50: no cost at all. Over 50: slow walk, no run, jump, dodge or climb, and no stamina back. At 75 nothing more goes in.",27,810); y+=290
T(40,y,"What things weigh",38,WARM,True); y+=54
rows=(("Stick",.5,50),("Metal",2,20),("Stone block",5,10),("Component",.5,20),("Core",5,1),("Tin of food",1,5),("Ration bar",.3,10),("Injector",.5,2),("Rifle",4,1),("Rifle magazine",.5,6),("Machine gun",10,1),("Made clothes",5,1))
h=64+len(rows)*42; R(30,y,1050,y+h,TILE)
for x,t in ((56,"Item"),(400,"One weighs"),(640,"In one place"),(850,"Full place")): T(x,y+12,t,26,DIM)
for i,(n,w,s) in enumerate(rows):
    yy=y+52+i*42; T(56,yy,n,28); T(400,yy,"%g"%w,28,INK,True); T(640,yy,str(s),28); T(850,yy,"%g"%(w*s),28,WARM,True)
y+=h+10; y=P(40,y,"The page has all 39. Logs and crates never go in the pack.",26,1000,DIM)+22
T(40,y,"The answer: haul it",38,WARM,True); y+=52
y=P(40,y,"One load is 35: a log, a crate or an oil can. A crate holds 70 sticks, 17 metal or 7 stone blocks.",28,1000,DIM)+10
def arms(x,y): man(x+20,y-4); crate(x+84,y+36,.8)
def tow(x,y): msled(x-20,y-6); 
for fn,n,v,t in ((lambda x,y: man(x+50,y-6,True),"Pack",34,"free, after his kit"),(arms,"In his arms",35,"1 load, slow, no run"),(sledge,"Sledge",140,"4 loads"),(msled,"Motor sled with a rack",140,"4 loads, faster. 280 with the sledge in tow"),(crawl,"Crawler",420,"12 loads")):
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
trips("2. A wreck","133 weight of finds, 600 m away",(("Pack only",4,48,RED),("Pack and a crate in his arms",2,30,GREY),("Sledge and pack",1,13,WARM)),48)
trips("3. Stone for a wall 10 m long","80 blocks, 800 m away",(("Pack only",14,224,RED),("Sledge and pack",3,53,WARM),("Motor sled on coal",3,16,COLD),("Crawler",1,9,COLD)),224)
y=P(40,y,"Flat ground, 0.2 m of loose snow. Cutting, mining and rests not counted. A game day is 20 min.",25,1000,DIM)+8
y=P(40,y,"53 minutes is too long for a first wall, so the first stone should lie nearer: at 300 m it is 21.",28,1000)+22
T(40,y,"At home: a storage box",38,WARM,True); y+=54
R(30,y,1050,y+150,TILE); crate(66,y+34,1.5)
yy=P(240,y+16,"24 places, no weight limit.",28,780,INK,True); P(240,yy+4,"The bench and building use what is in boxes within 5 m. One key puts away what the box already holds.",27,780); y+=176
T(40,y,"To decide",38,WARM,True); y+=54
for q,a in (("1. Limit 50, with everything on him counted?","Yes. 34 stays free with a normal kit."),("2. Over it: slow, no run, no climb, and a top at 75?","Yes. Without the top, the sledge hardly matters."),("3. Is the crate the next hauling thing to build?","Yes. Then the sledge can carry anything."),("4. Bench and building use boxes within 5 m?","Yes. It removes the dullest carrying.")):
    y=P(40,y,q,29,1000,INK,True); y=P(40,y,"My answer: "+a[0].lower()+a[1:],27,1000,DIM)+12
print(y); im.crop((0,0,W*S,int((y+30)*S))).resize((W,int(y+30)),Image.LANCZOS).save("SYS-CARRY-1_sheet.png")
