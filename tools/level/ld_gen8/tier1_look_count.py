# LD-LOOK-1: how much bare rock stands in his view 300 m in front of every tier 1 place of a split, clear and in the game's day fog. python tier1_look_count.py <near folder> <splits folder> <out> <seed> <code of the third landform>
import sys,json; _n=sys.argv; sys.argv=['x','a','b']; from tier1_look_draw import *
s=int(_n[4]); b3=int(_n[5]); d=field('n',s); st={r['b']:r['at'] for r in json.load(open(f'{_n[1]}/near{s}.json'))}; J=json.load(open(f'{_n[2]}/s{s}.json'))['14 6 2 2']; P=[(b,*st[b],1) for b in(17,18,27)]+[(p[0],p[1],p[2],0) for p in J['pick'] if J['fits'] and p[0]<20]; f3=[face(d,False)[0],face(d,True)[0]]; o=[]
for b,z,x,first in P:
    A,B,m=scene(d,z,x,turn(d,b if b!=27 else 15,z,x),W=240); a,q=[np.asarray(v.convert('L')).astype(int) for v in(A,B)]; n=a.shape[1]; k=np.r_[n//4:n//2-5,n//2+5:3*n//4]; a,q=a[:,k],q[:,k]; r=a<128   # the middle 31 degrees. The post is left out. Darker than the darkest snow = bare rock
    o.append(dict(b=int(b),at=[int(z),int(x)],first=first,rock=round(float(r.mean())*100,1),rock_fog=round(float((r&(q<198)).mean())*100,1),wall=round(float(f3[0][z-2:z+3,x-2:x+3].max())),top=round(float(f3[1][z-2:z+3,x-2:x+3].max())),**m))
json.dump(o,open(f'{_n[3]}/v{b3}_{s}.json','w')); print(s,len(o))
