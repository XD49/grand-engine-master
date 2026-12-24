import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
GRN=(120,176,140); SNOW=(196,206,216); SNOW2=(170,182,194); DK=(44,50,57); PRN=(120,132,146)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
def tag(x,yy,t,c=INK):
    w=d.textlength(t,font=f(25,True))/S; R(x-w/2-12,yy,x+w/2+12,yy+40,DK,8); T(x-w/2,yy+3,t,25,c,True)
def mach(x,yy): E(x-11,yy-22,x+11,yy-2,(70,60,56)); L([(x-9,yy-4),(x-14,yy+6)],3,(70,60,56)); L([(x+9,yy-4),(x+14,yy+6)],3,(70,60,56)); E(x-3,yy-16,x+3,yy-10,RED)
T(40,26,"More to do than the core",52,INK,True); y=P(40,96,"A proposal for tier 1. Not played. First the raid must be fun.",29,1000,DIM)+14
y0=y; y+=62; bad=("Both picks can end in shooting. Nothing calm is added.","Machine parts have no use in the game yet.","Machines far away leave no trail today.","Wrecks get dull if they are all alike."); R(30,y0,1050,y0+62+len(bad)*42+14,TILE); T(56,y0+12,"The weak points",32,RED,True)
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+6
y=y0+62+len(bad)*42+50; H1("A few days in tier 1")
m=y; R(30,m,1050,m+600,SNOW,12)
G([(620,m+60),(760,m+4),(1050,m+4),(1050,m+230),(880,m+210),(700,m+170)],SNOW2); G([(30,m+470),(200,m+430),(330,m+600),(30,m+600)],SNOW2)
import math
def dots(pts,c,gap=20,r=4):
    for (a,b),(a2,b2) in zip(pts,pts[1:]):
        n=max(1,int(math.hypot(a2-a,b2-b)/gap))
        for i in range(n): u=a+(a2-a)*i/n; v=b+(b2-b)*i/n; E(u-r,v-r,u+r,v+r,c)
# his way
way=(60,110,170)
dots([(190,m+300),(330,m+190),(430,m+150)],way,18,5); dots([(480,m+165),(490,m+212),(660,m+300),(820,m+375)],way,18,5); dots([(800,m+470),(620,m+440),(470,m+490)],way,18,5); dots([(345,m+470),(240,m+360)],way,18,5); dots([(230,m+280),(520,m+250),(800,m+230),(890,m+190)],RED,18,5)
# prints
for i in range(17):
    u=470+i*24; v=m+245+i*11.5; E(u-6,v-3,u+2,v+3,PRN); E(u-2,v+9,u+6,v+15,PRN)
# hut
G([(130,m+300),(190,m+250),(250,m+300)],(96,72,50)); R(142,m+300,238,m+352,(140,104,70),0); R(178,m+314,204,m+352,WARM,0); tag(190,m+364,"Home")
# wreck
G([(390,m+140),(420,m+96),(520,m+88),(560,m+120),(545,m+150),(400,m+160)],(92,100,108)); G([(420,m+96),(404,m+40),(436,m+40),(460,m+92)],(74,82,90)); tag(470,m+168-160,"1  Wreck")
# machines
for a,b in ((860,430),(895,452),(835,462),(880,480)): mach(a,m+b)
tag(870,m+500,"2  Tracks, a machine part")
# coal
G([(340,m+520),(370,m+460),(430,m+450),(470,m+520)],(110,118,126)); G([(362,m+492),(440,m+478),(448,m+496),(360,m+508)],(24,26,30)); tag(405,m+532,"3  Coal")
# sleeper
G([(860,m+150),(880,m+90),(960,m+84),(990,m+150)],(150,190,214)); E(908,m+104,940,m+136,WARM); tag(925,m+160,"4  The core",WARM)
y=m+622
for c,t in((way,"Days to get ready"),(PRN,"Machine prints"),(RED,"Then the core")):
    x={way:40,PRN:350,RED:640}[c]; E(x,y+8,x+18,y+26,c); T(x+30,y,t,26,INK)
y+=64; H1("The two picks")
for i,(n,rows) in enumerate((("Wrecks to visit",(("Gives","Powder, metal, one more thing"),("Need","Ammo. Every raid eats it"),("Again?","A blizzard uncovers new ones"),("Risk","Sometimes machines wait"),("Today","Only the crash site"))),("Tracks to follow",(("Gives","One machine part"),("Need","Pickaxe, later upgrades"),("Again?","New groups walk by day"),("Risk","They attack on sight"),("Today","Prints and drops are built"))))):
    x=30+i*518; R(x,y,x+502,y+326,TILE); T(x+24,y+14,n,31,WARM,True); yy=y+66
    for a,b in rows: T(x+24,yy,a,26,DIM); P(x+130,yy,b,26,360,INK); yy+=50
y+=362; H1("Why not fishing yet"); y=P(40,y,"There is no hunger, so nothing needs fish today. Its ice, line and fish must all be made. It fits when trips get long, from tier 2. Then it is the calm thing to do.",28,1000,INK)+30
H1("What only a core gives"); 
for a,b in (("Only a core","A gun that guards the base. The flashbang. Later the next tier's machines."),("Everything else","Warmth, ammo, food, healing, tools, the way up."),("The real gap","Little asks for a second trip. Only wood and powder run out.")): T(40,y,a,28,INK,True); y=P(330,y,b,28,710,DIM)+10
y+=28; H1("Three ideas of my own")
for a,b in (("A lookout","From high up at dusk he sees smoke and lights. He knows where to go tomorrow."),("The big piece","An engine in a wreck, too heavy to carry. He needs a sledge and a way."),("Thin ice","He leads machines onto it and they drown. No ammo spent.")): T(40,y,a,28,INK,True); y=P(330,y,b,28,710,DIM)+10
y+=28; H1("To decide")
for i,(q,a) in enumerate((("The Lead: wrecks and tracks as the two for tier 1?","My pick: yes. Other choice: wrecks and fishing."),("The director: does powder come only from wrecks?","My pick: yes. Other choice: machines drop it too."))): y=P(40,y,f"{i+1}. {q}",30,1000,INK,True)+2; y=P(76,y,a,28,960,WARM)+14
im=im.crop((0,0,im.width,int(y+26)*S)).resize((1080,int(y+26)),Image.LANCZOS); im.save(HERE+"/SYS-TODO-1_sheet.png"); print(im.size)
