# Turn 5 s after the first shiver and walk all the way back to the crash; and faster players. Old ways (1 to 3) and the 15 new worlds. Run: python -B home15.py
import json; from grow import *
PR,G2=(0,40),1.7; OLD={k:dict(v) for k,v in W.items()}; OB=dict(BEST); NEW=json.load(open(os.path.dirname(os.path.abspath(__file__))+'/ways15.json'))
def full(s,slow,v):
    y=walkY(s,slow,v,PR,False,G2)
    if 'shiver' not in y.sg: return None,None
    m=max(0,(y.sg['shiver'][0]-y.top))+5; a,b=way(s); z=new(slow,v,PR,G2); z.goto(a,6); z.top=z.t; w=z.goto(b,6,stop=m)
    z.goto([(h,t,e,d) for h,t,d,e in w[::-1]]+[(h,t,e,d) for h,t,d,e in a[::-1]],6); return z,m
if __name__=='__main__':
    for nm,J,B in(('old',OLD,OB),('new',NEW,{s:'up' for s in NEW})):
        W.clear(); W.update(J); BEST.clear(); BEST.update(B)
        for sl in(1/1.15,1,1/.7):
            for v in(1.2,1.7,2.):
                r={s:full(s,sl,v)[0] for s in W}; al=[z for z in r.values() if z and not z.dead]
                print(nm,'speed',round(1/sl,2),'wind',v,'dead',{s:str(z) for s,z in r.items() if z and z.dead},'lowest health',round(min(z.lowh for z in al)) if al else None,'home with',{s:str(z) for s,z in r.items() if z and not z.dead} if v==1.2 and sl==1 else '')
        for f in(1.15,1.2,1.25,1.3): 
            o={}
            for s in W:
                k0=BEST[s]; u=W[s][k0]; W[s][k0]=u+[u[-1]]*250; z=walkY(s,1/f,1.2,PR,False,G2); W[s][k0]=u; o[s]=round((z.dead*60-z.top)*f) if z.dead else None
            print(nm,'faster',f,'gets there',[s for s in W if walkY(s,1/f,1.2,PR,False,G2).dead is None],'dies after this much way, s at normal speed',max(o.values()),o)
