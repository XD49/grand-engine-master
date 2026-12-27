"""SYS-TOWER-2: the sniper's sums. In the game today: walk, run, the rifle. Everything else is Systems' stand-in."""
import math
WALK,RUN=1.5*1.45,2.4*1.45                                    # numbers.csv: player.walk, player.run, player.walk_x
RIFLE_M,DMG,CONE,BLOOM,SETTLE=90,10,.5,.25,12.                # LoopGun.cs: how far a round goes, m; health; cone, deg, half of it when he aims; more for each round; how fast it settles, deg/s
SEE=150; FIND=2.; AIM=2.; AGAIN=1.; LOCK=.25; WIDE=.6; HIT=40; LOAD=4.; HEALTH=60; BLIND=15
def shots(speed,a,b):                                          # he goes straight at it from a to b metres: when it fires, and how near he is
    t=FIND+AIM; o=[]
    while a-speed*t>b: o.append((round(t,1),round(a-speed*t))); t+=LOAD+AIM
    return o
if __name__=="__main__":
    print("standing still: fires at",[FIND+AIM+i*(LOAD+AIM) for i in range(3)],"s, dead with",math.ceil(100/HIT),"hits")
    print("runs straight at it 150 -> rifle range",shots(RUN,SEE,RIFLE_M),"-> foot",len(shots(RUN,SEE,BLIND)),"shots in",round((SEE-BLIND)/RUN,1),"s")
    print("in fog, from 60 m to the foot",shots(RUN,60,BLIND))
    print("in the last",LOCK,"s he moves: walk",round(WALK*LOCK,2),"run",round(RUN*LOCK,2),"m; the shot is",WIDE,"m to each side")
    print("from one shot to the next he runs",round(RUN*(LOAD+AIM),1),"m; while it loads",round(RUN*LOAD,1))
    r=lambda deg,m:m*math.tan(math.radians(deg))
    print("his rifle at 90 m, aimed: first round within",round(r(CONE/2,RIFLE_M),2),"m; the 6th of a held burst within",round(r((CONE+5*BLOOM)/2,RIFLE_M),2),"m; ready again after",round(BLOOM/SETTLE+.12,2),"s")
    print("hits to kill it",HEALTH/DMG,"; aimed single rounds in one look of 1.5 s",int(1.5/.25))
    need=lambda n,h:n*math.ceil(h/DMG)
    a,b,c=need(3,20),need(6,20),need(1,HEALTH); print("rounds that must hit: patrol",a,"inside",b,"sniper",c,"sum",a+b+c,"; half miss:",2*(a+b+c),"-> attention",2*(a+b+c)*.5)
