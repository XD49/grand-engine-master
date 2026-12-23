# LD-CRASH-4 pages: python crash4.py <outdir>. Sleeper, first scout, second scout, way home, round the crash. Uses sites.py + maps.py
from sites import *; import maps as M_; from maps import *
def dry(d,k):      # walk without crossing lake ice
    f=walkw(d,k); W=d['W'].ravel()
    def g(p,q,L): w=f(p,q,L); w[(W[p]>.4)|(W[q]>.4)]=np.inf; return w
    return g
def rs(x,z,st=5.):
    t=np.r_[0,np.cumsum(np.hypot(np.diff(x),np.diff(z)))]; q=np.arange(0,t[-1],st); return np.interp(q,t,x),np.interp(q,t,z)
WALK=1.9; DARK=(176,150,60); SC=(150,60,90)
def pick(d):
    o=[q for q in sleeper(d,300,420) if 30<=q['hid']<=57 and q['up']<=40]; return sorted(o,key=lambda q:-min(q['ws'],3)*1.2+abs(q['hid']-45)/12+q['flat']*.25+abs(q['up']-25)/15)[0]
def L_(d,p): X,Z=d['X'].ravel(),d['Z'].ravel(); return np.hypot(np.diff(X[p]),np.diff(Z[p])).sum()
def plan(d):
    N,c=d['N'],d['cell']; X,Z=d['X'],d['Z']; q=pick(d); v=d['v']; d['tw'],d['pw']=dijkstra(graph(d,dry(d,0)),indices=d['i0'],return_predecessors=True); s=np.array(d['start']); S=np.array((q['x'],q['z'])); P=path(d['pw'],q['i']); xs,zs=X.ravel(),Z.ravel()
    k=np.hypot(X-S[0],Z-S[1]); k=np.where(~v&np.isfinite(d['tw'].reshape(N,N)),k,1e9); h=k.argmin(); hide=(xs[h],zs[h],k.min())
    _,pr=dijkstra(graph(d,dry(d,6)),indices=d['i0'],return_predecessors=True); home=path(pr,q['i'])[::-1]
    dd=d['D'].ravel()[P]; ok=np.where(dd>=235)[0]; c0=P[ok[0]]; cx=np.array((xs[c0],zs[c0]))
    # the scout's line: two ends about 110 m from the crossing, across his path, at least 210 m from the crash, joined on ground it can walk
    u=(S-s)/np.hypot(*(S-s)); n=np.array((-u[1],u[0])); sl=np.where(d['sl']>32,1e9,0); ends=[]
    for sg in(1,-1):
        t=np.hypot(X-(cx+sg*110*n)[0],Z-(cx+sg*110*n)[1])+sl+np.where(d['D']<210,1e9,0)+np.where(np.hypot(X-S[0],Z-S[1])<100,1e9,0); ends.append(t.argmin())
    g=graph(d,lambda p,r,L:np.where((d['sl'].ravel()[p]>36)|(d['sl'].ravel()[r]>36)|(d['D'].ravel()[r]<205),np.inf,L)); _,pa=dijkstra(g,indices=c0,return_predecessors=True); line=np.r_[path(pa,ends[0])[::-1],path(pa,ends[1])[1:]]
    # the second scout: 280-380 m walk from the sleeper, over 210 m from every point of the first one's line and 400 m from the crash if it can
    ds,ps=dijkstra(graph(d,lambda p,r,L:np.where((d['sl'].ravel()[p]>36)|(d['sl'].ravel()[r]>36),np.inf,L)),indices=q['i'],return_predecessors=True); fl=np.min([np.hypot(xs-xs[j],zs-zs[j]) for j in line[::2]],0); W=N*c
    m=(ds>280)&(ds<380)&(fl>215)&(edt(d['W']<=0).ravel()*c>30)&(edt(d['A']<1.5e6).ravel()*c>20)&(xs>60)&(zs>60)&(xs<W-60)&(zs<W-60); e2=np.where(m,-d['D'].ravel(),1e9).argmin(); two=path(ps,e2)[::-1]
    return dict(q=q,out=P,home=home,hide=hide,cross=c0,line=line,two=two,S=S,d2=ds[e2],n2=m.sum(),ph=pstat(d,home[::-1]),po=pstat(d,P))
