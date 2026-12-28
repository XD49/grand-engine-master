# LD-CLIFF-TEST-2: the test stretch of test1.py again, with walls that turn 15 degrees (ART-CLIFF-7, 10) and the bigger notch (ART-CLIFF-1f).
# python test2.py <cut1.npz> <outdir>     The turns stand where the wall then follows the ground best. Hand way A does not move.
import sys,json,csv,itertools; import test1 as T1; from test1 import *
OUT,IN=-15.,15.   # Out: the wall turns away from him, the compass heading of 'into the hill' falls by 15
def bend(s,turns):   # turns = {column: -15 or +15}; columns count from 1; the anchor column keeps its old place
    c0=s['anchor']; yaw={c0:s['yaw0']}; r=lambda a:np.array((np.cos(np.radians(a)),-np.sin(np.radians(a)))); o={c0:np.array(s['at0'],float)}
    for c in range(c0,s['n']+4): yaw[c+1]=yaw[c]+turns.get(c,0); o[c+1]=o[c]+4*r(yaw[c])+4*r(yaw[c+1])
    for c in range(c0,-3,-1): yaw[c-1]=yaw[c]-turns.get(c-1,0); o[c-1]=o[c]-4*r(yaw[c])-4*r(yaw[c-1])
    s.update(turns=dict(turns),Y=yaw,O=o); cr=sorted(turns); P=[]   # straight runs: start u, end u, a point, heading
    ks=[-999]+[uc(s,c) for c in cr]+[999]; s['runs']=[(a,b,(cr[i] if i<len(cr) else s['n'])) for i,(a,b) in enumerate(zip(ks[:-1],ks[1:]))]; return s
def uc(s,c): return 8.*(c-(s['n']+1)/2)
def world(s,u,y):   # the place y m behind the front of row 1 at u m along the wall
    u=np.asarray(u,float); x=np.zeros(np.broadcast(u,y).shape); z=x.copy(); u,y=np.broadcast_arrays(u,y)
    for a,b,c in s['runs']:
        m=(u>=a)&(u<=b); h=np.radians(s['Y'][c]); o=s['O'][c]; v=u-uc(s,c); x=np.where(m,o[0]+np.cos(h)*v+np.sin(h)*y,x); z=np.where(m,o[1]-np.sin(h)*v+np.cos(h)*y,z)
    return x,z
def local(s,X,Z):   # u along the wall, y behind it: the nearest point of the bent front line
    best=np.full(np.shape(X),np.inf); U=np.zeros(np.shape(X)); Y=U.copy()
    for a,b,c in s['runs']:
        h=np.radians(s['Y'][c]); o=s['O'][c]; dx,dz=X-o[0],Z-o[1]; u=np.clip(uc(s,c)+dx*np.cos(h)-dz*np.sin(h),a,b); v=u-uc(s,c); ex,ez=dx-np.cos(h)*v,dz+np.sin(h)*v; d=np.hypot(ex,ez); n=ex*np.sin(h)+ez*np.cos(h); k=d<best-1e-9; best=np.where(k,d,best); U=np.where(k,u,U); Y=np.where(k,np.where(n<0,-d,d),Y)
    return U,Y
def hands(s): return [(uc(s,c),k) for c,k in s['hand'].items()]
def ustep(s): return uc(s,s['step']) if s['step'] else 1e9
def cutline(s,u):
    c=np.full(np.shape(u),6.9)
    for m,k in hands(s): c=np.maximum(c,6.9+1.2*ss(3.6,2.4,np.abs(u-m+.2)))
    for m,lo,hi in s.get('back',()): c=np.maximum(c,6.9+BACK*ss(lo-1.2,lo,u-m)*ss(hi+1.2,hi,u-m))   # thin rock: the jump stands further back, or it pokes out in front
    return c
