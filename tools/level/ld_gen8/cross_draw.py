# LD-TIERS-1 items 8 and 9, the maps of seed 1. LDGEN2_DATA=<net dumps> python cross_draw.py <dump folder with r1_0.bin, r1_dist.npz> <outdir>
import sys; _d=sys.argv; sys.argv=['','','']
import tiers; _s=open(__file__.replace('cross_draw','tiers_draw'),encoding='utf-8').read().replace('\nmain()\n','\n'); exec(_s)
from scipy.ndimage import distance_transform_edt as EDT
from cross_count import tiers as andt,cells,LADDERS,HB,DB
D,O=_d[1:3]; d=land(D,'r1'); q=dict(np.load(f'{D}/r1_dist.npz')); top=float((d['H']-d['h0'])[d['L']].max()); L=d['L']; n=d['n']; S2=SZ*2
SUB=['The round 8 km land, seed 1. Metres above the start.',NOTE]
def big(a,f=Image.BICUBIC): return np.array(Image.fromarray(a[::-1].astype('f4')).resize((S2,S2),f))
def flat(col,k,edge,rings=None,lw=5):   # flat tones, many contour lines, dark edge between patches, distance rings on top
    im=np.zeros((n,n,3)); im[:]=SNOW
    for v,c in col.items(): im[(k==v)&L]=c
    I=np.array(Image.fromarray(im.astype('u1')[::-1]).resize((S2,S2),Image.BILINEAR)).astype(float); hh=big(np.where(L,d['H']-d['h0'],-99)); ll=big(L*1.,Image.NEAREST)>.5
    def line(a,v,w):
        z=np.digitize(a,v) if v is not None else a; m=np.zeros((S2,S2),bool); m[1:]|=z[1:]!=z[:-1]; m[:,1:]|=z[:,1:]!=z[:,:-1]; m&=ll; return binary_dilation(m,np.ones((w,w))) if w>1 else m
    m=line(hh,np.arange(-100,800,25),1); dk=I.mean(2)<120; I[m]=np.where(dk[m][:,None],I[m]*.6+255*.4,I[m]*.66)
    if edge: m=line(big(k,Image.NEAREST).astype(int),None,2); I[m]=(30,34,42)
    if rings is not None:
        I_=EDT(~L,return_distances=False,return_indices=True); t=big(q['t'][tuple(I_)]); m=line(t,rings,lw+6)&ll; I[m]=(250,250,250); m=line(t,rings,lw); I[m]=RING
    return M(dict(N=n,cell=C,start=d['st'],E=(*d['seat'],0)),Image.fromarray(np.clip(I,0,255).astype('u1')).resize((SZ,SZ),Image.LANCZOS),(0,0,n*C,n*C))
RING=(176,62,48); G4=[(232,237,242),(184,196,209),(122,140,160),(40,62,92)]; hb=np.digitize(q['up'],HB)
def ringtags(m):
    ang=np.degrees(np.arctan2(d['X']-d['st'][0],d['Z']-d['st'][1]))%360
    for v,a in zip(DB,(40,48,52)):
        z=np.argwhere(L&(np.abs(q['t']-v)<12)&(np.abs(ang-a)<3))
        if len(z): p=z[len(z)//2]; m.tag(p[1]*C,p[0]*C,f'{v/1000:g} km',24)
m=flat(dict(enumerate(G4)),hb,False,DB); marks(m,d,top); ringtags(m)
sheet('Height and walking distance together',SUB,[(m.im,'The tone is height, the red line is distance',[('box',G4[0],'Under 95 m'),('box',G4[1],'95 to 191 m'),('box',G4[2],'191 to 286 m'),('box',G4[3],'Over 286 m'),('line',RING,'1.5, 3 and 4.5 km to walk'),('line',(120,124,130),'Thin line: every 25 m')])],f'{O}/height_and_distance_seed1.png')
A=[(233,234,232),(178,198,190),(206,186,128),(58,74,112)]; k=andt(q,LADDERS['middle']); m=flat({i+1:c for i,c in enumerate(A)},k,True); marks(m,d,top)
sheet('Rule AND: far enough and high enough',SUB,[(m.im,'Each colour is one tier',[('box',A[0],'Tier 1: all the rest'),('box',A[1],'Tier 2: 1.5 km and 95 m up'),('box',A[2],'Tier 3: 3 km and 191 m up'),('box',A[3],'Tier 4: 4.5 km and 286 m up')])],f'{O}/rule_and_seed1.png')
hue=[(226,226,222),(176,204,196),(218,196,140),(190,176,208)]; col={h*4+r:tuple(int(v*(1-.24*h)) for v in hue[r]) for h in range(4) for r in range(4)}; m=flat(col,cells(q),True); marks(m,d,top)
nm=['0 to 1.5 km','1.5 to 3 km','3 to 4.5 km','Over 4.5 km']
sheet('Rule CELL: one biome for each pair',SUB,[(m.im,'Colour is distance, darker is higher',[('box',hue[r],nm[r]+' to walk') for r in range(4)]+[('box',tuple(int(v*(1-.24*h)) for v in (226,226,222)),t) for h,t in enumerate(('Under 95 m','95 to 191 m','191 to 286 m','Over 286 m'))])],f'{O}/rule_cell_seed1.png')
