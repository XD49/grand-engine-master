# LD-CLIFF-FREE-1, the sheet. python free1_draw.py <folder with f2_N.pkl of free2.py> <out.png> <half width m> <seeds...>
import sys,pickle,numpy as np,matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.lines import Line2D; from matplotlib.patches import Patch
from matplotlib.colors import LightSource; from scipy.ndimage import map_coordinates,gaussian_filter
plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; W=float(sys.argv[3]); SE=[int(s) for s in sys.argv[4:]]; ROCK=(.36,.33,.31,1); RED='#8c3232'
CB=[(-999,20,'#efefec','0 to 20 m above the crash: anyone'),(20,50,'#d7dde2','20 to 50 m: made clothes'),(50,80,'#b9c5d0','50 to 80 m: the edge'),(80,125,'#95a8ba','80 to 125 m: the suit'),(125,9999,'#6f8399','over 125 m: he needs a fire on the way')]
hh=8.6; top=3.75; fig=plt.figure(figsize=(10.8,top+hh*len(SE)),dpi=100); Ht=fig.get_figheight(); fig.patch.set_facecolor('white'); fig.text(.02,1-.45/Ht,'Cliffs where the land is steep, finds on the rock',fontsize=22,weight='bold',color=INK,va='center')
fig.text(.02,1-.8/Ht,f'Plain seeds, {2*W/1000:.0f} km wide. Nothing is planned: no line, no gate, no marked way.\nMaps from numbers, not the game. Nothing is built.',fontsize=13,color=INK,va='top',linespacing=1.4)
hd=[Patch(fc=c,ec='#888',label=t) for _,_,c,t in CB]+[Patch(fc=ROCK,label='Rock: steeper than 42°, he must climb'),Patch(fc='#a9c9dc',label='Frozen lake'),Line2D([],[],marker='o',ls='',ms=11,mfc='#f1ead2',mec=INK,mew=1.8,label='Find on the rock, bare hands'),Line2D([],[],marker='D',ls='',ms=10,mfc='white',mec=INK,mew=1.8,label='Find on the rock, climbing gear'),Line2D([],[],color=RED,lw=3,label='Made clothes: there and back ends here'),Line2D([],[],color=RED,lw=3,ls=(0,(3,1.5)),label='Flight suit: there and back ends here'),Line2D([],[],marker='^',ls='',ms=14,mfc=RED,mec='white',mew=2,label='Pilot with the suit, and the mast'),Line2D([],[],marker='P',ls='',ms=14,mfc=INK,mec='white',mew=2,label='Small wreck')]
fig.legend(handles=hd,loc='upper left',bbox_to_anchor=(.012,1-1.42/Ht),ncol=2,fontsize=12,frameon=False,handlelength=1.6,columnspacing=1.6)
for n,s in enumerate(SE):
    V=pickle.load(open(f'{sys.argv[1]}/f2_{s}.pkl','rb')); d=V['d']; c=d['cell']; st=np.array(d['start']); x0,z0=d['X'][0,0],d['Z'][0,0]; step=W/520; y=1-(top+hh*n)/Ht; gx=np.arange(-W,W,step); gz=np.arange(-W*.75,W*.75,step); XX,ZZ=np.meshgrid(gx,gz); J=[(ZZ+st[1]-z0)/c,(XX+st[0]-x0)/c]; f=lambda F,o=1: map_coordinates(F.astype(float),J,order=o,mode='nearest'); h=f(d['H']); up=h-d['h0']
    I=np.zeros(h.shape+(3,)); 
    for lo,hi,col,_ in CB: I[(up>=lo)&(up<hi)]=matplotlib.colors.to_rgb(col)
    I*=(LightSource(315,40).hillshade(h,vert_exag=1.4,dx=step,dy=step)*.55+.55)[...,None]; I[f(d['sl'])>42]=ROCK[:3]; I[f(d['W']>0)>.5]=matplotlib.colors.to_rgb('#a9c9dc'); F=[q for q in V['F']]
    a=fig.add_axes([.02,y-8.35/Ht,.96,.96*10.8*.75/Ht]); a.imshow(np.clip(I,0,1),extent=(-W,W,-W*.75,W*.75),origin='lower'); k=0
    for q in F:
        px,pz=d['X'][q['i'],q['j']]-st[0],d['Z'][q['i'],q['j']]-st[1]
        if abs(px)<W*.99 and abs(pz)<W*.74: k+=1; a.plot(px,pz,'o' if q['hands'] else 'D',ms=9 if q['hands'] else 8,mfc='#f1ead2' if q['hands'] else 'white',mec=INK,mew=1.2 if q['hands'] else 1.7)
    o=V['o']; inside=V['T']<=15
    for lev,ls in((2.5,'-'),(1.5,(0,(3,1.5)))):
        m=gaussian_filter((f(np.where(inside,V['reach'],0),0)>lev).astype(float),9); a.contour(gx,gz,m,levels=[.5],colors=[RED],linewidths=2.6,linestyles=[ls])
    for key,mk,co,nm in(('pilot','^',RED,'Pilot, mast'),('wreck','P',INK,'Small wreck')):
        p=o[key]
        if p: q=np.array(p['way']); a.plot(*q.T,color='white',lw=4.5); a.plot(*q.T,color=INK,lw=2,ls=(0,(3,2))); a.plot(*p['xz'],mk,ms=19,mfc=co,mec='white',mew=2.2,zorder=8); a.text(p['xz'][0],p['xz'][1]+W*.045,f"{nm}\n{p['t']:.0f} min, {p['up']} m up",ha='center',va='bottom',fontsize=12.5,weight='bold',linespacing=1.1,bbox=dict(fc='white',ec=co,pad=2.5),zorder=9)
    a.plot(0,0,'s',ms=14,color=INK,mec='white',mew=2.2); a.annotate('Crash',(0,0),(0,-W*.055),ha='center',va='center',fontsize=14,weight='bold',bbox=dict(fc='white',ec=INK,pad=3)); a.set(xlim=(-W,W),ylim=(-W*.75,W*.75),xticks=[],yticks=[]); b=-W*.96; a.plot([b,b+500],[-W*.70]*2,color='white',lw=9,solid_capstyle='butt'); a.plot([b,b+500],[-W*.70]*2,color=INK,lw=5,solid_capstyle='butt'); a.text(b+250,-W*.67,'500 m',ha='center',va='bottom',fontsize=13,weight='bold',bbox=dict(fc='white',ec='none',pad=1.5))
    fig.text(.02,y-.13/Ht,f"Seed {s}: {o['find10']} finds within 10 minutes, {o['find15']} within 15",fontsize=17,weight='bold',color=INK,va='center')
fig.savefig(sys.argv[2])
