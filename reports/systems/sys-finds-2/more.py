# More: the felt number inside the wreck by the hour, and the split. Run: python -B more.py
from wood2 import *
for k in('1','2','3'):
    h=ST[k][1]; row=[]
    for H in(-6,-3,-1,0,.5,1,2,3,4):
        t=H*HOUR if H>=0 else H; a,v=(nair(t),nwind(t)) if H>=0 else (DAY,1.2); v=v*min(2,1+.0033*h)+G; row.append(('day' if H<0 else F.clock(t),round(SUITF(a-.06*h,v*(1-.85*.89))+9,1)))
    print(k,row)
for n,f in((8,2),(8,3),(8,4),(9,3),(10,2),(10,3),(10,4)): print('split',f,'+',n-f,{k:[show(sim(k,n,-99,sh,(f,real(20)))) for sh in SH] for k in('1','2','3')})
print('beside the fire, 10 = 2+8',{k:[show(sim(k,10,-99,sh,(2,real(20)),tab=SPOT)) for sh in SPOT] for k in('1','2','3')})
print('1 + 0 no more: lights 2 and never finds the rest',{k:[show(sim(k,2,-99,sh)) for sh in SH] for k in('1','2','3')})
