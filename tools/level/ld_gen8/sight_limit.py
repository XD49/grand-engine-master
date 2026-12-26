# LD-REBUILD-2: the sight limit. Counts every boss place from its 24 eyes at 500 m, in two ways, and draws the three worst of those that sit exactly on the limit
# LDGEN2_DATA=<lands> python sight_limit.py count <biome cache> <out.json> <seeds...>  |  draw <biome cache> <count.json> <out.png>
import sys,json; _l=sys.argv; sys.argv=['x','a','b']; import numpy as np; from biomes12 import field; from eight import PLACES,SEEN; from eight_sight import rays
def eyes(d,g):   # for each of the 24 sides: the eye, the share of the ground in view as the place picker counts it (nearest cell), and by a finer line (smooth ground between cells)
    c=d['cell']; up=d['up']; z,x=np.nonzero(g); cz,cx=z.mean(),x.mean(); pick=np.linspace(0,len(z)-1,60).astype(int); T=np.c_[z[pick],x[pick]]; o=[]; q=np.linspace(0,1,52)[1:-1][:,None]
    for a in np.arange(24)*np.pi/12:
        ez,ex=cz+500/c*np.sin(a),cx+500/c*np.cos(a)
        if not(0<=ez<g.shape[0]-1 and 0<=ex<g.shape[1]-1) or not d['L'][int(ez),int(ex)]: continue
        h=up[int(ez),int(ex)]+1.7; H=up[(ez+(T[:,0]-ez)*q).round().astype(int),(ex+(T[:,1]-ex)*q).round().astype(int)]; o.append((int(ez),int(ex),round(float((H<=h+(up[T[:,0],T[:,1]]+.5-h)*q).all(0).mean()),3),round(float(rays(d,(int(ez),int(ex)),T,.5).mean()),3)))
    return (cz,cx),o
def count(bio,s):
    d=field('n',s); B=np.load(f'{bio}/b{s}.npz')['B']; r={}
    for b in map(int,json.load(open(f'{bio}/b{s}.json'))['eight']):
        m,o=eyes(d,B==b); r[b]=dict(mid=[round(float(v),1) for v in m],eyes=o,n=len(o),coarse=sum(e[2]>=SEEN for e in o),fine=sum(e[3]>=SEEN for e in o),mean=round(float(np.mean([e[2] for e in o])),3))
    return r
if __name__=='__main__' and _l[1]=='count':
    O={}
    for s in _l[4:]: O[s]=count(_l[2],int(s)); print(s,{PLACES[b][0]:(v['coarse'],v['fine'],v['n']) for b,v in O[s].items()},flush=True)
    json.dump(O,open(_l[3],'w'))
