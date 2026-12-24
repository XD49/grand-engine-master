# LD-CRAFT-CLOTHES-1: the picture. LDGEN2_DATA, FINE as beat3.py: python cloth_draw.py <f2 folder> <ws folder> <cloth_40.json> <out.png> <seed>
import sys; _d=sys.argv; sys.argv=[_d[0],_d[1],_d[2]]
from beat3 import *; import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.colors import LightSource,to_rgb; from matplotlib.patches import Patch; plt.rcParams['font.family']='Segoe UI'
s=int(_d[5]); c=json.load(open(_d[3]))[s-1]; w=fixed(s)[0][1]; L=Land1(s); INK='#20242a'; G=[(-99,25,'#dfe3e4','0 to 25 m: the coat, found'),(25,50,'#b9c7cf','25 to 50 m: warm clothes, made'),(50,80,'#8d9ca7','50 to 80 m'),(80,999,'#66717b','over 80 m: the suit')]
p=c['pilot']; q=c['parachute']; so=c['soldiers']; P=np.array([(0,0),p['xz'],q['at'],w[:2]]+[a['at'] for a in so],float); m=(P.max(0)+P.min(0))/2; r=max((P.max(0)-P.min(0)).max()/2+110,300); x=np.arange(-r,r,1.); X,Z=np.meshgrid(x+m[0],x+m[1]); h=L.at(X.ravel(),Z.ravel()).reshape(X.shape); u=h-L.h0; I=np.zeros(h.shape+(3,))
for lo,hi,col,_ in G: I[(u>=lo)&(u<hi)]=to_rgb(col)
I*=(LightSource(315,40).hillshade(h,vert_exag=1.4)*.5+.6)[...,None]; H=1560; fig=plt.figure(figsize=(10.8,H/100),dpi=100,facecolor='white'); t=lambda y,v,**k: fig.text(.03,1-y/H,v,va='center',color=INK,**k)
t(38,'Cloth lies one step below the height it opens',fontsize=27,weight='bold'); t(84,f'Seed {s}, new 8 km land. My proposal, counted, not in the game.',fontsize=17)
a=fig.add_axes([.03,1-(120+1015)/H,.94,1015/H]); e=(m[0]-r,m[0]+r,m[1]-r,m[1]+r); a.imshow(np.clip(I,0,1),extent=e,origin='lower'); a.set(xticks=[],yticks=[],xlim=e[:2],ylim=e[2:])
def tag(xy,v,mk,col,dx,dy,ha): a.plot(*xy,mk,ms=20,mfc=col,mec='white',mew=2.5,zorder=8); a.annotate(v,xy,(dx,dy),textcoords='offset points',ha=ha,va='center',fontsize=16,weight='bold',color=INK,bbox=dict(fc='white',ec=col,pad=4),zorder=9)
RED,BLUE='#8f3b36','#1f5f8c'; tag((0,0),'Crash','s',INK,20,-22,'left'); tag(p['xz'],f"Pilot with the suit, {p['up']} m",'^',INK,0,-34,'center'); tag(w[:2],'Small wreck, 81 m' if s==1 else 'Small wreck','P',INK,0,30,'center')
b=so if so[0]['at'][1]<so[1]['at'][1] else so[::-1]; tag(b[0]['at'],'Soldier: 1 cloth','o',BLUE,0,-34,'center'); tag(b[1]['at'],'Soldier: coat, 1 cloth','o',BLUE,0,32,'center'); tag(q['at'],f"Parachute: 3 cloth, {q['up']:.0f} m",'D',RED,0,36,'center')
z=(e[0]+30,e[2]+25); a.plot([z[0],z[0]+100],[z[1]]*2,color='white',lw=10); a.plot([z[0],z[0]+100],[z[1]]*2,color=INK,lw=5); a.text(z[0]+50,z[1]+14,'100 m',ha='center',fontsize=15,weight='bold')
fig.legend(handles=[Patch(fc=k[2],ec='#888',label=k[3]) for k in G],loc='upper center',bbox_to_anchor=(.5,1-1142/H),ncol=2,fontsize=15.5,frameon=False)
for i,v in enumerate(('1. Two soldiers near the crash, under 25 m: the coat and 2 cloth.','2. With 1 cloth from the crash, the bench makes the warm clothes.','3. They reach the pilot and the parachute, at 25 to 45 m.','4. The 3 cloth of the parachute mend the torn suit. It opens the wreck.')): t(1275+i*44,v,fontsize=18)
t(1475,'The torn suit, and 1 cloth at the crash instead of 4, are not decided.',fontsize=17); fig.savefig(_d[4],facecolor='white')