BACK=.7
FLOOR,WIDE,DEEP=4.8,7.,4.   # the notch as Art made it: floor 4.8 m wide, 7 m at the top, 4 m under the edge, its middle .2 m left of the piece's middle
def dip(s,u,y):
    d=0
    for m,k in hands(s): d=d+DEEP*ss(WIDE/2,FLOOR/2,np.abs(u-m+.2))*ss(25,11,y)   # full depth to 5 m behind the edge (y about 6), full height again 19 m behind it
    return d
for n_ in('world','local','hands','ustep','cutline'): setattr(T1,n_,globals()[n_])
def shape(s,nat,X,Z,L):   # as in test1.py, the dips are new
    u,y=local(s,X,Z); h=4.*s['n']; us=ustep(s); foot=L+2*ss(us-8.4,us-.4,u) if s['step'] else np.full(u.shape,L); crown=L+(2*ss(us-1.8,us+2.5,u) if s['step'] else 0)
    n=.5*np.sin(.11*u+.07*y+1)+.35*np.sin(.23*u-.17*y+2)+.18*np.sin(.47*u+.39*y)
    T=crown+TOP+.07*np.maximum(y-10,0); a=np.abs(u)+.25*n*ss(h-14,h-6,np.abs(u)); up=h-BANK+TOP/STEEP; fall=STEEP*np.hypot(np.maximum.reduce([np.zeros(u.shape),up-a,a-(up+CREST)]),np.maximum(-6-y+.25*n,0)); bank=T-fall
    behind=T-STEEP*np.maximum(0,a-(up+CREST))-.6*np.maximum(0,y-65)-dip(s,u,y)
    k=ss(-28,-12,y)*ss(h+14,h-2,np.abs(u))*(y<30); front=smax(nat*(1-k)+foot*k,bank,1.2); back=smax(nat,behind,2.5); return np.where(y>cutline(s,u),back,front),k,None
T1.shape=shape
EAST=dict(name='East',n=17,step=10,yaw0=14.,anchor=4,hand={4:'HA',13:'HB'},free=(2,6,7,8,15,16)); WEST=dict(name='West',n=5,step=None,yaw0=14.,anchor=3,hand={},free=(2,3,4))
EAST['at0']=np.array(T1.EAST['mid'])+np.array((np.cos(np.radians(14)),-np.sin(np.radians(14))))*8*(4-9); WEST['at0']=T1.WEST['mid']
def fit(s,f):   # how far the land in front of the wall and on its line is off one level: middle of the misses, m
    U=np.arange(-4*s['n']+2,4*s['n']-1,2.); v=np.array([f.ev(*world(s,U,y)[::-1]) for y in(-12,-9,-6,-3,0)])-(2*(U>ustep(s)-4) if s['step'] else 0); return np.abs(v-np.median(v)).mean()
def choose(s,f,maxn=4):
    R=[]
    for t in itertools.product((0,OUT,IN),repeat=len(s['free'])):
        d={c:v for c,v in zip(s['free'],t) if v}
        if len(d)>maxn: continue
        bend(s,d); R.append((fit(s,f)+.05*len(d),len(d),d))
    R.sort(key=lambda r:(r[0],r[1])); return R
def ground(cut):
    q=np.load(cut); f=RB(q['z'],q['x'],q['T']); wet=RB(q['z'],q['x'],(q['W']>0)*1.,kx=1,ky=1); xs=np.arange(X0,X1+.01,CELL); zs=np.arange(Z0,Z1+.01,CELL); X,Z=np.meshgrid(xs,zs); nat=f(zs,xs); gr=T1.gate(nat,X,Z,f); G=gr.copy()
    for s in(EAST,WEST):
        U=np.arange(-4*s['n']+6,4*s['n']-6,2.); v=[]
        for y in(-10,-6,-2): x,z=world(s,U,y); v+=list(f.ev(z,x)-(2*(U>ustep(s)-4) if s['step'] else 0))
        L=round(float(np.median(v))*4)/4; s['L']=L; A,_,_=shape(s,gr,X,Z,L); D=A-gr; G=np.where(np.abs(D)>np.abs(G-gr),A,G)
    return X,Z,nat,G,wet(zs,xs)>.5
