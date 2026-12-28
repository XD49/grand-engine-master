import os; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')])
GRN=(120,176,140); BLK=(30,36,42); CL=(150,140,118); SU=(92,120,140)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=58
def man(x,y,c,torn=False,patch=False,legs=True):
    E(x-15,y,x+15,y+30,(196,160,130)); G([(x-34,y+34),(x+34,y+34),(x+30,y+112),(x-30,y+112)],c); G([(x-34,y+34),(x-20,y+34),(x-40,y+104),(x-56,y+100)],c); G([(x+34,y+34),(x+20,y+34),(x+40,y+104),(x+56,y+100)],c)
    lc=c if legs else (70,74,80); R(x-28,y+112,x-4,y+176,lc,4); R(x+4,y+112,x+28,y+176,lc,4)
    if torn: G([(x-22,y+52),(x+4,y+66),(x-4,y+76),(x+18,y+100),(x-8,y+88),(x-2,y+76),(x-20,y+66)],BLK)
    if patch: G([(x-20,y+52),(x+16,y+60),(x+12,y+96),(x-16,y+88)],CL); L([(x-20,y+52),(x+16,y+60),(x+12,y+96),(x-16,y+88),(x-20,y+52)],3,INK)
def cloth(x,y,n):
    for i in range(n): G([(x+i*16,y+i*12),(x+52+i*16,y+5+i*12),(x+46+i*16,y+36+i*12),(x+4+i*16,y+30+i*12)],(168-14*i,156-14*i,132-12*i))
T(40,26,"Warm clothes: found or made",50,INK,True); y=P(40,96,"Tier 1. Counted, not played. It does not change the first sleeper play.",28,1000,DIM)+16
bad=("All in one day is a trap: a slow player dies on 18 of 40 worlds.","So the first trip takes one more day.","The walks are a rough sum. The Level Designer must count them.","He may not notice that the suit is torn.","It is still only two made pieces.")
R(30,y,1050,y+62+len(bad)*44+14,TILE); T(56,y+12,"Weak points",30,RED,True); y+=62
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+8
y+=44; H1("One rule: found is half, the bench makes it whole")
for a,an,b,bn,c1,c2,torn,legs in (("Found: a dead man's coat","+3 degrees, no help in wind","Made: warm clothes","+6, keeps out 2 m/s",(112,92,70),(136,112,84),False,False),("Found: the pilot's torn suit","+9, but the wind comes in","Made: the mended suit","+9, keeps out 4 m/s",SU,SU,True,True)):
    R(30,y,1050,y+318,TILE); T(56,y+14,a,29,INK,True); T(56,y+52,an,25,DIM); T(640,y+14,b,29,GRN,True); T(640,y+52,bn,25,DIM)
    man(170,y+112,c1,torn,False,legs); T(300,y+168,"+",60,INK,True); cloth(370,y+168,3); T(362,y+240,"3 cloth",27,INK,True)
    L([(530,y+206),(640,y+206)],7,WARM); G([(640,y+190),(640,y+222),(668,y+206)],WARM); T(536,y+160,"Bench",26,WARM,True); man(800,y+112,c2,False,torn,True); y+=334
y=P(40,y+4,"New is only the tear. The coat and the warm clothes are decided.",28,1000,INK)+4
y=P(40,y,"The parachute on the dead tree gives the 3 cloth for the suit. Soldiers give 1 or 2 each.",28,1000,DIM)+36
H1("What each piece opens"); y=P(40,y,"Up and back by day, slope 1 in 4, no fire. Metres above the crash.",27,1000,DIM)+14
top=y; HH=600; hy=lambda h:top+HH-40-(HH-80)*h/145; X=lambda h:330+(HH-80)*h/145*1.12
R(30,top,1050,top+HH,(150,166,182),12); G([(X(0)-150,hy(0)),(X(0),hy(0)),(X(145),hy(145)),(1050,hy(145)),(1050,top+HH),(X(0)-150,top+HH)],(214,222,230)); R(30,hy(0),X(0)-140,top+HH,(214,222,230),0)
for h,n,c in ((25,"Coat, found: 25 m",(196,96,60)),(50,"Warm clothes, made: 50 m",(130,90,16)),(70,"Torn suit, found: 70 m",(60,84,104)),(125,"Mended suit, made: 125 m",(30,100,60))):
    L([(60,hy(h)),(X(h),hy(h))],3,c); E(X(h)-10,hy(h)-24,X(h)+10,hy(h)-4,c); T(62,hy(h)-40,n,28,BLK,True)
L([(X(80),hy(80)),(X(110),hy(110))],14,WARM); T(X(80)+50,hy(80)-24,"Small wreck",26,BLK,True); T(X(80)+50,hy(80)+8,"80 to 110 m",24,BLK)
R(60,hy(0)-26,150,hy(0)-2,(92,100,108),10); T(160,hy(0)-34,"Crash",25,BLK,True)
y=top+HH+36; H1("The prices")
for a,b in (("Warm clothes","The coat + 3 cloth. No coat: 6 cloth"),("Mended suit","The torn suit + 3 cloth. No suit: 12 cloth")): R(30,y,1050,y+62,TILE); T(56,y+13,a,29,INK,True); T(330,y+14,b,28,DIM); y+=70
y+=8
H1("The trip")
for a,b in (("Day 1","The pilot, home, mend the suit at the bench"),("Day 2","Up to the wreck, in the light. Alive on all 40 worlds"),("Then","Fast: home before dark. Slow: the night there, by a fire")): R(30,y,1050,y+62,TILE); T(56,y+13,a,29,WARM,True); T(200,y+14,b,28,INK); y+=70
y=P(40,y+6,"After a death he loses what he wears. Then cloth alone is the way back.",27,1000,DIM)+36
H1("To decide"); y=P(40,y,"Is the pilot's suit torn, so that he must mend it at the bench before it opens the high ground?",29,1000,INK,True)+4; y=P(74,y,"My pick: yes. Then the ticket to the high ground is something he made. It costs one more day, and the parachute gives the cloth, which is new. Other choice: the suit is whole, the trip stays as it is, and the warm clothes are the only made piece.",28,940,WARM)
y+=10; y=P(40,y,"Guesses: the 3 and 12 cloth, the +9, the tear. The walk uses an even slope.",26,1000,DIM)
im=im.crop((0,0,im.width,int(y+26)*S)).resize((1080,int(y+26)),Image.LANCZOS); im.save("SYS-CLOTHES-CRAFT-1_sheet.png"); print(im.size)
