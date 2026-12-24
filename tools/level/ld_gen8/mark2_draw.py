# LDGEN2_DATA=<dump> python mark2_draw.py <mark2.pkl> <out.png> : seeds 2 and 3, today's crash and the place that passes
import sys; _a=sys.argv; sys.argv=['x','m','','1']
from mark2 import *; sys.argv=_a
import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt
if __name__=='__main__':
    plt.rcParams.update({'font.family':'Segoe UI','font.size':13}); INK='#22262b'; OLD='#8a5a2b'; NEW='#1f5f8b'; GA='#2f7a4d'; R={(s,i):e for s,i,e in pickle.load(open(_a[1],'rb'))}
    fig,ax=plt.subplots(2,1,figsize=(10.8,19.6)); fig.subplots_adjust(.02,.01,.98,.905,hspace=.1)
    for a,(s,j,cap) in zip(ax,((2,140848,'Seed 2: the crash moves 412 m'),(3,173422,'Seed 3: the crash moves 44 m'))):
        d0,five=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb')); X,Z=d0['X'],d0['Z']; o=np.array(d0['start']); e=R[s,j]; n=np.array(e['xz']); m=(o+n)/2; H=800 if s==2 else 640; x0,z0=m-H; sl=(slice(int((m[1]-H)/d0['cell']),int((m[1]+H)/d0['cell'])),slice(int((m[0]-H)/d0['cell']),int((m[0]+H)/d0['cell'])))
        x,z=X[sl]-o[0],Z[sl]-o[1]; ex=[x.min(),x.max(),z.min(),z.max()]; d=move(d0,j); up=d['up'][sl]; h=d['H'][sl]; ls=matplotlib.colors.LightSource(330,40); a.imshow(ls.shade(h,plt.cm.Greys_r,vmin=h.min()-120,vmax=h.max()+10,vert_exag=1.5,dx=9.8,dy=9.8,blend_mode='soft'),origin='lower',extent=ex); a.contour(x,z,up*1.,levels=[.5],colors=INK,linewidths=3); a.contourf(x,z,(d['W'][sl]>0)*1.,levels=[.5,2],colors=['#a9c4d4'],alpha=.8)
        T_=lambda p,t,c,dx,dy,ha='center':a.annotate(t,p,(p[0]+dx,p[1]+dy),ha=ha,va='center',color=c,weight='bold',fontsize=14,bbox=dict(fc='white',ec=c,pad=4),arrowprops=dict(arrowstyle='-',color=c,lw=1.5))
        for dd,c,w,mk in((move(d0,d0['i0']),OLD,None,'^'),(d,NEW,None,'^')):
            dd['tfoot']=T(dd,dd['i0']); g,_=C8.gates(dd,C8.NG)
            for zz,xx in g:
                p=(X[zz,xx]-o[0],Z[zz,xx]-o[1])
                if ex[0]<p[0]<ex[1] and ex[2]<p[1]<ex[3]: a.plot(*p,mk,ms=17 if c==OLD else 11,color='white' if c==OLD else c,mec=c,mew=2.5)
        w=min((w for w in e['any'] if w[0]<=4 and w[1]<=0 and w[2]>=.9 and w[4]<=4 and w[5]>=250),key=lambda w:w[0]); q=np.array(w[6:8])-o; a.plot(*q,'*',ms=30,color='#e08a1e',mec=INK,mew=1.5); a.plot(0,0,'o',ms=15,color=OLD,mec='white',mew=2); a.plot(*(n-o),'o',ms=15,color=NEW,mec='white',mew=2)
        if s==2: T_((0,0),"today's crash",OLD,-10,-120); T_(n-o,'new crash',NEW,-30,-130); T_(q,f'marked way\n{w[0]:.1f} min on foot',INK,-150,110)
        else: T_((0,0),"today's crash",OLD,-190,-60); T_(n-o,'new crash',NEW,200,-70); T_(q,f'marked way\n{w[0]:.1f} min on foot',INK,190,60)
        E=np.array(d['E'][:2])-n; v=E/np.hypot(*E); b=np.array(((ex[0]+ex[1])/2,(ex[2]+ex[3])/2)); k=min((H-150)/max(abs(v[0]),1e-6),(H-150)/max(abs(v[1]),1e-6)); p=b+v*k; a.annotate('',p+v*110,p,arrowprops=dict(arrowstyle='-|>',lw=4,color='#7a3030')); a.text(*(p-v*45),f'to the Watcher\n{e["watcher"]/1000:.1f} km',ha='center',va='center',color='#7a3030',weight='bold',bbox=dict(fc='white',ec='none',alpha=.85,pad=2))
        a.plot([ex[0]+50,ex[0]+250],[ex[2]+45]*2,color=INK,lw=5); a.text(ex[0]+150,ex[2]+62,'200 m',ha='center',va='bottom',weight='bold',bbox=dict(fc='white',ec='none',pad=2)); a.set_xlim(ex[0],ex[1]); a.set_ylim(ex[2],ex[3]); a.set_xticks([]); a.set_yticks([]); a.set_title(cap,loc='left',size=19,weight='bold',color=INK)
        print(s,w,'gates drawn')
    fig.text(.02,.975,'Where the crash goes when it must see the mast',size=23,weight='bold',color=INK); fig.text(.02,.935,'Thick line: the closed cliff. Star: the marked way up by hand. Blue areas: frozen water.\nTriangles: gates (more lie outside the maps), white with a brown edge for today\'s crash, blue for the new one. North is up.\nMaps from numbers, not the game.',size=14,color=INK,linespacing=1.35); fig.savefig(_a[2],dpi=100,facecolor='white')
