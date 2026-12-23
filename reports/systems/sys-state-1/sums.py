# SYS-STATE-1 sums. Code values: survival/one-1 1e017d397 (LoopNight.asset, PlayerRigSettings.asset, MoveSettings.cs)
K=.104; DRAINX=1.5; CHILL=15; FULL=1.2; OPEN=.0015; PERC=.0015
for n,d in (("river 0.6 m",.6),("hole 0.9 m",.9)):
    w=d/FULL; print(n,"wet",round(w,2),"feels",-round(w*CHILL,1),"| dry in open s",round(w/OPEN),"weak fire +8",round(w/(OPEN+8*PERC)),"good +17",round(w/(OPEN+17*PERC)))
for f in (-8,-15,-26): print("feels",f,"warmth lasts s",round(100/(K*-f)),"then health/s",round(K*-f*DRAINX,1),"full life s",round(100/(K*-f*DRAINX)))
print("out of breath: rest",2+30/5,"moving",2+30/2,"by fire at rest",2+30/10)
print("on fire: 8/s x 5 s =",8*5)
print("number example",-8-6+17+4-11)
