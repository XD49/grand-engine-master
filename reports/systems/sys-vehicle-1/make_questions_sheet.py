src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=8600"))
SNOW=(70,79,88)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def bl(ls,dot=COLD,z=28,step=44):
    global y
    for t in ls: E(61,y+15,71,y+25,dot); T(86,y,t,z); y+=step
def man(x,y,c=INK): E(x-7,y-50,x+7,y-36,c); L([(x,y-36),(x,y-17)],8,c); L([(x,y-17),(x-7,y)],5,c); L([(x,y-17),(x+7,y)],5,c)
def flame(x,y,s=.5): G([(x,y-60*s),(x+20*s,y-20*s),(x+12*s,y),(x-12*s,y),(x-20*s,y-22*s)],WARM)
def bug(x,y,c=RED): E(x-13,y-20,x+13,y-6,c); [L([(x+k*7,y-12),(x+k*13,y)],2.5,c) for k in (-1,0,1)]
def sledge(x,y,c=INK): L([(x-34,y),(x+30,y),(x+40,y-10)],5,c); [L([(x+k,y),(x+k,y-12)],4,c) for k in (-22,18)]; R(x-32,y-18,x+32,y-11,c,2)
def sled(x,y,c=INK): R(x-40,y-14,x+10,y,GREY,7); G([(x-36,y-14),(x-30,y-32),(x+4,y-32),(x+22,y-46),(x+30,y-26),(x+46,y-14)],c); L([(x+18,y-2),(x+50,y-2),(x+58,y-10)],5,GREY)
def crawler(x,y,c=INK): R(x-58,y-24,x+58,y,GREY,12); [E(x+k-8,y-20,x+k+8,y-4,BG) for k in (-40,-14,14,40)]; R(x-54,y-58,x+54,y-24,c,5); R(x+4,y-84,x+48,y-56,c,5); R(x+14,y-78,x+42,y-62,BG,2)
def car(x,y): L([(x,y-34),(x,y-22)],5,GREY); R(x-34,y-22,x+34,y+14,INK,7); R(x-24,y-14,x-4,y,WARM,2); R(x+4,y-14,x+24,y,WARM,2)
def train(x,y): R(x-60,y-34,x-4,y-6,INK,4); R(x-24,y-50,x-4,y-30,INK,3); R(x+4,y-28,x+60,y-6,GREY,3); [E(x+k-6,y-10,x+k+6,y+2,DIM) for k in (-48,-18,18,46)]
def q(n,ask,ans,cost,h,draw):
    global y
    y=P(40,y,n+". "+ask,31,1000,INK,True)+6; R(30,y,1050,y+h,TILE); draw(y); y+=h+10
    y=P(40,y,"My answer: "+ans,29,1000,WARM,True); y=P(40,y,"The price: "+cost,27,1000,DIM)+26
T(40,26,"Vehicles: what is left to decide",50,INK,True)
y=P(40,96,"Five questions now. The rest can wait, or I would just do it.",29,1000,DIM)+14
R(30,y,1050,y+302,TILE); T(56,y+12,"The risks",32,RED,True); y+=60
bl(("You have not driven anything yet. The answers come without feel.","The hauler gets stuck pulling the sledge up 12 degrees. It needs more pull.","Most answers need coal, and coal mining is not designed.","Before the monorail, no vehicle climbs a mountain.","How much of the map a sled can reach is not measured."),RED); y+=36
H1("Decide now")
def d1(t):
    g=t+290; L([(50,g),(400,g)],5,SNOW); L([(60,g-6),(340,g-6)],4,GREY); train(190,g-6); G([(340,g),(400,g-96),(400,g)],SNOW)
    T(56,t+16,"Ground train",29,INK,True); T(56,t+54,"Nearly flat ground only",26,DIM)
    G([(560,g),(960,t+150),(1030,t+150),(1030,g)],SNOW)
    pts=[]
    for x in (600,720,840,950):
        s=g-(x-560)*(g-t-150)/400; L([(x,s),(x,s-66)],7,GREY); pts.append((x,s-66))
    L(pts,4,INK); car(780,(pts[1][1]+pts[2][1])/2+36)
    T(560,t+16,"Hanging monorail",29,INK,True); T(560,t+54,"600 m up in 3 min",26,DIM)
