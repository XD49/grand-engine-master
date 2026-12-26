# LD-DENSITY-1: the pictures. python density_draw.py <bio> <foundry> <folder of density_place.py> <counts> <folder of density_spread.py> <out folder> <seed> [walk]
import sys,json; _w=sys.argv; sys.argv=['x',_w[1],_w[2],'.','none']; from foundry_draw import *
PL,CN,LY,OUT,s=_w[3],_w[4],_w[5],_w[6],int(_w[7]); z,f,o,J=load(s); P_=json.load(open(f'{PL}/p{s}.json')); K_=json.load(open(f'{CN}/d{s}.json')); Z_=json.load(open(f'{LY}/s{s}.json')); Y=Z_['after']; Y0=Z_['before']; SC=C/(12000/1224)
RING=(176,84,60); CASE=(('8 4 2 2','16 daughters'),('14 6 2 2','24 daughters'),('18 8 3 3','32 daughters')); ground=base(z,f,False); D_={'running':(150,62,40),'crippled':(222,160,110),'dead':(70,74,82)}; LC={'wreck':(120,120,128),'natural':(70,130,176),'nest':(214,184,84),'rebel':(96,132,84)}; LN={'wreck':'Old wreck','natural':'Natural landmark','nest':'Scavenger nest','rebel':'Old rebel base'}
def T(g,x,y,t,z_=25,b=False,fill=INK,a=None,halo=0): g.text((x,y),t,font=F(z_,b),fill=fill,anchor=a,stroke_width=halo,stroke_fill=(250,250,250))
def mapp(w,ss=2): m=img(ground,(0,N,0,N),w*ss); return m,ImageDraw.Draw(m),(lambda i:((i[1]+.5)/N*w*ss,w*ss-(i[0]+.5)/N*w*ss)),w*ss/(N*C)
def veil(m,shapes):   # patrol ground: a see-through tint
    v=Image.new('L',m.size,0); h=ImageDraw.Draw(v); [h.ellipse(b,fill=78) for b in shapes]; m.paste(Image.new('RGB',m.size,RING),(0,0),v)
def maph(h,P,k,big=1.): x,y=P(J['start']); r=13*k*big; h.rectangle((x-r,y-r,x+r,y+r),fill=(40,110,190),outline=(255,255,255),width=int(3*k)); x,y=P(o['gate']); h.rectangle((x-r,y-r,x+r,y+r),fill=INK,outline=(255,255,255),width=int(3*k)); h.text((x,y),'M',font=F(int(19*k*big),True),fill=(255,255,255),anchor='mm')
def three():
    w=524; im=Image.new('RGB',(1620,860),BG); g=ImageDraw.Draw(im); T(g,20,12,f'16, 24 or 32 daughters on the same land, seed {s}',46,True); T(g,20,72,'12 km study land from my tools. Not the game. All three maps have the same scale.',30)
    for i,(sp,t) in enumerate(CASE):
        m,h,P,k=mapp(w); r=800*k; pk=P_[sp]['pick']; veil(m,[(P(p[1:3])[0]-r,P(p[1:3])[1]-r,P(p[1:3])[0]+r,P(p[1:3])[1]+r) for p in pk]); h=ImageDraw.Draw(m)
        for p in pk: x,y=P(p[1:3]); h.ellipse((x-r,y-r,x+r,y+r),outline=RING,width=3)
        for p in pk: x,y=P(p[1:3]); h.ellipse((x-13,y-13,x+13,y+13),fill=DARK,outline=(255,255,255),width=3)
        maph(h,P,1.); x0=14+i*(w+10); im.paste(m.resize((w,w),Image.LANCZOS),(x0,170)); T(g,x0+4,120,t,38,True); v=K_[sp]; T(g,x0+4,700,f"{v['land']/v['n']:.1f} km² of land for each",30); T(g,x0+4,738,f"Patrols cover {v['circle']:.0f} % of the land",30)
    y=800; g.ellipse((22,y+4,50,y+32),fill=DARK,outline=(255,255,255),width=2); T(g,60,y-2,'Daughter',30); g.ellipse((214,y,250,y+36),fill=(214,160,144),outline=RING,width=3); T(g,262,y-2,'Patrols, 800 m, a guess',30); g.rectangle((622,y+4,650,y+32),fill=(40,110,190)); T(g,662,y-2,'Home',30); g.rectangle((770,y+4,798,y+32),fill=INK); T(g,810,y-2,"The mother's gate",30); g.line((1100,y+18,1100+1000*w/(N*C)*1.,y+18),fill=INK,width=6); T(g,1156,y-2,'1 km. Darker grey = harder tier',30); im.save(f'{OUT}/three_maps.png')