LET=dict(Out=('C','A','D'),OutB=('A','B','C'),In=('B','C','E'),InB=('C','A','A'))
def letters(s):   # which wall stands where: never the same letter beside or above; every row is one column longer at both ends
    old={'East':T1.EAST,'West':T1.WEST}[s['name']]['rows']; n=s['n']; look={}; b0=int(s['name']=='West'); cnt={OUT:b0,IN:b0}
    for c in sorted(s['turns']): t=s['turns'][c]; look[c]=('Out' if t==OUT else 'In')+('B' if cnt[t]%2 else ''); cnt[t]+=1
    bad={c+k for c in look for k in(-1,0,1)}|({s['step']+k for k in(-1,0,1)} if s['step'] else set())|{c+k for c in s['hand'] for k in(-1,0,1)}
    led={}
    if s['step']:
        for r,nm in((0,'Ledge_6'),(1,'Ledge_4')):
            o=sorted([c for c in range(2,n) if c not in bad and not (r==0 and any(abs(c-h)<=2 for h in s['hand'])) and c not in led.values() and all(abs(c-v)>1 for v in led.values())],key=lambda c:abs(c-(7,9)[r])); led[r]=o[0]
    def opts(c):
        o=[]
        for r in range(3):
            lo,hi=1-r,n+r; cell=None if c<lo or c>hi else old[r].split()[c-lo]
            if cell is None: o.append([('',0)])
            elif c==lo: o.append([('End_L',0)])
            elif c==hi: o.append([('End_R',0)])
            elif c in look: o.append([(LET[look[c]][r],0)])
            elif s['step'] and c==s['step']: o.append([('S',0)])
            elif c in s['hand']: o.append([(s['hand'][c],0)])
            elif led.get(r)==c: o.append([(('Ledge_6','Ledge_4')[r],0)])
            else: o.append([(q,int(q!=cell)) for q in('ABC','ABC','ABCDE')[r]])
        return [(tuple(q[0] for q in p),sum(q[1] for q in p)) for p in itertools.product(*o) if not((p[0][0]==p[1][0] and p[0][0] in tuple('ABC')) or (p[1][0]==p[2][0] and p[1][0] in tuple('ABC'))) or c in look]
    S={(): (0,[])}; cols=range(-1,n+3)
    for c in cols:
        N={}
        for a,(k,h) in S.items():
            for p,e in opts(c):
                if a and any(x==y and x in('A','B','C','D','E') for x,y in zip(a,p)): continue
                if p not in N or N[p][0]>k+e: N[p]=(k+e,h+[p])
        S=N
    k,h=min(S.values(),key=lambda v:v[0]); return dict(zip(cols,h)),look,k
def pieces():
    out=[]
    for s in(WEST,EAST):
        grid,look,k=letters(s); s['grid'],s['look'],s['changed']=grid,look,k
        for r in range(3):
            for c in range(1-r,s['n']+r+1):
                n=grid[c][r]; a=np.radians(s['Y'][c]); x,z=s['O'][c]+np.array((np.sin(a),np.cos(a)))*2*r; yaw=(s['Y'][c]+180)%360; H=s['L']+8*r+(2. if s['step'] and c>s['step'] else 0.)
                f=f'Cliff_Steep_Turn15_{look[c]}_Row{r+1}' if c in look else {'HA':f'Cliff_Hand_A{r+1}','HB':f'Cliff_Hand_B{r+1}','S':f'Cliff_Step_Gully_Up{r+1}'}.get(n) or 'Cliff_Steep_'+('Top_' if r==2 else '')+n
                add=lambda file,hh,note='':out.append(dict(stretch=s['name'],row=r+1,column=c,file=file,x=round(float(x),3),height=round(hh,3),z=round(float(z),3),turn=round(yaw,3),note=note)); add(f,H,'turns the wall 15 degrees' if c in look else '')
                if r==0 and n in('HA','HB'): add('Cliff_Hand_Cone_'+n[1],H)
                if r==2: add(f'Cliff_Snow_Cap_Turn15_{look[c]}' if c in look else 'Cliff_Snow_'+CAP[n] if n in CAP else ('Cliff_Snow_Cap_Step_Gully_Up' if n=='S' else 'Cliff_Snow_Cap_'+n),H)
                if n[:3]=='End': add('Cliff_Snow_Skirt_'+n,0,'lay each point on the ground')
    return out
