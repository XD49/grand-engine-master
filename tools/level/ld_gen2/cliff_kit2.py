# LD-CLIFF-2, part 2: hand ways only where a cone fits, and a 4th gate. python cliff_kit2.py
from cliff_kit import *
def sites(d,up,home,rel,g,gap,foot,back,first=False):   # hand ways: foot slope and slope behind the top measured on the land, 10-14 m strips
    c=d['cell']; H=d['H']; gz,gx=np.gradient(gaussian_filter(rel,1)); P=np.argwhere(home&binary_dilation(up)&np.isfinite(d['tfoot'])&(d['D']>BARE0)&(d['W']<=0)); q=P[:,::-1].astype(float)
    n=np.c_[at(gx,q),at(gz,q)]; n/=np.hypot(*n.T)[:,None]+1e-9
    e=np.c_[-n[:,1],n[:,0]]; f=at(H,q); fs=np.degrees(np.arctan((f-at(H,q-n*14/c))/14)); bs=np.degrees(np.arctan((at(H,q+n*30/c)-at(H,q+n*10/c))/20)); lv=np.abs(at(H,q+e*8/c)-at(H,q-e*8/c))
    ok=(fs<=foot)&(bs<=back)&(lv<=2); R=np.array([h01(d['s'],x,z,9) for z,x in P]); b=[]
    if first: R=-np.array([d['D'][z,x] for z,x in P])   # nearest to the crash first
    for i in np.argsort(-R):
        z,x=P[i]
        if ok[i] and all(np.hypot(z-a,x-k)*c>gap for a,k in b) and all(np.hypot(z-a,x-k)*c>250 for a,k in g): b.append((z,x))
    B=np.zeros(up.shape,bool)
    for z,x in b: B[max(0,z-1):z+2,max(0,x-1):x+2]=True
    return b,B,ok.sum()/(home&binary_dilation(up)).sum()
def run(d,up,gate,bare,**k): return dijkstra(graph(d,times(d,up,gate=gate,bare=bare,**k)),indices=d['i0']).reshape(up.shape)/60
if __name__=='__main__':
    for s in(1,2,3):
        d=prep(s); h,up,home,rel=line(d); near=up&(d['D']<2000)&(d['sl']<=42)&(d['W']<=0); G={}
        for k in(3,4,5):
            cliff.GATES=k; g,b,gate,bare=spots(d,up,home); t=run(d,up,gate,None,hands=False); G[k]=(g,gate,t); v=t[near&np.isfinite(t)]
            print(f"seed {s} gates {k}: found {len(g)}, minutes {[round(d['tfoot'][z,x]/60,1) for z,x in g]}; on foot typical {np.median(v):.0f}, slowest tenth over {np.percentile(v,90):.0f} min; over 40 min on {(v>40).mean()*100:.0f}% of the land above")
        # the best 4th gate anywhere gentle on the line
        cliff.GATES=60; allg=spots(d,up,home)[0]; cliff.GATES=3; g3,gt3,t3=G[3]; best=None
        for z,x in allg[3:]:
            gt=gt3.copy(); gt[max(0,z-2):z+3,max(0,x-2):x+3]=True; t=run(d,up,gt,None,hands=False); v=t[near&np.isfinite(t)]; r=(np.median(v),np.percentile(v,90),(v>40).mean()*100,round(d['tfoot'][z,x]/60,1),round(d['D'][z,x]))
            if best is None or r[0]<best[0]: best=r
        print(f"   gate places in all {len(allg)}; best 4th: typical {best[0]:.0f}, tenth {best[1]:.0f}, over 40 on {best[2]:.0f}%, stands {best[3]} min, {best[4]} m from the crash" if best else '   no other gate place')
        for nm,gap,f,bk in(('old rule',450,60,90),('cone fits, foot<=20',450,20,90),('foot<=15',450,15,90),('foot<=20, back<=30',450,20,30),('foot<=20, back<=30, gap 300',300,20,30)):
            b,B,sh=sites(d,up,home,rel,g3,gap,f,bk); t=run(d,up,gt3,B); m=near&np.isfinite(t3)&np.isfinite(t); dd=(t3-t)[m]; w=[d['D'][z,x] for z,x in b]
            print(f"   {nm}: {sh*100:.0f}% of the line fits, {len(b)} hand ways, {sum(q<1500 for q in w)} within 1.5 km, nearest {min(w) if w else 0:.0f} m; typical {np.median(t[m]):.0f} min, saves 5 or more on {(dd>=5).mean()*100:.0f}%")
