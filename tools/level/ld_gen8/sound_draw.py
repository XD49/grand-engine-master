# LD-SOUND-LAND-1: the pictures. LDGEN2_DATA=<dumps> python sound_draw.py <biome cache> <out folder>
import sys; from drain50 import *; from PIL import Image,ImageDraw,ImageFont
from scipy.ndimage import binary_erosion,zoom
C,OUT=sys.argv[1],sys.argv[2]; INK=(28,30,33); PAPER=(238,238,235); BLUE=np.array((52,92,140.)); RED=(150,30,40)
Fo=lambda n,b=False:ImageFont.truetype('C:/Windows/Fonts/'+('arialbd.ttf' if b else 'arial.ttf'),n)
def shade(H,L,c):
    gz,gx=np.gradient(H,c); s=np.clip(.62+(-gx*.6-gz*.6)*.9,.2,1.05); im=np.stack([s*205,s*208,s*212],-1); im[~L]=(247,248,250); return im
def crop(s,mid,half,W=1040,hole=True):   # a square of the land, `half` cells each way, water that has no way out in blue
    N,c,st,H,Wa,A,L=land(s); F=flood(H,L); d=np.where(L,F-H,0); n=2*half; Hp=np.pad(H,half); Lp=np.pad(L,half); dp=np.pad(np.where(Wa>0,0,d),half); wp=np.pad(Wa,half); z,x=mid; sl=np.s_[z:z+n,x:x+n]; k=W/n
    im=shade(Hp[sl],Lp[sl],c); m=dp[sl]>=LAKE; a=np.clip(.45+dp[sl]/60,0,.95)[...,None]; im=np.where(m[...,None],im*(1-a)+BLUE*a,im); im=np.where((wp[sl]>0)[...,None],im*.45+np.array((150,180,200))*.55,im)
    I=Image.fromarray(np.clip(im,0,255).astype('u1')).resize((W,W),Image.BICUBIC).transpose(Image.FLIP_TOP_BOTTOM); D=ImageDraw.Draw(I); p=lambda q:((q[1]-x+half+.5)*k,W-(q[0]-z+half+.5)*k)
    return I,D,p,k/c,(N,c,st,H,Wa,A,L,F,d)
def bar(D,m,k,W): D.line((30,W-34,30+m*k,W-34),fill=INK,width=8); D.text((30,W-82),f'{m} m',font=Fo(34,True),fill=INK)
def tag(D,q,t,dx=26,dy=-60,f=34):
    x,y=q; D.ellipse((x-11,y-11,x+11,y+11),fill=RED,outline='white',width=3); b=D.textbbox((x+dx,y+dy),t,font=Fo(f,True)); D.rectangle((b[0]-8,b[1]-6,b[2]+8,b[3]+6),fill=PAPER); D.text((x+dx,y+dy),t,font=Fo(f,True),fill=INK)
def section(g,a,b,wide,title,marks=(),W=1040,h=400,lab=None):   # the ground along a line
    N,c,st,H,Wa,A,L,F,d=g; q=np.linspace(0,1,400); z=a[0]+(b[0]-a[0])*q; x=a[1]+(b[1]-a[1])*q; from scipy.ndimage import map_coordinates as mc
    y=mc(H,[z,x],order=1); f=mc(F,[z,x],order=1); T=np.hypot(b[0]-a[0],b[1]-a[1])*c; lo,hi=y.min()-3,max(f.max(),y.max())+3; st_=10 if hi-lo<70 else 20; I=Image.new('RGB',(W,h),PAPER); D=ImageDraw.Draw(I); X=lambda t:110+t*(W-140); Y=lambda v:h-70-(v-lo)/(hi-lo)*(h-150)
    D.text((20,10),title,font=Fo(32,True),fill=INK); D.polygon([(X(t),Y(v)) for t,v in zip(q,np.maximum(f,y))]+[(X(1),Y(lo)),(X(0),Y(lo))],fill=(140,168,196)); D.polygon([(X(t),Y(v)) for t,v in zip(q,y)]+[(X(1),Y(lo)),(X(0),Y(lo))],fill=(105,108,112))
    for v in (np.ceil(lo/st_)*st_+st_*i for i in range(20)):
        if v<hi: D.text((20,Y(v)-16),f'{v:.0f} m',font=Fo(28),fill=INK); D.line((100,Y(v),X(1),Y(v)),fill=(170,172,175),width=1)
    D.text((X(0),h-52),'0',font=Fo(28),fill=INK); D.text((X(1)-110,h-52),f'{T:.0f} m',font=Fo(28),fill=INK); return I
