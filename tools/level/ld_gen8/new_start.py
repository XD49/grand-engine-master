# NEW-START-1: the five starts under the height limit: the massif from there, what stands between, the walk to the snowfield. Uses forest_rule.py, forest_marks.py (walks), skyline.py.
# python new_start.py <folder with g_<seed>.bin> <folder for pictures> <out.json> <seeds...>
import sys,json; _a=sys.argv; from forest_rule import *; sys.argv=[_a[0],'','','1']; from forest_marks import walks; sys.argv=_a
from scipy.sparse.csgraph import dijkstra; from scipy.ndimage import map_coordinates; from skyline import view; from PIL import Image,ImageDraw,ImageFont
LIMIT=15; NAMES=('dead forest','storm coast','cliffs','river flats','hollow','bare ridge','high ground','snowfield'); CROWN=286; W=1080; INK=(34,38,44)
F_=lambda s,B=False:ImageFont.truetype('C:/Windows/Fonts/'+('arialbd.ttf' if B else 'arial.ttf'),s)
def one(p,s,out):
    f=facts(net(f'{p}/g_{s}.bin')); F,e=forest(f); st=start({**f,'foot':f['foot']&(f['up']<=LIMIT)},F); i=st['i']; C=f['C']; t=f['H']+f['W']; B=tidy(f,rule(f,e)); I=np.indices(t.shape); R=np.hypot(I[0]-i[0],I[1]-i[1])*C; q=dict(seed=s,start=xz(f,i),up=round(float(f['up'][i]),1),patch_ha=round(st['ha']),near=st['pas'])
    pk=np.unravel_index(np.where(f['L'],t,-1e9).argmax(),t.shape); ey=t[i]+1.7; D=float(R[pk]); q.update(peak=xz(f,pk),peak_m=round(D),peak_up=round(float(t[pk]-t[i])),peak_deg=round(float(np.degrees(np.arctan2(t[pk]-ey,D))),1))
    # the line of sight to the top: the highest angle on the way, and how much of the summit shows over it
    d=np.arange(12,D-60,C/2); ln=[i[0]+(pk[0]-i[0])*d/D,i[1]+(pk[1]-i[1])*d/D]; h=map_coordinates(t,ln,order=1); an=np.degrees(np.arctan2(h-ey,d)); top=np.degrees(np.arctan2(t[pk]-ey,D)); q['summit_seen']=bool(an.max()<=top); m=int(an.argmax()); q['light_needs_m']=round(max(0,float(ey+np.tan(np.radians(an[m]))*D-t[pk])),1); q['hider']=dict(m=round(float(d[m])),up=round(float(h[m]-t[i])))   # how high over the top a light must stand to show at the start, and what hides it
    far=d<D-1700; k=int(an[far].argmax()) if far.any() else 0; q['between']=dict(m=round(float(d[k])),up=round(float(h[k]-t[i])),deg=round(float(an[k]),1))   # the highest thing before the massif itself begins
    hid=ey+np.tan(np.radians(an[far].max()))*D if far.any() else -1e9; q['top_showing_m']=round(float(t[pk]-max(hid,t[i])))
    # the massif = joined ground over CROWN round the top. Every direction that has some of it: does any of it show?
    lab,_=label((f['up']>=CROWN)&f['L']); M=lab==lab[pk]; az=np.degrees(np.arctan2(I[0]-i[0],I[1]-i[1])); ap=np.degrees(np.arctan2(pk[0]-i[0],pk[1]-i[1])); rel=(az-ap+180)%360-180; q['massif_deg']=[round(float(v)) for v in(rel[M].min(),rel[M].max())]; n=seen=0; loss=[]
    for a in np.arange(rel[M].min(),rel[M].max(),.5):
        r=np.arange(12,7000,C); z,x=i[0]+r/C*np.sin(np.radians(ap+a)),i[1]+r/C*np.cos(np.radians(ap+a)); ok=(z>0)&(x>0)&(z<t.shape[0]-1)&(x<t.shape[1]-1); z,x,r=z[ok],x[ok],r[ok]; h=map_coordinates(t,[z,x],order=1); m=M[np.rint(z).astype(int),np.rint(x).astype(int)]
        if not m.any(): continue
        an=(h-ey)/r; n+=1; best=np.maximum.accumulate(an); vis=(an>=best-1e-9)&m; seen+=vis.any()
    q['massif_shows']=round(100*seen/max(n,1))
    # walks, on ground up to 42 degrees
    P=f['foot']&(R<=4500); lb,_=label(P,np.ones((3,3))); P=lb==lb[i]; c,ix,G=walks(f,P); w,pr=dijkstra(G,directed=False,indices=ix[i],return_predecessors=True); Wk=np.full(P.shape,np.inf); Wk[tuple(c.T)]=w; o=np.where((B==7)&P,Wk,np.inf); j=np.unravel_index(o.argmin(),o.shape); path=[ix[j]]
    while path[-1]!=ix[i]: path.append(pr[path[-1]])
    path=c[np.array(path[::-1])]; kinds=B[tuple(path.T)]; seq=[NAMES[kinds[0]]]
    for v in kinds[1:]:
        if v>=0 and NAMES[v]!=seq[-1]: seq.append(NAMES[v])
    h=t[tuple(path.T)]; lz,_z=big(B==7,C); q['snow']=dict(walk=round(float(o[j])),straight=round(float(R[j])),at=xz(f,j),through=seq,climb=round(float(np.clip(np.diff(h),0,None).sum())),drop=round(float(np.clip(-np.diff(h),0,None).sum())),steepest=round(float(f['sl'][tuple(path.T)].max())),ha=round(float(_z[lz[j]])))
    # the ground round it: cliffs within 500 m, and the way out in 24 directions
    near=(R<=500)&f['L']; q['cliff_pc']=round(100*float((f['sl'][near]>=36).mean()),1); q['cliff45_pc']=round(100*float((f['sl'][near]>=45).mean()),1); q['nearest_cliff']=round(float(R[(f['sl']>=36)&f['L']].min())); q['cliff_above_pc']=round(100*float((t[near&(f['sl']>=36)]>t[i]).mean())); q['ground']=[round(float(v)) for v in(np.percentile(t[near],1)-t[i],np.percentile(t[near],99)-t[i])]; out_=[]
    for a in range(0,360,15):
        g=(i[0]+500/C*np.sin(np.radians(a)),i[1]+500/C*np.cos(np.radians(a))); m=np.hypot(I[0]-g[0],I[1]-g[1])*C<=40; v=np.where(m,Wk,np.inf).min(); out_.append(float(v))
    out_=np.array(out_); q['ways']=dict(direct=int((out_<=575).sum()),round_=int(((out_>575)&np.isfinite(out_)).sum()),none=int((~np.isfinite(out_)).sum()),worst=round(float(out_[np.isfinite(out_)].max())))
    # the nearest walk to a place where some of the massif over 600 m shows, and to one where the top itself shows
    u=np.argwhere((Wk<=1500)&(R<=1200)); u=u[np.argsort(Wk[tuple(u.T)])]; hi=np.argwhere(M&(t-t[i]>=600)); hi=np.r_[[pk],hi[np.linspace(0,len(hi)-1,60).astype(int)]]; q['walk_to_top']=q['walk_to_massif']=q['walk_to_300']=None; s=np.linspace(0,.977,260)[1:]
    for p in u:
        D2=hi-p; h=map_coordinates(t,[p[0]+D2[:,:1]*s,p[1]+D2[:,1:]*s],order=1); L0=np.hypot(D2[:,0],D2[:,1]); y=t[tuple(p)]+1.7; ok=((h-y)/s<=(t[tuple(hi.T)]-y)[:,None]+1).all(1); g0=s*L0[0]*C<L0[0]*C-1700
        if q['walk_to_300'] is None and ((h[0]-y)/s<=t[pk]-300-y)[g0].all(): q['walk_to_300']=round(float(Wk[tuple(p)]))
        if ok.any() and q['walk_to_massif'] is None: q['walk_to_massif']=round(float(Wk[tuple(p)]))
        if ok[0] and q['walk_to_top'] is None: q['walk_to_top']=round(float(Wk[tuple(p)]))
        if None not in(q['walk_to_300'],q['walk_to_top'],q['walk_to_massif']): break
    if out!='-': pic(f,F,B,q,i,pk,path,j,t,C,out)
    return q
