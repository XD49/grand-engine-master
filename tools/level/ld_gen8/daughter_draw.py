# LD-FORTRESS-1: one daughter from above on her ground, with Art's true stations and wall. python daughter_draw.py <bio> <counts folder> <out.png> <seed> <case> <split, "14 6 2 2"> <type> <C or F> [n] [the file of daughter_rail.py]
import sys,json; _z=sys.argv; from daughter_place import *
from PIL import Image,ImageDraw,ImageFont; import contourpy; from scipy.ndimage import gaussian_filter as GF,binary_dilation; from tier1_look_draw import F as FT,INK,BG
NAME=dict(LOAD='Loading yard',BREAK='Breaking yard',POWER='Power',MELT='Melt house',CAST='Casting',MAKE='Product hall',STORE='Parts store',JOIN='Joining hall',WAKE='Waking house',COLD='Cold yard',WATCH='Watch')
def shape(f):   # the drawing in metres, x and y, and how to turn it: p -> (row, column) in m from the middle
    a=np.radians(f['turn'])
    if f['form']=='C':
        A=ART[f['art']-1]; w=np.array(A['wall'],float); o=(w.min(0)+w.max(0))/2; box=lambda q:[(q[0],q[1]),(q[2]+1,q[1]),(q[2]+1,q[3]+1),(q[0],q[3]+1)]; st={n:box(q) for n,q in A['stations'].items()}; links=[box(q) for q in A['links']]; m=lambda p:p
        l=[tuple(int(v) for v in q) for q in A['wall']]; edge=l; rail=[(-60,2.5),(2,2.5)]; g=A['gates']['main']; W=A['stations']['WAKE']; c=((W[0]+W[2])/2,(W[1]+W[3])/2)
        e=[(g[0],(g[1]+g[3])/2),(g[2],(g[1]+g[3])/2)] if g[2]-g[0]>g[3]-g[1] else [((g[0]+g[2])/2,g[1]),((g[0]+g[2])/2,g[3])]; e=np.array(sorted(e,key=lambda p:np.hypot(p[0]-c[0],p[1]-c[1])),float); u=(e[1]-e[0])/np.hypot(*(e[1]-e[0])); hw=np.abs((w-e[0])@np.array([-u[1],u[0]]))<2; gate=e[0]+u*((w[hw]-e[0])@u).max(); band=[]
    else:
        o=np.array([33.5,50.]); m=(lambda p:p) if f['side']<0 else (lambda p:(67.-p[0],p[1])); st={n:[m(q) for q in((x,y),(x+w,y),(x+w,y+h),(x,y+h))] for n,(t,x,y,w,h) in PUT.items()}; links=[]; edge=[m((x,y)) for x in np.arange(-1,68.1) for y in(-4,104)]+[m((x,y)) for y in np.arange(-4,104.1) for x in(-1,68)]; rail=[m((-60,8)),m((10,8))]; gate=np.array(m((56.,-4.))); band=[[m((-1,TER[i][0]-5)),m((68,TER[i][0]-5)),m((68,TER[i][0])),m((-1,TER[i][0]))] for i in(1,2,3)]
    t=lambda p:(lambda q:np.stack([q[:,1]*np.cos(a)+q[:,0]*np.sin(a),q[:,0]*np.cos(a)-q[:,1]*np.sin(a)],-1))(np.atleast_2d(np.asarray(p,float))-o); return dict(st={n:t(v) for n,v in st.items()},links=[t(v) for v in links],edge=t(edge),rail=t(rail),gate=t(gate)[0],band=[t(v) for v in band])
