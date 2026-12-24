# Reads the Level Designer's saved worlds of LD-ABOVE-2 (read only) and keeps (height above the crash, seconds) per step. Run: python -B ways15.py <folder with above2_*.pkl>
import sys,glob,re,json,pickle,os; import numpy as np
R='D:/Game Dev/Dopamine Factory/tools/level/'; sys.path[:0]=[R+'ld_gen8',R+'ld_gen2']; src=sys.argv[1]; sys.argv=['x','','']; out={}
for p in sorted(glob.glob(src+'/above2_*.pkl'),key=lambda p:int(re.findall(r'_(\d+)\.pkl',p)[0])):
    q=pickle.load(open(p,'rb')); d,r=q['d'],q['r']; A,B,up,pc,pe,low,_=q['res']; X,Z,H=d['X'].ravel(),d['Z'].ravel(),np.asarray(d['H']).ravel()-d['h0']
    def leg(p,m): p=np.asarray(p); s=np.hypot(np.diff(X[p]),np.diff(Z[p])); return [[round(float(h),1),round(float(t),2)] for h,t in zip(H[p][1:],s/s.sum()*m*60)]
    a,b=float(H[low[-1]]),float(H[up[0]])
    out[str(r['seed'])]=dict(low=leg(low,r['t']),climb=[[round(a+(b-a)*(i+.5)/9,1),10.] for i in range(9)],up=leg(up,r['wreck']['walk']),at=r['wreck']['at'])
json.dump(out,open(os.path.dirname(os.path.abspath(__file__))+'/ways15.json','w')); print({k:(round(sum(t for _,t in v['low'])/60,1),v['climb'][0][0],v['climb'][-1][0],round(v['at'],1),v['up'][-1][0]) for k,v in out.items()})
