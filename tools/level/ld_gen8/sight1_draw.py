# LD-SIGHT-1 pictures, one per finding. LDGEN2_DATA=<lands> python sight1_draw.py <biome cache> <sight.json> <outdir>
import sys,json; _d=sys.argv; import open_draw; from open_draw import *
C_,J_,OUT=_d[1:4]; R=json.load(open(J_)); SUB='12 km land, by my tools. Not a picture from the game.'; DARK=(70,78,92); PALE=(204,208,214)
NAME={11:'Valley floor',12:'Open slopes',13:'Low ridges',14:'Far valleys',15:'Far hills',16:'Storm coast',21:'Mountain foot',24:'Broken foot',22:'Upper valleys',23:'High ridges',31:'High basins',32:'High walls',41:'High shelves',42:'Dark crown'}
def T(g,x,y,s,z=26,b=False,f=INK,a=None): g.text((x,y),s,font=F(z,b),fill=f,anchor=a); assert a or x+g.textlength(s,font=F(z,b))<=W-4,s
def spotmarks(g,d,x,y,w,m,which):
    P=lambda i:(x+(i[1]+.5)/d['n']*w,y+w-(i[0]+.5)/d['n']*w); p=d['S']['peak']; b=P((p[1]/d['cell'],p[0]/d['cell'])); a=P(d['i']); q=P(m)
    g.polygon([(b[0],b[1]-13),(b[0]+11,b[1]+9),(b[0]-11,b[1]+9)],fill=(255,255,255),outline=INK)
    g.rectangle((a[0]-9,a[1]-9,a[0]+9,a[1]+9),fill=INK,outline=(255,255,255),width=2)
    if which: g.ellipse((q[0]-9,q[1]-9,q[0]+9,q[1]+9),fill=(255,255,255),outline=INK,width=4)
def seenmap(s):
    d=field('n',s); z=np.load(f'{C_}/v{s}.npz'); r=next(o for o in R if o['seed']==s); w=522; L=d['L']; hi=L&(d['up']>=286); im=Image.new('RGB',(W,160+w+190),BG); g=ImageDraw.Draw(im); head(g,'He sees little of the high ground',f'Seed {s}. '+SUB)
    gz,gx=np.gradient(d['H'],d['cell']); sh=np.clip(1+.3*((gx-gz)*.6/np.sqrt(1+gx**2+gz**2)),.72,1.15)[...,None]
    for n,(k,v,t) in enumerate((('start',z['a'],'From the start'),('mouth',z['b'],'From the pocket mouth'))):
        I=np.full((*L.shape,3),250.); I[L]=(222,225,229); I[hi]=(140,148,160); I[L&v]=(214,150,60) if False else (92,132,170); I[hi&v]=(20,40,84); I*=np.where(L[...,None],sh,1); from scipy.ndimage import binary_dilation
        x=12+n*(w+12); T(g,x+6,112,t,30,True); im.paste(Image.fromarray(np.clip(I,0,255).astype('u1')[::-1]).resize((w,w),Image.LANCZOS),(x,156)); spotmarks(g,d,x,156,w,r['mouth_at'],n)
    y=156+w+14
    for i,(c,t) in enumerate((((222,225,229),'Low ground, not seen'),((140,148,160),'High ground, not seen'),((92,132,170),'Low ground he sees'),((20,40,84),'High ground he sees'))): X=20+i%2*530; Y=y+i//2*42; g.rectangle((X,Y+4,X+38,Y+34),fill=c,outline=INK); T(g,X+50,Y,t,27)
    T(g,20,y+88,'Square: start. Circle: pocket mouth. Triangle: the top.',26); T(g,20,y+124,'"High" is over 286 m above the start.',26); im.save(OUT+f'/seen_seed{s}.png'); print('map',im.size)
