# LD-CLIFF-TEST-1: one test stretch of the cliff on seed 1 of the 8 km land: which piece stands where, and the ground under it.
# python test1.py <cut1.npz> <outdir>     cut1.npz = the land round the crash (x east, z north, metres from the crash; heights over the crash's ground)
import sys,json,csv,numpy as np; from scipy.interpolate import RectBivariateSpline as RB; from scipy.ndimage import gaussian_filter,binary_dilation,distance_transform_edt as edt,map_coordinates
CELL=.5; X0,X1,Z0,Z1=-240.,200.,110.,300.; TOP=24.; BANK=9.; CREST=3.; STEEP=1.05   # STEEP: metres down for each metre out on a bank, 46 deg; he walks up to 42
def ss(a,b,x): t=np.clip((np.asarray(x,float)-a)/(b-a),0,1); return t*t*(3-2*t)
# rows from left to right as he faces the wall. H? = hand way, S = step column (the right side stands 2 m higher)
EAST=dict(name='East',mid=(52.,172.),yaw=14.,n=17,rows=["End_L B A HA C A Ledge_6 B C S A B HB C A B End_R","End_L A C B HA A B C A Ledge_4 S B C HB A B C A End_R","End_L D A E C HA B D A E C S D A HB E B A C D End_R"],step=10)
WEST=dict(name='West',mid=(-144.,195.),yaw=14.,n=5,rows=["End_L A C B End_R","End_L B A C A B End_R","End_L D A E B C A D End_R"],step=None)
CAP=dict(End_L='Cap_End_L',End_R='Cap_End_R',HA='Cap_Hand_A',HB='Cap_Hand_B')
def frame(s): a=np.radians(s['yaw']); b=np.array([np.sin(a),np.cos(a)]); return b,np.array([b[1],-b[0]])   # b = into the hill, r = right as he faces the wall
def col(s,i,r): return 8.*(i-r-(s['n']-1)/2)   # u of piece i (0 = first) of row r (0,1,2); every row is one piece longer at both ends
def ustep(s): return col(s,s['step']-1,0) if s['step'] else 1e9
def local(s,X,Z): b,r=frame(s); dx,dz=X-s['mid'][0],Z-s['mid'][1]; return dx*r[0]+dz*r[1],dx*b[0]+dz*b[1]
def world(s,u,y): b,r=frame(s); return s['mid'][0]+r[0]*u+b[0]*y,s['mid'][1]+r[1]*u+b[1]*y
def smax(a,b,k): return np.where(np.abs(a-b)<k,np.maximum(a,b)+(k-np.abs(a-b))**2/(4*k),np.maximum(a,b))
def hands(s): return [(col(s,i,0),n) for i,n in enumerate(s['rows'][0].split()) if n in('HA','HB')]
def cutline(s,u):   # where the ground jumps from the foot to the top, metres behind the line; it is hidden inside the rock
    c=np.full(np.shape(u),6.9)
    for m,k in hands(s): c=np.maximum(c,6.9+1.2*ss(2,0,np.abs(u-m-(-.5 if k=='HA' else .8))-1.5))
    return c
def shape(s,nat,X,Z,L):
    u,y=local(s,X,Z); h=4.*s['n']; us=ustep(s); foot=L+2*ss(us-8.4,us-.4,u) if s['step'] else np.full(u.shape,L); crown=L+(2*ss(us-1.8,us+2.5,u) if s['step'] else 0)
    n=.5*np.sin(.11*u+.07*y+1)+.35*np.sin(.23*u-.17*y+2)+.18*np.sin(.47*u+.39*y)
    T=crown+TOP+.07*np.maximum(y-10,0); a=np.abs(u)+.25*n*ss(h-14,h-6,np.abs(u)); up=h-BANK+TOP/STEEP; fall=STEEP*np.hypot(np.maximum.reduce([np.zeros(u.shape),up-a,a-(up+CREST)]),np.maximum(-6-y+.25*n,0)); bank=T-fall   # round, so no corner is a walkable ridge
    behind=T-STEEP*np.maximum(0,a-(up+CREST))-.6*np.maximum(0,y-65)   # and it must not fill the valley farther back
    for m,k in hands(s):
        w,c=(2.2,5.0) if k=='HA' else (2.5,4.5); half=w/2+(c-w)/2; behind=behind-2.05*ss(half+.4,w/2,np.abs(u-m-(-.5 if k=='HA' else .8)))*ss(20,12,y)
    k=ss(-28,-12,y)*ss(h+14,h-2,np.abs(u))*(y<30); front=nat*(1-k)+foot*k; front=smax(front,bank,1.2); back=smax(nat,behind,2.5); inside=(y>cutline(s,u))&(np.abs(u)<h+18); return np.where(y>cutline(s,u),back,front),k,inside
GATE=dict(a=(-78.,160.),b=(-60.,250.),half=7.,side=6.)   # the gate: one even ramp from a to b, level across
def gate(nat,X,Z,f):
    a,b=np.array(GATE['a']),np.array(GATE['b']); L=np.hypot(*(b-a)); e=(b-a)/L; t=(X-a[0])*e[0]+(Z-a[1])*e[1]; v=(X-a[0])*e[1]-(Z-a[1])*e[0]; ha,hb=float(f.ev(a[1],a[0])),float(f.ev(b[1],b[0])); GATE.update(L=L,ha=ha,hb=hb)
    w=ss(GATE['half']+GATE['side'],GATE['half'],np.abs(v))*ss(-6,2,t)*ss(L+6,L-2,t); return nat*(1-w)+(ha+(hb-ha)*np.clip(t/L,0,1))*w
