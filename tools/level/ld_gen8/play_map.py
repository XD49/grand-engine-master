# LD-PLAY-MAP-1: one map for the director's first sleeper play, on the game's own land. LDGEN2_DATA=<dumps> python play_map.py <raid dump folder> <raid2.json> <out.png>
import sys,json,math; a_=sys.argv; J=[o for o in json.load(open(a_[2])) if o['land']=='game' and o['seed']==1]; sys.argv=['raid2.py',a_[1],a_[2]]
src=open('tools/level/ld_gen8/raid2.py',encoding='utf8').read(); exec(src[:src.index('F=_y[1]; O=[]')])
import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.colors import LightSource,to_rgb; from matplotlib.lines import Line2D; from matplotlib.patches import Patch
plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; RED='#7a2f2f'
L=Land(f'{a_[1]}/live1_0',-600,-600,1200,1200); X0,X1,Z0,Z1=-500,440,-240,500
g=np.mgrid[Z0:Z1+1,X0:X1+1]; h=L.at(L.h,g[1].ravel(),g[0].ravel()).reshape(g[0].shape); f=lambda F:L.at(F.astype(float),g[1].ravel(),g[0].ravel(),0).reshape(h.shape)>.5
im=np.repeat((LightSource(315,40).hillshade(h,vert_exag=1.6)*.4+.58)[...,None],3,2); im[f(L.ice)]=to_rgb('#a9c9dc'); im[f(L.open)]=to_rgb('#3f6d8c')
W=10.8; mh=W*.96*(Z1-Z0)/(X1-X0); T=1.95; B=2.75; H=T+mh+B; fig=plt.figure(figsize=(W,H),dpi=100); fig.patch.set_facecolor('white'); t=lambda x,y,q,**k: fig.text(x,1-y/H,q,color=k.pop('color',INK),**k)
t(.02,.4,'First sleeper play: go to place 1',fontsize=27,weight='bold',va='center'); t(.02,.85,'Seed 1, on the land the game has today. A map from numbers, not a picture of the game.',fontsize=15,va='center')
fig.legend(handles=[Line2D([],[],marker='o',ls='',ms=14,mfc=RED,mec='white',label='Sleeper'),Line2D([],[],marker='^',ls='',ms=11,mfc=INK,mec='white',label='Dead tree (cutting not tested)'),Patch(fc='#a9c9dc',label='Ice'),Patch(fc='#3f6d8c',label='Open water'),Line2D([],[],color=INK,lw=4,label='His way')],loc='center left',bbox_to_anchor=(.012,1-1.4/H),ncol=4,frameon=False,fontsize=15,handletextpad=.4,columnspacing=1.5)
a=fig.add_axes([.02,B/H,.96,mh/H]); a.imshow(np.clip(im,0,1),origin='lower',extent=(X0,X1,Z0,Z1)); box=dict(fc='white',ec=INK,pad=4)
op_=L.open; L.open=edt_(~op_)<15; D,way,C=routes(L); L.open=op_; w=way(*J[0]['xz']); D_=D  # 15 m clear of open water
a.plot(*w.T,color='white',lw=8); a.plot(*w.T,color=INK,lw=4)
for o in J:
    for p in o['trees_xz']: a.plot(*p,'^',ms=13,mfc=INK,mec='white',mew=1.6,zorder=6)
for o in J:
    x,z=o['xz']; k=o['place']==1; a.plot(x,z,'o',ms=26 if k else 18,mfc=RED,mec='white',mew=3,zorder=7); a.text(x+(-30 if k else 0),z+(24 if k else 30 if o['place']==2 else -30),'PLACE 1' if k else f"Place {o['place']}",fontsize=20 if k else 15,weight='bold',ha='right' if k else 'center',va='center',color=RED if k else INK,bbox=box,zorder=9)
a.plot(0,0,'s',ms=22,mfc=INK,mec='white',mew=3,zorder=8); a.text(0,-36,'CRASH',fontsize=20,weight='bold',ha='center',va='center',bbox=box,zorder=9)
u=np.array([1790.,1322.]); u/=np.hypot(*u); e=np.array([425.,150.]); a.annotate('',e,e-u*85,arrowprops=dict(arrowstyle='-|>,head_width=.6,head_length=1',lw=4,color=INK),zorder=8); a.text(425,55,'To the Watcher,\nabout 2 km',fontsize=15,weight='bold',ha='right',va='center',bbox=box,zorder=9)
a.annotate('',(-465,480),(-465,405),arrowprops=dict(arrowstyle='-|>,head_width=.6,head_length=1',lw=4,color=INK)); a.text(-465,390,'N',fontsize=20,weight='bold',ha='center',va='center')
a.plot([-470,-370],[-215,-215],color='white',lw=11,solid_capstyle='butt'); a.plot([-470,-370],[-215,-215],color=INK,lw=6,solid_capstyle='butt'); a.text(-420,-190,'100 m',fontsize=15,weight='bold',ha='center',va='center',bbox=dict(fc='white',ec='none',pad=2))
a.set(xlim=(X0,X1),ylim=(Z0,Z1),xticks=[],yticks=[])
for i,(k,q) in enumerate([('How far','400 m north, uphill. Cross the creek on the ice, left of the open water.'),('How long','About 5 minutes each way.'),('Wood','Ten dead trees within 100 m. The nearest is 27 m away.'),('Machines','From every side, starting 40 to 55 m from the sleeper.'),('The Watcher','Sees the sleeper and all of his way, from the north-east.')]): y=T+mh+.38+i*.46; t(.02,y,k,fontsize=18,weight='bold',va='center'); t(.2,y,q,fontsize=18,va='center')
fig.savefig(a_[3]); j=np.r_[0,np.cumsum(np.hypot(*np.diff(w,axis=0).T))]; s=np.arange(0,j[-1]); print('way m',j[-1].round(),'min',(D[round((J[0]['xz'][1]+600)/C),round((J[0]['xz'][0]+600)/C)]/60).round(1),'ice m',int((L.at(L.ice.astype(float),np.interp(s,j,w[:,0]),np.interp(s,j,w[:,1]),0)>.5).sum()),'steepest',np.degrees(np.arctan(np.abs((lambda q:q[5:]-q[:-5])(L.at(L.h,np.interp(s,j,w[:,0]),np.interp(s,j,w[:,1])))).max()/5)).round(),'nearest open water',L.at(edt_(~L.open),np.interp(s,j,w[:,0]),np.interp(s,j,w[:,1])).min().round(1))
(sx,sy,sz)=(1798.0,201.4,1192.0); ex,ez=sx-8,sz+130; k=1-65/math.hypot(ex,ez); eye=(ex*k,sy+925,ez*k); print('Watcher sees % of the way',100*np.mean([sight(L,eye,p,q) for p,q in zip(np.interp(s[::5],j,w[:,0]),np.interp(s[::5],j,w[:,1]))]))
