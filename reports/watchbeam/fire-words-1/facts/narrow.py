# a narrower "too soon" (the Lead 12-27): the second, wider count is asked only on sloping ground, or only once a log has moved. Not built. 20 calm fires, log mend b153983fe,
# dawn at ONE moment after the laying, words kept as the code keeps them (night.py), flat 15 s margin. usage: narrow.py new_0.log new_17.log
# slope: the gate's own number, the most the ground falls over 1 m through the fire, any of 4 directions. moved: the sum of a log's steps over 2 cm in a second (the gate
# writes no smaller ones, from 4 s after the last wood was laid), so a slow creep is missed and a to and fro counts double.
import re,sys,math
F={}
for i,f in enumerate(sys.argv[1:]):
    for l in open(f,encoding='utf-8',errors='replace'):
        m=re.search(r'TWO EACH (.*?)\|(\w+)\|([\d.]+)\|(.*)',l)
        if m: F.setdefault((i,m[1]),{}).update(lives=m[2]=='lives',end=float(m[3]),cs=[[float(x) for x in c.split(',')] for c in m[4].split() if re.match(r'^[\d.,-]+$',c)])
        m=re.search(r'TWO MOVES (.*?)\|.*?falls ([\d.]+) cm in a metre\|\d+ moves: (.*)',l)
        if m: F.setdefault((i,m[1]),{}).update(slope=float(m[2]),moves=[(float(a),int(b),float(c)) for a,b,c in re.findall(r'(\d+) s log (\d) (\d+) cm',m[3])])
assert all('slope' in v and 'cs' in v for v in F.values()); print(len(F),'fires')
def moved(v,t):
    d={}
    for a,b,c in v['moves']:
        if a<=t: d[b]=d.get(b,0)+c
    return max(d.values(),default=0)
print('each fire: ground cm in a metre (degrees), the most one log had moved by 330 s (first step at), out at')
for k,v in sorted(F.items(),key=lambda x:x[1]['slope']): print(f"  {'run 2' if k[0] else 'run 1'} {k[1][8:]:32} {v['slope']:6.1f} ({math.degrees(math.atan(v['slope']/100)):4.1f})  {moved(v,330):3.0f} cm ({v['moves'][0][0] if v['moves'] else '-'} s)  {'lasted 40 min' if v['lives'] else 'out at %.0f s'%v['end']}")
def run(D,trig,only=None):
    n=wy=wn=un=0; wf=set(); uf=set(); uok=set()
    for k,v in F.items():
        if only and k!=only: continue
        ok=v['lives'] or v['end']>=D; was='no'
        for c in v['cs']:
            H=D-c[0]
            if H<=0 or len(c)<2: continue
            n+=1; sure=c[1]*.92; wide=c[5]*.92 if c[0]<330 and len(c)>5 and trig(v,c[0]) else None; need=H+(0 if was=='yes' else 15)
            if sure>=need and (wide is None or wide>=need): s='yes'
            elif wide is not None and sure>=H+(15 if was=='no' else 0): s='too'
            else: s='no'
            if s=='yes' and not ok: wy+=1; wf.add((k,c[0]))
            if s=='no' and ok: wn+=1
            if s=='too': un+=1; uf.add(k); uok|={k} if ok else set()
            was=s
    if only: return wy
    t=sorted(x[1] for x in wf); return f'{wy:3}'+(f' ({len({x[0] for x in wf})} fire, {t[0]:.0f} to {t[-1]:.0f} s)' if t else '')+f' | {wn} of {n} | {len(uf)} of {len(F)}, {len(uok)} of them lasted'
T=[('no guard at all',lambda v,t:False),('the wide one, as built',lambda v,t:True)]
T+=[(f'slope over {a} deg',lambda v,t,a=a:math.degrees(math.atan(v['slope']/100))>a) for a in (5,10,15,17,18,20,30)]
T+=[(f'a log moved {x} cm or more',lambda v,t,x=x:moved(v,t)>=x) for x in (2,3,5,8,10,13,15)]
T+=[(f'slope over 15 deg and moved {x} cm or more',lambda v,t,x=x:v['slope']>math.tan(math.radians(15))*100 and moved(v,t)>=x) for x in (3,5,10)]
for D in (600,1800):
    print(f'dawn {D} s after the laying: wrong yes | wrong no | "too soon" shows in')
    for name,g in T: print(f'  {name:42} | {run(D,g)}')
print('every dawn from 400 to 1800 s in steps of 25: where a wrong yes comes, by which fire, how many counts')
for name,g in (T[0],T[1],T[3],T[10]):
    out={}
    for D in range(400,1801,25):
        for k,v in F.items():
            if v['lives'] or v['end']>=D: continue
            r=run(D,g,only=k)
            if r: out.setdefault(k,[]).append((D,r))
    print(f'  {name}: '+('none' if not out else '; '.join(f"{'run 2' if k[0] else 'run 1'} {k[1][8:]} ({F[k]['slope']:.0f} cm in a metre, out at {F[k]['end']:.0f} s): dawn {x[0][0]} to {x[-1][0]} s, up to {max(y[1] for y in x)} counts" for k,x in out.items())))
v=[v for k,v in F.items() if not v['lives'] and 28<v['slope']<33][0]; print('the slope fire, out at',v['end'],': time, plain count, wide count'); print(' '.join(f'{c[0]:.0f}:{c[1]:.0f}/{c[5]:.0f}' for c in v['cs'][:24])); print('moves',v['moves'])
