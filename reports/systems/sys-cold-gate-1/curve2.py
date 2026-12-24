# The curve that stops growing at +TOP. Run: python -B curve2.py
from curve import *
def way(cl,H,wind,S,H0,TOP,f=1.,slope=.25,stay=60,back=True):     # from the crash straight up, `stay` s there, and back. f = his speed against 2.18 m/s
    T=H*(1+slope**2)**.5/slope/2.18/f; z=mk(1,wind,S,H0,TOP,cl); t=0; E=2*T+stay if back else T
    while t<E and z.dead is None: z.tick(H*min(1,t/T,max(0,(2*T+stay-t)/T)),K[cl][0],1); t+=1
    return z
if __name__=='__main__':
    print('today: no extra wind, clothes keep nothing out: see sums_out.txt. New clothes, no extra wind:',{v:(updown('made',v,0,0),updown('suit',v,0,0)) for v in(1.2,2.)})
    print('S H0 TOP | +TOP at | 36 old walks suit lives, lowest health | no suit lives | up, 1 min, back: coat/made/suit at 1.2 | at 2.0')
    for H0 in(10,15,20,25):
        for S in(.03,.05,.075,.1):
            for TOP in(1.5,2.,2.4):
                a=[trip(s,x,v,S,H0,TOP) for s in W for x,v in CASES]; n=[trip(s,x,v,S,H0,TOP,got=False) for s in W for x,v in CASES]
                print(S,H0,TOP,'|',round(H0+TOP/S),'|',sum(z.dead is None for z in a),round(min(0 if z.dead else z.lowh for z in a)),'|',sum(z.dead is None for z in n),'|',*['/'.join(str(updown(c,v,S,H0,TOP)) for c in K) for v in(1.2,2.)])
    P=(.05,20,1.5); print('PICK',P)
    f=lambda r:'no limit' if r[1] is None and r[0] is None else f"{r[0]:.1f}/"+(f"{r[1]:.1f}" if r[1] else '-')
    for v in(1.2,2.):
        print(' day wind',v)
        for h in(0,10,20,30,35,40,50,60,75,100,125,150,200): print(f"  {h:4d} m extra {min(1.5,.05*max(0,h-20)):.2f} open wind {v*min(2,1+.0033*h)+min(1.5,.05*max(0,h-20)):.1f}",*[f"{c} {f(last(c,h,v,*P))}" for c in K],sep='  ')
    print(' old places: extra at the top of the old climb and at the old wreck',{s:(round(W[s]['climb'][-1][0]),round(min(1.5,.05*max(0,W[s]['climb'][-1][0]-20)),2),round(W[s][BEST[s]][-1][0]),round(min(1.5,.05*max(0,W[s][BEST[s]][-1][0]-20)),2)) for s in W})
    for sl in(.1,.25,.5): print(' slope',sl,'up, 1 min, back, warmth left',{(c,v):updown(c,v,*P,slope=sl) for c in K for v in(1.2,2.)})
    print(' the wreck at H: reaches it / comes back after one minute. made clothes, 15% faster, calm day; and the suit on the way back, 30% slower, at 2.0')
    for H in range(40,121,10): 
        for sl in(.25,.5): print('  ',H,sl,'made reaches',str(way('made',H,1.2,*P,1.15,sl,back=False)),'back',str(way('made',H,1.2,*P,1.15,sl)),'| suit 1.2',str(way('suit',H,1.2,*P,1.,sl)),'suit slow 2.0',str(way('suit',H,2.,*P,.7,sl)))
    print(' other picks nearby, made/suit',{(S,H0):(updown('made',1.2,S,H0,1.5),updown('suit',1.2,S,H0,1.5)) for S in(.04,.05,.06) for H0 in(15,20,25)})
    import nights as N
    print(' night in the small wreck, suit, fed fire, worst wind .57/.71, average .7/.8 (guess), by height, extra 1.6',{h:(N.night(h,.57,.71,9,K['suit'][1]),N.night(h,.57,.71,9,K['suit'][1],fire=False)) for h in(40,60,75,100)})
