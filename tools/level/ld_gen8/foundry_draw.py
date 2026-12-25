# LD-FOUNDRY-1 pictures. python foundry_draw.py <biome cache> <foundry cache> <outdir> map|walks|strip|six [seed ...]
import sys,json; _a=sys.argv; import numpy as np; from PIL import Image,ImageDraw,ImageFont; from scipy.ndimage import uniform_filter
BIO,FO,OUT,KIND=_a[1:5]; SEEDS=[int(v) for v in _a[5:]] or [1]; W=1080; C=12000/1224; N=1224; INK=(28,30,34); BG=(228,230,233); FIRE=(214,110,38); SUB='12 km land, by my tools. Not a picture from the game.'
F=lambda s,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',s)
T4=[(226,231,238),(190,198,209),(150,160,174),(112,122,140)]
LAY={102:(150,120,104),103:(70,52,48),104:(70,52,48),105:(70,52,48),101:(20,20,24)}; NAMES={102:'Kill ground',103:'Trench 3, newest',104:'Trench 2',105:'Trench 1, oldest',101:'Wall and gate',106:'Old town',107:'Staging ground'}
MARK={106:('T','Old town'),107:('S','Staging ground'),108:('B','Ridge battery over home'),201:('w','Dead at the wire gap'),202:('h','Field hospital'),203:('c','Dead column of war machines'),204:('r','Trench facing backwards'),205:('f','Camp round dead fires'),206:('l','Line of the retreat'),401:('V','Hot vent field'),402:('A','Aircraft graveyard'),403:('L','Big frozen lake')}
KCOL={11:(150,178,196),12:(236,238,240),13:(205,197,181),14:(150,146,190),15:(196,170,186),16:(168,190,182),21:(128,146,132),22:(104,134,158),23:(146,130,108),24:(116,112,122),31:(112,118,130),32:(76,78,86),41:(62,72,98),42:(34,37,45),43:(96,112,150),50:(122,74,132)}
def load(s): return np.load(f'{BIO}/b{s}.npz'),np.load(f'{FO}/f{s}.npz'),json.load(open(f'{FO}/f{s}.json')),json.load(open(f'{BIO}/b{s}.json'))
def shade(I,H,L): gz,gx=np.gradient(H,C); return I*np.where(L,np.clip(1+.3*((gx-gz)*.6/np.sqrt(1+gx**2+gz**2)),.74,1.14),1)[...,None]
def img(I,box,w): a,b,c,e=box; return Image.fromarray(np.clip(I[a:b,c:e],0,255).astype('u1')[::-1]).resize((w,w),Image.LANCZOS if b-a>w else Image.BICUBIC)
def base(z,f,front=True):
    I=np.full((N,N,3),250.); k=z['k']
    for q in range(4): I[k==q+1]=T4[q]
    I[z['B']==50]=(122,74,132)
    if front:
        I[f['tree']&(k>0)]*=np.array((.90,.93,.90))
        for c,v in LAY.items(): I[f['M']==c]=v
    return shade(I,z['up'],z['L'])
def kinds(z,f,after):   # every kind of ground and place in its own colour
    B=f['B'] if after else z['B']; I=np.full((N,N,3),250.)
    for b,v in KCOL.items(): I[B==b]=v
    for b in(17,18,27,28,37,38,47,48): I[z['B']==b]=(176,120,96)
    if after:
        M=f['M']
        for c in np.unique(M[M>0]): I[M==c]=LAY.get(int(c)) or ((120,96,84) if c<300 else (60,64,72) if c<400 else (92,164,190))
    return shade(I,z['up'],z['L'])
def text(g,x,y,s,z=25,b=False,fill=INK,halo=False,w=W): g.text((x,y),s,font=F(z,b),fill=fill,stroke_width=4 if halo else 0,stroke_fill=(250,250,250)); assert x+g.textlength(s,font=F(z,b))<=w-4,s
def dot(g,p,t,r=15,fill=(250,250,250),ink=INK,sq=False,size=22):
    x,y=p; (g.rectangle if sq else g.ellipse)((x-r,y-r,x+r,y+r),fill=fill,outline=INK,width=3); g.text((x,y),t,font=F(size,True),fill=ink,anchor='mm')
def poly(g,P,l,w,col=INK,dash=0):
    q=[P(i) for i in l]
    if not dash: g.line(q,fill=col,width=w,joint='curve'); return
    m=np.r_[0,np.cumsum(np.hypot(*np.diff(np.array(q),axis=0).T))]; q=np.array(q)
    for a in np.arange(0,m[-1],dash*2): b=np.linspace(a,min(a+dash,m[-1]),4); g.line(list(zip(np.interp(b,m,q[:,0]),np.interp(b,m,q[:,1]))),fill=col,width=w)
