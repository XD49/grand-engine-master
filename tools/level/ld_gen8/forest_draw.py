# FOREST-RULE-1, page 2: the forest-only map, seed 1. python forest_draw.py <folder with g_1.bin> <marks json> <out.png>
import sys,json; from forest_rule import *; from PIL import Image,ImageDraw,ImageFont
f=facts(net(sys.argv[1]+'/g_1.bin')); o=json.load(open(sys.argv[2])); q=np.load(sys.argv[2]+'.npz'); F,P=q['F'],q['P']; C=f['C']; st=o['start']; M=o['marks']; lab,_=label(F); P=lab==lab[tuple(st)]
z,x=np.nonzero(P); a,b,c,d=z.min()-9,z.max()+10,x.min()-9,x.max()+10; W=1080; k=(W-30)/(d-c); H=int((b-a)*k); X0,Y0=15,150
F_=lambda s,B=False:ImageFont.truetype('C:/Windows/Fonts/'+('arialbd.ttf' if B else 'arial.ttf'),s); INK=(34,38,44)
top=f['H']+f['W']; gz,gx=np.gradient(top,C); sh=np.clip(1+.55*(gx*.7-gz*.7),.62,1.25)[...,None]; col=np.full(P.shape+(3,),226.); col[F]=(178,190,180); col[P]=(140,163,146); col[(f['W']>.05)&f['L']]=(196,214,226); col[(f['river']<8)&(f['W']<=.05)]=(176,200,216)
im=Image.new('RGB',(W,Y0+H+560),(246,246,244)); g=ImageDraw.Draw(im); im.paste(Image.fromarray(np.clip(col*sh,0,255).astype('u1')[a:b,c:d][::-1]).resize((W-30,H),Image.BICUBIC),(X0,Y0)); p=lambda i:(X0+(i[1]+.5-c)*k,Y0+(b-i[0]-.5)*k); s0=p(st)
g.text((15,10),'What stands in the start forest, seed 1',font=F_(42,True),fill=INK); g.text((15,64),"The game's own 12 km land, drawn by my tool. Not a picture from the game.",font=F_(27),fill=INK); g.text((15,100),'Circles: straight distance from the wreck. Numbers: his walk to it, in m.',font=F_(27),fill=INK)
used=[]
def tag(t,c0,r,size=25,box=True):   # a label beside a mark, where it covers no other
    f_=F_(size,True); w=g.textlength(t,font=f_)+8; h=size+6
    for dx,dy in((r+3,-h/2),(-r-3-w,-h/2),(-w/2,r+2),(-w/2,-r-2-h),(r,r-4),(-r-w,r-4),(r,-r-h+4),(-r-w,-r-h+4),(r+26,-h/2),(-r-26-w,-h/2)):
        B=(c0[0]+dx,c0[1]+dy,c0[0]+dx+w,c0[1]+dy+h)
        if B[0]>=X0 and B[2]<=W-15 and B[1]>=Y0 and B[3]<=Y0+H and all(B[2]<=u[0] or B[0]>=u[2] or B[3]<=u[1] or B[1]>=u[3] for u in used): used.append(B); g.rectangle(B,fill=(255,255,255)); g.text((B[0]+4,B[1]+1),t,font=f_,fill=INK); return
    print('no room for',t)
for m in M:
    if m.get('lane'): g.line((p(m['at']),p(m['lane']['end'])),fill=(255,255,255),width=13); g.line((p(m['at']),p(m['lane']['end'])),fill=(124,96,72),width=8)
for r in(250,500,1000,1500):
    R=r/C*k; n=int(R*6.3/16)
    for j in range(n):
        u,v=[(s0[0]+R*np.cos(t),s0[1]+R*np.sin(t)) for t in(2*np.pi*j/n,2*np.pi*(j+.5)/n)]
        if all(X0<=e[0]<=W-15 and Y0<=e[1]<=Y0+H for e in(u,v)): g.line((u,v),fill=(70,76,84),width=2)
