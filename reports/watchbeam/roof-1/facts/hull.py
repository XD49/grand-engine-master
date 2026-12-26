import sys,re
for f in sys.argv[1:]:
    cur=None; secs=[]; counts=[]; txt=open(f,encoding='utf-8',errors='replace').read().split('\n')
    for l in txt:
        m=re.match(r'SEC (\S+) (\S+) he.*?; (\w+), falls ([\d.]+) cm/h, wind (\S+) m/s; fires (\d+)(?:; ([\d.]+) kW, (\d+) flaming)?',l)
        if m: cur=dict(t=float(m[1]),k=m[3],fall=float(m[4]),kw=float(m[7] or 0),fl=int(m[8] or 0),took=0.,u=0,o=0); secs.append(cur); continue
        if l.startswith('  #') and cur:
            for p in re.findall(r'\[([Fe]) ([^\]]*)\]',l):
                x=re.search(r'snowtakes ([\d.]+)kW',p[1]); cur['took']+=float(x[1]) if x else 0
                if ' under' in p[1]: cur['u']+=1
                else: cur['o']+=1
        m=re.match(r'COUNT (\S+) \S+ begun ([\d.]+): .*?holds ([\d.]+) s',l)
        if m: counts.append((float(m[2]),float(m[3])))
    feeds=sorted({float(m[1]) for m in (re.match(r'NEW (\S+) ',l) for l in txt) if m})
    print(f.split('/')[-2],'feeds',feeds)
    k0=None
    for s in secs:
        if s['k']!=k0: print('  weather',s['t'],s['k'],s['fall']); k0=s['k']
    for k in dict.fromkeys(s['k'] for s in secs):
        q=[s for s in secs if s['k']==k and s['fall']>0 and s['u']+s['o']]
        if q: print(f"  {k}: {len(q)} s, snow takes {sum(s['took'] for s in q)/len(q):.4f} of {sum(s['kw'] for s in q)/len(q):.2f} kW, max {max(s['took'] for s in q):.3f}; parts under {sum(s['u'] for s in q)}, not {sum(s['o'] for s in q)}")
    ends=[];last=None;on=None;sp=[]
    for s in secs:
        if s['fl']>0:
            if on is None: on=s['t']
            last=s['t']
        elif on is not None and s['t']-last>=20: sp.append((on,last)); on=None
    if on is not None: sp.append((on,last))
    print('  flames',sp)
    for a,e in sp:
        for i,lo in enumerate([a]+[x for x in feeds if a<x<e]):
            hi=([x for x in feeds if a<x<e]+[e])[i]
            if hi!=e: continue
            r=[(b,h,e-b) for b,h in counts if lo+30<=b<=e]; bad=[x for x in r if x[1]>x[2]*1.1+5]
            print(f"  to {e}: {len(r)} counts, too long {len(bad)}, worst +{max([x[1]-x[2] for x in r]+[0]):.0f} s, short worst {min([x[1]-x[2] for x in r]+[0]):.0f}; ",' '.join(f'{b:.0f}:{h:.0f}/{q:.0f}' for b,h,q in r[::max(1,len(r)//8)]))
