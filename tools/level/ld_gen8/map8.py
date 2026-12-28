# LD-MAP8-1 pictures. LDGEN2_DATA=<dump folder> python map8.py <name> <outdir> <seeds...>
from fan import *; import json; _a=sys.argv; sys.argv=[_a[0]]; from maps import M,sheet,up,rgb,mix,F,start,eyemark,Image,ImageDraw,SZ,BG,INK,ICE; sys.argv=_a
STORM=(232,235,240); BAND=(178,190,204); ROAD=(118,150,118); ORA=(176,150,60)
def sh8(H,c): gz,gx=np.gradient(H,c); n=1/np.sqrt(1+gx**2+gz**2); return .45+.45*np.clip((-gx*-.6+gz*.6+.55)*n,0,1.2)
def chosen(d,s,k=6):
    H0=d['H'].copy(); o,big,_=ramps(d); a=big.copy(); tr=set(); out=[]
    while len(out)<k:
        c2=[r for r in o if r['steep']<=70 and int(r['b']) not in tr]
        if not c2: break
        r=max(c2,key=lambda r:r['ha']/(r['steep']+20)); tr.add(int(r['b'])); keep=d['H']; H,t=build(d,r,int(s)*10+len(out))
        if buries(d,H,keep): continue
        d['H']=H; slope(d); o2,b2,_=ramps(d)
        if b2.sum()-big.sum()<r['ha']*1e4/d['cell']**2*.5: d['H']=keep; slope(d); continue
        o,big=o2,b2; out.append((r['ha'],t))
    return a,big,out,H0
def one(name,s,out):
    d=load8(name,s); N,c=d['N'],d['cell']; L=d['E8']>400; before,big,rp,H0=chosen(d,s); S=d['S']
    b=[q for q in bases(d) if L[int(q[1]/c),int(q[0]/c)] and q[4]>=2000]; on=[q for q in b if big[int(q[1]/c),int(q[0]/c)]]; on0=[q for q in b if before[int(q[1]/c),int(q[0]/c)]]
    im=rgb(sh8(d['H'],c)*.8+.05); mix(im,(d['W']>.4),ICE,.85); mix(im,big&(d['W']<=.4),ROAD,.55); mix(im,(d['E8']<=400)&d['land'],BAND,.6); im[~d['land']]=STORM; m=M(d,up(im)); m.g=ImageDraw.Draw(m.im)
    ex,ez=eyemark(m); px,pz=S['peak']; a,q=m.p(px,pz); m.g.polygon([(a,q-15),(a+15,q+12),(a-15,q+12)],fill=(250,250,250),outline=INK); m.keep(px,pz)
    for q in on: a,z=m.p(q[0],q[1]); m.g.ellipse((a-9,z-9,a+9,z+9),fill=ORA,outline=INK,width=2)
    for ha,t in rp:
        for x,z,h,r in t: a,e=m.p(x,z); m.g.rectangle((a-8,e-8,a+8,e+8),fill=(250,250,250),outline=(150,30,30),width=4); m.keep(x,z,10)
    start(m,'Start')
    m.tag(ex,ez,f'Watcher, {S["seatD"]/1000:.1f} km'); m.tag(px,pz,f'Top: {S["top"]:.0f} m up',off=(20,20))
    x0,y0=m.p(300,300); x1,_=m.p(1300,300); m.g.line((x0,y0,x1,y0),fill=INK,width=6); m.g.text((x0,y0-36),'1 km',font=F(26,True),fill=INK)
    A=(L).sum(); r=dict(seed=s,start_to_storm=round(float(d['D'][~d['land']].min())),watcher=round(S['seatD']),top=round(float(S['top'])),land=round(float(d['land'].sum()*c*c/1e6),1),sled0=round(float(before.sum()/A*100),1),sled1=round(float(big.sum()/A*100),1),ramps=len(rp),fans=[round(float(t[3]),1) for h,q in rp for t in q],bases0=len(on0),bases1=len(on),seen=round(float(d['v'][d['land']].mean()*100)),lakes_ha=round(float(((d['W']>.4)&d['land']).sum()*c*c/1e4))); print(json.dumps(r))
    sheet(f'The round 8 km land, seed {s}',[f'Start to the storm {r["start_to_storm"]/1000:.1f} km. The Watcher sits {r["watcher"]/1000:.1f} km away on a whole mountain.',f'A sled reaches {r["bases1"]} places for a second base, 2 km or more from the start.'],[(m.im,f'Seen from above, {N*c/1000:.0f} km wide',[('box',ROAD,'A sled gets here from the start'),('box',STORM,'Flat deep snow and storm'),('box',BAND,'The last 400 m before the storm'),('box',ICE,'Lake'),('dot',ORA,'Place for a second base'),('ramp',(250,250,250),'Ramp of rubble')])],f'{out}/map8_seed{s}.png')
def compare(name,s,out):
    old=load(f'live_{s}.bin'); new=load8(name,s); cN=new['N']*new['cell']; px=SZ/cN; ims=[]
    for d,t in((old,'Today: a 5 km square'),(new,'New: a rough circle in 8 km')):
        n=d['N']; c=d['cell']; im=rgb(sh8(d['H'],c)*.8+.05); mix(im,(d['W']>.4),ICE,.85)
        if d is new: im[~d['land']]=STORM
        k=int(n*c*px); q=Image.fromarray(np.clip(im[::-1],0,255).astype('u1')).resize((k,k),Image.LANCZOS); B=Image.new('RGB',(SZ,k+20),BG); o=(SZ-k)//2; B.paste(q,(o,10)); g=ImageDraw.Draw(B); x,z=d['start']; x,z=o+x*px,10+k-z*px; g.rectangle((x-11,z-11,x+11,z+11),fill=INK,outline=(255,255,255),width=3); g.rectangle((x+16,z-18,x+88,z+16),fill=(250,250,250),outline=INK); g.text((x+22,z-19),'Start',font=F(25,True),fill=INK); ims.append((B,t))
    H=130+sum(b.size[1]+60 for b,_ in ims); T=Image.new('RGB',(SZ+40,H),BG); g=ImageDraw.Draw(T); g.text((20,12),f'Same scale, seed {s}',font=F(44,True),fill=INK); g.text((20,72),'Seed 1 is a new land: nothing from today keeps its place.',font=F(27),fill=INK); y=120
    for b,t in ims: g.text((20,y),t,font=F(32,True),fill=INK); T.paste(b,(20,y+48)); y+=b.size[1]+60
    T.save(f'{out}/map8_compare.png'); print(T.size)
if __name__=='__main__':
    compare(_a[1],1,_a[2])
    for s in _a[3:]: one(_a[1],s,_a[2])
