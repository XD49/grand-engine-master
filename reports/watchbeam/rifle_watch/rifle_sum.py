import re,sys,itertools
from collections import Counter
for blk in open(sys.argv[1],errors="ignore").read().split("####")[1:]:
    n=re.search(r"run (\d+)",blk)[1]; seq=re.findall(r" \d+:(\d+)@",re.search("nearest at each shot:(.*)",blk)[1]); body=re.search(r"RIFLEW hits.*?left\): (.*)",blk)[1]
    hp={};direct=Counter();sh=set();dead=[]
    for s,k,v,rest in re.findall(r"(\d+):(\d+)\((-?[\d.]+)([^)]*)\)",body):
        d=hp.get(k,40)-float(v); hp[k]=float(v); sh.add(s)
        if d>7.5: direct[k]+=1
        if "DEAD" in rest: dead.append((k,direct[k]))
    print("run",n,"PASS" if "SWARMB ok" in blk else "FAIL","| targets",len(set(seq)),"| longest streak",max(len(list(g)) for _,g in itertools.groupby(seq)),"| shots hitting nothing",14-len(sh),"| most direct on one",direct.most_common(2),"| dead (direct hits taken)",dead,"| damage",round(sum(40-v for v in hp.values())))
