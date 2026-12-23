# SYS-COST-1 sums. Weights: SYS-CARRY-1. Strikes, swing, stamina, sticks a metre: code, survival/one-1 1e017d397.
from math import ceil
FREE=491; W=dict(stick=2,kindling=.5,stone=2,block=20,log=200); WALK=1.67; DIST=50; LIGHT=20
def rnd(x): return int(x+.5)
# one big tree: 35 cm butt, 50 strikes to fell, 6 logs of 1 m (gate run 12-18), 8 sticks a log
LOGS=6; STICKS=LOGS*8; MID=.28
cut=rnd((1+3*(MID-.15)/.25)*2*2*.6); split=ceil(28/6)
strikes=50+LOGS*(cut+split)
# a swing 1.5 s, 2.25 stamina of 100 (swingCost, MoveSettings.asset); empty = 2 s wait, then 5 a second standing still
n=100/2.25; per=(n*1.5+2+20)/n; tree=strikes*per/60
print(f"tree: cut {cut}, split {split}, {strikes} strikes, {per:.2f} s a strike with rests, {tree:.1f} min, {STICKS} sticks")
trip=2*DIST/WALK/60; print(f"round trip {trip:.2f} min; full pack {FREE//2} sticks, {FREE//20} blocks")
def cost(**k): return k
hutN=dict(wall=22,floor=16)
items=[("campfire",cost(stone=3,stick=2,kindling=3)),("bench",cost(stick=12)),("lean-to",cost(stick=24)),("wood wall",cost(stick=2)),
("floor",cost(stick=1)),("stairs",cost(stick=2)),("ammo box",cost(stick=2)),("fence box 2x2",cost(stick=4*2+4*1)),("stone wall",cost(block=3)),
("hut",cost(stick=22*2+16)),("wood wall 10x2",cost(stick=40)),("stone wall 10x2",cost(block=60)),("hut stone walls",cost(block=66,stick=16))]
for n,c in items:
    w=sum(W[k]*v for k,v in c.items()); print(f"{n:16} {c} weight {w:g}, in a pack {int(FREE//w)}, trips {ceil(w/FREE)}, trees {c.get('stick',0)/STICKS:.2f}, as logs in the arms {ceil(c.get('stick',0)/8)}")
print("first day: hut + bench + campfire")
for nm,wa,fl in (("12-18 rule",6,6),("code",3,2),("proposed",2,1)):
    hut=22*wa+16*fl; s=hut+12+2+1; t=s/STICKS; trips=ceil(s*2/FREE)
    chop=s/STICKS*tree; place=38*2/60; tot=chop+trips*trip+place
    print(f"{nm:10} axes {ceil(t*strikes/120)}, trees at 130 m {tot+(130-DIST)*2/WALK/60*trips:.1f} min, hut {hut}, all {s} sticks (weight {s*2}), {t:.1f} trees, trips {trips}, chop {chop:.1f} + walk {trips*trip:.1f} + place {place:.1f} = {tot:.1f} min = {tot/LIGHT:.0%} of light; big floor 6x6 on 4 poles two high {36*fl+8*wa}")
