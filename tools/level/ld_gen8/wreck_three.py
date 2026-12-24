# LD-WRECK-SEEN-1: the three ways seen from his eyes on seeds 2 and 3. Same arguments as wreck_draw.py
import sys; _t4=sys.argv
from wreck_draw import *; from matplotlib.path import Path; from scipy.ndimage import gaussian_filter1d
FOG_=.80; WIND_TO=np.array([.8,.6]); SMOKE=60.
def smoke(at_xz):   # a thin column, 2 m wide at the foot and 9 m at 60 m, leaning with the wind; as dark as wet smoke, thinner as it rises (guess)
    def f(I,Z,pr,at):
        hg,wd=I.shape; yy,xx=np.mgrid[0:hg,0:wd]; rng=np.random.default_rng(3); g=float(at(np.array([at_xz[0]]),np.array([at_xz[1]]))[0]); h0=f.h0
        for u in np.arange(3,SMOKE,.35):
            lean=.45*u+3*np.sin(u/9); x,z=at_xz[0]+WIND_TO[0]*lean,at_xz[1]+WIND_TO[1]*lean; cx,cy,D=pr(x,g+u,z); k=PX/D; R=(1+.06*u+rng.normal(0,.35))*k; cx+=rng.normal(0,.5)*k; v=T1.fog(D,g+u-h0); a=.16*(1-u/SMOKE)**.8
            m=((xx-cx)**2+(yy-cy)**2<R*R)&(Z>D-3); I[m]=I[m]*(1-a)+(.22*(1-v)+FOG_*v)*a
    return f
def prints(way,h0):   # one print every 0.75 m, 0.32 x 0.14 m, 0.13 m to each side
    w=np.array(way,float); L=np.r_[0,np.cumsum(np.hypot(*np.diff(w,axis=0).T))]; s=np.arange(0,min(L[-1],80),.25); q=np.c_[np.interp(s,L,w[:,0]),np.interp(s,L,w[:,1])]; q=gaussian_filter1d(q,16,axis=0,mode='nearest'); d_=np.gradient(q,axis=0); d_/=np.hypot(*d_.T)[:,None]
    def f(I,Z,pr,at):
        hg,wd=I.shape; yy,xx=np.mgrid[0:hg,0:wd]; P_=np.c_[xx.ravel()+.5,yy.ravel()+.5]
        for j,i in enumerate(range(8,len(s),3)):
            c=q[i]+np.array([-d_[i,1],d_[i,0]])*(.13 if j%2 else -.13); pts=[]
            for a in np.linspace(0,2*np.pi,12,endpoint=False):
                x,z=c+d_[i]*np.cos(a)*.16+np.array([-d_[i,1],d_[i,0]])*np.sin(a)*.07; px,py,D=pr(x,float(at(np.array([x]),np.array([z]))[0]),z); pts.append((px,py))
            if D<1.5: continue
            b=np.array(pts); x0,y0=np.floor(b.min(0)).astype(int); x1,y1=np.ceil(b.max(0)).astype(int); 
            if x1<0 or x0>=wd or y1<0 or y0>=hg: continue
            v=T1.fog(D,0); area=max(1e-3,(b[:,0].max()-b[:,0].min())*(b[:,1].max()-b[:,1].min())*.78); xs=slice(max(0,x0),min(wd,x1+1)); ys=slice(max(0,y0),min(hg,y1+1)); m=Path(pts).contains_points(np.c_[xx[ys,xs].ravel()+.5,yy[ys,xs].ravel()+.5]).reshape(xx[ys,xs].shape)&(Z[ys,xs]>D-1.5)
            dk=.62   # a print is a shadowed hole: about 60 % as bright as the snow (guess)
            if m.sum()>=2: I[ys,xs]=np.where(m,I[ys,xs]*(1-(1-dk)*(1-v)),I[ys,xs])
            else:
                cx,cy=int(b[:,0].mean()),int(b[:,1].mean())
                if 0<=cx<wd and 0<=cy<hg and Z[cy,cx]>D-1.5: I[cy,cx]*=1-(1-dk)*(1-v)*min(1,area)
    return f
def sheet3(out):
    H0=400; R_=[]
    for s in(2,3):
        n=J[s]['soonest_from_pilot']; P=J[s]['pilot']['xz']; d=Q[s]; h0=d['h0']; sm=smoke(n['xz']); sm.h0=h0; C=n['chain']['at']; w=V[s][1] if C else n['way']; w=np.array(w,float); L=np.r_[0,np.cumsum(np.hypot(*np.diff(w,axis=0).T))]; a=[np.interp(14,L,w[:,0]),np.interp(14,L,w[:,1])]
        kind=[KIND[(j+1)%2][0] for j in range(len(C))]; th=[(c,k) for c,k in zip(C,kind)]
        R_+=[(s,'A. '+('The wreck lies near, no piece needed' if s==2 else 'Torn pieces: a chute at 277 m, a wing behind it'),view(s,P,C[0] if C else n['xz'],th+[(n['xz'],'wreck')],1080,H0),[(C[0],5.)] if C else [(n['xz'],7.6)]),
             (s,'B. Thin smoke from the wreck',view(s,P,n['xz'],[(n['xz'],'wreck')],1080,H0,-110,sm),[]),
             (s,"C. The gunner's footprints, from beside the pilot",view(s,P,a,[],1080,H0,130,prints(w,h0)),[])]
        print(s,'print way',round(L[-1]),flush=True)
    top=150; g=H0+62; Hh=(top+6*g+40)/100; fig=plt.figure(figsize=(10.8,Hh),dpi=100,facecolor='white'); T=lambda x,y,t,**k: fig.text(x/1080,1-y/(Hh*100),t,va='center',color=INK,**k)
    T(32,42,'Three ways to lead him, seen from the pilot',fontsize=25,weight='bold'); T(32,82,'Drawn by my own script from the new 8 km land, in day fog. Not the game.',fontsize=15); T(32,112,'True size on a 1080-line screen. No trees, rocks or falling snow. The wreck is at my new place.',fontsize=15)
    for i,(s,t,I,_) in enumerate(R_):
        y=top+i*g; T(32,y+30,f'Seed {s}. {t}',fontsize=19,weight='bold'); ax=fig.add_axes([0,1-(y+56+H0)/(Hh*100),1,H0/(Hh*100)]); ax.imshow(I,cmap='gray',vmin=0,vmax=1,aspect='auto',interpolation='nearest'); ax.axis('off')
    fig.savefig(out,facecolor='white'); plt.close(fig)
if __name__=='__main__':
    for s in(2,3): V[s]=via(s)
    sheet3(_t4[3]+'/three_ways.png')
