# The small wreck in a blizzard night, and thick logs in place of the thin bundle. Run: python -B storm.py > storm_out.txt
# Blizzard as in sys-coal-2/line.py: over the whole night, 3.8 to 15 m/s, burning feels at most 12 m/s (not capped here: the wreck keeps most of it out). Same air as an ordinary night (guess).
from trip import *; import wood2, line
ORD=wood2.nwind; ST14=lambda t:3.8+(15-3.8)*math.sin(math.pi*(t+2)/14)
def allseeds(n,pl): return [sum(S(k,n,-99,sh,pl)['dead'] is not None for k in ST) for sh in SH]
if __name__=='__main__':
    for nm,w in(('ordinary',ORD),('blizzard',ST14)):
        wood2.nwind=line.nwind=w; print(nm)
        for n in(10,12,14,16,18,20): print('  2 now,',n-2,'at 20:00',{k:[show(S(k,n,-99,sh,(2,real(20)))) for sh in SH] for k in K3},'dead of 40',allseeds(n,(2,real(20))))
        print('   the line turns to yes, 8 pieces',{k:[ck(line.flip(k,8,sh)) for sh in SH] for k in K3})
        print('   a load of 2 logs (7 min still air) lit at 20:00 is gone at',{k:[ck(line.out(k,420/PIECE,real(20),sh)) for sh in SH] for k in K3},'; the second load',{k:[ck(line.out(k,840/PIECE,real(20),sh)) for sh in SH] for k in K3})
    wood2.nwind=line.nwind=ORD; print('8 pieces =',round(8*PIECE/60,1),'min in still air')
    m=2+840/PIECE; print('2 thin now, 4 logs from 20:00 in two loads',{k:[show(S(k,m,-99,sh,(2,real(20)))) for sh in SH] for k in K3},'dead of 40',allseeds(m,(2,real(20))))
