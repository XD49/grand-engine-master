# SYS-ENV-1 sums. Ice, wet, oil pool, rolling stone. Run: python sums.py
from math import sqrt,tan,radians,sin,cos,pi
print("ICE: holds (kg) = 3.5 x cm x cm")
for n,c in (("skin, the least he can walk on",5),("pond edge today",7.5),("pond edge proposed",6),("river",15),("pond middle",30)): print(f"  {n:32} {c:5} cm holds {3.5*c*c:6.0f} kg")
for n,k in (("him, empty",80),("him, full pack (500 -> +100)",180),("him, full pack, landing a jump x2",360),("motor sled, loaded (wide skis)",120),("one small machine",60),("breaker",2000),("crawler",4000)): print(f"  {n:34} {k:5} needs {sqrt(k/3.5):5.1f} cm")
print("  small machines packed on one patch to break river ice:",787/60)
print("CREAK from 90% of the limit, break over 100%")
for n,k,c in (("empty, 6 cm edge",80,6),("empty, landing a jump",160,6),("empty, 5 cm skin",80,5),("sled, 6 cm edge",120,6),("11 bodies, river",660,15),("12 bodies, river",720,15),("13 bodies, river",780,15),("14 bodies, river",840,15)): print(f"  {n:24} {100*k/(3.5*c*c):4.0f}%")
print("  pack that creaks at the edge from",round((.9*126-80)*5),"and breaks over",round((126-80)*5))
print("WET: full bar 100, loses 0.104/s per degree under 0; soaked = -15; share = depth/1.2; air only, no wind")
for place,dep in (("river",.6),("pond middle",.9)):
    w=dep/1.2
    for t,a in (("day",.5),("night",-2)):
        for c,cl in (("no coat",0),("coat +3",3)):
            f=a-15*w+cl; print(f"  {place:12} {t:6} {c:8} wet {w:.2f} feels {f:6.2f} bar lasts {100/(-.104*f):4.0f} s" if f<0 else f"  {place} {t} {c}: safe")
    print(f"  dries from {w:.2f}: open {w/.0015/60:.1f} min; fire giving +10: {w/.0165:.0f} s; +20: {w/.0315:.0f} s")
print("OIL: 0.5 m2 a litre = 2 mm deep; burns 0.04 l/s per m2 =",.04*60,"mm a minute; burn time s:",1/(.5*.04))
for l in (3,10): print(f"  {l} l can: {l*.5} m2; line 0.5 m wide {l*.5/.5:.0f} m")
print("STONE: slope 40 deg, 20 m high; drag 0.4 bare, 0.6 deep snow")
for n,m in (("bare",.4),("deep snow",.6)):
    h=20;b=h/tan(radians(40)); g=9.81; v=sqrt(2*g*(h-m*b)); a=g*(sin(radians(40))-m*cos(radians(40))); print(f"  {n:9} speed at foot {v:4.1f} m/s, time {v/a:3.1f} s, runs on {(h-m*b)/m:4.1f} m over flat")
for dia in (.5,1,2.4): print(f"  stone {dia} m: {pi/6*dia**3*2600:.0f} kg")
print("FIRE ON ICE: MJ to melt 1 m2 x 10 cm:",.1*917*.334, "; hours at 1 kW going down:",.1*917*334/3600)

print("BLUE FLAME: 45 kW, 30/s to 1 m; edge 1 to 2 m. The day is 30 real minutes, 20 light and 10 night: a game hour is 75 s")
v,out,grab=4.8,2.0,.3                      # m/s in, m/s dragging out (mine), s to bite (mine)
tf,te=.5/v+grab+.5/out, 1/v+1/out          # in to 0.5 m of the middle and back: s in the flame, s at the edge
for e in (4,10):
    print(f"  edge {e:2}/s: one lump costs {30*tf+e*te:.0f} of 40 ({tf:.2f} s flame, {te:.2f} s edge); straight through {30*2/v+e*2/v:.0f}; ten standing at the edge {40/e:.0f} s; breaker at half {200/e:.0f} s; him {100/e:.0f} s")
print(f"  in the flame: small {40/30:.1f} s, breaker {100/15:.1f} s, him {100/30:.1f} s; blower 300 health, 5 gnawing at 6/s: {300/30:.0f} s")
print(f"  rifle: ten of 40 health at 45 x 10 a magazine, 10 a second, 2 s reload: {400/(450/6.5):.1f} s")
H,N=75,600; c=15*10; b=c/45*H; print(f"  a crate: plain {c/15*H:.0f} s, blue {b:.0f} s, in 8 m/s wind {b/1.6:.0f} s; a night {N/b:.1f} crates; a siege of 3 to 5 min {180/b:.1f} to {300/b:.1f}")
print(f"  noticed from x{(45/15)**.5:.2f}: 40 m -> {40*(45/15)**.5:.0f} m, 14 -> {14*(45/15)**.5:.0f}; river ice {15*60/(3*2):.0f} s (3 x the heat on half the area)")
