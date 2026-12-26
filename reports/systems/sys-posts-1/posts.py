# SYS-POSTS-1: posts under a level 6 x 6 m floor on a slope, by hand. Lengths, sinking and limits are stand-ins of the Systems Designer.
import math
from collections import deque
FULL, EDGE = 4, 1.5  # the foot that goes 0.5 m into the ground is part of the lowest piece and costs nothing; the last post stands EDGE m in from the floor's edge
def held(poles, reach, n=6):
    d={p:0 for p in poles}; q=deque(poles)
    while q:
        c=q.popleft()
        if d[c]==reach: continue
        for x,y in((1,0),(-1,0),(0,1),(0,-1)):
            e=(c[0]+x,c[1]+y)
            if 0<=e[0]<n and 0<=e[1]<n and e not in d: d[e]=d[c]+1; q.append(e)
    return len(d)
P=[(1,1),(1,4),(4,1),(4,4)]
print("one post alone, floor pieces it holds in the open:",{r:held([(10,10)],r,21) for r in(1,2,3)})
print("6x6 floor on 4 posts, pieces held of 36:",{r:held(P,r) for r in(1,2,3)})
print("one post gone:",{r:held(P[1:],r) for r in(1,2,3)})
for a in(15,25,35,45):
    t=math.tan(math.radians(a)); up,dn=1.5*t,4.5*t
    pcs=2*math.ceil(up)+2*math.ceil(dn)
    print(f"{a} deg: rise {t:.2f} m per m; posts above ground {up:.1f} and {dn:.1f} m; {pcs} post pieces = {pcs*3} sticks (floor 36 x 2 = 72); deepest floor with posts up to {FULL} m: {FULL/t+EDGE:.1f} m; dug flat, half cut half raised, needs {3*t:.1f} m each way (game allows 2.0)")
