import csv,math,itertools
S='C:/Users/User/AppData/Local/Temp/claude/s/353889488585/scratchpad/walk/'
R={}
for n in ['old_1','old_2','old_3','new_1','new_2','new_3']:
    rows={}
    for l in open(S+n+'.csv'):
        if l[0] in '#t': continue
        c=l.rstrip('\n').split(',')
        if len(c)<14: continue
        t=round(float(c[0])*2)/2
        him=(float(c[2]),float(c[3])); m=[]
        for k in range(3):
            i=14+3*k
            if len(c)>i+1 and c[i]!='': m.append((float(c[i]),float(c[i+1])))
        rows[t]=(him,m,c[4],c[5],c[13])
    R[n]=rows
def cen(m): return (sum(a for a,b in m)/len(m),sum(b for a,b in m)/len(m))
print('t  | middle of the patrol (x z) and him')
for t in [52,75,100,125,150,175,200,225,250,275,280]:
    print(t,' | '.join(n+' m(%.0f %.0f) h(%.0f %.0f)'%(cen(R[n][t][1])+R[n][t][0]) if t in R[n] and R[n][t][1] else n+' -' for n in R))
def dist(a,b,w,t0=52,t1=280):
    d=[math.dist(cen(R[a][t][1]),cen(R[b][t][1])) if w=='m' else math.dist(R[a][t][0],R[b][t][0]) for t in R[a] if t0<=t<=t1 and t in R[b] and len(R[a][t][1])==3 and len(R[b][t][1])==3]
    return sum(d)/len(d),max(d)
for w,nm in(('m','patrol'),('h','him')):
    print(nm,'apart, m: mean / worst, 52 to 280 s')
    for a,b in itertools.combinations(R,2): print('  ',a,b,'%.1f / %.1f'%dist(a,b,w),'ACROSS' if a[:3]!=b[:3] else 'same build')
