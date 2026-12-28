# LD-DAUGHTER-BIOME-1: the footprint of a compound from above, laid along her landform. python compound_draw.py <bio> <spots> <counts folder> <out.png> <seed> <W> <type> [which pick of that type]
import sys,json; _z=sys.argv; from compound_fit import *; import compound_fit as CF
from PIL import Image,ImageDraw,ImageFont; import contourpy; from scipy.ndimage import zoom,gaussian_filter as GF,binary_dilation
from tier1_look_draw import turn,F as FT,INK,BG
GROUND={17:'line',18:'shore',27:'step',28:'contour',37:'ring',38:'contour',47:'loose',48:'line'}
def lay(d,W,b,u,w,PY,n):   # yard first, then n plots, each the best by the landform's own rule and beside one that stands. All in the circle, all joined on foot
    c=d['cell']; b=b%100; P,Y=PY[b in STEEP]; r=int(W/2/c)+1; H=d['H']; s=np.s_[u-r:u+r+1,w-r:w+r+1]; a,e=np.indices((2*r+1,)*2)-r; q=np.hypot(a,e)*c; lab,_=label((d['k'][s]==1)&(q<=W/2)); h=H[s]; how=GROUND[b]
    if how=='line':
        z_=np.stack([a.ravel(),e.ravel()]); low=(h<=np.percentile(h[q<=W/2],45))&(q<=W/2); m=np.cov(np.stack([a[low],e[low]])); v=np.linalg.eigh(m)[1][:,1]; mid=[a[low].mean(),e[low].mean()]; cost=np.abs((a-mid[0])*v[1]-(e-mid[1])*v[0])*c
    else: cost=np.full(q.shape,0.)
    if how=='shore': cost=EDT(~(d['icethick'][s]>.4))*c if (d['icethick'][s]>.4).any() else q
    yok=Y[s]&(q<=W/2-20)&(lab>0); assert yok.any()
    yc=np.where(yok,q*.5+cost*.6,9e9); y=np.unravel_index(yc.argmin(),q.shape); L_=lab==lab[y]; ok=P[s]&(q<=W/2-10)&L_
    if how in('contour','step'): cost=np.abs(h-h[y])*3
    if how=='ring': cost=np.abs(q-W*.36)*2
    got=[]; busy=np.maximum(abs(a-a[y]),abs(e-e[y]))<4
    while len(got)<n:
        near=np.full(q.shape,9e9)
        for g in got+[y]: near=np.minimum(near,np.hypot(a-a[g],e-e[g])*c)
        v=np.where(ok&~busy&(near<=70),cost+.25*near+.12*q,9e9); i=np.unravel_index(v.argmin(),v.shape)
        if v[i]>=9e9: break
        got.append(i); busy|=np.maximum(abs(a-a[i]),abs(e-e[i]))<3
    f=lambda i:(int(a[i]+u),int(e[i]+w)); return f(y),[f(i) for i in got]
def ways(y,G):   # each plot joined to the nearest that is joined already
    don=[y]; todo=list(G); o=[]
    while todo: t,k=min(((t,k) for t in todo for k in don),key=lambda v:np.hypot(v[0][0]-v[1][0],v[0][1]-v[1][1])); o.append((k,t)); don.append(t); todo.remove(t)
    return o
