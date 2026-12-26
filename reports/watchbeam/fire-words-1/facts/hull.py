# python hull.py <hullfire log>: what the falling snow takes from the hull fire (the fire's own formula, from the log), and each count against the real last flame
import sys,re
f=sys.argv[1]; dims={}; secs=[]; cur=None; counts=[]
for l in open(f,encoding='utf-8',errors='replace'):
    m=re.match(r'NEW \S+ \S+ #(\d+) \w+ ([\d.]+) cm x ([\d.]+) m',l)
    if m: dims[m[1]]=(float(m[2]),float(m[3])); continue
    m=re.match(r'SEC (\S+) (\S+) he.*?; (\w+), falls ([\d.]+) cm/h, wind (\S+) m/s; fires (\d+)(?:; ([\d.]+) kW, (\d+) flaming)?',l)
    if m: cur=dict(t=float(m[1]),face=m[2],k=m[3],fall=float(m[4]),wind=float(m[5]),kw=float(m[7] or 0),fl=int(m[8] or 0),snow=0.,land=0.,cover=0.,n=0,roof=0); secs.append(cur); continue
    m=re.match(r'  #(\d+) \w+',l)
    if m and cur is not None:
        cm,ln=dims.get(m[1],(0,0)); parts=re.findall(r'\[(\w+) heat [^\]]*?cover ([\d.]+)[^\]]*\]',l)
        for st,cv in parts:
            cv=float(cv); 
            if st in('F','e'):
                k=cur['fall']/3600*3*3*(cm/100*ln/len(parts))*(1-cv)*2950; cur['land']+=k; cur['snow']+=k*(1 if st=='F' else .12); cur['cover']=max(cur['cover'],cv); cur['n']+=1
        cur['roof']+=l.count('roofed'); continue
    m=re.match(r'COUNT (\S+) \S+ begun ([\d.]+): .*?wind ([\d.]+) m/s.*?holds ([\d.]+) s',l)
    if m: counts.append((float(m[2]),float(m[4])))
fl=[(s['t'],s['fl']>0) for s in secs]
print(f"{len(secs)} s logged, {len(counts)} counts; kinds: "+', '.join(f"{k} {sum(s['k']==k for s in secs)} s" for k in dict.fromkeys(s['k'] for s in secs)))
sn=[s for s in secs if s['fall']>0 and s['n']]
for k in dict.fromkeys(s['k'] for s in sn):
    q=[s for s in sn if s['k']==k]; print(f"{k}: hot parts {min(s['n'] for s in q)}-{max(s['n'] for s in q)}, roofed parts {sum(s['roof'] for s in q)}; snow takes mean {sum(s['snow'] for s in q)/len(q):.3f} max {max(s['snow'] for s in q):.3f} kW of the fire's mean {sum(s['kw'] for s in q)/len(q):.2f} kW ({100*sum(s['snow'] for s in q)/max(1e-9,sum(s['kw'] for s in q)):.1f} %); most cover {max(s['cover'] for s in q):.2f}")
# flame spells: ends = last second flaming before 20 s without
ends=[]; last=None
for t,b in fl:
    if b: last=t
    elif last is not None and t-last>=20 and (not ends or ends[-1]!=last): ends.append(last)
print('flames gone for 20 s after:',ends)
feeds=[float(x[1]) for x in re.finditer(r'^NEW (\S+) ',open(f,encoding='utf-8',errors='replace').read(),re.M)]
print('wood came at',sorted(set(feeds)))
for e in ends:
    lo=max([x for x in feeds if x<=e]+[0]); print(f"-- burn from last wood {lo:.0f} to {e:.0f}: count / real")
    row=[(b,h,e-b) for b,h in counts if lo+30<=b<=e]; bad=[r for r in row if r[1]>r[2]*1.1+5]
    print(f"   {len(row)} counts, over 10% too long: {len(bad)}; "+' '.join(f"{b:.0f}:{h:.0f}/{r:.0f}" for b,h,r in row[::max(1,len(row)//14)]))
