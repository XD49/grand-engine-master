# LD-REBUILD-2: one rail line that needs more than 10 %, from the side, with a man for scale
# python rail_side.py <foundry cache made with RAIL=25> <seed> <out.png> [place code]
import sys,json; import numpy as np; from PIL import Image,ImageDraw,ImageFont
s=int(sys.argv[2]); o=json.load(open(f'{sys.argv[1]}/f{s}.json')); Q={b:v for b,v in o['rail'].items() if v['climb']>.1 and v['full']}
def steep(v): u=np.abs(np.diff(v['bed']))/10; return max(np.convolve(u,np.ones(9)/9,'valid')) if len(u)>9 else 0
for b,v in o['rail'].items(): u=np.abs(np.diff(v['bed']))*10; print(o['daughters'][b]['place'],v['climb'],v['km'],'steeper than 6/10/20 %:',[round(float((u>k+.01).sum()*10)) for k in(6,10,20)],'m, best 90 m',round(float(steep(v)*100)))
b=sys.argv[4] if len(sys.argv)>4 else max(Q,key=lambda b:steep(Q[b])); v=Q[b]; G=np.array(v['ground']); R=np.array(v['bed']); name=o['daughters'][b]['place']; n=len(G); u=np.abs(np.diff(R))*10; k=int(np.convolve(u,np.ones(9)/9,'valid').argmax()); up_=R[k+9]>R[k]
if not up_: G,R=G[::-1],R[::-1]; k=n-1-k-9; u=np.abs(np.diff(R))*10   # drawn so that the steep part climbs to the right
W=1080; INK=(28,30,34); BG=(228,230,233); SKY=(214,219,224); SNOW=(236,238,240); RAIL=(94,70,52); CUT=(172,182,198); F=lambda z,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',z); im=Image.new('RGB',(W,2300),BG); g=ImageDraw.Draw(im)
def T(x,y,t,z=26,b=False,**a): g.text((x,y),t,font=F(z,b),fill=INK,**a); assert a or x+g.textlength(t,font=F(z,b))<=W-8,t
def man(x,y,f,a=0): h=1.8*f; w=max(3,.45*f); g.line((x,y,x,y-h*.8),fill=INK,width=int(w)); q=max(2,.15*f); g.ellipse((x-q,y-h,x+q,y-h+2*q),fill=INK)
def side(y,h,a,e,f,mx):   # metres a..e along the line at f pixels to the metre, both ways
    x=np.arange(a,e+.01,.5); L=np.arange(n)*10.; gr=np.interp(x,L,G); rl=np.interp(x,L,R); m=(max(gr.max(),rl.max())+min(gr.min(),rl.min()))/2; X=20+(x-a)*f; Y=lambda z:y+h/2-(z-m)*f; g.rectangle((20,y,1060,y+h),fill=SKY); g.polygon([(20,y+h),*zip(X,Y(np.minimum(gr,rl))),(X[-1],y+h)],fill=SNOW)
    c=gr>rl+.05
    for i in np.flatnonzero(c): g.line((X[i],Y(gr[i]),X[i],Y(rl[i])),fill=CUT,width=max(1,int(f*.5)+1))
    g.line(list(zip(X,Y(gr))),fill=(130,136,146),width=2); wide=max(4,int(.5*f)); 
    if f>4:
        for p in np.arange(a+5,e,10):
            z0,z1=np.interp(p,x,gr),np.interp(p,x,rl)
            if z1-z0>.6: g.line((20+(p-a)*f,Y(z0),20+(p-a)*f,Y(z1)),fill=(90,94,102),width=int(.6*f))
    g.line(list(zip(X,Y(rl))),fill=RAIL,width=wide)
    g.rectangle((1061,y,W,y+h),fill=BG)
    return lambda p:(20+(p-a)*f,float(Y(np.interp(p,x,rl))))
T(20,8,f'A rail line that needs {v["climb"]*100:.0f} %: {name}, seed {s}',40,True); T(20,66,'From the side, heights and lengths at the same scale.'); T(20,100,'12 km land, by my tools. Not a picture from the game.')
f0=1040/((n-1)*10); h=int(max(np.ptp(R),np.ptp(G))*f0+70); y=150; T(20,y,f"The whole line, {(n-1)/100:.1f} km, from {'the mother' if up_ else name} to {name if up_ else 'the mother'}",30,True); y+=46; at=side(y,h,0,(n-1)*10,f0,0); a,b_=at(k*10),at(k*10+90); g.rectangle((a[0]-4,min(a[1],b_[1])-22,b_[0]+4,max(a[1],b_[1])+22),outline=(150,62,40),width=4)
y+=h+10; T(20,y,f'It climbs {R[-1]-R[0]:.0f} m in all. The red box is the steepest 90 m, drawn below.' if R[-1]>R[0] else f'It drops {R[0]-R[-1]:.0f} m in all. The red box is the steepest 90 m, drawn below.'); y+=52
f=1040/90; rise=R[k+9]-R[k]; T(20,y,f'The steepest 90 m: it climbs {rise:.0f} m',30,True); y+=46; h=int(max(np.ptp(R[k:k+10]),np.ptp(G[k:k+10]))*f+110); at=side(y,h,k*10,k*10+90,f,0); p=at(k*10+30); man(p[0],p[1]-3,f); T(p[0]-34,p[1]-1.8*f-40,'Man, 1.8 m',25,anchor='rt'); y+=h+10; T(20,y,'Brown: the rail. Blue grey: ground cut away. Dark posts: pylons.'); y+=54
T(20,y,'How far a man rises in 30 steps along the rail (about 20 m)',30,True); y+=48; w=340; f=15.
for i,(gd,t) in enumerate(((.06,'6 %: his train today'),(.10,'10 %'),(.25,'25 %: steepest allowed *'))):
    x=20+i*350; q=w-10; g.rectangle((x,y,x+w,y+190),fill=SKY); yy=y+165; r=20*f*gd; g.polygon([(x+20,yy),(x+320,yy),(x+320,yy-r)],fill=SNOW); g.line((x+20,yy,x+320,yy-r),fill=RAIL,width=8); man(x+170,yy-r/2-3,f); T(x,y+196,t,25,True); T(x,y+230,f'{20*gd:.1f} m up',25)
y+=286; tot=len(u)*10; T(20,y,'How much of this line is steep',30,True); y+=44
for lo,t in((6,'Steeper than 6 %'),(10,'Steeper than 10 %'),(20,'Steeper than 20 %')): m=(u>lo+.01).sum()*10; T(20,y,f'{t}: {m:,.0f} m of {tot:,} m ({100*m/tot:.0f} %)'); y+=36
T(20,y,'* The Lead\'s pick for the mother\'s own rail. It waits for the director.',25); y+=40
im.crop((0,0,W,y+14)).save(sys.argv[3]); print(name,rise,y)
