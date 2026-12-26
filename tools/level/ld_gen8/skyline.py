# LD-GIANT-2: a plain side view of the land from an eye point, drawn from the heights. Not a game picture
import numpy as np
from scipy.ndimage import map_coordinates,gaussian_filter
from PIL import Image
def view(H,c,eye,look,fov=70,W=2160,up=20,down=6,off=.5,far=7600,sun=(-.75,.25,.6),haze=5200,paint=None,fog=None):   # paint = a list of (mask on the grid, colour): that ground is tinted. fog = its own fog, 0 to 1, of (distance, height)
    # H = heights on a grid of c metres, eye = x,z,height, look = x,z to turn to. Columns = angles
    az0=np.arctan2(look[1]-eye[1],look[0]-eye[0]); a=az0-np.radians(np.linspace(-fov/2,fov/2,W)); hpx=int(W/fov*(up+down)); ppd=W/fov
    gz,gx=np.gradient(H,c); n=np.sqrt(1+gx**2+gz**2); sl=np.degrees(np.arctan(np.hypot(gx,gz))); s=np.array(sun)/np.linalg.norm(sun)
    # the sun stands left of the look direction
    lx,lz=np.cos(az0),np.sin(az0); rx,rz=lz,-lx; sx,sz=s[0]*rx-s[1]*lx,s[0]*rz-s[1]*lz; sh=np.clip((-gx*sx-gz*sz+s[2])/n,0,1)
    r=[6.]; 
    while r[-1]<far: r.append(r[-1]+max(1.5,r[-1]*.0016))
    r=np.array(r); cur=np.full(W,-90.); im=np.zeros((hpx,W,3)); sky=np.linspace(0,1,hpx)[:,None,None]; im[:]=np.array((196,202,208))*(1-sky)+np.array((222,224,225))*sky; dep=np.zeros((hpx,W)); rows=np.arange(hpx)[:,None]
    for d in r:
        x=eye[0]+d*np.cos(a); z=eye[1]+d*np.sin(a); q=[z/c-off,x/c-off]; ins=(q[0]>0)&(q[1]>0)&(q[0]<H.shape[0]-1)&(q[1]<H.shape[1]-1); h=map_coordinates(H,q,order=1,mode='nearest'); e=np.degrees(np.arctan2(h-eye[2],d)); e[~ins]=-90
        m=e>cur
        if not m.any(): continue
        S=map_coordinates(sl,q,order=1,mode='nearest'); L=map_coordinates(sh,q,order=1,mode='nearest'); rock=np.clip((S-41)/9,0,1)[:,None]; col=np.array((236,238,240))*(.55+.5*L[:,None])*(1-rock)+np.array((92,94,98))*(.45+.75*L[:,None])*rock
        for M,co in paint or []: k=map_coordinates(M.astype('f4'),q,order=1,mode='nearest')[:,None]*.72; col=col*(1-k)+np.array(co)*(.5+.6*L[:,None])*k
        f=1-np.exp(-(d/haze)**1.6) if fog is None else fog(d,h)[:,None]; col=np.clip(col,0,255)*(1-f)+np.array((206,211,216))*f
        y1=(up-cur)*ppd; y0=(up-e)*ppd; w=m[None]&(rows>=y0[None]-.5)&(rows<y1[None]); im=np.where(w[...,None],col[None],im); dep=np.where(w,d,dep); cur=np.where(m,e,cur)
    return Image.fromarray(np.clip(im,0,255).astype('u1')),cur
