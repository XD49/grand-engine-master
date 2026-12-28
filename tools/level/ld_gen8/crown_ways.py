# LD-CROWN-2: two ways to close the top: finer ground at the crown, or cliff pieces set by rule. Measures only, nothing is built. python crown_ways.py <dip B.pkl> <deep dip.pkl> <out.json>
import sys,json,pickle; _b=sys.argv; sys.argv=[_b[0],'none']; from crown_draw import *; o={}
def closes(G,g,lim,t):   # does ground no steeper than lim join the top to the outside?
    gz,gx=np.gradient(G,g); l,_=label(np.degrees(np.arctan(np.hypot(gx,gz)))<=lim,np.ones((3,3))); r=max(1,int(20/g)); tt=set(np.unique(l[max(t[0]-r,0):t[0]+r+1,max(t[1]-r,0):t[1]+r+1]))-{0}; return not tt&(set(np.unique(np.r_[l[0],l[-1],l[:,0],l[:,-1]]))-{0})
for p,nm in zip(_b[1:3],('dip B','deep dip')):
    d=pickle.load(open(p,'rb')); h,M,c,ox,oz=fine(d); H,Z=closed(h,M,c); e=np.unravel_index(np.where(M,H,-9e9).argmax(),H.shape); w=int(420/c); cut=lambda A:A[e[0]-w:e[0]+w+1,e[1]-w:e[1]+w+1]; U=np.meshgrid(*[np.linspace(0,2*w,8*w+1)]*2,indexing='ij'); up=lambda A:map_coordinates(cut(A).astype(float),U,order=1); h,H,M,Z=up(h),up(H),up(M)>.5,up(Z)>.5; c/=4   # the band exactly as drawn, 2.45 m, read on a finer grid
    t=np.unravel_index(np.where(M,H,-9e9).argmax(),H.shape); r=o[nm]={}
    zz,xx=np.nonzero(Z); r['square_m']=round(float(max(np.ptp(zz),np.ptp(xx))*c+40)); r['band_ha']=round(float(Z.sum()*c*c/1e4),2)
    for n in(1,2,3,4,6,8,12,16):
        for lim in(60,61,62,65):
            q=[(y,x) for y in range(0,n,max(1,n//4)) for x in range(0,n,max(1,n//4))]; r[f'grid {c*n:.2f} limit {lim}']=[sum(not closes(H[y::n,x::n],c*n,lim,((t[0]-y)//n,(t[1]-x)//n)) for y,x in q),len(q)]
    # pieces: one every 10 m along the foot line, on the land as it is (no band). How far the land rises and falls across each
    from contourpy import contour_generator
    L=max(contour_generator(z=gaussian_filter(M.astype(float),6)).lines(.5),key=len)[:,::-1]; s=np.r_[0,np.cumsum(np.hypot(*np.diff(L,axis=0).T))*c]; r['foot_line_m']=round(float(s[-1])); P=np.c_[np.interp(np.arange(0,s[-1],10),s,L[:,0]),np.interp(np.arange(0,s[-1],10),s,L[:,1])]; T=np.roll(P,-1,0)-np.roll(P,1,0); T/=np.hypot(*T.T)[:,None]; N=np.c_[-T[:,1],T[:,0]]; at=lambda q:map_coordinates(h,q.T,order=1); inn=map_coordinates(M.astype(float),(P+N*10/c).T,order=1)>map_coordinates(M.astype(float),(P-N*10/c).T,order=1); N[~inn]*=-1
    S_=np.degrees(np.arctan((at(P+N*12/c)-at(P-N*12/c))/24)); y0=at(P-N*4/c); r['pieces']=len(P); r['slope_across_q10_mid_q90_max']=[round(float(v)) for v in np.percentile(S_,[10,50,90,100])]; step=np.abs(np.diff(np.r_[y0,y0[0]])); r['step_between_neighbours_mid_q90_max']=[round(float(v),1) for v in np.percentile(step,[50,90,100])]
    for top in(15,25,30):   # how deep a piece must reach into the slope before its top meets the ground, up to 60 m
        w=np.arange(0,61,1.); A=np.stack([at(P+N*v/c) for v in w]); up=A>=(y0+top); dp=np.where(up.any(0),w[up.argmax(0)],99); r[f'depth_for_{top}m_mid_q90_over60']=[round(float(np.median(dp))),round(float(np.percentile(dp,90))),int((dp>60).sum())]
json.dump(o,open(_b[3],'w'),indent=1); print(json.dumps(o,indent=0))
