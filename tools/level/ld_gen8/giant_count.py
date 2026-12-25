# LD-GIANT-2 counts, every 4 m. LDGEN2_DATA=<net dumps m_N.bin, m_N.edge> python giant_count.py <folder with rN_0.bin> <out.json> 1 2 3 4 5
# bands are the same 95.4 m steps for both mountains, so the old and the new can be compared
import sys,json; _g=sys.argv; sys.argv=[_g[0],'','','']; from tiers import *
from scipy.ndimage import maximum_position
B=np.linspace(0,763,9)
def count(F,s):
    d=land(F,f'r{s}'); H,L,sl=d['H']-d['h0'],d['L'],d['sl']; T=L.sum(); ha=C*C/1e4; ok1,ok2=(sl<=42)&L,(sl<=60)&L; foot,hand=reach(ok1,d['i']),reach(ok2,d['i']); D=np.hypot(d['X']-d['st'][0],d['Z']-d['st'][1]); dry=~d['open']
    o=dict(seed=s,start=[round(float(v)) for v in d['st']],start_asl=round(d['h0'],1),top=round(float(H[L].max())),top_far=round(float(np.hypot(d['peak'][0]-d['st'][0],d['peak'][1]-d['st'][1]))),foot_to=round(float(H[foot].max())),hand_to=round(float(H[hand].max())),below=round(float((L&(H<0)).sum()/T*100),1),over286=round(float((L&(H>=286)).sum()/T*100),1),bands=[])
    fl=L&(sl<=15)&dry
    for k in range(8):
        q=L&(H>=B[k])&((H<B[k+1])|(k==7)); f=q&fl; lb,n=label(f); z=np.bincount(lb.ravel())[1:]; e=edt(f)*C; w=np.unravel_index(e.argmax(),e.shape); A=max(q.sum(),1); near=D[q]
        r150=binary_dilation(e>=75,iterations=1); lb2,n150=label(e>=75,EIGHT)
        o['bands'].append(dict(band=k+1,share=round(q.sum()/T*100,1),ha=round(q.sum()*ha),flat=round(float(f.sum()*ha),1),biggest=round(float(z.max()*ha),1) if n else 0.,round_m=round(2*float(e.max())),round_at=[int(w[1]*C),int(w[0]*C)],n150=int(n150),walk=round((q&ok1).sum()/A*100),byhand=round((q&ok2).sum()/A*100),foot=round((q&foot).sum()/A*100),hand=round((q&hand).sum()/A*100),foot_flat=round((f&foot).sum()/max(f.sum(),1)*100),near=round(float(near.min())) if len(near) else None))
    sled=reach((sl<=16)&L,d['i']); o['sled']=round(float(sled.sum()/T*100),1); o['sled_far']=round(float(D[sled].max())); o['low']=round(float((L&(H<95.4)).sum()/T*100),1); o['lowflat']=round(float((fl&(H<95.4)).sum()/T*100),1)
    hi=L&(H>=286); o['ring286']=[round(float((hi&(D>=a)&(D<b)).sum()*ha)) for a,b in((0,1500),(1500,2500),(2500,3500),(3500,4500),(4500,9000))]
    f=hi&fl; o['ringflat']=[round(float((f&(D>=a)&(D<b)).sum()*ha)) for a,b in((0,1500),(1500,2500),(2500,3500),(3500,4500),(4500,9000))]
    n=d['n']; m=n//2; g=foot[:2*m,:2*m].reshape(m,2,m,2).max((1,3)); I=np.arange(m*m).reshape(m,m); r=[];c=[];w=[]; ho=d['H'][::2,::2]
    for dz,dx in((0,1),(1,0),(1,1),(1,-1)):
        p=I[:m-dz,max(0,-dx):m-max(0,dx)].ravel(); q=p+dz*m+dx; k=g.ravel()[p]&g.ravel()[q]; r.append(p[k]); c.append(q[k]); w.append(np.hypot(np.hypot(dz,dx)*8,(ho.ravel()[p]-ho.ravel()[q])[k]))
    G=coo_matrix((np.concatenate(w),(np.concatenate(r),np.concatenate(c))),shape=(m*m,m*m)).tocsr(); t=dijkstra(G,directed=False,indices=(d['i'][0]//2)*m+d['i'][1]//2).reshape(m,m)
    Hc=H[::2,::2]; o['walk_to']=[round(float(np.where((Hc>=B[k])&(Hc<B[k+1]+(k==7)*99),t,np.inf).min())) if np.isfinite(np.where((Hc>=B[k])&(Hc<B[k+1]+(k==7)*99),t,np.inf).min()) else None for k in range(8)]
    e=load8('m',str(s)); v=e['v']; l=e['land']; h9=e['H']-e['h0']; Q=e['S']; o['watch']=dict(seat_up=round(float(Q['seatH'])),seat_far=round(float(Q['seatD'])),eye_up=round(float(Q['eye'][2]-e['h0'])),sees=round(float(v[l].mean()*100)),bands=[round(float(v[l&(h9>=B[k])&((h9<B[k+1])|(k==7))].mean()*100)) for k in range(8)],start=bool(v.flat[e['i0']]))
    return o
if __name__=='__main__':
    O=[]
    for s in _g[3:]:
        O.append(count(_g[1],int(s))); json.dump(O,open(_g[2],'w'),indent=1); q=O[-1]; print({k:v for k,v in q.items() if k!='bands'}); [print('  ',b) for b in q['bands']]; sys.stdout.flush()
