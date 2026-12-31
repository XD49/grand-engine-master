# OUTCROPS-1: one outcrop from its find's side at 100 m and 40 m, calm air and snowfall. python outcrops_fog.py <folder with g_<seed>.bin> <picture.png> [seed]
import sys; from outcrops import *; from skyline import view; from PIL import Image,ImageDraw,ImageFont
W=1080; INK=(34,38,44); FOGC=np.array((206,211,216.)); F_=lambda s,B=False:ImageFont.truetype('C:/Windows/Fonts/'+('arialbd.ttf' if B else 'arial.ttf'),s)
from scipy.ndimage import map_coordinates
s=int(sys.argv[3]) if len(sys.argv)>3 else 1; f,F,st,O,q=one(sys.argv[1],s); C=f['C']; t=f['H']+f['W']; home=t[st['i']]
def fog(calm):   # the game's fog table: calm 180/850, snowfall 40/220; thinner with height, 35 % left 100 m over the start
    D=np.array((0,10,30,45,60))*(3 if calm else 2/3); V=np.array((0,.10,.50,.90,.98)); far=850 if calm else 220
    def g(d,h):
        a=np.where(np.asarray(d)<=D[-1],np.interp(d,D,V),np.interp(d,(D[-1],far),(.98,1))); return a*(1-.65*np.clip((h-home+10)/110,0,1))
    return g
P=sorted((o for o in O if o['kind']),key=lambda o:abs(o['high']-55)+.03*np.hypot(o['i'][0]-st['i'][0],o['i'][1]-st['i'][1])*C)
def spot(o,D):   # an eye D m from the nearest bare rock, on the find's side, in the forest
    c=np.array(o['cells']); a=np.array(o['at'],float); m=c[np.hypot(*(c-a).T).argmin()].astype(float); v=(a-m)/np.hypot(*(a-m)); e=m+v*D/C; return m,e
for o in P:
    r=[spot(o,D)[1] for D in(100,40)]; j=[tuple(np.round(e).astype(int)) for e in r]
    if all(F[k] for k in j) and all(t[k]<o['over']+t[o['at']]-15 for k in j): break
print(xz(f,o['i']),o['high'],o['over'],o['kind'],o['off'])
rng=np.random.default_rng(7); im=Image.new('RGB',(W,3000),(246,246,244)); g=ImageDraw.Draw(im); g.text((15,10),'One outcrop, two weathers',font=F_(42,True),fill=INK); g.text((15,64),f"Seed {s}. Its rock is {o['high']:.0f} m high. The game's own land and fog numbers.",font=F_(27),fill=INK); g.text((15,98),'My tool, not the game. The trunks are rough stand-ins.',font=F_(27),fill=INK); y=142
for D,calm,title in((100,1,'Calm air, from 100 m'),(100,0,'Snowfall, from 100 m'),(40,1,'Calm air, from 40 m'),(40,0,'Snowfall, from 40 m')):
    m,e=spot(o,D); h=float(map_coordinates(t,e[:,None],order=1)[0])+1.7; fov,up,dn=70,30,8; fg=fog(calm); v,_=view(t,C,((e[1]+.5)*C,(e[0]+.5)*C,h),((m[1]+.5)*C,(m[0]+.5)*C),fov=fov,W=W*2,up=up,down=dn,far=1200,fog=fg); d=ImageDraw.Draw(v); ppd=2*W/fov; az0=np.arctan2(m[0]-e[0],m[1]-e[1])
    n=int(.05*(2*220)**2); p=np.random.default_rng(11).uniform(-220,220,(n,2)); q2=e+p/C; r=np.hypot(*p.T); k=np.clip(np.round(q2).astype(int),0,f['n']-1); ok=(r>4)&F[tuple(k.T)]&(f['sl'][tuple(k.T)]<32); a=np.degrees((az0-np.arctan2(p[:,0],p[:,1])+np.pi)%(2*np.pi)-np.pi); ok&=np.abs(a)<fov/2+2
    for j in sorted(np.flatnonzero(ok),key=lambda j:-r[j]):   # trunks behind the ground are left out by a look along the line
        b=float(map_coordinates(t,q2[j][:,None],order=1)[0]); u=np.linspace(.05,.97,24); lin=map_coordinates(t,(e[:,None]+(q2[j]-e)[:,None]*u),order=1); hor=np.degrees(np.arctan2(lin-h,r[j]*u)).max(); ta=b+rng.uniform(4.5,13); w=rng.uniform(.10,.28); e0=max(np.degrees(np.arctan2(b-h,r[j])),hor); e1=np.degrees(np.arctan2(ta-h,r[j]))
        if e1<=e0: continue
        x=(a[j]+fov/2)*ppd; ww=max(1,np.degrees(w/r[j])*ppd/2); ff=float(fg(r[j],np.array(b))); c=tuple(int(z) for z in np.array((74,70,66))*(1-ff)+FOGC*ff); lean=rng.uniform(-.03,.03)*(e1-e0)*ppd; d.polygon([(x-ww,(up-e0)*ppd),(x+ww,(up-e0)*ppd),(x+ww*.5+lean,(up-e1)*ppd),(x-ww*.5+lean,(up-e1)*ppd)],fill=c)
    v=v.resize((W,v.size[1]//2),Image.LANCZOS); g.text((15,y),title,font=F_(32,True),fill=INK); im.paste(v,(0,y+44)); y+=44+v.size[1]+16
im.crop((0,0,W,y)).save(sys.argv[2]); print(y)
