# LD-MAP8-1: a ramp in the shape nature makes one: a rubble fan below a drop. Only adds ground, never cuts.
# python fan.py <name> <seeds...>  -> sled land before and after
from ramps import *
TOP,TOE=15.,8.          # slope at the top and at the toe, degrees
def noise(seed,X,Z,L):  # smooth value noise -1..1, bends of size L
    ix,iz=np.floor(X/L).astype(int),np.floor(Z/L).astype(int); fx,fz=X/L-ix,Z/L-iz; fx,fz=fx*fx*(3-2*fx),fz*fz*(3-2*fz)
    def r(a,b): v=np.sin((a*127.1+b*311.7+seed*74.7)%6283.185)*43758.5453; return (v-np.floor(v))*2-1
    return (r(ix,iz)*(1-fx)+r(ix+1,iz)*fx)*(1-fz)+(r(ix,iz+1)*(1-fx)+r(ix+1,iz+1)*fx)*fz
def length(rise):       # how far a fan of this height runs out
    return rise/((np.tan(np.radians(TOP))+np.tan(np.radians(TOE)))/2)
def fan(X,Z,top,rise,seed=1):
    x,z,h=top; r=np.hypot(X-x,Z-z); an=np.arctan2(Z-z,X-x); Ln=length(rise); a,b=np.tan(np.radians(TOP)),np.tan(np.radians(TOE))
    lobe=1+.16*(noise(seed+5,np.cos(an)*2.2+9,np.sin(an)*2.2+9,1.)+.5*noise(seed+6,np.cos(an)*5+9,np.sin(an)*5+9,1.))   # it runs out further on some sides
    q=np.minimum(r/lobe,Ln*1.6); y=h-(a*q-(a-b)*q*q/(2*Ln)); return y-np.maximum(r/lobe-Ln*1.6,0)*.6
def build(d,r,seed=1):
    # every steep stretch on the way gets its own fan, top at the upper end; returns the added metres
    N,c=d['N'],d['cell']; H=d['H'].copy(); q=r['path']; bad=np.where(d['sl'].ravel()[q]>16)[0]; runs=np.split(bad,np.where(np.diff(bad)>5)[0]+1); tops=[]
    for b in runs:
        i,j=max(0,b[0]-1),min(len(q)-1,b[-1]+1); hs=H.ravel()[q[i:j+1]]; up,lo=(q[i],q[j]) if hs[0]>hs[-1] else (q[j],q[i]); rise=H.flat[up]-H.flat[lo]
        if rise<1: up=q[i:j+1][hs.argmax()]; rise=np.ptp(hs)
        t=(d['X'].flat[up],d['Z'].flat[up],H.flat[up]); near=np.hypot(d['X']-t[0],d['Z']-t[1])<length(rise)*1.6
        F=np.where(near,fan(d['X'],d['Z'],t,rise,seed),-1e9); k=2.; H=np.where(F>H-k*3,np.maximum(H,F)+np.maximum(k-np.abs(F-H),0)**2/(4*k),H); tops.append((*t,rise))
    return H,tops
def buries(d,H,H0):    # it may run into a lake (up to a quarter of it), never over a main river
    up=H-H0>.5
    if (up&(d['A']>=8e6)&(d['W']<=.4)).any(): return True
    lab,n=label(d['W']>.4); dry=up&(H>d['ice'])&(lab>0); a=np.bincount(lab[dry],minlength=n+1); b=np.bincount(lab.ravel(),minlength=n+1); return bool((a[1:]>.25*b[1:]).any())
if __name__=='__main__':
    for s in sys.argv[2:]:
        d=load8(sys.argv[1],s); L=d['E8']>400; H0=d['H'].copy(); o,big,z=ramps(d); a0=big.sum()/L.sum()*100; n=0; fails=0; log=[]; tried=set()
        while n<6:
            c2=[r for r in o if r['steep']<=70 and (int(r['b'])) not in tried]
            if not c2: break
            r=max(c2,key=lambda r:r['ha']/(r['steep']+20)); tried.add(int(r['b'])); keep=d['H']; H,tops=build(d,r,int(s)*10+n); 
            if buries(d,H,keep): fails+=1; continue                       # it would bury a lake or the main river
            d['H']=H; slope(d); was=big.sum(); o2,b2,_=ramps(d)
            if b2.sum()-was<r['ha']*1e4/d['cell']**2*.5: d['H']=keep; slope(d); fails+=1; continue
            o,big=o2,b2; n+=1; log.append(f'{r["ha"]:.0f} ha for {len(tops)} fan(s) {"/".join("%.0f"%t[3] for t in tops)} m high')
        add=d['H']-H0; print(f'== {s}: sled land {a0:.0f}% -> {big.sum()/L.sum()*100:.0f}% with {n} ramps ({fails} refused); ground raised {(add>.3).sum()*d["cell"]**2/1e4:.1f} ha, most {add.max():.0f} m |',' | '.join(log))
