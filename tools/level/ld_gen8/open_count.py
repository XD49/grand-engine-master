# LD-GIANT-3: the open massif. LDGEN2_DATA=<folder> python open_count.py <out.json> <name:seed ...>
import sys,json; _o=sys.argv; import sizes; from sizes import *; from scipy.ndimage import label
TOWER=60   # height of the tower's light over the summit, m. A guess
def flats(d,lo=286,ha=5):   # flat pieces (15 degrees or less) over lo m, of ha hectares or more, nearest on foot first
    c=d['cell']; lab,n=label(d['L']&(d['sl']<=15)&(d['up']>=lo),np.ones((3,3))); z=np.bincount(lab.ravel())*c*c/1e4; z[0]=0; o=[]
    for j in np.flatnonzero(z>=ha): m=(lab==j)&(d['k']==1); t=np.where(m,d['t'],np.inf); i=np.unravel_index(t.argmin(),t.shape); o.append(dict(ha=round(float(z[j]),1),walk=round(float(t[i])) if m.any() else None,at=[int(v) for v in i],up=round(float(np.median(d['up'][lab==j])))))
    return sorted(o,key=lambda p:p['walk'] or 1e9)
def bowl(name,d):   # the middle of the large high pocket: the same spot of the form before (behind the crown) and after (in front of it)
    C=d['n']*d['cell']/2; p=d['S']['peak']; a=np.arctan2(p[1]-C,p[0]-C); ca,sa=np.cos(a),np.sin(a); u,w=470,(560 if name=='n' else -560*(1.5 if d['n']>1000 else 1)); x=C+1700*ca+u*sa-w*ca; z=C+1700*sa-u*ca-w*sa
    q=np.hypot(d['X'].reshape(d['L'].shape)-x,d['Z'].reshape(d['L'].shape)-z); m=(d['k']==1)&(q<150); 
    if not m.any(): return dict(walk=None,up=None,straight=None)
    q=np.where(m,q,9e9); i=np.unravel_index(q.argmin(),q.shape); s=float(d['D'][i]); return dict(walk=round(float(d['t'][i])),at=[int(v) for v in i],up=round(float(d['up'][i])),straight=round(s))
def light(d,h=TOWER):
    e=d['e']; c=d['cell']; p=e['S']['peak']; b=(p[0],p[1],float(d['H'].max())+h); return seen(e,b)[0].reshape(d['L'].shape)&d['L']
def one3(name,s):
    d=field(name,s); L=d['L']; T=L.sum(); A=d['cell']**2/1e6; k=tier_of(d); f=flats(d); v=light(d); dark=L&~v; D=d['D']; far=lambda a,b,m:round(float((m&(D>=a)&(D<b)).sum()/max(1,(L&(D>=a)&(D<b)).sum())*100)); lab,n=label(dark); z=np.bincount(lab.ravel())*A; z[0]=0; big=[]
    an=lambda i:np.degrees(np.arctan2(d['X'].reshape(L.shape)[i]-d['e']['S']['peak'][0],d['Z'].reshape(L.shape)[i]-d['e']['S']['peak'][1]))%360
    for j in np.argsort(-z)[:4]: big.append(round(float(z[j]),1))
    bas=[p for p in f if p['ha']>=15]
    o=dict(name=name,seed=s,land=round(float(T*A),1),tier=[round(float((k==q).sum()*A),1) for q in range(1,5)],over286=round(float((L&(d['up']>=286)).sum()/T*100),1),top=round(float(d['up'][L].max())),top_far=round(float(np.hypot(d['S']['peak'][0]-d['st'][0],d['S']['peak'][1]-d['st'][1]))),bowl=bowl(name,d),first=f[0] if f else None,first15=bas[0] if bas else None,flats=f[:6],pocket=max(f,key=lambda p:p['ha']) if f else None,flat286=round(float((L&(d['sl']<=15)&(d['up']>=286)).sum()*A*100)),light=round(float(v.sum()/T*100)),light_start=bool(v[d['i']]),light_near=far(0,1500,v),light_1500_3000=far(1500,3000,v),light_far=far(3000,20000,v),dark_behind=round(float((dark&(np.cos(np.radians(an(np.s_[:])-np.degrees(np.arctan2(d['st'][0]-d['S']['peak'][0],d['st'][1]-d['S']['peak'][1]))))<0)).sum()/dark.sum()*100)),dark_pieces=big,foot_top=round(float(d['up'][d['k']==1].max())))
    return o,d,k,v
if __name__=='__main__':
    O=[]
    for q in _o[2:]: n,s=q.split(':'); O.append(one3(n,int(s))[0]); print(json.dumps(O[-1]),flush=True)
    json.dump(O,open(_o[1],'w'),indent=1)
