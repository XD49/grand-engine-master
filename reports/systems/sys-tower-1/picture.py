"""python picture.py <t<seed>.json from towers.py> <shade.png of that land> <out.html>; python picture.py shade <seed> <out.png> (from tools/level/ld_gen8)"""
import sys,json,base64
if sys.argv[1]=='shade':
    import numpy as np; from eight_sight import field; from PIL import Image
    d=field('n',int(sys.argv[2])); H=d['H']; z,x=np.gradient(H,d['cell']); s=np.clip(.62-.55*(x*.7+z*.7)/np.sqrt(1+x*x+z*z),.2,1); im=np.stack([s*150,s*166,s*178],-1); im[~d['L']]=(24,32,38); Image.fromarray(im.astype('u1')[::-1]).resize((920,920)).save(sys.argv[3]); print(H.shape); sys.exit()
J=json.load(open(sys.argv[1])); N=int(round(12000/J['cell'])) if len(sys.argv)<5 else int(sys.argv[4])
o=[]; SN="#cfd9de"; ST="#5a656e"; WA="#ff9d4a"; CO="#bfe6ff"; GO="#8fd694"; BAD="#ff8d7a"; MID="#ffd27a"; TX="#b9c5cc"; BG="#1d2429"
def R(x,y,w,h,f,s="none",e=""): o.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" fill="{f}" stroke="{s}" {e}/>')
def T(x,y,t,c=TX,z=16,a="start",b=400): o.append(f'<text x="{x:.1f}" y="{y:.1f}" fill="{c}" font-size="{z}" text-anchor="{a}" font-weight="{b}">{t}</text>')
def G(p,f,s="none"): o.append('<polygon points="'+" ".join(f"{x:.1f},{y:.1f}" for x,y in p)+f'" fill="{f}" stroke="{s}"/>')
def L(x,y,a,b,c,w=2,d=""): o.append(f'<line x1="{x}" y1="{y}" x2="{a}" y2="{b}" stroke="{c}" stroke-width="{w}" stroke-dasharray="{d}"/>')
def C(x,y,r,f,e=""): o.append(f'<circle cx="{x}" cy="{y}" r="{r}" fill="{f}" {e}/>')
def man(x,g,low=0): C(x,g-(16 if low else 27),4,"#fff"); R(x-4,g-(12 if low else 23),8 if not low else 13,12 if low else 23,"#fff")
def bot(x,g,c="#0e1215"): G([(x-13,g-6),(x-8,g-15),(x+9,g-15),(x+14,g-6)],c); [L(x+d,g-6,x+d*1.5,g,c,2) for d in (-9,-3,4,10)]; C(x+9,g-11,2.4,WA)
def tower(x,g,h,lit,dead=0):   # Art's two slabs from the side: the low one in front (right), the lamp on an arm past its edge
    k=h/25; lo=(12 if dead else 24)*k; top=29*k; A="#7a8790"; B="#66727a"; f=4*k
    G([(x-6*k-f,g),(x-6*k,g-8*k),(x-6*k,g-top),(x-3.4*k,g-top),(x-3.4*k,g)],B); G([(x+1*k,g),(x+1*k,g-lo),(x+3.6*k,g-lo),(x+3.6*k,g-min(8*k,lo)),(x+3.6*k+f,g)],A)
    for i in range(6):
        y=g-24*k*i/6
        if not dead or i>2: L(x-3.4*k,y,x+1*k,y-2*k,"#97a3ab",2.5); L(x+1*k,y-2*k,x-3.4*k,y-4*k,"#97a3ab",2.5)
    if dead: G([(x+3.6*k,g),(x+3.6*k,g-11*k),(x+15*k,g)],A); return
    R(x-3.4*k,g-24*k-3,7*k,4,"#97a3ab"); bot(x+0*k,g-24*k-3); L(x+2*k,g-24*k-4,x+5*k,g-24*k-7,"#97a3ab",3); C(x+5*k,g-24*k-8,6,WA if lit==1 else "#a5673a")
