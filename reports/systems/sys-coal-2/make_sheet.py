import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
WOODC=(190,140,92); NIGHT=(30,40,62); GRN=(120,176,140); DAYC=(92,108,124); COALC=(20,22,25)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
def flame(x,yb,h):
    w=h*.62; G([(x,yb),(x-w/2,yb-h*.3),(x-w*.28,yb-h*.62),(x-w*.12,yb-h*.5),(x+w*.05,yb-h),(x+w*.3,yb-h*.55),(x+w*.5,yb-h*.28)],WARM); G([(x,yb),(x-w*.22,yb-h*.22),(x,yb-h*.5),(x+w*.24,yb-h*.2)],(255,226,150))
def logs(x,yb):
    for dx,dy in((-28,0),(28,0)):
        E(x+dx-26,yb+dy-30,x+dx+26,yb+dy+4,WOODC); E(x+dx-13,yb+dy-21,x+dx+13,yb+dy-5,(226,186,136))
def crate(x,yb):
    for i,(dx,dy) in enumerate(((-44,-58),(-18,-66),(10,-62),(36,-57))): G([(x+dx-17,yb+dy+12),(x+dx-12,yb+dy-9),(x+dx+5,yb+dy-15),(x+dx+18,yb+dy-3),(x+dx+13,yb+dy+14)],COALC); L([(x+dx-12,yb+dy-9),(x+dx+5,yb+dy-15)],2,GREY)
    R(x-66,yb-54,x+66,yb,WOODC,4); L([(x-66,yb-36),(x+66,yb-36)],3,(120,84,52)); L([(x-66,yb-18),(x+66,yb-18)],3,(120,84,52))
T(40,26,"Coal is a better fuel",52,INK,True); y=P(40,96,"Version 3. Counted, not played.",29,1000,DIM)+14
y0=y; y+=62; bad=("Coal lies near. He could have it on day two.","A calm night at home then asks nothing of him.","A clever player gets a week from one crate.","A fire that goes out unseen at dusk kills in 3.4 minutes.","Mining is not designed. The sledge takes only logs today."); R(30,y0,1050,y0+62+len(bad)*42+14,TILE); T(56,y0+12,"The weak points",32,RED,True)
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+6
y=y0+62+len(bad)*42+50; H1("The two fuels")
for i,(n,p,h,rows) in enumerate((("Wood, 2 logs",logs,84,(("Burns","6 min in a good hut"),("Heat","+29"),("Feed it","Dusk and once more"))),("Coal, 1 crate",crate,102,(("Burns","89 min in a good hut"),("Heat","+35"),("Feed it","Every 3 days"))))):
    x=30+i*518; R(x,y,x+502,y+330,TILE); T(x+24,y+14,n,31,INK,True); p(x+130,y+160); flame(x+330,y+160,h)
    for j,(a,b) in enumerate(rows): T(x+24,y+186+j*44,a,28,DIM); T(x+160,y+184+j*44,b,30,WARM if i else INK,True)
y+=366; H1("Three days and nights"); y=P(40,y,"Each mark is one time he feeds the fire.",27,1000,DIM)+14
x0,k=150,9.8
for n,marks,c in (("Wood",[20,27,50,57,80,87],WOODC),("Coal",[18],WARM)):
    T(40,y+24,n,30,INK,True)
    for q in range(3): R(x0+q*30*k,y,x0+(q*30+20)*k,y+84,DAYC,0); R(x0+(q*30+20)*k,y,x0+(q*30+30)*k,y+84,NIGHT,0)
    if n=="Coal": R(x0+18*k,y+56,x0+90*k,y+72,WARM,4)
    else:
        for q in range(3): R(x0+(q*30+20)*k,y+56,x0+(q*30+30)*k,y+72,WOODC,4)
    for m in marks: G([(x0+m*k-13,y+12),(x0+m*k+13,y+12),(x0+m*k,y+44)],INK)
    y+=100
