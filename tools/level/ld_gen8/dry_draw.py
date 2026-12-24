# LD-PLAY-MAP-3: one map per seed, the dry way a person would take to each of the three sleeper places. python dry_draw.py <dump folder> <list.txt> <out folder> <facts.json> seed...
import sys,json,math,numpy as np; sys.path.insert(0,'tools/level/ld_gen8'); import dry1 as d
import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.colors import LightSource,to_rgb; from matplotlib.lines import Line2D; from matplotlib.patches import Patch; from scipy.ndimage import distance_transform_edt as edt
plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; RED='#7a2f2f'; F_,L_,O_,J_=sys.argv[1:5]; T={int(l.split()[0]):l.split() for l in open(L_) if l[0].isdigit()}; N=d.N0; OUT=[]
for s in map(int,sys.argv[5:]):
    L=d.land(f'{F_}/live{s}_0.bin'); H=L['h']; away=edt(~L['open']) if L['open'].any() else np.full(H.shape,999.); v=T[s][3:]; sl=np.degrees(np.arctan(np.hypot(*np.gradient(L['raw'])))); P=[]
    for k in range(3):
        x,z=float(v[k*6]),float(v[k*6+1]); W=None
        for keep in (15,10,5,3):
            ok=(away>=keep)&((sl<=40)|L['ice'])
            if s==1 and k==0: ok=ok.copy(); ok[N//2+130:N//2+230,N//2-5:]=False   # left of the open water: the crossing he sees first, 20 m of ice and not 50 m of lake
            d.TAN=math.tan(math.radians(35)); _,p=d.solve(H,ok,1); W=d.way(p,x,z)
            if W is not None: break
        d.TAN=math.tan(math.radians(22)); m_=np.ones(H.shape,bool); m_[(W[:,1]+N/2).astype(int),(W[:,0]+N/2).astype(int)]=False; W=d.pull(H,ok&(~L['ice']|(edt(m_)<6)),W); q=d.facts(L,W); l,X,Z=d.sample(W); ic=d.at(L['ice'],X,Z,0)>.5; e=np.flatnonzero(np.diff(np.r_[0,ic.astype(int),0])); runs=[(int(a),int(b)) for a,b in zip(e[::2],e[1::2]) if b-a>3]
        P.append(dict(seed=s,place=k+1,xz=[x,z],up=round(float(d.at(L['raw'],x,z)[0]-d.at(L['raw'],0,0)[0]),1),keep=keep,line_m=round(math.hypot(x,z)),line_open_m=d.facts(L,np.array([[0,0],[x,z]]))['open_m'],ice_from_to=runs,ice_at=[[round(float(X[(a+b)//2])),round(float(Z[(a+b)//2]))] for a,b in runs],way=[[round(float(a),1),round(float(b),1)] for a,b in W],**q)); print({a:b for a,b in P[-1].items() if a!='way'},flush=True)
    OUT+=P; pts=np.array([[0,0]]+[p['xz'] for p in P]); X0,Z0=pts.min(0)-90; X1,Z1=pts.max(0)+90; m=(960-(X1-X0))/2; 
    if m>0: X0-=m; X1+=m
    X0,Z0=max(X0,-N/2),max(Z0,-N/2); X1,Z1=min(X1,N/2-1),min(Z1,N/2-1); c=np.s_[int(Z0+N/2):int(Z1+N/2)+1,int(X0+N/2):int(X1+N/2)+1]
    im=np.repeat((LightSource(315,40).hillshade(H[c],vert_exag=1.6)*.4+.58)[...,None],3,2); im[L['ice'][c]]=to_rgb('#a9c9dc'); im[(L['open'])[c]]=to_rgb('#24506e'); im[(sl>40)[c]&~L['ice'][c]&~L['open'][c]]=to_rgb('#8b8078')
    W=10.8; mh=W*.96*(Z1-Z0)/(X1-X0); t0=1.95; B=2.0; HH=t0+mh+B; fig=plt.figure(figsize=(W,HH),dpi=100); fig.patch.set_facecolor('white'); t=lambda x,y,q,**k: fig.text(x,1-y/HH,q,color=INK,**k)
    t(.02,.4,f'Seed {s}: the dry way to each sleeper',fontsize=27,weight='bold',va='center'); t(.02,.85,'On the land the game has today. A map from numbers, not a picture of the game.',fontsize=16,va='center')
    fig.legend(handles=[Line2D([],[],color=INK,lw=4,label='His way'),Line2D([],[],marker='D',ls='',ms=12,mfc='white',mec=INK,mew=3,label='Walks on ice here'),Line2D([],[],color=INK,lw=2,ls=':',label='Straight line'),Patch(fc='#a9c9dc',label='Ice'),Patch(fc='#24506e',label='Open water'),Patch(fc='#8b8078',label='Too steep to climb (over 40°)')],loc='center left',bbox_to_anchor=(.012,1-1.4/HH),ncol=3,frameon=False,fontsize=15,handletextpad=.4,columnspacing=1.5)
    a=fig.add_axes([.02,B/HH,.96,mh/HH]); a.imshow(np.clip(im,0,1),origin='lower',extent=(X0,X1,Z0,Z1)); box=dict(fc='white',ec=INK,pad=4)
    for p in P:
        w=np.array(p['way']); a.plot([0,p['xz'][0]],[0,p['xz'][1]],':',color=INK,lw=2.2); a.plot(*w.T,color='white',lw=8,solid_joinstyle='round'); a.plot(*w.T,color=INK,lw=4,solid_joinstyle='round')
        for q in p['ice_at']: a.plot(*q,'D',ms=14,mfc='white',mec=INK,mew=3,zorder=6)
    for p in P: x,z=p['xz']; a.plot(x,z,'o',ms=24,mfc=RED,mec='white',mew=3,zorder=7); up=z>-60; a.text(np.clip(x,X0+75,X1-75),z+(38 if up else -38),f"Place {p['place']}",fontsize=19,weight='bold',ha='center',va='center',color=RED,bbox=box,zorder=9)
    a.plot(0,0,'s',ms=20,mfc=INK,mec='white',mew=3,zorder=8); a.text(-95,0,'CRASH',fontsize=19,weight='bold',ha='center',va='center',bbox=box,zorder=9)
    a.annotate('',(X1-35,Z1-15),(X1-35,Z1-90),arrowprops=dict(arrowstyle='-|>,head_width=.6,head_length=1',lw=4,color=INK)); a.text(X1-35,Z1-108,'N',fontsize=20,weight='bold',ha='center',va='center'); a.plot([X0+25,X0+125],[Z0+20]*2,color=INK,lw=6,solid_capstyle='butt'); a.text(X0+75,Z0+42,'100 m',fontsize=15,weight='bold',ha='center',va='center',bbox=dict(fc='white',ec='none',pad=2)); a.set(xlim=(X0,X1),ylim=(Z0,Z1),xticks=[],yticks=[])
    for i,p in enumerate(P): y=t0+mh+.38+i*.5; u=p['up']; t(.02,y,f"Place {p['place']}",fontsize=18,weight='bold',va='center'); t(.13,y,f"{p['m']} m, about {p['min']:.1f} minutes, {abs(u):.0f} m {'up' if u>0 else 'down'}. "+(f"{p['ice_m']} m on ice." if p['ice_m'] else 'No ice.')+(f" The straight line has {p['line_open_m']} m of open water." if p['line_open_m'] else ''),fontsize=16.5,va='center')
    fig.savefig(f'{O_}/dry_ways_seed{s}.png'); plt.close(fig)
json.dump(dict(land="The land the game's crash world runs on 24 Dec 2026. NOT the 8 km land.",units='metres from the crash, x east, z north; min = my guess at 1.7 m/s on the flat',ways=OUT),open(J_,'w'),indent=0)
