# RAID-TABLES-1: walks a raid second by second on the curve. python sums.py
FROM=[20,40,60,75,90]; SIZE=[3,5,9,12,15]; WAIT=[20,17,13,10,8]
TODAY=[(0,2),(22,3),(42,5),(60,8),(75,10),(86,12),(96,13),(103,15),(108,16)]
def level(a): return max([i for i,f in enumerate(FROM) if a>=f],default=0)
def raid(start,per_min,secs,fall=None,floor=0):
    a=start; nxt=0; out=[]
    for t in range(secs+1):
        if t>=nxt: L=level(a); out.append((t,SIZE[L],L+1)); nxt=t+WAIT[L]
        a=max(floor,min(100,a+per_min/60))
    return out
def tot(w,t): return sum(x[1] for x in w if x[0]<=t)
if __name__=="__main__":
    print("today",[(t,tot([(x,n,0) for x,n in TODAY],t)) for t in (30,60,90,108,120,180)])
    for name,s,r in (("siege 1, in the light",20,20+24),("siege 1, not in the light",20,20),("siege 2, in the light",60,10+24),("explore, in the light",20,24)):
        w=raid(s,r,240); print(name,"start",s,"per min",r,[(t,tot(w,t)) for t in (30,60,90,108,120,180,240)]); print("   ",[x for x in w if x[0]<=120])
    for i,f in enumerate(FROM): print("level",i+1,"free after",f/2,"s behind rock,",f/1,"s in trees;",round(SIZE[i]*60/WAIT[i]),"machines a minute")
