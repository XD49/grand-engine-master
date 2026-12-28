# python test2_draw.py <cut1.npz> <test2.npz> <report dir> <stills dir> : the pictures of LD-CLIFF-TEST-2
import sys,numpy as np,matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.patches import Rectangle,Polygon; import test2; from test2 import *; from PIL import Image,ImageDraw,ImageFont
C,T,R,ST=sys.argv[1:5]; q=np.load(T); X,Z,G,nat=q['X'],q['Z'],q['G'],q['nat']; test2.setup(C); ground(C); test2.pieces(); c=np.load(C); f=RB(c['z'],c['x'],c['T']); g=RB(Z[:,0],X[0],G,kx=1,ky=1)
plt.rcParams.update({'font.family':'Segoe UI','font.size':12}); INK='#22262b'; ROCK='#4a4f56'; HA_='#1f5f8b'; HB_='#6b3f87'; GA='#2f7a4d'
def save(fig,n): fig.savefig(f'{R}/{n}.png',dpi=150,facecolor='white'); plt.close(fig)
# 1 plan
xs=np.arange(-240,201,2.); zs=np.arange(-20,301,2.); N=f(zs,xs); XX,ZZ=np.meshgrid(xs,zs); m=(ZZ>=Z0); N[m]=g.ev(ZZ[m],XX[m])
fig,a=plt.subplots(figsize=(10.8,8.9)); fig.subplots_adjust(.06,.06,.985,.9); ls=matplotlib.colors.LightSource(330,40); a.imshow(ls.shade(N,plt.cm.Greys_r,vmin=-140,vmax=60,vert_exag=1,dx=2,dy=2,blend_mode='soft'),origin='lower',extent=[-241,201,-21,301],alpha=.75)
cs=a.contour(XX,ZZ,N,levels=np.arange(-8,72,4),colors='#7d858d',linewidths=.7); a.contour(XX,ZZ,np.where(True,RB(c['z'],c['x'],(c['W']>0)*1.,kx=1,ky=1)(zs,xs),0),levels=[.5],colors='#6f93ad',linewidths=1.5); a.text(-232,60,'frozen lake',color='#4d7894')
for s in(WEST,EAST):
    h=4*s['n']; U=np.linspace(-h,h,69); p=np.array([world(s,u,0) for u in U]+[world(s,u,8) for u in np.linspace(h+16,-h-16,69)]); a.add_patch(Polygon(p,color=ROCK))
    for c,v in s['turns'].items(): x,z=world(s,uc(s,c),4); a.plot(x,z,'o',ms=11,color='white',mec=INK,mew=2); x2,z2=world(s,uc(s,c)+(-7 if c in(2,6) else 7),16); a.text(x2,z2,s['look'][c],ha='center',va='bottom',color=INK,size=11.5)
    for M,k in hands(s):
        x,z=world(s,M,0); cc=HA_ if k=='HA' else HB_; p=np.array([world(s,M+u,y) for u,y in((-7,0),(7,0),(0,-7))]); a.add_patch(Polygon(p,color=cc)); x2,z2=world(s,M,-34); a.annotate(f"hand way {k[1]}\nx {x:.0f}, z {z:.0f}\n{np.hypot(x,z):.0f} m from the crash",(x,z),(x2,z2),color=cc,ha='center',va='top',weight='bold',arrowprops=dict(arrowstyle='-',color=cc))
