# LD-SIZE-1: the massif land at 8, 12 and 16 km, counted on the net's own 9.8 m grid. LDGEN2_DATA=<folder with a_1, b_1, c_1 .bin/.edge> python sizes.py <out.json>
import sys,json; _s=sys.argv; sys.argv=[_s[0],'','','']; import cross; from cross import *; from cross_count import LADDERS; sys.argv=_s
def field(name,s):
    e=load8(name,str(s)); c=e['cell']; cross.C=c; st=e['start']; top=np.maximum(e['H'],e['ice']); i=(int(st[1]/c),int(st[0]/c)); d=dict(H=top,L=e['land'],sl=e['sl'],n=e['N'],i=i,X=e['X'],Z=e['Z'],st=st,cell=c,e8=e['E8'],S=e['S'],e=e)
    d['h0']=e['h0']; d['up']=top-e['h0']; d['t'],d['k']=walkdist(d); d['D']=np.hypot(d['X'].reshape(top.shape)-st[0],d['Z'].reshape(top.shape)-st[1]); return d
def tier_of(d,lad=LADDERS['middle']):
    k=np.where(d['L'],1,0).astype('i1')
    for n,(a,h) in enumerate(lad): k[d['L']&(d['t']>=a)&(d['up']>=h)]=n+2
    return k
def topseen(d):   # share of the land that sees the mountain's top (2 m over it), and whether the start does. e['v'] is the old 1000 m figure's eye: not used
    e=d['e']; H,c=d['H'],d['cell']; p=e['S']['peak']; i,j=int(p[1]/c),int(p[0]/c); b=H[i-3:i+4,j-3:j+4]; q=np.unravel_index(b.argmax(),b.shape); v=seen(e,((j-2.5+q[1])*c,(i-2.5+q[0])*c,b.max()+2))[0]; return round(float(v[d['L']].mean()*100)),bool(v.flat[e['i0']])
def one(name,s=1):
    d=field(name,s); L,up,D,c=d['L'],d['up'],d['D'],d['cell']; A=c*c/1e6; T=L.sum(); k=tier_of(d); an=np.degrees(np.arctan2(d['X'].reshape(L.shape)-d['st'][0],d['Z'].reshape(L.shape)-d['st'][1]))%360
    ray=[float(D[L&(np.abs((an-q+180)%360-180)<2.5)].max()) for q in range(0,360,15)]; near=float(D[~L].min()); flat=L&(d['sl']<=15)
    o=dict(name=name,land=round(T*A,1),across=round(2*float(np.sqrt(T*A/np.pi)),2),tier=[round(float((k==v).sum()*A),1) for v in range(1,5)],tierpct=[round(float((k==v).sum()/T*100),1) for v in range(1,5)],over286=round(float((L&(up>=286)).sum()/T*100),1),over286km2=round(float((L&(up>=286)).sum()*A),1),low=round(float((L&(up<95)).sum()*A),1),lowpct=round(float((L&(up<95)).sum()/T*100),1),flat=round(float(flat.sum()*A),1),top=round(float(up[L].max())),top_far=round(float(np.hypot(d['S']['peak'][0]-d['st'][0],d['S']['peak'][1]-d['st'][1]))),storm_near=round(near),storm_mean=round(float(np.mean(ray))),storm_far=round(max(ray)),walkmax=round(float(d['t'][L&(d['k']==1)].max())),
      rings=[dict(a=a,b=b,km2=round(float((L&(D>=a)&(D<b)).sum()*A),2),hi=[round(float((L&(D>=a)&(D<b)&(up>=lo)&(up<h)).sum()/max(1,(L&(D>=a)&(D<b)).sum())*100)) for lo,h in((-99,95),(95,191),(191,286),(286,999))]) for a,b in((0,1500),(1500,3000),(3000,4500),(4500,6000),(6000,8000),(8000,11000),(11000,20000))])
    o['topseen'],o['start_sees_top']=topseen(d)
    return o,d,k
if __name__=='__main__':
    O=[]
    for n in 'abc': O.append(one(n)[0]); print(json.dumps(O[-1]),flush=True)
    json.dump(O,open(_s[1],'w'),indent=1)
