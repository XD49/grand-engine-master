# LD-CROWN-1: the top from the start and from above, with a closed cliff band and the tower for scale. The band is raised for the picture, no land is built
# python crown_draw.py load <dumps> <name> <seed> <out.pkl>  |  draw <B.pkl> <last.pkl> <outdir>  |  measure <B.pkl> <last.pkl>
import sys,pickle; _a=sys.argv; import open_draw; from open_draw import *; from eight import summit; from scipy.ndimage import distance_transform_edt as edt,gaussian_filter,binary_dilation,zoom
RISE_=(22,30); SUBT='Seed 1, my tools, not the game. The cliff band is only drawn in.'
if _a[1]=='load':
    d=field(_a[3],int(_a[4])); m=summit(d); m=m[0] if isinstance(m,tuple) else m; pickle.dump(dict(H=d['H'],c=d['cell'],S=d['S'],st=d['st'],h0=d['h0'],i=d['i'],m=m,L=d['L'],sl=d['sl']),open(_a[5],'wb')); print(d['S'],d['st'],d['h0'],m.sum(),d['cell']); sys.exit()
from scipy.ndimage import label,map_coordinates
def noise(sh,cells,seed):
    r=np.random.default_rng(seed); q=r.standard_normal([int(v/cells)+4 for v in sh]); return zoom(q,[(v+2*cells)/(k-1) for v,k in zip(sh,q.shape)],order=3)[:sh[0],:sh[1]]
def closed(H,m,c):   # the band: 22 to 30 m of extra rise within the first 9 m or so inside the foot line, all the way round. Then a ledge: 45 m farther in it has faded out, so the peak keeps its shape. Gives the land and the band
    D=gaussian_filter(edt(m)*c,1); n=noise(H.shape,60/c,3); up=RISE_[0]+(RISE_[1]-RISE_[0])*np.clip(.5+n*.35,0,1); w=9+2*np.clip(noise(H.shape,30/c,5),-1,1); x=np.clip((D-w)/45,0,1); q=np.unravel_index(np.where(m,H,-9e9).argmax(),H.shape); zz,xx=np.indices(H.shape); up=up*np.clip((np.hypot(zz-q[0],xx-q[1])*c-12)/40,0,1); return np.where(m,H+up*np.clip(D/w,0,1)*(1-x*x*(3-2*x)),H),m&(D<=w+3)
def fine(d,R=1500,k=4):   # the crown on a grid four times finer
    c=d['c']; p=d['S']['peak']; j,i=int(p[0]/c),int(p[1]/c); r=int(R/c); H=d['H'][i-r:i+r+1,j-r:j+r+1]; m=d['m'][i-r:i+r+1,j-r:j+r+1]; n=(2*r)*k+1; q=np.linspace(0,2*r,n); Q=np.meshgrid(q,q,indexing='ij'); h=map_coordinates(H,Q,order=3); M=gaussian_filter(map_coordinates(m.astype(float),Q,order=1),3)>.5; return h,M,c/k,(j-r)*c,(i-r)*c
def shut(H,c,top):   # may bare hands (60 degrees) come from outside to the top?
    gz,gx=np.gradient(H,c); s=np.degrees(np.arctan(np.hypot(gx,gz)))<=60; l,_=label(s,np.ones((3,3))); t=l[top[0]-8:top[0]+9,top[1]-8:top[1]+9]; o=set(np.unique(np.r_[l[0],l[-1],l[:,0],l[:,-1]]))-{0}; return not(o&(set(np.unique(t))-{0}))
def names(g):   # the name plates on the picture of the new top, placed by hand for seed 1
    def lab(x,y,s,to=None):
        w=g.textlength(s,font=F(27,True))
        if to: g.line((x-4,y+18,*to),fill=(28,30,34),width=3)
        g.rounded_rectangle((x-10,y-2,x+w+10,y+40),8,fill=(250,250,250),outline=(28,30,34),width=2); g.text((x,y),s,font=F(27,True),fill=(28,30,34))
    lab(610,168,"The tower's place",(548,186)); lab(690,1030,"The tower's place",(550,1062)); lab(330,1300,'Summit biome: all'); lab(330,1344,'ground inside the cliff')