x,z=world(EAST,ustep(EAST),9); a.annotate('step piece:\nright side 2 m higher',(x,z),(84,262),ha='center',arrowprops=dict(arrowstyle='->',color=INK),color=INK)
A,B=GATE['a'],GATE['b']; a.annotate('',B,A,arrowprops=dict(arrowstyle='-|>',color=GA,lw=5)); a.text(-72,268,'gate: ramp 92 m long,\n14 m wide, 16°',color=GA,weight='bold',ha='center')
for u,y,s in((-32,-14,WEST),(33,-14,WEST),(-81,-14,EAST),(81,-14,EAST)): x,z=world(s,u,y); a.text(x,z,'bank',ha='center',color=INK)
x,z=world(WEST,0,30); a.text(x,z,'West wall\n5 columns',ha='center',va='bottom',weight='bold',color=INK); x,z=world(EAST,-32,36); a.text(x,z,'East wall, 17 columns',ha='center',va='bottom',weight='bold',color=INK)
a.plot(0,0,'o',color=INK,ms=11); a.text(8,-4,'crash (0, 0)',weight='bold',color=INK)
a.set_xlim(-240,200); a.set_ylim(-20,300); a.set_aspect('equal'); a.set_xlabel('metres east of the crash (x)'); a.set_ylabel('metres north of the crash (z)'); fig.text(.02,.955,'Where the test stretch stands, seed 1 (north is up)',size=19,weight='bold',color=INK); fig.text(.02,.922,'White dots: the wall turns 15 degrees. Grey lines: height every 4 m. A map from numbers, not the game.',color=INK); save(fig,'1_plan')
# 2 front view, every piece
def front(ax,s,c0,c1):
    for r in range(3):
        for k in range(1-r,s['n']+r+1):
            n=s['grid'][k][r]
            if not c0<=k<=c1: continue
            hi=2 if s['step'] and k>s['step'] else 0; tn=k in s['turns']; fc='#ecd9c0' if tn else {'HA':'#bcd6e8','HB':'#d9c6e6','S':'#e3dfb8'}.get(n,'#cfd8cf' if 'Ledge' in n else '#dde0e3'); y=8*r+hi
            ax.add_patch(Polygon([(k-.5,y),(k+.5,y+(2 if n=='S' else 0)),(k+.5,y+8+(2 if n=='S' else 0)),(k-.5,y+8)],fc=fc,ec='white',lw=2))
            t=f"Turn15_\n{s['look'][k]}_\nRow{r+1}" if tn else {'HA':f'Hand_\nA{r+1}','HB':f'Hand_\nB{r+1}','S':f'Step_\nGully_\nUp{r+1}'}.get(n) or (('Top_' if r==2 else '')+n).replace('_','_\n'); ax.text(k,y+4+(1 if n=='S' else 0),t,ha='center',va='center',size=11.5,color=INK)
        ax.text(c0-.62,8*r+4,f'row {r+1}',ha='right',va='center',weight='bold',color=INK)
    for k in range(max(c0,1),min(c1,s['n'])+1): ax.text(k,-1.2+(2 if s['step'] and k>s['step'] else 0)*0,str(k),ha='center',va='top',weight='bold',color=INK)
    ax.set_xlim(c0-1.5,c0+10.6); ax.set_ylim(-3,27); ax.axis('off')
