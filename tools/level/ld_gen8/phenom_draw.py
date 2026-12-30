# BIOME-LAYERS-1: maps E and F and the counts, seed 1. python phenom_draw.py <bio> <foundry> <daughters file> <split> <out> <file of density_spread.py>   (LANDS set)
import sys; X_=sys.argv.pop(6) if __name__=='__main__' else None; from geo_draw import *; from phenom import *; from collections import Counter
PC={1:(206,74,24),2:(0,150,205),3:(138,30,30),4:(108,44,156),5:(0,128,84),6:(236,190,0)}; LETTER={1:'B',2:'I',3:'R',4:'D',5:'G',6:'L'}
SC={'running':(196,44,30),'crippled':(240,150,60),'dead':(66,68,76)}; NESTC,REBC=(250,224,90),(70,150,70)
def hatch(p,yy,xx):   # which pixels carry the mark
    a=yy+xx; b=yy-xx
    return {1:a%12<5,2:yy%10<4,3:b%12<5,4:(xx%12<3)|(yy%12<3),5:((xx%12-6)**2+(yy%12-6)**2)<=12,6:(np.abs((xx+np.abs(yy%16-8))%12)<5)}[p]
def layer(im,O,k=1.):   # the marks over the land: a light wash, the hatch, a firm edge
    n=im.size[0]; q=np.array(Image.fromarray(O[::-1].astype('u1')).resize((n,n),Image.NEAREST)); I=np.asarray(im).astype(float).copy(); yy,xx=np.indices(q.shape)
    for p in PH:
        m=q==p; c=np.array(PC[p],float); I[m]=I[m]*(1-.18*k)+c*.18*k; h=m&hatch(p,yy,xx); I[h]=I[h]*(1-.8*k)+c*.8*k; e=m&(EDT(np.pad(m,1))[1:-1,1:-1]<=2.2); I[e]=c*.8
    return Image.fromarray(np.clip(I,0,255).astype('u1'))
def swatch(im,p,x,y,w=52,h=32):
    yy,xx=np.indices((h,w)); I=np.full((h,w,3),226.); c=np.array(PC[p],float); I=I*.82+c*.18; m=hatch(p,yy,xx); I[m]=I[m]*.2+c*.8; im.paste(Image.fromarray(I.astype('u1')),(x,y)); ImageDraw.Draw(im).rectangle((x,y,x+w,y+h),outline=tuple(int(v*.8) for v in PC[p]),width=2)
def mark(g,p,q,r=15):
    if q=='nest': g.rectangle((p[0]-r*.85,p[1]-r*.85,p[0]+r*.85,p[1]+r*.85),fill=NESTC,outline=INK,width=3)
    elif q=='rebel': g.polygon([(p[0],p[1]-r*1.3),(p[0]+r*1.3,p[1]),(p[0],p[1]+r*1.3),(p[0]-r*1.3,p[1])],fill=REBC,outline=INK,width=3)
