# LD-GIANT-2 pictures and basin ways. LDGEN2_DATA=<net dumps of the massif> S=<work folder> python giant_draw.py <folder with rN_0.bin> <outdir>
import sys,json,os; _w=sys.argv; S_=os.environ['S']; sys.argv=[_w[0],'','','']; src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'tiers_draw.py'),encoding='utf-8').read(); exec(src[:src.rindex('main()')])
from skyline import view; F4,OUT=_w[1:3]; E8=np.linspace(0,763,9); R=json.load(open(OUT+'/numbers.json')); NV='Drawn from the heights by my tools. Not a picture from the game.'
def basin(d,at):   # the ways into a flat on foot: rings 80 to 400 m out from the flat; on each, the stretches he can cross outward to the start with everything inside closed. The ring with the least open rim is the wall
    H=d['H']-d['h0']; fl=(d['sl']<=15)&d['L']; lb,_=label(fl); p=lb==lb[at[1]//C,at[0]//C]; D=edt(~p)*C; ok=(d['sl']<=42)&d['L']; best=None
    for r in range(80,401,40):
        z=D<=r; q=reach(ok&~z,d['i']); ring=(D>r)&(D<=r+6); ins=ok&(D<=r+6); l3,_=label(ins,EIGHT); k=np.bincount(l3[p]).argmax(); m=ring&q&(l3==k); l2,n=label(binary_dilation(m,iterations=3),EIGHT); w=[int(v) for v in np.bincount(l2[m],minlength=n+1)[1:]*C if v*1>=12]; f=float(m.sum()/ring.sum())
        if best is None or f<best[3]/100: best=(round(float(p.sum()*16/1e4),1),len(w),r,round(f*100))
    return best
def strip(items,title,sub,out,h=None):   # side views under each other
    W=1080; f=F(27,True); y=60+34*len(sub)+20; H=y+sum(i.size[1]+58 for i,_ in items); im=Image.new('RGB',(W,H),BG); g=ImageDraw.Draw(im); g.text((20,10),title,font=F(44,True),fill=INK); assert g.textlength(title,font=F(44,True))<W-30,title
    for k,s in enumerate(sub): g.text((20,68+34*k),s,font=F(25),fill=INK); assert g.textlength(s,font=F(25))<W-30,s
    for i,t in items: g.text((20,y+4),t,font=f,fill=INK); assert g.textlength(t,font=f)<W-30,t; im.paste(i,(0,y+46)); y+=i.size[1]+58
    im.save(out); print(out,im.size)
def sky(f,s,look=None,eye=None,**k):
    d=load8_(f,s); e=eye or (*d['start'],d['h0']+1.7); k=dict(dict(fov=62,W=2160,up=19,down=4),**k); v,_=view(d['H']+d['W'],d['cell'],e,look or d['S']['peak'],**k); return v.resize((1080,int(v.size[1]/2)),Image.LANCZOS)
def load8_(f,s):
    import routes; p=routes.DATA if hasattr(routes,'DATA') else None; g=load8.__globals__; o=g['DATA']; h=load.__globals__; o2=h['DATA']; g['DATA']=h['DATA']=S_+'/giant/out'
    try: return load8(f,s)
    finally: g['DATA']=o; h['DATA']=o2
def bars(out):
    W,ro=1080,86; im=Image.new('RGB',(W,330+8*ro),BG); g=ImageDraw.Draw(im); g.text((20,10),'Land and flat ground at each height',font=F(44,True),fill=INK); g.text((20,68),'Round 8 km land, seed 1. Counted every 4 m by my tools, not in the game.',font=F(25),fill=INK)
    a,b=R['today'][0]['bands'],R['massif'][0]['bands']; g.rectangle((20,118,56,142),fill=(170,176,184),outline=INK); g.text((68,112),"Today's giant",font=F(26),fill=INK); g.rectangle((300,118,336,142),fill=(48,66,92),outline=INK); g.text((348,112),'The massif',font=F(26),fill=INK)
    g.text((210,170),'Share of the land',font=F(27,True),fill=INK); g.text((650,170),'Flat ground (under 15°)',font=F(27,True),fill=INK); ml,mf=41.,230.
    for k in range(7,-1,-1):
        y=215+(7-k)*ro; g.line((20,y-4,W-20,y-4),fill=(190,194,198),width=1); g.text((20,y+4),f'Tier {k+1}',font=F(27,True),fill=INK); g.text((20,y+38),f'{E8[k]:.0f}-{E8[k+1]:.0f} m',font=F(24),fill=INK)
        for j,(q,c) in enumerate(((a[k],(170,176,184)),(b[k],(48,66,92)))):
            t=y+4+j*36; w=max(3,q['share']/ml*300); g.rectangle((210,t,210+w,t+28),fill=c); g.text((218+w,t-3),f"{q['share']:.1f} %",font=F(25,True),fill=INK); v=min(q['flat'],mf); w=max(3,v/mf*260); g.rectangle((650,t,650+w,t+28),fill=c)
            if q['flat']>mf: g.polygon([(650+w,t),(650+w+16,t+14),(650+w,t+28)],fill=c)
            g.text((672+w if q['flat']>mf else 658+w,t-3),f"{q['flat']:.0f} ha",font=F(25,True),fill=INK)
    y=215+8*ro+8; g.text((20,y),'Tier 1 has far more flat ground than fits here, so its bars are cut (arrow).',font=F(25),fill=INK); g.text((20,y+36),'1 hectare (ha) is 100 by 100 m.',font=F(25),fill=INK); im.save(out); print(out,im.size)
def main2():
    bars(OUT+'/bars_seed1.png'); d=land(F4,'r1'); B=R['massif'][0]['bands']; ways=[]
    for s in range(1,6):
        q=land(F4,f'r{s}') if s>1 else d; b=R['massif'][s-1]['bands']; ways.append([basin(q,b[k]['round_at']) for k in(4,5)]); print(s,ways[-1],flush=True)
    R['basin_ways_foot']=ways; json.dump(R,open(OUT+'/numbers.json','w'),indent=1)
    m=base(d,E8,True); marks(m,d,R['massif'][0]['top']); o=R['massif'][0]; leg=[('box',t8(k),f"Tier {k+1}: {E8[k]:.0f} to {E8[k+1]:.0f} m, {B[k]['share']:.1f} %") for k in range(8)]; leg=[leg[i] for p in zip(range(4),range(4,8)) for i in p]
    sheet('The massif: a wide high body, a steep crown',['The round 8 km land, seed 1. Metres above the start.',NOTE],[(m.im,f"{o['over286']:.0f} % of the land lies over 286 m",leg+[('box',LOW,f"Below the start: {o['below']:.1f} %"),('line',(120,124,130),'Thin line: every 25 m')])],OUT+'/map_seed1.png')
    px,pz=d['peak']; cx,cz=px+0,pz-250; h=1750; box=(cx-h,max(cz-h,0),cx+h,max(cz-h,0)+2*h); m=base(d,E8,True,box); 
    fl=(d['sl']<=15)&d['L']&(d['H']-d['h0']>=95.4); lb,n=label(fl); z=np.bincount(lb.ravel()); keep=(z>=1e4/16)[lb]&fl; a=[int(v/C) for v in box]; k=np.array(Image.fromarray((keep[a[1]:a[3],a[0]:a[2]][::-1]*255).astype('u1')).resize((SZ,SZ)))>127; I=np.array(m.im).astype(float); I[k]=I[k]*.55+np.array((214,196,120))*.45; m.im=Image.fromarray(I.astype('u1')); marks(m,d,o['top'],False)
    for k,t in((2,'Step'),(4,'Large basin'),(5,'Small basin'),(6,'Shoulder'),(7,'High shelf')): x,zz=B[k]['round_at']; m.tag(x,zz,f"{t}, {B[k]['round_m']} m",24,off=(-90,-16) if k!=7 else (24,30))
    sheet('Flat ground on the massif',['Seed 1. The number is the widest round flat place, in metres across.',NOTE],[(m.im,'Enough room for a siege at every height',[('box',tuple(int(a*.55+b*.45) for a,b in zip(t8(3),(214,196,120))),'Flat: under 15°, 1 ha or more'),('box',t8(7),'Darker: higher')])],OUT+'/flats_seed1.png')
    strip([(sky('f0','1'),"Today's giant: one steep mountain"),(sky('f1','1'),'The massif: neighbours, shoulders and a dark crown')],'Seen from the start, seed 1',['Both tops are about 760 m up. The view is 62° wide.',NV,'The start moves, because the land changes.'],OUT+'/skyline_seed1.png')
    strip([(sky('f1',str(s)),f'Seed {s}') for s in(2,3,4,5)],'The massif from the start, seeds 2 to 5',['The same mountain, turned and worn differently on each seed.',NV],OUT+'/skyline_seeds.png')
    e=load8('m','1'); x,zz=B[4]['round_at']; gz=float(map_coordinates(e['H'],[[zz/e['cell']-.5],[x/e['cell']-.5]],order=1)[0]); strip([(sky('f1','1',eye=(x,zz,gz+1.7),fov=80,up=26,down=6),'Looking at the crown from its floor')],'Inside the large basin, seed 1',[f"The floor is {B[4]['round_m']} m across and about {gz-e['h0']:.0f} m above the start.",NV],OUT+'/basin_seed1.png')
    strip([(sky(f,'1',**({'look':None})),t) for f,t in(('f2','A: one giant with three flat steps'),('f3','C: the far side raised, a giant on it'),('f4','D1: a broad hill all the way up'),('f5','D2: a broad hill with a steep crown'))],'The other shapes from the start',['Rough versions on seed 1, for comparison only.',NV],OUT+'/others_skyline.png')
    ims=[]
    for f,t in(('f2','A'),('f3','C'),('f4','D1'),('f5','D2')):
        q=load8_(f,'1'); H=q['H']-q['h0']; L=q['land']; k=np.clip(np.searchsorted(E8,H,'right')-1,-1,7); I=np.zeros((*H.shape,3)); I[:]=SNOW; I[(k<0)&L]=LOW
        for j in range(8): I[(k==j)&L]=T8[j]
        gz,gx=np.gradient(H,q['cell']); I*=np.clip(1+.25*((gx-gz)*.6/np.sqrt(1+gx**2+gz**2)),.75,1.15)[...,None]; im=Image.fromarray(np.clip(I,0,255).astype('u1')[::-1]).resize((525,525),Image.LANCZOS); g=ImageDraw.Draw(im); x,z=q['start']; w=q['N']*q['cell']; a,b=x/w*525,525-z/w*525; g.rectangle((a-7,b-7,a+7,b+7),fill=INK,outline=(255,255,255),width=2); a,b=q['S']['peak'][0]/w*525,525-q['S']['peak'][1]/w*525; g.polygon([(a,b-11),(a+11,b+8),(a-11,b+8)],fill=(255,255,255),outline=INK); g.text((10,6),t,font=F(38,True),fill=INK); ims.append(im)
    im=Image.new('RGB',(1080,1240),BG); g=ImageDraw.Draw(im); g.text((20,10),'Maps of the other shapes, seed 1',font=F(44,True),fill=INK); g.text((20,68),'Darker is higher. Square: the start. Triangle: the top.',font=F(25),fill=INK); g.text((20,102),NOTE,font=F(25),fill=INK)
    for i,q in enumerate(ims): im.paste(q,(10+535*(i%2),150+535*(i//2)))
    im=im.crop((0,0,1080,1220)); im.save(OUT+'/others_maps.png'); print(im.size)
    ims=[]
    for s in(2,3,4,5):
        q=land(F4,f'r{s}'); m=base(q,E8,True); marks(m,q,R['massif'][s-1]['top']); ims.append((m.im.resize((525,525),Image.LANCZOS),s))
    im=Image.new('RGB',(1080,1230),BG); g=ImageDraw.Draw(im); g.text((20,10),'The massif on seeds 2 to 5',font=F(44,True),fill=INK); g.text((20,68),'Darker is higher, in the same eight steps as the map of seed 1.',font=F(25),fill=INK); g.text((20,102),NOTE,font=F(25),fill=INK)
    for i,(q,s) in enumerate(ims): x,y=10+535*(i%2),150+535*(i//2); im.paste(q,(x,y)); g.rectangle((x+6,y+6,x+120,y+46),fill=(250,250,250),outline=INK); g.text((x+14,y+6),f'Seed {s}',font=F(28,True),fill=INK)
    im.save(OUT+'/maps_seeds.png'); print(im.size)
main2()
