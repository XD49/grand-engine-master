# LD-MARK-1: how he finds the first way up by hand. Six seeds. After cliff8.py. LDGEN2_DATA=<dump folder> python mark1.py <name> <outdir> <seeds...>
import sys,itertools; _m=sys.argv; sys.argv=[_m[0],'','']
from first8 import *
sys.argv=_m; HS=(0,4,8,12,16,20); DAYMIN=.15   # a dark thin mast against the pale sky: 15% through the fog is about 20 grey steps of 255. A guess
def load(name,s):
    d=world8(name,s); A=pickle.load(open(f'{DATA}/cliff8_{s}.pkl','rb'))['closed',3]; t0,pr=dijkstra(graph(d,cost(d,gate=A['G'])),indices=d['i0'],return_predecessors=True); return dict(d=d,A=A,H=raised(d),t0=t0,pr=pr,cr=np.array(d['start']))
def ray(q,a,p,top):   # highest angle of the land between him at a and a post at p; angle of the post's foot; distance
    dd=dict(q['d']); dd['R_']=q['H']; g=lambda x,z:hat(dd,x,z,'R_'); v=p-a; r=np.hypot(*v); w=v/r; y0=g([a[0]],[a[1]])[0]+1.7; s=np.arange(6,max(r-12,7),4.); m=np.degrees(np.arctan2(g(a[0]+w[0]*s,a[1]+w[1]*s)-y0,s)).max(); return m,y0,r
def need(q,a,p,top):   # metres of post he needs over the cliff's top to be in open sight from a
    m,y0,r=ray(q,a,p,top); return max(0.,y0+np.tan(np.radians(m))*r-top),r
def ways(q):
    d=q['d']; N=d['N']; o=[]
    for k in q['A']['b']:
        z,x=k[:2]; n=np.array(k[4:6]); p=np.array((d['X'][z,x],d['Z'][z,x])); nb=[(z+i)*N+x+j for i in range(-3,4) for j in range(-3,4) if not d['up'][z+i,x+j]]; f=min(nb,key=lambda i:q['t0'][i]); top=d['H'][z,x]+TALL
        nd,r=need(q,q['cr'],p+n*5,top); o.append(dict(p=p+n*5,n=n,foot=f,t=q['t0'][f]/60,top=top,need=nd,r=r,face=np.degrees(np.arccos(np.clip((p-q['cr'])@n/max(1,np.hypot(*(p-q['cr']))),-1,1)))))
    return sorted(o,key=lambda w:w['t'])
def onway(q,w,h):   # along his way: from which metre is the lamp in open sight, and from which does the mast show by day
    d=q['d']; pa=path(q['pr'],w['foot']); x,z=C4.rs(d['X'].ravel()[pa],d['Z'].ravel()[pa]); s=np.r_[0,np.cumsum(np.hypot(np.diff(x),np.diff(z)))]; t=np.arange(0,s[-1],10); P=np.c_[np.interp(t,s,x),np.interp(t,s,z)]; L=[]; D_=[]
    for a in P:
        nd,r=need(q,a,w['p'],w['top']); L.append(nd<=h); see=1-float(fog(r,w['top']+h/2-d['h0'])); D_.append(nd<=h*.5 and see>=DAYMIN)
    return t,P,np.array(L),np.array(D_),s[-1]
CLIMB=1.5   # minutes for the 24 m by hand, with rests. A guess
def leads(q):   # where every way up leads: minutes from the crash to 300 m from the Watcher, by that way; and by the best gate
    d=q['d']; X,Z=d['X'],d['Z']; N=d['N']; E=np.array(d['E'][:2]); de=np.hypot(X-E[0],Z-E[1]); T=q['t0'].reshape(N,N)/60; B=np.where((de<=300)&d['up'],T,np.inf).argmin(); b=dijkstra(graph(d,cost(d,gate=q['A']['G'])),indices=B)/60; W=ways(q)
    for w in W: ht=np.where(d['up']&(d['sl']<=40),np.hypot(X-w['p'][0],Z-w['p'][1]),1e9).argmin(); w.update(top_i=int(ht),on=b[ht],all=w['t']+CLIMB+b[ht])
    return W,T.flat[B]
