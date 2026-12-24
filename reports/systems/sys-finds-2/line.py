# The line at the fire: 'lasts the night' = this wood, lit now and fed piece by piece, burns to 07:00. When does it turn to yes, and does a player who obeys it live? Also a heap lit all at once. Run: python -B line.py
from trip import *; import wood2
def out(k,n,t0,sh):   # real minute at which n pieces, fed one after another from t0, are burnt
    wood2.G=CUR(ST[k][1]); h=ST[k][1]; sf=SH[sh][0]; t=t0; u=n*PIECE
    while u>0 and t<NIGHT: v=(nwind(t) if t>=0 else 1.2)*min(2,1+.0033*h)+wood2.G; u-=1+.25*v*(1-.85*sf); t+=1/60
    return t
def flip(k,n,sh):     # first moment, from his arrival, from which n pieces last to the morning
    t=NOON(ST[k][0])
    while out(k,n,t,sh)<NIGHT: t+=.05
    return t
def heap(k,n,lit,sh,first=0):   # n pieces lit TOGETHER burn as long as one: flame 61% of its life of 307 s (1.8 cm: 120 s x 1.8^1.6; burnSpeed 3, fuelLastsMul 3), wind eats it as it eats the rest
    m=188/PIECE; return S(k,first+m,-99,sh,(first,lit)) if first else S(k,m,lit,sh)
if __name__=='__main__':
    print('one piece, fed one after another, still air, real s',round(PIECE),'; a piece alone flames',round(120*1.8**1.6*(1-.15**.5)),'s')
    for n in(10,9,8,7): print(n,'pieces last to 07:00 if lit from (usual, worst)',{k:[ck(flip(k,n,sh)) for sh in SH] for k in K3})
    print('HE OBEYS THE LINE: a pieces on arrival, the rest when the line says they last')
    for a in(0,1,2,3,4,5):
        dead=[];low=[];ex={}
        for k in ST:
            for sh in SH:
                f=flip(k,10-a,sh); r=S(k,10,f,sh) if a==0 else S(k,10,-99,sh,(a,f)); r['dead'] is not None and dead.append((k,sh)); r['dead'] is None and r['lh']<60 and low.append((k,sh,round(r['lh'])))
                if k in K3: ex[k+' '+sh]=(ck(f),show(r))
        print(' ',a,'first, dead',len(dead),dead,'under 60',low,ex)
    print('A HEAP, all lit together (rough)')
    for nm,first,L in(('10 on arrival',0,-99),('10 at 20:00',0,real(20)),('2 fed, then 8 together at 20:00',2,real(20)),('2 fed, then 8 together at 22:00',2,real(22))): print('  ',nm,{k:[show(heap(k,10,L,sh,first)) for sh in SH] for k in K3},'dead on',[sum(heap(k,10,L,sh,first)['dead'] is not None for k in ST) for sh in SH])