def views(seeds):
    vs=[]
    for s in seeds:
        d=field('n',s); r=next(o for o in R if o['seed']==s); vs.append((sky(d,62,1080),f'Seed {s}, from the start')); m=r['mouth_at']; e=dict(d); e['st']=((m[1]+.5)*d['cell'],(m[0]+.5)*d['cell']); e['h0']=float(d['H'][tuple(m)]); vs.append((sky(e,62,1080,near=.01),f"Seed {s}, from the pocket mouth"))
    im=Image.new('RGB',(W,110+sum(v.size[1]+52 for v,_ in vs)),BG); g=ImageDraw.Draw(im); head(g,'At the mouth the wall fills the view',SUB); y=106
    for v,t in vs: T(g,20,y,t,28,True); im.paste(v,(0,y+44)); y+=v.size[1]+52
    im.save(OUT+'/views.png'); print('views',im.size)
def bosses():
    c=40; x0=216; im=Image.new('RGB',(W,1010),BG); g=ImageDraw.Draw(im); head(g,'Boss 4 is out of sight from both places','Share of each boss patch in view, seeds 1 to 20. Counted, not from the game.'); y=118; ramp=((250,250,250),(178,192,208),(104,130,160),(30,54,96))
    st=lambda b:0 if b['ha']<2 else 1 if b['share']<15 else 2 if b['share']<30 else 3
    for n,t in(('start','From the start'),('mouth','From the pocket mouth')):
        T(g,20,y,t,30,True); y+=46; [T(g,x0+i*c+c/2,y+12,str(o['seed']),22,a='mm') for i,o in enumerate(R)]; T(g,20,y-4,'Seed',24); y+=32
        for b in '1234':
            T(g,20,y+22,f'Boss {b}',27,a='lm'); q=[st(o[n]['boss'][b]) for o in R]; T(g,x0-14,y+22,f'{sum(v>0 for v in q)}/20',24,a='rm')
            for i,v in enumerate(q): g.rectangle((x0+i*c+2,y+2,x0+i*c+c-2,y+42),fill=ramp[v],outline=(130,136,146))
            y+=48
        y+=36
    for i,t in enumerate(('Under 2 ha in view','2 ha or more, under 15 % of the patch','15 to 29 %','30 % or more')): g.rectangle((20,y+4,56,y+34),fill=ramp[i],outline=(130,136,146)); T(g,70,y,t,27); y+=42
    T(g,20,y+8,'5/20 means: seen on 5 of 20 seeds. 2 ha is my own limit.',26); im=im.crop((0,0,W,y+56)); im.save(OUT+'/bosses.png'); print('boss',im.size)
def kinds():
    im=Image.new('RGB',(W,1100),BG); g=ImageDraw.Draw(im); head(g,'Three kinds near home, about ten in all','From the start: on how many of 20 seeds he sees 2 ha or more.'); X=(330,520,710,900); w=150; y=120
    for x,t in zip(X,('to 1 km','to 2 km','to 3 km','no limit')): T(g,x,y,t,26,True)
    y+=46; last=0
    for b,n in NAME.items():
        if b//10!=last: last=b//10; y+=10
        T(g,20,y+4,n,26); 
        for x,D in zip(X,('1000','2000','3000','99999')):
            v=sum(b in o['start']['kinds'][D] for o in R); g.rectangle((x,y+6,x+w,y+36),fill=(214,218,223)); 
            if v: g.rectangle((x,y+6,x+w*v/20,y+36),fill=(62,92,132))
            T(g,x+w-8 if v<14 else x+10,y+21,str(v),23,True,INK if v<14 else (255,255,255),'rm' if v<14 else 'lm')
        y+=44
    m=[float(np.median([len(o['start']['kinds'][D]) for o in R])) for D in('1000','2000','3000','99999')]; y+=14; T(g,20,y,'Middle seed',26,True); [T(g,x,y,f'{v:g} of 14',26,True) for x,v in zip(X,m)]; y+=48; T(g,20,y,'The distance stands in for fog. Gaps between rows split the tiers.',26); im=im.crop((0,0,W,y+48)); im.save(OUT+'/kinds.png'); print('kinds',im.size)
bosses(); kinds(); seenmap(1); views([1])
