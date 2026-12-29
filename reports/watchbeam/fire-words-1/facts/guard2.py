# the guard's table with the ruled margin: a yes = count x 0.92 >= dawn + max(15 s, 10 % of the time to dawn). Same fires, same rules as guard.py
# usage: guard2.py new_0.log old_0.log new_17.log
import re,sys
def load(f):
    out={}
    for l in open(f,encoding='utf-8',errors='replace'):
        m=re.search(r'TWO EACH (.*?)\|(\w+)\|([\d.]+)\|(.*)',l)
        if m: out[m[1]]=(m[2]=='lives',float(m[3]),[[float(x) for x in c.split(',')] for c in m[4].split() if re.match(r'^[\d.,-]+$',c)])
    return out
a=[load(f) for f in sys.argv[1:4]]; both={('a',k):v for k,v in a[0].items()}; both.update({('b',k):v for k,v in a[2].items()})
for name,s in (('WITH the log mend b153983fe',both),('BEFORE the log mend',a[1])):
    print(name,len(s),'fires')
    for mname,marg in (('flat 15 s',lambda H:15),('10 %, at least 15 s (ruled)',lambda H:max(15,.1*H))):
        print(' margin',mname)
        for H in (180,370,450,500,550,600,1200):
            need=H+marg(H); y=lambda c,i: len(c)>i and c[i]*.92>=need; r=[]
            for rn,rule in (('plain',lambda c:y(c,1)),('A',lambda c:c[0]>=330 and y(c,3)),('milder',lambda c:y(c,1) and (c[0]>=330 or y(c,5)))):
                wy=wn=e=en=0; fy=set()
                for k,(lives,end,cs) in s.items():
                    for c in cs:
                        left=end-c[0]
                        if len(c)<2 or (lives and left<H): continue
                        ok=left>=H; yes=rule(c); early=c[0]<330; e+=early
                        if yes and not ok: wy+=1; fy.add(k)
                        if ok and not yes: wn+=1; en+=early
                r.append(f'{rn}: wrong yes {wy} ({len(fy)} fires), wrong no {en} of {e} to 330 s, {wn-en} later')
            print(f'  dawn in {H:4} s | '+' | '.join(r))
