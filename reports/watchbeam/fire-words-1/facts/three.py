# three states (Lead 12-27): plain count yes and guard yes = yes; plain no = no; plain yes, guard no = not known yet. 20 calm fires with the log mend b153983fe
# usage: three.py new_0.log new_17.log. "Sticks burn" is taken as the first 330 s after the laying (these logs do not hold the game's own test)
import re,sys
F={}
for i,f in enumerate(sys.argv[1:]):
    for l in open(f,encoding='utf-8',errors='replace'):
        m=re.search(r'TWO EACH (.*?)\|(\w+)\|([\d.]+)\|(.*)',l)
        if m: F[i,m[1]]=(m[2]=='lives',float(m[3]),[[float(x) for x in c.split(',')] for c in m[4].split() if re.match(r'^[\d.,-]+$',c)])
print(len(F),'fires')
for name,marg in (('flat 15 s (the game now)',lambda H:15),('10 %, at least 15 s (ruled, not built)',lambda H:max(15,.1*H))):
    print('margin',name)
    for H in (180,370,450,500,550,600,1200):
        t=[[0]*6,[0]*6]; need=H+marg(H)
        for lives,end,cs in F.values():
            for c in cs:
                left=end-c[0]
                if len(c)<2 or (lives and left<H): continue
                ok=left>=H; plain=c[1]*.92>=need; early=c[0]<330; wide=not early or (len(c)>5 and c[5]*.92>=need); r=t[0 if early else 1]; r[0]+=1
                if plain and wide: r[1]+=not ok
                elif plain: r[3]+=1; r[4]+=not ok
                else: r[2]+=ok
        e,l=t; print(f' dawn in {H:4} s: wrong yes {e[1]+l[1]}; wrong no {e[2]} of {e[0]} while the sticks burn, {l[2]} of {l[0]} later; not known yet {e[3]} of {e[0]} while they burn ({100*e[3]/e[0]:.0f} %), {100*e[3]/(e[0]+l[0]):.0f} % of all {e[0]+l[0]}; of those the fire then fell short in {e[4]}')
