# My rule on the 15 new worlds. Run: python -B all15.py
import json; from grow import *
J=json.load(open(O5:=os.path.dirname(os.path.abspath(__file__))+'/ways15.json')); W.clear(); W.update(J); BEST.update({s:'up' for s in J})
if __name__=='__main__':
    print('climb height, warmth at the top')
    for p,G in(((0,0),1.6),((0,40),1.7),((0,40),1.9),((10,0),1.7)):
        a={s:[walkY(s,x,v,p,True,G) for x,v in CASES] for s in W}; n={s:[walkY(s,x,v,p,False,G) for x,v in CASES] for s in W}; f={s:walkY(s,1/1.15,1.2,p,False,G) for s in W}
        print('grows',p,G,'suit lives',sum(z.dead is None for v in a.values() for z in v),'of',12*len(W),'fails',{s:sum(z.dead is not None for z in v) for s,v in a.items() if any(z.dead for z in v)},'lowest health',round(min(0 if z.dead else z.lowh for v in a.values() for z in v)),'| no suit lives',{s:[(round(1/x,2),v,str(z)) for (x,v),z in zip(CASES,l) if z.dead is None] for s,l in n.items() if any(z.dead is None for z in l)},'| 15% faster lives',[s for s in W if f[s].dead is None])
    for s in W:
        q=new(1,1.2,(0,40),1.7); q.goto(way(s)[0],6); z=walkY(s,1,1.2,(0,40),False,1.7); g={k:round(t-z.top) for k,(t,_) in z.sg.items()}; r=[]
        for v in(1.2,1.7,2.):
            y=walkY(s,1,v,(0,40),False,1.7); m=max(0,round(y.sg['shiver'][0]-y.top)) if 'shiver' in y.sg else 999; b=back(s,m+5,(0,40),v,1.7); r.append((v,'last turn',latest(s,(0,40),wind=v,G=1.7),'shiver',m,'turn then',str(b),round(0 if b.dead else b.lowh)))
        print(s,'top at',round(z.top/60,1),'warmth',round(q.w),'climb',round(-way(s)[0][-9][2],1),'bend',g.get('w70'),'up s',round(sum(t for _,t in W[s]['up'])),'dead',round(z.dead*60-z.top) if z.dead else str(z),r)
