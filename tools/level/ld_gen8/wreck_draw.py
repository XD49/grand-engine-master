# LD-WRECK-SEEN-1, the pictures: python wreck_draw.py <folder with f2_N.pkl> <folder with wsN.json> <outdir>   (LDGEN2_DATA and FINE as in wreck_seen.py)
import sys; _t3=sys.argv; sys.argv=[_t3[0],_t3[1],'x','1']
from wreck_seen import *; import wreck_seen as WS
import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.colors import LightSource,to_rgb; from matplotlib.lines import Line2D; from matplotlib.patches import Patch
plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; RED='#8c3232'; BLUE='#2f5f86'; B=[(-999,20,'#efefec'),(20,50,'#d7dde2'),(50,80,'#b9c5d0'),(80,9999,'#95a8ba')]
J={s:json.load(open(f'{_t3[2]}/ws{s}.json'))[0] for s in(1,2,3)}; Q={s:T1.base(s)['d'] for s in J}; V={}
def via(s):   # the walk from the pilot over the pieces to the wreck, against the straight way
    d=Q[s]; n=J[s]['soonest_from_pilot']; pts=[J[s]['pilot']['xz']]+n['chain']['at']+[n['xz']]; id_=lambda p:int((round(p[1])+1000)//2)*d['N']+int((round(p[0])+1000)//2); G=graph(d,cost(d)); T=0; W=[]
    for a,b in zip(pts[:-1],pts[1:]):
        D,R=dijkstra(G,indices=id_(a),return_predecessors=True); k=id_(b); T+=D[k]/60; W+=[(float(d['X'].flat[i]-d['start'][0]),float(d['Z'].flat[i]-d['start'][1])) for i in np.asarray(path(R,k))[::1]] if D[k]<1e9 else []
    return T,W,pts
def maps(out):
    fig=plt.figure(figsize=(10.8,25.6),dpi=100,facecolor='white'); T=fig.text; T(.03,.985,'Where the small wreck lies, and how he is led there',fontsize=25,weight='bold',color=INK,va='center'); T(.03,.971,'New 8 km land, not in the game yet. A map from my counts, not a game picture.',fontsize=16,color=INK,va='center')
    for i,s in enumerate((1,2,3)):
        d=Q[s]; r=J[s]; P=r['pilot']['xz']; o,n=r['today'],r['soonest_from_pilot']; same=o['k']==n['k']; pts=[(0,0),P,o['xz'],n['xz']]; A=np.array(pts); mid=(A.max(0)+A.min(0))/2; W=max((A.max(0)-A.min(0))[0]/2+150,((A.max(0)-A.min(0))[1]/2+(110 if s!=3 else 150))*1.38,430); H=W/1.38; ax=fig.add_axes([.03,.675-i*.3025,.94,.94*10.8/1.38/25.6]); g=W/520
        gx=np.arange(-W,W,g)+mid[0]; gz=np.arange(-H,H,g)+mid[1]; XX,ZZ=np.meshgrid(gx,gz); C=[(ZZ+1000)/2,(XX+1000)/2]; f=lambda F,k=1: map_coordinates(F.astype(float),C,order=k,mode='nearest'); h=f(d['H']); u=h-d['h0']; I=np.zeros(h.shape+(3,))
        for lo,hi,c in B: I[(u>=lo)&(u<hi)]=to_rgb(c)
        I*=(LightSource(315,40).hillshade(h,vert_exag=1.4,dx=g,dy=g)*.55+.55)[...,None]; I[f(d['sl'])>42]=(.36,.33,.31); I[f(d['W']>0)>.5]=to_rgb('#a9c9dc'); ex=(gx[0],gx[-1],gz[0],gz[-1]); ax.imshow(np.clip(I,0,1),extent=ex,origin='lower'); ax.set(xlim=ex[:2],ylim=ex[2:],xticks=[],yticks=[])
        def line(w,c,ls='-',lw=4): w=np.array(w); ax.plot(*w.T,color='white',lw=lw+4); ax.plot(*w.T,color=c,lw=lw,ls=ls)
        t,w,_=V[s]; 
        if not same: line(o['way'],RED,(0,(2,1.2)))
        line(w if n['chain']['pieces'] else n['way'],BLUE)
        def tag(p,t_,mk,c,dy,dx=0): ax.plot(*p,mk,ms=20,mfc=c,mec='white',mew=2.5,zorder=8); ax.annotate(t_,p,(dx,dy),textcoords='offset points',ha='center',va='bottom' if dy>0 else 'top',fontsize=15,weight='bold',color=INK,bbox=dict(fc='white',ec=c,pad=3),zorder=9)
        k=lambda p: 20 if p[1]>=mid[1] else -20
        tag((0,0),'Crash','s',INK,-20 if s!=3 else 20); tag(P,'Pilot','^','#b0741c',-20 if s!=3 else 20,0 if s!=3 else 20)
        if not same: tag(o['xz'],f"Wreck today: {o['min_from_pilot']:.0f} min on",'X',RED,k(o['xz']),-20 if s==2 else 0)
        tag(n['xz'],(f"Wreck: {n['min_from_pilot']:.0f} min on, same place" if same else f"Wreck, my pick: {n['min_from_pilot']:.0f} min on"),'P',BLUE,20,{1:0,2:60,3:0}[s])
        for j,p in enumerate(n['chain']['at']): ax.plot(*p,'o',ms=25,mfc='white',mec=BLUE,mew=3,zorder=7); ax.text(*p,str(j+1),ha='center',va='center',fontsize=15,weight='bold',color=INK,zorder=8)
        b=ex[1]-W*.07-200; zz=ex[2]+H*.1; ax.plot([b,b+200],[zz]*2,color='white',lw=10); ax.plot([b,b+200],[zz]*2,color=INK,lw=5); ax.text(b+100,zz+H*.05,'200 m',ha='center',fontsize=15,weight='bold',bbox=dict(fc='white',ec='none',pad=2))
        ax.text(ex[0]+W*.03,ex[3]-H*.05,f"Seed {s}: "+{0:'no pieces needed',1:'1 piece'}.get(n['chain']['pieces'],f"{n['chain']['pieces']} pieces lead him"),fontsize=19,weight='bold',color=INK,va='top',bbox=dict(fc='white',ec='none',pad=5),zorder=10)
    fig.legend(handles=[Patch(fc=c,ec='#888',label=t) for (_,_,c),t in zip(B,('0 to 20 m up','20 to 50 m','50 to 80 m','over 80 m'))]+[Patch(fc='#5c544f',label='Rock over 42°'),Patch(fc='#a9c9dc',label='Ice'),Line2D([],[],marker='o',ls='',ms=17,mfc='white',mec=BLUE,mew=3,label='A torn piece'),Line2D([],[],color=BLUE,lw=4,label='His way'),Line2D([],[],color=RED,lw=4,ls=(0,(2,1.2)),label='Way today')],loc='lower center',ncol=5,fontsize=14,frameon=False,bbox_to_anchor=(.5,.006)); fig.savefig(out,facecolor='white'); plt.close(fig)
def view(s,e,p,things,wd=1080,hg=520,down=0.,extra=None):   # what a 60 degree, 1080 line picture shows round the wreck: 1 m ground, day fog of the model; no snow, trees or rocks
    d=Q[s]; h=d['raw']; at=lambda x,z: map_coordinates(h,[z+1000,x+1000],order=1,mode='nearest'); ey=float(at(np.array([e[0]]),np.array([e[1]]))[0])+1.7; az0=np.arctan2(p[0]-e[0],p[1]-e[1]); Dp=np.hypot(p[0]-e[0],p[1]-e[1]); pit=np.arctan2(float(at(np.array([p[0]]),np.array([p[1]]))[0])-ey,Dp); f=float(PX); FOG=.80; I=np.full((hg,wd),FOG); Zb=np.full((hg,wd),1e9)
    R=np.r_[np.arange(2,60,.5),np.arange(60,900,1.)]; gz,gx=np.gradient(h); sun=np.array([-.45,.65,.45]); sun/=np.linalg.norm(sun); hz=hg*.55+f*np.tan(pit)-down; fogv=np.vectorize(T1.fog)
    dr=np.array([fogv(x,np.array([0,20,40,60,80,100,130])) for x in R])
    for c in range(wd):
        a=az0+np.arctan((c-wd/2)/f); q=np.cos(a-az0); X=e[0]+np.sin(a)*R; Z=e[1]+np.cos(a)*R; m=(abs(X)<998)&(abs(Z)<998); X,Z,r=X[m],Z[m],R[m]; y=at(X,Z); row=hz-f*(y-ey)/(r*q); nx,nz=at_(gx,X,Z),at_(gz,X,Z); sh=np.clip((-nx*sun[0]+sun[1]-nz*sun[2])/np.sqrt(1+nx**2+nz**2),0,1); base=.42+.5*sh; base[np.degrees(np.arctan(np.hypot(nx,nz)))>48]*=.45
        up=np.clip(y-d['h0'],0,130); v=np.array([np.interp(u_,[0,20,40,60,80,100,130],dr[i]) for i,u_ in zip(np.flatnonzero(m),up)]); col=base*(1-v)+FOG*v; low=hg
        for i in range(len(r)):
            t=max(0,int(row[i]))
            if t<low: I[t:low,c]=col[i]; Zb[t:low,c]=r[i]; low=t
            if low==0: break
    for (px,pz),kind in sorted(things,key=lambda t:-np.hypot(t[0][0]-e[0],t[0][1]-e[1])):
        D=np.hypot(px-e[0],pz-e[1]); a=np.arctan2(px-e[0],pz-e[1])-az0; a=(a+np.pi)%(2*np.pi)-np.pi
        if abs(a)>.6: continue
        g=float(at(np.array([px]),np.array([pz]))[0]); cx=wd/2+f*np.tan(a); cy=hz-f*(g-ey)/(D*np.cos(a)); k=f/D; v=T1.fog(D,g-d['h0']); dark=.14*(1-v)+FOG*v
        poly={'wreck':[[(-5,.0),(-5,3.6),(-3.5,4.2),(3,4.2),(5,3.4),(5,0)],[(2.2,4),(4.6,7.6),(5.4,7.6),(5,3.4)]],'wing':[[(-1,0),(-.4,3.7),(.5,3.3),(1.1,0)]],'chute':[[(-.15,0),(-.1,5),(.1,5),(.15,0)],[(-1.4,2.2),(-.8,4.6),(.8,4.8),(1.3,3),(.4,2)]]}[kind]
        from matplotlib.path import Path; yy,xx=np.mgrid[0:hg,0:wd]
        for pl in poly:
            m=Path([(cx+x*k,cy-y*k) for x,y in pl]).contains_points(np.c_[xx.ravel()+.5,yy.ravel()+.5]).reshape(hg,wd)&(Zb>D-3); I[m]=dark
    if extra: extra(I,Zb,lambda x,y,z:(lambda D,a:(wd/2+f*np.tan(a),hz-f*(y-ey)/(D*np.cos(a)),D))(np.hypot(x-e[0],z-e[1]),(np.arctan2(x-e[0],z-e[1])-az0+np.pi)%(2*np.pi)-np.pi),at)
    return I
def at_(F,X,Z): return map_coordinates(F,[Z+1000,X+1000],order=1,mode='nearest')
def views(out):
    rows=[(2,'today','Seed 2, the wreck today: nothing to see','He looks from the pilot towards it. 739 m, fog hides 92 %.'),(2,'soonest_from_pilot','Seed 2, my pick: in sight, against the sky','From the pilot, 224 m. The hull is 19 lines tall of 1080.'),(1,'soonest_from_pilot','Seed 1: just too faint','From the pilot, 407 m. The hull is 10 lines tall, 39 % clear.'),(3,'soonest_from_pilot','Seed 3, my pick: just too faint','From the pilot, 414 m. The hull is 10 lines tall, 41 % clear.')]
    h=470; Hh=(170+len(rows)*(h+118)+20)/100; fig=plt.figure(figsize=(10.8,Hh),dpi=100,facecolor='white'); T=lambda x,y,t,**k: fig.text(x/1080,1-y/(Hh*100),t,va='center',color=INK,**k); T(32,42,'What he sees from the pilot, in day fog',fontsize=25,weight='bold'); T(32,82,'Drawn by my own script from the new 8 km land. Not the game: no trees, rocks or snowfall.',fontsize=15); T(32,112,'True size: one dot here is one dot on a 1080-line screen. Fog strength is my model.',fontsize=15); T(32,142,'The box shows where the wreck is. The game must not draw it.',fontsize=15)
    for i,(s,w,a,b) in enumerate(rows):
        P=J[s]['pilot']['xz']; n=J[s][w]; I=view(s,P,n['xz'],[(n['xz'],'wreck')],1080,h); y=170+i*(h+118); T(32,y+24,a,fontsize=20,weight='bold'); T(32,y+58,b,fontsize=15.5); ax=fig.add_axes([0,1-(y+82+h)/(Hh*100),1,h/(Hh*100)]); ax.imshow(I,cmap='gray',vmin=0,vmax=1,aspect='auto',interpolation='nearest'); ax.axis('off'); D=np.hypot(n['xz'][0]-P[0],n['xz'][1]-P[1]); k=PX/D; q=max(14,6.5*k); ax.plot([540-q,540+q,540+q,540-q,540-q],[h*.55-8.6*k-6,h*.55-8.6*k-6,h*.55+6,h*.55+6,h*.55-8.6*k-6],color=RED,lw=2)
    fig.savefig(out,facecolor='white'); plt.close(fig)
if __name__=='__main__':
    for s in J: V[s]=via(s); print(s,'over the pieces',round(V[s][0],1),'min; straight',J[s]['soonest_from_pilot']['min_from_pilot'],V[s][2],[round(float(np.hypot(a[0]-b[0],a[1]-b[1]))) for a,b in zip(V[s][2][:-1],V[s][2][1:])],flush=True)
    maps(_t3[3]+'/maps.png'); views(_t3[3]+'/view_from_pilot.png')
