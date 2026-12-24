# LD-CLIFF-PATCH-1: python patch_files.py <raw patch .bin> <raw wide .bin> <mark2_base_2.pkl> <out folder>. Row 0 of the arrays = south; the PNGs are flipped so north is at the top
import sys,json,pickle,numpy as np
from PIL import Image
a,b,p,O=sys.argv[1:]; d,_=pickle.load(open(p,'rb')); h0=float(d['H'][int(d['start'][1]/d['cell']),int(d['start'][0]/d['cell'])])
fj=json.load(open('reports/level/ld-cliff-free-1/finds.json'))['worlds'][1]; assert fj['seed']==2; info={'seed':2,'crash_height_m':round(h0,2)}
def sl(h,s): z,x=np.gradient(h,s); return np.degrees(np.arctan(np.hypot(x,z)))
for name,f,x0,z0,s in (('patch',a,400.,-190.,.5),('wide',b,-180.,-760.,2.)):
    h,w=np.fromfile(f,'<f4').reshape(2,801,801); lo,hi=float(h.min()),float(h.max()); g=sl(h,s); L=(w>h)
    Image.fromarray(np.round((h-lo)/(hi-lo)*65535).astype(np.uint16)[::-1]).save(f'{O}/{name}_height16.png'); np.save(f'{O}/{name}_height.npy',h.astype('<f4'))
    Image.fromarray(((g>42)*255).astype(np.uint8)[::-1]).save(f'{O}/{name}_steep42.png')
    F=[]
    for k,q in enumerate(fj['finds_near']):
        x,z=q['from_crash_xz'][0]-x0,q['from_crash_xz'][1]-z0
        if 0<=x<=800*s and 0<=z<=800*s:
            i,j=int(round(x/s)),int(round(z/s)); F.append(dict(q,patch_xy=[round(x,1),round(z,1)],height_m=round(float(h[j,i]),2),slope_here=round(float(g[j,i])),steepest_within_15m=round(float(g[max(0,j-int(15/s)):j+int(15/s)+1,max(0,i-int(15/s)):i+int(15/s)+1].max()))))
    pl={}
    for k in('pilot_and_mast','small_wreck'):
        x,z=fj[k]['xz'][0]-x0,fj[k]['xz'][1]-z0
        if 0<=x<=800*s and 0<=z<=800*s: pl[k]=[x,z,round(float(h[int(round(z/s)),int(round(x/s))]),2)]
    if name=='wide': pl['crash']=[-x0,-z0,round(float(h[int(round(-z0/s)),int(round(-x0/s))]),2)]
    info[name]={'metres_per_pixel':s,'pixels':801,'side_m':800*s,'lowest_m':round(lo,3),'highest_m':round(hi,3),'range_m':round(hi-lo,3),'low_corner_from_crash_xz':[x0,z0],'share_over_42':round(float((g>42).mean()),3),'steepest_deg':round(float(g.max()),1),'water_share':round(float(L.mean()),3),'places_xy_height':pl,'finds':F}
json.dump(info,open(f'{O}/patch.json','w'),indent=1); print(json.dumps({k:({a:b for a,b in v.items() if a!='finds'} if isinstance(v,dict) else v) for k,v in info.items()})); print(*info['patch']['finds'],sep='\n'); print(len(info['wide']['finds']))