def P(x,y,w,h,t): R(x,y,w,h,BG,"#33404a",'rx="8"'); T(x+16,y+29,t,"#fff",20,b=600)
# 1 the scene
P(25,62,1130,430,"1. At night: what the lamp sees and what it does not"); x0,g=330,440; R(26,102,1128,340,"#141a1f")
G([(26,g),(200,g-8),(260,g-34),(400,g-34),(470,g-6),(560,g),(1154,g),(1154,491),(26,491)],SN); G([(690,g),(735,g-52),(800,g-60),(850,g),],"#66727a"); G([(735,g-52),(800,g-60),(790,g-50),(742,g-44)],SN)
top=g-34-190; x1=x0+38; G([(x1,top),(470,g-4),(585,g-2),(730,g-48)],"rgba(255,157,74,.33)"); tower(x0,g-34,190,1)
man(640,g); bot(410,g-32); bot(442,g-20); bot(474,g-6); man(885,g,1); C(1060,g-7,8,WA); C(1060,g-11,4,"#ffe39a"); man(1036,g); L(x1+4,top,1052,g-12,WA,2,"7 7")
T(x0-60,top-2,"The lookout sits,",TX,16,"end"); T(x0-60,top+18,"its lamp sees",TX,16,"end"); T(45,g-120,"Behind: always dark",GO,16,b=600); T(45,g-90,"The foot is blind for",GO); T(45,g-70,"15 m, and the stair",GO); T(45,g-50,"is there",GO); T(640,g-42,"In the light 2 s: caught",BAD,16,"middle"); T(872,g+34,"Behind land: not seen","#1c6b2a",16,"middle",600); T(1140,g-78,"His own fire is seen",BAD,16,"end"); T(1140,g-58,"in or out of the beam",BAD,16,"end")
T(x1+40,top-14,"25 m up. The lamp stands at the front edge",TX); T(1140,126,"Not to scale. Orange is my pick, Art shows white.",TX,15,"end"); T(410,g+36,"its own patrol of 3 waits at the foot","#1d2429",16)
# 2 sight from above
P(1175,62,700,430,"2. How far it sees"); cx,cy=1375,285; k=1.12
import math; F=lambda r,a,b:[(cx,cy)]+[(cx+r*k*math.cos(math.radians(i)),cy+r*k*math.sin(math.radians(i))) for i in range(a,b+1,3)]
C(cx,cy,150*k,"#141a1f",'stroke="#46525b" stroke-width="1"')
for r,c in((150,"#5b4a3a"),(100,"#465663"),(60,"#5f7483"),(30,"#8da4b3")): G(F(r,30,150),c,"#dfe6ea")
G(F(150,96,126),"rgba(255,157,74,.55)"); C(cx,cy,15*k,"#141a1f"); C(cx,cy,5,WA); T(cx,cy-80,"240 degrees",GO,17,"middle",600); T(cx,cy-58,"always dark",GO,17,"middle"); 
T(cx,cy+142,"150 clear",  "#fff",15,"middle"); T(cx,cy+94,"100 dark","#fff",15,"middle"); T(cx,cy+52,"60 fog","#fff",15,"middle"); T(cx,cy+24,"30 blizzard","#fff",14,"middle")
X=1575; T(X,130,"Weather","#fff",16,b=600); T(X+130,130,"Sees","#fff",16,b=600); T(X+190,130,"With his light","#fff",16,b=600)
for i,(a,b,c) in enumerate((("Clear day","150 m","150"),("Dark","100 m","150"),("Fog","60 m","120"),("Blizzard","30 m","60"))): T(X,158+i*27,a); T(X+130,158+i*27,b,MID); T(X+230,158+i*27,c+" m",BAD)
for i,t in enumerate(("His light doubles it, never over 150 m.","It watches 120 degrees. The light is 30","wide and swings over in 10 s, back in 10.","It lies on one spot for 3.3 to 6.7 s.","Standing or walking: caught after 2 s.","Crouched and still: 7 s, so it passes.")): T(X,290+i*25,t,"#dfe6ea",15.5)
# 3 caught
P(25,506,720,250,"3. Caught: a patrol first, a raid only much later"); y=640; x=lambda s:60+s*5.6
L(x(0),y,x(112),y,"#7a8790",4)
for s,a,b,c,u in((0,"0 s","in the light",TX,1),(2,"2 s","the lamp locks on",MID,0),(70,"64 to 75 s","3 machines reach him, from 150 m","#ffb070",0),(100,"86 to 100 s","attention 20",BAD,1)): C(x(s),y,8,c); q=-58 if u else 32; T(x(s)+(-6 if s<2 else 0),y+q,a,"#fff",16,b=600); T(x(s)+(-6 if s<2 else 0),y+q+20,b,c,16)
T(41,718,"Attention rises 12 a minute, only while the light is on him. The tower alone never lifts it over 20.","#dfe6ea",15); T(41,741,"At 20 the Watcher's light comes looking. If that finds him, a raid starts at level 1, as for exploring.","#dfe6ea",15)
# 4 answers
P(25,770,720,240,"4. His answers")
for i,(a,b,c) in enumerate((("Sneak","round behind it, behind land, crouched as the light passes","free"),("Shoot the lamp","one hit. Blind until the next dawn. A patrol comes to the shot","1 round"),("Go up","by its stair (or with climbing gear: the Lead decides). Kill the lookout","the fight at the foot"),("Cut it down","the same blocks as his own, so it falls. No lookout for him","about 84 blocks at the foot"))):
    Y=824+i*47; T(41,Y,a,GO,17,b=600); T(190,Y,b,"#dfe6ea",15.5); T(190,Y+19,"costs: "+c,MID,14.5)