def pickw(q,tmax=8.,more=4.):   # THE RULE: of the ways at most 8 min away that lead towards the Watcher (at most 4 min longer than by the best gate), the nearest one where the lamp shows, from the crash or after at most 120 m of the walk
    W,g=leads(q); q['W']=W; q['bygate']=g
    for w in W:
        if w['t']>tmax or w['all']>g+more: continue
        t,P,L,_,_=onway(q,w,10)
        if L.mean()<.5: continue
        k=int(np.argmax(L)); 
        if t[k]>120: continue
        w['relay']=None if w['need']<=6 else (P[min(k+1,len(P)-1)],int(t[k]))   # not seen from the crash: a small second lamp where the big one comes into sight
        return w
def behind(q,w,h):   # what stands behind the tip, seen from the crash, and by how many grey steps the mast is darker than it
    d=q['d']; dd=dict(d); dd['R_']=q['H']; a=q['cr']; v=w['p']-a; r=np.hypot(*v); u=v/r; y0=hat(dd,[a[0]],[a[1]],'R_')[0]+1.7; y=w['top']+h-1; s=np.arange(r+6,2500,8.); g=hat(dd,a[0]+u[0]*s,a[1]+u[1]*s,'R_'); hit=np.where(g>=y0+(y-y0)/r*s)[0]; sm=1-float(fog(r,y-d['h0'])); m=217*(1-sm)+72*sm
    if not len(hit): return 'sky',0,217-m,217-m
    k=hit[0]; sb=1-float(fog(s[k],g[k]-d['h0'])); return 'land',s[k]-r,217*(1-sb)+180*sb-m,217*(1-sb)+72*sb-m
def around(q,w,h,R=200):   # share of the lower land round the crash from where the lamp shows
    d=q['d']; m=np.argwhere(d['home']&(d['D']<R)); return np.mean([need(q,np.array((d['X'][z,x],d['Z'][z,x])),w['p'],w['top'])[0]<=h for z,x in m])
def blind(v): return max((len(list(g)) for k,g in itertools.groupby(v) if not k),default=0)*10
def tellm(q,s):
    d=q['d']; w=pickw(q); h=10; t,P,L,D_,tot=onway(q,w,h); rl=w['relay']; W=q['W']; o=los(d,q['H'],q['cr'],rl[0],hb=3.) if rl else None; print(f"   crash to 300 m from the Watcher by this way {w['all']:.1f} min, by the best gate {q['bygate']:.1f}; second lamp {'none' if not rl else f'{rl[1]} m along, 3 m high, from the crash '+('SEEN' if o[0] else 'HIDDEN')+f' at {o[2]:.0f} m'}"); b=behind(q,w,h); ar=around(q,w,h); no=[x['foot'] for x in W].index(w['foot'])+1; q.update(w=w,P=P,L=L,D_=D_,W=W); r=w['r']
    print(f"== seed {s}: way number {no} by walk: {w['t']:.1f} min, {tot:.0f} m on foot, {r:.0f} m straight, top {w['top']-d['h0']:+.0f} m, turned {w['face']:.0f}; {10-w['need']:.1f} of 10 m show from the crash")
    print(f"   on the way: lamp seen on {L.mean()*100:.0f}%, longest blind {blind(L)} m; upper half of the mast by day {D_.mean()*100:.0f}%, blind {blind(D_)} m; lamp from {ar*100:.0f}% of the low land within 200 m of the crash")
    print(f"   from the crash by day: {100-100*float(fog(r,w['top']+5-d['h0'])):.0f}% through the fog; behind the tip: {b[0]} {b[1] and round(b[1])} m on, {b[2]:.0f} grey steps to snow or sky, {b[3]:.0f} to dark rock; 1080 line screen, 70 deg: 10 m = {7712/r:.0f} px, 1 m = {771/r:.1f} px",flush=True)
