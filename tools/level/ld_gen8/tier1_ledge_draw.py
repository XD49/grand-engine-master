# LD-LEDGE-1: the low ledge, the third landform tier 1 could have, seen from in front. python tier1_ledge_draw.py <splits with THIRD=16> <out.png> <seed> [number of the ledge]
import sys,json; _a=sys.argv; sys.argv=['x','a','b']; import open_draw; from open_draw import *; from skyline import view
s=int(_a[3]); d=field('n',s); c=d['cell']; H=d['H']; P=[p for p in json.load(open(f'{_a[1]}/s{s}.json'))['14 6 2 2']['pick'] if p[0]==16]
at=lambda z,x:float(H[int(np.clip(round(z),0,H.shape[0]-1)),int(np.clip(round(x),0,H.shape[1]-1))]); vs=[]
for n,p in enumerate(P):
    if len(_a)>4 and n!=int(_a[4]): continue
    z,x=p[1],p[2]; h=at(z,x); ring=lambda r:[at(z+r/c*np.sin(a),x+r/c*np.cos(a))-h for a in np.radians(np.arange(0,360,10))]
    q=np.array(ring(150)); k=int(np.argmax([np.mean([q[(i+j)%36]-q[(i+j+18)%36] for j in(-3,-2,-1,0,1,2,3)]) for i in range(36)]))*10; b=np.radians(k)   # b: the way to the wall
    cut=[(r,round(at(z+r/c*np.sin(b),x+r/c*np.cos(b))-h)) for r in(-300,-250,-200,-150,-100,-50,0,50,100,150,200,250,300)]; print(n,p,'wall to',k,'cut',cut,'steepest within 200 m',round(float(d['sl'][z-20:z+21,x-20:x+21].max())),'home m',round(float(np.hypot(z-d['i'][0],x-d['i'][1])*c)),flush=True)
    if len(_a)>4:
        side=b+np.radians(180+72); R=430; ez,ex=(z+.5)*c+R*np.sin(side),(x+.5)*c+R*np.cos(side); eh=max(at(ez/c,ex/c)+1.7,h+20); zz,xx=np.indices(H.shape); m=(abs(zz-z)<=4)&(abs(xx-x)<=4); e=(ex,ez,eh)
        v,_=view(H,c,e,((x+.5)*c,(z+.5)*c),fov=62,W=2096,up=18,down=24,paint=[(m,(74,112,150))]); v=v.resize((1048,v.size[1]//2),Image.LANCZOS).convert('RGB'); ppd=1048/62; g=ImageDraw.Draw(v)
        def pt(X,Z,Y): t=np.arctan2((z+.5)*c-ez,(x+.5)*c-ex)-np.arctan2(Z-ez,X-ex); t=(t+np.pi)%(2*np.pi)-np.pi; return 524+np.degrees(t)*ppd,(18-np.degrees(np.arctan2(Y-eh,np.hypot(X-ex,Z-ez))))*ppd
        A=pt((x+.5)*c,(z+.5)*c,h); B=pt((x+.5)*c,(z+.5)*c,h+30); g.line((*A,*B),fill=(24,26,30),width=5)
        im=Image.new('RGB',(W,112+v.size[1]+104),BG); g=ImageDraw.Draw(im); head(g,'A low ledge, seed 1',"Tier 1, 12 km land, my tools. Not a picture from the game."); im.paste(v,(16,112)); y=112+v.size[1]+14
        def plate(x0,y0,t,to): w=g.textlength(t,font=F(27,True)); g.line((x0+w/2,y0+18,16+to[0],112+to[1]),fill=INK,width=3); g.rounded_rectangle((x0-10,y0-2,x0+w+10,y0+40),8,fill=(250,250,250),outline=INK,width=2); g.text((x0,y0),t,font=F(27,True),fill=INK)
        u=lambda r:pt((x+.5)*c+r*np.cos(b),(z+.5)*c+r*np.sin(b),at(z+r/c*np.sin(b),x+r/c*np.cos(b)))
        plate(70 if u(110)[0]<524 else 780,150,'The rise behind',u(110)); plate(70 if u(-110)[0]<524 else 760,112+v.size[1]-70,'The drop in front',u(-110)); plate(460,190,'30 m post',B)
        g.text((20,y),'Blue: the level ground, about 80 m wide, where she would stand.',font=F(27),fill=INK); g.text((20,y+40),f'She would stand {np.hypot(z-d["i"][0],x-d["i"][1])*c/1000:.1f} km from home.',font=F(27),fill=INK); im.save(_a[2]); print(im.size)
