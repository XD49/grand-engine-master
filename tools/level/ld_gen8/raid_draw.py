# LD-RAID-GROUND-1 sheets, one a seed and land. LDGEN2_DATA=<dumps> python raid_draw.py <raid dump folder> <raid2.json> <out folder>
import sys,json,math; a_=sys.argv; J=json.load(open(a_[2])); sys.argv=['raid2.py',a_[1],a_[2]]; import os
src=open('tools/level/ld_gen8/raid2.py',encoding='utf8').read(); exec(src[:src.index('F=_y[1]; O=[]')])
import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.colors import LightSource,to_rgb; from matplotlib.patches import Wedge,Circle,Patch; from matplotlib.lines import Line2D
plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; RED='#7a2f2f'; G='#5d6670'; R=130
NOTE=json.load(open(a_[3]+'/notes.json',encoding='utf8'))
def sheet(land,s):
    P=[o for o in J if o['land']==land and o['seed']==s]; top,hh=2.75,6.05; Ht=top+hh*3+.1; fig=plt.figure(figsize=(10.8,Ht),dpi=100); fig.patch.set_facecolor('white'); t=lambda x,y,q,**k: fig.text(x,1-y/Ht,q,color=k.pop('color',INK),**k)
    t(.02,.42,f"Seed {s}: three places for the first fight",fontsize=24,weight='bold',va='center'); t(.02,.78,("The land the crash world runs in the game today." if land=='game' else "The new round 8 km land. It is NOT in the game yet.")+"\nMaps from numbers, not pictures of the game. North is up. Each map is 260 m wide.",fontsize=14.5,va='top',linespacing=1.35)
    fig.legend(handles=[Line2D([],[],marker='o',ls='',ms=14,mfc=RED,mec='white',label='The sleeper'),Line2D([],[],marker='o',ls='',ms=9,mfc=INK,mec='white',label='Dead tree'),Line2D([],[],color=INK,lw=2.6,ls=(0,(3,1.6)),label='His way home'),Patch(fc='#a9c9dc',label='Ice'),Patch(fc='#3f6d8c',label='Open water'),Patch(fc='#6f9a78',label='He sees them at 40 m or more'),Patch(fc='#c9a24a',label='Only nearer than 40 m')],loc='upper left',bbox_to_anchor=(.012,1-1.55/Ht),ncol=4,frameon=False,fontsize=13.5,handletextpad=.4,columnspacing=1.2)
    for n,o in enumerate(P):
        if land=='game': L=Land(f'{a_[1]}/live{s}_0',-600,-600,1200,1200); L.T=L.T-[8,-130]
        else: L=Land(f'{a_[1]}/g{s}_{n}',*BOX[s][n])
        x,z=o['xz']; y=top+hh*n; v=np.arange(-R,R+.1,.5); X,Z=np.meshgrid(v,v); h=L.at(L.h,(x+X).ravel(),(z+Z).ravel()).reshape(X.shape)
        im=np.repeat((LightSource(315,40).hillshade(h,vert_exag=1.6,dx=.5,dy=.5)*.45+.52)[...,None],3,2); f=lambda F:L.at(F.astype(float),(x+X).ravel(),(z+Z).ravel(),0).reshape(X.shape)>.5; im[f(L.ice)]=to_rgb('#a9c9dc'); im[f(L.open)]=to_rgb('#3f6d8c')
        a=fig.add_axes([.02,1-(y+5.85)/Ht,5.8/10.8,5.8/Ht]); a.imshow(np.clip(im,0,1),origin='lower',extent=(-R,R,-R,R)); lv=np.arange(math.floor(h.min()/5)*5,h.max(),5); a.contour(X,Z,h,levels=lv,colors=G,linewidths=.7,alpha=.7)
        for d in o['dirs']: a.add_patch(Wedge((0,0),55,85-d['a'],95-d['a'],width=7,fc={'open':'#6f9a78','ice':'#6f9a78'}.get(d['state'],'#3f6d8c') if d['first']>=40 or d['cost'] is None else '#c9a24a',ec='none',alpha=.9))
        for r in(60,100): a.add_patch(Circle((0,0),r,fill=False,ec=INK,lw=1.2,ls=':')); a.text(-r*.71,-r*.71,f'{r} m',fontsize=12.5,ha='center',va='center',bbox=dict(fc='white',ec='none',pad=1.5,alpha=.85))
        w=np.array(o['way'])-[x,z]; a.plot(*w.T,color='white',lw=5); a.plot(*w.T,color=INK,lw=2.6,ls=(0,(3,1.6))); q=np.hypot(*w.T); e=w[np.flatnonzero(q>=118)[-1]]; a.text(*np.clip(e,[-92,-116],[92,116]),'To the crash',fontsize=13.5,weight='bold',ha='center',va='center',bbox=dict(fc='white',ec=INK,pad=3),zorder=8)
        for p in o['trees_xz']: a.plot(p[0]-x,p[1]-z,'o',ms=9,mfc=INK,mec='white',mew=1.4,zorder=6)
        a.plot(0,0,'o',ms=17,mfc=RED,mec='white',mew=2.4,zorder=7); a.set(xlim=(-R,R),ylim=(-R,R),xticks=[],yticks=[]); [b.set_color(INK) for b in a.spines.values()]
        N=NOTE[land][str(s)][n]; X0=.575; t(X0,y+.3,f"Place {n+1}: {N[0]}",fontsize=18,weight='bold',va='center',color=RED if 'PICK' in N[0] else INK)
        ways='from all sides' if o['dirs_water']+o['dirs_steep']==0 else f"from {36-o['dirs_water']-o['dirs_steep']} of 36 directions"; ice=f"\n{o['dirs_ice']} of 36 directions cross ice" if o['dirs_ice'] else ''
        F=[('Wood',f"Nearest tree {o['tree_near']} m\n{o['trees60']} within 60 m, {o['trees100']} within 100 m"),('Machines',f"Can come {ways}{ice}\n"+(f"{o['late_dirs']} of 36 seen late, one at {o['first_min']} m" if o['late_dirs'] else f"All seen at {o['first_min']} m or more")),('Way home',f"{o['home_m']} m, {o['home_min']} min, steepest {o['way_steep']}°\nIce {o['way_ice']} m"+(f", OPEN WATER {o['way_water']} m" if o['way_water'] else ', no open water')),('Watcher',f"Sees the place and {o['watcher_way']}% of the way"),('Ground check',N[2])]
        yy=y+.72
        for k,q in F: t(X0,yy,k,fontsize=13,color=G,weight='bold',va='top'); t(X0,yy+.24,q,fontsize=15,va='top',linespacing=1.25); yy+=.36+.28*(q.count('\n')+1)+.06
        t(X0,yy+.06,N[1],fontsize=15,va='top',style='italic',linespacing=1.25)
    fig.savefig(f"{a_[3]}/{'game_today' if land=='game' else 'new_8km'}_seed{s}.png"); plt.close(fig)
for land in('game','new'):
    for s in(1,2,3): sheet(land,s)
