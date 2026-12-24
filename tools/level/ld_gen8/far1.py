# LD-FAR-1: what he sees of the cliff line from the crash and from first coal, by day. After cliff8.py. LDGEN2_DATA=<dump folder> python far1.py <name> <outdir> <seeds...>
import sys; _f=sys.argv; sys.argv=[_f[0],'','']
import first8; from first8 import *; import cliff8 as K8
sys.argv=_f; FC=np.array((214,217,220.)); WALL=np.array((70,72,78.)); SNOWC=np.array((176,180,186.)); FAINT=.096   # a big shape still shows: about 7 grey steps of 255 between wall and fog (Art measured 22.7 where 31% comes through)
# Art's hand way is 6 steps paler than the wall at 150 m, where 31% comes through (exp(-.0077*150) in render7.py; the game's rule gives the same 31% half way up the wall). At 20% it is about 4 steps
R=np.r_[np.arange(6,300,3),np.arange(300,900,6),np.arange(900,3000,20)].astype(float); NA=1440
def rays(q,a,eye=1.7):
    d=q['d']; dd=dict(d); dd['R_']=q['H']; y0=hat(dd,[a[0]],[a[1]],'R_')[0]+eye; t=np.arange(NA)*2*np.pi/NA; x=a[0]+np.sin(t)[:,None]*R; z=a[1]+np.cos(t)[:,None]*R
    h=hat(dd,x.ravel(),z.ravel(),'R_').reshape(x.shape); dd['U_']=(d['up']|d['pock']).astype(float); u=hat(dd,x.ravel(),z.ravel(),'U_').reshape(x.shape); return y0,t,h,u,np.degrees(np.arctan2(h-y0,R))
def line_seen(q,a):
    d=q['d']; y0,t,h,u,an=rays(q,a); run=np.maximum.accumulate(an,1); out=[]
    for i in range(NA):
        k=np.where((u[i,1:]>=.5)&(u[i,:-1]<.5))[0]
        if not len(k): continue
        k=k[0]+1; e=min(k+max(2,int(12/(R[k]-R[k-1]))),len(R)-1); j=k+an[i,k:e+1].argmax(); before=run[i,k-3] if k>=3 else -90; crest=an[i,j]
        if crest<=before+.2: continue
        beh=an[i,j+1:].max() if j+1<len(R) else -90; hh=h[i,j]-d['h0']; out.append((np.degrees(t[i]),R[k],crest,crest-before,beh-crest,1-float(fog(R[k],hh-3))))
    return np.array(out),(y0,t,h,u,an)
def notch(q,a,y0,z,x,n):   # a hand way at this place of the line, its notch cut 2 m into the top
    d=q['d']; p=np.array((d['X'][z,x],d['Z'][z,x]))+n*5; v=p-a; r=np.hypot(*v); w=v/r; face=np.degrees(np.arccos(np.clip(w@n,-1,1))); H1=dict(d); H1['R_']=q['H']; g=lambda s:hat(H1,a[0]+w[0]*s,a[1]+w[1]*s,'R_')
    top=d['H'][z,x]+TALL-2; an=np.degrees(np.arctan2(top-y0,r)); s=R[R<r-14]; ok=(np.degrees(np.arctan2(g(s)-y0,s)).max() if len(s) else -90)<an-.2; s=R[R>r+14]; b=np.degrees(np.arctan2(g(s)-y0,s)); i=b.argmax(); return dict(r=r,face=face,ok=bool(ok),sky=b[i]-an,at=s[i]-r,az=np.degrees(np.arctan2(*w))%360,an=an,see=1-float(fog(r,top-12-d['h0'])))
