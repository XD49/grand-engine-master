# How often he feeds the fire in the small wreck at night, thin pieces against logs, and what happens if he sleeps. Run: python -B feed.py > feed_out.txt
from trip import *; import wood2
def V(k,t,sh): h=ST[k][1]; return ((nwind(t) if t>=0 else 1.2)*min(2,1+.0033*h)+CUR(h))*(1-.85*SH[sh][0])     # wind at the fire, as in line.out
def burn(k,t,sec,sh):          # real minute when `sec` seconds of still-air fuel, lit at t, are gone
    u=sec
    while u>0 and t<NIGHT: u-=1+.25*V(k,t,sh); t+=1/60
    return t
def feeds(k,sec,sh,t=real(20)):
    o=[t]
    while (t:=burn(k,t,sec,sh))<NIGHT: o.append(t)
    return o
if __name__=='__main__':
    print('one thin piece, still air:',round(PIECE),'s fed one by one,',round(120*1.8**1.6*(1-.15**.5)),'s if it flames alone to its end; a load of two logs: 420 s (decided, not in the code)')
    for nm,sec in(('thin, one by one',PIECE),('thin, best case 188 s',188),('two thin together, 188 s',188),('two logs',420)):
        for sh in SH:
            for k in K3: f=feeds(k,sec,sh); g=[(b-a)*60 for a,b in zip(f,f[1:])]; print(f'  {nm:26}{sh:8} seed {k}: lays wood {len(f)} times from 20:00, every {min(g):.0f} to {max(g):.0f} s, mean {sum(g)/len(g):.0f} s |',[ck(x) for x in f][:4])
    print('ALL 40 SEEDS, mean seconds between two thin pieces, lowest and highest',{sh:[round(x) for x in(lambda L:(min(L),max(L)))([(f[-1]-f[0])*60/(len(f)-1) for k in ST for f in[feeds(k,PIECE,sh)]])] for sh in SH})
    print('HE FALLS ASLEEP: 2 thin by day, then the wood below at 20:00 and never again. dead at')
    for nm,m in(('1 thin piece',188/PIECE),('8 thin, all at once',188/PIECE),('two logs',420/PIECE)): print('  ',nm,{k:[show(S(k,2+m,-99,sh,(2,real(20)))) for sh in SH] for k in K3},'dead of 40',[sum(S(k,2+m,-99,sh,(2,real(20)))['dead'] is not None for k in ST) for sh in SH])
    print('THE SAME, first and last hour of death over all 40 seeds, usual / worst')
    for nm,m in(('thin',188/PIECE),('two logs',420/PIECE)): print('  ',nm,[(ck(min(d)),ck(max(d))) for sh in SH for d in[[S(k,2+m,-99,sh,(2,real(20)))['dead'] for k in ST]]])
