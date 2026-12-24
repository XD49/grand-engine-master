# SYS-WRECK-3: saves the Level Designer's marked way (LD-ABOVE-1, f70f5f4ce) as (height above the crash, seconds) per step, into ways.json.
# Run: LDGEN2_DATA=<dump folder> python -B ways.py <folder with above1.py as committed in f70f5f4ce>. Reads only.
import sys,json,os; R='D:/Game Dev/Dopamine Factory/tools/level/'; O=os.path.dirname(os.path.abspath(__file__)); sys.path[:0]=[sys.argv[1],R+'ld_gen8',R+'ld_gen2']; sys.dont_write_bytecode=True
import above1_committed as M, numpy as np
out={}
for s in '123':
    q=M.load3('m',s); M.tells(q,s); d=q['d']; S=q['S']['day']; X,Z,H=d['X'].ravel(),d['Z'].ravel(),d['H'].ravel()-d['h0']; top,t0=q['in_']['hand']; f,pf=q['f']['hand']; Bd=q['P']['Body']; fb,pb=q['go'](S['B']); R3=q['R'][300]
    end=int(np.where(R3<=0,fb,np.inf).argmin())
    def leg(p,m): p=np.asarray(p); s=np.hypot(np.diff(X[p]),np.diff(Z[p])); return [[round(float(h),1),round(float(t),2)] for h,t in zip(H[p][1:],s/s.sum()*m*60)]
    low=M.path(q['pr'],q['w']['foot']); h0=float(H[low[-1]]); h1=float(H[top])
    out[s]=dict(low=leg(low,t0-M.CLIMB),climb=[[round(h0+(h1-h0)*(i+.5)/9,1),M.CLIMB*60/9] for i in range(9)],up=leg(M.path(pf,S['A']),float(f.flat[S['A']])),
        near=leg(M.path(pf,q['S']['near']['A']),float(f.flat[q['S']['near']['A']])),camp=leg(M.path(S['pa'],S['B']),float(S['fa'].flat[S['B']])),last=leg(M.path(pb,end),float(fb.flat[end])))
json.dump(out,open(O+'/ways.json','w'))
for s,w in out.items(): print(s,{k:(round(sum(t for _,t in v)/60,1),max(h for h,_ in v),v[-1][0]) for k,v in w.items()})
