# LD-LOOK-1: keep only Rock Wall spots with open ground in front of the wall: 300 m out his eye is at most BELOW m under her, and every point between lets him see 2 m over her foot. Taken from her level square, where she stands. python tier1_look_open.py <spots of tier1_look.py> <out> <seed> [folder with the 250 m compound test]
import sys,json,pickle; _o=sys.argv; from tier1_look_draw import *; BELOW=20; s=int(_o[3]); d=field('n',s); J=pickle.load(open(f'{_o[1]}/s{s}.pkl','rb')); c=d['cell']; H=d['H']; n0=len(J['C'].get(15,[])); K=[]
W=[json.load(open(f'{_o[4]}/w{s}.json'))['15']['250']][0] if len(_o)>4 else [True]*n0   # room for a 250 m compound within 100 m
for v,w in zip(J['C'].get(15,[]),W):
    z,x=v['all'][0]; a=turn(d,15,z,x); r=np.arange(c,300+c,c); q=np.clip(np.rint(np.c_[z+r*np.sin(a)/c,x+r*np.cos(a)/c]).astype(int),0,len(H)-1); h=H[q[:,0],q[:,1]]; e=h[-1]+1.7; h0=H[z,x]; line=h0+2+(e-h0-2)*r/r[-1]
    if w and e-h0>=-BELOW and (h[:-1]<=line[:-1]).all(): K.append(v)
J['C'][15]=K; pickle.dump(J,open(f'{_o[2]}/s{s}.pkl','wb')); print(s,n0,sum(W),len(K))
