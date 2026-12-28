import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=4200"))
GRN=(120,176,140); DK=(44,50,57)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
T(40,26,"The raid with the ammo box",50,INK,True); y=P(40,96,"The same count as SYS-RAID-DAY-2, now with the box. Counted by Systems, nothing run in Unity.",28,1000,DIM)+16
bad=("The run home is still not counted. No bot has got home.","With the box, ammo gives no tension.","The five cases at the crash are no longer needed for the fight.","The patrol and the walls are not counted.","How often a person hits is a guess.")
R(30,y,1050,y+62+len(bad)*44+14,TILE); T(56,y+12,"Weak points",30,RED,True); y+=62
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+8
y+=40; H1("Does he hold until the ice is off?")
T(330,y,"128 rounds, no box",27,RED,True); T(700,y,"128 and the box",27,GRN,True); y+=46
for h,a,b in (("15% hit",0,51),("20% hit",0,93),("25% hit",3,100),("30% hit",24,100),("40% hit",92,100)):
    T(40,y+4,h,28,INK,True)
    for x0,v in ((330,a),(700,b)):
        c=GRN if v>=90 else WARM if v>=50 else RED
        R(x0,y,x0+240,y+42,DK,6)
        if v: R(x0,y,x0+max(8,2.4*v),y+42,c,4)
        T(x0+254,y+4,f"{v}%",27)
    y+=56
y=P(40,y+6,"He needs 0.4 s to aim at the next machine. With 1 s, one hit in four gives 80%, not 100%. One fill before the fight is enough.",27,1000,DIM)+40
H1("Rounds, at one hit in four")
g=lambda v:330+640*v/578
for a,parts in (("He has",((128,COLD,"128 carried"),(450,GRN,"450 in the box"))),("He uses",((230,RED,"230"),)),("He can take",((348,WARM,"348, no cap"),))):
    T(40,y+6,a,28,INK,True); x=0
    for v,c,t in parts: R(g(x),y,g(x+v)-3,y+50,c,6); T(g(x)+10,y+8,t,22 if v==128 else 26,(24,28,33),True); x+=v
    y+=64
y=P(40,y+4,"The build of today stops at 6 spare: he fills up before the fire and again before he runs, with 315. The cap goes away (decided, not built). Then he can take all ten before the fire: 4 s, and 2 of his 10 pack slots with the 2 he brought. Open: if the box stops at 6, as the cases will, he must come back.",27,1000,DIM)+40
H1("The box in the raid he liked")
for t in ("10 magazines, 450 rounds. When it is empty it stays empty.","He stands within 1.4 m. One magazine every 0.4 s.","It fills his spares only. He still reloads by hand.","There he could carry 12 spare. My count used 6, as in the crash world today."):
    E(47,y+13,57,y+23,WARM); y=P(72,y,t,28,960)+8
y+=40; H1("My pick for its place")
m0=y; R(30,m0,1050,m0+400,(196,206,216),12); D=(40,46,53); k=34; cx,cy=330,m0+90
R(cx-1.6*k,cy-1.2*k,cx+1.6*k,cy+1.2*k,COLD,4); T(cx-20,cy-17,"ice",24,D,True)
fy=cy+3.4*k; E(cx-14,fy-14,cx+14,fy+14,WARM); T(cx-75,fy-18,"fire",24,D,True)
hx,hy=cx+1.5*k,cy+6.8*k; E(hx-12,hy-12,hx+12,hy+12,RED); ex=cx+2.6*k; bx=ex+1.1*k; R(bx-12,cy-8,bx+12,cy+8,D,2)
L([(hx+14,hy),(580,hy-12)],3,D); P(592,hy-34,"The fight. 315 rounds are enough",26,430,(160,50,40),True)
ex=cx+2.6*k; E(ex-12,cy-12,ex+12,cy+12,(40,130,76)); L([(bx+14,cy),(580,cy)],3,D); P(592,cy-20,"The box (dark), one step from where he stands in the last seconds (green)",26,430,(24,96,54),True)
y=m0+420; y=P(40,y,"A pick, not a count. The next bot runs will show if it works.",27,1000,DIM)
im=im.crop((0,0,W*S,int((y+30)*S))); im.resize((W,int(y+30)),Image.LANCZOS).save("SYS-RAID-DAY-3_sheet.png"); print(y)
