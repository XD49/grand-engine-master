# LD-SLEEPER-1 version 3, the sheet. python sleeper2_draw.py <folder with s3_N.pkl> <out.png> <seeds...>
import sys,pickle,numpy as np,matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.lines import Line2D; from matplotlib.patches import Patch
from matplotlib.colors import LightSource; from scipy.ndimage import map_coordinates
plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; RED='#7a2f2f'; W=1050.; SE=[int(s) for s in sys.argv[3:]]; hh=8.6; top=2.35
fig=plt.figure(figsize=(10.8,top+hh*len(SE)),dpi=100); Ht=fig.get_figheight(); fig.patch.set_facecolor('white'); t=lambda x,y,s,**k: fig.text(x,1-y/Ht,s,color=INK,**k)
t(.02,.42,'Many places for sleepers, from one rule',fontsize=22,weight='bold',va='center'); t(.02,.75,'The circle is 1 km from the crash. Nothing marks a place in the game.\nMaps from numbers, not the game. Nothing is built.',fontsize=13,va='top',linespacing=1.4)
fig.legend(handles=[Line2D([],[],marker='o',ls='',ms=15,mfc=RED,mec='white',mew=2,label='The three places for the first proof'),Line2D([],[],marker='o',ls='',ms=9,mfc='white',mec=RED,mew=2,label='Other good places'),Line2D([],[],color=INK,lw=2.2,ls=(0,(3,2)),label='His way there'),Patch(fc='#a9c9dc',label='Frozen lake')],loc='upper left',bbox_to_anchor=(.012,1-1.35/Ht),ncol=2,fontsize=13,frameon=False)
for n,s in enumerate(SE):
    V=pickle.load(open(f'{sys.argv[1]}/s3_{s}.pkl','rb')); d=V['d']; c=d['cell']; st=np.array(d['start']); x0,z0=d['X'][0,0],d['Z'][0,0]; step=W/520; y=1-(top+hh*n)/Ht; XX,ZZ=np.meshgrid(np.arange(-W,W,step),np.arange(-W*.75,W*.75,step)); f=lambda F,o=1: map_coordinates(F.astype(float),[(ZZ+st[1]-z0)/c,(XX+st[0]-x0)/c],order=o,mode='nearest'); h=f(d['H']); up=h-d['h0']
    I=np.repeat((LightSource(315,40).hillshade(h,vert_exag=1.4,dx=step,dy=step)*.5+.5-np.clip(up,0,250)/250*.22)[...,None],3,2); I[f(d['W']>0)>.5]=matplotlib.colors.to_rgb('#a9c9dc'); a=fig.add_axes([.02,y-8.35/Ht,.96,.96*10.8*.75/Ht]); a.imshow(np.clip(I,0,1),extent=(-W,W,-W*.75,W*.75),origin='lower'); P=lambda k:(d['X'].flat[k]-st[0],d['Z'].flat[k]-st[1]); an=np.linspace(0,2*np.pi,300); a.plot(1000*np.cos(an),1000*np.sin(an),color=INK,lw=1.4)
    for p in V['pr']: q=np.array([P(k) for k in p]); a.plot(*q.T,color=INK,lw=2.4,ls=(0,(3,2)))
    near=[k for k in V['K'] if min(np.hypot(*np.subtract(P(k),P(v))) for v in V['V'])>=100]; near=[k for k in near if abs(P(k)[0])<W*.98 and abs(P(k)[1])<W*.73]
    for k in near: a.plot(*P(k),'o',ms=9,mfc='white',mec=RED,mew=2)
    for k in V['V']: a.plot(*P(k),'o',ms=18,mfc=RED,mec='white',mew=2.4,zorder=5)
    a.plot(0,0,'s',ms=15,color=INK,mec='white',mew=2.2,zorder=6); a.text(0,-W*.062,'Crash',ha='center',va='center',fontsize=14,weight='bold',bbox=dict(fc='white',ec=INK,pad=3),zorder=7); a.set(xlim=(-W,W),ylim=(-W*.75,W*.75),xticks=[],yticks=[]); b=-W*.96; a.plot([b,b+300],[-W*.70]*2,color=INK,lw=5,solid_capstyle='butt'); a.text(b+150,-W*.67,'300 m',ha='center',va='bottom',fontsize=13,weight='bold',bbox=dict(fc='white',ec='none',pad=1.5))
    D=np.hypot(*np.array([P(k) for k in V['K']]).T); t(.02,top+hh*n+.13,f'Seed {s}: {(D<=1000).sum()} places within 1 km, {len(D)} on the whole map',fontsize=17,weight='bold',va='center')
fig.savefig(sys.argv[2])