def tellf(q,s):
    d=q['d']; res={}; K8.BARE0=100.; import copy; d2=dict(d); d2['tfoot']=q['T0']; K8.ways(d2,q['A']['g'],d['laid5']); cand=d2['cand']; K8.BARE0=250.
    print(f"== seed {s}; {len(cand[0])} places of the line fit a hand way, any distance over 100 m")
    for nm in('Crash','Coal'):
        a=q['xy'](q['P'][nm]); L,ry=line_seen(q,a); y0=ry[0]; vis=L[:,5]>=FAINT; sk=L[:,4]<=.3; f=360/NA
        print(f"  {nm}: line's top not hidden in {len(L)*f:.0f} of 360 deg, clear enough to see {vis.sum()*f:.0f}, nearest {L[:,1].min():.0f} m, typical {np.median(L[vis,1]):.0f}, farthest seen {L[vis,1].max():.0f} m; height in view typical {np.median(L[vis,2]):.0f} deg; on the skyline {(vis&sk).sum()*f:.0f} deg; land behind stands higher by typical {np.median(L[vis,4]):.0f} deg; came through at nearest {L[L[:,1].argmin(),5]*100:.0f}%")
        W=[dict(notch(q,a,y0,k[0],k[1],np.array(k[4:6])),i=i) for i,k in enumerate(q['A']['b'])]; C=[dict(notch(q,a,y0,*p,n),D=float(d['D'][tuple(p)])) for p,n in zip(*cand)]
        g=lambda w:w['ok'] and w['face']<=50 and w['see']>=FAINT
        for w in sorted(W,key=lambda w:w['r'])[:6]: print(f"     way {w['r']:.0f} m: {'open' if w['ok'] else 'hidden'}, turned {w['face']:.0f} deg, through fog {w['see']*100:.0f}%, land behind {w['sky']:+.1f} deg over the notch, {w['at']:.0f} m behind {'SEEN' if g(w) else ''}{' SKYLINE' if g(w) and w['sky']<=0 else ''}")
        S=[c for c in C if g(c)]; T=[c for c in S if c['sky']<=0]; print(f"     of {len(C)} fitting places: seen {len(S)}, on the skyline {len(T)}; of those over 250 m from the crash: seen {sum(c['D']>250 for c in S)}, skyline {sum(c['D']>250 for c in T)}; nearest skyline ones {sorted([round(c['r']) for c in T])[:5]}; least land over the notch {min([c['sky'] for c in S],default=99):.1f} deg",flush=True)
        near=[]   # the same from 8 spots 50 m around, in case he stands a little aside
        for b in np.arange(8)*np.pi/4:
            a1=a+50*np.array((np.sin(b),np.cos(b))); ix=int(a1[1]/d['cell']),int(a1[0]/d['cell'])
            if d['up'][ix]: continue
            h1=dict(d); h1['R_']=q['H']; y1=hat(h1,[a1[0]],[a1[1]],'R_')[0]+1.7; C1=[notch(q,a1,y1,*p,n) for p,n in zip(*cand)]; S1=[c for c in C1 if g(c)]; near.append((len(S1),sum(c['sky']<=0 for c in S1),sorted(round(c['r']) for c in S1 if c['sky']<=0)[:3]))
        bands=[(L[:,5]>=v).sum()*f for v in(.31,.2,.096)]; print(f"     degrees of cliff with 31 / 20 / 10% or more coming through: {[round(b) for b in bands]}; nearest top {np.round(L[L[:,1].argmin(),1:5],1)}"); print(f"     from {len(near)} spots 50 m around: seen, skyline, distances {near}; metres the notch would have to be deeper, best places seen: {sorted(round(np.tan(np.radians(c['sky']))*c['r'],1) for c in S)[:4]}",flush=True)
        res[nm]=(a,L,ry,W,g)
    return res