for q in range(3): T(x0+(q*30+6)*k,y,f"Day {q+1}",25,DIM); T(x0+(q*30+21.5)*k,y,"Night",25,DIM)
y+=48; y=P(40,y,"That is for a hut as tight as the crashed hull. Walls with gaps burn it faster. Then it can go out in the third night.",27,1000,DIM)+30
H1("The fire tells him"); y=P(40,y,"Example: coal with 17 minutes left at dusk, and a small gap in the wall.",27,1000,DIM)+14
def hut(x,yb,gap,storm):
    R(x+8,yb-88,x+20,yb,WOODC,2); R(x+150,yb-88,x+162,yb-52 if gap else yb,WOODC,2); G([(x-6,yb-86),(x+85,yb-136),(x+176,yb-86)],WOODC); flame(x+85,yb,56)
    if storm:
        for i,q in enumerate((-66,-44,-22)): L([(x+200+i*8,yb+q),(x+256+i*8,yb+q)],5,(150,190,215)); G([(x+196+i*8,yb+q),(x+208+i*8,yb+q-8),(x+208+i*8,yb+q+8)],(150,190,215))
    L([(x-10,yb+3),(x+270,yb+3)],4,GREY)
for i,(t,g,s,w,c) in enumerate((("An ordinary night comes",1,0,"Lasts the night",GRN),("A blizzard comes tonight",1,1,"Will not last the night",RED),("He closes the gap",0,1,"Lasts the night",GRN))):
    x=30+i*344; R(x,y,x+332,y+290,TILE); T(x+18,y+14,t,25,INK,True); hut(x+34,y+212,g,s); T(x+18,y+238,w,26,c,True)
y+=306; y=P(40,y,"It counts the fuel on the fire, the walls, and tonight's wind. It counts again when one of them changes.",28,1000,INK)+10
y=P(40,y,"\"Lasts the night\" is about the fire, not about him. Behind bad walls he can still freeze.",27,1000,RED)+30
H1("What the extra heat gives"); T(560,y,"Wood",26,DIM); T(810,y,"Coal",26,DIM); y+=40
for a,b,c,cb,cc in (("Closed hut","Warm","Warm",GRN,GRN),("Bad walls","Warmth 24","Stays full",WARM,GRN),("No walls","Dead, 7.6 min","Loses 28 health",RED,WARM),("Highest safe camp","150 m","225 m",INK,INK)):
    R(30,y,1050,y+58,TILE,8); T(52,y+11,a,28,INK,True); T(560,y+11,b,28,cb,True); T(810,y+11,c,28,cc,True); y+=66
y+=32; H1("When he gets it")
xs=[30,238,446,654,862]
for i,(a,b) in enumerate((("Wood nights","He feeds the fire"),("First raid","A part. A wood turret"),("Pickaxe","Needs that part"),("Coal","4 crates on a sledge"),("Quiet fire","The turret keeps up"))):
    R(xs[i],y,xs[i]+188,y+150,TILE); P(xs[i]+14,y+14,a,27,170,WARM if i>2 else INK,True); P(xs[i]+14,y+62,b,25,164,DIM)
    if i: G([(xs[i]-17,y+62),(xs[i]-17,y+88),(xs[i]-3,y+75)],WARM)
y+=184; H1("What the night asks then")
for a,b in (("A calm night","Nothing. He earned it."),("Some nights","A raid, a scout at an open fire, or a blizzard through a gap in the wall."),("Away from home","Wood, walls and feeding, all over again.")): T(40,y,a,28,INK,True); y=P(330,y,b,28,710,DIM)+10
y+=28; H1("To decide")
for i,(q,a) in enumerate((("A third answer for wood: \"Lasts the night if you feed it\"?","My pick: yes. Without it a wood fire says \"Will not last\" every evening."),("If the weather is the reason, a second line: \"The wind will rise tonight\"?","My pick: yes. Other choice: the answer alone, without the reason."))): y=P(40,y,f"{i+1}. {q}",30,1000,INK,True)+2; y=P(76,y,a,28,960,WARM)+14
im=im.crop((0,0,im.width,int(y+26)*S)).resize((1080,int(y+26)),Image.LANCZOS); im.save(HERE+"/SYS-COAL-2_sheet.png"); print(im.size)
