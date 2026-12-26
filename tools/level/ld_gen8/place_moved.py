# LD-REBUILD-2: one boss place before and now: the ground, the mother's gate with its 600 m, the daughter's square, and the view from 500 m
# LDGEN2_DATA=<lands> python place_moved.py <cache before> <cache now> <seed> <place code> <out.png>
import sys,json; _m=sys.argv; sys.argv=['x','a','b']; import numpy as np; from biomes12 import field; from eight import PLACES,SEEN,stand,beside,mothergate,onfoot,HOLD; from sight_limit import eyes; from skyline import view; from PIL import Image,ImageDraw,ImageFont
s,b=int(_m[3]),int(_m[4]); d=field('n',s); c=d['cell']; up=d['up']; H=d['H']; k=np.where(np.isfinite(d['t']),d['k'],0); gx,gz=mothergate(d)[:2]; ga=(gz/c-.5,gx/c-.5); W=1080; INK=(28,30,34); BG=(228,230,233); GR=(176,120,96); DK=(120,46,30); F=lambda z,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',z); im=Image.new('RGB',(W,1700),BG); g=ImageDraw.Draw(im)
def T(x,y,t,z=26,b=False): g.text((x,y),t,font=F(z,b),fill=INK); assert x+g.textlength(t,font=F(z,b))<=W-8,t
Q=[]
for cache in _m[1:3]:
    B=np.load(f'{cache}/b{s}.npz')['B']; v=json.load(open(f'{cache}/b{s}.json'))['eight'][str(b)]; m=B==b; at,i=stand(d,b,m,beside(B,b),k,v['spot']); mid,E=eyes(d,m); foot=onfoot(d,m,v['spot']); Q.append(dict(m=m,B=B,v=v,at=at,i=i,mid=mid,E=E,foot=foot,gate=float(np.hypot(at[0]-ga[0],at[1]-ga[1])*c) if at else None))
    print(PLACES[b][0],s,v['spot'],'foot',round(foot,2),'seen',sum(e[2]>=SEEN for e in E),len(E),'daughter',at,i,'gate',Q[-1]['gate'],'place middle to gate',round(float(np.hypot(mid[0]-ga[0],mid[1]-ga[1])*c)),'walk',v['walk'])
pt=np.array([ga,*[q['mid'] for q in Q]]) if len(_m)<7 else np.array([q['mid'] for q in Q]); lo,hi=pt.min(0),pt.max(0); r=int(max((hi-lo).max()/2,60)+45); cz,cx=((lo+hi)/2).astype(int); w=522; T(20,8,f'{PLACES[b][0]} on seed {s}, before and now',42,True); T(20,66,'12 km land, by my tools. Not a picture from the game.')
f=w/(2*r); pad=lambda a,e:np.pad(a,r,mode='constant',constant_values=e)[cz:cz+2*r,cx:cx+2*r]; h=pad(up,0.); L=pad(d['L'],False); g1,g0=np.gradient(h,c); g1,g0=g1,g0; t=np.clip(1+.6*(g0-g1)*.6/np.sqrt(1+g0**2+g1**2),.6,1.16)
for n,(q,name) in enumerate(zip(Q,('Before','Now'))):
    x=12+n*(w+12); T(x+4,108,name,34,True); I=np.full((*h.shape,3),208.); I[pad(q['m'],False)]=GR; I*=t[...,None]; I[~L]=250; M=Image.fromarray(np.clip(I,0,255).astype('u1')[::-1]).resize((w,w),Image.BICUBIC); D=ImageDraw.Draw(M); p=lambda u:((u[1]-cx+r+.5)*f,w-(u[0]-cz+r+.5)*f)
    a,e=p(ga); R=HOLD/c*f
    for j in range(0,360,8): D.arc((a-R,e-R,a+R,e+R),j,j+4,fill=INK,width=3)
    if 0<a<w and 0<e<w: D.rectangle((a-13,e-13,a+13,e+13),fill=INK); D.text((a,e),'M',font=F(22,True),fill=(255,255,255),anchor='mm')
    if q['at']: a,e=p(q['at']); u=max(6,40/c*f); D.rectangle((a-u,e-u,a+u,e+u),fill=DK,outline=(255,255,255),width=2)
    st=p(d['i'])
    if 0<st[0]<w and 0<st[1]<w: D.rectangle((st[0]-9,st[1]-9,st[0]+9,st[1]+9),fill=(40,110,190),outline=(255,255,255),width=2)
    z=500/c*f; D.rectangle((14,w-22,14+z,w-16),fill=INK); D.text((14,w-56),'500 m',font=F(26,True),fill=INK); im.paste(M,(x,156))
    best=max(q['E'],key=lambda e:e[2]); h0=float(H[best[0],best[1]])+1.7; zz,xx=np.nonzero(q['m']); mid=float(np.median(np.degrees(np.arctan2(up[zz,xx]-h0,np.hypot(zz-best[0],xx-best[1])*c)))); V,_=view(H,c,((best[1]+.5)*c,(best[0]+.5)*c,h0),((q['mid'][1]+.5)*c,(q['mid'][0]+.5)*c),fov=80,W=2*w,up=45,down=45,paint=[(q['m'],GR)]); V=V.resize((w,V.size[1]//2),Image.LANCZOS); hh=230; y0=int(np.clip((45-mid)*w/80-hh/2,0,V.size[1]-hh)); im.paste(V.crop((0,y0,w,y0+hh)),(x,156+w+52)); T(x+4,156+w+10,'From 500 m, his best side',26,True)
    y=156+w+52+hh+14; i=q['i']
    for l in(f"He can walk on {q['foot']*100:.0f} % of it",f"Seen from {sum(e[2]>=SEEN for e in q['E'])} of {len(q['E'])} sides",f"Daughter's ground climbs {i[80]:.0f} m" if i[80] is not None else 'No ground for a daughter',f"She stands {'inside the place' if not i.get('beside') else str(i['beside'])+' m beside it'}",f"Daughter to the mother's gate: {q['gate']:,.0f} m" if q['at'] else ''): T(x+4,y,l,26); y+=36
y+=14; T(20,y,"M: the mother's gate, dotted: 600 m round it. Dark red: the daughter's 80 m square."); y+=36; T(20,y,'Brown: the boss place. Blue: where he starts, if it is on the map.'); y+=36; T(20,y,"Both sides are measured with today's rule for the daughter's spot.")
im.crop((0,0,W,y+48)).save(_m[5]); print(im.size)
