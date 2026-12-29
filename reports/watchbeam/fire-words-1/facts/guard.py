# each count of the calm fires against what the fire then did. H = how far off dawn is. A yes = count x 0.92 >= H + 15 s.
# wrong yes: said it lasts, did not. wrong no: said it does not, did. guard = no yes before 330 s after the laying (the sticks under the logs are out at 312 to 319 s in most)
import re,sys
G=['0 cm','8 cm','12 cm']
def load(f):
    out={}
    for l in open(f,encoding='utf-8',errors='replace'):
        m=re.search(r'TWO EACH (.*?)\|(\w+)\|([\d.]+)\|(.*)',l)
        if m: out[m[1]]=(m[2]=='lives',float(m[3]),[[float(x) for x in c.split(',')] for c in m[4].split() if re.match(r'^[\d.,-]+$',c)])
    return out
def run(name,fires):
    print(name,len(fires),'fires')
    for H in (180,370,600,1200):
        for guard in (0,330):
            r=[]
            for g in range(3):
                n=wy=wn=0; fy=set(); fn=set()
                for k,(lives,end,cs) in fires.items():
                    for c in cs:
                        if len(c)<2+g: continue
                        left=end-c[0]
                        if lives and left<H: continue
                        ok=left>=H; yes=c[1+g]*0.92>=H+15 and c[0]>=guard; n+=1
                        if yes and not ok: wy+=1; fy.add(k)
                        if ok and not yes: wn+=1; fn.add(k)
                r.append(f'gap {G[g]}: wrong yes {wy} in {len(fy)} fires, wrong no {wn} in {len(fn)}, of {n}')
            print(f'  dawn in {H} s, guard {"to 330 s" if guard else "none   "}:','; '.join(r))
a=[load(f) for f in sys.argv[1:4]]
run('BEFORE the mend',a[1]); run('AFTER, same laying',a[0]); run('AFTER, new fires',a[2])
# short tables: the whole time and only the first 330 s; "far": till 330 s a yes also needs the count with the logs 30 cm apart, after that the plain count
print('\nRULE TABLE (after the mend, both sets, 20 fires)'); both={('a',k):v for k,v in a[0].items()}; both.update({('b',k):v for k,v in a[2].items()})
def rule(c,H,r):
    y=lambda i: len(c)>i and c[i]*0.92>=H+15
    if r=='plain': return y(1)
    if r=='12 cm always': return y(3)
    if r=='A: no yes to 330 s, then 12 cm': return c[0]>=330 and y(3)
    if r=='far to 330 s, then plain': return y(1) and (c[0]>=330 or y(5))
for name,set_ in (('before',a[1]),('after',both)):
  for H in (180,370,600,1200):
    for r in ('plain','12 cm always','A: no yes to 330 s, then 12 cm','far to 330 s, then plain'):
        n=wy=wn=e=en=0; fy=set(); fn=set()
        for k,(lives,end,cs) in set_.items():
            for c in cs:
                left=end-c[0]
                if len(c)<2 or (lives and left<H): continue
                ok=left>=H; yes=rule(c,H,r); n+=1
                if c[0]<330: e+=1; en+=ok and not yes
                if yes and not ok: wy+=1; fy.add(k)
                if ok and not yes: wn+=1; fn.add(k)
        print(f'{name}, dawn in {H}, {r}: wrong yes {wy} ({len(fy)} fires), wrong no {wn} ({len(fn)} fires) of {n}; in the first 330 s wrong no {en} of {e}')
