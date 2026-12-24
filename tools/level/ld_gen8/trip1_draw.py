# LD-TRIP-UP-1, the sheets: one per seed, map and warmth over the clock. python trip1_draw.py <folder with f2_N.pkl> <outdir> <seeds...>
import sys; _a=sys.argv; sys.argv=[_a[0],_a[1],'x']
from trip1 import *; import trip1 as T1
import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.colors import LightSource; from matplotlib.lines import Line2D; from matplotlib.patches import Patch
from scipy.ndimage import map_coordinates
plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; RED='#8c3232'; UP='#20242a'; HOME='#5f7f9c'; FIRE='#e07b1a'
CB=[(-999,20,'#efefec'),(20,50,'#d7dde2'),(50,80,'#b9c5d0'),(80,9999,'#95a8ba')]
def traced(z):
    z.tr=[]; o=z.tick
    def tick(h,c,dt,heat=0,cut=0): o(h,c,dt,heat,cut); z.tr.append((z.t/60,z.w,z.hp,h))
    z.tick=tick; return z
def sheet(s,out):
    q=base(s); d=q['d']; r=one(s); st_=np.array(d['start']); c=d['cell']; b0=T1.body; T1.body=lambda *a,**k: traced(b0(*a,**k))
    o=pickle.load(open(f'{_a[1]}/f2_{s}.pkl','rb'))['o']; up=d['H']-d['h0']; kp,kw=o['pilot']['k'],o['wreck']['k']; D,R=dijkstra(graph(d,cost(d,hands=HANDS)),indices=[d['i0'],kp],return_predecessors=True); D=D/60
    L=[leg(D[0],up,path(R[0],kp)),leg(D[1],up,path(R[1],kw)),leg(D[0],up,path(R[0],kw))]; z,_=walk(L); up1=list(z.tr); T1.body=b0
    e=TA.S(f's{s}',10,-99,'average',(2,real(20))); nt=[(20+t,w,hp) for t,w,hp in e['tr']]; y=traced(body('suit',1.2,1.,30.,e['w'],e['hp'])); y.go(L[2][::-1],9); dn=y.tr
    P=np.array([p for w in r['ways'] for p in w]); mid=(P.max(0)+P.min(0))/2; W=max((P.max(0)-P.min(0)).max()/2*1.0+170,430); Hh=W*.8
    fig=plt.figure(figsize=(10.8,17.2),dpi=100,facecolor='white'); T=fig.text
    T(.03,.978,f'First trip up, seed {s}',fontsize=27,weight='bold',color=INK,va='center'); T(.03,.955,'Counted on the new 8 km land (1 m ground). Not in the game yet, not played.',fontsize=15,color=INK,va='center')
    a=fig.add_axes([.03,.955-.02-.94*10.8*.8/17.2,.94,.94*10.8*.8/17.2]); g=W/520; gx=np.arange(-W,W,g)+mid[0]; gz=np.arange(-Hh,Hh,g)+mid[1]; XX,ZZ=np.meshgrid(gx,gz); J=[(ZZ+st_[1]-d['Z'][0,0])/c,(XX+st_[0]-d['X'][0,0])/c]; f=lambda F,k=1: map_coordinates(F.astype(float),J,order=k,mode='nearest'); h=f(d['H']); u=h-d['h0']; I=np.zeros(h.shape+(3,))
    for lo,hi,col in CB: I[(u>=lo)&(u<hi)]=matplotlib.colors.to_rgb(col)
    I*=(LightSource(315,40).hillshade(h,vert_exag=1.4,dx=g,dy=g)*.55+.55)[...,None]; I[f(d['sl'])>42]=(.36,.33,.31); I[f(d['W']>0)>.5]=matplotlib.colors.to_rgb('#a9c9dc'); ex=(gx[0],gx[-1],gz[0],gz[-1]); a.imshow(np.clip(I,0,1),extent=ex,origin='lower')
    for w,col,ls in((r['ways'][2],HOME,(0,(2.5,1.5))),(r['ways'][0],UP,'-'),(r['ways'][1],UP,'-')): x=np.array(w); a.plot(*x.T,color='white',lw=8); a.plot(*x.T,color=col,lw=4,ls=ls)
    def tag(xy,t,mk,col,dy):
        a.plot(*xy,mk,ms=22,mfc=col,mec='white',mew=2.5,zorder=8); a.annotate(t,xy,(0,dy),textcoords='offset points',ha='center',va='bottom' if dy>0 else 'top',fontsize=16,weight='bold',color=INK,bbox=dict(fc='white',ec=col,pad=3),zorder=9)
    k=1 if r['pilot']['xz'][1]>0 or r['wreck']['xz'][1]<0 else -1
    tag((0,0),'Crash','s',INK,-20*k); tag(r['pilot']['xz'],f"Pilot, mast: {r['pilot']['up']} m up",'^',RED,20 if r['pilot']['xz'][1]>=0 else -20); tag(r['wreck']['xz'],f"Small wreck: {r['wreck']['up']} m up",'P',INK,22 if r['wreck']['xz'][1]>=0 else -22)
    b=mid[0]-W*.95; zz=mid[1]-Hh*.92; a.plot([b,b+200],[zz]*2,color='white',lw=10); a.plot([b,b+200],[zz]*2,color=INK,lw=5); a.text(b+100,zz+W*.03,'200 m',ha='center',fontsize=15,weight='bold',bbox=dict(fc='white',ec='none',pad=2)); a.set(xlim=ex[:2],ylim=ex[2:],xticks=[],yticks=[])
    y0=.955-.02-.94*10.8*.8/17.2; fig.legend(handles=[Patch(fc=c_,ec='#888',label=t) for (_,_,c_),t in zip(CB,('0 to 20 m up','20 to 50 m','50 to 80 m','over 80 m'))]+[Patch(fc='#5c544f',label='Rock over 42°'),Patch(fc='#a9c9dc',label='Ice'),Line2D([],[],color=UP,lw=4,label='The way up'),Line2D([],[],color=HOME,lw=4,ls=(0,(2.5,1.5)),label='The way home')],loc='upper center',bbox_to_anchor=(.5,y0-.002),ncol=4,fontsize=13.5,frameon=False,handlelength=1.6)
    x1=max(t for t,*_ in dn); a=fig.add_axes([.09,.17,.88,y0-.075-.17-.03]); T(.03,y0-.062,'Warmth over the clock: a night by the fire in the wreck, home the next day',fontsize=16,weight='bold',color=INK,va='center')
    a.axvspan(20,30,color='#c9ced4',lw=0); a.text(25,50,'night',ha='center',va='center',fontsize=15,color=INK)
    m=np.array([(t,w,h_) for t,w,_,h_ in up1]+[(t,w,np.nan) for t,w,_ in nt]+[(t,w,h_) for t,w,_,h_ in dn]); hh=np.where(np.isnan(m[:,2]),L[1][-1][0],m[:,2]); a.fill_between(m[:,0],0,hh,color='#b9c5d0',lw=0,alpha=.8); a.plot(m[:,0],m[:,1],color=RED,lw=3.5)
    pa,wa=r['pilot_arrive'],r['wreck_arrive']; dy=7
    for x,t,yy in((pa['minute'],f"pilot {pa['clock']}",116),(wa['minute'],f"wreck {wa['clock']}",127 if wa['minute']>13 else 116),(x1,'home',116)): a.plot([x,x],[0,yy-4],color=INK,lw=1.4,ls=':'); a.text(x,yy,t,ha='center' if x<x1-2 else 'right',va='center',fontsize=14,weight='bold',color=INK)
    for x in(wa['minute'],20+real(20)): a.plot(x,6,'^',ms=17,color=FIRE,mec='white',mew=1.5,zorder=9)
    a.set(xlim=(0,x1+.6),ylim=(0,136),yticks=[0,50,100],xticks=[t for t in(0,5,10,15,20,25,30,35,40) if t<=x1+.5]); a.set_xticklabels([ck(t) if t<=30 else ck(t-30) for t in a.get_xticks()]); a.tick_params(labelsize=13.5)
    for sp in('top','right'): a.spines[sp].set_visible(False)
    fig.legend(handles=[Line2D([],[],color=RED,lw=3.5,label='Warmth, 0 to 100'),Patch(fc='#b9c5d0',label='Metres above the crash'),Line2D([],[],marker='^',ls='',ms=14,color=FIRE,label='Fire: 2 pieces, then 8')],loc='center',bbox_to_anchor=(.5,.133),ncol=3,fontsize=14,frameon=False)
    hsd=r['home_same_day']; w=r['walk_min']
    T(.03,.108,f"To the pilot {w[0]:.0f} min, on to the wreck {w[1]:.0f} min, home {w[2]:.0f} min.",fontsize=17,color=INK,va='center'); T(.03,.083,f"Up and home in one go: {hsd['total']:.0f} min, "+('he is home before dark.' if hsd['total']<=20 and not hsd['dead'] else 'but the day has 20. He dies on the way home.' if hsd['dead'] else 'he is home after dark, alive.'),fontsize=17,weight='bold',color=INK,va='center')
    T(.03,.058,f"To reach the wreck before dark he must leave by {r['latest_start_for_the_wreck']}.",fontsize=17,color=INK,va='center'); T(.03,.033,f"In made clothes only he dies on the way up at {r['no_suit']['dead']}.",fontsize=17,color=INK,va='center'); fig.savefig(out); plt.close(fig)
if __name__=='__main__':
    for s in map(int,_a[3:]): sheet(s,f'{_a[2]}/trip_seed{s}.png')
