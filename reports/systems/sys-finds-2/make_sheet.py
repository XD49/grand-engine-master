from trip import *
import tall
WAYS=W; os.chdir(os.path.dirname(os.path.abspath(__file__))); src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=5200"))
W=WAYS; ROCK=(92,100,110); SNOW=(214,222,230); GREEN=(120,176,140); AMB=(214,168,84); HULL=(70,82,94); WOOD=(170,122,78)
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
T(40,26,"The small wreck: wood and gun",48,INK,True); y=P(40,92,"Counted on the new 8 km land, not on today's land of the first sleeper play. Not played.",29,1000,DIM)+14
y0=y; y+=62; bad=("Ten pieces burned from his arrival on kill him on seeds 1 and 3.","Thrown on all at once, the wood is gone before midnight. He must feed it.","So he adds a piece about every 75 seconds. That is a chore all night.","A blizzard kills him there, however much wood he has.","The light gun is weaker than his rifle, and the crash world blocks it.")
hh=62+sum(42 if d.textlength(t,font=f(28,False))/S<930 else 78 for t in bad)+40; R(30,y0,1050,y0+hh,TILE); T(56,y0+12,"The weak points",32,RED,True)
for t in bad: E(57,y+13,67,y+23,RED); y=P(82,y,t,28,940)+6
y=y0+hh+36; H1("Which ways carry him to morning")
y=P(40,y,"Each square is one night on the bed. Left half: usual wind side. Right half: worst wind side.",27,1000,DIM)+14
X=[520,690,860]
for x,k in zip(X,K3): T(x,y,"Seed "+k,28,INK,True); T(x,y+36,"from "+{"1":"13:47","2":"16:42","3":"14:43"}[k],24,DIM)
y+=78
def rows(L):
    global y
    for t,n,Lt,pl in L:
        T(40,y+14,t,28,INK,True)
        for x,k in zip(X,K3):
            for q,sh in enumerate(SH):
                r=tall.S(k,n,Lt,sh,pl); ok=r['dead'] is None; x0=x+q*66; R(x0,y,x0+62,y+58,RED if not ok else GREEN if r['lh']>=60 else AMB,5)
                if not ok: L2((x0+23,y+21,x0+39,y+37))
        y+=68
def L2(q): a,b,c,e=q; L([(a,b),(c,e)],4,BG); L([(c,b),(a,e)],4,BG)
rows((("10 from his arrival on",10,-99,None),("2 now, 8 at 20:00",10,-99,(2,real(20))),("4 now, 6 at 20:00",10,-99,(4,real(20))),("5 now, 5 at 20:00",10,-99,(5,real(20))),("2 now, 8 at 22:00",10,-99,(2,real(22)))))
y+=6; x=40
for c,t in((GREEN,"Lives"),(AMB,"Lives, under 60 health"),(RED,"Dead")): R(x,y+4,x+30,y+30,c,5); T(x+42,y,t,25,INK); x+=80+d.textlength(t,font=f(25,False))/S
y+=66; H1("The fire tells him")
y=P(40,y,"It counts all the wood he has there. The right-hand words are my proposal. Seed 1, usual wind side:",27,1000,DIM)+14
def fl(x,y,k=1.): G([(x-26*k,y),(x-30*k,y-34*k),(x-6*k,y-84*k),(x+8*k,y-52*k),(x+20*k,y-66*k),(x+30*k,y-28*k),(x+22*k,y)],WARM); G([(x-10*k,y),(x-10*k,y-20*k),(x+2*k,y-40*k),(x+12*k,y-18*k),(x+10*k,y)],(255,220,150))
for q,(a,b,n,c) in enumerate((("13:47, he has 10 pieces","Will not last the night",10,RED),("17:50, he kept 8","Lasts the night if you feed it",8,GREEN))):
    x0=30+q*520; R(x0,y,x0+500,y+270,TILE); T(x0+26,y+16,a,27,INK,True); fl(x0+110,y+186); R(x0+60,y+186,x0+160,y+202,WOOD,7)
    for i in range(n): R(x0+230+(i%5)*46,y+130+(i//5)*40,x0+268+(i%5)*46,y+146+(i//5)*40,WOOD,7)
    T(x0+26,y+218,b,30,c,True)
y=P(40,y+284,"The hour it turns: 10 pieces 16:02, 9 pieces 16:56, 8 pieces 17:50. It counts the wind of now, so the fire goes out near 05:30. He still lives.",27,1000,INK)+30
H1("Is ten still right?")
y=P(40,y,"All burned from his arrival on, fed piece by piece. Seeds 1, 2 and 3:",27,1000,DIM)+14
rows(tuple((f"{n} pieces",n,-99,None) for n in(10,12,14)))
y=P(40,y+6,"Ten is right, because the fire will tell him. Until that is built, put 14 there.",30,1000,WARM,True)+30
H1("The light gun beside the rifle")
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
y=P(40,y,"1. Should the worn pistol fell a small machine with one shot?",30,1000,INK,True)+4
y=P(74,y,"My pick: yes. Other choice: two shots, as in the code. Then it is worse than the rifle in everything but the reload and the spread.",27,960,WARM)+20
y=P(40,y,"2. Four thick logs in the bundle, not eight thin pieces?",30,1000,INK,True)+4
y=P(74,y,"My pick: yes. The same amount of fire, but he feeds it once in the night. Other choice: eight thin pieces, one about every 75 seconds.",27,960,WARM)+20
im=im.crop((0,0,1080*S,int(y+20)*S)).resize((1080,int(y+20)),Image.LANCZOS); im.save("SYS-FINDS-2_sheet.png"); print(im.size)
