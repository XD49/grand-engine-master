# SYS-WRECK-5 last checks at the pick (0 to 40 m past the top, +1.7). Run: python -B last.py
from grow import *
PR,G=(0,40),1.7
for wind in(1.2,1.7,2.):
    for s in W:
        z=walkY(s,1,wind,PR,False,G); g={k:round(t-z.top) for k,(t,_) in z.sg.items()}; l=latest(s,PR,wind=wind,G=G); uh=0
        while uh<300 and (b:=back(s,uh+5,PR,wind,G)).dead is None and b.lowh>=99: uh+=5
        r={}
        for k in('bite','w70','shiver','empty'):
            m=max(0,g.get(k,0)); b=back(s,m+5,PR,wind,G); r[k]=(m,'left',l-m,'turns 5 s later:',str(b),'low health',round(0 if b.dead else b.lowh))
        q=new(1,wind,PR,G); q.goto(way(s)[0],6); print('wind',wind,'seed',s,'warmth at top',round(q.w),g,'dead',round(z.dead*60-z.top) if z.dead else None,'last turn alive',l,'unhurt',uh); [print('     ',k,v) for k,v in r.items()]
print('step instead (0,0) 1.6, last turn at wind 2',[latest(s,(0,0),wind=2.) for s in W])
print('suit: lowest warmth past the top',{(s,v):round(min_w(s,v)) for s in W for v in(1.2,2.)} if 'min_w' in globals() else '')
for G2 in(1.6,1.7,1.8,1.9): print('strength',G2,'suit',sum(walkY(s,x,v,PR,True,G2).dead is None for s in W for x,v in CASES),'no suit',sum(walkY(s,x,v,PR,False,G2).dead is None for s in W for x,v in CASES),'hurried 15%',[str(walkY(s,1/1.15,1.2,PR,False,G2)) for s in W],'hurried 15%, both ways seed 3',[str(walkY('3',1/1.15,1.2,PR,False,G2,to=t)) for t in('up','near')])
