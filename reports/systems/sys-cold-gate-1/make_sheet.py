import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
GRN=(120,176,140); DK=(44,50,57); BLK=(30,36,42)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
T(40,26,"How far up the cold lets him go",50,INK,True); y=P(40,96,"Height above the crash. With the two rules you approved. Counted, not played.",28,1000,DIM)+16
bad=("The old wrecks stand too low: 29 to 51 m. The new place needs 80 to 110.","The suit itself must lie at 45 m or lower.","On a steep way made clothes get higher.","A fire on the way starts his time again.")
R(30,y,1050,y+62+len(bad)*44+14,TILE); T(56,y+12,"Weak points",30,RED,True); y+=62
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+8
y+=44; H1("The wind grows as he climbs"); y=P(40,y,"My curve. How much stronger than at the crash, by height.",27,1000,DIM)+14
top=y; R(30,top,1050,top+330,TILE); xx=lambda h:110+h*7.2; yy=lambda w:top+270-w*125
for h in (0,20,50,100): T(xx(h)-14,top+280,f"{h} m",25,DIM); L([(xx(h),yy(0)),(xx(h),top+30)],1,DK)
L([(xx(0),yy(0)),(xx(20),yy(0)),(xx(50),yy(1.5)),(xx(125),yy(1.5))],7,COLD)
T(xx(0)+4,yy(0)-44,"as today",26,INK); T(xx(52),yy(1.5)-46,"+1.5 m/s, and no more",28,INK,True); T(xx(38)+16,yy(.9)+4,"+0.05 m/s for every metre",26,INK)
y=top+330+14; y=P(40,y,"Made clothes keep out 2 m/s, the suit 4 m/s. So the made clothes fail on the way up, and the suit does not.",27,1000,DIM)+36
H1("Up and back by day"); y=P(40,y,"Slope 1 in 4, one minute there, no fire, some warmth left.",27,1000,DIM)+14
top=y; HH=640; hy=lambda h:top+HH-40-(HH-80)*h/160; X=lambda h:250+ (HH-80)*h/160*1.15
R(30,top,1050,top+HH,(150,166,182),12)
G([(X(0)-120,hy(0)),(X(0),hy(0)),(X(160),hy(160)),(1050,hy(160)),(1050,top+HH),(X(0)-120,top+HH)],(214,222,230)); R(30,hy(0),X(0)-100,top+HH,(214,222,230),0)
for h,n,c in ((25,"Coat: 25 m",(196,96,60)),(50,"Made clothes: 50 m",(150,104,20)),(125,"Suit: 125 m",(40,110,70))):
    L([(60,hy(h)),(X(h),hy(h))],3,c); E(X(h)-10,hy(h)-24,X(h)+10,hy(h)-4,c); T(62,hy(h)-42,n,29,BLK,True)
T(62,hy(155),"Higher: only with a fire on the way",27,BLK,True)
R(60,hy(0)-30,150,hy(0)-2,(92,100,108),12); T(160,hy(0)-36,"Crash",25,BLK,True)
y=top+HH+14; y=P(40,y,"A steeper way takes him higher: 35, 60 and 145 m at 1 in 2. A gentle one lower: 20, 40 and 100 m at 1 in 10. A last cliff climbed by hand changes it by 20 m at most. His climbing speed is a guess.",26,1000,DIM)+36
H1("How long his warmth lasts"); y=P(40,y,"Minutes, on a calm day, no fire. After that he loses health and dies.",27,1000,DIM)+12
cols=(300,540,800)
for x,t in zip(cols,("Coat","Made","Suit")): T(x,y,t,27,DIM,True)
y+=42
for h,*v in ((0,"5.3","until dark","until dark"),(20,"3.8","13","until dark"),(30,"1.9","8.9","until dark"),(40,"1.6","4.0","until dark"),(50,"1.4","2.1","until dark"),(75,"1.2","1.6","11"),(100,"1.1","1.3","5.3"),(150,"0.8","1.0","2.7")):
    R(30,y,1050,y+50,TILE); T(56,y+8,f"{h} m",28,INK,True)
    for x,t in zip(cols,v): T(x,y+8,t,28,GRN if t=="until dark" or float(t)>=5 else WARM if float(t)>=2 else RED,True)
    y+=57
y+=30; H1("Night"); y=P(40,y,"Even in the suit there is no way up at night. With one minute there he comes back from 25 m at 19:00, 10 m at 21:00 and nowhere at midnight.",28,1000,INK)+36
H1("Where loot could go"); y=P(40,y,"Slope about 1 in 4, from a warm place near the crash.",27,1000,DIM)+12
for a,b,c in (("0 to 20 m","Common finds. Anyone.",GRN),("25 to 45 m","For made clothes. The suit lies here.",WARM),("50 to 75 m","Only a bonus for the bold.",GREY),("80 to 110 m","Better finds. The suit only.",COLD),("Above 125 m","The best. He builds a fire on the way.",RED)):
    R(30,y,1050,y+62,TILE); R(30,y,40,y+62,c,0); T(62,y+12,a,30,INK,True); T(330,y+13,b,28,DIM); y+=70
y+=36; H1("To decide"); y=P(40,y,"May the place that needs the suit stand 80 to 110 m up? The wind grows up to 50 m, then stays the same.",29,1000,INK,True)+4; y=P(74,y,"My pick: yes. Other choice: a curve twice as steep and the place at 70 m. That is nearly the old sudden edge again.",28,940,WARM)
y+=10; y=P(40,y,"Guesses: the curve, straight ways, the slope, one minute at the top, full warmth at the start, the suit's +9.",26,1000,DIM)
im=im.crop((0,0,im.width,int(y+26)*S)).resize((1080,int(y+26)),Image.LANCZOS); im.save("SYS-COLD-GATE-1_sheet.png")
