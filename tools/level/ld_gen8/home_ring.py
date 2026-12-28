# LD-REBUILD-4: home stays out of every daughter's patrol ring. Moves home to the nearest spot that keeps the start's own rules, and counts what that costs. The places and the land stay as they are. Counts only
# LDGEN2_DATA=<lands> python home_ring.py <biome cache> <out folder> <seeds...>
import sys,json; _h=sys.argv; sys.argv=['x','a','b']; from foundry import *
from scipy.ndimage import maximum_filter,minimum_filter,distance_transform_edt as EDT
RING=800; SEE=25; FLATR=60; FLATM=7.; LAKE=300; AWAY=1200   # m; the least % of the wall's top edge he must see (my own line); the start's own rules: ground within FLATR m climbs FLATM m at most (as on the 50 seeds today), ice within LAKE m; and never nearer to the gate than today's nearest home, m
def wallof(d,t):   # the wall's cells and the spot in front of the gate, as in gate50.py
    c=d['cell']; w,a,b,g,floor,al,o,tall=dam(d); o=o/np.hypot(*o); zz,xx=np.indices(t.shape); P=np.stack([(xx+.5)*c,(zz+.5)*c],-1); T=cKDTree(np.stack([a+(b-a)*q for q in np.linspace(0,1,200)])); near=np.hypot(P[...,0]-g[0],P[...,1]-g[1])<w+200; dw=np.full(t.shape,9e9); dw[near]=T.query(P[near])[0]; wall=(dw<=14)&d['L']
    f=np.argwhere(np.isfinite(t)&(dw>14)&near&(((P-g)@o)>0)); return np.argwhere(wall),tall,tuple(f[np.hypot((f[:,1]+.5)*c-(g+o*40)[0],(f[:,0]+.5)*c-(g+o*40)[1]).argmin()]),g
if __name__=='__main__':
    for s in map(int,_h[3:]):
        d=field('n',s); c=d['cell']; B=np.load(f'{_h[1]}/b{s}.npz')['B']; E=json.load(open(f'{_h[1]}/b{s}.json'))['eight']; at={int(r['b']):r['at'] for r in json.load(open(f'{_h[1]}/near{s}.json'))}; t=np.where(d['k']==1,d['t'],np.inf); W,tall,gate,g=wallof(d,t); zz,xx=np.indices(t.shape); H=d['H']; h0=tuple(int(v) for v in d['i'])
        y,x=np.ogrid[-6:7,-6:7]; F=np.hypot(y,x)*c<=FLATR; climb=maximum_filter(H,footprint=F)-minimum_filter(H,footprint=F); ice=EDT(~((d['icethick']>.4)&d['L']))*c; ring=np.min([np.hypot(zz-a[0],xx-a[1])*c for a in at.values()],0); off=np.hypot(zz-h0[0],xx-h0[1])*c; dg=np.hypot((xx+.5)*c-g[0],(zz+.5)*c-g[1])
        p=d['S']['peak']; TOP=(int(p[1]/c),int(p[0]/c)); look=lambda e: round(float(rays(d,e,W,tall).mean())*100)
        def tell(e):
            tt,_=walkfrom(d,e); ends={b:float(tt[tuple(a)]) for b,a in at.items()}; return dict(at=[int(v) for v in e],moved=round(float(off[e])),ring=round(float(ring[e])),sees=look(e),top=round(float(rays(d,e,np.array([TOP]),30).mean())*100),climb=round(float(climb[e]),1),ice=round(float(ice[e])),gate=round(float(tt[gate])),gate_straight=round(float(dg[e])),walks={b:round(v) if np.isfinite(v) else None for b,v in ends.items()},biome=int(B[e]))
        ok=np.isfinite(t)&(climb<=FLATM)&(d['icethick']<=.4)&(ice>=25)&(ice<=max(LAKE,ice[h0]))&(dg>=AWAY)&~np.isin(B,[*PLACES,50])&(B//10==1)&(ring>=RING); q=np.argwhere(ok); q=q[np.argsort(off[ok],kind='stable')]
        r=dict(now=tell(h0),spots=len(q)); r['ring_only']=tell(h0) if ring[h0]>=RING else tell(tuple(q[0])); n=0
        for e in ([h0] if ring[h0]>=RING else [])+[tuple(v) for v in q]:
            n+=1
            if look(e)>=SEE: r['ring_and_sight']=tell(e); break
        r['ring_and_top']=next((tell(e) for e in ([h0] if ring[h0]>=RING else [])+[tuple(v) for v in q] if rays(d,e,np.array([TOP]),30).all()),None)   # he sees the mountain's top, not the wall
        r['tried']=n; json.dump(r,open(f'{_h[2]}/h{s}.json','w')); f=lambda v:v and (v['moved'],'ring',v['ring'],'sees',v['sees'],'top',v['top'],'gate',v['gate'],'Cut',v['walks'][17],'climb',v['climb'],'ice',v['ice']); print(s,'NOW',f(r['now']),'| RING',f(r['ring_only']),'| BOTH',f(r.get('ring_and_sight')),n,len(q),flush=True)
