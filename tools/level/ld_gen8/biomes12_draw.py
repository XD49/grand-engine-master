# LD-BIOME-1 at 12 km: pictures and the count over seeds. python biomes12_draw.py <cache with b<seed>.npz/.json> <outdir>
import sys,json; import numpy as np; from PIL import Image,ImageDraw,ImageFont; F_,OUT=sys.argv[1:3]; W=1080
INK=(28,30,34); BG=(228,230,233); F=lambda s,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',s)
COL={11:(150,178,196),12:(236,238,240),13:(205,197,181),14:(150,146,190),15:(196,170,186),16:(168,190,182),21:(128,146,132),22:(104,134,158),23:(146,130,108),24:(116,112,122),31:(112,118,130),32:(76,78,86),41:(62,72,98),42:(36,38,46)}
NAME={11:'Valley floor',12:'Open slopes',13:'Low ridges',14:'Far valleys',15:'Far hills',16:'Storm coast',21:'Mountain foot',22:'Upper valleys',23:'High ridges',24:'Broken foot',31:'High basins',32:'High walls',41:'High shelves',42:'Dark crown'}
J=lambda s:json.load(open(f'{F_}/b{s}.json')); C=12000/1224
def tint(z,base,w):
    B,H,L=z['B'],z['up'],z['L']; I=np.full((*B.shape,3),250.)
    for b,c in COL.items(): I[B==b]=base(b,c)
    gz,gx=np.gradient(H,C); I*=np.where(L,np.clip(1+.3*((gx-gz)*.6/np.sqrt(1+gx**2+gz**2)),.74,1.14),1)[...,None]
    e=np.zeros(B.shape,bool); e[:-1]|=B[:-1]!=B[1:]; e[:,:-1]|=B[:,:-1]!=B[:,1:]; T=B//10; f=np.zeros(B.shape,bool); f[:-1]|=T[:-1]!=T[1:]; f[:,:-1]|=T[:,:-1]!=T[:,1:]; f|=np.roll(f,1,0)|np.roll(f,1,1)
    if w>500: I[e&L]*=.75; I[f&L]=INK
    return Image.fromarray(np.clip(I,0,255).astype('u1')[::-1]).resize((w,w),Image.LANCZOS)
def text(g,x,y,s,z=25,b=False,fill=INK,halo=False):
    g.text((x,y),s,font=F(z,b),fill=fill,stroke_width=4 if halo else 0,stroke_fill=(250,250,250)); assert x+g.textlength(s,font=F(z,b))<=W-4,s
def mark(g,p,kind,t=''):
    x,y=p
    if kind=='start': g.rectangle((x-11,y-11,x+11,y+11),fill=INK,outline=(255,255,255),width=3)
    if kind=='boss': g.ellipse((x-19,y-19,x+19,y+19),fill=(250,250,250),outline=INK,width=4); g.text((x,y),t,font=F(27,True),fill=INK,anchor='mm')
