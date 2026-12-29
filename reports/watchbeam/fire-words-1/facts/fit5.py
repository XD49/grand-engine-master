# python fit5.py <scratch>: check 7 (when the fire was at half power, how long it still burned) and false "lasts" by share and margin over the small fires run 3
import re,sys,os
S=sys.argv[1]
for i in range(1,6):
    t=open(f'{S}/fw13_g{i}.log',encoding='utf-8',errors='ignore').read()
    w=re.search(r'WHY6 the real burn: out after ([\d.]+) min; (.*)',t); out=float(w[1])
    P=[(int(a),float(b)) for a,b in re.findall(r'(\d+) min [\d.]+ kg ([\d.]+) kW',w[2]) if float(b)>0]
    m=re.search(r"7: it said '[^']*' at ([\d.]+) kW.*?; at ([\d.]+) kW, (\d+) flaming",t); half=float(m[2])
    a=next((p for p in P if p[1]<=half),None); b=[p for p in P if p[1]>half][-1]
    print(i,f'start {m[1]} kW, looked again at {half} kW: between {b[0]} and {a[0] if a else "?"} min (every 2 min); fire out at {out}: {out-(a[0] if a else out):.0f} to {out-b[0]:.0f} min left; dawn 29.0 min after the start: {29-(a[0] if a else 29):.0f} to {29-b[0]:.0f} min away')
src=open(f'{S}/worst.py').read().split("B=[(0,60)")[0]
sys.argv=['x',f'{S}/stick_g3.log',f'{S}/stick_trace3.txt']; exec(src)
def false(share,lo,frac,win=None,wf=None):
    r_={}
    for k in real:
        n=0
        for t,s,r in rows.get(k,[]):
            f=wf if win and t<win else frac
            if min(share*s/(1+f),share*s-lo)>r: n+=1
        if n: r_[k]=(n,len(rows[k]))
    return r_
tot=sum(len(v) for v in rows.values()); print('counts',tot,'fires',len(rows))
for sh in (.92,.87,.80):
    for lo,fr in ((15,.10),(15,.15),(20,.10),(30,.10),(30,.15),(45,.10)):
        f=false(sh,lo,fr); print(sh,f'max({lo} s, {fr:.0%})',sum(a for a,_ in f.values()),f)
print('--- when, at 0.87')
for lo,fr in ((15,.10),(15,.15)):
    for k in real:
        b=[t for t,s,r in rows.get(k,[]) if min(.87*s/(1+fr),.87*s-lo)>r]
        if b: print(lo,fr,k,len(b),'at',b[0],'to',b[-1],'s after the feeding')
print('--- wider only while fresh, at 0.87')
for win,wf in ((60,.15),(120,.15),(240,.15)):
    f=false(.87,15,.10,win,wf); print(f'15% for {win} s, then 10%:',f)
print('--- the price: what the plain count must say')
for d in (60,120,300,600):
    print(d,{f'{sh}/{fr:.0%}':round(max(d+15,d*(1+fr))/sh) for sh in (.92,.87) for fr in (.10,.15)})
