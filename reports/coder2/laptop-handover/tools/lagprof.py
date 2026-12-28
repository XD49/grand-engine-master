import sys,re,collections
f=sys.argv[1]; kind=sys.argv[2]; N=int(sys.argv[3]); th=sys.argv[4] if len(sys.argv)>4 else "main"
G=collections.OrderedDict((k,[]) for k in("r0 near","r0 north","night r1-4","day r6-9","day r10-15"))
for l in open(f,encoding="utf-8"):
    p=l.rstrip("\n").split("|")
    if p[0]!="P" or p[3]!=th or p[4]!=kind or not p[1].startswith("r"): continue
    r=int(p[1].split()[0][1:]); s=p[1].split()[1]
    g="r0 near" if r==0 and s in("hull","F6") else "r0 north" if r==0 else "night r1-4" if r<5 else None if r==5 else "day r6-9" if r<10 else "day r10-15"
    if not g: continue
    d={}
    for q in p[6:]:
        m=re.match(r"(.*) (-?[\d.]+) x([\d.]+)$",q)
        if m: d[re.sub(r"^\S+\.dll!","",m[1]).replace("GE.Survival.","").replace(" [Invoke]","")]=(float(m[2]),float(m[3]))
    G[g].append((float(p[5].split()[1]),d))
names=collections.Counter()
for g in G.values():
    for _,d in g:
        for k,(a,b) in d.items(): names[k]=max(names[k],a)
def av(g,k): return sum(d.get(k,(0,0))[0] for _,d in g)/max(1,len(g))
o=sorted(names,key=lambda k:-max(av(g,k) for g in G.values()))[:N]
print("%-62s"%"", *["%11s"%g for g in G]); print("%-62s"%"frame ms",*["%11.1f"%(sum(a for a,_ in g)/max(1,len(g))) for g in G.values()])
for k in o: print("%-62s"%k[:62],*["%11.2f"%av(g,k) for g in G.values()])