def panel(d,p,f,size=(1048,760),span=400,line=None):
    c=d['cell']; H=d['H']; u,w=p[1],p[2]; N=int(span*size[0]/size[1]/2/c)+4; s=np.s_[u-N:u+N+1,w-N:w+N+1]; h=H[s]; X,Z=size; m=Z/span; qx,qz=np.meshgrid((np.arange(X)-X/2)/m/c+N,(np.arange(Z)-Z/2)/m/c+N); F_=lambda v,o=1:map_coordinates(v.astype('f4'),[qz,qx],order=o,mode='nearest'); hi=GF(F_(h,3),2)
    gz,gx=np.gradient(hi,1/m); sh=np.clip(.80-.42*(gx*.7+gz*.7)/np.sqrt(1+gx**2+gz**2)-.10*np.hypot(gx,gz),.3,1); im=np.stack([sh*236,sh*240,sh*246],-1); ice=F_(d['icethick'][s]>.4)>.5; im[ice]=(168,186,198); sea=F_(~d['L'][s])>.4; im[sea]=(196,200,206); wet=binary_dilation(ice|sea,iterations=9); K=shape(f); P=lambda q:(q[1]*m+X/2,q[0]*m+Z/2)
    G=Image.new('L',(X,Z),0); g=ImageDraw.Draw(G)
    for v in[*K['st'].values(),*K['links']]: g.polygon([P(q) for q in v],fill=255)
    k=GF(np.asarray(G)/255.,9*m); a=np.clip(k*2.2,0,.62)[...,None]*(~ice[...,None]); im=im*(1-a)+np.stack([sh*120,sh*117,sh*114],-1)*a
    I=Image.fromarray(np.clip(im,0,255).astype('u1')); g=ImageDraw.Draw(I)
    for l in np.arange(np.floor(hi.min()/5)*5,hi.max(),5):
        for v in contourpy.contour_generator(z=hi).lines(l):
            for q0,q1 in zip(v[:-1],v[1:]):
                if not wet[min(int(q0[1]),Z-1),min(int(q0[0]),X-1)]: g.line((*q0,*q1),fill=(120,128,138) if l%25 else (70,76,86),width=1 if l%25 else 3)
    for v in K['links']: g.polygon([P(q) for q in v],fill=(188,184,176),outline=(70,72,76))
    for v in K['band']: g.polygon([P(q) for q in v],fill=(120,118,114))
    r=[P(q) for q in K['rail']] if line is None else [P(q) for q in line]+[P(q) for q in K['rail']]; r=np.array(r,float)
    for _ in range(3 if line is not None else 0): r=np.concatenate([r[:1],np.stack([.75*r[:-1]+.25*r[1:],.25*r[:-1]+.75*r[1:]],1).reshape(-1,2),r[-1:]])   # the bends rounded, for the eye only
    r=[tuple(q) for q in r]; g.line(r,fill=(20,22,26),width=11,joint='curve'); g.line(r,fill=(240,240,242),width=4,joint='curve')
    for n,v in K['st'].items(): g.polygon([P(q) for q in v],fill=(150,144,134) if n in('LOAD','BREAK','COLD') else (226,223,216),outline=(20,22,26),width=3)
    for q in K['edge']: x,y=P(q); e=max(2.2,m*.75); g.rectangle((x-e,y-e,x+e,y+e),fill=(38,41,48))
    x,y=P(K['gate']); g.ellipse((x-13,y-13,x+13,y+13),fill=(244,244,246),outline=(20,22,26),width=5)
    o=[P(v.mean(0)) for v in K['st'].values()]
    for i,(n,(x,y)) in enumerate(zip(K['st'],o)): t=str(ORDER.index(n)+1); g.text((x,y),t,font=FT(27,True),fill=INK,anchor='mm',stroke_width=3,stroke_fill=(240,240,242))
    g.rectangle((X-40-50*m,Z-34,X-40,Z-26),fill=INK); g.text((X-40-25*m,Z-52),'50 m',font=FT(27,True),fill=INK,anchor='mm',stroke_width=3,stroke_fill=(240,240,242)); return I
ORDER=('LOAD','BREAK','POWER','MELT','CAST','MAKE','STORE','JOIN','WAKE','COLD','WATCH')
if __name__=='__main__':
    s=int(_z[4]); case=_z[5]; b=int(_z[7]); fo=int(_z[8]=='F'); d=field('n',s); J=json.load(open(f'{_z[2]}/f{s}.json'))[case][_z[6]]['pick']; L_=(compounds,fortresses)[fo](); Q=[p for p in J if p[0]==b and p[4]==fo]; n=int(_z[9]) if len(_z)>9 else 0; p=Q[n]; f=L_[p[5]]; print(len(Q),p,f['turn'],f['art'])
    line=None
    if len(_z)>10: line=(np.array(json.load(open(_z[10]))[str(b*100+[q for q in J if q[0]==b].index(p))]['line'])-np.array(p[1:3]))*d['cell']
    I=panel(d,p,f,span=400 if not fo else 260,line=line); st=list(f['st']); im=Image.new('RGB',(1080,112+760+(262 if not fo else 226)),BG); g=ImageDraw.Draw(im); g.text((20,14),f"A walled {'fortress' if fo else 'compound'} at {PLACES[b][0]}, seed {s}",font=FT(40,True),fill=INK); km=np.hypot(p[1]-d['i'][0],p[2]-d['i'][1])*d['cell']/1000; g.text((20,66),f"From above. 12 km land, my tools. Not from the game. Tier {b//10}, {km:.1f} km from home.",font=FT(25),fill=INK); im.paste(I,(16,112)); y=112+760+12
    T_=[f'{ORDER.index(n)+1} {NAME[n]}' for n in ORDER if n in st]; rows=[T_[:4],T_[4:8],T_[8:]]
    for i,r in enumerate(rows):
        for j,t in enumerate(r): g.text((20+j*262,y+i*36),t,font=FT(26),fill=INK)
    y+=36*(3 if len(T_)>8 else 2)+4; g.text((20,y),'Dark line: the wall. Ring: main gate. White line: rail. Thin lines: every 5 m of height.',font=FT(24),fill=INK); g.text((20,y+38),f"Wall climbs {p[7]:.0f} m. "+f"Longest posts {p[6]:.0f} m"+f". Ground: {p[9]:.0f} degrees on average, at most {case if fo else 25}.",font=FT(26,True),fill=INK)
    im.save(_z[3])
