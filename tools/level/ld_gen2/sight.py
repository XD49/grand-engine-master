from netdata import *; from scipy.ndimage import distance_transform_edt as edt, label
PK={1:((2448,1672),2225,1109),2:((2376,1632),2207,1091),3:((-2952,752),2489,1220)}
def eye(d,s):
    p,sd,eh=PK[s]; r=np.hypot(*p); u=np.array(p)/r; h0=float(hat(d,[d['start'][0]],[d['start'][1]])[0])
    e=np.array(d['start'])+u*(sd-66); return e[0],e[1],h0+eh
def seen(d,E,t=1.7,n=300):
    N,c=d['N'],d['cell']; g=(np.arange(N)+.5)*c; X,Z=np.meshgrid(g,g); T=d['H']+d['W']+t; vis=np.ones((N,N),bool)
    for f in np.linspace(0.005,0.997,n):
        vis&=hat(d,E[0]+(X-E[0])*f,E[1]+(Z-E[1])*f)<=E[2]+(T-E[2])*f+.3
    return vis,X,Z
if __name__=='__main__':
  for s in(1,2,3):
    d=load(f'out/live_{s}.bin'); E=eye(d,s); v,X,Z=seen(d,E); c=d['cell']; H=d['H']; D=np.hypot(X-d['start'][0],Z-d['start'][1])
    gz,gx=np.gradient(H,c); sl=np.degrees(np.arctan(np.hypot(gx,gz)))
    dc=edt(v)*c; h0=float(hat(d,[d['start'][0]],[d['start'][1]])[0])
    print(f'== seed {s} eye {E} start seen {hat(dict(d,V=v.astype(float)),[d["start"][0]],[d["start"][1]],"V")}')
    print(' seen all %.0f%%'%(v.mean()*100),'cover<50m among seen %.0f%%'%((dc[v]<50).mean()*100),'median dist to cover',np.median(dc[v]))
    for a,b in((0,500),(500,1000),(1000,1500),(1500,2500),(2500,5000)):
        m=(D>=a)&(D<b); q=m&v; print(f'  ring {a}-{b}: seen {v[m].mean()*100:.0f}% of {m.sum()*c*c/1e6:.1f} km2; seen ground w cover in 50 m {(dc[q]<50).mean()*100:.0f}%, median {np.median(dc[q]):.0f}, p90 {np.percentile(dc[q],90):.0f}')
    print(' slope pct max %.1f'%sl.max(),{k:round(float((sl<=k).mean()*100),1) for k in(5,10,16,21,30,37,42)})
    print(' height over start pct',np.percentile(H-h0,[0,10,50,90,99,100]).round())
    ok=(sl<=16); L,n=label(ok); i=int(d['start'][1]/c),int(d['start'][0]/c); big=L==L[i]; print(' sled area from start %.0f%% of map; all<=16 %.0f%%; reaches %.0f m'%(big.mean()*100,ok.mean()*100,D[big].max()))
    A=d['A']; print(' lakes %.2f%%, n'%((d['W']>.4).mean()*100),label(d['W']>.4)[1],'river cells>=8e6',(A>=8e6).sum(),'creek',((A>=1.5e6)&(A<8e6)).sum()); src=[r for r in d['R'] if r[0]<0]; print(' sources',len(src),'max area',A.max()/1e6)
