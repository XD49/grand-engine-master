# Wood, the way home and how far the wreck must stand, on the 15 worlds of LD-ABOVE-2. Run: python -B all15.py
import badday as B; from wood2 import *; import wood2, json
J=json.load(open(os.path.dirname(os.path.abspath(__file__))+'/../sys-wreck-5/ways15.json')); W.clear(); W.update(J); BEST.update({s:'up' for s in J})
ST.clear(); ST.update({s:(walkY(s,1,1.2,PR,True,1.7),W[s]['up'][-1][0]) for s in W})
print('arrives',{s:(ck(NOON(z)),round(z.w),round(z.hp)) for s,(z,h) in ST.items()})
for nm,n,L,pl in(('8 on arrival',8,-99,None),('10 on arrival',10,-99,None),('12 on arrival',12,-99,None),('8 at 20:00',8,real(20),None),('2 then 6',8,-99,(2,real(20))),('2 then 8',10,-99,(2,real(20))),('2 then 8 at 21:00',10,-99,(2,real(21)))):
    for tb,t in((SH,'bed'),(SPOT,'beside')):
        r={(s,sh):sim(s,n,L,sh,pl,tab=tb) for s in W for sh in SH}; print(f'{nm:18}{t:7}','dies average',[s for s in W if r[s,"average"]['dead']],'worst',[s for s in W if r[s,"worst"]['dead']],'lowest health of the living',round(min(x['lh'] for x in r.values() if not x['dead']) if any(not x['dead'] for x in r.values()) else 0))
print('home: leave by',{s:F.clock(-sum(t for k in('up','climb','low') for _,t in W[s][k])/60) for s in W})
for wind,ex in((1.2,1.7),(2.,1.7)):
    r={}
    for s in W:
        for sl in(1,.7): w,hp=B.wait(s,3); z=new(1/sl,wind,PR,ex); z.w,z.hp=w,hp; z.lowh=hp; r[s,sl]=B.homeward(s,z,wind,ex)
    print('way home',wind,ex,'dead',[k for k,z in r.items() if z.dead],'lowest health',round(min(z.lowh for z in r.values() if not z.dead)))
print('how far past the top the wreck must be, seconds of normal walk, so that nobody arrives without the suit')
for s in W:
    o=[]
    for f,v in((1,1.2),(1/1.15,1.2)):
        u=W[s]['up']; k=u[-1]; W[s]['up']=u+[k]*200; z=walkY(s,f,v,PR,False,1.7); W[s]['up']=u; o.append(round((z.dead*60-z.top)/f) if z.dead else None)
    print(' ',s,'wreck at',round(sum(t for _,t in W[s]['up'])),'must be',o)
