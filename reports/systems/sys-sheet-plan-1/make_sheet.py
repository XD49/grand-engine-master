import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
GRN=(120,176,140); DK=(24,28,33); PAPER=(236,239,241); HEAD=(203,210,215); YEL=(255,226,130); LINE=(176,184,190)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
def C(x,y,w,t,fill=PAPER,b=False,z=25,h=46,c=DK):
    d.rectangle([v*S for v in (x,y,x+w,y+h)],fill=fill,outline=LINE,width=S); T(x+10,y+(h-z*1.33)/2,t,z,c,b)
def grid(x,y,tab,rows,ws,yellow):
    tw=d.textlength(tab,font=f(25,True))/S+32; R(x,y,x+tw,y+48,GRN,8); T(x+16,y+7,tab,25,DK,True); y+=42
    for i,r in enumerate(rows):
        a=x
        for j,(v,w) in enumerate(zip(r,ws)): C(a,y,w,v,HEAD if i==0 else YEL if (i,j) in yellow else PAPER,i==0 or (i,j) in yellow); a+=w
        y+=46
    return y
def arrow(x,y0,y1): L([(x,y0),(x,y1-14)],5,WARM); G([(x-13,y1-16),(x+13,y1-16),(x,y1)],WARM)
T(40,26,"One sheet for the balance",50,INK,True); y=P(40,96,"A plan for your yes. No sheet is built. You change a number, and the game plays with it.",28,1000,DIM)+16
bad=("The sheet holds the numbers, not the rules. If a rule changes in the code, the sheet is wrong and looks right. A check must compare the two.","It cannot tell you what is fun.","Loading is one download and one button, not one click.","The first version adds nothing you can feel.","I may have missed places where numbers live.")
y0=y; 
for go in (0,1):
    y=y0
    if go: R(30,y0,1050,yb,TILE)
    T(56,y+12,"Weak points",30,RED,True); y+=62
    for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+8
    yb=y+10
y+=46
H1("Why: one number, many homes")
P(40,y,"Health of one swarm machine, today:",27,1000,DIM); y+=48
for i,(v,t) in enumerate((("40","the swarm"),("20","first raid"),("20","the patrol"),("20","crash raid"),("40","old table"))):
    x=40+i*204; R(x,y,x+190,y+112,TILE); T(x+18,y+8,v,44,RED if v=="40" else INK,True); T(x+18,y+68,t,25,DIM)
y=P(40,y+130,"After the plan it has one home: the sheet.",27,1000,INK,True)+36
H1("Change one cell, the rest follows")
P(40,y,"Yellow is yours to change. White is a formula.",27,1000,DIM); y+=52
ya=grid(40,y,"Enemies",(("Enemy","Health"),("Swarm machine","20")),(230,110),{(1,1)})
grid(400,y,"Tiers",(("Growth","x a tier"),("Health","1.3")),(150,130),{(1,1)})
grid(700,y,"Guns",(("Gun","Damage"),("Rifle, tier 1","10")),(220,130),{(1,1)})
for x in (210,540,875): arrow(x,ya+8,ya+62)
y=ya+70; w0=262; cw=92
rows=(("Tier",)+tuple(str(i) for i in range(1,9)),("Machine health","20","26","34","44","57","74","97","125"),("Rifle damage","10","17","17","29","29","49","49","49"),("Hits, old gun","2","3","2","3","2","3","2","3"),("Hits, tier's gun","2","2","2","2","2","2","2","3"))
for i,r in enumerate(rows):
    x=40
    for j,v in enumerate(r):
        C(x,y,w0 if j==0 else cw,v,HEAD if i==0 or j==0 else PAPER if j==1 else (205,210,214),i==0 or j==0,25); x+=w0 if j==0 else cw
    y+=46
y=P(40,y+12,"Only tier 1 goes to the game now. The table already shows something: the two growth numbers nearly cancel. A machine takes 2 or 3 body hits on every tier. Health 20 is not settled, see question 3. Tiers 7 and 8 are my own stretch.",27,1000,DIM)+36
H1("What goes in first")
for a,t,add in (("World","day, night, wind",1),("Cold","clothes, air, warmth",0),("Fire","how long a log burns",0),("Guns","damage, magazines in a pack slot",0),("Finds","magazines in a case, clothes recipe",1),("Enemies","health, bite",0),("Raid","nine waves",0),("Sleeper","thaw time",0),("Tiers","growth, 1 to 8",1)):
    R(40,y,250,y+44,GRN if not add else COLD,8); T(56,y+4,a,26,DK,True); T(272,y+4,t,27); y+=52
y=P(40,y+4,"Green: the Lead's list. Blue: added by me. Walking, climbing, walls, food and vehicles come later.",27,1000,DIM)+36
H1("How a change reaches the game")
for i,(a,t) in enumerate((("Google Sheet","You change a yellow cell: magazines in an ammo case, 1 to 2."),("Tab \"To game\"","File, Download, CSV. You never type in this tab."),("Unity: Load the numbers","One button. It shows old and new: 1 -> 2."),("Play","The test panel shows the date of the numbers."))):
    R(40,y,1040,y+104,TILE); R(40,y,104,y+104,WARM,14); T(60,y+26,str(i+1),40,DK,True); T(126,y+10,a,29,INK,True); T(126,y+54,t,26,DIM); y+=104
    if i<3: arrow(72,y+2,y+34); y+=36
y=P(40,y+16,"Or you say \"load the sheet\", and a session does steps 2 and 3.",27,1000,INK,True)
y=P(40,y+8,"If a number is missing or broken, the game keeps the last good file and names the number.",27,1000,DIM)+36
H1("Where the sheet lives")
yy=y; 
for x,t,c,pro,con in ((40,"Google Sheet, my pick",GRN,("Home, office and phone","Keeps its history","You already use one"),("Needs internet","One file to download")),(550,"Excel file in the project",GREY,("Works offline","Saved with the code"),("Poor on the phone","Two changes: one is lost","Fetch it on each PC"))):
    R(x,yy,x+490,yy+300,TILE); R(x,yy,x+490,yy+52,c,14); T(x+18,yy+8,t,27,DK,True); q=yy+66
    for s in pro: T(x+20,q,"+",28,GRN,True); T(x+50,q,s,26); q+=44
    for s in con: T(x+22,q,"\u2013",28,RED,True); T(x+50,q,s,26); q+=44
y=yy+316; y=P(40,y,"The sheet stays private.",27,1000,DIM)+36
H1("Three questions")
for i,t in enumerate(("A private Google Sheet, with one download and one button? My pick: yes.","Is the first list right? My pick: yes, and nothing more until you have changed one number and seen it in Play.","Machine health on tier 1: 20 or 40? Your table of 19 December starts at 40, the raid you liked has 20. My pick: 20.")):
    T(40,y,f"{i+1}.",30,WARM,True); y=P(84,y,t,30,950)+12
im=im.crop((0,0,W*S,int((y+24)*S))); im.resize((W,int(y+24)),Image.LANCZOS).save("SYS-SHEET-PLAN-1_sheet.png"); print(y)
