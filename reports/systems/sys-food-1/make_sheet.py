from PIL import Image, ImageDraw, ImageFont
import os
S=2; W=1080; H=2900
f=lambda z,b=False: ImageFont.truetype("C:/Windows/Fonts/"+("segoeuib.ttf" if b else "segoeui.ttf"), z*S)
BG=(24,28,33); TILE=(38,44,51); PICK=(52,50,48); INK=(238,240,242); DIM=(172,180,188); WARM=(255,170,84); COLD=(134,190,226); RED=(240,120,104); GREY=(120,128,136)
im=Image.new("RGB",(W*S,H*S),BG); d=ImageDraw.Draw(im)
def T(x,y,t,z,c=INK,b=False): d.text((x*S,y*S),t,font=f(z,b),fill=c)
def wrap(t,z,w,b=False):
    out=[""]
    for k in t.split():
        n=(out[-1]+" "+k).strip()
        if d.textlength(n,font=f(z,b))<=w*S: out[-1]=n
        else: out.append(k)
    return out
def P(x,y,t,z,w,c=INK,b=False,lh=1.27):
    for l in wrap(t,z,w,b): T(x,y,l,z,c,b); y+=z*lh
    return y
def L(p,c,w): d.line([(a*S,b*S) for a,b in p],fill=c,width=w*S,joint="curve")
def R(a,b,e,g,c,r=6): d.rounded_rectangle([a*S,b*S,e*S,g*S],radius=r*S,fill=c)
T(40,26,"How should food work?",52,INK,True)
P(40,96,"Pick one. No hunger, no slots, no bigger bars, no timer icons. One food at a time. All numbers are proposals.",30,1000,DIM)
g=12; cw=(1080-2*24-2*g)//3; X=[24+i*(cw+g) for i in range(3)]; top=190
bodyH=H
col=[TILE]*3
def cells(y,texts,z=28,c=INK,b=False):
    return max(P(X[i]+16,y,t,z,cw-28,c if not isinstance(c,list) else c[i],b) for i,t in enumerate(texts))
def layout(draw):
    global d
    y=top+16
    # icons
    for i in range(3):
        x=X[i]+cw//2-55; yy=y+44
        if i==0:
            R(x+20,yy+34,x+90,yy+100,COLD); R(x+20,yy+56,x+90,yy+76,TILE,0); d.ellipse([(x+20)*S,(yy+24)*S,(x+90)*S,(yy+46)*S],fill=INK)
            for q in (38,55,72): L([(x+q,yy+16),(x+q-6,yy+4),(x+q+6,yy-10),(x+q,yy-24)],WARM,5)
        if i==1:
            d.polygon([((x+a)*S,(yy+b)*S) for a,b in [(55,-24),(84,22),(94,58),(82,88),(55,100),(28,88),(16,58),(30,34),(40,44)]],fill=WARM)
            d.polygon([((x+a)*S,(yy+b)*S) for a,b in [(56,34),(72,62),(68,86),(55,94),(42,86),(38,64)]],fill=INK)
        if i==2:
            L([(x+6,yy+70),(x+34,yy+70),(x+56,yy-14),(x+80,yy+96),(x+106,yy+82)],COLD,8)
            d.polygon([((x+a)*S,(yy+b)*S) for a,b in [(40,-8),(56,-34),(72,-8)]],fill=WARM); d.polygon([((x+a)*S,(yy+b)*S) for a,b in [(64,96),(80,122),(96,96)]],fill=RED)
    y+=182
    for i,t in enumerate(("A  Hot food","B  Body fuel","C  Borrowed")): T(X[i]+16,y,t,34,WARM if i==0 else INK,True)
    y+=50
    T(X[0]+16,y,"my pick",27,WARM); y+=44
    y=cells(y,("Food is heat he carries. Eat it hot, or it is only a tin.","The body burns it only when it needs it.","Strength now, paid back later."),30,INK,True)+14
    def head(t):
        nonlocal y
        L([(40,y+4),(1040,y+4)],(70,78,86),2); T(40,y+12,t,29,COLD,True); y+=56
    head("What he does")
    y=cells(y,("Stands by a fire 15 s; the tin warms by itself. It cools in the cold. Holds a key to eat.","Eats any time, hot or cold.","Eats anywhere, even hanging on a wall."))+12
    head("What it gives")
    y=cells(y,("+8° and +2 stamina a second, for 30 s","+5° and +1.5 stamina a second, for 40 s of cold or hard work","+60 stamina at once, +8° for 20 s. Then 40 s weak"),29,WARM,True)+12
    head("What the body shows")
    y=cells(y,("Steam from the pack, thinner as it cools. Then thick breath.","Thick breath while it burns. Thin when it is gone.","A flush. Then heavy steps and shaking hands."))+12
    def bars(t,no,v,mx,unit="s"):
        nonlocal y
        head(t)
        for i in range(3):
            x=X[i]+16; w=cw-120
            for q,(val,c) in enumerate(((no,GREY),(v[i],WARM))):
                R(x,y+q*38,x+max(5,w*val/mx),y+q*38+28,c,3); T(x+max(5,w*val/mx)+8,y+q*38-6,f"{val} {unit}",28,INK,True)
        y+=90
    bars("Out in the cold at 21:00 before he shivers",41,(60,57,53),60)
    bars("In the blizzard",20,(30,25,27),60)
    bars("Climbing with bare hands, full to empty",15,(22,20,25),25)
    bars("Greedy evening + patrol: health lost to cold",26,(26,0,2),30,"")
    T(40,y-6,"Grey: coat, no food.  Orange: coat and one tin.",27,DIM); y+=42
    head("Day two and later")
    y=cells(y,("How far can he go and still eat hot? Camp below a climb.","Eat, then forget it.","Kept for trouble on a wall."))+12
    head("The worst part")
    y=cells(y,("One more stop at the fire. A cold tin gives nothing.","He cannot see how much is left. It softens the night most.","It punishes eating. Feels like a potion."),28,RED)+12
    head("Code cost")
    y=cells(y,("Medium: each tin has its own heat","Small","Small to medium, plus a wall eating move"))+10
    return y
end=layout(True)
for i in range(3): d.rounded_rectangle([X[i]*S,top*S,(X[i]+cw)*S,end*S],radius=16*S,fill=PICK if i==0 else TILE)
R(X[0]+10,top,X[0]+cw-10,top+7,WARM,3)
TILE0=TILE; layout(True)
im.crop((0,0,W*S,int(end+24)*S)).resize((W,int(end+24)),Image.LANCZOS).save(os.path.join(os.path.dirname(os.path.abspath(__file__)),"SYS-FOOD-1_sheet.png")); print(end)
