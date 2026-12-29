# python over.py <hullfire log> [seconds without a flame that end a burn, 20]: every count against the last flame of its burn (two rules for "too long"), beside the same count without snow
import re,sys
GAP=float(sys.argv[2]) if len(sys.argv)>2 else 20
L=open(sys.argv[1],encoding='utf-8',errors='ignore').read().split('\n'); fl=[];cn=[]
for l in L:
    m=re.match(r'SEC ([\d.]+) .*?, (\d+) flaming',l)
    if m and int(m[2])>0: fl.append(float(m[1]))
    m=re.match(r'COUNT \S+ \S+ begun ([\d.]+): takes ([^,]*),.*?(\d+) flaming, dawn in (\d+) s: counted for (\d+) s in (\d+) frames: holds ([\d.]+) s(?:; (\d+) steps, ([\d.]+) ms; if no snow fell ([\d.]+))?',l)
    if m: cn.append((float(m[1]),m[2],int(m[4]),float(m[5]),int(m[6]),float(m[7]),float(m[9] or 0),float(m[10] or -1)))
ends=[a for a,b in zip(fl,fl[1:]+[9e9]) if b-a>GAP and b<9e8]
wood=[]; seen=set()
for c in cn:
    s=set(c[1].split())
    if s-seen: wood.append(c[0]); seen|=s
for e in ends:
    prev=max([w for w in wood if w<e],default=0); c=[x for x in cn if prev+20<=x[0]<e-1 and x[3]-x[5]>=19.5]
    if not c: continue
    o=[(x[5]-(e-x[0]),x[5],e-x[0],x[0]) for x in c]; w=max(o); b5=[x for x in o if x[1]>x[2]*1.1 and x[0]>5]; b10=[x for x in o if x[1]>x[2]*1.1 and x[0]>10]
    n=[x[7]-(e-x[0]) for x in c if x[7]>=0]
    print(f'burn wood {prev:.0f} end {e:.0f}: {len(c)} counts; over 10% and 5 s: {len(b5)}'+(f' ({b5[0][3]:.0f}-{b5[-1][3]:.0f} s)' if b5 else '')+f'; over 10% and 10 s: {len(b10)}; worst {w[0]:+.0f} s ({w[1]:.0f}/{w[2]:.0f} at {w[3]:.0f}); shortest {min(o)[0]:+.0f}; over 10%, any seconds, real over 10 s: {sum(x[1]>x[2]*1.1 and x[2]>10 for x in o)}, worst share '+max((f"{x[1]/x[2]-1:.0%} ({x[1]:.0f}/{x[2]:.0f})" for x in o if x[2]>10),key=lambda s:float(s.split('%')[0]),default='-')+f''+(f'; without snow over by {min(n):+.0f} to {max(n):+.0f}' if n else ''))
if cn and cn[0][6]: print('ms a frame, most:',round(max(x[6]/max(1,x[4]) for x in cn),2),'frames most',max(x[4] for x in cn))
