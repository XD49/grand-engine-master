# LD-REBUILD-2: Art's hand-laid small daughter on the ground of The Cut. Her pieces are read from daughter_small_boxes.json (measured from Daughter_Small_v01.blend, 1 cell = 1 m)
# LDGEN2_DATA=<lands> python daughter_fit.py <biome cache> <foundry cache> <seed> <out.png> <out.json>
import sys,json,os; _t=sys.argv; sys.argv=['x','a','b']; import numpy as np; from biomes12 import field; from eight_sight import rays; from scipy.ndimage import map_coordinates; from PIL import Image,ImageDraw,ImageFont
BIO,FO,s,OUT,OJ=_t[1:]; s=int(s); d=field('n',s); c=d['cell']; o=json.load(open(f'{FO}/f{s}.json')); v=o['daughters']['17']; R=o['rail']['17']; at=np.array(v['at'],float); up=d['up']
hgt=lambda e,n:map_coordinates(up,[at[0]+np.asarray(n)/c,at[1]+np.asarray(e)/c],order=3,mode='nearest')   # metres east and north of the middle of the 80 m square; smooth between the 9.8 m cells
P=[r for r in json.load(open(os.path.dirname(os.path.abspath(__file__))+'/daughter_small_boxes.json')) if not r[0].startswith(('ground','snowbank','cap','drift','Mannequin'))]; K=[r for r in P if r[0].startswith('Poured')]
lo=np.array([min(r[2][i] for r in K) for i in(0,1)]); hi=np.array([max(r[3][i] for r in K) for i in(0,1)]); mid=(lo+hi)/2; SZ=hi-lo; GATE=np.array((.5,-14.6))-mid; SOUTH=np.array((12.5,-8.6))-mid; STACK=np.array((0,6.))-mid
def turn(p,q): p=np.asarray(p,float); x,y=p[...,0],p[...,1]; return np.stack([(x,y),(-y,x),(-x,-y),(y,-x)][q],-1)   # quarter turns to the left; 0 = both gates look south
ang=lambda q:[180,90,0,270][q]   # the side the gates look to, 0 north, 90 east
gap=lambda a,b:abs((a-b+180)%360-180)
q=min(range(4),key=lambda q:gap(ang(q),v['rail_in'])); w,h=SZ if q%2==0 else SZ[::-1]
def pad(x,y,w,h):   # a level floor with as much cut as fill, and what it takes
    e,n=np.meshgrid(np.arange(x-w/2+.25,x+w/2,.5),np.arange(y-h/2+.25,y+h/2,.5)); H=hgt(e,n); L=float(H.mean()); return dict(level=L,cut=float(np.maximum(H-L,0).sum()*.25),deep=float(H.max()-L),high=float(L-H.min()),climb=float(np.ptp(H)))