def one(s,out,title,line2,rail):
    z=np.load(f'{F_}/b{s}.npz'); o=J(s); w=1048; im=Image.new('RGB',(W,120+w+(560 if not rail else 600)),BG); g=ImageDraw.Draw(im); P=lambda i:(16+(i[1]+.5)/1224*w,120+w-(i[0]+.5)/1224*w)
    text(g,20,8,title,42,True); text(g,20,66,line2); im.paste(tint(z,(lambda b,c:c) if not rail else (lambda b,c:c if b<20 else (214,216,220)),w),(16,120)); y=120+w+14
    if rail:
        for b,r in o['rail'].items(): g.line([P(q) for q in r['line']],fill=(250,250,250),width=11,joint='curve')
        for b,r in o['rail'].items(): g.line([P(q) for q in r['line']],fill=INK,width=5,joint='curve')
        for n,(b,r) in enumerate(o['rail'].items()): x_,y_=P(r['line'][-1]); g.ellipse((x_-18,y_-18,x_+18,y_+18),fill=COL[int(b)],outline=INK,width=4); g.text((x_,y_),'ABCDEF'[n],font=F(26,True),fill=INK,anchor='mm')
        mark(g,P(o['start']),'start')
        for n,(b,r) in enumerate(o['rail'].items()):
            g.rectangle((20,y+6,54,y+34),fill=COL[int(b)],outline=INK); up='level with it' if abs(r['rise'])<=2 else f"{abs(r['rise'])} m {'higher' if r['rise']>0 else 'lower'}"; text(g,66,y,f"{'ABCDEF'[n]}  {NAME[int(b)]}: rail {r['km']} km, {up} than home" if abs(r['rise'])>2 else f"{'ABCDEF'[n]}  {NAME[int(b)]}: rail {r['km']} km, level with home",27,True); text(g,66,y+36,f"{r['straight']} km straight, climbs {r['climb']} m, drops {r['drop']} m, deepest cut or bank {r['work']} m",25); y+=82
        text(g,20,y+4,'The square is home. Grey is tier 2 and above. No part is steeper than 6 %.',25)
    else:
        for t,p in o['boss'].items(): mark(g,P(p['heart']),'boss',t)
        mark(g,P(o['start']),'start')
        for n,b in enumerate(NAME): x=20+(n//7)*540; yy=y+(n%7)*44; g.rectangle((x,yy+5,x+40,yy+35),fill=COL[b],outline=INK); text(g,x+52,yy,f'Tier {b//10}: '+NAME[b],28)
        yy=y+7*44; g.rectangle((28,yy+8,52,yy+32),fill=INK); text(g,72,yy,'Start',28); y+=8*44+14; mark(g,(39,y+20),'boss','1'); text(g,72,y,'Heart of the boss patch of that tier',28); y+=52; text(g,20,y,'Black lines are the borders between tiers. Thin lines split a tier.'); text(g,20,y+36,'The seed moves the places, the borders and the shares.')
    im.save(out); print(out,im.size)
def sheet(out,seeds):
    w=345; im=Image.new('RGB',(W,150+2*(w+48)+6),BG); g=ImageDraw.Draw(im); text(g,20,8,'The same rules on six seeds',42,True); text(g,20,66,'Every colour is on every map. Colours as on the seed 1 map.'); text(g,20,100,'Maps from my tools, not pictures from the game.')
    for n,s in enumerate(seeds):
        x=12+(n%3)*(w+10); y=150+(n//3)*(w+48); z=np.load(f'{F_}/b{s}.npz'); o=J(s); text(g,x+4,y,f'Seed {s}',28,True); im.paste(tint(z,lambda b,c:c,w),(x,y+40)); P=lambda i:(x+i[1]/1224*w,y+40+w-i[0]/1224*w); a=P(o['start']); g.rectangle((a[0]-7,a[1]-7,a[0]+7,a[1]+7),fill=INK,outline=(255,255,255),width=2)
    im.save(out); print(out,im.size)
R=[J(s) for s in range(1,51)]; med=lambda v:float(np.median(v)); N={'tiers':[[min(o['tier'][t] for o in R),med([o['tier'][t] for o in R]),max(o['tier'][t] for o in R)] for t in range(4)],'sub':{},'boss':{},'rail':{}}
for b in NAME:
    q=[o['sub'][str(b)] for o in R]; al=[p['ha'] for v in q for p in v['patches']]; T=sorted(al); c=np.cumsum(T); st=T[int(np.searchsorted(c,c[-1]/2))]; N['sub'][NAME[b]]=dict(n_min=min(v['n'] for v in q),n_min_seed=[o['seed'] for o,v in zip(R,q) if v['n']==min(u['n'] for u in q)],n_med=med([v['n'] for v in q]),n_max=max(v['n'] for v in q),big_min=min(v['big'] for v in q),big_med=med([v['big'] for v in q]),km2=[min(v['km2'] for v in q),med([v['km2'] for v in q]),max(v['km2'] for v in q)],stand_ha=st,stand_m=round(2*(st*1e4/np.pi)**.5),largest_ha_min=min(v['patches'][0]['ha'] if v['n'] else 0 for v in q),largest_ha_max=max(al))
for t in '1234':
    p=[o['boss'][t] for o in R if o['boss'][t]]; N['boss'][t]=dict(n=len(p),walk=[min(v['walk'] for v in p),med([v['walk'] for v in p]),max(v['walk'] for v in p)],deep=[min(v['deep'] for v in p),med([v['deep'] for v in p])],up=[min(v['up'] for v in p),max(v['up'] for v in p)],hands=sum(not v['foot'] for v in p))
for b in('11','12','13','14','15','16'): p=[o['rail'][b] for o in R if b in o['rail']]; N['rail'][NAME[int(b)]]={k:[min(v[k] for v in p),med([v[k] for v in p]),max(v[k] for v in p)] for k in('km','straight','rise','climb','steep','work','off2','off4')}
N['cost']={k:[min(o['cost'][k] for o in R),med([o['cost'][k] for o in R]),max(o['cost'][k] for o in R)] for k in R[0]['cost']}; N['over64_group']={n:[len(v),max(v or [0])] for n,g in (('tier 1 near',(11,12,13)),('tier 1 far',(14,15)),('tier 2 foot',(21,24)),('tier 2 else',(22,23)),('tier 3',(31,32)),('tier 4',(41,42))) for v in [[p['ha'] for o in R for b in g for p in o['sub'][str(b)]['patches'] if p['ha']>64]]}; N['rail_over4']={NAME[int(b)]:sum(o['rail'][b]['work']>4 for o in R) for b in('11','12','13','14','15','16')}; N['rail_over8']={NAME[int(b)]:sum(o['rail'][b]['work']>8 for o in R) for b in('11','12','13','14','15','16')}; N['least']={NAME[int(b)]:dict(km2=min(o['sub'][b]['km2'] for o in R),largest=min(o['sub'][b]['patches'][0]['ha'] if o['sub'][b]['n'] else 0 for o in R),helped=[o['seed'] for o in R if int(b) in [q[0] for q in o['ensured']]]) for b in R[0]['sub']}; N['summit']={f'{a} {NAME[b]}':sum(o['summit']==[a,b] for o in R) for a,b in {tuple(o['summit']) for o in R}}; N['over64']=sum(p['ha']>64 for o in R for b,v in o['sub'].items() if b!='16' for p in v['patches']); N['over177']=sum(p['ha']>177 for o in R for b,v in o['sub'].items() if b!='16' for p in v['patches']); N['start_in']={NAME[v]:sum(o['start_in']==v for o in R) for v in(11,12,13,14,15,16)}; N['seed1']={k:(v if k!='sub' else {NAME[int(b)]:{'km2':u['km2'],'n':u['n'],'big':u['big']} for b,u in v.items()}) for k,v in R[0].items() if k!='rail'}; json.dump(N,open(OUT+'/numbers.json','w'),indent=1)
for k,v in N.items():
    if isinstance(v,dict) and k!='seed1': [print(k,a,b) for a,b in v.items()]
N['boss_gap']=[min(o['boss'][str(t+1)]['walk']-o['boss'][str(t)]['walk'] for o in R) for t in(1,2,3)]; N['boss_ratio']=[round(min(o['boss'][str(t+1)]['walk']/o['boss'][str(t)]['walk'] for o in R),2) for t in(1,2,3)]; N['t4_giant']=[min(o['t4_giant'] for o in R),med([o['t4_giant'] for o in R]),max(o['t4_giant'] for o in R)]; json.dump(N,open(OUT+'/numbers.json','w'),indent=1); print(N['summit'],'over 64 ha',N['over64'],'over 1.5 km',N['over177'],N['boss_ratio'],N['tiers'],N['boss_gap'],N['t4_giant'],N['start_in'])
one(1,OUT+'/map_seed1.png','Tiers and sub-biomes, seed 1','New 12 km land, by my tools. Not a picture from the game.',False); one(1,OUT+'/rail_seed1.png','A rough rail sketch for tier 1, seed 1','New 12 km land, by my tools. Not a picture from the game.',True); sheet(OUT+'/six_seeds.png',[2,3,4,5,6,7])