LAMP=(255,206,120); SEEN_=(238,214,140); Q=510
def small(q,s):   # 1.1 km round the crash and the mast: where the lamp shows
    d=q['d']; w=q['w']; c=q['cr']*.5+w['p']*.5; h=max(520,w['r']/2+130); W=d['N']*d['cell']; c=np.clip(c,h,W-h); m=canvas(d,(c[0]-h,c[1]-h,c[0]+h,c[1]+h)); X,Z=d['X'],d['Z']; ok=np.zeros(X.shape,bool)
    for z,x in np.argwhere(d['home']&(abs(X-c[0])<h+12)&(abs(Z-c[1])<h+12)): ok[z,x]=need(q,np.array((X[z,x],Z[z,x])),w['p'],w['top'])[0]<=10
    g=d['cell']; a,b,e,f=int(m.b[1]/g),int(m.b[3]/g),int(m.b[0]/g),int(m.b[2]/g); k=np.array(Image.fromarray((ok[a:b,e:f][::-1]*255).astype('u1')).resize((SZ,SZ),Image.BILINEAR))[...,None]/255.; im=np.array(m.im).astype(float); m.im=Image.fromarray((im*(1-.55*k)+np.array(SEEN_)*.55*k).astype('u1')); m.g=ImageDraw.Draw(m.im)
    lines(m,line8(d),LINE,12); P=q['P']; m.line(P[:,0],P[:,1],INK,9,True)
    for v in q['W']:
        a,b=m.p(*v['p'])
        if 30<a<SZ-30 and 30<b<SZ-30 and v is not w: m.g.polygon([(a,b-26),(a+24,b+18),(a-24,b+18)],fill=HAND,outline=(255,255,255))
    a,b=m.p(*q['cr']); m.g.rectangle((a-22,b-22,a+22,b+22),fill=INK,outline=(255,255,255),width=5);
    if w['relay']: a,b=m.p(*w['relay'][0]); m.g.ellipse((a-18,b-18,a+18,b+18),fill=(255,250,235),outline=INK,width=7)
    a,b=m.p(*w['p']); m.g.ellipse((a-30,b-30,a+30,b+30),fill=(255,250,235),outline=INK,width=9); L=100/(2*h)*SZ; m.g.rectangle((20,SZ-60,40+L+20,SZ-20),fill=(250,250,250)); m.g.line((40,SZ-40,40+L,SZ-40),fill=INK,width=12); return m.im.resize((Q,Q),Image.LANCZOS)
