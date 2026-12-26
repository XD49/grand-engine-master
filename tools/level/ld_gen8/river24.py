# what the river rule costs: each daughter's spot on the finished maps with the rule and without it. Places themselves are not picked anew
import sys,json,os; S=os.environ['S']; BIO=sys.argv[1]; ss=os.environ['SEEDS'].split(); import numpy as np; sys.argv=['x','a','b']; from biomes12 import field; import eight as E; from scipy.ndimage import maximum_filter
o={}
for s in map(int,ss):
    d=field('n',s); B=np.load(f'{BIO}/b{s}.npz')['B']; J=json.load(open(f'{BIO}/b{s}.json')); k=np.where(np.isfinite(d['t']),d['k'],0); c=d['cell']; r=[]; A5=maximum_filter(d['A']>=25e4,5); A9=maximum_filter(d['A']>=25e4,9); D=lambda a:np.hypot(a[0]-d['i'][0],a[1]-d['i'][1])*c
    for b,v in J['eight'].items():
        b=int(b); E.RIVER=25.; a1,i1=E.stand(d,b,B==b,E.beside(B,b),k,v['spot']); E.RIVER=0.; a0,i0=E.stand(d,b,B==b,E.beside(B,b),k,v['spot'])
        r.append(dict(b=b,moves=round(float(np.hypot(a1[0]-a0[0],a1[1]-a0[1])*c)),was_in=bool(A5[tuple(a0)]),now_in=bool(A5[tuple(a1)]),touch80=bool(A9[tuple(a1)]),climb=[i0[80],i1[80]],home=[round(float(D(a0))),round(float(D(a1)))]))
    o[s]=r
json.dump(o,open(os.environ['OUTF'],'w'))
