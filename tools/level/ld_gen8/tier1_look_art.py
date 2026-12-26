# LD-LOOK-1: keep only the Rock Wall spots where a whole drawing of Art's stands within 100 m, wall, gates and rail yard included. python tier1_look_art.py <spots of tier1_look_open.py> <out: compound only> <out: compound or fortress> <seed>
# Also measured for each spot: is a river (25 ha or more) within 125 m, how much the ground falls across her 80 m, and for the drawing: how much of its wall crosses a river bed
import sys,json,pickle; _w=sys.argv; from daughter_place import *; s=int(_w[4]); d=field('n',s); n=d['n']; c=d['cell']; V=fields(d); C=compounds(); FO=fortresses(); D=pickle.load(open(f'{_w[1]}/s{s}.pkl','rb')); a,e=np.mgrid[-10:11,-10:11]; m=np.hypot(a,e)*c<=100; far=EDT(~(d['A']>=25e4))*c; rows=[]; K=[];B=[]
for v in D['C'].get(15,[]):
    z,x=v['all'][0]; q=(z+a[m])*n+x+e[m]; r={}
    for k,F,L in(('compound',C,25.),('fortress',FO,40.)):
        b,w,i,_=stand(V,n,q,F,L); j=int(b.argmin()); r[k]=None if w[j]<0 else dict(at=[int(q[j]//n),int(q[j]%n)],drawing=int(w[j]),posts=round(float(b[j]),1),wall_climb=round(float(i[j,0]),1),wall_on_river=round(float(i[j,6]),3))
    h=d['H'][z-4:z+5,x-4:x+5]; rows.append(dict(at=[int(z),int(x)],river_m=round(float(far[z,x])),fall80=round(float(np.ptp(h)),1),**r))
    if r['compound']: K.append(v)
    if r['compound'] or r['fortress']: B.append(v)
for o,X in((_w[2],K),(_w[3],B)): D['C'][15]=X; pickle.dump(D,open(f'{o}/s{s}.pkl','wb'))
json.dump(rows,open(f'{_w[3]}/a{s}.json','w')); print(s,len(rows),len(K),len(B))
