# LD-CRASH-4: where the first sleeper and the first scout can sit round the crash, by rules, on the generator's land
from routes import *
def edge(d,x,z): W=d['N']*d['cell']; return min(x,z,W-x,W-z)
def sleeper(d,lo=300,hi=420,verbose=False):
    N,c,H,sl,v=d['N'],d['cell'],d['H'],d['sl'],d['v']; X,Z,D=d['X'],d['Z'],d['D']
    r=2; yy,xx=np.mgrid[-r:r+1,-r:r+1]; f=xx**2+yy**2<=r*r+.5; rng=maximum_filter(H,footprint=f)-minimum_filter(H,footprint=f)
    d['tw'],d['pw']=dijkstra(graph(d,walkw(d,0)),indices=d['i0'],return_predecessors=True); tw=d['tw'].reshape(N,N)/60
    wet=edt(d['W']<=0)*c; river=edt(d['A']<1.5e6)*c; out=[]
    for z,x in np.argwhere((D>=lo)&(D<=hi)&(rng<=5)&v&np.isfinite(tw)&(wet>25)&(river>20)):
        if edge(d,X[z,x],Z[z,x])<200: continue
        dz,dx=Z-Z[z,x],X-X[z,x]; q=np.hypot(dx,dz); wall=(sl>37)&(q<70)&(q>10); a=np.degrees(np.arctan2(dx[wall],dz[wall]))
        ws=len(set((a//30).astype(int))) if wall.any() else 0            # how many of 12 sides have a steep face
        k=(~v)&(q<150); hid=q[k].min() if k.any() else 999
        op=0
        for t in np.arange(24)*np.pi/12:
            n=np.arange(1,7); zz,xi=(z+n*np.cos(t)).round().astype(int),(x+n*np.sin(t)).round().astype(int); op+=(sl[zz,xi]<=35).all()
        up=H[z,x]-d['h0']; out.append(dict(x=X[z,x],z=Z[z,x],D=D[z,x],up=up,hid=hid,ws=ws,op=op,flat=rng[z,x],min=tw[z,x],i=z*N+x))
    def score(s): return -abs(s['hid']-45)/12-abs(min(s['up'],25)-25)/12-abs(s['ws']-4)*.5-abs(s['op']-12)*.15-s['flat']*.25
    out.sort(key=score,reverse=True); return out
if __name__=='__main__':
    for s in(1,2,3):
        d=prep(s)
        for lo,hi in((130,220),(300,420),(600,800)):
            o=sleeper(d,lo,hi); print('seed',s,lo,hi,'places',len(o),'| within 60 m of a hidden spot',sum(q['hid']<=60 for q in o)); p=[]
            for q in o:
                if all(np.hypot(q['x']-w['x'],q['z']-w['z'])>120 for w in p): p.append(q)
                if len(p)==3: break
            for q in p: print('   ',{k:round(float(t),1) for k,t in q.items()}, 'bearing %d, Watcher bearing %d'%(np.degrees(np.arctan2(q['x']-d['start'][0],q['z']-d['start'][1]))%360,np.degrees(np.arctan2(d['E'][0]-d['start'][0],d['E'][1]-d['start'][1]))%360))
