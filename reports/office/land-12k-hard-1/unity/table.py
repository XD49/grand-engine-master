# builds the check-sum tables from the run logs
import re, sys
keys=['netH','netWater','netArea','netRecv','mapNear','mapWater','mapFar','game','subs']
def rows(p, who=None):
    out=[]
    for l in open(p,encoding='utf-8',errors='replace'):
        f=l.rstrip('\n').split('\t')
        if len(f)<10 or 'seed' not in l: continue
        d={}
        for x in f:
            m=re.match(r'(netH|netWater|netArea|netRecv|mapNear|mapWater|mapFar|game|subs|seed|net|map|sample) (\S+)',x)
            if m: d[m.group(1)]=m.group(2)
        if f[0]=='Unity': d['mode']=f[1]; d['who']=who
        else: d['mode']=f[2]; d['who']=f[0]+' on '+f[1]
        out.append(d)
    return out
R=rows('rig/off9.log')+rows('rig/on9.log')+rows('unity/hash_plain.txt','plain in Unity (editor, Release)')+rows('unity/hash_mended.txt','mended in Unity (editor, Release)')
order=['plain on .NET','plain in Unity (editor, Release)','plain on Mono','plain-noinline on Mono','mended on .NET','mended in Unity (editor, Release)','mended on Mono','mended-noinline on Mono','mended-O=all on Mono']
for mode in ('off','on'):
    print(f"\n## land12k {mode.upper()}\n")
    for s in map(str,range(1,9)):
        ref=[d for d in R if d['mode']==mode and d['seed']==s and d['who']=='plain on .NET'][0]
        print(f"seed {s}")
        for w in order:
            dd=[d for d in R if d['mode']==mode and d['seed']==s and d['who']==w]
            if not dd: print(f"  {w:34} MISSING"); continue
            d=dd[0]; bad=[k for k in keys if d[k]!=ref[k]]
            print(f"  {w:34} ground {d['mapNear']:>20} far {d['mapFar']:>20} game {d['game']:>20} water {d['mapWater']:>20} net {d['netH']:>20}  " + ("= .NET in all 9 sums" if not bad else "DIFFERS: "+' '.join(bad)))
ok=all(all(d[k]==[r for r in R if r['mode']==d['mode'] and r['seed']==d['seed'] and r['who']=='plain on .NET'][0][k] for k in keys) for d in R if d['who'].startswith('mended'))
n=len([d for d in R if d['who'].startswith('mended')])
print(f"\n{'PASS' if ok and n==96 else 'FAIL'}: {n} mended rows (4 runtimes outside Unity + Unity twice, x 8 seeds x 2 lands), every one of the 9 sums equal to plain .NET: {ok}")
flip=[(d['mode'],d['seed'],d['who']) for d in R if d['subs']!=[r for r in R if r['mode']==d['mode'] and r['seed']==d['seed'] and r['who']=='plain on .NET'][0]['subs']]
print("sub-biome grid differs from .NET's in:", flip)
import statistics
for mode in ('off','on'):
    for w in order:
        dd=[d for d in R if d['mode']==mode and d['who']==w]
        if dd: print(f"times {mode} {w:34} net {statistics.mean(float(d['net']) for d in dd):7.0f} ms  net+map {statistics.mean(float(d['map']) for d in dd):7.0f} ms  one height {statistics.mean(float(d['sample']) for d in dd):.2f} us")
