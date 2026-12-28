# python ahead.py <hullfire log>: the weather told ahead (AHEAD lines) against what came (the SEC line that many seconds later); the count's cost; the words
import re,sys
sec={};ah=[];ms=[];words=[]
for l in open(sys.argv[1],encoding='utf-8',errors='ignore'):
    m=re.match(r'SEC ([\d.]+) (\S+) .*?; (\w+), falls ([\d.]+) cm/h, wind (-?[\d.]+) m/s',l)
    if m: sec[round(float(m[1]))]=(float(m[5]),float(m[4]),m[3]); w=re.search(r"its words '([^']*)'",l); words.append((float(m[1]),m[2],w[1] if w else '')); continue
    m=re.match(r'AHEAD ([\d.]+) \S+(.*)',l)
    if m: ah.append((float(m[1]),[(int(a),float(b),float(c)) for a,b,c in re.findall(r'\+(\d+)s (-?[\d.]+) m/s ([\d.]+) cm/h',m[2])])); continue
    m=re.search(r'; (\d+) steps, ([\d.]+) ms',l)
    if m and l.startswith('COUNT'): ms.append((float(m[2]),int(m[1])))
for k in (0,30,60,120,240):
    n=off=0; big=[]; worst=0; sn=[]
    for t,L in ah:
        for a,w,f in L:
            if a!=k: continue
            c=sec.get(round(t+k)); 
            if not c: continue
            n+=1; d=w-c[0]
            if abs(f-c[1])>.02: sn.append(round(t+k))
            if abs(d)>.3: big.append((round(t+k),w,c[0]))
    print(f'+{k}s: {n} told; snow wrong {len(sn)} at {sorted(set(sn))[:14]}; wind off by over 0.3 m/s {len(big)}: {big[:7]}')
if ms: ms.sort(); print(f'counts {len(ms)}: ms each median {ms[len(ms)//2][0]:.2f} most {ms[-1]}; ms a step {sum(m for m,_ in ms)/max(1,sum(s for _,s in ms)):.4f}')
p=None
for t,c,w in words:
    if w!=p: print(f'  words from {t:.0f} s ({c}): {w!r}'); p=w