DARK=(150,62,40)
def daughters(g,P,o,r=20):
    for n,(b,v) in enumerate(sorted(o['daughters'].items())): dot(g,P(v['at']),str(n+1),r,DARK,(255,255,255),size=int(r*1.35))
REM=[106,107,201,202,203,204,205,206]
def gate(g,P,o,r=15): x,y=P(o['gate']); g.polygon([(x-r,y+r*.7),(x-r,y-r*.8),(x+r,y-r*.8),(x+r,y+r*.7)],fill=INK,outline=(255,255,255)); g.text((x,y),'M',font=F(int(r*1.35),True),fill=(255,255,255),anchor='mm')
def home(g,P,J,r=10): x,y=P(J['start']); g.rectangle((x-r,y-r,x+r,y+r),fill=(40,110,190),outline=(255,255,255),width=2)
def remains(g,P,o,r):
    for v in o['sites']:
        if v['code'] in REM: dot(g,P(v['at']),MARK[v['code']][0],r,(236,226,206),size=int(r*1.45))
def lines(g,P,o,w=1.):
    for v in o['rail'].values(): poly(g,P,v['line'],max(2,int(5*w)),(94,70,52))
    for v in o['mast'].values():
        if v: poly(g,P,v['line'],max(2,int(4*w)),(36,44,66),dash=7)
def head(g,t,s): text(g,20,8,t,42,True); text(g,20,66,s)
def key(g,x,y,sw,t):
    if sw[0]=='box': g.rectangle((x,y+5,x+34,y+33),fill=sw[1],outline=INK)
    elif sw[0]=='line': g.line((x,y+19,x+34,y+19),fill=sw[1],width=6)
    elif sw[0]=='dash': [g.line((x+a,y+19,x+a+8,y+19),fill=sw[1],width=5) for a in(0,13,26)]
    elif sw[0]=='dots': [g.ellipse((x+a,y+15,x+a+7,y+22),fill=sw[1]) for a in(0,13,26)]
    else: dot(g,(x+17,y+19),sw[1],15,sw[2],sw[3],sq=sw[0]=='sq')
    text(g,x+46,y,t,25)
def big(s,near=False):
    z,f,o,J=load(s); w=1048; top=110; box=window(J,1700) if near else (0,N,0,N); a,b,c,e=box; im=Image.new('RGB',(W,top+w+620),BG); g=ImageDraw.Draw(im); head(g,f'The front round home, seed {s}' if near else f'The mother and her eight daughters, seed {s}',SUB+' My own study.'); P=lambda i:(16+(i[1]+.5-c)/(e-c)*w,top+w-(i[0]+.5-a)/(b-a)*w)
    m=Image.new('RGB',(W,top+w),BG); m.paste(img(base(z,f),box,w),(16,top)); h=ImageDraw.Draw(m); lines(h,P,o,1.6 if near else .8); remains(h,P,o,22 if near else 11); daughters(h,P,o,26 if near else 19); gate(h,P,o,24 if near else 17); home(h,P,J,16 if near else 11); im.paste(m.crop((16,top,16+w,top+w)),(16,top))
    y=top+w+14; L=[(('box',(40,110,190)),'Home'),(('sq','M',INK,(255,255,255)),"The mother's gate"),(('dot','1',DARK,(255,255,255)),'A daughter'),(('line',(94,70,52)),'Rail'),(('dash',(36,44,66)),'Mast line'),(('box',LAY[101]),"The mother's wall"),(('box',LAY[102]),'Kill ground'),(('box',LAY[103]),'Trenches')]
    for n,(q,t) in enumerate(L): key(g,20,y+n*40,q,t)
    if near: R=[(('dot',MARK[q][0],(236,226,206),INK),MARK[q][1]) for q in REM if any(v['code']==q and a<=v['at'][0]<b and c<=v['at'][1]<e for v in o['sites'])]; [key(g,480,y+n*40,q,t) for n,(q,t) in enumerate(R)]; end=[f'{(b-a)*C/1000:.1f} km across. Letters are what the rebels and the old world left.']
    else:
        for n,(q,v) in enumerate(sorted(o['daughters'].items())): key(g,480,y+n*40,('dot',str(n+1),DARK,(255,255,255)),f"{v['place']}, tier {int(q)//10}, {v['walk']/1000:.1f} km on foot")
        end=['Greys are the four tiers, darker is harder. Purple is the summit.','The blizzard ring starts at the edge of the land.','Letters are the rebel remains. The next picture names most of them.','S staging ground, l line of the retreat.']
    for n,t in enumerate(end): text(g,20,y+336+n*34,t)
    im=im.crop((0,0,W,y+336+34*len(end)+14)); im.save(f'{OUT}/'+(f'front_seed{s}.png' if near else f'map_seed{s}.png')); print(im.size)
