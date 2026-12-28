# LD-GIANT-5: the crest beside the crown, seen square on. python crown_gap.py <out.json> <land name> <seeds...>
# crest(u) = the highest ground within 450 m of the crown's line, every 10 m along the massif. Heights in m over the start.
# shoulder = 100 to 500 m to each side of the top; wall line = the middle crest 700 to 1300 m out; ok = nowhere on the shoulder under half way from the wall line to the top
import sys,os,json,math; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); import numpy as np
from sizes import load8
def crest(name,s):
    e=load8(name,s); H=np.maximum(e['H'],e['ice'])-e['h0']; c=e['cell']; N=H.shape[0]; g=e['S']['peak']; W=N*c
    gi=np.unravel_index(np.where(e['land'],H,-9e9).argmax(),H.shape); px,pz=gi[1]*c,gi[0]*c
    an=json.load(open(os.environ['LDGEN2_DATA']+'/giants.json'))[str(s)] if os.path.exists(os.environ['LDGEN2_DATA']+'/giants.json') else g
    a=math.atan2(an[1]-W/2,an[0]-W/2); ca,sa=math.cos(a),math.sin(a); us=np.arange(-1500,1501,10.); ws=np.arange(-450,451,10.)
    U,V=np.meshgrid(us,ws,indexing='ij'); X=px+U*sa-V*ca; Z=pz-U*ca-V*sa; return us,H[np.clip((Z/c).round().astype(int),0,N-1),np.clip((X/c).round().astype(int),0,N-1)].max(1)
def sides(us,h):
    top=h[np.abs(us)<30].max(); o={'top':round(float(top))}
    for n,sg in(('left',-1),('right',1)):
        d=sg*us; wall=float(np.median(h[(d>=700)&(d<=1300)])); m=(d>=100)&(d<=500); lo=h[m].min(); at=d[m][h[m].argmin()]; half=wall+0.5*(top-wall)
        # the drop: how far the crest falls below the highest ground farther out, up to 900 m
        q=np.argsort(d); dd,hh=d[q],h[q]; k=(dd>=60)&(dd<=900); hh=hh[k]; far=np.maximum.accumulate(hh[::-1])[::-1]; o[n]={'wall':round(wall),'low':round(float(lo)),'at':int(at),'half':round(half),'ok':bool(lo>=half),'drop':round(float((far-hh).max()))}
    return o
if __name__=='__main__':
    r={}
    for s in sys.argv[3:]:
        r[s]=sides(*crest(sys.argv[2],int(s))); print(s,r[s],flush=True)
    json.dump(r,open(sys.argv[1],'w'))
