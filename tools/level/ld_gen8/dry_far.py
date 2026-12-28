# LD-PLAY-MAP-3: open water on the straight line to the far sleeper places, and under the things for the beat. Seeds 1 to 3, the land the game has today.
# python dry_far.py <folder with liveN_0.bin, 2000x2000 round scene (8,-130)> <out folder>
import sys,json,numpy as np; from scipy.ndimage import map_coordinates as mc
F,O=sys.argv[1:3]; far={w['seed']:w for w in json.load(open('reports/level/ld-sleeper-far-1/far_places_game_40.json'))['worlds']}; bt={w['seed']:w for w in json.load(open('reports/level/ld-beat-place-2/beat_places_game_seeds1-3.json'))['worlds']}
A=['# Far sleeper places on seeds 1 to 3: open water on the straight line from the crash (the new crash places). "-" = outside the 2 km I had, not checked','# seed | from the crash x z m | open water m | from m | to m']; B=['# The things of LD-BEAT-PLACE-2: the ground under each. The walks used to count them are not checked for water','# seed | scene x z | ground']; T=[]
for s in(1,2,3):
    h,w,i=np.fromfile(f'{F}/live{s}_0.bin','<f4').reshape(3,2000,2000); op=(w>h)&(i<.05); ic=(w>h)&(i>=.05); at=lambda M,x,z:mc(M.astype(float),[np.atleast_1d(z)+1000.,np.atleast_1d(x)+1000.],order=0,cval=0)>.5
    ox,oz=(round(a-b) for a,b in zip(far[s]['crash_scene_xz'],(8,-130))); n=k=0
    for p in far[s]['places']:
        x,z=p['xz']
        if max(abs(x+ox),abs(z+oz))>998: A.append(f'{s} | {x} {z} | - | - | -'); continue
        L=int(np.hypot(x,z)); t=np.arange(L)/L; q=np.flatnonzero(at(op,x*t+ox,z*t+oz)); n+=1; k+=len(q)>0; A.append(f'{s} | {x} {z} | {len(q)} | '+(f'{q[0]} | {q[-1]}' if len(q) else '- | -'))
    b=[0,0,0]
    for p in bt[s]['places']: x,z=p['scene_xz']; g=1 if at(op,x-8,z+130)[0] else 2 if at(ic,x-8,z+130)[0] else 0; b[g]+=1; B.append(f"{s} | {x} {z} | {('land','OPEN WATER','ICE')[g]}")
    print(s,'far',len(far[s]['places']),'checked',n,'with open water',k,'| beat land/water/ice',b)
open(f'{O}/far_places_line_water.txt','w',newline='\n').write('\n'.join(A)+'\n'); open(f'{O}/beat_things_ground.txt','w',newline='\n').write('\n'.join(B)+'\n')
