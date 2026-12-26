# LD-LOOK-1: every tier 1 spot of four landforms that could look new, through the same tests as the eight types. python tier1_look.py <bio> <spots folder with 'off'> <out> <seed>
import sys,pickle; a=sys.argv; _A=a[1:]; import numpy as np; from scipy.ndimage import maximum_filter as MX; src=open('spots24.py',encoding='utf8').read().split('\n',1)[1]
i=src.index('s=int(a[3])'); head,body=src[:i],src[i:]
for u,v in(("open(f'{a[2]}/s{s}.pkl','wb')","open(f'{a[2]}/x{s}.pkl','wb')"),("F=forms(d)","F=forms4(d); G={k_:MX(v_,5) for k_,v_ in F.items()}"),("grow(d,kind,","grow(d,'shelf',"),("E.stand(d,b,g_,fr,kw,(z,x))","E.stand(d,b,g_,fr,KW[kind],(z,x))"),("G={k_:MX(v_,5) for k_,v_ in F.items()}","G={k_:MX(v_,5 if k_ in('wall','top') else 21) for k_,v_ in F.items()}")): assert u in body; body=body.replace(u,v)
_o=a[2]; seed=a[4]; sys.argv=['x',a[1],a[3],seed]; exec(head); from tier1_forms import forms4; PLACES.clear(); PLACES.update({14:('Knolls','knolls',50),15:('Rock Wall','wall',30),16:('Cliff Top','top',30),19:('River Fork','fork',120)}); body=body.replace('C={}; N={}','C={}; N={}; KW={k_:np.where(G[k_]>=l_,kw,0) for _,k_,l_ in PLACES.values()}'); exec(body); a=['x',*_A]
D=pickle.load(open(f'{_o}/s{seed}.pkl','rb')); X=pickle.load(open(f'{a[3]}/x{seed}.pkl','rb')); say={}; from tier1_look_draw import turn
def front(b,z,x):   # of 5 eyes 300 m in front of her, spread over 90 degrees, how many see 10 m of her or more
    H=d['H']; at=lambda P:map_coordinates(H,P,order=1,mode='nearest'); n=0; az=turn(d,b,z,x); q=np.linspace(0,1,62)[1:-1]
    for v in(-45,-22.5,0,22.5,45):
        ez,ex=z+300/c*np.sin(az+np.radians(v)),x+300/c*np.cos(az+np.radians(v)); e=at([[ez],[ex]])[0]+1.7; n+=bool((at([ez+(z-ez)*q,ex+(x-ex)*q])<=e+(H[z,x]+10-e)*q).all())
    return n
for b,v in X['C'].items():   # her own square stands on the landform, because she may only stand where it is clear enough
    _,kind,least=PLACES[b]; o=[q for q in v if q.get('all') and q['all'][0]]
    for q in o: q['off']=9e9; q['at_square']=float(G[kind][tuple(q['all'][0])]); q['front']=front(b,*q['all'][0]) if b!=14 else 5
    D['C'][b]=[q for q in o if q['front']>=3]; say[b]=(len(v),len(o),len(D['C'][b]))
pickle.dump(D,open(f'{a[3]}/s{seed}.pkl','wb')); print(seed,'ok',say)
