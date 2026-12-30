# BIOME-GEO-1: the maps. python geo_draw.py <bio> <foundry> <file with the daughters of seed 1> <split> <out folder>   (LANDS set). The kept version is read from <bio> and never written
import sys,json; from geo import *; from PIL import Image,ImageDraw,ImageFont
BIO,FND,PICK,SP,OUT=sys.argv[1:6]; W=1080; w=1048; INK=(28,30,34); BG=(228,230,233); RED=(150,58,36); BLUE=(40,110,190); F=lambda s,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',s)
KEPT={11:(150,178,196),12:(236,238,240),13:(205,197,181),14:(150,146,190),15:(196,170,186),16:(168,190,182),21:(128,146,132),22:(104,134,158),23:(146,130,108),24:(116,112,122),31:(112,118,130),32:(76,78,86),41:(62,72,98),42:(34,37,45),43:(96,112,150)}; BOSS={17:(176,120,96),18:(92,164,190),27:(206,170,92),28:(118,150,92),37:(190,130,160),38:(84,140,134),47:(222,206,150),48:(104,100,44)}; SUM=(122,74,132)
KN={11:'Valley floor',12:'Open slopes',13:'Low ridges',14:'Far valleys',15:'Far hills',16:'Storm coast',21:'Mountain foot',22:'Upper valleys',23:'High ridges',24:'Broken foot',31:'High basins',32:'High walls',41:'High shelves',42:'Black walls',43:'Bare tops'}
COL={1:(84,98,74),2:(142,188,206),3:(240,242,244),4:(154,132,104),5:(66,68,75),6:(182,174,214),7:(168,190,182),8:(116,146,122),9:(204,212,224),10:(84,100,144),11:(148,158,190)}
PLACE={17:'The Cut',18:'Still Lake',27:'Great Step',28:'Lone Hill',37:'Closed Bowl',38:'Wind Gap',47:'White Table',48:'Long Spur'}; NO={b:i+1 for i,b in enumerate(PLACE)}
def T(g,x,y,s,z=27,b=False,c=INK): g.text((x,y),s,font=F(z,b),fill=c); assert x+g.textlength(s,font=F(z,b))<=W-4,s
def tint(B,H,L,C,cols,tier=None,w=w):
    I=np.full((*B.shape,3),250.)
    for b,c in cols.items(): I[B==b]=c
    gz,gx=np.gradient(H,C); I*=np.where(L,np.clip(1+.3*((gx-gz)*.6/np.sqrt(1+gx**2+gz**2)),.74,1.14),1)[...,None]
    def cut(A): e=np.zeros(A.shape,bool); e[:-1]|=A[:-1]!=A[1:]; e[:,:-1]|=A[:,:-1]!=A[:,1:]; return e
    if w>500: I[cut(B)&L]*=.75
    if tier is not None: f=cut(tier); f|=np.roll(f,1,0)|np.roll(f,1,1); I[f&L]=INK
    return Image.fromarray(np.clip(I,0,255).astype('u1')[::-1]).resize((w,w),Image.LANCZOS)