fig,ax=plt.subplots(3,1,figsize=(10.8,11.6)); fig.subplots_adjust(.01,.01,.99,.885,hspace=.16)
front(ax[0],WEST,-1,7); ax[0].set_title(f"West wall, foot at +{WEST['L']:.2f} m",loc='left',weight='bold'); front(ax[1],EAST,-1,9); ax[1].set_title(f"East wall, columns 1 to 9, foot at +{EAST['L']:.2f} m",loc='left',weight='bold'); front(ax[2],EAST,10,19); ax[2].set_title(f"East wall, columns 10 to 17, foot at +{EAST['L']+2:.2f} m right of the step",loc='left',weight='bold')
fig.text(.02,.962,'Every piece, seen from the foot, facing the wall',size=19,weight='bold',color=INK); fig.text(.02,.915,'The number under a column is its number in pieces.csv. Rows 2 and 3 are one piece longer at each end.\nNames are shortened: "A" is Cliff_Steep_A, "Top_D" is Cliff_Steep_Top_D, "Hand_A1" is Cliff_Hand_A1.',color=INK); save(fig,'2_front')
# 3 sections across the wall
fig,ax=plt.subplots(3,1,figsize=(10.8,13)); fig.subplots_adjust(.075,.045,.985,.9,hspace=.27); y=np.arange(-45,70,.25)
for x_,(ttl,s,u) in zip(ax,(('Plain wall (East, column 7)',EAST,uc(EAST,7)),('Hand way A (East, column 4), along the middle of the notch',EAST,hands(EAST)[0][0]-.2),('Left end bank of the East wall, 12 m outside column 1',EAST,-68-12.))):
    wx,wz=world(s,u,y); gg=g.ev(wz,wx)-s['L']; nn=f.ev(wz,wx)-s['L']; x_.plot(y,nn,'--',color='#8a8f95',lw=1.6,label='land today'); x_.plot(y,gg,color=INK,lw=2.4,label='shaped ground'); x_.fill_between(y,gg,-6,color='#eceef0')
    if 'bank' not in ttl:
        for r in range(3): x_.add_patch(Rectangle((2*r,8*r),3.6,8 if r<2 or 'Hand' not in ttl else 4,fc=ROCK,ec='white')); x_.text(2*r+1.8,8*r+(4 if r<2 or 'Hand' not in ttl else 2),str(r+1),color='white',ha='center',va='center',weight='bold')
        x_.annotate('level strip, 12 m\n(cone room at a hand way)',(-6,0),(-26,9),ha='center',bbox=dict(fc='white',ec='none',alpha=.8,pad=1),arrowprops=dict(arrowstyle='->',color=INK)); x_.annotate('blends out\nby 28 m',(-20,gg[np.argmin(abs(y+20))]),(-38,4),ha='center',bbox=dict(fc='white',ec='none',alpha=.8,pad=1),arrowprops=dict(arrowstyle='->',color=INK))
        if 'Hand' in ttl: x_.annotate('floor of the dip 4 m down,\nback to full height 25 m behind the front',(11,20),(34,11),ha='center',bbox=dict(fc='white',ec='none',alpha=.8,pad=1),arrowprops=dict(arrowstyle='->',color=INK)); x_.annotate('jump at 8.1 m',(8.1,14),(24,4),ha='center',bbox=dict(fc='white',ec='none',alpha=.8,pad=1),arrowprops=dict(arrowstyle='->',color=INK))
        else: x_.annotate('the ground jumps 24 m here,\n6.9 m behind the front, inside the rock',(6.9,14),(30,8),ha='center',bbox=dict(fc='white',ec='none',alpha=.8,pad=1),arrowprops=dict(arrowstyle='->',color=INK)); x_.annotate('top +24 m, then up 7 cm a metre',(20,24.6),(22,33),ha='center',bbox=dict(fc='white',ec='none',alpha=.8,pad=1),arrowprops=dict(arrowstyle='->',color=INK))
    else: x_.annotate('bank 46° (he walks up to 42°)',(-17,12),(-26,27),ha='center',bbox=dict(fc='white',ec='none',alpha=.8,pad=1),arrowprops=dict(arrowstyle='->',color=INK))
    x_.set_title(ttl,loc='left',weight='bold'); x_.set_xlim(-45,70); x_.set_ylim(-5,38); x_.set_aspect('equal'); x_.grid(alpha=.3); x_.set_ylabel('m over the foot'); x_.legend(loc='upper left',frameon=False)
ax[2].set_xlabel('metres behind the front of row 1 (minus = in front)'); fig.text(.02,.965,'How the ground must be shaped, cut across the wall',size=19,weight='bold',color=INK); fig.text(.02,.935,'Numbers 1 to 3 are the rows of rock. Drawn from the ground file, not the game.',color=INK); save(fig,'3_sections')
# 4 mock-up
F=lambda n,b=0:ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),n); W=Image.new('RGB',(1600,2010),'white'); d=ImageDraw.Draw(W); d.text((24,14),"Art's pieces on this ground. Blender, not the game",font=F(42,1),fill=INK); d.text((24,68),'No fog, plain snow. The black posts are 1.8 m tall.',font=F(28),fill=INK)
for i,(n,t) in enumerate((('air','Both walls, the gate between them'),('crash','From the crash, zoomed in, with no fog'),('footA','Hand way A from 50 m'),('turns','The two turns of the East wall'),('footB','Hand way B, step piece on the left'),('west','West wall, a turn on each side'),('notchA','The notch of A from below'),('out','The dip behind the notch, from the top'))):
    x,y=10+(i%2)*795,116+(i//2)*472; W.paste(Image.open(f'{ST}/{n}.png').convert('RGB').resize((785,430)),(x,y)); d.text((x+4,y+431),t,font=F(27,1),fill=INK)
W.save(R+'/4_mockup.jpg',quality=88)