def pt(g,v,eye,look,fov,up,w,P):   # a point of the land on the picture
    ppd=w/fov; a0=np.arctan2(look[1]-eye[1],look[0]-eye[0]); a=np.arctan2(P[1]-eye[1],P[0]-eye[0]); q=(a0-a+np.pi)%(2*np.pi)-np.pi; D=np.hypot(P[0]-eye[0],P[1]-eye[1]); return w/2+np.degrees(q)*ppd,(up-np.degrees(np.arctan2(P[2]-eye[2],D)))*ppd,D
if _a[1]=='measure':   # how high the band is, and whether it still closes on coarser ground or with a steeper climb limit
    for p,nm in zip(_a[2:4],('dip B','deep dip')):
        d=pickle.load(open(p,'rb')); h,M,c,ox,oz=fine(d); H,Z=closed(h,M,c); t=np.unravel_index(np.where(M,H,-9e9).argmax(),H.shape); U=[]; V=[]
        for a in range(0,360,5):   # a straight line out from the top. U: the highest unbroken piece over 60 degrees, from 24 m inside the foot to 10 m outside. V: the same, only inside the blue band
            P=np.array([(t[0]+q/c*np.sin(np.radians(a)),t[1]+q/c*np.cos(np.radians(a))) for q in np.arange(0,900,c)]); i=P.astype(int); L=max(n for n,q in enumerate(i) if M[q[0],q[1]]); k=slice(max(L-10,0),L+4); v=map_coordinates(H,P[k].T,order=1)[::-1]; z=Z[i[k][:,0],i[k][:,1]][::-1]; dv=np.diff(v)
            for o,ok in((U,np.ones(len(dv),bool)),(V,z[1:]|z[:-1])):
                cur=best=0
                for q,e in zip(dv,ok): cur=cur+q if e and np.degrees(np.arctan(q/c))>60 else 0; best=max(best,cur)
                o.append(best)
        f=lambda r:'none in %d of 72, q25 %d, middle %d, q75 %d, max %d'%(sum(q==0 for q in r),*np.percentile(r,[25,50,75,100])); print(nm,'| near the foot:',f(U),'| in the band:',f(V))
        def closes(G,g,lim):   # what bare hands can hold on this grid, and which pieces hang together
            gz,gx=np.gradient(G,g); s=np.degrees(np.arctan(np.hypot(gx,gz)))<=lim; l,_=label(s,np.ones((3,3))); return s,l
        for n in(1,2,4):
            for lim in((60,62,65) if n==1 else (60,)):
                op=0
                for y in range(n):
                    for x in range(n): s,l=closes(H[y::n,x::n],c*n,lim); r=max(1,8//n); q=((t[0]-y)//n,(t[1]-x)//n); tt=set(np.unique(l[max(q[0]-r,0):q[0]+r+1,max(q[1]-r,0):q[1]+r+1]))-{0}; op+=bool(tt&(set(np.unique(np.r_[l[0],l[-1],l[:,0],l[:,-1]]))-{0}))
                print('   grid %.2f m, limit %d: open in %d of %d ways to lay it'%(c*n,lim,op,n*n))
if _a[1]=='draw':
    vs={}; A=[pickle.load(open(p,'rb')) for p in _a[2:4]]; from skyline import view; W_=1048
    for d,nm,ti in zip(A,('B','last'),('The new top: dip B','The top with the deep dip')):
        h,M,c,ox,oz=fine(d); H,Z=closed(h,M,c); t=np.unravel_index(np.where(M,H,-9e9).argmax(),H.shape); top=(ox+(t[1]+.5)*c,oz+(t[0]+.5)*c,float(H[t])); print(nm,'open before',not shut(h,c,t),'open now',not shut(H,c,t),'top',round(top[2]-d['h0']),round(float(h.max()-d['h0'])),'across',round(2*np.sqrt(M.sum()*c*c/np.pi)))
        big=dict(d); bh=d['H'].copy(); r=int(1500/d['c']); j,i=int(d['S']['peak'][0]/d['c']),int(d['S']['peak'][1]/d['c']); bh[i-r:i+r+1,j-r:j+r+1]=H[::4,::4]
        st=d['st']; e=(st[0],st[1],float(d['h0'])+1.7); up,dn,fov=24,3,40; v,_=view(bh,d['c'],e,top[:2],fov=fov,W=W_*2,up=up,down=dn); v1=v.resize((W_,v.size[1]//2),Image.LANCZOS).convert('RGB'); g=ImageDraw.Draw(v1); a=pt(g,v1,e,top[:2],fov,up,W_,top); b=pt(g,v1,e,top[:2],fov,up,W_,(top[0],top[1],top[2]+TOWER)); g.line((a[0],a[1]+2,b[0],b[1]),fill=(24,26,30),width=4); g.ellipse((b[0]-5,b[1]-5,b[0]+5,b[1]+5),fill=(250,250,245)); v1=v1.crop((0,40,W_,v1.size[1]))
        # from above: from the start's side, turned 40 degrees, 520 m out and 330 m over the top
        u=np.array(st)-np.array(top[:2]); an=np.arctan2(u[1],u[0])+np.radians(40); e2=(top[0]+520*np.cos(an),top[1]+520*np.sin(an),top[2]+330); up2,dn2,fv=-17,57,62
        v,_=view(H,c,(e2[0]-ox,e2[1]-oz,e2[2]),(top[0]-ox,top[1]-oz),fov=fv,W=W_*2,up=up2,down=dn2,far=2600,paint=[(Z,(74,112,150))]); v2=v.resize((W_,v.size[1]//2),Image.LANCZOS).convert('RGB'); g=ImageDraw.Draw(v2)
        a=pt(g,v2,e2,top[:2],fv,up2,W_,top); b=pt(g,v2,e2,top[:2],fv,up2,W_,(top[0],top[1],top[2]+TOWER)); g.line((a[0],a[1],b[0],b[1]),fill=(24,26,30),width=8); g.ellipse((b[0]-7,b[1]-7,b[0]+7,b[1]+7),fill=(250,250,245),outline=(24,26,30))
        im=Image.new('RGB',(W,112+44+v1.size[1]+14+44+v2.size[1]+10),BG); g=ImageDraw.Draw(im); head(g,ti,SUBT); y=106; g.text((20,y),'From the start',font=F(29,True),fill=INK); im.paste(v1,(16,y+44)); y+=44+v1.size[1]+10; g.text((20,y),'From above. Blue marks the cliff band',font=F(29,True),fill=INK); im.paste(v2,(16,y+44)); names(g); im.save(f'{_a[4]}/crown_{nm}.png'); print(im.size,v1.size,v2.size); vs[nm]=(v1,v2)
    im=Image.new('RGB',(W,3000),BG); g=ImageDraw.Draw(im); head(g,'Dip B beside the deep dip',SUBT); y=106
    for q,h0_ in((0,430),):
        for nm,ti in(('B','Dip B'),('last','The deep dip')):
            v=vs[nm][q]; v=v.crop((0,0,W_,h0_ or v.size[1])); v=v if q==0 else v.resize((W_*3//4,v.size[1]*3//4),Image.LANCZOS); g.text((20,y),ti+(', from the start' if q==0 else ', from above'),font=F(29,True),fill=INK); im.paste(v,(16,y+44)); y+=54+v.size[1]
    im.crop((0,0,W,y+6)).save(_a[4]+'/crown_two_dips.png')
