import sys
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=4600"))
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def bl(items,c,z=28,x=40):
    global y
    for t in items: E(x+1,y+13,x+11,y+23,c); y=P(x+26,y,t,z,1010-x-26)+4
ROCK=(92,100,110); SNOW=(214,222,230)
T(40,26,"The two cliffs",52,INK,True)
y=P(40,96,"A proposal. The cliff lines themselves are not decided yet.",29,1000,DIM)+14
R(30,y,1050,y+262,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
bl(("Today the first cliff costs 13 of 100 stamina. It is no test.","At the first cliff, gear changes very little.","Cold may stop him before the rock does.","A cliff top is nearly free safety from machines.","Nobody has tested that a shelf stops a fall."),RED,27,60)
y+=28; H1("The way up")
# side view
t=y; R(30,t,1050,t+520,(38,46,56)); b=t+500
G([(30,b),(30,t+440),(330,t+436),(352,t+396),(372,t+394),(392,t+354),(412,t+352),(432,t+312),(690,t+296),(712,t+296),(716,t+250),(728,t+248),(732,t+202),(744,t+200),(748,t+150),(1050,t+118),(1050,b)],ROCK)
for q in (((30,t+440),(330,t+436)),((352,t+396),(374,t+394)),((392,t+354),(414,t+352)),((432,t+312),(712,t+296)),((716,t+250),(730,t+248)),((732,t+202),(746,t+200)),((748,t+150),(1050,t+118))): L(list(q),7,SNOW)
def man(x,y,c=INK): E(x-6,y-40,x+6,y-28,c); L([(x,y-28),(x,y-13)],7,c); L([(x,y-14),(x-6,y)],4,c); L([(x,y-14),(x+6,y)],4,c)
man(110,t+436); G([(150,t+438),(178,t+406),(206,t+437)],(120,92,64)); T(66,t+358,"Home",27,INK,True)
man(343,t+398,WARM)
L([(700,t+158),(702,t+288)],3,(196,164,120)); L([(688,t+176),(690,t+288)],3,(196,164,120)); G([(700,t+180),(672,t+190),(700,t+204)],RED)
L([(640,t+298),(664,t+290)],8,DIM); E(664,t+282,676,t+294,DIM)
G([(604,t+300),(612,t+272),(620,t+300)],WARM)
T(210,t+300,"1. Bare hands",27,WARM,True); T(210,t+334,"25 m",25,INK)
T(446,t+206,"The gear lies here",27,COLD,True); T(446,t+240,"with a dead climber",24,INK)
T(766,t+190,"2. Gear only",27,COLD,True); T(766,t+224,"25 m, steep",25,INK)
T(56,t+20,"He sees the ropes from far,",27,INK); T(56,t+54,"on a wall he cannot climb.",27,INK)
y=t+540
H1("The first cliff, bare hands")
y=P(40,y,"Stamina for the whole 25 m. The full width is 100.",27,1000,DIM)+10
for n,v,c in (("Today",13,GREY),("My pick",25,WARM),("My pick, pack over 500",50,WARM),("My pick, blizzard",36,WARM),("Over 500 and blizzard",72,RED)):
    T(40,y+4,n,27,INK,True); R(400,y+6,980,y+40,(44,52,62),5); R(400,y+6,400+5.8*v,y+40,c,5); T(400+5.8*v+12,y+5,str(v),27,INK,True); y+=52
y=P(40,y+4,"Rested, he always makes it. Tired, he rests on a shelf. Over 500, rest gives nothing back: he starts with enough, or puts things down.",28,1000)+26
H1("What the gear changes")
R(30,y,1050,y+272,TILE); T(430,y+12,"Bare hands",27,DIM,True); T(740,y+12,"With gear",27,COLD,True)
for i,(a,b_,c) in enumerate((("Where he can climb","each 450 m","anywhere"),("The easy way costs","25","13"),("A steep wall of 6 m","cannot","35 to 48"),("Chased","finds a way up","up the nearest wall"),("The second cliff","cannot","yes, light"))):
    T(56,y+54+i*42,a,27,INK,True); T(430,y+54+i*42,b_,27); T(740,y+54+i*42,c,27,COLD,True)
y+=292; y=P(40,y,"Light means a pack up to 500. Over that he falls on the second cliff, in any weather, because rest gives nothing back.",27,1000,DIM)+26
H1("The gear")
bl(("Two ice axes, boot spikes and gloves, on a dead climber.","He puts it on and climbs that wall at once.","Three places, on different sides of home. Not placed yet.","A niche out of the wind, with a little dry wood for a fire."),COLD); y+=20
H1("How long his warmth lasts up there")
y=P(40,y,"An ordinary day, in made clothes, in the open, without a fire.",27,1000,DIM)+10
R(30,y,1050,y+186,TILE)
for x,s in ((520,"Seed 1"),(700,"Seed 2"),(880,"Seed 3")): T(x,y+12,s,26,DIM)
for i,(n,v) in enumerate((("Top of the first cliff",("3.3 min","1.8 min","3.1 min")),("Foot of the second",("2 min","1.4 min","2 min")),("Top of the second",("1.6 min","1.2 min","1.6 min")))):
    T(56,y+52+i*42,n,27,INK,True)
    for x,s in zip((520,700,880),v): T(x,y+52+i*42,s,27,INK if s[0]=="3" else RED)
y+=212
H1("Safe on top?")
y=P(40,y,"Machines climb 1.5 m. So my rule: a machine that cannot reach him for 15 seconds stops standing in his fire. It hides, goes round by a gate, or breaks his buildings. You liked high ground on 20 December, so this stays switched off until you say yes.",28,1000)+26
H1("To decide")
for q,a in (("1. Should the first cliff cost a quarter of his stamina, not an eighth?","My pick: yes. Tired or loaded, he must plan first."),("2. Does he find the gear on a dead climber under the second cliff, and use it at once?","My pick: yes. The other way: carry a part home and build it at the bench."),("3. Should machines that cannot reach him leave, and not stand and die?","My pick: yes. Else every cliff top is a free win. High ground still wins time. To keep it as it is, say no.")):
    y=P(40,y,q,30,1000,INK,True)+2; y=P(40,y,a,28,1000,WARM)+16
y=P(40,y+4,"Sums from the game's settings and Coder 6's climbing test. Not played.",24,1000,DIM)+20
assert y<4600; im=im.crop((0,0,W*S,int(y)*S)).resize((W,int(y)),Image.LANCZOS); im.save("SYS-CLIMB-1_sheet.png"); print(im.size)
if len(sys.argv)>1:
    n=-(-im.size[1]//1500); o=Image.new("RGB",(W*n,1500))
    for i in range(n): o.paste(im.crop((0,i*1500,W,min(im.size[1],i*1500+1500))),(i*W,0))
    o.save(sys.argv[1]+"/climb.png")