q("1","Is the last step a hanging monorail, not the ground train?","yes. It is the only one that climbs.","no driving over the enemy, no long trains, small loads. 2.2 km takes 148 loads to build. One broken pylon stops the line. He climbs it on foot first.",312,d1)
def d2(t):
    g=t+120
    for x,f in ((110,sledge),(360,sled),(630,crawler),(920,car)): f(x,g if f is not car else g-26)
    for a in (195,455,745): L([(a,g-24),(a+50,g-24)],6,WARM); G([(a+48,g-38),(a+72,g-24),(a+48,g-10)],WARM)
    for x,s in ((60,"sledge"),(300,"motor sled"),(585,"crawler"),(860,"monorail")): T(x,t+134,s,27,INK,True)
    for x,s in ((160,"track drive"),(420,"heavy engine"),(706,"rail wheels")): T(x,t+20,s,25,WARM)
q("2","Does each vehicle bring home the part for the next one?","yes. Every vehicle then has a job from its first day.","each engine vehicle also takes metal and a core. He cannot skip a step.",184,d2)
def d3(t):
    g=t+150; G([(70,g-62),(150,g-112),(230,g-62)],INK); R(86,g-64,214,g,INK,2); sled(330,g); 
    for i,(s,c) in enumerate((("heat",WARM),("rack",COLD),("gun",RED))): R(420+i*98,g-60,508+i*98,g-10,c,6); T(432+i*98,g-54,s,26,BG,True)
    T(420,g-108,"choose here",28,INK,True); L([(740,g),(1030,g)],5,SNOW); sled(900,g-2); T(770,g-108,"not out here",28,DIM,True)
q("3","Are modules changed only at home?","yes. He plans the trip before he leaves.","a wrong choice lasts the whole trip.",176,d3)
def d4(t):
    g=t+176; L([(50,g),(1030,g)],5,SNOW); sled(250,g-2); flame(236,g-48,.5); bug(410,g-2); bug(450,g-2); bug(495,g-2)
    T(56,t+14,"Running: warm",28,INK,True); T(56,t+50,"they come from 40 m, with heater 60",26,DIM)
    sled(760,g-2,COLD); bug(980,g-2,GREY); T(620,t+14,"Switched off: cold",28,COLD,True); T(620,t+50,"they pass by",26,DIM)
q("4","Does a running engine draw machines, as a fire does?","yes. Speed then has a price.","he never drives in peace near machines.",200,d4)
def d5(t):
    g=t+150
    for x,h,s,n in ((120,"Wood fire","feed it about twice a night",2),(660,"Coal heater","burns until morning",1)):
        T(x+110,t+20,h,30,INK,True); T(x+110,t+62,s,27,DIM)
        if n==2: L([(x-40,g-6),(x+40,g-20)],12,GREY); L([(x-40,g-20),(x+40,g-6)],12,GREY); flame(x,g-18,1.1)
        else: R(x-36,g-90,x+36,g,GREY,6); R(x-20,g-52,x+20,g-18,WARM,3); R(x-8,g-116,x+8,g-88,GREY,2)
q("5","Do fires at home want coal too?","yes, as a comfort only. The wood fire keeps the plan you approved to try.","a coal heater ends the night feeding, and its tension.",170,d5)
H1("Decide after you have driven")
R(30,y,1050,y+26+6*76,TILE); y+=14
for a,b in (("6. Does a cold engine need time to start?","Start with yes: cold 25 s, warm 5 s."),("7. How many seats?","Start with sled 2, crawler 4."),("8. What does each module take from him?","Rack, plating, gun: weight. Heater, light: he is noticed."),("9. How many free places for modules?","Start with 1 to 4, by rarity."),("10. Is there a truck on wheels?","Not yet. Fast on packed snow, stuck in deep snow and on loose slopes."),("11. Does a skill level limit what he may drive, as with guns?","No. This leaves your weapon system. The heavy part is already the lock.")):
    T(56,y,a,28,INK,True); T(56,y+36,b,27,DIM); y+=76
y+=30
H1("I would just do these. Say no to stop one.")
T(40,y,"From what is decided",30,INK,True); y+=46
R(30,y,1050,y+26+4*44,TILE); y+=14
bl(("A higher level gives pull. The top speed never rises.","Machines never drop a vehicle or a module.","The crawler breaks pond ice. The sled crosses, if it is alone.","When something falls short, the game shows why.")); y+=28
T(40,y,"My own small rules, to try",30,INK,True); y+=46
R(30,y,1050,y+26+3*44,TILE); y+=14
bl(("It never breaks down by chance. He sees the cause.","Only whole loads go in the tank, no sticks.","Oil is the third fuel: goes farthest, burns if hit.")); y+=30
y=P(40,y,"Turret numbers wait until the first turret is built. All numbers here are first tries.",26,1000,DIM)+10
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("VEHICLE-QUESTIONS-1_sheet.png"); print(y,H)
import sys
if len(sys.argv)>1:
    n=0
    for t in range(0,im.height,1500): im.crop((0,t,W,min(t+1500,im.height))).save(sys.argv[1]+f"/v{n}.png"); n+=1