def five(seeds):
    w=520; rows=(len(seeds)+2)//2; im=Image.new('RGB',(W,116+rows*(w+48)),BG); g=ImageDraw.Draw(im); head(g,'The same rules on five seeds',SUB+' My own study.')
    for n,s in enumerate(seeds):
        z,f,o,J=load(s); x=12+(n%2)*(w+16); y=112+(n//2)*(w+48); text(g,x+2,y,f'Seed {s}',28,True); m=Image.fromarray(np.asarray(img(base(z,f),(0,N,0,N),w))); h=ImageDraw.Draw(m); P=lambda i:((i[1]+.5)/N*w,w-(i[0]+.5)/N*w); lines(h,P,o,.45); daughters(h,P,o,14); gate(h,P,o,13); home(h,P,J,7); im.paste(m,(x,y+42))
    x=12+(len(seeds)%2)*(w+16); y=112+(len(seeds)//2)*(w+48)+42
    if len(seeds)%2:
        for n,(q,t) in enumerate([(('box',(40,110,190)),'Home'),(('sq','M',INK,(255,255,255)),"The mother's gate"),(('dot','1',DARK,(255,255,255)),'A daughter, 1 to 8'),(('line',(94,70,52)),'Rail'),(('dash',(36,44,66)),'Mast line'),(('box',LAY[102]),'Kill ground and trenches'),(('box',(122,74,132)),'Summit')]): key(g,x+20,y+20+n*48,q,t)
        text(g,x+20,y+376,'1 and 2 are tier 1, 7 and 8 tier 4.',25); text(g,x+20,y+410,'Each map is 12 km across.',25)
    im.save(f'{OUT}/five_seeds.png'); print(im.size)
def window(J,r=2600): h=int(r/C); i,j=J['start']; a=int(np.clip(i-h,0,N-2*h)); c=int(np.clip(j-h,0,N-2*h)); return a,a+2*h,c,c+2*h
def walkmap(g,im,I,box,xy,w,J,o,key_,small=False):
    im.paste(img(I,box,w),xy); a,b,c,e=box; P=lambda i:(xy[0]+(i[1]+.5-c)/(e-c)*w,xy[1]+w-(i[0]+.5-a)/(b-a)*w)
    for q in o['walks']: poly(g,P,q['line'],3 if small else 8,(250,250,250)); poly(g,P,q['line'],2 if small else 4,INK)
    if not small:
        for q in o['walks']: dot(g,P(q['line'][-1]),str(q[key_]['kinds']),21,size=26)
    x,y=P(J['start']); r=5 if small else 10; g.rectangle((x-r,y-r,x+r,y+r),fill=INK,outline=(255,255,255),width=2)
def walks(s):
    z,f,o,J=load(s); w=620; im=Image.new('RGB',(W,2*w+320),BG); g=ImageDraw.Draw(im); head(g,f'How many kinds he passes in 2 km, seed {s}',SUB); box=window(J); NA=('To the mountain','To its left','Away from it','To its right')
    for n,(k,t,af) in enumerate((('before','Today',False),('after','With the foundry',True))):
        y=130+n*(w+54); text(g,20,y-34 if 0 else y,t,32,True); walkmap(g,im,kinds(z,f,af),box,(16,y+46),w,J,o,k); x=660; text(g,x,y+46,'Kinds on each walk',28,True)
        for j,q in enumerate(o['walks']): text(g,x,y+96+j*100,f'{NA[j]}: {q[k]["kinds"]}',28,True); e=q[k]['longest_empty']; text(g,x,y+132+j*100,f'longest stretch with no place: {e/1000:.1f} km' if e>=1000 else f'longest stretch with no place: {e} m',22)
        text(g,x,y+516,'A kind is a sub-biome or a place',22); text(g,x,y+544,'within 100 m of his way.',22); text(g,x,y+584,'Map: 5.2 km across, home in the middle.',22)
    im.save(f'{OUT}/walks_seed{s}.png'); print('walks',im.size)
def six(seeds):
    w=256; im=Image.new('RGB',(W,190+3*(w+66)+10),BG); g=ImageDraw.Draw(im); head(g,'Before and after on six more seeds',SUB); text(g,20,100,'Each pair: today on the left, with the foundry on the right. 5.2 km across, home in the middle.',23); text(g,20,132,'Numbers: kinds passed on the four 2 km walks together.',23)
    for n,s in enumerate(seeds):
        z,f,o,J=load(s); x=16+(n%2)*(2*w+20); y=176+(n//2)*(w+66); a,b=[len(set().union(*[q[k]['list'] for q in o['walks']])) for k in('before','after')]; text(g,x+2,y,f'Seed {s}: {a} kinds, then {b}',28,True); box=window(J)
        for m,(k,af) in enumerate((('before',False),('after',True))): walkmap(g,im,kinds(z,f,af),box,(x+m*(w+4),y+44),w,J,o,k,True)
    im.save(f'{OUT}/six_seeds.png'); print('six',im.size)
def strip(s):
    z,f,o,J=load(s); A=o['axis']; pos,lat=f['pos'],f['lat']; up=z['up']; L=z['L']; S0=A['start_at']; ln=np.array(A['line'],float); dl=np.r_[0,np.cumsum(np.hypot(*np.diff(ln,axis=0).T))*C]; END=A['long']; H=1240; px=lambda p:150+p/END*H; cx,hw=330,170; im=Image.new('RGB',(W,H+430),BG); g=ImageDraw.Draw(im); head(g,f'The main valley laid straight, seed {s}',SUB); text(g,20,104,"Top: the mother's gate. Bottom: the rim.",23)
    B=base(z,f); d=np.linspace(0,END,H); lz,lx=np.interp(d,dl,ln[:,0]),np.interp(d,dl,ln[:,1]); k=25; tz=np.gradient(np.convolve(np.pad(lz,k,'edge'),np.ones(2*k+1)/(2*k+1),'valid')); tx=np.gradient(np.convolve(np.pad(lx,k,'edge'),np.ones(2*k+1)/(2*k+1),'valid')); r=np.hypot(tz,tx)+1e-9; q=np.linspace(-700,700,2*hw)/C; ZZ=np.clip((lz[:,None]+q*tx[:,None]/r[:,None]).round().astype(int),0,N-1); XX=np.clip((lx[:,None]-q*tz[:,None]/r[:,None]).round().astype(int),0,N-1); im.paste(Image.fromarray(np.clip(B[ZZ,XX],0,255).astype('u1')),(cx-hw,150)); g.rectangle((cx-hw,150,cx+hw,150+H),outline=INK,width=2); mid=[(cx,150),(cx,150+H)]; g.line(mid,fill=(250,250,250),width=2)
    y0=up[ZZ[:,hw],XX[:,hw]]; hx=lambda h:20+(h-y0.min())/max(1,np.ptp(y0))*110; g.polygon([(20,150)]+[(float(hx(h)),150+n) for n,h in enumerate(y0)]+[(20,150+H)],fill=(176,184,196)); text(g,16,150+H+6,f'Height, {np.ptp(y0):.0f} m',20)
    at=lambda c:next((float(pos[tuple(v['at'])]) for v in o['sites'] if v['code']==c),None); K,(T3,T2,T1)=A['kill'],A['trench']; rows=[(0,"Mother's gate, wall "+f"{o['wall']['long']} m long",''),(K/2,'Kill ground',f'{K} m long, no standing tree'),(T3,'Trench 3, the newest',f'{S0-T3:.0f} m from home'),(T2,'Trench 2',f'{S0-T2:.0f} m from home'),(T1,'Trench 1, the oldest',f'{S0-T1:.0f} m from home'),(S0,'HOME','under the ridge battery'),(at(106),'Old town',f'{at(106)-S0:.0f} m out'),(at(107),'Staging ground',f'{at(107)-S0:.0f} m out'),(END-500,'Ring of pylons, then the blizzard','')]
    yy=140
    for p,a,b in rows:
        y=max(yy,px(p)-22); yy=y+68; g.line((cx+hw+2,px(p),cx+hw+34,y+20),fill=INK,width=3); text(g,cx+hw+42,y,a,28,True); text(g,cx+hw+42,y+34,b,23)
    x,y=cx,px(S0); g.rectangle((x-12,y-12,x+12,y+12),fill=INK,outline=(255,255,255),width=3)
    for c in(106,107): x,y=cx,px(at(c)); dot(g,(x,y),MARK[c][0],17,(236,226,206),size=24)
    y=150+H+44; text(g,20,y,'The order he meets it, from home towards the mountain:',27,True); text(g,20,y+38,f'trench 1 ({S0-T1:.0f} m), trench 2 ({S0-T2:.0f} m), trench 3 ({S0-T3:.0f} m), kill ground, gate ({S0} m).',25); text(g,20,y+84,'And from home towards the rim:',27,True); text(g,20,y+122,f'old town ({at(106)-S0:.0f} m), staging ground ({at(107)-S0:.0f} m), the ring ({END-500-S0:.0f} m).',25); text(g,20,y+168,'The strip is 1.4 km wide. The bends of the valley are taken out.',23); im=im.crop((0,0,W,y+212)); im.save(f'{OUT}/strip_seed{s}.png'); print('strip',im.size)
if KIND=='map': [big(s) for s in SEEDS]
if KIND=='front': [big(s,True) for s in SEEDS]
if KIND=='five': five(SEEDS)
if KIND=='walks': [walks(s) for s in SEEDS]
if KIND=='strip': [strip(s) for s in SEEDS]
if KIND=='six': six(SEEDS)