def pic(f,F,B,q,i,pk,path,j,t,C,out):
    fov,up,dn=100,32,8; eye=((i[1]+.5)*C,(i[0]+.5)*C,t[i]+1.7); v,_=view(t,C,eye,((pk[1]+.5)*C,(pk[0]+.5)*C),fov=fov,W=2160,up=up,down=dn,far=7600); v=v.resize((W,v.size[1]//2),Image.LANCZOS); ppd=W/fov; im=Image.new('RGB',(W,150+v.size[1]+130+760+200),(246,246,244)); g=ImageDraw.Draw(im)
    g.text((15,10),f"The new start, seed {q['seed']}",font=F_(42,True),fill=INK); g.text((15,64),'What he sees towards the massif, 100 degrees wide.',font=F_(27),fill=INK); g.text((15,100),'My tool, not the game. Clear air, no trees.',font=F_(27),fill=INK); im.paste(v,(0,150)); x=W/2; y=max(150+(up-q['peak_deg'])*ppd,258)
    s='The top' if q['summit_seen'] else ('A front summit hides the top' if q['hider']['m']>1500 else 'This near rise hides the top'); f_=F_(28,True); w=g.textlength(s,font=f_); g.line((x,y-8,x,y-60),fill=INK,width=3); g.rounded_rectangle((x-w/2-10,y-102,x+w/2+10,y-60),8,fill=(255,255,255),outline=INK,width=2); g.text((x-w/2,y-99),s,font=f_,fill=INK)
    b=150+v.size[1]; g.text((15,b+10),f"Top: {q['peak_m']} m away, {q['peak_up']} m higher.",font=F_(29),fill=INK); g.text((15,b+48),f"Walk to the snowfield: {q['snow']['walk']} m. Straight: {q['snow']['straight']} m.",font=F_(29),fill=INK); g.text((15,b+86),'Below: the ground from above. Up is +z.',font=F_(29),fill=INK)
    y0=b+134; ends=np.array([i,j]+[tuple(p) for p in path[::5]]); mid=(ends.min(0)+ends.max(0))/2; half=max(620/C,(np.ptp(ends[:,0])/2+20),(np.ptp(ends[:,1])/2+20)/1.42); hz=int(half); hx=int(half*1.42); a,c=int(mid[0])-hz,int(mid[1])-hx; k=(W-30)/(2*hx+1); H=int(k*(2*hz+1))
    gz,gx=np.gradient(t,C); sh=np.clip(1+.55*(gx*.7-gz*.7),.62,1.25)[...,None]; col=np.full(t.shape+(3,),222.); col[B==0]=(160,178,164); col[B==7]=(242,244,248); col[f['sl']>=36]=(112,104,98); col[(f['W']>.05)&f['L']]=(190,212,228); col=np.clip(col*sh,0,255).astype('u1'); pad=np.full((2*hz+1,2*hx+1,3),200,'u1')
    za,xa=max(a,0),max(c,0); sub=col[za:a+2*hz+1,xa:c+2*hx+1]; pad[za-a:za-a+sub.shape[0],xa-c:xa-c+sub.shape[1]]=sub; im.paste(Image.fromarray(pad[::-1]).resize((W-30,H),Image.BICUBIC),(15,y0)); P=lambda p:(15+(p[1]+.5-c)*k,y0+(a+2*hz+.5-p[0])*k)
    g.line([P(p) for p in path],fill=(24,92,190),width=5); r=500/C*k; e=P(i); g.ellipse((e[0]-r,e[1]-r,e[0]+r,e[1]+r),outline=INK,width=3); g.rectangle((e[0]-17,e[1]-17,e[0]+17,e[1]+17),fill=(24,92,190),outline=(255,255,255),width=4); g.text(e,'S',font=F_(24,True),fill=(255,255,255),anchor='mm'); u=P(j); g.ellipse((u[0]-12,u[1]-12,u[0]+12,u[1]+12),fill=(255,255,255),outline=INK,width=4)
    an=np.arctan2(pk[0]-i[0],pk[1]-i[1]); L1,L2=r*.55,r*.85; A=(e[0]+L1*np.cos(an),e[1]-L1*np.sin(an)); Z=(e[0]+L2*np.cos(an),e[1]-L2*np.sin(an)); g.line((*A,*Z),fill=(170,52,40),width=7); g.polygon([(Z[0]+16*np.cos(an+o),Z[1]-16*np.sin(an+o)) for o in(0,2.3,-2.3)],fill=(170,52,40))
    y=y0+H+12; X=15
    for cc,s,wd in(((160,178,164),'Dead forest',215),((242,244,248),'Snowfield',195),((112,104,98),'Cliff ground, 36 degrees and more',480)): g.rectangle((X,y+3,X+32,y+31),fill=cc,outline=INK); g.text((X+42,y),s,font=F_(27),fill=INK); X+=wd
    y+=40; X=15; g.rectangle((X,y+3,X+32,y+31),fill=(222,222,222),outline=INK); g.text((X+42,y),'Other ground',font=F_(27),fill=INK); g.rectangle((290,y+3,322,y+31),fill=(190,212,228),outline=INK); g.text((332,y),'Ice',font=F_(27),fill=INK)
    y+=40; g.text((15,y),'Blue line: the walk to the snowfield. Ring: 500 m. Red arrow: to the top.',font=F_(27),fill=INK); im.crop((0,0,W,y+46)).save(f"{out}/new-start_seed{q['seed']}.png")
if __name__=='__main__':
    R=[]
    for s in map(int,_a[4:]): R.append(one(_a[1],s,_a[2])); print(json.dumps(R[-1]),flush=True)
    json.dump(R,open(_a[3],'w'),indent=1)