if __name__=='__main__' and _l[1]=='draw':
    from PIL import Image,ImageDraw,ImageFont; from skyline import view
    G=json.load(open(_l[3])); W=1080; INK=(28,30,34); BG=(228,230,233); GR=(176,120,96); F=lambda s,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',s)
    P=[(v['mean'],v['coarse']/v['n'],int(s),int(b)) for s,q in G.items() for b,v in q.items() if round(100*v['coarse']/v['n'])==25]; P.sort(); print(len(P),'on the limit; worst',P[:6]); hv=500; ROW=1170
    im=Image.new('RGB',(W,160+3*ROW+60),BG); g=ImageDraw.Draw(im)
    def T(x,y,s,z=26,b=False,f=INK): g.text((x,y),s,font=F(z,b),fill=f); assert x+g.textlength(s,font=F(z,b))<=W-8,s
    T(20,8,'The three worst places on the sight limit',42,True); T(20,66,'From 500 m, at eye height. 12 km land, by my tools, not from the game.'); T(20,102,'The boss place is tinted brown here so it can be found. In the game it is not.')
    for n,(mean,_,s,b) in enumerate(P[:3]):
        d=field('n',s); m=np.load(f'{_l[2]}/b{s}.npz')['B']==b; v=G[str(s)][str(b)]; c=d['cell']; H=d['H']; y=160+n*ROW; cz,cx=v['mid']; T(20,y,f"{PLACES[b][0]}, seed {s}: seen from {v['coarse']} of {v['n']} sides",34,True)
        r=68; w=440; z0,x0=int(cz)-r,int(cx)-r; pad=np.pad(d['up'],r,mode='edge')[z0+r:z0+3*r+1,x0+r:x0+3*r+1]; pm=np.pad(m,r)[z0+r:z0+3*r+1,x0+r:x0+3*r+1]; gz,gx=np.gradient(pad,c); I=np.where(pm[...,None],np.array(GR,float),206.)*np.clip(1+.55*(gx-gz)*.6/np.sqrt(1+gx**2+gz**2),.55,1.2)[...,None]; M=Image.fromarray(np.clip(I,0,255).astype('u1')[::-1]).resize((w,w),Image.BICUBIC); k=w/(2*r+1); D=ImageDraw.Draw(M); E=v['eyes']; ok=[e for e in E if e[2]>=SEEN]; no=[e for e in E if e[2]<SEEN]; best=max(ok,key=lambda e:e[2]); bad=sorted(no,key=lambda e:e[2])[len(no)//2]
        for e in E:
            X,Y=(e[1]-x0+.5)*k,w-(e[0]-z0+.5)*k; q=9; col=(250,250,250) if e[2]>=SEEN else (40,42,48); D.ellipse((X-q,Y-q,X+q,Y+q),fill=col,outline=INK,width=2)
            if e in(best,bad): D.ellipse((X-19,Y-19,X+19,Y+19),outline=(250,250,250),width=7); D.ellipse((X-19,Y-19,X+19,Y+19),outline=INK,width=3); u=np.array([X-w/2,Y-w/2]); u=u/np.hypot(*u)*38; D.text((X+u[0],Y+u[1]),'A' if e is best else 'B',font=F(32,True),fill=INK,anchor='mm',stroke_width=4,stroke_fill=(250,250,250))
        im.paste(M,(20,y+52)); x=482; T(x,y+58,'White dot: he sees a tenth or more',26); T(x,y+94,'Black dot: he sees less than a tenth',26); T(x,y+150,f"A, his best side: {best[2]*100:.0f} % in view",28,True); T(x,y+192,f"B, a common hidden side: {bad[2]*100:.0f} %",28,True); T(x,y+252,f"On average {mean*100:.0f} % of it is in view.",26); T(x,y+288,f"By a finer count: {v['fine']} of {v['n']} sides",26); T(x,y+344,'The dots stand 500 m from',26); T(x,y+378,'the middle of the place.',26)
        for j,(e,t) in enumerate(((best,'A'),(bad,'B'))):
            h0=float(H[e[0],e[1]])+1.7; zz,xx=np.nonzero(m); mid=float(np.median(np.degrees(np.arctan2(d['up'][zz,xx]-h0,np.hypot(zz-e[0],xx-e[1])*c)))); ppd=2*(W-40)/80; U=45; n_=np.arange(10,1500,8)/c; a_=np.arctan2(cz-e[0],cx-e[1]); zz=np.clip(e[0]+np.sin(a_)*n_,0,d['n']-1).astype(int); xx=np.clip(e[1]+np.cos(a_)*n_,0,d['n']-1).astype(int); sky_=float(np.degrees(np.arctan2(H[zz,xx]-h0,n_*c)).max()); mid=mid if t=='A' else sky_-5   # the hidden side is drawn round its skyline
            i,_=view(H,c,((e[1]+.5)*c,(e[0]+.5)*c,h0),((cx+.5)*c,(cz+.5)*c),fov=80,W=2*W-80,up=U,down=45,paint=[(m,GR)]); i=i.resize((W-40,i.size[1]//2),Image.LANCZOS); hh=310; q0=int(np.clip((U-mid)*ppd/2-hh/2,0,i.size[1]-hh)); i=i.crop((0,q0,W-40,q0+hh)); Y=y+508+j*(hh+10); im.paste(i,(20,Y)); g.text((32,Y+4),t,font=F(38,True),fill=INK,stroke_width=4,stroke_fill=(250,250,250))
    im=im.crop((0,0,W,160+3*ROW-10)); im.save(_l[4]); print(im.size)
