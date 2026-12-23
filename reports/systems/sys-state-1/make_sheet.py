src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=8600"))
sg=Image.open("../../ui/ui-top-2/4_states_3_6_10.png").convert("RGB")
POS={"burning":(60,617),"frost":(320,617),"heavy":(580,617),"breath":(840,617),"oiled":(60,832),"wet":(320,832),"inj":(580,832),"wanted":(840,832),"fed":(60,1047),"heated":(320,1047),"shelter":(580,1047)}
def sign(k,x,y,z=104):
    a,b=POS[k]; im.paste(sg.crop((a,b,a+134,b+134)).resize((int(z*S),int(z*S)),Image.LANCZOS),(int(x*S),int(y*S)))
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def bl(ls,dot=COLD,z=28,step=44):
    global y
    for t in ls: E(61,y+15,71,y+25,dot); T(86,y,t,z); y+=step
def X(x,y,z): L([(x,y),(x+z,y+z)],7,RED); L([(x+z,y),(x,y+z)],7,RED)
T(40,26,"Every state he can be in",50,INK,True)
y=P(40,96,"A proposal. My answer: eight signs. The rest he already sees somewhere else.",29,1000,DIM)+14
R(30,y,1050,y+346,TILE); T(56,y+12,"The risks",32,RED,True); y+=60
bl(("Eight signs are many to learn. They have no names on the screen.","Two changes to the layout you approved: questions 5 and 6.","Oiled does nothing by itself. It is only a warning.","Over 500 and out of breath is a trap: he must drop something.","The hot meal warms him, but its sign is not beside the number.","Wet can show no clock. It depends on the fire he finds."),RED); y+=36
def row(k,name,c,a,b,e):
    global y
    R(30,y,1050,y+168,TILE); sign(k,50,y+32); T(178,y+12,name,33,c,True)
    T(178,y+58,a,27); T(178,y+92,b,27); T(178,y+126,e,27,DIM); y+=180
H1("In the row, worst first")
row("burning","Burning",RED,"In a fire: up to 10 health a second.","Oiled and lit: 8 a second for 5 s, and it follows him.","Ends: step out. If oiled: dive in snow, or water.")
row("frost","Frostbite",RED,"Warmth is empty. Health falls: 2.3 a second at -15.","Fire and food cannot heal him.","Ends: warm again. No lasting injury.")
row("oiled","Oiled",INK,"He stood in an oil pool.","One touch of flame, or one spark, sets him on fire.","Ends: after 90 s. Water does not wash it off.")
row("heavy","Too heavy",INK,"Over 500. No run, jump or dodge.","No stamina comes back. Climbing costs double.","Ends: at 500 or less.")
row("fed","Fed, hot or cold",WARM,"Hot tin: +4 degrees, stamina and health, 90 s.","Cold tin: stamina and less health, no warmth, 45 s.","Ends: with its clock. Steam on the sign = hot.")
y+=8
H1("Beside the feels-like number")
row("wet","Wet",COLD,"River: -7.5 degrees. Fallen in a hole: -11.","Dry at a good fire: river 19 s, hole 28 s. In the open: minutes.","Ends: dry.")
row("heated","Heated",WARM,"+8 degrees at a weak fire, +17 at a good one.","Stamina twice as fast. He heals. He dries.","Ends: away from the fire.")
row("shelter","Sheltered",INK,"Half of the wind or more is blocked.","It only takes away the wind's cold. It gives no heat.","Ends: back in the wind.")
y+=8
H1("The open pack shows the number as a sum")
R(30,y,1050,y+150,TILE); x=52
for a,b,c in (("air","-8",COLD),("wind","-6",COLD),("fire","+17",WARM),("meal","+4",WARM),("wet","-11",COLD)):
    T(x,y+22,b,44,c,True); T(x,y+88,a,27,DIM); x+=158
T(x-6,y+22,"= -4",44,INK,True); T(x-6,y+88,"feels like",27,DIM); y+=170
H1("When two meet")
def two(a,b,t1,t2):
    global y
    R(30,y,1050,y+136,TILE); sign(a,50,y+16); T(166,y+42,"+",42,DIM,True)
    if b=="cold": T(208,y+44,"cold",36,COLD,True)
    elif b=="snow": T(208,y+44,"snow",36,INK,True)
    else: sign(b,206,y+16)
    T(340,y+24,t1,29,INK,True); T(340,y+70,t2,27,DIM); y+=148
two("wet","cold","-15 becomes -26","Warmth lasts 37 s, not 64.")
two("wet","heated","Dry in 19 s from the river, 28 s from a hole","The race is to reach the fire.")
two("oiled","burning","He is on fire: 40 health","Warming himself 2 m away is safe.")
two("burning","snow","A dive puts it out","Not when out of stamina, or over 500.")
two("heated","shelter","They add","The hull with a fed fire: the night he survives.")
y+=8
H1("Signs I would cut")
R(30,y,1050,y+318,TILE); y+=18
for k,a,b in (("breath","Out of breath","The stamina glass says it, if it also shows on the ground."),("inj","Injector cooling","It has its own clock by the gun."),("wanted","Wanted","The Watcher's light and mark say it.")):
    sign(k,50,y,84); X(58,y+8,68); T(166,y+6,a,30,INK,True); T(166,y+46,b,27,DIM); y+=98
y+=18
R(30,y,1050,y+176,TILE); y=P(56,y+16,"Never add: hunger, thirst, tiredness, bleeding, broken leg, poison, illness, too hot.",29,960,INK,True)
P(56,y+6,"Each one is a chore with its own cure.",27,960,DIM); y+=86
H1("To decide")
for q,a in (("1. Does fire follow him only when he is oiled?","Yes. A dry man burns only while he stands in the fire, as today."),("2. Is frostbite over as soon as he is warm again?","Yes. It already costs health."),("3. May the \"out of breath\" sign go?","Yes, if the stamina glass also shows on the ground. You approved it for climbing only."),("4. Does oil on him wear off after 90 s, with nothing to wash it off?","Yes. It then matters for one fight, not a whole trip."),("5. May heated and sheltered move from the row to the number?","Yes. They explain the number. You approved them in the row."),("6. May bad signs come first in the row?","Yes. Danger is then always in the same corner. The price: fed moves when a bad sign appears.")):
    y=P(40,y,q,30,1000,INK,True); y=P(40,y,"My answer: "+a[0].lower()+a[1:],28,1000,DIM)+14
P(40,y,"Signs: UI Designer, UI-TOP-2. Numbers: some from the game's code, some first tries; the page says which.",24,1000,DIM); y+=70
im=im.crop((0,0,W*S,int(y+16)*S)).resize((W,int(y+16)),Image.LANCZOS); im.save("SYS-STATE-1_sheet.png"); print(y,H)
import sys
if len(sys.argv)>1:
    n=0
    for t in range(0,im.height,1500): im.crop((0,t,W,min(t+1500,im.height))).save(sys.argv[1]+f"/w{n}.png"); n+=1
