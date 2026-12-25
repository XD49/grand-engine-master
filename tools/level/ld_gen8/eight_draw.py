# LD-GIANT-6 pictures: the eight one-of-a-kind places and the summit. LDGEN2_DATA=<lands> LANDS=<pickles> python eight_draw.py <cache with b<seed>> <outdir> map|six|places|summit...
import sys,json,os; _d=sys.argv; import open_draw; from open_draw import *; from eight import PLACES,way as walkto
C_,OUT=_d[1:3]; SUB='New 12 km land, by my tools. Not a picture from the game.'
import biomes12; field=lambda s:biomes12.field('n',s); J=lambda s:json.load(open(f'{C_}/b{s}.json')); NO={b:n+1 for n,b in enumerate(PLACES)}
ECOL={17:(176,120,96),18:(92,164,190),27:(206,170,92),28:(118,150,92),37:(190,130,160),38:(84,140,134),47:(222,206,150),48:(104,100,44)}; SUMMIT=(122,74,132); T4=[(232,235,239),(206,211,218),(176,183,193),(146,154,167)]
LINE={17:'a narrow valley between two walls',18:'a wide frozen lake',27:'a ledge: wall behind, drop in front',28:'a hill that stands alone',37:'a round basin, closed on most sides',38:'a gap between two heights',47:'a flat top, high up',48:'a long arm of the mountain'}
def T(g,x,y,s,z=26,b=False,f=INK,a=None,halo=0): g.text((x,y),s,font=F(z,b),fill=f,anchor=a,stroke_width=halo,stroke_fill=(250,250,250)); assert a or x+g.textlength(s,font=F(z,b))<=W-4,s
def dot(g,x,y,b,r): g.ellipse((x-r,y-r,x+r,y+r),fill=(252,252,252),outline=INK,width=max(2,r//5)); g.text((x,y),str(NO[b]),font=F(int(r*1.4),True),fill=INK,anchor='mm')
def land(d,B,w):
    H=d['up']; L=d['L']; I=np.full((*B.shape,3),250.); k=np.where(B==50,5,B//10); gz,gx=np.gradient(H,d['cell'])
    for q in range(4): I[k==q+1]=T4[q]
    for b,c in ECOL.items(): I[B==b]=c
    I[B==50]=SUMMIT; I*=np.where(L,np.clip(1+.3*((gx-gz)*.6/np.sqrt(1+gx**2+gz**2)),.72,1.15),1)[...,None]; return Image.fromarray(np.clip(I,0,255).astype('u1')[::-1]).resize((w,w),Image.LANCZOS)
def draw(im,s,x,y,w,lines=True,r=17):
    d=field(s); B=np.load(f'{C_}/b{s}.npz')['B']; o=J(s); im.paste(land(d,B,w),(x,y)); g=ImageDraw.Draw(im); n=d['n']; P=lambda i:(x+(i[1]+.5)/n*w,y+w-(i[0]+.5)/n*w)
    if lines:
        for b,v in o['eight'].items():
            b=int(b); l=[P(i) for i in walkto(d,tuple(v['spot']))][::4]
            if b%10==7: g.line(l,fill=(250,250,250),width=9,joint='curve'); g.line(l,fill=INK,width=4,joint='curve')
            else:
                c=np.r_[0,np.cumsum(np.hypot(*np.diff(np.array(l),axis=0).T))]
                for q in np.arange(0,c[-1],14): e=[(np.interp(q+u,c,[p[0] for p in l]),np.interp(q+u,c,[p[1] for p in l])) for u in(0,7)]; g.line(e,fill=(70,76,88),width=4)
    a=P(d['i']); h=r*.6; g.rectangle((a[0]-h,a[1]-h,a[0]+h,a[1]+h),fill=INK,outline=(255,255,255),width=2)
    p=d['S']['peak']; t=P((p[1]/d['cell'],p[0]/d['cell'])); h*=.62; g.polygon([(t[0],t[1]-h*1.4),(t[0]+h*1.2,t[1]+h),(t[0]-h*1.2,t[1]+h)],fill=(255,255,255),outline=INK)
    
    for b,v in o['eight'].items():   # the number stands beside the place, away from the start
        q=P(v['spot']); u=np.array(q)-np.array(a); u=u/np.hypot(*u)*(w*.026+r+3); e=np.array(q)+u; k=np.clip(e,(x+r,y+r),(x+w-r,y+w-r)); e=k if np.hypot(*(k-e))<4 else max((np.clip(k+np.array(v_)*1.9*r,(x+r,y+r),(x+w-r,y+w-r)) for v_ in((0,-1),(0,1),(1,0),(-1,0))),key=lambda v_:np.hypot(*(v_-np.array(q)))); dot(g,e[0],e[1],int(b),r)
    return g,o,d
def one(s):
    w=1048; im=Image.new('RGB',(W,112+w+640),BG); g=ImageDraw.Draw(im); head(g,f'Eight boss places and the summit, seed {s}',SUB); g,o,d=draw(im,s,16,112,w); y=112+w+14
    T(g,20,y,'Walk from the start',28,True); y+=42
    for b,v in o['eight'].items(): b=int(b); g.rectangle((20,y+5,58,y+37),fill=ECOL[b],outline=INK); T(g,70,y,f"{NO[b]}  {v['name']}",28,True); T(g,300,y,f"{v['walk']/1000:.1f} km",28); T(g,410,y+2,f"Tier {b//10}, {'on the way out' if b%10==7 else 'off the path'}: {LINE[b]}",24); y+=46
    g.rectangle((20,y+5,58,y+37),fill=SUMMIT,outline=INK); T(g,70,y,'Summit',28,True); T(g,300,y,f"{o['summit_at']['walk']/1000:.1f} km",28); T(g,410,y+2,'The last biome, with the tower. The end is a climb',24); y+=56
    T(g,20,y,'Full line: the walk to a place on the way out. Dotted: to one off the path.'); y+=36; T(g,20,y,'Square: start. Triangle: the tower. The darker the grey, the higher the tier.'); im=im.crop((0,0,W,y+48)); im.save(OUT+f'/eight_seed{s}.png'); print('map',im.size)
def six(seeds):
    w=522; im=Image.new('RGB',(W,190+3*(w+50)+6),BG); g=ImageDraw.Draw(im); head(g,'The eight places on six more seeds',SUB); T(g,20,102,'The number is the place, the colour is its kind. Violet is the summit.'); T(g,20,136,'Under each map: the walk from the start in km, places 1 to 8.')
    for n,s in enumerate(seeds):
        x=12+n%2*(w+12); y=180+n//2*(w+50); g,o,d=draw(im,s,x,y,w,False,15); T(g,x+8,y+6,f'Seed {s}',28,True,halo=4); T(g,x+4,y+w+4,'  '.join(f"{v['walk']/1000:.1f}" for v in o['eight'].values()),27)
    im.save(OUT+'/eight_six_seeds.png'); print('six',im.size)
def places(s):   # what he sees from 500 m, on the side where most of it is in view
    d=field(s); B=np.load(f'{C_}/b{s}.npz')['B']; o=J(s); c=d['cell']; up=d['up']; w=522; h=None; im=Image.new('RGB',(W,1900),BG); g=ImageDraw.Draw(im); head(g,f'What each place looks like from 500 m, seed {s}','Seen at eye height from a good side. By my tools, not from the game.')
    for n,(b,v) in enumerate(o['eight'].items()):
        b=int(b); m=B==b; z,x=np.nonzero(m); pick=np.linspace(0,len(z)-1,80).astype(int); q=np.linspace(0,1,52)[1:-1][:,None]; best=((-1,0),)
        cz,cx=z.mean(),x.mean()
        for a in np.arange(48)*np.pi/24:
            ez,ex=cz+500/c*np.sin(a),cx+500/c*np.cos(a)
            if not(0<=ez<d['n']-1 and 0<=ex<d['n']-1) or not d['L'][int(ez),int(ex)]: continue
            e=up[int(ez),int(ex)]+1.7; Z=ez+(z[pick]-ez)*q; X=ex+(x[pick]-ex)*q; f=float((up[Z.round().astype(int),X.round().astype(int)]<=e+(up[z[pick],x[pick]]+.5-e)*q).all(0).mean()); u=1. if f>=.2 else 0.; g_=lambda q_:float(up[int(np.clip(cz+q_[0]/c,0,d['n']-1)),int(np.clip(cx+q_[1]/c,0,d['n']-1))]); s_,k_=np.sin(a),np.cos(a); h0=g_((0,0)); wall=min(g_((250*k_,-250*s_)),g_((-250*k_,250*s_)))-max(h0,g_((250*s_,250*k_))); best=max(best,((u,wall) if PLACES[b][1] in('cut','pass') else (f,0),f,ez,ex))   # a cut and a gap are looked at along their length
        _,f,ez,ex=best; im2,_=view(d['H'],c,((ex+.5)*c,(ez+.5)*c,float(d['H'][int(ez),int(ex)])+1.7),((cx+.5)*c,(cz+.5)*c),fov=70,W=w*2,up=22,down=14,paint=[(m,ECOL[b])]); im2=im2.resize((w,im2.size[1]//2),Image.LANCZOS); h=im2.size[1]; X=12+n%2*(w+12); Y=112+n//2*(h+84); T(g,X+4,Y,f"{NO[b]}  {v['name']}",28,True); T(g,X+4,Y+38,f"{v['ha']:.0f} ha, {v['longest']} m long. {f*100:.0f} % of it in view",24); im.paste(im2,(X,Y+72)); print(b,v['name'],round(f,2))
    im=im.crop((0,0,W,112+4*(h+84)+8)); im.save(OUT+f'/places_seed{s}.png'); print('places',im.size)
def summit(seeds):   # the summit tinted, from the start: the plain view beside the tinted one, cut to the crown
    vs=[]
    for s in seeds:
        d=field(s); d['e']={'S':d['S']}; B=np.load(f'{C_}/b{s}.npz')['B']; o=J(s); r=[]
        for p in(None,[(B==50,SUMMIT)]): v=sky(d,40,1080,paint=p); w,h=v.size; r.append(v.resize((522,round(h*522/w)),Image.LANCZOS))
        vs.append((s,r,o['summit_at'],np.degrees(np.arctan2(o['summit_at']['across'],np.hypot(d['S']['peak'][0]-d['st'][0],d['S']['peak'][1]-d['st'][1]))))); print(s,round(float(vs[-1][3]),1),flush=True)
    h=vs[0][1][0].size[1]; im=Image.new('RGB',(W,150+len(vs)*(h+44)),BG); g=ImageDraw.Draw(im); head(g,'The summit from the start',SUB); T(g,20,106,'Left: plain. Right: the summit biome in violet, only to show where it is.')
    for n,(s,r,q,a) in enumerate(vs): y=146+n*(h+44); T(g,20,y,f"Seed {s}. The summit is {q['across']} m across and {q['ha']:.1f} ha",26); im.paste(r[0],(12,y+38)); im.paste(r[1],(546,y+38))
    im.save(OUT+'/summit_from_start.png'); print('summit',im.size)
for k in _d[3:]: {'map':lambda:one(1),'six':lambda:six([2,3,4,5,6,7]),'places':lambda:places(1),'summit':lambda:summit([1,2,3,4,5])}[k]()
