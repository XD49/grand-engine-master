# Extra wind above the cliff: G m/s more on open ground up there, on top of the day's wind. Run: python -B gust.py
from two import *
def walkg(s,slow,wind,Lm,Ls,w,G,got=True,to=None,ws=None,home=False):
    q=W[s]; m,u=keep(Lm,w),keep(Ls,ws if ws is not None else w); top=q['climb'][-1][0]; way=q[to or BEST[s]]
    if home: return Q.R(slow,wind+G,u).go(way[::-1],9).go(q['climb'][::-1],9).go(q['low'][::-1],9)
    z=Q.R(slow,wind,m); z.go(q['low'],6).go(q['climb'],6); z.wind=wind+G      # tick scales the day wind only (z.t is under 20 minutes)
    if got: z.stand(30,top,6); z.ch=u; return z.go(way,9)
    return z.go(way,6)
def hp(z): return 0 if z.dead else round(z.hp)
def row(Lm,Ls,w,G,to=None,ws=None):
    a=[walkg(s,x,v,Lm,Ls,w,G,to=to,ws=ws) for s in W for x,v in CASES]
    return dict(lives=sum(z.dead is None for z in a),worst=round(min(hp(z) for z in a)),nosuit=[hp(walkg(s,1,1.2,Lm,Ls,w,G,got=False,to=to)) for s in W],nosuit_fast=[hp(walkg(s,1/1.15,1.2,Lm,Ls,w,G,got=False,to=to)) for s in W],dead3=sum(walkg(s,1,3.,Lm,Ls,w,G,to=to,ws=ws).dead is not None for s in W),home=[round(walkg(s,1,1.2,Lm,Ls,w,G,home=True,to=to,ws=ws).low) for s in W])
if __name__=='__main__':
    for Lm,w in((2.,.5),(2.,1.),(2.4,.5)):
        for G in(0,.5,1.,1.5,2.,2.5,3.):
            for Ls in(2.5,3.,3.5,4.,4.5,5.,5.5):
                r=row(Lm,Ls,w,G)
                if r['lives']==36 and r['dead3']>=2: print('made',Lm,'suit',Ls,'ramp',w,'gust',G,r)
    print('who dies with 1.5 and 2.5, ramp 1:'); m,u=keep(1.5,1.),keep(2.5,1.)
    for s in W:
        for a,b in CASES:
            z=walk(s,a,b,m,u)
            if z.dead: print('  seed',s,'speed',round(1/a,2),'wind',b,'dead at',round(z.dead,1),'the top at',round(sum(q[1] for n in('low','climb') for q in W[s][n])/60*a,1))