def bars(g,x,y,w,h,I,tot,col): # I = [(from, to)] in minutes
    g.rectangle((x,y,x+w,y+h),fill=(250,250,250),outline=INK,width=2)
    for a,b in I: g.rectangle((x+a/tot*w,y,x+b/tot*w,y+h),fill=col)
    g.rectangle((x,y,x+w,y+h),outline=INK,width=2)
def inside(line,at,R,tot=None):   # stretches in minutes, from the walk's cells
    q=np.array(line,float); l=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]; tot=tot or K_['walks'][WK]['min']; f=np.linspace(0,l[-1],2000); p=np.stack([np.interp(f,l,q[:,0]),np.interp(f,l,q[:,1])],-1); D=np.hypot(p[:,None,0]-np.array(at,float)[None,:,0],p[:,None,1]-np.array(at,float)[None,:,1])*C
    v=(D<=np.array(R)).any(1).astype(int); e=np.flatnonzero(np.diff(np.r_[0,v,0])); m=np.r_[f,f[-1]]/f[-1]*tot; first=[(float(m[np.argmax(D[:,j]<=r)]),j) for j,r in enumerate(np.broadcast_to(R,(D.shape[1],))) if (D[:,j]<=r).any()]; return [(m[a],m[min(b,2000)]) for a,b in zip(e[::2],e[1::2])],first,tot
def axis(g,x,y,w,tot):
    for q in range(0,int(tot)+1,5): u=x+q/tot*w; g.line((u,y,u,y+10),fill=INK,width=3); T(g,u,y+14,str(q),26,a='mt')
    T(g,x+w/2,y+46,'Minutes on foot from home',28,a='mt')
def strip(wk):
    im=Image.new('RGB',(W,1060),BG); g=ImageDraw.Draw(im); L=K_['walks'][wk]['line']; T(g,20,10,'One walk outward, three times',42,True); T(g,20,64,f'Seed {s}, 12 km study land. Not the game. The same walk every time.',27); y=120; x,w=20,1040
    for sp,t in CASE:
        I,E,tot=inside(L,[p[1:3] for p in P_[sp]['pick']],[800.]); sh=K_[sp]['routes'][wk]['share']; T(g,x,y,f"{t}: inside patrols for {sh:.0f} % of this walk",29,True); bars(g,x,y+42,w,62,I,tot,RING)
        for m,j in E: u=x+m/tot*w; g.polygon([(u-11,y+34),(u+11,y+34),(u,y+54)],fill=INK)
        y+=128
    axis(g,x,y-14,w,tot); y+=78; T(g,x,y,AVG,27); y+=38; T(g,x,y,'16 and 32 stand on older places, without the boss order.',27); y+=38; T(g,x,y,'Triangle: the player comes into one more patrol circle.',27); im=im.crop((0,0,W,y+48)); im.save(f'{OUT}/walk_strip.png')