def sym(k_,c0,r=13):
    x,y=c0; w=(255,255,255)
    if k_=='hull': g.polygon([(x-r*1.3,y-r),(x+r*1.3,y-r),(x,y+r*1.3)],fill=(108,150,186),outline=INK,width=3)
    elif k_=='ritual': g.ellipse((x-r-3,y-r-3,x+r+3,y+r+3),fill=w,outline=INK,width=4); g.ellipse((x-5,y-5,x+5,y+5),fill=INK)
    elif k_=='machine': g.rectangle((x-r,y-r,x+r,y+r),fill=(196,84,58),outline=INK,width=3)
    elif k_=='soldier': g.ellipse((x-r+2,y-r+2,x+r-2,y+r-2),fill=(240,200,92),outline=INK,width=3)
    elif k_=='crate': g.polygon([(x,y-r-1),(x+r+1,y),(x,y+r+1),(x-r-1,y)],fill=(226,150,70),outline=INK,width=3)
    elif k_=='box': g.rectangle((x-7,y-7,x+7,y+7),fill=w,outline=INK,width=3)
    else: g.ellipse((x-5,y-5,x+5,y+5),fill=(150,60,96),outline=w,width=1)
for m in M: e=p(m['at']); used.append((e[0]-13,e[1]-13,e[0]+13,e[1]+13))
used.append((s0[0]-22,s0[1]-22,s0[0]+22,s0[1]+22))
for m in sorted(M,key=lambda m:-('berry','box','crate','soldier','machine','ritual','hull').index(m['kind'])+99): sym(m['kind'],p(m['at']))
g.rectangle((s0[0]-17,s0[1]-17,s0[0]+17,s0[1]+17),fill=(24,92,190),outline=(255,255,255),width=4); g.text(s0,'W',font=F_(24,True),fill=(255,255,255),anchor='mm')
for m in M:
    if m['kind'] in('hull','ritual','machine') or m.get('first'): tag(str(m['walk']),p(m['at']),15)
for r in(250,500,1000,1500):
    R=r/C*k
    for t in(35,-20,60,120,150,-60,200,90,270,240,10,170):
        e=(s0[0]+R*np.cos(np.radians(t)),s0[1]+R*np.sin(np.radians(t))); w=46; B=(e[0]-w,e[1]-14,e[0]+w,e[1]+14)
        if B[0]>=X0 and B[2]<=W-15 and B[1]>=Y0 and B[3]<=Y0+H and all(B[2]<=u[0] or B[0]>=u[2] or B[3]<=u[1] or B[1]>=u[3] for u in used): used.append(B); g.rectangle(B,fill=(70,76,84)); g.text(e,f'{r} m',font=F_(23,True),fill=(255,255,255),anchor='mm'); break
n=o['counts']; y=Y0+H+16; K=[('hull','Old cold hull'),('ritual','Ritual place'),('machine','Small dead machine'),('soldier','Frozen soldier'),('crate','Frozen crate or wreck'),('box','Loot box'),('berry','Frozen berries')]
for j,(a_,s) in enumerate(K): xx,yy=20+(j%2)*530,y+(j//2)*46; sym(a_,(xx+20,yy+18)); g.text((xx+48,yy),f'{s}: {n[a_]}',font=F_(30),fill=INK)
xx,yy=550,y+3*46; g.rectangle((xx+3,yy+1,xx+37,yy+35),fill=(24,92,190)); g.text((xx+20,yy+18),'W',font=F_(24,True),fill=(255,255,255),anchor='mm'); g.text((xx+48,yy),'The wreck, where he wakes',font=F_(30),fill=INK); y+=4*46+6
g.line((20,y+18,60,y+18),fill=(124,96,72),width=9); g.text((68,y),'Lane of broken trees that leads to an old hull, 300 m',font=F_(30),fill=INK); y+=46
for cc,s,xx in(((140,163,146),'The start forest',20),((178,190,180),'Other forest',330),((226,226,226),'Not forest',590),((186,207,221),'Ice, streams',810)): g.rectangle((xx,y+4,xx+34,y+32),fill=cc,outline=INK); g.text((xx+44,y),s,font=F_(28),fill=INK)
y+=50; g.text((20,y),'Up on the map is +z. All places come from the rule and the seed.',font=F_(28),fill=INK); y+=44; im.crop((0,0,W,y)).save(sys.argv[3]); print(im.size,y)
