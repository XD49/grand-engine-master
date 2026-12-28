# python test1_check.py <cut1.npz> <test1.npz> <pieces.csv> : is the ground of test1.py right under the pieces, and where can he walk
import sys,csv,glob,os,numpy as np,heapq; from test1 import *; import test1 as T_; from scipy.ndimage import label
q=np.load(sys.argv[2]); X,Z,G,nat=q['X'],q['Z'],q['G'],q['nat']; ground(sys.argv[1]); P=list(csv.DictReader(open(sys.argv[3])))
K='../../../ArtSource/Props/CliffKit/'; have={os.path.basename(f)[:-4] for v in('v08_game','v11_step','v14_turn15','v15_turn15b') for f in glob.glob(K+v+'/fbx/*.fbx')}; print('files missing:',sorted({p['file'] for p in P}-have))
g=RB(Z[:,0],X[0],G,kx=1,ky=1); H=lambda s,u,y:(lambda p:g.ev(p[1],p[0]))(world(s,u,y))
for s in(WEST,EAST):
    h=4*s['n']; U=np.arange(-h,h+.1,.5); 
    for y in(-1,-4,-8,-12,-16): 
        d=H(s,U,y)-s['L']-(2*(U>ustep(s)) if s['step'] else 0); m=np.abs(U)<h-14; print(s['name'],'y',y,'off the foot level, middle part',np.round([d[m].min(),d[m].max()],2),'whole',np.round([d.min(),d.max()],2))
    for y in(9,12,16): d=H(s,U,y)-s['L']-24-(2*(U>ustep(s)) if s['step'] else 0); print('   top y',y,np.round([d.min(),d.max()],2))
    for r in(0,1,2):   # do the row ends stand in the bank: ground at the outer end of each row over that piece's foot
        for sg in(-1,1): 
            a=sg*(h+8*r); print('   row',r+1,'left' if sg<0 else 'right','end: ground over the foot of the piece, 1 m in front, at its outer edge and 4, 8 m further in',np.round([H(s,a-sg*k,2*r-1)-s['L']-8*r-(2 if s['step'] and sg>0 else 0) for k in(0,1.2,4,8)],1))
    for m,k in hands(s):
        L=s['L']+(2 if m>ustep(s) else 0); u,y=np.meshgrid(np.arange(-12,12.1,1),np.arange(-14,-.9,1)); v=H(s,m+u,y)-L; print(k,'cone room 24 x 14 m: off level',np.round([v.min(),v.max()],2))
        c=m+(-.5 if k=='HA' else .8) if not hasattr(T_,'dip') else m-.2; print('   dip along its middle, y 7..24',np.round(H(s,c,np.arange(7,25,1.))-L-24,2),'across at y 10',np.round(H(s,m+np.arange(-4,4.1,1),10)-L-24,2))
gz,gx=np.gradient(G,CELL); sl=np.degrees(np.arctan(np.hypot(gx,gz)))
a,b=map(np.array,(GATE['a'],GATE['b'])); e=(b-a)/GATE['L']; print('gate',{k:np.round(v,2) for k,v in GATE.items()},'slope',round(np.degrees(np.arctan((GATE['hb']-GATE['ha'])/GATE['L'])),1))
wid=[]
sf=RB(Z[:,0],X[0],sl,kx=1,ky=1)
for t in np.arange(0,GATE['L']+1,10):
    v=np.arange(-40,40.1,.5); p=a+e*t; w=sf.ev(p[1]-e[0]*v,p[0]+e[1]*v)<=22; k=80; i=j=k
    while i>0 and w[i-1]: i-=1
    while j<160 and w[j+1]: j+=1
    wid.append((j-i)*.5 if w[k] else 0)
print('walkable width at 22 deg every 10 m',wid)
# where he can walk: 1 m grid, a step is allowed up to 42 deg along it and where the ground itself is not steeper than 42
def reach(src,block=None):
    A=sl[::2,::2]; Y=G[::2,::2]; ok=A<=42; x,z=X[::2,::2],Z[::2,::2]
    for s in(EAST,WEST): u,y=local(s,x,z); ok&=~((np.abs(u)<4*s['n']+12)&(y>-.5)&(y<8.5)&(sl[::2,::2]>-1))   # the rock
    if block is not None: ok&=~block(x,z)
    T=np.full(A.shape,9e9); i,j=int((src[1]-Z0)),int((src[0]-X0)); T[i,j]=0; fr={}; h=[(0,i,j)]
    while h:
        t,i,j=heapq.heappop(h)
        if t>T[i,j]: continue
        for di,dj in((0,1),(1,0),(0,-1),(-1,0),(1,1),(1,-1),(-1,1),(-1,-1)):
            k,l=i+di,j+dj
            if 0<=k<T.shape[0] and 0<=l<T.shape[1] and ok[k,l]:
                d=np.hypot(di,dj); m=abs(Y[k,l]-Y[i,j])/d; c=t+d/(1.75*np.exp(-1.6*m))
                if c<T[k,l]: T[k,l]=c; fr[(k,l)]=(i,j); heapq.heappush(h,(c,k,l))
    return T,fr
def way(T,fr,p):
    k=(int(p[1]-Z0),int(p[0]-X0)); o=[]
    while k in fr: o.append((k[1]+X0,k[0]+Z0,round(float(G[::2,::2][k]),1),round(float(sl[::2,::2][k])))); k=fr[k]
    return o[::-1]
for nm,s,m in(('foot of A',EAST,hands(EAST)[0][0]),('foot of B',EAST,hands(EAST)[1][0])):
    f=world(s,m,-6); t=world(s,m,20); at=lambda R,p:R[0][int(p[1]-Z0),int(p[0]-X0)]/60
    full=reach(f); nogate=reach(f,lambda x,z:(x>-110)&(x<-30)&(z>195)&(z<205)); mid=reach(f,lambda x,z:((x<-180)&(z>195))|((x>140)&(z>150))|((x>-110)&(x<-30)&(z>195)&(z<205)))
    print(nm,'to the top above it, minutes: by the gate %.1f, gate shut (round an end) %.1f, gate and both ends shut %.1f'%(at(full,t),at(nogate,t),at(mid,t)))
    for w,R in(('gate',full),('gate shut',nogate),('all shut',mid)): o=way(*R,t); print('  ',w,'steepest ground',max([a[3] for a in o],default=0),[tuple(int(v) for v in a[:3]) for a in o[::9]])
print('crash to foot of A',round(np.hypot(*world(EAST,hands(EAST)[0][0],-6))),'m')
