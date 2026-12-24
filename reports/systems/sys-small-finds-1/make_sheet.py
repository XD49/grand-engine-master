import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')])
from PIL import Image as I2
GRN=(120,176,140); SNOW=(206,212,218); DK=(58,62,68)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
def pic(path,box,x,y,w,h):
    a=I2.open(path).convert("RGB").crop(box); r=max(w*S/a.width,h*S/a.height); a=a.resize((int(a.width*r)+1,int(a.height*r)+1),I2.LANCZOS); l=(a.width-w*S)//2; t=(a.height-h*S)//2
    im.paste(a.crop((l,t,l+w*S,t+h*S)),(int(x*S),int(y*S)))
A="../../art/"; PL=A+"art-plane-1/plane_pick.jpg"; S3=A+"art-sign-3/sheet.jpg"
def tree(x,y): R(x,y,x+320,y+190,SNOW,0); L([(x+160,y+160),(x+154,y+24)],12,DK); [L([(x+157,y+q),(x+157+d,y+q-24)],6,DK) for q,d in ((120,44),(96,-46),(70,34),(54,-30))]
def rock(x,y): R(x,y,x+320,y+190,SNOW,0); G([(x+80,y+160),(x+104,y+84),(x+168,y+58),(x+232,y+96),(x+250,y+160)],(98,104,112)); G([(x+104,y+84),(x+168,y+58),(x+232,y+96),(x+170,y+92)],(236,240,244)); [E(x+q,y+154,x+q+18,y+168,DK) for q in (40,62,268)]
def pond(x,y): R(x,y,x+320,y+190,SNOW,0); E(x+50,y+88,x+290,y+168,(150,172,190)); [L([(x+q,y+110-(q%3)*5),(x+q+(q%5)-2,y+58+(q%7)*4)],4,(134,112,70)) for q in range(58,130,9)]
T(40,26,"What each find gives",50,INK,True); y=P(40,96,"Tier 1. Counted, not played. Grey pictures: Art's drafts. Rock, tree and pond: my sketches.",27,1000,DIM)+16
bad=("By the third of a kind he knows what is in it.","The crash already holds ammo for one raid.","Far too much cloth: 15 pieces, and he needs 6.","Too many wrecks would flood him with ammo. Nature must fill the land.","The crash world has no reeds and no loose stones yet.","Tins, powder and metal have no use in the crash world yet.")
R(30,y,1050,y+62+len(bad)*44+14,TILE); T(56,y+12,"Weak points",30,RED,True); y+=62
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+8
y+=44
def row(items):
    global y
    for i,(f,n,g,e,c) in enumerate(items):
        x=30+i*344; R(x,y,x+332,y+420,TILE); f(x+6,y+6); T(x+18,y+206,n,27,INK,True); yy=P(x+18,y+244,g,25,300,INK); T(x+18,y+376,e,25,c,True)
    y+=436
H1("People made it: never empty")
row(((lambda x,y:pic(PL,(1620,1080,1960,1400),x,y,320,190),"Torn aircraft piece","2 metal, and a bag with 1 powder or 2 matches","Never empty",GRN),
(lambda x,y:pic(S3,(1240,2170,1650,2500),x,y,320,190),"Crate under a chute","1 powder, 1 tin. 3 cloth from the chute (not decided)","Never empty",GRN),
(lambda x,y:pic(S3,(960,570,1920,1075),x,y,320,190),"Dead soldier","1 cloth, and a powder, a tin, a ration bar or an injector","Never empty",GRN)))
row(((lambda x,y:pic(S3,(960,3260,1920,3770),x,y,320,190),"Mast, with the pilot","The flight suit. Only one","Never empty",GRN),
(lambda x,y:pic(PL,(0,960,680,1545),x,y,320,190),"Small wreck","Ten pieces of wood, a pistol, a place for the night","Never empty",GRN)))
bx=736; T(bx,y-400,"One thing he",29,WARM,True); T(bx,y-362,"uses up, always",29,WARM,True); P(bx,y-312,"Ammo, matches or food. Metal alone or cloth alone is not enough.",27,320,INK)
y+=30; H1("Nature made it: he sees from afar if it holds something")
row(((tree,"Single burnt tree","12 sticks when he cuts it, and kindling","Never empty",GRN),(rock,"Rock lump","Hides him from the Watcher. Some have 3 loose stones","2 of 3: only cover",WARM),(pond,"Frozen pond","6 reeds at the shore, or another find on the ice","Every second: no reeds",WARM)))
y+=30; H1("Is it worth the walk?")
for a,b in (("60 m aside and back","1.2 minutes, 6% of the light"),("In that time at home","about 15 sticks"),("So a find must hold","what he cannot chop"),("All finds together","powder for 8 magazines. A raid takes 8 to 10")): R(30,y,1050,y+60,TILE); T(56,y+12,a,28,INK,True); T(430,y+13,b,28,DIM); y+=68
y+=30; H1("To decide"); y=P(40,y,"May a rock or a pond hold nothing, if he can see that from afar?",30,1000,INK,True)+4
y=P(74,y,"My pick: yes. Then every bag and crate can keep its promise. Other choice: everything holds a little, also each rock.",28,960,WARM)+14
y=P(40,y,"Guesses: the amounts, and how many of each kind.",26,1000,DIM)
im=im.crop((0,0,im.width,int(y+26)*S)).resize((1080,int(y+26)),Image.LANCZOS); im.save("SYS-SMALL-FINDS-1_sheet.png"); print(im.size); im.save("C:/Users/User/AppData/Local/Temp/claude/s/642646032524/scratchpad/v.png")