best=min(((pad(x,y,w,h)['climb']+.01*np.hypot(x,y),x,y) for x in np.arange(-40+w/2,40-w/2+.1,2) for y in np.arange(-40+h/2,40-h/2+.1,2))); X,Y=map(float,best[1:])
sizes={'daughter':(X,Y,w,h),'40':(float(np.clip(X,-20,20)),float(np.clip(Y,-20,20)),40,40),'80':(0,0,80,80)}; pads={k:pad(*u) for k,u in sizes.items()}; L=pads['40']['level']
put=lambda p:turn(p,q)+(X,Y); gate=put(GATE); south=put(SOUTH); stack=put(STACK); line=np.array(R['line'],float); line=(line[:,::-1]-at[::-1])*c   # rail, metres east and north
out_=np.flatnonzero(np.abs(line).max(1)>46); last=line[out_[-1]] if len(out_) else line[0]; face=turn((0,-1.),q); ram=gate+face*24   # she needs a straight run in front of the gate
mast=np.array(o['mast']['17']['line'],float); mast=(mast[:,::-1]-at[::-1])*c; mast=mast if np.hypot(*mast[-1])<np.hypot(*mast[0]) else mast[::-1]; far=np.flatnonzero(np.abs(mast).max(1)>44); mlast=mast[far[-1]] if len(far) else mast[0]
k=np.where((d['k']==1)&np.isfinite(d['t']),1,0); B=np.load(f'{BIO}/b{s}.npz')['B']; m=B==17; zz,xx=np.nonzero(m); cz,cx=zz.mean(),xx.mean(); base=(at[0]+stack[1]/c,at[1]+stack[0]/c)
E=[(int(cz+500/c*np.sin(a)),int(cx+500/c*np.cos(a))) for a in np.arange(24)*np.pi/12]; E=[e for e in E if 0<=e[0]<d['n'] and 0<=e[1]<d['n'] and d['L'][e]]; stk={t:sum(bool(rays(d,e,np.array([base]).round().astype(int),float(t))[0]) for e in E) for t in(12,45)}
J=dict(seed=s,size=[round(float(u),1) for u in SZ],stack_m=12,gates_look=ang(q),his_way_in=v['gate_side'],rail_from=v['rail_in'],mast_from=v['mast_in'],moved_from_middle=[round(X),round(Y)],pads={k_:{a:round(b,1) if a!='cut' else round(b) for a,b in u.items()} for k_,u in pads.items()},rail=dict(climb=R['climb'],km=R['km'],join_m=round(float(np.hypot(*(ram-last)))+24),bed_at_edge=round(float(hgt([last[0]],[last[1]])[0]),1),yard=round(L,1)),mast_to_stack=round(float(np.hypot(*(mlast-stack)))),stack_seen_of=[stk[12],stk[45],len(E)]); J['rail']['grade']=round(100*abs(J['rail']['bed_at_edge']-L)/J['rail']['join_m'],1)
json.dump(J,open(OJ,'w'),indent=1); print(json.dumps(J))
W=1080; INK=(28,30,34); BG=(228,230,233); FIRE=(214,110,38); RAIL=(94,70,52); LINE=(36,44,66); F=lambda z,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',z); r=60; PX=1040; f=PX/(2*r); im=Image.new('RGB',(W,2190),BG); g=ImageDraw.Draw(im)
def T(x,y,t,z=26,b=False,**a): g.text((x,y),t,font=F(z,b),fill=a.pop('fill',INK),**a); assert a or x+g.textlength(t,font=F(z,b))<=W-8,t
T(20,8,f'The small daughter on The Cut, seed {s}',42,True); T(20,66,"Art's own layout at true size. 12 km land, by my tools, not from the game.")
e,n=np.meshgrid((np.arange(PX)+.5)/f-r,r-(np.arange(PX)+.5)/f); H=hgt(e,n); gn,ge=np.gradient(H,1/f); gn=-gn; t=np.clip(1+.8*(ge-gn)*.6/np.sqrt(1+ge**2+gn**2),.6,1.18); I=np.full((PX,PX,3),208.); x0,y0,w4,h4=sizes['40']; I4=(np.abs(e-x0)<20)&(np.abs(n-y0)<20); I[I4&(H>L)]=(172,182,198); I[I4&(H<=L)]=(208,196,168); I*=t[...,None]; I[np.abs((H+.5)%1-.5)<np.hypot(ge,gn)/f*.7]*=.86; M=Image.fromarray(np.clip(I,0,255).astype('u1')); D=ImageDraw.Draw(M); p=lambda u:((u[0]+r)*f,(r-u[1])*f)
def box(x,y,w,h,**a): D.rectangle((*p((x-w/2,y+h/2)),*p((x+w/2,y-h/2))),**a)
box(0,0,80,80,outline=INK,width=3); box(x0,y0,40,40,outline=INK,width=3)
prev=line[max(0,out_[-1]-1)] if len(out_) else last-(1,0); dir_=(last-prev)/max(1e-6,np.hypot(*(last-prev))); q_=np.hypot(*(ram-last))*.45; bez=np.array([(1-u)**3*last+3*u*(1-u)**2*(last+dir_*q_)+3*u*u*(1-u)*(ram+face*q_)+u**3*ram for u in np.linspace(0,1,30)]); tr=[*map(tuple,line[:out_[-1]+1] if len(out_) else []),*map(tuple,bez),tuple(gate+face*1.5)]; D.line([p(u) for u in tr],fill=(250,250,250),width=17,joint='curve'); D.line([p(u) for u in tr],fill=RAIL,width=11,joint='curve')
ml=[*map(tuple,mast[:far[-1]+1] if len(far) else []),tuple(stack)]; a_=np.array(ml); D.line([p(u) for u in ml],fill=(250,250,250),width=9); D.line([p(u) for u in ml],fill=LINE,width=4)
COL=lambda nm:(66,68,74) if any(u in nm for u in('Wall','Corner','Doorway','Pier','Block')) else (48,50,56) if any(u in nm for u in('Heart','Stack','Flue','Intake','Press')) else (128,130,136)
for nm,_,a,b in sorted(K,key=lambda u:(u[3][2],)):
    if 'Roof' in nm: continue
    u=put(np.array([a[:2],b[:2]])-mid); (x1,y1),(x2,y2)=u.min(0),u.max(0); D.rectangle((*p((x1,y2)),*p((x2,y1))),fill=(160,160,160) if 'Ramp' in nm else FIRE if ('Floor_2x2' in nm or 'Turn' in nm or 'Mould' in nm) and False else COL(nm))
hq=put(np.array((.5,.5))-mid); a,b=p(hq); D.ellipse((a-11,b-11,a+11,b+11),fill=FIRE)
def tag(u,t):   # the label stands outside the 40 m square, level with its point, on the nearer side
    a,b=p(u); z=F(27,True); right=u[0]>=X; e_=p((x0+20 if right else x0-20,0))[0]; ls=t.split('|'); y=float(b)-34*len(ls)/2
    while any(abs(y-k_[1])<34*(len(ls)+k_[2])/2+12 and k_[0]==right for k_ in tags): y+=6
    tags.append((right,y,len(ls))); x=e_+16 if right else e_-16; D.line((a,b,x,y+34*len(ls)/2),fill=INK,width=2); D.ellipse((a-5,b-5,a+5,b+5),fill=INK)
    for n_,l_ in enumerate(ls): D.text((x+6 if right else x-6,y+34*n_),l_,font=z,fill=INK,anchor='lt' if right else 'rt',stroke_width=5,stroke_fill=(250,250,250))
