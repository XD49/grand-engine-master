import re,sys
t=0;q={};c=[]
for l in open(sys.argv[1],encoding='utf-8',errors='replace'):
    m=re.match(r'SEC (\S+)',l)
    if m:t=float(m[1]);continue
    m=re.match(r'  #(\d+) ',l)
    if m and int(m[1]) in(161,162): q.setdefault(t,{})[int(m[1])]=[float(x) for x in re.findall(r'others ([\d.]+)',l)]
    m=re.match(r'COUNT \S+ \S+ begun ([\d.]+):.*holds ([\d.]+)',l)
    if m:c.append((float(m[1]),float(m[1])+float(m[2])))
prev=None
for a,b in zip(c,c[1:]):
    if a[0]>200 and b[0]<380 and abs(b[1]-a[1])>2.5:
        T=sorted(q); x=max(t for t in T if t<=a[0]); y=min(t for t in T if t>=b[0])
        print(f"{b[0]:.0f}: end told {a[1]:.0f}->{b[1]:.0f}; others #161 {q[x].get(161)} -> {q[y].get(161)} #162 {q[x].get(162)} -> {q[y].get(162)}")
for x in (210,216,222,224): 
    k=min(q,key=lambda t:abs(t-x)); print(k,q[k])
