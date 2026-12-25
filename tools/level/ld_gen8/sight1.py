# LD-SIGHT-1: what a man sees from the start and from the mouth of the high pocket. Clear day; the count by distance stands in for fog.
# LDGEN2_DATA=<lands> python sight1.py <biome cache> <out.json> <seeds...>   also writes <biome cache>/v<seed>.npz (seen from start, from mouth)
import sys,json; _s1=sys.argv; from open_count import *
BOWL=[(760,330,180),(470,560,210),(150,690,200),(20,1050,180)]   # the pocket's floor in the massif's own frame, half widths
NEARBY=(1000,2000,3000,99999); LOOK=2.   # m; ha of a patch that must be in view to count as seen
def frame(d):
    C=d['n']*d['cell']/2; p=d['S']['peak']; a=np.arctan2(p[1]-C,p[0]-C); ca,sa=np.cos(a),np.sin(a); sh=d['L'].shape; dx=d['X'].reshape(sh)-C-1700*ca; dz=d['Z'].reshape(sh)-C-1700*sa; return dx*sa-dz*ca,-(dx*ca+dz*sa)
def floor(u,w):
    m=np.zeros(u.shape,bool)
    for (a0,b0,r0),(a1,b1,r1) in zip(BOWL,BOWL[1:]): q=np.clip(((u-a0)*(a1-a0)+(w-b0)*(b1-b0))/((a1-a0)**2+(b1-b0)**2),0,1); m|=np.hypot(u-a0-q*(a1-a0),w-b0-q*(b1-b0))<=r0+q*(r1-r0)
    return m
def one(F,s):
    d=field('n',s); L=d['L']; sh=L.shape; c=d['cell']; ha=c*c/1e4; o=json.load(open(f'{F}/b{s}.json')); z=np.load(f'{F}/b{s}.npz'); B,Q=z['B'],z['Q']; u,w=frame(d); m=floor(u,w)&L
    g=np.where(m&(d['k']==1),np.hypot(u-20,w-1050),9e9); mouth=np.unravel_index(g.argmin(),sh); r=dict(seed=s,mouth_at=[int(v) for v in mouth],mouth_walk=round(float(d['t'][mouth])),mouth_up=round(float(d['up'][mouth]))); V=[]
    hi=L&(d['up']>=286); flat=hi&(d['sl']<=15); p=d['S']['peak']
    for name,i in(('start',d['i']),('mouth',mouth)):
        x,y=(i[1]+.5)*c,(i[0]+.5)*c; v=seen(d['e'],(x,y,float(d['H'][i])+1.7))[0].reshape(sh)&L; V.append(v); D=np.hypot(d['X'].reshape(sh)-x,d['Z'].reshape(sh)-y); q=dict(land=round(float(v.sum()/L.sum()*100),1),high=round(float((v&hi).sum()/hi.sum()*100),1),high_flat=round(float((v&flat).sum()/flat.sum()*100),1),pocket=round(float((v&m).sum()/m.sum()*100)),tower=bool(v[max(0,int(p[1]/c)-2):int(p[1]/c)+3,max(0,int(p[0]/c)-2):int(p[0]/c)+3].any()),tier=[round(float((v&(B//10==t)).sum()/max(1,(B//10==t).sum())*100),1) for t in(1,2,3,4)],boss={},kinds={})
        for R in NEARBY: q['kinds'][R]=[int(b) for b in np.unique(B[B>0]) if (v&(B==b)&(D<=R)).sum()*ha>=LOOK]
        for t,b in o['boss'].items():
            h=tuple(b['heart']); a=Q==Q[h]; q['boss'][t]=dict(ha=round(float((v&a).sum()*ha),1),share=round(float((v&a).sum()/a.sum()*100)),heart=bool(v[h]),far=round(float(D[h])))
        r[name]=q
    r['both_kinds']=sorted(set(r['start']['kinds'][99999])|set(r['mouth']['kinds'][99999])); np.savez_compressed(f'{F}/v{s}.npz',a=V[0],b=V[1]); return r
if __name__=='__main__':
    O=[]
    for s in _s1[3:]: O.append(one(_s1[1],int(s))); print(json.dumps(O[-1]),flush=True)
    json.dump(O,open(_s1[2],'w'),indent=1)
