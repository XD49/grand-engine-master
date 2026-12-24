# LD-CLIFF-3 maps, one per seed. LDGEN2_DATA=<dump folder> python cliff8_draw.py <name> <outdir> <seeds...>
import sys,pickle; _b=sys.argv; sys.argv=[_b[0]]
from cliff8 import *; from maps import M,sheet,up as UP,rgb,mix,F,start,Image,ImageDraw,SZ,BG,INK,ICE; from map8 import sh8,STORM as SNOW,BAND
sys.argv=_b; LINE=(92,40,58); GATE=(70,120,84); HAND=(60,92,150); OPEN=(196,176,92)
def box_(d,pad=250):
    c=d['cell']; m=d['home']&(d['E8']>0); z,x=np.where(m); a=np.array((x.min(),z.min()))*c; b=np.array((x.max(),z.max()))*c; q=max((b-a).max()+2*pad,3000); W=d['N']*c; o=np.clip((a+b)/2-q/2,0,W-q); return o[0],o[1],o[0]+q,o[1]+q
def canvas(d,bx):
    c=d['cell']; N=d['N']; a,b,e,f=int(bx[1]/c),min(N,int(bx[3]/c)),int(bx[0]/c),min(N,int(bx[2]/c)); im=rgb(sh8(d['H'],c)*.75+.05); mix(im,d['up']|d['pock'],(108,112,120),.45); mix(im,d['home'],(226,228,232),.5); mix(im,(d['W']>.4),ICE,.85); mix(im,(d['E8']<=STORM)&d['land'],BAND,.6); im[~d['land']]=SNOW
    m=M(d,UP(im[a:b,e:f]),(e*c,a*c,f*c,b*c)); m.g=ImageDraw.Draw(m.im); return m
def scale(m):
    x0,z0,x1,z1=m.b; L=500/(x1-x0)*SZ; m.g.rectangle((16,SZ-60,40+L,SZ-14),fill=(250,250,250),outline=INK); m.g.line((28,SZ-24,28+L,SZ-24),fill=INK,width=6); m.g.text((30,SZ-60),'500 m',font=F(22,True),fill=INK); m.used.append((16,SZ-60,40+L,SZ-14))
def lines(m,ps,col,w):
    for p in ps:
        if len(p)<2: continue
        q=(p+.5)*m.d['cell']; m.line(q[:,0],q[:,1],col,w)
def one(name,s,out):
    d=world8(name,s); V=pickle.load(open(f'{DATA}/cliff8_{s}.pkl','rb')); A,B=V['closed',3],V['open',2]; X,Z=d['X'],d['Z']; m=canvas(d,box_(d)); pA=line8(d); pB=line8(d,B['om'])
    lines(m,pB,LINE,8); lines(m,[p[at(maximum_filter(B['om'],size=3).astype(float),p)>=.5] for p in pA],OPEN,12); inb=lambda z,x:m.b[0]<X[z,x]<m.b[2] and m.b[1]<Z[z,x]<m.b[3]
    for z,x,*_ in A['b']:
        if inb(z,x): p,q=m.p(X[z,x],Z[z,x]); m.g.polygon([(p,q-14),(p+13,q+10),(p-13,q+10)],fill=HAND,outline=(255,255,255)); m.keep(X[z,x],Z[z,x],13)
    for z,x in A['g']: p,q=m.p(X[z,x],Z[z,x]); m.g.ellipse((p-14,q-14,p+14,q+14),fill=GATE,outline=(255,255,255),width=3); m.keep(X[z,x],Z[z,x])
    k=np.where(A['e']&np.isfinite(A['rf']),A['rf'],-1); wz,wx=np.unravel_index(k.argmax(),k.shape); p,q=m.p(X[wz,wx],Z[wz,wx]); m.g.rectangle((p-11,q-11,p+11,q+11),fill=(250,250,250),outline=(150,30,30),width=4); m.keep(X[wz,wx],Z[wz,wx],13)
    scale(m); start(m,'Crash')
    for z,x in A['g']: m.tag(X[z,x],Z[z,x],f"{d['tfoot'][z,x] if 'tfoot' in d else A['tf'][z,x]:.0f} min",22)
    z,x=B['og']; m.tag(X[z,x],Z[z,x],f"Open slope, {A['tf'][z,x]:.0f} min",22); m.tag(X[wz,wx],Z[wz,wx],f"Walk round: {k.max():.0f} min",22)
    n=A['lay']['n']; L=A['lay']['km']; sheet(f'The cliff line on the 8 km land, seed {s}',[f"Closed line: {L:.0f} km, {n:,} columns, {len(A['b'])} ways up by hand. It is {d['h']:.0f} m over the crash.",f"Map side {(m.b[2]-m.b[0])/1000:.1f} km. Real generator land. The cliff is my rule, not built."],[(m.im,'Both versions on one map',[('line',LINE,'Cliff line, in both versions'),('line',OPEN,'Cliff if closed, open slope if not'),('dot',GATE,'Gate: he can walk up here'),('tri',HAND,'Way up with bare hands'),('ramp',(250,250,250),'Longest walk round, no hands'),('box',(214,216,220),'Below the line, his first land'),('box',(128,132,140),'Above the line'),('box',ICE,'Lake'),('box',BAND,'Last 400 m before the storm'),('box',SNOW,'Storm')])],f'{out}/cliff8_seed{s}.png')
if __name__=='__main__':
    for s in _b[3:]: one(_b[1],s,_b[2])
