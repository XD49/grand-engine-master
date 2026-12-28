# The words on the fire if they count only the wind of the moment (decided until the sleeper verdict). Run: python -B now.py > now_out.txt
from trip import *; import wood2, line
ORD=wood2.nwind
def says(k,n,t,sh):    # does it say yes at minute t? the wind of that minute, kept to the morning
    v=ORD(t) if t>=0 else 1.2; h=ST[k][1]; vf=v*min(2,1+.0033*h)+CUR(h); return n*PIECE>=(NIGHT-t)*60*(1+.25*vf*(1-.85*SH[sh][0]))
def flip(k,n,sh):
    t=NOON(ST[k][0])
    while not says(k,n,t,sh): t+=.05
    return t
if __name__=='__main__':
    for n in(10,9,8,7): print(n,'pieces, says yes from (usual, worst)',{k:[ck(flip(k,n,sh)) for sh in SH] for k in K3},'| fire then out at',{k:[ck(line.out(k,n,flip(k,n,sh),sh)) for sh in SH] for k in K3})
    for a in(0,1,2,3):
        r={(k,sh):(S(k,10,flip(k,10,sh),sh) if a==0 else S(k,10,-99,sh,(a,flip(k,10-a,sh)))) for k in ST for sh in SH}
        print(a,'first, then obeys: dead',[q for q,v in r.items() if v['dead'] is not None],'lowest health',{k:[round(r[k,sh]['lh']) for sh in SH] for k in K3},'under 60:',sum(v['dead'] is None and v['lh']<60 for v in r.values()))