def page2(name,title,land,O,C,home,A,old,l3=None,gate=None,notes=()):
    im=Image.new('RGB',(W,2600),BG); g=ImageDraw.Draw(im); T(g,20,8,title,40,True); T(g,20,64,'12 km study land from my tools. Not a picture from the game.',25); im.paste(land,(16,110)); P=lambda i:(16+(i[1]+.5)/N*w,110+w-(i[0]+.5)/N*w); h0=P(home); m=w/N/C
    for km in(1,2,4,6):
        r=km*1000*m; a=np.linspace(0,2*np.pi,int(r*2*np.pi/14)+1)
        for u,v in zip(a[::2],a[1::2]):
            q=[(h0[0]+r*np.cos(t),h0[1]+r*np.sin(t)) for t in(u,v)]
            if all(16<=c[0]<=16+w and 110<=c[1]<=110+w for c in q): g.line(q,fill=INK,width=3)
        for t in(-90,-105,-75,-120,-60,90,105,75,0,180,45,135):
            c=(h0[0]+r*np.cos(np.radians(t)),h0[1]+r*np.sin(np.radians(t)))
            if 60<=c[0]<=1020 and 130<=c[1]<=90+w and all(abs(P(q['at'])[0]-c[0])>62 or abs(P(q['at'])[1]-c[1])>40 for q in(l3 or ())): s=f'{km} km'; l=g.textlength(s,font=F(24,True)); g.rectangle((c[0]-l/2-6,c[1]-16,c[0]+l/2+6,c[1]+16),fill=(255,255,255)); g.text(c,s,font=F(24,True),fill=INK,anchor='mm'); break
    if l3:
        for q in l3:
            if q['layer'] in('nest','rebel'): mark(g,P(q['at']),q['layer'])
        for q in sorted((q for q in l3 if q['layer']=='daughter'),key=lambda q:q['first']): dot(g,P(q['at']),22 if q['first'] else 16,SC[q['state']],str(NO[q['kind']]),INK if q['state']=='crippled' else (255,255,255),INK if q['first'] else (255,255,255))
        p=P(gate); sq(g,p,19,INK); g.text(p,'M',font=F(26,True),fill=(255,255,255),anchor='mm')
    else:
        p=P(A[0]['middle']); g.ellipse((p[0]-30,p[1]-30,p[0]+30,p[1]+30),outline=(255,255,255),width=9); g.ellipse((p[0]-30,p[1]-30,p[0]+30,p[1]+30),outline=INK,width=4)
    p=P(old); g.rectangle((p[0]-10,p[1]-10,p[0]+10,p[1]+10),fill=(250,250,250),outline=INK,width=4); sq(g,h0,14,BLUE); y=110+w+12
    for i,(p,s) in enumerate(PH.items()): x,yy=20+(i%2)*540,y+(i//2)*44; swatch(im,p,x,yy+3); T(g,x+64,yy,s,29,True)
    y+=138; K=list(NAME.items())+[(50,'The summit')]
    for i,(b,s) in enumerate(K): x,yy=20+(i//4)*352,y+(i%4)*38; g.rectangle((x,yy+5,x+30,yy+29),fill={**COL,50:SUM}[b],outline=INK); T(g,x+40,yy,s.replace('Frozen river and lake flats','River and lake flats').replace('Sheltered','Shelt.') if i<4 else s,24)
    y+=160; sq(g,(38,y+19),13,BLUE); T(g,66,y,'New start',26); g.rectangle((228,y+9,248,y+29),fill=(250,250,250),outline=INK,width=4); T(g,262,y,"Today's start",26)
    if not l3: g.ellipse((474,y+3,506,y+35),outline=INK,width=4); T(g,518,y,'The first special place',26)
    else: sq(g,(490,y+19),16,INK); g.text((490,y+19),'M',font=F(22,True),fill=(255,255,255),anchor='mm'); T(g,518,y,"The mother's gate",26)
    y+=44
    if l3:
        for i,k in enumerate(SC): x=20+i*352; dot(g,(x+18,y+19),16,SC[k],'1',INK if k=='crippled' else (255,255,255)); T(g,x+44,y,k.capitalize()+' daughter',26)
        y+=44; dot(g,(38,y+19),17,SC['running'],'1',ring=INK); T(g,64,y,'Black ring: first of type',26); mark(g,(390,y+19),'nest'); T(g,416,y,'Scavenger nest',26); mark(g,(742,y+19),'rebel',13); T(g,768,y,'Old rebel base',26); y+=46
        for i,(b,s) in enumerate(PLACE.items()): T(g,(20,290,560,810)[i%4],y+(i//4)*36,f'{NO[b]} {s}',25)
        y+=80
    for s in notes: T(g,20,y,s,25); y+=34
    im.crop((0,0,W,y+12)).save(f'{OUT}/{name}.png')
if __name__=='__main__':
    f=facts(1); N=f['L'].shape[0]; B=geo(f)[0]; home=start(f,B)[0]; C=f['C']; L=f['L']; O,A,o,R,F_,Zn,seam=place(f,B,home,1); K,J=kept(1); old=J['start']; ha=C*C/1e4
    ss=json.load(open(X_)); ALL=ss['moved']['all']; gate=json.load(open(f'{FND}/f1.json'))['gate']; DD=[q for q in ALL if q['layer']=='daughter']
    for b in PLACE: v=[q for q in DD if q['kind']==b]; m=min(v,key=lambda q:q['walk']); [q.update(first=q is m) for q in v]
    L3=[q for q in ALL if q['layer'] in('daughter','nest','rebel')]; I=np.indices(B.shape); D=lambda a:np.hypot(I[0]-a[0],I[1]-a[1])*C
    for q in L3:   # what she stands in: the phenomenon that covers most of her ground, if it covers a tenth of it. Her ground: 250 m round a daughter, 100 m round a nest or a base
        r=D(q['at'])<=(250 if q['layer']=='daughter' else 100); r&=L; c={p:float((O[r]==p).mean()) for p in PH}; p=max(c,key=c.get); q['phen']=PH[p] if c[p]>=.1 else None; q['phen_share']=round(c[p]*100); q['spot_in']=PH.get(int(O[tuple(q['at'])])); q['land']=NAME[int(B[tuple(q['at'])])]; q['from_new_start_m']=round(float(D(home)[tuple(q['at'])])); q['mark']=q['state']+' daughter' if q['layer']=='daughter' else {'nest':'scavenger nest','rebel':'old rebel base'}[q['layer']]
    def share(m): return dict(km2=round(float((m&L).sum()*ha/100),1),special_pct=round(float((m&L&(O>0)).sum()/(m&L).sum()*100),1),each={PH[p]:round(float((m&(O==p)).sum()/(m&L).sum()*100),1) for p in PH})
    hi=f['h']-f['h'][home]; V=dict(height_counted={'within 1 km':share(R<1000),'to 2 km':share((R>=1000)&(Zn==0)),'2 to 4 km':share((R>=1000)&(Zn==1)),'4 to 6 km':share((R>=1000)&(Zn==2)),'beyond 6 km':share(Zn==3)},straight={k:share((R>=a)&(R<b)) for k,a,b in(('within 1 km',0,1e3),('1 to 2 km',1e3,2e3),('2 to 4 km',2e3,4e3),('4 to 6 km',4e3,6e3),('beyond 6 km',6e3,1e9))},all_land=share(L),tier1=share(K//10==1))
    LP={PH[p]:{NAME[b]:[round(float(((O==p)&(B==b)).sum()*ha)),sum(1 for a in A if a['no']==p and max(a['lands'],key=a['lands'].get)==NAME[b])] for b in NAME if ((O==p)&(B==b)).any()} for p in PH}
    TR=Counter((q['land'],q['phen'] or 'none',q['mark']) for q in L3); near=sorted(A,key=lambda a:a['nearest_edge_m']); f0=O*0; w0=A[0]['middle']; lab,_=label(O==A[0]['no']); m0=lab==lab[tuple(A[0]['at'])]
    out=dict(seed=1,start=home,placing=o,rings=V,areas=A,land_x_phenomenon_ha_and_areas=LP,triples=[[*k,v] for k,v in sorted(TR.items(),key=lambda v:-v[1])],marks=L3,first_ice_share_pct=round(float((f['wet'][m0]).mean()*100)),ice_share_all_pct=round(float(f['wet'][O==2].mean()*100)),first_walk_from_start_straight=A[0]['from_start_m'],second=[near[1]['kind'],near[1]['nearest_edge_m'],near[1]['from_start_m']],coal_km2=round(float(seam.sum()*ha/100),1),coal_in_burning_pct=round(float(seam[O==1].mean()*100)),coal_all_pct=round(float(seam[L].mean()*100)),daughter_near_start=min(q['from_new_start_m'] for q in L3 if q['layer']=='daughter'),states=Counter(q['mark'] for q in L3))
    json.dump(out,open(f'{OUT}/numbers.json','w'),indent=1,default=lambda v:v.item() if hasattr(v,'item') else list(v))
    base_=tint(np.where(K==50,50,B),f['up'],L,C,{**COL,50:SUM}); wash=Image.blend(base_,Image.new('RGB',base_.size,(255,255,255)),.18); e=layer(wash,O)
    page2('E_phenomena_seed1','E. Map B with the special places, seed 1',e,O,C,home,A,old,notes=['Circles are straight distance from the new start.','High ground counts as farther: 100 m up counts as 1 km.'])
    page2('F_machines_seed1','F. Map E with the machines, seed 1',Image.blend(layer(wash,O,.8),Image.new('RGB',base_.size,(255,255,255)),.12),O,C,home,A,old,L3,gate,["The daughters were placed for today's start, not the new one."])
    print(json.dumps({k:out[k] for k in out if k not in('areas','marks')},indent=0,default=lambda v:v.item() if hasattr(v,'item') else list(v))); c=Counter(a['kind'] for a in A); print(c)
    for p in PH: a=[x for x in A if x['no']==p]; z=sorted(x['ha'] for x in a); print(PH[p],len(a),round(sum(z)),'ha; least',z[0],'mid',z[len(z)//2],'most',z[-1],'nearest edge',min(x['nearest_edge_m'] for x in a))