def legend(g,x,y,cols=2,step=520):
    for i,(q,t) in enumerate(((dict(layer='daughter',state='running'),'Running daughter'),(dict(layer='daughter',state='crippled'),'Crippled daughter'),(dict(layer='daughter',state='dead'),'Dead daughter'),(dict(layer='natural'),'Natural landmark'),(dict(layer='nest'),'Scavenger nest'),(dict(layer='rebel'),'Old rebel base'),(dict(layer='wreck'),'Old wreck'))): u,v=x+(i%cols)*step,y+(i//cols)*42; sym(g,u+14,v+18,q,14); T(g,u+38,v,t,28)
def fifteen(wks):   # the same walks before and after: every landmark passed within 400 m, the first 15 minutes on a darker ground
    im=Image.new('RGB',(W,2400),BG); g=ImageDraw.Draw(im); T(g,20,10,'What he passes on foot, before and after',42,True); T(g,20,64,f'Seed {s}, 12 km study land. Not the game. A mark: he comes within 400 m.',27); T(g,20,98,'Dark band: the first 15 minutes. Red line: the longest stretch with nothing.',27); y=150; x,w=20,1040
    for n,wk in enumerate(wks):
        L=Z_['walks'][wk]; T(g,x,y,('The walk that gains most' if n==0 else 'A walk that gains little'),32,True); y+=44
        for V,t in((Y0,'Before'),(Y,'After')):
            I,E,tot=inside(L,[q['at'] for q in V['all']],[400.+(0 if q['layer']!='daughter' else 55 if q['fort'] else 125) for q in V['all']],V['routes'][wk]['min']); b=0.; best=(0,0)
            for a,e in [*I,(tot,tot)]:
                if a-b>best[1]-best[0]: best=(b,a)
                b=max(b,e)
            T(g,x,y,f"{t}: {len(E)} landmark{'s' if len(E)!=1 else ''}, longest stretch with nothing {best[1]-best[0]:.0f} min",28); y+=40; g.rectangle((x,y,x+w,y+64),fill=(250,250,250)); g.rectangle((x,y,x+min(1,15/tot)*w,y+64),fill=(200,204,210)); g.rectangle((x,y,x+w,y+64),outline=INK,width=2); g.line((x+best[0]/tot*w+4,y+57,x+best[1]/tot*w-4,y+57),fill=(190,50,40),width=7); last=-99
            for m,j in sorted(E): u=max(x+m/tot*w,last+34,x+20); last=u; sym(g,min(u,x+w-20),y+28,V['all'][j],15)
            y+=78
        axis(g,x,y-10,w,tot); y+=96
    legend(g,20,y); im=im.crop((0,0,W,y+176)); im.save(f'{OUT}/walk_before_after.png')
def sym(g,x,y,q,r):
    if q['layer']=='daughter': g.ellipse((x-r,y-r,x+r,y+r),fill=D_[q['state']],outline=(255,255,255),width=3)
    elif q['layer']=='natural': g.polygon([(x,y-r*1.25),(x+r*1.2,y+r*.95),(x-r*1.2,y+r*.95)],fill=LC['natural'],outline=(255,255,255),width=3)
    elif q['layer']=='wreck': [g.line((x-r*.8,y+e*r*.8,x+r*.8,y-e*r*.8),fill=c,width=v) for v,c in((15,(255,255,255)),(8,(66,66,74))) for e in(1,-1)]
    elif q['layer']=='nest': g.rectangle((x-r*.9,y-r*.9,x+r*.9,y+r*.9),fill=LC['nest'],outline=INK,width=3)
    else: g.polygon([(x,y-r*1.3),(x+r*1.3,y),(x,y+r*1.3),(x-r*1.3,y)],fill=LC['rebel'],outline=(255,255,255),width=3)
def picked():   # three pairs of different sorts, the nearest of each sort
    A=Y['all']; got={}
    for v,i,j in sorted(Y['pairs']):
        a=tuple(sorted((A[i]['layer'],A[j]['layer']))); 
        if v<=300: got.setdefault(a,(v,i,j))
    want=[got.get(k) for k in(('daughter','nest'),('daughter','rebel'),('daughter','natural'),('natural','rebel'),('natural','nest'),('nest','rebel'))]; w=[v for v in want if v]; return (w+[v for v in map(tuple,sorted(Y['pairs'])) if v[0]<=300 and v not in w])[:3]
def layers():
    w=790; im=Image.new('RGB',(1620,1330),BG); g=ImageDraw.Draw(im); T(g,20,12,f'24 daughters alone, and with four more layers, seed {s}',46,True); T(g,20,72,'12 km study land from my tools. Not the game. Every number here is a stand-in.',30); A=Y['all']; DD=[q for q in A if q['layer']=='daughter']; pr=picked()
    for i,t in enumerate(('24 daughters, all running',f"With 3 states and {len(A)-24} other landmarks")):
        m,h,P,k=mapp(w); R=[800 if not i or q['state']=='running' else 400 if q['state']=='crippled' else 0 for q in DD]; B=[(P(q['at'])[0]-r*k,P(q['at'])[1]-r*k,P(q['at'])[0]+r*k,P(q['at'])[1]+r*k) for q,r in zip(DD,R) if r]; veil(m,B); h=ImageDraw.Draw(m); [h.ellipse(b,outline=RING,width=3) for b in B]
        if i:
            for q in sorted(A,key=lambda q:q['layer']!='daughter'): sym(h,*P(q['at']),q,17 if q['layer']=='daughter' else 14)
        else: [sym(h,*P(q['at']),dict(q,state='running'),17) for q in DD]
        maph(h,P,1.2)
        if i:
            for n,(v,a,b) in enumerate(pr): p=(np.array(A[a]['at'])+np.array(A[b]['at']))/2; x,y=P(p); h.ellipse((x-52,y-52,x+52,y+52),outline=INK,width=7); u=1 if x<w*2-140 else -1; h.ellipse((x+u*72-26,y-72,x+u*72+26,y-20),fill=INK); h.text((x+u*72,y-46),'ABC'[n],font=F(38,True),fill=(255,255,255),anchor='mm')
        x0=14+i*(w+12); im.paste(m.resize((w,w),Image.LANCZOS),(x0,172)); T(g,x0+4,122,t,35,True)
    y=976; H=[(dict(layer='daughter',state='running'),'Running daughter, patrols 800 m: 12'),(dict(layer='daughter',state='crippled'),'Crippled daughter, patrols 400 m: 6'),(dict(layer='daughter',state='dead'),'Dead daughter, no patrols: 6'),(dict(layer='natural'),f"Natural landmark: {Y['count']['natural']}"),(dict(layer='nest'),f"Scavenger nest: {Y['count']['nest']}"),(dict(layer='rebel'),f"Old rebel base: {Y['count']['rebel']}"),(dict(layer='wreck'),f"Old wreck: {Y['count']['wreck']}")]
    for i,(q,t) in enumerate(H): u,v=30+(i//3)*620,y+(i%3)*44; sym(g,u+10,v+20,q,16); T(g,u+42,v,t,30)
    g.rectangle((1270,y+50,1298,y+78),fill=(40,110,190)); T(g,1312,y+44,'Home',30); g.rectangle((1270,y+94,1298,y+122),fill=INK); T(g,1312,y+88,"The mother's gate",30); y+=146; NM={17:'The Cut',18:'Still Lake',27:'Great Step',28:'Lone Hill',37:'Closed Bowl',38:'Wind Gap',47:'White Table',48:'Long Spur'}; KN=dict(fall='frozen fall',gorge='gorge',rock='lone rock',cave='cave mouth',vent='hot vent'); nm=lambda q:f"{q['state']} daughter at {NM[q['kind']]}" if q['layer']=='daughter' else KN[q['kind']] if q['layer']=='natural' else 'scavenger nest' if q['layer']=='nest' else 'old rebel base' if q['layer']=='rebel' else 'old wreck'
    T(g,20,y,'Three pairs that lie close together:',32,True); y+=46
    for n,(v,a,b) in enumerate(pr): t=f"{nm(A[b])} and {nm(A[a])}"; T(g,20,y+n*42,f"{'ABC'[n]}  {t[0].upper()+t[1:]}, {round(v,-1)} m"+(' from her wall' if 'daughter' in t else ''),30)
    im=im.crop((0,0,1620,y+len(pr)*42+16)); im.save(f'{OUT}/layers_maps.png')
import glob; AV={sp:np.mean([r['share'] for q in glob.glob(f'{CN}/d*.json') for v in [json.load(open(q)).get(sp)] if v and v.get('routes') for r in v['routes'].values()]) for sp,_ in CASE}; AVG='Average of all walks: '+', '.join(f"{t.split()[0]}: {AV[sp]:.0f} %" for sp,t in CASE)+'.'
WK=_w[8] if len(_w)>8 else 'out3'; PAIR=_w[9].split(',') if len(_w)>9 else ['out1','out2']; three(); strip(WK); layers(); fifteen(PAIR); print([(k,[v['n'] for v in (K_[sp]['routes'][k] for sp,_ in CASE)],[K_[sp]['routes'][k]['share'] for sp,_ in CASE]) for k in K_['14 6 2 2']['routes']],picked())