def maps6(R,out):
    S=Image.new('RGB',(SZ+2*PAD,3*(Q+86)+150+4*44+20),BG); g=ImageDraw.Draw(S); g.text((PAD,12),'A lamp at the first way up, six seeds',font=F(44,True),fill=INK)
    for j,l in enumerate(('A 10 m mast on top of the cliff. Yellow: lower land from where the lamp shows.','Calculated from the generator land. Not the game. Nothing is built.')): g.text((PAD,70+34*j),l,font=F(25),fill=INK)
    for i,(s,q) in enumerate(R):
        x=PAD+(i%2)*(Q+20); y=150+(i//2)*(Q+86); w=q['w']; no=[v['foot'] for v in q['W']].index(w['foot'])+1; g.text((x,y),f"Seed {s}: {w['t']:.1f} min, {q['tot']:.0f} m on foot",font=F(28,True),fill=INK); g.text((x,y+36),('The nearest way' if no==1 else f'The {("second","third","fourth","fifth")[no-2]} nearest way')+(', and a second lamp' if w['relay'] else ''),font=F(23),fill=INK); S.paste(small(q,s),(x,y+70))
    y=150+3*(Q+86)+4
    for i,(k,c,t) in enumerate((('ring',(255,250,235),'Mast with lamp'),('box',INK,'Crash'),('box2',SEEN_,'The lamp shows from here'),('dash',INK,'His way on foot'),('tri',HAND,'Other ways up by hand'),('line',LINE,'Cliff line, closed'),('bar',INK,'100 m'),('ring2',(255,250,235),'Small second lamp'))):
        x=PAD+(i%2)*(SZ//2); yy=y+44*(i//2)
        if k=='ring': g.ellipse((x+5,yy+4,x+33,yy+32),fill=c,outline=INK,width=5)
        elif k=='ring2': g.ellipse((x+10,yy+9,x+28,yy+27),fill=c,outline=INK,width=4)
        elif k=='box': g.rectangle((x+8,yy+7,x+30,yy+29),fill=c)
        elif k=='box2': g.rectangle((x,yy+4,x+38,yy+32),fill=c,outline=INK)
        elif k=='tri': g.polygon([(x+19,yy+5),(x+32,yy+30),(x+6,yy+30)],fill=c,outline=INK)
        elif k=='dash': g.line((x,yy+18,x+14,yy+18),fill=c,width=8); g.line((x+24,yy+18,x+38,yy+18),fill=c,width=8)
        else: g.line((x,yy+18,x+38,yy+18),fill=c,width=8)
        g.text((x+50,yy),t,font=F(24),fill=INK)
    S.save(f'{out}/mark1_maps.png'); print(S.size)
def view(q,night,H_=300,ppd=771*np.pi/180):   # what the screen shows from the crash, true size: one pixel here is one pixel on a 1080 line screen
    import far1; far1.NA=1440*4; w=q['w']; a=q['cr']; y0,t,h,u,an=far1.rays(q,a); NA=far1.NA; v=w['p']-a; r=np.hypot(*v); mid=np.degrees(np.arctan2(*v))%360; run=np.maximum.accumulate(an,1); e0=np.degrees(np.arctan2(w['top']-y0,r)); lo=e0-12; Y=lambda e:H_-1-(e-lo)*ppd; d=q['d']; R=far1.R
    FC=np.array((214,217,220.)) if not night else np.array((20,23,29.)); im=np.tile(FC,(H_,SZ,1)); f=(lambda x,y:1-float(fog(x,y))) if not night else (lambda x,y:float(np.exp(-(x/23.)**2)))   # night: 90% gone at 35 m, 99% at 45-50 m, as the game's log has it
    for x in range(SZ):
        i=int(round(((mid+(x-SZ/2)/ppd)%360)/360*NA))%NA; y=H_
        for k in range(len(R)):
            if k and an[i,k]<=run[i,k-1]: continue
            y1=int(max(0,Y(an[i,k])))
            if y1<y:
                wall=.02<u[i,k]<.98 or (k and u[i,k]>=.98 and u[i,k-1]<.5); c=np.array((70,72,78.) if wall else (176,180,186.))*(.35 if night else 1); z=f(R[k],h[i,k]-d['h0']); im[y1:y,x]=FC*(1-z)+c*z; y=y1
    M_=Image.fromarray(im.clip(0,255).astype('u1')); e=lambda m:np.degrees(np.arctan2(w['top']+m-y0,r)); yt=Y(e(10)); yb=Y(e(w['need'])); xc=SZ//2
    if not night:
        z=1-float(fog(r,w['top']+5-d['h0'])); c=tuple(int(v) for v in FC*(1-z)+72*z); G=ImageDraw.Draw(M_); G.rectangle((xc-1,yt,xc,yb),fill=c); pw=3*771/r; G.rectangle((xc,yt+4*771/r*.25,xc+pw,min(yb,yt+4*771/r*1.25)),fill=c)
    else:
        A=np.array(M_).astype(float); yy,xx=np.mgrid[0:H_,0:SZ]; rr=np.hypot(xx-xc,yy-yt); rad=.06*771/2; g=.9*np.clip(1-rr/rad,0,1)[...,None]**1.6; A=A*(1-g)+np.array(LAMP)*g; M_=Image.fromarray(A.clip(0,255).astype('u1'))
    return M_
def views(R,out):
    H_=300; S=Image.new('RGB',(SZ+2*PAD,150+4*(H_+66)+10),BG); g=ImageDraw.Draw(S); g.text((PAD,12),'The mast from the crash, true size',font=F(44,True),fill=INK)
    for j,l in enumerate(('One pixel here is one pixel on a 1080 line screen. The mast stands in the middle.','Calculated from the land and the game\'s fog. Not the game, no rock pieces.')): g.text((PAD,70+34*j),l,font=F(25),fill=INK)
    y=150
    for s,q in R:
        for n in(False,True):
            r=q['w']['r']; g.text((PAD,y),f"Seed {s}, {'night' if n else 'day'}, {r:.0f} m away"+('' if n else f": 10 m is {7712/r:.0f} pixels high"),font=F(28,True),fill=INK); S.paste(view(q,n,H_),(PAD,y+44)); y+=H_+66
    S.save(f'{out}/mark1_views.png'); print(S.size)
if __name__=='__main__':
    R=[]
    for s in _m[3:]: q=load(_m[1],s); tellm(q,s); q['tot']=onway(q,q['w'],10)[4]; R.append((s,q))
    maps6(R,_m[2]); views([v for v in R if v[0] in '12'],_m[2])