def page(name,head,parts,foot):
    H_=[]; W=1080
    for t in head: H_.append(('t',t))
    h=20+sum(62 if i==0 else 44 for i in range(len(head)))+sum(p.size[1]+18 for p in parts)+42*len(foot)+20; I=Image.new('RGB',(W,h),PAPER); D=ImageDraw.Draw(I); y=16
    for i,t in enumerate(head): D.text((20,y),t,font=Fo(42 if i==0 else 32,i==0),fill=INK); y+=62 if i==0 else 44
    for p in parts: I.paste(p,(20,y)); y+=p.size[1]+18
    for t in foot: D.text((20,y),t,font=Fo(28),fill=INK); y+=42
    I.save(f'{OUT}/{name}.png'); print(name,I.size)
KEY=['Blue: a hole with no way out. Pale: a lake the generator knows about.','A map from the Level Designer\'s tools. It is not the game.']
near=lambda s,b:next(e['at'] for e in json.load(open(f'{C}/near{s}.json')) if e['b']==b)
def mouth(s): N,c,st,H,W,A,L=land(s); return land.out
# 1: the river mouths, the deepest and the one with a daughter in it
o=mouth(44); z=(966,118); I,D,p,k,g=crop(44,(967,120),110); tag(D,p(o),'The plug'); bar(D,500,k,1040); N,c,st,H,Wa,A,L,F,d=g; m=(d>=LAKE)&(Wa<=0); hole=label(d>=.01,EIGHT)[0]; hole=hole==hole[tuple(o)]; q=np.argwhere(hole); e=np.hypot(*(q-np.array(o)).T); far=next(v for v in q[e.argsort()[::-1]][::7] if all(hole[tuple((np.array(o)+(v-np.array(o))*w).round().astype(int))] for w in np.linspace(0,1,60))); u=(np.array(o)-far)/np.hypot(*(np.array(o)-far)); a=far-u*14; b=np.array(o)+u*26
page('mouth_seed44',['The worst river mouth, seed 44: 32 m deep','The river runs into the ground at one cell.'],[I,section(g,a,b,0,'Along the hole, out to the flat snow on the right')],KEY)
at=near(3,18); o=mouth(3); I,D,p,k,g=crop(3,(976,128),110); tag(D,p(o),'The plug',30,-20); tag(D,p(at),"Still Lake's daughter",-440,-120); bar(D,500,k,1040); page('mouth_seed3',['Seed 3: a daughter stands in the hole','Full of water, she would be 24 m under.'],[I],KEY)
# 2: home
I,D,p,k,g=crop(9,land(9)[2],36); st=g[2]; tag(D,p(st),'Home'); bar(D,100,k,1040); D_=json.load(open(f'{os.environ["S"]}/dr/all.json'))['9']['home'][0]['at']; v=np.array(D_)-np.array(st); u=v/np.hypot(*v); page('home_seed9',['The worst home, seed 9: a hole 9.5 m deep','It starts 93 m from home.'],[I,section(g,np.array(st),np.array(D_)+u*22,0,'From home (left) across the hole')],KEY)
# 3: the grid's edge
N,c,st,H,Wa,A,L=land(50); E=np.fromfile(f'{DIR}/n_50.edge','<f4').reshape(N,N); zz,xx=np.indices(L.shape); gg=np.minimum(np.minimum(zz,N-1-zz),np.minimum(xx,N-1-xx)); im=shade(H,L,c); cut=binary_dilation(L&(np.abs(E-((gg+.5)*c-2*c))<.05)&(gg<2.5),EIGHT,iterations=5); im[cut]=RED
I=Image.fromarray(np.clip(im,0,255).astype('u1')).transpose(Image.FLIP_TOP_BOTTOM).resize((1040,1040),Image.LANCZOS); D=ImageDraw.Draw(I); D.rectangle((0,0,1039,1039),outline=INK,width=3); page('edge_seed50',['The worst edge, seed 50','Red: 6.6 km of coast cut straight by the map\'s end.','Past it lie 20 m of flat snow, then nothing.'],[I],['The frame is the end of the grid, 12 km across.',KEY[1]])