def ground(cut):
    q=np.load(cut); f=RB(q['z'],q['x'],q['T']); wet=RB(q['z'],q['x'],(q['W']>0)*1.,kx=1,ky=1); xs=np.arange(X0,X1+.01,CELL); zs=np.arange(Z0,Z1+.01,CELL); X,Z=np.meshgrid(xs,zs); nat=f(zs,xs); gr=gate(nat,X,Z,f); G=gr.copy(); lv=[]
    for s in(EAST,WEST):
        U=np.arange(-4*s['n']+6,4*s['n']-6,2.); v=[]
        for y in(-10,-6,-2): x,z=world(s,U,y); v+=list(f.ev(z,x)-(2*(U>ustep(s)-4) if s['step'] else 0))
        L=round(float(np.median(v))*4)/4; lv.append(L); s['L']=L; A,_,_=shape(s,gr,X,Z,L); D=A-gr; G=np.where(np.abs(D)>np.abs(G-gr),A,G)
    return X,Z,nat,G,wet(zs,xs)>.5
def pieces():
    out=[]
    for s in(WEST,EAST):
        b,_=frame(s); yaw=(s['yaw']+180)%360   # the front looks at -b; turn about the up axis for a piece whose front looks to +Z at turn 0
        for r,row in enumerate(s['rows']):
            P=row.split(); assert len(P)==s['n']+2*r,(s['name'],r,len(P))
            for i,n in enumerate(P):
                u=col(s,i,r); hi=2. if u>ustep(s)+1 else 0.; x,z=world(s,u,2.*r); H=s['L']+8*r+hi
                f={'HA':f'Cliff_Hand_A{r+1}','HB':f'Cliff_Hand_B{r+1}','S':f'Cliff_Step_Gully_Up{r+1}'}.get(n) or ('Cliff_Steep_'+('Top_' if r==2 else '')+n)
                add=lambda file,xx,zz,hh,note='':out.append(dict(stretch=s['name'],row=r+1,column=i-r+1,file=file,x=round(xx,3),height=round(hh,3),z=round(zz,3),turn=yaw,note=note))
                add(f,x,z,H,'step piece, ART-CLIFF-6' if n=='S' else '')
                if r==0 and n in('HA','HB'): add('Cliff_Hand_Cone_'+n[1],x,z,H)
                if r==2: add('Cliff_Snow_'+CAP[n] if n in CAP else ('Cliff_Snow_Cap_Step_Gully_Up' if n=='S' else 'Cliff_Snow_Cap_'+n),x,z,H,'step cap, ART-CLIFF-6' if n=='S' else '')
                if n[:3]=='End': add('Cliff_Snow_Skirt_'+n,x,z,0,'lay each point on the ground')
    return out
if __name__=='__main__':
    X,Z,nat,G,wet=ground(sys.argv[1]); O=sys.argv[2]; d=G-nat; ch=np.abs(d)>.03; w=np.clip(1-edt(~binary_dilation(ch,iterations=2))*CELL/8,0,1); w=w*w*(3-2*w); P=pieces()
    csv_=csv.DictWriter(open(O+'/pieces.csv','w',newline=''),P[0]); csv_.writeheader(); csv_.writerows(P)
    np.stack([G,w],2).astype('<f4').tofile(O+'/ground.bin'); json.dump(dict(what='LD-CLIFF-TEST-1 ground, seed 1 of the round 8 km land',crash_on_map=[2181.373,3710.784],x0=X0,z0=Z0,cell=CELL,nx=X.shape[1],nz=X.shape[0],order='z rows from south to north, x from west to east; two little-endian float32 for each point: height over the crash ground in m, weight 0..1'),open(O+'/ground.json','w'),indent=1)
    np.savez(sys.argv[1].replace('cut1','test1'),X=X,Z=Z,nat=nat,G=G,wet=wet,w=w); gz,gx=np.gradient(gaussian_filter(nat,2),CELL); sn=np.degrees(np.arctan(np.hypot(gx,gz)))
    print('levels',{s['name']:s['L'] for s in(EAST,WEST)}); print('pieces',len(P),{k:sum(k in p['file'] for p in P) for k in('Steep','Hand_A','Hand_B','Step','Cone','Cap','Skirt')},'rock',sum('Snow' not in p['file'] and 'Cone' not in p['file'] for p in P))
    print(f"ground changed over {ch.sum()*CELL**2/1e4:.2f} ha, up {np.clip(d,0,9e9).sum()*CELL**2:.0f} m3, down {-np.clip(d,-9e9,0).sum()*CELL**2:.0f} m3, most up {d.max():.1f}, most down {d.min():.1f}; box x {X[ch].min():.0f}..{X[ch].max():.0f}, z {Z[ch].min():.0f}..{Z[ch].max():.0f}; on ice {(ch&wet).sum()*CELL**2:.0f} m2")
    for s in(EAST,WEST):
        for u in(-4*s['n'],4*s['n']): print(s['name'],'row 1 end',np.round(world(s,u,0),1))
        for m,k in hands(s): x,z=world(s,m,0); print(k,round(x,1),round(z,1),'from the crash',round(np.hypot(x,z)))
