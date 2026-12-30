# FOREST-RULE-1: the check data for seed 1. python forest_check.py <folder with g_1.bin> <out folder>
import sys,json,numpy as np; from forest_rule import *
f=facts(net(sys.argv[1]+'/g_1.bin')); F,e=forest(f); why=rule(f,e); B=tidy(f,why); L,C=f['L'],f['C']; q=start(f,F); names=['forest']+[t[0] for t in TESTS]; I=np.indices(L.shape); got=[]
FK=('steep','h','rel','shel','water','edge')
def row(i,want): return dict(x=xz(f,i)[0],z=xz(f,i)[1],cell_x=int(i[1]),cell_z=int(i[0]),forest=want,first_no=names[why[i]] if not want else '',**{k:round(float(f[k][i]),1) for k in FK})
rows=[dict(row(q['i'],True),note='the start')]; far=np.full(L.shape,1e9); far=np.minimum(far,np.hypot(I[0]-q['i'][0],I[1]-q['i'][1])*C)
for k,n in((0,5),(1,1),(2,2),(3,2),(4,2),(5,1),(6,1),(7,3)):   # the spot deepest inside its own kind, by the plain tests and by the finished map; 600 m apart
    D=EDT(np.pad((why==k)&(B==k),1))[1:-1,1:-1]*C
    for _ in range(n): v=np.where(far>=600,D,0); i=np.unravel_index(v.argmax(),v.shape); rows.append(dict(row(i,k==0),inside_m=round(float(D[i])))); far=np.minimum(far,np.hypot(I[0]-i[0],I[1]-i[1])*C)
json.dump(rows,open(sys.argv[2]+'/check_cells_seed1.json','w'),indent=0)
with open(sys.argv[2]+'/forest_seed1_rows.csv','w',newline='\n') as w:   # every forest cell: row, first and last column
    w.write('cell_z,cell_x_first,cell_x_last\n')
    for z in range(L.shape[0]):
        d=np.flatnonzero(np.diff(np.pad(F[z].astype(int),1)))
        for a,b in zip(d[::2],d[1::2]): w.write(f'{z},{a},{b-1}\n')
for r in rows: print('| '+' | '.join(str(r.get(k,'')) for k in('x','z','cell_x','cell_z'))+f" | {'yes' if r['forest'] else 'no: '+r['first_no']} | "+' | '.join(str(r[k]) for k in FK)+' |')
lab,z=big(F,C); print(F.sum(),'cells',round(z.sum()),'ha',[round(v) for v in sorted(z)[::-1][:6]],(z>0).sum(),q,'low land',((f['h']<LOW)&L).sum()*C*C/1e6,'land',L.sum()*C*C/1e6); print('raw first no, share of land',{n:round(100*(why==k).sum()/L.sum(),1) for k,n in enumerate(names)})
try:
    P=[p for v in json.load(open('../../../reports/level/biome-layers-2/daughters_seed1.json')).values() for p in v.get('pick',[])]; print('daughter',P[:1])
except Exception as x: print(x)
