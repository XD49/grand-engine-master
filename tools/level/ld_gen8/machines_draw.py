# BIOME-LAYERS-2: map G and the counts, seed 1. python machines_draw.py <bio of the new start> <foundry> <file with the daughters> <split> <out> <land with the new start> <rail file>   (LANDS = the land of map B)
import sys,os; NEW,RAILF=sys.argv.pop(6),sys.argv.pop(6); import phenom_draw as PD; from phenom_draw import *; from machines import *; import pickle
from daughter_place import compounds,fortresses; from density_layers import states
f=facts(1); PD.N=N=f['L'].shape[0]; B=geo(f)[0]; home=start(f,B)[0]; C=f['C']; L=f['L']; ha=C*C/1e4; d=pickle.load(open(f'{NEW}/d1.pkl','rb')); assert tuple(d['i'])==home
gate=json.load(open(f'{FND}/f1.json'))['gate']; O,A,o,R,F_,Zn,seam=place(f,B,home,1,away=(gate,2500)); old=(736,634); tier=np.load(f'{BIO}/b1.npz')['k']; q=json.load(open(PICK))[SP]; rail=json.load(open(RAILF)); LL=(compounds(),fortresses()); DD=[];G_=[]; n_={}; I=np.indices(B.shape); D=lambda a:np.hypot(I[0]-a[0],I[1]-a[1])*C
for p,w_ in zip(q['pick'],q['walk']):
    k=n_.get(p[0],0); n_[p[0]]=k+1; v=LL[p[4]][p[5]]['gate']; v=np.asarray(v).reshape(-1,2)[0]; DD.append(dict(layer='daughter',kind=p[0],at=[int(p[1]),int(p[2])],walk=w_,tier=p[0]//10,rail=rail[str(p[0]*100+k)]['climb'] is not None)); G_.append((int(p[1]+v[0]),int(p[2]+v[1])))
states(DD)
for b in PLACE: v=[x for x in DD if x['kind']==b]; m=min(v,key=lambda x:x['walk']); [x.update(first=x is m) for x in v]
M,info=layer3(d,f,B,O,home,DD,G_); ALL=DD+M
for x in ALL:
    i=tuple(x['at']); r=L&(D(i)<=(250 if x['layer']=='daughter' else 100)); c={p:float((O[r]==p).mean()) for p in PH}; p=max(c,key=c.get); x['phen']=PH[p] if c[p]>=.1 else None; x['land']=NAME[int(B[i])]; x['m']=round(float(R[i])); x['walk']=round(float(d['t'][i])) if 'walk' not in x else x['walk']; x['tier_ground']=int(tier[i]); x['on_foot']=bool(d['k'][i]==1)
KIND=dict(daughter='Daughter',war='War dead',ritual='Ritual place',nest='Scavenger nest',rebel='Old rebel base',crash='Older crash site'); P0=[w for w in A if w['zone']==0][0]; sh=lambda m:round(float((m&L&(O>0)).sum()/(m&L).sum()*100),1)
near={KIND[k]:(lambda v:dict(m=v['m'],walk=v['walk'],what=v))(min((x for x in ALL if x['layer']==k),key=lambda x:x['m'])) for k in KIND}
res=dict(start=home,split=SP,rules=q['rules'],wrong=q.get('wrong'),off_way=q.get('off_way'),tiers_km2=[round(float((tier==t).sum()*ha/100),1) for t in(1,2,3,4)],rings={'height_counted':[sh((R>=1000)&(Zn==z)) for z in(1,2,3)],'straight':[sh((R>=a)&(R<b)) for a,b in((0,1e3),(1e3,2e3),(2e3,4e3),(4e3,6e3),(6e3,1e9))]},first=dict(P0,from_gate=round(float(np.hypot(*(np.array(P0['middle'])-gate))*C))),areas=Counter(a['kind'] for a in A),counts=Counter(x['layer'] for x in ALL),states=Counter(x['state'] for x in DD),types={PLACE[b]:Counter(x['state'] for x in DD if x['kind']==b) for b in PLACE},within={k:sorted([(x['m'],x['walk'],KIND[x['layer']]+(f" {PLACE[x['kind']]} {x['state']}" if x['layer']=='daughter' else ' '+PLACE[x['by']] if x['layer']=='war' else '')) for x in ALL if x['m']<=r]) for k,r in(('1 km',1000),('2 km',2000))},gate_from_start=round(float(R[tuple(gate)])),near=near,share={KIND[k]:Counter(x['phen'] or 'none' for x in ALL if x['layer']==k) for k in KIND},land={KIND[k]:Counter(x['land'] for x in ALL if x['layer']==k) for k in KIND},info=info,marks=ALL)
J_=lambda v:v.item() if hasattr(v,'item') else list(v)
json.dump(res,open(f'{OUT}/numbers.json','w'),indent=1,default=J_); print(json.dumps({k:v for k,v in res.items() if k not in('marks','near')},default=J_)); [print(k,v['m'],v['walk'],v['what']) for k,v in near.items()]; print([(x['layer'],x['m'],x['phen'],x['land'],{k:x[k] for k in('sees','share','over','warm','at_heat','off') if k in x}) for x in M])
def sym(g,p,x,r=13):
    k=x['layer']
    if k=='war':
        for w,c in((9,(255,255,255)),(5,INK)): [g.line((p[0]-s*8,p[1]-8,p[0]+s*8,p[1]+8),fill=c,width=w) for s in(1,-1)]
    elif k=='ritual': g.ellipse((p[0]-r-2,p[1]-r-2,p[0]+r+2,p[1]+r+2),fill=(255,255,255),outline=INK,width=3); g.ellipse((p[0]-5,p[1]-5,p[0]+5,p[1]+5),fill=INK)
    elif k=='crash': g.polygon([(p[0]-r*1.25,p[1]-r),(p[0]+r*1.25,p[1]-r),(p[0],p[1]+r*1.2)],fill=(255,120,40) if x['warm'] else (170,214,236),outline=INK,width=3)
    else: mark(g,p,k,r)
base_=tint(np.where(np.load(f'{BIO}/b1.npz')['B']==50,50,B),f['up'],L,C,{**COL,50:SUM}); W_=lambda i,a:Image.blend(i,Image.new('RGB',i.size,(255,255,255)),a); land=W_(layer(W_(base_,.18),O,.8),.15)
im=Image.new('RGB',(W,2600),BG); g=ImageDraw.Draw(im); T(g,20,8,'G. All three layers from the forest start, seed 1',38,True); T(g,20,64,'12 km study land from my tools. Not a picture from the game.',25); im.paste(land,(16,110)); P=lambda i:(16+(i[1]+.5)/N*w,110+w-(i[0]+.5)/N*w); h0=P(home); m=w/N/C
for km in(1,2,4,6):
    r=km*1000*m; a=np.linspace(0,2*np.pi,int(r*2*np.pi/14)+1)
    for u,v in zip(a[::2],a[1::2]):
        qq=[(h0[0]+r*np.cos(t),h0[1]+r*np.sin(t)) for t in(u,v)]
        if all(16<=c[0]<=16+w and 110<=c[1]<=110+w for c in qq): g.line(qq,fill=INK,width=3)
    for t in(-90,-105,-75,-120,-60,90,105,75,0,180,45,135,-135,-150,150,-30,30):
        c=(h0[0]+r*np.cos(np.radians(t)),h0[1]+r*np.sin(np.radians(t)))
        if 60<=c[0]<=1020 and 130<=c[1]<=90+w and all(abs(P(x['at'])[0]-c[0])>58 or abs(P(x['at'])[1]-c[1])>34 for x in ALL): g.rectangle((c[0]-40,c[1]-16,c[0]+40,c[1]+16),fill=(255,255,255)); g.text(c,f'{km} km',font=F(24,True),fill=INK,anchor='mm'); break
p=P(P0['middle']); g.ellipse((p[0]-30,p[1]-30,p[0]+30,p[1]+30),outline=(255,255,255),width=9); g.ellipse((p[0]-30,p[1]-30,p[0]+30,p[1]+30),outline=INK,width=4)
for x in M: sym(g,P(x['at']),x)
for x in sorted(DD,key=lambda x:x['first']): dot(g,P(x['at']),20 if x['first'] else 15,SC[x['state']],str(NO[x['kind']]),INK if x['state']=='crippled' else (255,255,255),INK if x['first'] else (255,255,255))
p=P(gate); sq(g,p,18,INK); g.text(p,'M',font=F(25,True),fill=(255,255,255),anchor='mm'); sq(g,h0,14,BLUE); y=110+w+12
for i,(p,s) in enumerate(PH.items()): x,yy=20+(i%3)*352,y+(i//3)*42; swatch(im,p,x,yy+3); T(g,x+62,yy,s,26,True)
y+=92; K=list(NAME.items())+[(50,'The summit')]
for i,(b,s) in enumerate(K): x,yy=20+(i//4)*352,y+(i%4)*36; g.rectangle((x,yy+5,x+30,yy+29),fill={**COL,50:SUM}[b],outline=INK); T(g,x+40,yy,s.replace('Frozen river and lake flats','River and lake flats'),24)
y+=154; sq(g,(38,y+19),13,BLUE); T(g,66,y,'Start in the forest',26); sq(g,(390,y+19),16,INK); g.text((390,y+19),'M',font=F(22,True),fill=(255,255,255),anchor='mm'); T(g,416,y,"The mother's gate",26); g.ellipse((724,y+3,756,y+35),outline=INK,width=4); T(g,768,y,'First special place',26); y+=44
for i,k in enumerate(SC): x=20+i*352; dot(g,(x+18,y+19),15,SC[k],'1',INK if k=='crippled' else (255,255,255)); T(g,x+44,y,k.capitalize()+' daughter',26)
y+=44
for i,(k,s,c) in enumerate((('war','War dead at a gate',0),('ritual','Ritual place',0),('nest','Scavenger nest',0),('rebel','Old rebel base',0),('crash','Older crash, cold',0),('crash','Older crash, still warm',1))): x,yy=20+(i%3)*352,y+(i//3)*42; sym(g,(x+18,yy+19),dict(layer=k,warm=c)); T(g,x+44,yy,s,26)
y+=90; dot(g,(38,y+19),17,SC['running'],'1',ring=INK); T(g,66,y,'Black ring: the first of her type',26); y+=42
for i,(b,s) in enumerate(PLACE.items()): T(g,(20,290,560,810)[i%4],y+(i//4)*34,f'{NO[b]} {s}',25)
y+=74; T(g,20,y,'Circles are straight distance from the start.',25); y+=40; im.crop((0,0,W,y)).save(f'{OUT}/G_three_layers_seed1.png')