def strip(q,res,mid):   # 180 degrees of view, true shape: 5.78 px a degree; up to 40 degrees high
    a,L,(y0,t,h,u,an),W,g=res; w,H_=SZ,300; ppd=w/180; lo=-6.; az=(mid-90+np.arange(w)/ppd)%360; im=np.tile(FC,(H_,w,1)); Y=lambda e:H_-1-(e-lo)*ppd; d=q['d']; run=np.maximum.accumulate(an,1)
    for x in range(w):
        i=int(round(az[x]/360*NA))%NA; y=H_
        for k in range(len(R)):
            e=an[i,k]
            if k and e<=run[i,k-1]: continue
            y1=int(max(0,Y(e)))
            if y1<y:
                wall=.02<u[i,k]<.98 or (k and u[i,k]>=.98 and u[i,k-1]<.5); c=WALL if wall else SNOWC; see=1-float(fog(R[k],h[i,k]-d['h0'])); im[y1:y,x]=FC*(1-see)+c*see; y=y1
    M_=Image.fromarray(im.clip(0,255).astype('u1')); G=ImageDraw.Draw(M_)
    for r in L:
        x=(r[0]-(mid-90))%360*ppd
        if x<w and r[5]>=FAINT: G.ellipse((x-2,Y(r[2])-2,x+2,Y(r[2])+2),fill=LINE)
    last=[]
    for v in sorted(W,key=lambda v:v['r']):
        x=(v['az']-(mid-90))%360*ppd
        if x<w and g(v):
            y=Y(v['an']); G.polygon([(x,y-2),(x+11,y-24),(x-11,y-24)],fill=HAND,outline=(255,255,255)); s=f"{v['r']:.0f} m"; tw=G.textlength(s,font=F(22,True)); X0=min(max(4,x-tw/2),w-tw-4); y0_=y-54
            while any(abs(X0-p)<max(tw,b)+8 and abs(y0_-o)<26 for p,o,b in last): y0_-=28
            G.text((X0,y0_),s,font=F(22,True),fill=INK); last.append((X0,y0_,tw))
    e=q['eye'][0]; b=np.degrees(np.arctan2(*(e-a)))%360; x=(b-(mid-90))%360*ppd
    if x<w: s='Watcher this way'; tw=G.textlength(s,font=F(22,True)); X0=min(max(4,x-tw/2),w-tw-4); G.text((X0,6),s,font=F(22,True),fill=INK); G.line((x,34,x,58),fill=INK,width=4)
    for k in range(0,181,30): G.line((k*ppd,H_-8,k*ppd,H_),fill=INK,width=2)
    return M_
def drawf(q,res,s,out):
    blocks=[]; W=SZ+2*PAD
    for nm,cap in(('Crash','From the crash'),('Coal','From first coal')):
        r=res[nm]; b=np.degrees(np.arctan2(*(q['eye'][0]-r[0])))%360
        for m,c2 in((b,'towards the Watcher'),(b+180,'the other way')): blocks.append((strip(q,r,m%360),f'{cap}, {c2}'))
    leg=[('line',LINE,'Top of the cliff line, where he can see it'),('tri',HAND,'Way up by hand in open sight, but too faint to pick out')]
    H=196+4*(300+58)+2*42+20; S=Image.new('RGB',(W,H),BG); g=ImageDraw.Draw(S); g.text((PAD,12),f'What he sees of the cliff, seed {s}',font=F(44,True),fill=INK)
    for i,l in enumerate(('By day, eyes 1.7 m up. Each strip is half a turn; one tick is 30 degrees.','Calculated from the land and the game\'s own fog. Not the game, no rock pieces.')): assert g.textlength(l,font=F(25))<SZ,l; g.text((PAD,70+34*i),l,font=F(25),fill=INK)
    y=150
    for im,c in blocks: g.text((PAD,y),c,font=F(30,True),fill=INK); S.paste(im,(PAD,y+46)); y+=358
    for k,c,t in leg:
        if k=='line': g.line((PAD,y+20,PAD+38,y+20),fill=c,width=8)
        else: g.polygon([(PAD+19,y+32),(PAD+32,y+7),(PAD+6,y+7)],fill=c,outline=INK)
        g.text((PAD+50,y+2),t,font=F(24),fill=INK); y+=42
    S.save(f'{out}/far1_seed{s}.png'); print(S.size)
if __name__=='__main__':
    for s in _f[3:]:
        q=plan8(_f[1],s); d=q['d']; K8.laid(d,'closed',None); d['laid5']=d['laid']['closed']['five']; r=tellf(q,s); drawf(q,r,s,_f[2])
