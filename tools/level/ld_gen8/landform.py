# LD-GIANT-6: what kind of land each spot sits in, in metres, from the heights 350 m round it in 16 directions. A higher number = a clearer case
import numpy as np; from scipy.ndimage import uniform_filter,label,distance_transform_edt as EDT
A16=np.arange(16)*np.pi/8
def shift(H,dx,dz):   # H seen from every cell at an offset; outside = the edge value
    n=H.shape[0]; z=np.clip(np.arange(n)+dz,0,n-1); x=np.clip(np.arange(n)+dx,0,n-1); return H[np.ix_(z,x)]
def rays(d,at=(150,250,350)):
    c=d['cell']; H=uniform_filter(np.where(d['L'],d['up'],np.minimum(d['up'],-5)),5).astype('f4'); return H,{r:np.stack([shift(H,int(round(r*np.cos(a)/c)),int(round(r*np.sin(a)/c)))-H for a in A16]) for r in at}
def forms(d):
    c=d['cell']; H,D=rays(d); far=D[350]; mid=D[250]; rise=np.maximum(np.maximum(D[150],mid),far); flat=uniform_filter(d['sl'].reshape(H.shape).astype('f4'),int(200/c)|1); o={}
    o['bowl']=np.sort(rise,0)[4]-np.maximum(0,flat-14)*4                     # higher ground in 12 of 16 directions, a gentle floor
    o['hill']=np.sort(-far,0)[1]                                             # lower ground all round, one direction may miss
    s=np.minimum(mid[:8],mid[8:]); al=np.maximum(np.abs(mid[:8]),np.abs(mid[8:])); al=np.roll(al,-4,0)
    o['cut']=(s-al).max(0)                                                   # walls on two sides, level along
    dn=np.roll(np.minimum(-far[:8],-far[8:]),-4,0); up=np.minimum(far[:8],far[8:]); o['pass']=np.minimum(up,dn).max(0)   # high on two sides, falling away on the other two
    best=np.full(H.shape,-999.,'f4'); shelf=best.copy()
    for k in range(16):
        side=np.stack([-far[(k+j)%16] for j in range(4,13)]).min(0); best=np.maximum(best,np.minimum(side,1.5*far[k]+15)); shelf=np.maximum(shelf,np.minimum(np.minimum(far[k],far[(k+1)%16]),np.minimum(-far[(k+8)%16],-far[(k+7)%16])))
    o['spur']=best; o['shelf']=shelf-np.maximum(0,flat-15)*6                 # spur: joined on one side, falling on the others. shelf: a wall behind, a drop in front, a gentle floor
    sl=uniform_filter(d['sl'].reshape(H.shape).astype('f4'),5); g=EDT(np.pad(d['L']&(sl<=18),1))[1:-1,1:-1].astype('f4')*c; o['table']=np.sort(-far,0)[6]-np.maximum(0,90-g)*.7   # a flat top: gentle ground for 90 m, and lower ground in 10 of 16 directions
    W=d['icethick']>.4; lab,n=label(W); z=np.bincount(lab.ravel())*c*c/1e4; z[0]=0; wide=EDT(np.pad(W,1))[1:-1,1:-1]*c; o['lake']=np.where(W,wide,0.).astype('f4')   # m of ice to the nearest shore
    return o