tags=[]
for u,t_ in sorted(((gate,'Yard gate:|rail stops here'),(south,'Hall gate:|he can walk in'),(stack,'Stack, 12 m:|mast line ends')),key=lambda k_:-k_[0][1]): tag(u,t_)
D.text((p((-40,40))[0]+8,p((-40,40))[1]+6),'80 m square kept free',font=F(26),fill=INK); D.text((p((x0-20,y0+20))[0]+8,p((x0-20,y0+20))[1]+6),'40 m, made level *',font=F(26),fill=INK); D.line((PX-30-20*f,PX-30,PX-30,PX-30),fill=INK,width=6); D.text((PX-30-20*f,PX-70),'20 m',font=F(28,True),fill=INK); D.text((PX-46,14),'N',font=F(34,True),fill=INK); im.paste(M,(20,112))
y=1166; T(20,y,'Blue grey: ground cut away. Sand: ground built up. Thin lines: each 1 m of height.',25)
# side view along the line his way in, through the heart
y+=48; T(20,y,'Side view through the yard gate, the ramps and the heart, true scale',30,True); hx=put(np.array((.5,0))-mid); S_=np.arange(-r,r,1/f); un=-face; pts=hx+S_[:,None]*un; G=hgt(pts[:,0],pts[:,1]); zz0=y+225; Zp=lambda h:zz0-(h-L)*f; xs=20+(S_+r)*f; lim=(y+46,y+360); g.rectangle((20,lim[0],1060,lim[1]),fill=(214,219,224)); g.polygon([(20,lim[1]),*[(a,float(np.clip(Zp(b),*lim))) for a,b in zip(xs,G)],(1060,lim[1])],fill=(236,238,240)); c0=float((np.array((x0,y0))-hx)@un); XX=lambda u:20+(u+r)*f
for a,b_,u in zip(xs,G,S_):
    if abs(u-c0)<20: g.line((a,Zp(b_),a,Zp(L)),fill=(172,182,198) if b_>L else (208,196,168),width=2)
g.line([(a,float(np.clip(Zp(b),*lim))) for a,b in zip(xs,G)],fill=INK,width=3); g.line((XX(c0-20),Zp(L),XX(c0+20),Zp(L)),fill=INK,width=5)
for nm,_,a,b in sorted(K,key=lambda u:-u[3][0]):
    if 'Roof' in nm or 'Pier' in nm or not(a[0]<=.5<=b[0]) : continue
    s1,s2=a[1]-0,b[1]-0; g.rectangle((XX(s1),Zp(L+b[2]),XX(s2),Zp(L+max(0,a[2]))),fill=COL(nm)) if 'Ramp' not in nm else g.polygon([(XX(s1),Zp(L+a[2])),(XX(s2),Zp(L+a[2])),(XX(s2),Zp(L+b[2]-.16)),(XX(s1),Zp(L+a[2]+.02))],fill=(128,130,136))
ma=XX(-24); g.ellipse((ma-3,Zp(L+1.8),ma+3,Zp(L+1.8)+6),fill=INK); g.line((ma,Zp(L+1.5),ma,Zp(L)),fill=INK,width=5); T(ma-60,Zp(L)-58,'man',25,anchor='lt'); g.line((XX(-r),Zp(G[0])-3,XX(c0-20),Zp(L)-3),fill=RAIL,width=6); T(30,lim[0]+8,'Gate side',25,True); T(930,lim[0]+8,'Far side',25,True)
y=lim[1]+18; T(20,y,'To make the ground level, with as much cut as fill',30,True); y+=46
for x,t in((20,'Level ground'),(400,'Moved'),(600,'Deepest cut'),(820,'Highest fill')): T(x,y,t,25,True)
for t,k_ in((f'Building only, {SZ[0]:.0f} x {SZ[1]:.0f} m','daughter'),('40 x 40 m *','40'),('80 x 80 m','80')): y+=38; u=pads[k_]; T(20,y,t,27); T(400,y,f"{u['cut']:,.0f} m³",27); T(600,y,f"{u['deep']:.1f} m",27); T(820,y,f"{u['high']:.1f} m",27)
y+=56
for t in(f"The building covers {SZ[0]*SZ[1]/64:.0f} % of the 80 m square.",f"His way in comes from {v['gate_side']}°, the rail from {v['rail_in']}°, the mast line from {v['mast_in']}° (0 is north).",f"Both gates look to {ang(q)}°, to the rail *. Only quarter turns are used, as in the kit.",f"A 12 m stack shows on {stk[12]} of {len(E)} sides at 500 m. A 45 m stack shows on {stk[45]}.",'* My own pick. I drew the last bend of the rail, it is not searched.'): T(20,y,t,25); y+=36
im.crop((0,0,W,y+14)).save(OUT); print(y)
