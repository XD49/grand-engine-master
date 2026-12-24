from tall import *
import tall
WAYS=W; os.chdir(os.path.dirname(os.path.abspath(__file__))); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
W=WAYS; ROCK=(92,100,110); SNOW=(214,222,230); GREEN=(120,176,140); AMB=(214,168,84); HULL=(70,82,94); WOOD=(170,122,78)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
T(40,26,"The small wreck: wood and gun",48,INK,True); y=P(40,92,"Ten pieces and a worn light gun are approved. The night is counted again with the wind that grows with height. Not played.",29,1000,DIM)+14
y0=y; y+=62; bad=("Ten pieces lit on arrival still do not last. He dies on seeds 1 and 3.","If the wreck moves up to 95 m or more, ten pieces get tight.","The light gun is weaker than his rifle. As a prize it needs a gift of its own.","The crash world blocks every gun but the rifle. A coder must open that.")
hh=62+sum(42 if d.textlength(t,font=f(28,False))/S<930 else 78 for t in bad)+40; R(30,y0,1050,y0+hh,TILE); T(56,y0+12,"The weak points",32,RED,True)
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+6
y=y0+hh+36; H1("Ten pieces through the night")
y=P(40,y,"Each square is one night on the bed. Left half: usual wind side. Right half: worst wind side.",27,1000,DIM)+14
HI=[(k,v) for k,v in ST.items() if k in "123"]; ST.clear(); ST.update(HI); ST.update({f"{h} m":(NS(t=(20-5*100/60)*60,w=80.,hp=100.),h) for h in(80,95,110)})
T(290,y,"The old places",28,INK,True); T(680,y,"If it stands higher",28,INK,True); y+=40; X=[290,400,510,680,800,920]
for x,k in zip(X,ST): T(x,y,"Seed "+k if len(k)==1 else k,23,DIM)
y+=34
for t,n,Lt,pl in(("10 on arrival",10,-99,None),("10 at 20:00",10,real(20),None),("2, then 8 at 20:00",10,-99,(2,real(20))),("2, then 8 at 21:00",10,-99,(2,real(21)))):
    T(40,y+14,t,27,INK,True)
    for x,k in zip(X,ST):
        for q,sh in enumerate(SH):
            r=tall.S(k,n,Lt,sh,pl); ok=r['dead'] is None; x0=x+q*42; R(x0,y,x0+39,y+58,RED if not ok else GREEN if r['lh']>=60 else AMB,5)
            if not ok: L([(x0+12,y+21),(x0+27,y+37)],4,BG); L([(x0+27,y+21),(x0+12,y+37)],4,BG)
    y+=68
y+=6; x=40
for c,t in((GREEN,"Lives"),(AMB,"Lives, under 60 health"),(RED,"Dead")): R(x,y+4,x+30,y+30,c,5); T(x+42,y,t,25,INK); x+=80+d.textlength(t,font=f(25,False))/S
y=P(40,y+44,"Higher up: he arrives at 14:00 with 80 warmth. That is a guess.",25,1000,DIM)+30
H1("My proposal: 2 loose, 8 tied")
R(30,y,1050,y+430,TILE); b=y+350
G([(70,b),(110,y+110),(230,y+60),(850,y+60),(970,y+110),(1010,b)],HULL); G([(130,b-14),(160,y+130),(250,y+92),(830,y+92),(920,y+130),(950,b-14)],BG); G([(52,b-14),(1028,b-14),(1028,b+16),(52,b+16)],SNOW)
def log(x,yy,l=74): R(x,yy,x+l,yy+16,WOOD,7); E(x+l-14,yy,x+l,yy+16,(214,176,130))
R(180,b-86,500,b-66,(120,128,120),4); R(190,b-66,202,b-14,GREY,2); R(478,b-66,490,b-14,GREY,2)
for r,k in((0,3),(1,3),(2,2)):
    for i in range(k): log(228+i*72+r*14*(r==2),b-32-r*16,70)
L([(290,b-64),(290,b-14)],4,INK); L([(384,b-64),(384,b-14)],4,INK)
log(650,b-32); log(668,b-48)
for k in range(9): a=k*math.pi*2/9; E(790+44*math.cos(a)-10,b-24+8*math.sin(a)-8,790+44*math.cos(a)+10,b-24+8*math.sin(a)+8,ROCK)
T(210,y+128,"8 tied, under the bed",28,INK,True); T(210,y+168,"For the night. A match and kindling inside",26,WARM); T(640,y+206,"2 loose, by old ashes",28,INK,True); T(640,y+244,"For now. One match",26,WARM)
P(56,b+26,"Untying the bundle takes a moment. It is a second choice, not a lock.",26,980,INK)
y+=462; H1("The light gun beside the rifle")
y=P(40,y,"The first raid's machines have 20 health. My name for the light gun: the pistol.",27,1000,DIM)+14
X=(40,440,640,840)
def gun(x,y,k):
    if k: R(x,y+14,x+150,y+30,GREY,3); R(x+20,y+28,x+62,y+42,GREY,3); G([(x+22,y+40),(x+36,y+40),(x+30,y+64),(x+16,y+64)],GREY); G([(x+58,y+40),(x+74,y+40),(x+82,y+70),(x+66,y+70)],WARM); G([(x-24,y+16),(x+4,y+16),(x+4,y+32),(x-24,y+44)],GREY)
    else: R(x+20,y+14,x+92,y+32,GREY,3); G([(x+22,y+30),(x+42,y+30),(x+36,y+64),(x+16,y+64)],GREY)
gun(X[1]+24,y,1); gun(X[2],y,0); gun(X[3],y,0); y+=78
for x,t,c in zip(X[1:],("Rifle","Pistol today","My proposal"),(INK,INK,WARM)): T(x,y,t,27,c,True)
y+=44
for i,row in enumerate((("Damage a shot","10","10","20"),("Shots for one machine","2","2","1"),("Shots a second","10","4 (guess)","4 (guess)"),("Magazine","45","14","14"),("Machines a magazine","22","7","14"),("Reload","2.0 s","1.4 s","1.4 s"),("Damage a second, with reloads","69","29","57"),("Spread","grows as he fires","none","none"))):
    R(30,y,1050,y+50,TILE,6)
    for j,(x,t) in enumerate(zip(X,row)): T(x+(10 if j==0 else 0),y+10,t,24 if len(t)<14 or j==0 else 20,DIM if j==0 else WARM if j==3 else INK,j==3)
    y+=56
y=P(40,y+10,"One clean shot, one machine. The rifle still does more in every fight I counted.",29,1000,INK,True)+26
H1("To decide")
y=P(40,y,"Should the worn pistol fell a small machine with one shot?",30,1000,INK,True)+4
y=P(74,y,"My pick: yes. Other choice: two shots, as in the code. Then it is worse than the rifle in everything but the reload and the spread.",27,960,WARM)+20
im=im.crop((0,0,1080*S,int(y+20)*S)).resize((1080,int(y+20)),Image.LANCZOS); im.save("SYS-FINDS-2_sheet.png"); print(im.size)
