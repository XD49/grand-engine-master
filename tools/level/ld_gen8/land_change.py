# LD-SOUND-LAND-1: which mend moved the land. S=<folder with dec/00 (old), dec/p0 (larger grid), dec/0m (river mend), dec/pm (both)> python land_change.py
import sys,os; sys.path.insert(0,'D:/Game Dev/Dopamine Factory/tools/level/ld_gen2'); import numpy as np, netdata as n
S=os.environ['S']
def H(v,s):
    n.DATA=f'{S}/dec/{v}' if '/' not in v else f'{S}/{v}'; d=n.load(f'n_{s}.bin'); h=d['H']; k=(h.shape[0]-1224)//2; return h[k:k+1224,k:k+1224]
for s in(1,5,9,14,20,27,33,45):
    h={v:H(v,s) for v in('00','p0','0m','pm')}; f=lambda a,b:(lambda D:f'{100*(D>1).mean():.1f}% max {D.max():.0f}')(np.abs(h[a]-h[b]))
    print(s,'pad only',f('p0','00'),'| mend only',f('0m','00'),'| both',f('pm','00'),'| mend after pad',f('pm','p0'),'| pad after mend',f('pm','0m'),flush=True)