# 5 states
P(765,506,560,504,"5. Three states")
for i,(n,l,c,q) in enumerate((("Running",1,GO,("Lamp and lookout","Patrol of 3","Sees 150 m","Mended by dawn")),("Crippled",.5,MID,("Weak lamp, lookout","No patrol of its own","Sees 75 m","Never mended")),("Dead",0,BAD,("No lamp, no lookout","Nothing comes","Sees nothing","Go up: small map")))):
    X=855+i*180; R(X-80,548,165,260,"#141a1f"); R(X-80,790,165,18,SN); 
    if l: G([(X+10,630),(X+(80 if l==1 else 60),700),(X+(80 if l==1 else 60),785 if l==1 else 745)],f"rgba(255,157,74,{.4 if l==1 else .2})")
    tower(X-22,792,160,l,i==2); T(X,836,n,c,18,"middle",600); [T(X,864+j*24,t,"#dfe6ea",15,"middle") for j,t in enumerate(q)]
bot(895,804); T(781,985,"A lone tower has the state of the nearest daughter. When she falls, it goes dark.","#dfe6ea",15)
# 6 map
P(1345,506,530,504,"6. Where they stand on seed %d"%J['seed']); M=406; mx,my=1361,546; b=base64.b64encode(open(sys.argv[2],'rb').read()).decode(); o.append(f'<image x="{mx}" y="{my}" width="{M}" height="{M}" href="data:image/png;base64,{b}"/>'); m=lambda a:(mx+a[1]/N*M,my+M-a[0]/N*M)
for q in J['all']: u,v=m(q['mid']); R(u-4,v-4,8,8,"#10161a","#dfe6ea")
for q in J['carry']: u,v=m(q['mid']); R(u-6,v-6,12,12,WA if q['state']!='dead' else "#777","#fff")
for q in J['her']: u,v=m(q['at']); G([(u,v-9),(u+8,v+6),(u-8,v+6)],WA if q['state']!='dead' else "#777","#fff")
u,v=m(J['home']); C(u,v,7,GO,'stroke="#fff"'); C(u,v,900/(N*J["cell"])*M,"none",f'stroke="{GO}" stroke-dasharray="4 4"')
Y=976; C(1368,Y-5,6,GO); T(1380,Y,"home, 900 m"); R(1520,Y-11,12,12,WA,"#fff"); T(1538,Y,"daughter with tower"); G([(1702,Y-13),(1710,Y+2),(1694,Y+2)],WA,"#fff"); T(1716,Y,"lone tower"); R(1520,Y+8,8,8,"#10161a","#dfe6ea"); T(1538,Y+17,"daughter without. Grey = dead")
H='<html><body style="margin:0;background:#12171b"><svg width="1900" height="1034" font-family="Segoe UI,Arial" xmlns="http://www.w3.org/2000/svg"><text x="25" y="42" fill="#fff" font-size="26" font-weight="600">SYS-TOWER-1: the scout tower. It sees, it calls a patrol, it never shoots. Every number is a stand-in</text>'
open(sys.argv[3],"w",encoding="utf8").write(H+"".join(o)+"</svg></body></html>")