def sq(g,p,r,c): g.rectangle((p[0]-r,p[1]-r,p[0]+r,p[1]+r),fill=c,outline=(255,255,255),width=3)
def dot(g,p,r,c,t,ink=(255,255,255),ring=(255,255,255)): g.ellipse((p[0]-r,p[1]-r,p[0]+r,p[1]+r),fill=c,outline=ring,width=3); t and g.text(p,t,font=F(int(r*1.25),True),fill=ink,anchor='mm')
def page(name,title,line2,land,names,cols,home,old=None,gate=None,pick=None,first=(),eight=None,notes=()):
    im=Image.new('RGB',(W,2300),BG); g=ImageDraw.Draw(im); T(g,20,8,title,42,True); T(g,20,66,line2,25); im.paste(land,(16,120)); n=land.size[0]; P=lambda i:(16+(i[1]+.5)/N*w,120+w-(i[0]+.5)/N*w)
    if pick:
        for j,x in enumerate(pick):
            if j not in first: dot(g,P(x[1:3]),14,RED,str(NO[x[0]]))
        for j in first: x=pick[j]; dot(g,P(x[1:3]),23,RED,str(NO[x[0]]),ring=INK)
        p=P(gate); sq(g,p,19,INK); g.text(p,'M',font=F(26,True),fill=(255,255,255),anchor='mm')
    if eight:
        for b,v in eight.items(): q=np.array(P(v)); u=q-np.array(P(home)); q=np.clip(q+u/np.hypot(*u)*46,(40,144),(1040,120+w-24)); dot(g,tuple(q),19,(250,250,250),str(NO[int(b)]),INK,INK)
    if old: p=P(old); g.rectangle((p[0]-11,p[1]-11,p[0]+11,p[1]+11),fill=(250,250,250),outline=INK,width=4)
    sq(g,P(home),13,BLUE); y=120+w+14; K=[*names.items(),(50,'The summit')]; h=(len(K)+1)//2
    for i,(b,s) in enumerate(K): x=20+(i//h)*540; yy=y+(i%h)*44; g.rectangle((x,yy+5,x+40,yy+35),fill=cols[b],outline=INK); T(g,x+52,yy,s,28)
    y+=h*44+12; sq(g,(40,y+20),13,BLUE); T(g,72,y,'Start' if not old else 'New start, in the forest',28)
    if old: g.rectangle((569,y+9,591,y+31),fill=(250,250,250),outline=INK,width=4); T(g,612,y,"Today's start",28)
    y+=46
    if eight: dot(g,(40,y+20),19,(250,250,250),'1',INK,INK); T(g,72,y,'1 to 8: the eight boss places, each with its own colour',28); y+=46
    if pick:
        dot(g,(40,y+20),20,RED,'1',ring=INK); T(g,72,y,'First boss of her type',28); dot(g,(580,y+20),14,RED,'1'); T(g,612,y,'The other daughters',28); y+=46; sq(g,(40,y+20),17,INK); g.text((40,y+20),'M',font=F(23,True),fill=(255,255,255),anchor='mm'); T(g,72,y,"The mother's gate, at the foot of the massif",28); y+=46
        for i,(b,s) in enumerate(PLACE.items()): T(g,(20,290,560,810)[i%4],y+(i//4)*38,f'{NO[b]} {s}',26)
        y+=84
    for s in notes: T(g,20,y,s,26); y+=36
    im.crop((0,0,W,y+14)).save(f'{OUT}/{name}.png')
def plain(K,m):   # the ground of a boss place takes the nearest sub-biome of its own tier
    t=K%100//10; o=K.copy()
    for v in(1,2,3,4): I=EDT(~((t==v)&~m),return_distances=False,return_indices=True); q=m&(t==v); o[q]=K[tuple(I)][q]
    return o
def kept(s): z=np.load(f'{BIO}/b{s}.npz'); K=z['B'].astype(int); K=plain(K,K>100); return K,json.load(open(f'{BIO}/b{s}.json'))
def lines(m,C):   # the longest straight line inside a biome, in m, over 12 directions
    from scipy.ndimage import rotate; a=np.argwhere(m); lo,hi=a.min(0),a.max(0)+1; m=m[lo[0]:hi[0],lo[1]:hi[1]]; best=0
    for r in range(0,180,15):
        q=rotate(m.astype('u1'),r,order=0); q=np.pad(q,((0,0),(1,1))).ravel().astype(int); e=np.flatnonzero(np.diff(q)); best=max(best,(e[1::2]-e[::2]).max() if len(e) else 0)
    return int(best*C)
def count(s,f,B,e,first,st,K,J):
    ha=f['C']**2/1e4; A=f['L'].sum(); t1=K//10==1; o=dict(seed=s,eased={NAME[b]:v for b,v in e.items()},short_before=[NAME[b] for b in first],biomes={},start=st[0],start_patch_ha=round(st[1]),start_deep=round(st[2]),old_start=J['start'],start_moves_m=round(float(np.hypot(*(np.array(st[0])-J['start']))*f['C'])),old_start_in=NAME[int(B[tuple(J['start'])])],new_start_up=round(float(f['up'][st[0]])),new_start_slope=round(float(f['steep'][st[0]])),new_start_from_middle=round(st[3]),new_start_walk_from_old=round(float(f['t'][st[0]])),new_start_to_ice=round(float(f['water'][st[0]])))
    for b in NAME:
        m=B==b; z=patches(f,B,b)[1]; z=np.sort(z[z>0])[::-1]; c=np.cumsum(z); half=float(z[np.searchsorted(c,c[-1]/2)])
        o['biomes'][NAME[b]]=dict(km2=round(float(m.sum()*ha/100),1),land_pct=round(float(m.sum()/A*100),1),tier1_pct=round(float((m&t1).sum()/t1.sum()*100),1),in_tiers_pct=[round(float((m&(K//10==t)).sum()/m.sum()*100)) for t in(1,2,3,4)],patches=len(z),largest_ha=round(float(z[0])),half_in_patches_of_ha=round(half),half_across_m=round(2*(half*1e4/np.pi)**.5),longest_line_m=lines(m,f['C']),slope_mid=round(float(np.median(f['d']['sl'][m]))),up=[round(float(v)) for v in np.percentile(f['up'][m],(5,50,95))])
    d=np.zeros(B.shape,bool); d[:-1]|=B[:-1]!=B[1:]; d[:,:-1]|=B[:,:-1]!=B[:,1:]; q=EDT(~(d&f['L']))*f['C']; o['near_border_100m_pct']=round(float((q[f['L']]<100).mean()*100))
    K0=plain(K,np.isin(K,list(PLACE))); d[:]=False; d[:-1]|=K0[:-1]!=K0[1:]; d[:,:-1]|=K0[:,:-1]!=K0[:,1:]; q=EDT(~(d&f['L']))*f['C']; o['near_border_100m_pct_map_A']=round(float((q[f['L']]<100).mean()*100)); o['tier1_pct_of_land']=round(float(t1.sum()/A*100)); return o
if __name__=='__main__':
    R={}; NOT='12 km study land from my tools. Not a picture from the game.'; C2={**COL,50:SUM}; M={}
    for s in(1,2,4,19):
        f=facts(s); N=f['L'].shape[0]; B,e,first,short=geo(f); st=start(f,B); K,J=kept(s); R[s]=count(s,f,B,e,first,st,K,J); B2=np.where(K==50,50,B); M[s]=(B2,f['up'],f['L'],st[0],J['start'],f['C'],R[s]); print(s,'short at the end',short,flush=True)
        if s>1: continue
        H,L,C,t,home,old=f['up'],f['L'],f['C'],K//10,st[0],J['start']; KN2={b:f'Tier {b//10}: '+n for b,n in KN.items()}; KC={**KEPT,**BOSS,50:SUM}
        gate=json.load(open(f'{FND}/f1.json'))['gate']; q=json.load(open(PICK))[SP]; pk=q['pick']; first_=[min((j for j,x in enumerate(pk) if x[0]==b),key=lambda j:q['walk'][j]) for b in PLACE]
        ka=tint(K,H,L,C,KC,t); K0=plain(K,np.isin(K,list(PLACE))); kd=tint(K0,H,L,C,KC,t); bm=tint(B2,H,L,C,C2)
        page('A_kept_seed1','A. Tiers and sub-biomes, seed 1',NOT,ka,KN2,KC,old,eight={b:v['spot'] for b,v in J['eight'].items() if int(b) in PLACE},notes=['The kept version. Black lines are the borders between tiers.'])
        WN=['The wind blows from the top left. It is my pick.']
        page('B_geography_seed1','B. Biomes from the land itself, seed 1',NOT,bm,NAME,C2,home,old,notes=WN+['No tier picks a biome here.'])
        page('C_geography_tiers_seed1','C. Map B with the tier borders, seed 1',NOT,tint(B2,H,L,C,C2,t),NAME,C2,home,old,notes=WN+['Black lines are the tier borders of map A.','They set strength only. They pick no biome.'])
        page('D_geography_foundry_seed1','D. Map B with the foundries, seed 1',NOT,bm,NAME,C2,home,old,gate,pk,first_,notes=WN+["The daughters were placed for today's start, not the new one."])
        page('D_kept_foundry_seed1','D. Map A with the foundries, seed 1',NOT,kd,KN2,KC,old,None,gate,pk,first_,notes=['Black lines are the borders between tiers.','Same 24 daughters as on the other map D.'])
        far=[float(np.hypot(*(np.array(x[1:3])-home))*C) for x in pk]; i=np.indices(B.shape)
        R[s]['daughters']=[dict(place=PLACE[x[0]],no=NO[x[0]],first=j in first_,tier=x[0]//10,at=x[1:3],fortress=bool(x[4]),walk=q['walk'][j],biome=NAME[int(B[x[1],x[2]])],kept=KN.get(int(K0[x[1],x[2]]),'summit'),share_250m=round(float((B[np.hypot(i[0]-x[1],i[1]-x[2])*C<=250]==B[x[1],x[2]]).mean()*100)),from_new_start_m=round(far[j]),from_old_start_m=round(float(np.hypot(*(np.array(x[1:3])-old))*C))) for j,x in enumerate(pk)]; R[s]['split']=SP; R[s]['rules']=q['rules']; R[s]['wrong_order']=q.get('wrong')
        g=facts(1,wind=135); B3=geo(g)[0]; m=B==1; R[s]['forest_that_stays_if_wind_turns_round_pct']=round(float((m&(B3==1)).sum()/m.sum()*100)); R[s]['land_that_stays_pct']=round(float((B==B3)[L].mean()*100))
    ww=524; im=Image.new('RGB',(W,2300),BG); g=ImageDraw.Draw(im); T(g,20,8,'Map B on three more lands',42,True); T(g,20,66,NOT,25)
    for n,s in enumerate((2,4,19)):
        x,y=12+(n%2)*(ww+8),110+(n//2)*(ww+56); T(g,x+4,y,f'Seed {s}',30,True); B2,H,L,a,b,C,_=M[s]; im.paste(tint(B2,H,L,C,C2,None,ww),(x,y+44)); P=lambda i:(x+i[1]/N*ww,y+44+ww-i[0]/N*ww); p=P(b); g.rectangle((p[0]-8,p[1]-8,p[0]+8,p[1]+8),fill=(250,250,250),outline=INK,width=3); sq(g,P(a),10,BLUE)
    x,y=560,110+ww+66
    for i,(b,n) in enumerate([*NAME.items(),(50,'The summit')]): g.rectangle((x,y+5,x+34,y+31),fill=C2[b],outline=INK); T(g,x+46,y,n,25); y+=36
    sq(g,(x+17,y+18),10,BLUE); T(g,x+46,y,'New start, in the forest',25); y+=36; g.rectangle((x+9,y+10,x+25,y+26),fill=(250,250,250),outline=INK,width=3); T(g,x+46,y,"Today's start",25); y+=40; T(g,x,y,'The wind blows from the top left.',25)
    im.crop((0,0,W,110+2*(ww+56))).save(f'{OUT}/sheet_B_seeds_2_4_19.png'); json.dump(R,open(f'{OUT}/numbers.json','w'),indent=1)