def panel(d,W,b,u,w,PY,n,size=(1048,700),span=480):
    c=d['cell']; H=d['H']; y,G=lay(d,W,b,u,w,PY,n); N=int(span*size[0]/size[1]/2/c)+4; s=np.s_[u-N:u+N+1,w-N:w+N+1]; h=H[s]; X,Z=size; m=Z/span; qx,qz=np.meshgrid((np.arange(X)-X/2)/m/c+N,(np.arange(Z)-Z/2)/m/c+N); f=lambda v,o=1:map_coordinates(v.astype('f4'),[qz,qx],order=o,mode='nearest'); hi=GF(f(h,3),2)
    gz,gx=np.gradient(hi,1/m); sh=np.clip(.80-.42*(gx*.7+gz*.7)/np.sqrt(1+gx**2+gz**2)-.10*np.hypot(gx,gz),.3,1); im=np.stack([sh*236,sh*240,sh*246],-1)
    ice=f(d['icethick'][s]>.4)>.5; im[ice]=(168,186,198); wet=binary_dilation(ice,iterations=9)
    P=lambda z,x:((x-w)*c*m+X/2,(z-u)*c*m+Z/2); K=Image.new('L',(X,Z),0); g=ImageDraw.Draw(K); r=lambda p,a:(P(*p)[0]-a*m,P(*p)[1]-a*m,P(*p)[0]+a*m,P(*p)[1]+a*m)
    g.rectangle(r(y,28),fill=255)
    for p in G: g.rectangle(r(p,18),fill=255)
    for p,q in ways(y,G): g.line((*P(*p),*P(*q)),fill=255,width=int(16*m))
    k=np.asarray(K)/255.; foot=GF(k,6*m)>.42; out=EDT(~foot)/m; skirt=np.clip(1-out/30,0,1)*(~ice); rng=np.random.default_rng(5); rough=GF(rng.normal(size=(Z,X)),3); rough/=abs(rough).max(); a=np.where(foot,.86,np.clip(skirt*.8+rough*.35*(skirt>0),0,.8))[...,None]; dark=np.stack([sh*92,sh*90,sh*88],-1); im=im*(1-a)+dark*a
    I=Image.fromarray(np.clip(im,0,255).astype('u1')); g=ImageDraw.Draw(I); cg=contourpy.contour_generator(z=hi)
    for l in np.arange(np.floor(hi.min()/5)*5,hi.max(),5):
        for v in cg.lines(l):   # none on the lake
            for q0,q1 in zip(v[:-1],v[1:]):
                if not wet[min(int(q0[1]),Z-1),min(int(q0[0]),X-1)]: g.line((*q0,*q1),fill=(120,128,138) if l%25 else (70,76,86),width=1 if l%25 else 3)
    for p,q in ways(y,G): g.line((*P(*p),*P(*q)),fill=(205,200,190),width=max(3,int(4*m)))
    g.rectangle(r(y,20),fill=(150,144,134),outline=(20,22,26),width=4)
    for p in G: g.rectangle(r(p,10),fill=(222,220,214),outline=(20,22,26),width=3)
    for v in contourpy.contour_generator(z=foot.astype('f4')).lines(.5): g.line([tuple(q) for q in v],fill=(20,22,26),width=3)
    t='100 m'; g.rectangle((X-40-100*m,Z-34,X-40,Z-26),fill=INK); g.text((X-40-60*m,Z-72),t,font=FT(27,True),fill=INK,stroke_width=3,stroke_fill=(240,240,242))
    A=np.array(G); fall=[float(np.ptp(H[z-1:z+2,x-1:x+2])) for z,x in G]; area=foot.sum()/m/m/1e4; z_,x_=np.nonzero(foot); pts=np.stack([z_,x_],-1)[::37]/m; far=max(np.hypot(*(pts-q).T).max() for q in pts[::19])
    return I,dict(plots=len(G),yard_fall=round(float(np.ptp(H[y[0]-2:y[0]+3,y[1]-2:y[1]+3])),1),worst_plot=round(max(fall),1),middle_plot=round(float(np.median(fall)),1),rise=round(float(np.ptp([H[p] for p in G+[y]])),1),ha=round(area,1),long=round(float(far)),home=round(float(np.hypot(u-d['i'][0],w-d['i'][1])*c/1000),1))
if __name__=='__main__':
    s=int(_z[5]); W=int(_z[6]); b=int(_z[7]); d=field('n',s); J=json.load(open(f'{_z[3]}/c{s}.json'))[f'{W} 4']; PY={0:plots(d,4),1:plots(d,*CUT)}; Q=[p for p in J['14 6 2 2']['pick'] if p[0]==b]
    for n,p in enumerate(Q):
        if len(_z)>8 and n!=int(_z[8]): continue
        I,m=panel(d,W,b,p[3],p[4],PY,STATIONS[W]); print(n,p,m); nm=PLACES[b][0]; im=Image.new('RGB',(1080,112+I.size[1]+200),BG); g=ImageDraw.Draw(im); g.text((20,14),f'A compound at {nm}, seed {s}',font=FT(40,True),fill=INK); g.text((20,66),f"From above. 12 km land, my tools. Not from the game. {m['home']} km from home.",font=FT(25),fill=INK); im.paste(I,(16,112)); y=112+I.size[1]+14
        for x,yy,col,sz,tx in((20,y,(222,220,214),26,'Station plot, 20 m'),(330,y,(150,144,134),34,'Yard, 40 m'),(570,y,(92,90,88),34,'Her own ground, fading out'),(20,y+50,(168,186,198),34,'Lake ice')) if b==18 else ((20,y,(222,220,214),26,'Station plot, 20 m'),(330,y,(150,144,134),34,'Yard, 40 m'),(570,y,(92,90,88),34,'Her own ground, fading out')): g.rectangle((x,y+2+(yy-y),x+sz,yy+2+sz),fill=col,outline=INK,width=3); g.text((x+46,yy),tx,font=FT(26),fill=INK)
        g.text((20 if b!=18 else 250,y+50),'Thin lines: every 5 m of height.',font=FT(26),fill=INK); g.text((20,y+100),f"{m['plots']} plots. Lowest to highest: {m['rise']:.0f} m. Her ground: {m['ha']} ha, {m['long']} m long.",font=FT(26,True),fill=INK); im.save(_z[4].replace('.png',f'_{b}_{n}.png'))
