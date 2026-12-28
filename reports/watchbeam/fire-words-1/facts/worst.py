# python worst.py <gate log> <trace>: how far the raw count (no share) is over the real last flame, each second, by case and by time since the feeding
import re,sys
log=open(sys.argv[1],encoding='utf-8',errors='ignore').read()
first={m[1]:int(m[2]) for m in re.finditer(r'LOOPC (?:ok|NOT): (.+?): (\d+) s after the feeding \(\d+ pieces still cold\) the count said',log)}
real={}
for m in re.finditer(r'FIRE-STICK WHY of (.+?), from the first count: really out after (\d+) s',log):
    if m[1] in first: real[m[1]]=first[m[1]]+int(m[2])
rows={}
for l in open(sys.argv[2],encoding='utf-8',errors='ignore'):
    f=[x.strip() for x in l.split('|')]
    if len(f)<8 or f[0]=='wind fire': continue
    m=re.match(r'(wind \d+(?: and snow)?(?:, sticks joined)?),? (.+)$',f[0]); 
    if not m: print('??',f[0]); break
    k=m[1]+', '+m[2]
    if k not in real: continue
    v=f[7].split()[-1]
    try: end=float(v)
    except ValueError: continue
    t=float(f[1]); r=real[k]-t
    if t>=first[k] and r>0: rows.setdefault(k,[]).append((t,end-t,r))
B=[(0,60),(60,120),(120,240),(240,9999)]
print('case | real s | per time since the feeding (0-60, 60-120, 120-240, 240+): worst over in s (said/real then)')
need=[]
for k in real:
    out=[]
    for a,b in B:
        c=[(s-r,s,r,t) for t,s,r in rows.get(k,[]) if a<=t<b]
        if not c: out.append('-'); continue
        o,s,r,t=max(c); out.append(f'{o:+.0f} ({s:.0f}/{r:.0f})')
    print(k,'|',real[k],'|',' | '.join(out))
print('\nfalse "lasts" possible with share .92 and margin max(15 s, 10 %): counts where some dawn lies after the real end and before the said one')
for k in real:
    bad=[(t,s,r) for t,s,r in rows.get(k,[]) if min(.92*s/1.1,.92*s-15)>r]
    if bad: print(k,len(bad),'of',len(rows[k]),'from',bad[0][0],'to',bad[-1][0],'s; worst',max(((.92*s-r)/r,s,r) for t,s,r in bad if r>20) if any(r>20 for _,_,r in bad) else '')