def draw(d,p,box):
    c=d['cell']; im=rgb(shade(d)*.55+.22); v=d['v']; mix(im,v,(205,208,212),.4); mix(im,~v,HID,.72); mix(im,d['sl']>42,CLIFF,.6); mix(im,d['W']>.4,ICE,1)
    a,b,e,f=int(box[1]/c),int(box[3]/c),int(box[0]/c),int(box[2]/c); m=M(d,up(im[a:b,e:f]),(e*c,a*c,f*c,b*c)); X,Z=d['X'].ravel(),d['Z'].ravel()
    for _,_,r in d['R']:
        k=r[:,2]>=1.5e6
        if k.sum()>1: m.line(r[k,0],r[k,1],ICE,8)
    return m,X,Z
def circ(m,x,z,r,col,w=4,dash=False):
    a=np.linspace(0,2*np.pi,121); m.line(x+r*np.cos(a),z+r*np.sin(a),col,w,dash)
def dot(m,x,z,col,r=15): a,b=m.p(x,z); m.g.ellipse((a-r,b-r,a+r,b+r),fill=col,outline=(255,255,255),width=4); m.keep(x,z,r+3)
def watch(m,x,z,L=95):
    e=np.array(m.d['E'][:2])-(x,z); e/=np.hypot(*e); return e
def big(d,p):
    s=d['start']; pts=np.array([s,p['S'],*[(d['X'].ravel()[i],d['Z'].ravel()[i]) for i in(*p['line'][[0,-1]],p['two'][0])]]); c0=(pts.min(0)+pts.max(0))/2; h=max((pts.max(0)-pts.min(0)).max()/2+130,430); W=d['N']*d['cell']; c0=np.clip(c0,h+5,W-h-5); m,X,Z=draw(d,p,(c0[0]-h,c0[1]-h,c0[0]+h,c0[1]+h))
    circ(m,*s,200,INK,4,True); circ(m,*s,70,INK,5); m.line(X[p['home']],Z[p['home']],(20,20,24),8); m.line(*rs(X[p['out']],Z[p['out']]),DARK,8,True); m.line(X[p['line']],Z[p['line']],SC,9); m.line(*rs(X[p['two']],Z[p['two']]),SC,7,True)
    dot(m,*s,INK,12); dot(m,*p['S'],(235,238,240),19); dot(m,X[p['line'][0]],Z[p['line'][0]],SC,11); dot(m,X[p['line'][-1]],Z[p['line'][-1]],SC,11); dot(m,X[p['two'][0]],Z[p['two'][0]],SC,15)
    m.tag(*s,'Crash'); m.tag(*p['S'],'First sleeper',26); i=p['line'][0]; m.tag(X[i],Z[i],'First scout'); i=p['two'][0]; m.tag(X[i],Z[i],'Second scout')
    e=watch(m,*s); x0,z0,x1,z1=m.b; # arrow to the Watcher at the picture's edge
    C=np.array(((x0+x1)/2,(z0+z1)/2)); E=np.array(d['E'][:2]); u=(E-C)/np.hypot(*(E-C)); t=(x1-x0)/2/max(abs(u))*.93; A,B=C+u*(t-70),C+u*t; pa,pb=m.p(*A),m.p(*B); m.g.line((*pa,*pb),fill=INK,width=8); w=np.array((u[0],-u[1])); n=np.array((-w[1],w[0])); m.g.polygon([tuple(np.array(pb)+w*18),tuple(np.array(pb)+n*18),tuple(np.array(pb)-n*18)],fill=INK); m.keep(*B,34); m.keep(*((A+B)/2),24); m.tag(*A,'To the Watcher')
    q=m.p(x0,z0); L=100/(x1-x0)*SZ; m.g.rectangle((20,SZ-58,40+L,SZ-14),fill=(250,250,250),outline=INK); m.g.line((30,SZ-24,30+L,SZ-24),fill=INK,width=6); m.g.text((34,SZ-58),'100 m',font=F(22,True),fill=INK)
    return m.im