def setup(cut):
    q=np.load(cut); f=RB(q['z'],q['x'],q['T'])
    for s in(EAST,WEST): s['pick']=choose(s,f,s.get('maxn',4)); s['fit0']=fit(bend(s,{}),f); bend(s,TURNS[s['name']] if TURNS else s['pick'][0][2]); s['fit']=fit(s,f)
    return f
EAST['back']=((uc(EAST,6),-3.4,2.),(uc(EAST,10),-3.,2.2))   # found with holes.py
TURNS=dict(East={6:OUT,8:IN},West={2:IN,4:OUT})   # my pick: all four looks of ART-CLIFF-7 and 10 are in it, and it follows the ground as well as the straight wall. None = the best fit
if __name__=='__main__':
    setup(sys.argv[1]); O=sys.argv[2]; X,Z,nat,G,wet=ground(sys.argv[1]); d=G-nat; ch=np.abs(d)>.03; w=np.clip(1-edt(~binary_dilation(ch,iterations=2))*CELL/8,0,1); w=w*w*(3-2*w); P=pieces()
    for s in(EAST,WEST): print(s['name'],'level',s['L'],'turns',s['turns'],s['look'],'| off one level: straight %.2f, now %.2f, best fit %.2f m with %s'%(s['fit0'],s['fit'],s['pick'][0][0]-.05*s['pick'][0][1],s['pick'][0][2]),'| walls swapped for the letter rule',s['changed']); [print('  row',r+1,' '.join(s['grid'][c][r] for c in range(1-r,s['n']+r+1))) for r in range(3)]
    c_=csv.DictWriter(open(O+'/pieces.csv','w',newline=''),P[0]); c_.writeheader(); c_.writerows(P)
    np.stack([G,w],2).astype('<f4').tofile(O+'/ground.bin'); json.dump(dict(what='LD-CLIFF-TEST-2 ground, seed 1 of the round 8 km land',crash_on_map=[2181.373,3710.784],x0=X0,z0=Z0,cell=CELL,nx=X.shape[1],nz=X.shape[0],order='z rows from south to north, x from west to east; two little-endian float32 for each point: height over the crash ground in m, weight 0..1'),open(O+'/ground.json','w'),indent=1)
    np.savez(sys.argv[1].replace('cut1','test2'),X=X,Z=Z,nat=nat,G=G,wet=wet,w=w)
    print('pieces',len(P),{k:sum(k in p['file'] for p in P) for k in('Steep','Turn15','Hand_A','Hand_B','Step','Ledge','Cone','Cap','Skirt')},'rock',sum('Snow' not in p['file'] and 'Cone' not in p['file'] for p in P))
    print(f"ground changed over {ch.sum()*CELL**2/1e4:.2f} ha, up {np.clip(d,0,9e9).sum()*CELL**2:.0f} m3, down {-np.clip(d,-9e9,0).sum()*CELL**2:.0f} m3, most up {d.max():.1f}, most down {d.min():.1f}; box x {X[ch].min():.0f}..{X[ch].max():.0f}, z {Z[ch].min():.0f}..{Z[ch].max():.0f}; on ice {(ch&wet).sum()*CELL**2:.0f} m2; at the grid's edge {np.abs(d[[0,-1]]).max():.2f} {np.abs(d[:,[0,-1]]).max():.2f}")
    for s in(EAST,WEST):
        for u in(-4*s['n'],4*s['n']): print(s['name'],'row 1 end',np.round(world(s,u,0),1))
        for m,k in hands(s): x,z=world(s,m,0); print(k,np.round([x,z],1),'from the crash',np.round(np.hypot(x,z)))
