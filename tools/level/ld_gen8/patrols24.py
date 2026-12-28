# LD-DAUGHTERS-24: patrols, spacing, order. Straight circles of 800 m, dry ground only
import sys,json,os; S=os.environ['S']; BIO,FO=sys.argv[1:3]; import numpy as np; sys.argv=['x','a','b']; from biomes12 import field; from scipy.ndimage import binary_dilation
OUT=json.load(open(sys.argv[3])) if 0 else {}
for s in map(int,os.environ['SEEDS'].split()):
    d=field('n',s); c=d['cell']; L=d['L']; k=d['k']; z=np.load(f'{BIO}/b{s}.npz'); K=z['k']; J=json.load(open(f'{BIO}/b{s}.json')); nr={r['b']:r for r in json.load(open(f'{BIO}/near{s}.json'))}; f=np.load(f'{FO}/f{s}.npz'); E=J['eight']; st=d['i']; zz,xx=np.indices(L.shape); D0=np.hypot(zz-st[0],xx-st[1])*c; t=np.where(np.isfinite(d['t']),d['t'],9e9)
    U=np.zeros(L.shape,'i2'); at={b:np.array(r['at']) for b,r in nr.items()}; pc=lambda m,g:round(100*float((m&g).sum()/max(1,g.sum())),1)
    for b,a in at.items(): U+=(np.hypot(zz-a[0],xx-a[1])*c<=800)
    V=np.zeros(L.shape,bool)
    for b in at:
        if b<100: V|=(np.hypot(zz-at[b][0],xx-at[b][1])*c<=800)
    B=sorted(at); P=[(float(np.hypot(*(at[a]-at[b]))*c),a,b) for i,a in enumerate(B) for b in B[i+1:]]; T1=K==1; M=f['M']
    o=dict(n=len(at),land=pc(U>0,L),land8=pc(V,L),twice=pc(U>1,L),t1=pc(U>0,L&T1),t1_8=pc(V,L&T1),tiers=[pc(U>0,L&(K==q)) for q in(1,2,3,4)],**{f'home{r}':pc(U>0,L&(D0<=r)) for r in(500,1000,1500,2000)},**{f'home8_{r}':pc(V,L&(D0<=r)) for r in(1000,1500,2000)},t1near=pc(U>0,L&T1&(D0<=2000)),
      close=min(P),meet=sum(p<1600 for p,*_ in P),u900=sum(p<900 for p,*_ in P),u1200=sum(p<1200 for p,*_ in P),nearby=sorted(round(float(np.hypot(*(a-np.array(st)))*c)) for a in at.values())[:4],
      walks={q:sorted((E[str(b)]['walk'],b) for b in at if b%100==q) for q in(17,18,27,28,37,38,47,48)},front={b:sorted({int(v) for v in np.unique(M[a[0]-4:a[0]+5,a[1]-4:a[1]+5]) if 101<=v<=107}) for b,a in at.items()},valley=[b for b,a in at.items() if f['val'][tuple(a)]],
      gate=[b for b,r in nr.items() if r['gate']<800],spacing=[E[str(b)].get('spacing') for b in at if b>100][:1],loose=[E[str(b)].get('loose') for b in at if b>100][:1],ease={b:E[str(b)]['ease'] for b in at if b>100 and E[str(b)]['ease']<1},seen={b:E[str(b)].get('seen500') for b in at if b>100},sec=[E[str(b)]['sector'] for b in at],free1=round(float((L&T1&(U==0)).sum()*c*c/1e6),1))
    # safe walks: how much of the walk home to each way-out place lies inside a patrol ring of ANOTHER daughter
    OUT[s]=o
json.dump(OUT,open(os.environ['OUTF'],'w'),default=float); print(os.environ['SEEDS'],'ok')
