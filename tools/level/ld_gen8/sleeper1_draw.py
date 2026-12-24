# LD-SLEEPER-1, the sheets. python sleeper1_draw.py <folder with sl_N.pkl> <out.png> <title> <seeds...>   One row a world: the walk from the crash, and the ground round the sleeper
import sys,pickle,numpy as np,matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt
from matplotlib.colors import LightSource; from scipy.ndimage import map_coordinates
plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; RED='#7a2f2f'; BL='#3f6f8a'; G='#2f7d4a'; SE=[int(s) for s in sys.argv[4:]]
fig=plt.figure(figsize=(10.8,1.9+5.95*len(SE)),dpi=100); Ht=fig.get_figheight(); fig.patch.set_facecolor('white'); fig.text(.02,1-.45/Ht,sys.argv[3],fontsize=20,weight='bold',color=INK,va='center')
fig.text(.02,1-.8/Ht,'Left: his walk from the crash (dashed). Thick line: the closed cliff. Blue: frozen lake. Dark: out of the Watcher\'s sight.\nRight: the ground round the sleeper, 140 m wide, height lines every half metre. Red ring: machines start here, 40-55 m out.\nThin circle: 25 m, no bank steeper than 20° inside. Blue arrow: from the Watcher. Star: the mast.\nMaps from numbers, not the game. Nothing is built.',fontsize=11.5,color=INK,va='top',linespacing=1.45)
def tag(a,x,y,t,c=INK,**k): a.text(x,y,t,fontsize=11.5,weight='bold',color=c,bbox=dict(fc='white',ec=c,pad=2.5,lw=1),zorder=9,**k)
for n,s in enumerate(SE):
    V=pickle.load(open(f'{sys.argv[1]}/sl_{s}.pkl','rb')); d,r=V['d'],V['r']; c=d['cell']; x0,z0=d['X'][0,0],d['Z'][0,0]; st=np.array(d['start']); H=d['H']; y=1-(1.9+5.95*n)/Ht; w=np.array(r['xz']); way=np.array(r['way'])
    fig.text(.02,y-.22/Ht,f"Seed {s}: {r['walk_min']} minutes from the crash, {r['walk_m']} m of walking",fontsize=14.5,weight='bold',color=INK,va='center')
    for k in(0,1):
        a=fig.add_axes([.02+.49*k,y-5.45/Ht,.47,.47*10.8/Ht]); half=max(np.abs(w).max()/2+120,250) if k==0 else 70; m=w/2 if k==0 else w; step=half/250; g=np.arange(-half,half+step/2,step); XX,ZZ=np.meshgrid(m[0]+g,m[1]+g); J=[(ZZ+st[1]-z0)/c,(XX+st[0]-x0)/c]; f=lambda F,o=1: map_coordinates(F.astype(float),J,order=o,mode='nearest'); h=f(H); ex=(m[0]-half,m[0]+half,m[1]-half,m[1]+half)
        a.imshow(LightSource(315,45).hillshade(h,vert_exag=2,dx=step,dy=step)*.45+.5,cmap='gray',vmin=0,vmax=1,extent=ex,origin='lower'); wet=f(d['W']>0)>.5; o=np.zeros(h.shape+(4,)); o[wet]=(.63,.76,.83,.9); hid=(f(d['land']&~V['vis'])>.5)&~wet; o[hid]=(.33,.36,.42,.45); a.imshow(o,extent=ex,origin='lower'); up=f(d['up'])
        if up.max()>.5>up.min(): a.contour(XX,ZZ,up,[.5],colors=INK,linewidths=3)
        a.set(xlim=ex[:2],ylim=ex[2:],xticks=[],yticks=[]); a.plot(way[:,0],way[:,1],color=INK,lw=2,ls=(0,(3,2)))
        t=np.radians(r['watcher_bearing']); u=np.array((np.sin(t),np.cos(t)))
        if k==0:
            a.plot(0,0,'s',ms=12,color=INK,mec='white',mew=2); a.plot(*w,'o',ms=15,color=RED,mec='white',mew=2,zorder=5); e=lambda p:(p[0],p[1]+half*(.12 if p[1]<=m[1] else -.12)); q=lambda p:np.clip(p,m-half*.72,m+half*.72)
            tag(a,*q(np.array(e((0,0)))),'Crash',ha='center',va='center'); tag(a,*q(np.array(e(w))),'Sleeper',RED,ha='center',va='center'); mt=np.array(V['mast'])-st if '/slt' not in sys.argv[1] else m+9e9
            if (np.abs(mt-m)<half*.93).all(): a.plot(*mt,'*',ms=19,color='white',mec=INK,mew=1.8); tag(a,*q(mt-np.array((0,half*.12))),'Mast',ha='center',va='center')
            b=ex[0]+half*.08; a.plot([b,b+200],[ex[2]+half*.07]*2,color=INK,lw=5,solid_capstyle='butt'); a.text(b+100,ex[2]+half*.1,'200 m',ha='center',va='bottom',fontsize=11.5,weight='bold')
        else:
            q=a.contour(XX,ZZ,h,np.arange(np.floor(h.min()),h.max()+.5,.5),colors='#5b626c',linewidths=.8); an=np.linspace(0,2*np.pi,200); ring=lambda R:(w[0]+R*np.sin(an),w[1]+R*np.cos(an)); a.fill(np.r_[ring(55)[0],ring(40)[0][::-1]],np.r_[ring(55)[1],ring(40)[1][::-1]],color=RED,alpha=.22,lw=0); a.plot(*ring(25),color=INK,lw=1.3)
            for i,o_ in enumerate(r['sides']):
                if o_: b=np.radians(i*30+10); v=np.array((np.sin(b),np.cos(b))); a.annotate('',w+v*30,w+v*42,arrowprops=dict(arrowstyle='-|>',color=RED,lw=2,mutation_scale=16))
            a.plot(*w,'s',ms=13,color=RED,mec='white',mew=2,zorder=6); tag(a,w[0],w[1]-9,'Sleeper',RED,ha='center',va='center'); a.annotate('',w+u*13,w+u*64,arrowprops=dict(arrowstyle='-|>',color=BL,lw=4,mutation_scale=24)); hb=np.radians(r['home_bearing']); P=w+np.array((np.sin(hb),np.cos(hb)))*61; tag(a,*np.clip(P,w-np.array((58,48)),w+58),'Home',ha='center',va='center')
            tag(a,ex[0]+3,ex[2]+4,f"Steepest inside 25 m: {r['steepest25']:.0f}°   Open sides: {r['sides_open']} of 12",va='bottom')
fig.savefig(sys.argv[2])
