# the words as the game keeps them, with dawn at ONE moment after the laying (it comes nearer while the fire burns). 20 calm fires, log mend b153983fe
# usage: night.py new_0.log new_17.log. "A stick burns" is taken as the first 330 s (these logs do not hold the game's own test)
import re,sys
F={}
for i,f in enumerate(sys.argv[1:]):
    for l in open(f,encoding='utf-8',errors='replace'):
        m=re.search(r'TWO EACH (.*?)\|(\w+)\|([\d.]+)\|(.*)',l)
        if m: F[i,m[1]]=(m[2]=='lives',float(m[3]),[[float(x) for x in c.split(',')] for c in m[4].split() if re.match(r'^[\d.,-]+$',c)])
print(len(F),'fires, the night is 600 s, the day 1200 s')
for name,marg in (('flat 15 s (the game now)',lambda H:15),('10 %, at least 15 s (ruled, not built)',lambda H:max(15,.1*H))):
    print('margin',name)
    for D in (370,450,500,550,600,700,900,1200,1800):
        n=py=wy=wn=wne=un=ush=turns=0; pf=set(); wf=set(); uf={}; short=0
        for k,(lives,end,cs) in F.items():
            ok=lives or end>=D; was=p='no'; short+=not ok
            for c in cs:
                H=D-c[0]
                if H<=0 or len(c)<2: continue
                n+=1; past=marg(H); sure=c[1]*.92; loose=c[0]<330; wide=c[5]*.92 if loose and len(c)>5 else None
                p='yes' if sure>=H+(0 if p=='yes' else past) else 'no'
                if p=='yes' and not ok: py+=1; pf.add(k)
                need=H+(0 if was=='yes' else past)
                if sure>=need and (wide is None or wide>=need): s='yes'
                elif wide is not None and sure>=H+(past if was=='no' else 0): s='unsure'
                else: s='no'
                if s=='yes' and not ok: wy+=1
                if s=='no' and ok: wn+=1; wne+=loose; wf.add(k)
                if s=='unsure': un+=1; ush+=not ok; uf[k]=c[0]
                was=s
        u=sorted(uf.values()); print(f' dawn {D:4} s after the laying: really short {short} of {len(F)}; plain count alone wrong yes {py} in {len(pf)} fire(s); three states: wrong yes {wy}, wrong no {wn} of {n} ({wne} while the sticks burn) in {len(wf)} fires, "too soon" {un} ({100*un/n:.0f} %) in {len(uf)} fires, last at {u[0] if u else 0:.0f} to {u[-1] if u else 0:.0f} s, middle {u[len(u)//2] if u else 0:.0f}; of those the fire fell short in {ush}')
