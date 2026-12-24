import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
GRN=(120,176,140); DK=(44,50,57); BLK=(30,36,42)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
T(40,26,"How far up the cold lets him go",50,INK,True); y=P(40,96,"Height above the crash. Counted from the game's cold rules. Not played.",28,1000,DIM)+16
bad=("The clothes lie close together. The suit gives only 25 m more.","A fire on the way starts his time again.","At 34 m the cold jumps, and he sees no reason.","The suit's warmth is a proposal.")
R(30,y,1050,y+62+len(bad)*44+14,TILE); T(56,y+12,"Weak points",30,RED,True); y+=62
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+8
y+=44; H1("Up and back by day"); y=P(40,y,"Slope 1 in 4, firm snow, no fire, some warmth left.",27,1000,DIM)+14
top=y; HH=640; hy=lambda h:top+HH-40-(HH-80)*h/130; X=lambda h:250+ (HH-80)*h/130*1.15
R(30,top,1050,top+HH,(150,166,182),12)
G([(X(0)-120,hy(0)),(X(0),hy(0)),(X(130),hy(130)),(1050,hy(130)),(1050,top+HH),(X(0)-120,top+HH)],(214,222,230)); R(30,hy(0),X(0)-100,top+HH,(214,222,230),0)
for h,n,c in ((45,"Coat: 45 m",(196,96,60)),(70,"Made clothes: 70 m",(150,104,20)),(95,"Suit: 95 m",(40,110,70))):
    L([(60,hy(h)),(X(h),hy(h))],3,c); E(X(h)-10,hy(h)-24,X(h)+10,hy(h)-4,c); T(62,hy(h)-42,n,29,BLK,True)
T(62,hy(122),"Above 100 m: only with a fire on the way",27,BLK,True)
R(60,hy(0)-30,150,hy(0)-2,(92,100,108),12); T(160,hy(0)-36,"Crash",25,BLK,True)
y=top+HH+14; y=P(40,y,"A steeper way takes him higher: 70, 95 and 125 m at 1 in 2. A gentle one lower: 25, 45 and 65 m at 1 in 10.",26,1000,DIM)+36
H1("How long his warmth lasts"); y=P(40,y,"Minutes, by day, no fire. After that he loses health and dies.",27,1000,DIM)+12
cols=(300,540,800)
for x,t in zip(cols,("Coat","Made","Suit")): T(x,y,t,27,DIM,True)
y+=42
for h,*v in ((0,"5.3","no limit","no limit"),(30,"3.3","8.9","no limit"),(35,"2.1","3.4","9.6"),(50,"1.8","2.8","5.7"),(75,"1.5","2.1","3.4"),(100,"1.3","1.7","2.4"),(150,"1.0","1.2","1.5"),(200,"0.8","0.9","1.1")):
    R(30,y,1050,y+50,TILE); T(56,y+8,f"{h} m",28,INK,True)
    for x,t in zip(cols,v): T(x,y+8,t,28,GRN if t=="no limit" or float(t)>=5 else WARM if float(t)>=2 else RED,True)
    y+=57
y+=30; H1("Night"); y=P(40,y,"Even in the suit there is no way up at night. He comes back from 40 m at 19:00, 25 m at 21:00 and 10 m at midnight.",28,1000,INK)+36
H1("Where loot could go"); y=P(40,y,"Slope about 1 in 4, with one minute at the top.",27,1000,DIM)+12
for a,b,c in (("0 to 30 m","Common finds. The coat is enough.",GRN),("35 to 55 m","A reason to make clothes.",WARM),("60 to 80 m","Better finds, for the suit.",COLD),("Above 100 m","The best. Needs a fire on the way.",RED)):
    R(30,y,1050,y+62,TILE); R(30,y,40,y+62,c,0); T(62,y+12,a,30,INK,True); T(330,y+13,b,28,DIM); y+=70
y=P(40,y+8,"Nothing he must have between 55 and 90 m: there it depends on how well he walks.",28,1000,INK,True)
y+=10; y=P(40,y,"Guesses: straight ways, the slope, one minute at the top, full warmth at the start, the suit's +9.",26,1000,DIM)
im=im.crop((0,0,im.width,int(y+26)*S)).resize((1080,int(y+26)),Image.LANCZOS); im.save("SYS-COLD-GATE-1_sheet.png")