def close(d,p):
    S=p['S']; m,X,Z=draw(d,p,(S[0]-125,S[1]-125,S[0]+125,S[1]+125)); circ(m,*S,57,INK,4,True)
    e=watch(m,*S); a0=np.arctan2(e[1],e[0]); a=np.linspace(a0-.7,a0+.7,40)
    for r in(40,55): m.line(S[0]+r*np.cos(a),S[1]+r*np.sin(a),SC,7)
    for t in(a0-.45,a0,a0+.45):
        A=S+80*np.array((np.cos(t),np.sin(t))); B=S+58*np.array((np.cos(t),np.sin(t))); pa,pb=np.array(m.p(*A)),np.array(m.p(*B)); w=(pb-pa)/np.hypot(*(pb-pa)); n=np.array((-w[1],w[0])); m.g.line((*pa,*pb),fill=SC,width=7); m.g.polygon([tuple(pb+w*16),tuple(pb+n*15),tuple(pb-n*15)],fill=SC)
    h=p['hide']; m.line([S[0],h[0]],[S[1],h[1]],(20,20,24),8); dot(m,*S,(235,238,240),24); dot(m,h[0],h[1],(20,20,24),14); m.tag(*S,'Sleeper + his fire',26,(-120,40)); m.tag(h[0],h[1],f'Out of its sight: {h[2]:.0f} m',26,(-330,-20)); A=S+84*e; m.keep(*(S+66*e),30); m.tag(*A,'First waves',26); return m.im
LEG=[('line',DARK,'x'),]
def run():
    P={}
    for s in(1,2,3):
        d=prep(s); p=plan(d); P[s]=(d,p); q=p['q']; X,Z=d['X'].ravel(),d['Z'].ravel(); c0=p['cross']; ln=p['line']
        print(f"seed {s}: sleeper ({q['x']:.0f},{q['z']:.0f}) = crash {q['x']-d['start'][0]:+.0f} E {q['z']-d['start'][1]:+.0f} N, {q['D']:.0f} m, {q['up']:+.0f} m, walk {L_(d,p['out']):.0f} m {L_(d,p['out'])/WALK/60:.1f} min, steep sides {q['ws']} of 12, open {q['op']}/24, hide {p['hide'][2]:.0f} m; home hidden way {p['ph'][0]:.0f} m, seen {p['ph'][2]:.0f}%, longest seen {p['ph'][3]:.0f} m (straight way {p['po'][2]:.0f}%, {p['po'][3]:.0f}); scout line {L_(d,ln):.0f} m, crossing {d['D'].ravel()[c0]:.0f} m from crash, {np.hypot(X[c0]-q['x'],Z[c0]-q['z']):.0f} from sleeper, nearest crash {d['D'].ravel()[ln].min():.0f}, ends E/N {[(round(X[i]-d['start'][0]),round(Z[i]-d['start'][1])) for i in ln[[0,-1]]]}, cover at crossing {d['dc'].ravel()[c0]:.0f} m; second {p['d2']:.0f} m walk = {p['d2']/WALK:.0f} s, from crash {d['D'].ravel()[p['two'][0]]:.0f}, choices {p['n2']}, E/N {X[p['two'][0]]-d['start'][0]:.0f},{Z[p['two'][0]]-d['start'][1]:.0f}")
    leg=[('dash',DARK,'His way out by day'),('line',(20,20,24),'Most hidden way home'),('line',SC,'First scout walks this line'),('dash',SC,'Second scout comes to the beat'),('box',(165,168,172),'The Watcher sees it'),('box',(75,80,88),'Hidden from the Watcher'),('box',(120,80,92),'Climb: over 42°'),('box',ICE,'Lakes, rivers, creeks')]
    d,p=P[1]; q=p['q']; o=M_.OUT
    sheet('First sleeper and first scout',[f"Seed 1, round the crash. The land is real data, 9.8 m a cell. North is up.",f"The sleeper is {q['D']:.0f} m from the crash. Rings: the crash field, and 200 m (a shot is heard)."],[(big(d,p),'1. Where they are',leg),(close(d,p),'2. The sleeper place, close up',[('dash',INK,'57 m: one sprint, ankle-deep'),('line',(20,20,24),'His run to cover'),('line',SC,'First waves, 40-55 m out'),('box',(75,80,88),'Hidden from the Watcher')])],f'{o}/crash4_seed1.png')
    sheet('The same rules on two more lands',['Same marks as on the seed 1 page. The script picked these places, not a person.','Seed 2 has the weakest place: see the page text.'],[(big(*P[s]),f"Seed {s}: sleeper {P[s][1]['q']['D']:.0f} m out, cover {P[s][1]['hide'][2]:.0f} m away",leg) for s in(2,3)],f'{o}/crash4_seeds2_3.png')
if __name__=="__main__": run()
