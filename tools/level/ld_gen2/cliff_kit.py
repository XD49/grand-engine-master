# LD-CLIFF-2: does the cliff line fit Art's kit (8 m pieces, three rows = 24 m, 45 degree corners, level joins)? python cliff_kit.py
import cliff; from cliff import *; import contourpy
from scipy.ndimage import map_coordinates,gaussian_filter
W0=cliff.wander
def trace(d,rel,up):   # the line as points each 8 m, the longest piece of the edge; n = the way up
    c=d['cell']; L=sorted(contourpy.contour_generator(z=rel).lines(0.),key=lambda q:-np.hypot(*np.diff(q,axis=0).T).sum()); tot=[np.hypot(*np.diff(q,axis=0).T).sum()*c for q in L]
    out=[]
    for q in L:
        s=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]*c
        if s[-1]<400: continue
        t=np.arange(0,s[-1],8.); out.append(np.c_[np.interp(t,s,q[:,0]),np.interp(t,s,q[:,1])])
    return out,sum(tot)
def at(a,p): return map_coordinates(a,[p[:,1],p[:,0]],order=1,mode='nearest')
def fit(d,rel,up,lift=LIFT):
    c=d['cell']; ps,tot=trace(d,rel,up); gz,gx=np.gradient(gaussian_filter(rel,1)); r=dict(step=[],turn=[],high=[],runs=[],foot=[],back=[],dn=[],n=0)
    for p in ps:
        n=np.c_[at(gx,p),at(gz,p)]; n/=np.hypot(*n.T)[:,None]+1e-9
        f=at(d['H'],p-n*4/c); tp=at(d['H'],p+n*8/c)+lift
        r['step']+=list(np.abs(np.diff(f))); t=np.diff(p,axis=0); a=np.degrees(np.arctan2(t[:,1],t[:,0])); r['turn']+=list(np.abs((a[3:]-a[:-3]+180)%360-180)); r['high']+=list(tp-f)
        r['foot']+=list(np.degrees(np.arctan((f-at(d['H'],p-n*14/c))/10))); r['back']+=list(np.degrees(np.arctan((at(d['H'],p+n*28/c)-at(d['H'],p+n*8/c))/20)))
        i=0
        while i<len(f):   # a level run: the foot may rise at most 2 m over the lowest point, else bare hands reach the first ledge (5.6 - 3.2 - snow)
            k=i+1
            while k<len(f) and np.ptp(f[i:k+1])<=2: k+=1
            r['runs'].append((k-i)*8); i=k
        r['n']+=len(p)
    return {k:np.array(v) for k,v in r.items()},tot
if __name__=='__main__':
    for s in(1,2,3):
        d=prep(s)
        for w in(1.,.5,.25,0.):
            cliff.wander=lambda s,x,z:W0(s,x,z)*w; h,up,home,rel=line(d); r,tot=fit(d,rel,up); hi=r['high']; ru=r['runs']; near=d['D'][home&binary_dilation(up)].min()
            print(f"seed {s} wander x{w}: {tot/1000:.1f} km, {r['n']} columns, nearest {near:.0f} m; foot drops over 0.5 m in 8 m on {(r['step']>.5).mean()*100:.0f}%, med {np.median(r['step']):.2f}; level runs {len(ru)}, med {np.median(ru):.0f} m; turn in 24 m med {np.median(r['turn']):.0f}, over 45 on {(r['turn']>45).mean()*100:.0f}%; height p5/50/95 {np.percentile(hi,[5,50,95]).round()}, 20-26 m on {((hi>20)&(hi<=26)).mean()*100:.0f}%; foot slope med {np.median(r['foot']):.0f}, <=15 on {(r['foot']<=15).mean()*100:.0f}%; back slope med {np.median(r['back']):.0f}")
