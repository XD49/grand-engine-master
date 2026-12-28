# LDGEN2_DATA=<dump> python above3_draw.py <folder with above2_N.pkl> <outdir> <seeds...> : maps, three worlds a sheet
import sys; _a=sys.argv; sys.argv=['x','m','','1']
import pickle,numpy as np,matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt, matplotlib.patheffects as pe
sys.argv=_a; INK='#22262b'; SG='#2f7a4d'; WR='#7a3030'; CP='#1f5f8b'; ED=[pe.withStroke(linewidth=4,foreground='white')]
plt.rcParams.update({'font.family':'Segoe UI'})
def one(a,s):
    V=pickle.load(open(f'{_a[1]}/above2_{s}.pkl','rb')); d,r=V['d'],V['r']; o=np.array(d['start']); X,Z=d['X'],d['Z']; way,low=np.array(r['way']),np.array(r['low']); P=np.r_[way,low]; c=(P.min(0)+P.max(0))/2; Hx=max(560,np.ptp(P[:,0])/2+170); Hy=Hx*.60
    if np.ptp(P[:,1])/2+110>Hy: Hy=np.ptp(P[:,1])/2+110; Hx=Hy/.60
    g=d['cell']; b=c+o; sl=(slice(max(0,int((b[1]-Hy)/g)-1),int((b[1]+Hy)/g)+2),slice(max(0,int((b[0]-Hx)/g)-1),int((b[0]+Hx)/g)+2)); x,z=X[sl]-o[0],Z[sl]-o[1]; ex=[x.min(),x.max(),z.min(),z.max()]; h=d['H'][sl]
    a.imshow(matplotlib.colors.LightSource(330,40).shade(h,plt.cm.Greys_r,vmin=h.min()-120,vmax=h.max()+10,vert_exag=1.5,dx=9.8,dy=9.8,blend_mode='soft'),origin='lower',extent=ex); a.contourf(x,z,(d['W'][sl]>0)*1.,levels=[.5,2],colors=['#a9c4d4'],alpha=.85); a.contour(x,z,d['up'][sl]*1.,levels=[.5],colors=INK,linewidths=3)
    hd=V['hid'][sl]*1.; 
    if hd.any(): a.contourf(x,z,hd,levels=[.5,2],colors=['#3d4654'],alpha=.55)
    a.plot(*low.T,color=INK,lw=3,ls=(0,(2,1.4))); a.plot(*way.T,color=INK,lw=3,ls=(0,(2,1.4)))
    w=r['wreck']; m=np.array(r['mast']); up=np.array([0,1.])
    def lab(p,t,col,dx,dy): a.annotate(t,p,(p[0]+dx,p[1]+dy),ha='center',va='center',fontsize=15,weight='bold',color=col,bbox=dict(fc='white',ec=col,pad=3),arrowprops=dict(arrowstyle='-',color=col,lw=1.5),zorder=9)
    k=Hx/560; v=np.array(w['xz'])-m; n=np.array((-v[1],v[0]))/np.hypot(*v); n=n if n[1]>0 else -n; side=lambda q,f:tuple(n*f*k)
    lab((0,0),'Crash',INK,*side(0,-105)); lab(tuple(m),f"Mast, top at {r['top']:.0f} min",INK,*side(0,125)); fa=np.radians(w['face']); ad=np.array((np.sin(fa),np.cos(fa))); W0=np.array(w['xz'])
    C=[np.array((np.cos(u)*170,np.sin(u)*105))*k for u in np.arange(0,2*np.pi,np.pi/8)]; pt=np.r_[way,low,m[None],[W0+ad*85*k*v for v in(.3,.6,1.)]]
    bad=lambda D:(abs(W0[0]+D[0]-c[0])>Hx-125*k)*9+(abs(W0[1]+D[1]-c[1])>Hy-30*k)*9+sum(((np.abs(pt-W0-D)/np.array((125*k,32*k))).max(1)<1))+(D@ad>0)*.5   # the label keeps off his way, the red arrow and the map's edge
    lab(tuple(w['xz']),f"Small wreck, {w['at']:.0f} min",WR,*min(C,key=bad))
    a.plot(0,0,'s',ms=13,color=INK,mec='white',mew=2,zorder=8); a.plot(*m,'*',ms=26,color='white',mec=INK,mew=2.5,zorder=8); a.plot(*w['xz'],'o',ms=17,color=WR,mec='white',mew=2,zorder=8)
    for j,q in enumerate(r['legs']['wreck']['signs']): a.plot(*q['xz'],'o',ms=20,color=SG,mec='white',mew=2,zorder=8); a.text(*q['xz'],str(j+1),ha='center',va='center',color='white',fontsize=13,weight='bold',zorder=9)
    f=np.radians(w['face']); a.annotate('',np.array(w['xz'])+np.array((np.sin(f),np.cos(f)))*85*k,np.array(w['xz']),arrowprops=dict(arrowstyle='-|>',lw=4,color=WR,mutation_scale=24),zorder=7)   # which way its front end points: up the hill
    a.set_xlim(c[0]-Hx,c[0]+Hx); a.set_ylim(c[1]-Hy,c[1]+Hy); a.plot([c[0]-Hx+30*k,c[0]-Hx+30*k+200],[c[1]-Hy+28*k]*2,color=INK,lw=6,path_effects=ED); a.text(c[0]-Hx+30*k+100,c[1]-Hy+42*k,'200 m',ha='center',va='bottom',fontsize=14,weight='bold',path_effects=ED); a.set_xticks([]); a.set_yticks([]); gp=max(r['legs']['wreck']['gaps'],default=0); a.set_title(f"Seed {s}: nothing new in sight for {gp:.1f} min at most",loc='left',fontsize=19,weight='bold',color=INK)
S=_a[3:]
for i in range(0,len(S),3):
    L=S[i:i+3]; fig,ax=plt.subplots(len(L),1,figsize=(10.8,2.05+7.05*len(L))); H=fig.get_size_inches()[1]; fig.subplots_adjust(.02,.012,.98,1-2.4/H,hspace=.08)
    for a,s in zip(np.atleast_1d(ax),L): one(a,s)
    fig.text(.02,1-.55/H,'The first trip above the cliff',size=25,weight='bold',color=INK); fig.text(.02,1-1.75/H,'Green, numbered: small finds. Star: the mast. Thick line: the closed cliff. Blue: frozen lake.\nRed arrow: the wreck\'s front end, up the hill. Dark patches: out of the Watcher\'s sight.\nDashed: his way on foot. North is up.\nMaps from numbers, not the game. Nothing is built.',size=15,color=INK,linespacing=1.3); f=f'{_a[2]}/above2_maps_{i//3+1}.png'; fig.savefig(f,dpi=100,facecolor='white'); print(f)
