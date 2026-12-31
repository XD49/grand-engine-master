# OUTCROPS-1: a map per seed: the whole land, and the start with 1.2 km round it. python outcrops_draw.py <folder with g_<seed>.bin> <folder for pictures> <seeds...>
import sys; from outcrops import *; from PIL import Image,ImageDraw,ImageFont
W=1080; INK=(34,38,44); COL=dict(machine=(196,84,58),crate=(226,150,70),soldier=(240,200,92)); NAME=dict(machine='Small dead machine',crate='Frozen crate',soldier='Frozen soldier')
F_=lambda s,B=False:ImageFont.truetype('C:/Windows/Fonts/'+('arialbd.ttf' if B else 'arial.ttf'),s)
def sym(g,k,c,r=10):
    x,y=c
    if k=='machine': g.rectangle((x-r,y-r,x+r,y+r),fill=COL[k],outline=INK,width=2)
    elif k=='crate': g.polygon([(x,y-r-2),(x+r+2,y),(x,y+r+2),(x-r-2,y)],fill=COL[k],outline=INK,width=2)
    elif k=='soldier': g.ellipse((x-r,y-r,x+r,y+r),fill=COL[k],outline=INK,width=2)
    else: g.polygon([(x,y-r),(x+r,y+r-1),(x-r,y+r-1)],fill=(250,250,250),outline=INK,width=2)
for s in map(int,sys.argv[3:]):
    f,F,st,O,q=one(sys.argv[1],s); t=f['H']+f['W']; C=f['C']; L=f['L']; i=st['i']; gz,gx=np.gradient(t,C); sh=np.clip(1+.5*(gx*.7-gz*.7),.62,1.22)[...,None]; col=np.full(t.shape+(3,),226.); col[F]=(168,184,171); col[f['sl']>=36]=np.where(F[f['sl']>=36][:,None],(150,150,144),(196,194,190)); col[(f['W']>.05)&L]=(196,214,226); col=np.clip(col*sh,0,255); col[~L]=(246,246,244)
    for o in O: col[tuple(np.array(o['cells']).T)]=(58,52,48)
    col=col.astype('u1'); im=Image.new('RGB',(W,2500),(246,246,244)); g=ImageDraw.Draw(im); g.text((15,10),f'Outcrops in the dead forest, seed {s}',font=F_(42,True),fill=INK); g.text((15,64),"The game's own 12 km land, drawn by my tool.",font=F_(27),fill=INK); g.text((15,98),'Not a picture from the game. Up is +z.',font=F_(27),fill=INK)
    z,x=np.nonzero(L); a,b,c,d=z.min(),z.max()+1,x.min(),x.max()+1; k=(W-30)/(d-c); H=int((b-a)*k); Y=140; im.paste(Image.fromarray(col[a:b,c:d][::-1]).resize((W-30,H),Image.LANCZOS),(15,Y)); P=lambda p:(15+(p[1]+.5-c)*k,Y+(b-p[0]-.5)*k)
    for o in sorted(O,key=lambda o:o['kind'] is not None): sym(g,o['kind'],P(o['i']))
    e=P(i); g.rectangle((e[0]-15,e[1]-15,e[0]+15,e[1]+15),fill=(24,92,190),outline=(255,255,255),width=3); g.text(e,'S',font=F_(22,True),fill=(255,255,255),anchor='mm'); B=[P((i[0]+v*600/C*2,i[1]+u*880/C*2)) for v,u in((1,-1),(-1,1))]; g.rectangle((*B[0],*B[1]),outline=(24,92,190),width=3); g.line((25,Y+H-18,25+1000/C*k,Y+H-18),fill=INK,width=6); g.text((25,Y+H-58),'1 km',font=F_(27,True),fill=INK)
    y=Y+H+16; g.text((15,y),'The blue frame, closer. S is the new start.',font=F_(29,True),fill=INK); y+=44; hz,hx=int(1200/C),int(1760/C); a,c=i[0]-hz,i[1]-hx; k=(W-30)/(2*hx+1); H=int(k*(2*hz+1)); pad=np.full((2*hz+1,2*hx+1,3),246,'u1'); za,xa=max(a,0),max(c,0); sub=col[za:a+2*hz+1,xa:c+2*hx+1]; pad[za-a:za-a+sub.shape[0],xa-c:xa-c+sub.shape[1]]=sub; im.paste(Image.fromarray(pad[::-1]).resize((W-30,H),Image.BICUBIC),(15,y)); Y=y
    P=lambda p:(15+(p[1]+.5-c)*k,Y+(a+2*hz+.5-p[0])*k); e=P(i)
    for r in(500,1000): R=r/C*k; g.ellipse((e[0]-R,e[1]-R,e[0]+R,e[1]+R),outline=(70,76,84),width=2); g.rectangle((e[0]-46,e[1]-R-15,e[0]+46,e[1]-R+15),fill=(70,76,84)); g.text((e[0],e[1]-R),f'{r} m',font=F_(23,True),fill=(255,255,255),anchor='mm')
    for o in O:
        p=P(o['at'] if o['kind'] else o['i'])
        if 20<p[0]<W-20 and Y+5<p[1]<Y+H-5: sym(g,o['kind'],p,12)
    g.rectangle((e[0]-17,e[1]-17,e[0]+17,e[1]+17),fill=(24,92,190),outline=(255,255,255),width=4); g.text(e,'S',font=F_(24,True),fill=(255,255,255),anchor='mm'); y+=H+16; n=q['kinds']; K=[(v,f'{NAME[v]}: {n[v]}') for v in('machine','crate','soldier')]+[(None,f"Outcrop with nothing: {q['n']-sum(n.values())}")]
    for j,(v,u) in enumerate(K): X,yy=20+(j%2)*530,y+(j//2)*44; sym(g,v,(X+18,yy+18),13); g.text((X+44,yy),u,font=F_(29),fill=INK)
    y+=92
    for cc,u,X in(((58,52,48),'Outcrop rock',20),((168,184,171),'Dead forest',290),((196,194,190),'Other steep ground',540),((196,214,226),'Ice',870)): g.rectangle((X,y+4,X+32,y+32),fill=cc,outline=INK); g.text((X+42,y),u,font=F_(27),fill=INK)
    y+=46; im.crop((0,0,W,y)).save(f'{sys.argv[2]}/outcrops_seed{s}.png'); print(s,im.size,y,q['n'])
